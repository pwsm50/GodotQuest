using System.Diagnostics;
using System.IO.Compression;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Amazon;
using Amazon.EC2;
using Amazon.EC2.Model;
using Amazon.FreeTier;
using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Transfer;
using Amazon.SimpleSystemsManagement;
using Amazon.SimpleSystemsManagement.Model;

namespace CampCheck.Panel;

/// <summary>Something that the person at the panel should read.</summary>
internal sealed class Problem(string text) : Exception(text);

/// <summary>How the panel reaches the server. docs/reference/control-panel.md</summary>
internal abstract class Machine : IDisposable
{
    /// <summary>Runs the program on the server and returns what it printed.</summary>
    protected abstract Task<string> RunAsync(string verb, string data, CancellationToken stop);
    /// <summary>Whether the rented machine itself is on: "running", "stopped" or something between.</summary>
    internal abstract Task<string> PowerAsync(CancellationToken stop);
    internal abstract Task SwitchAsync(bool on, CancellationToken stop);
    internal abstract Task UploadAsync(string file, string version, Action<int> percent, CancellationToken stop);
    /// <summary>The credit that is left and until when, or null.</summary>
    internal virtual Task<object?> CreditAsync(CancellationToken stop) => Task.FromResult<object?>(null);
    public virtual void Dispose() { }

    internal async Task<JsonObject> AskAsync(string verb, JsonNode? data, CancellationToken stop)
    {
        static string Pack(string json) => Convert.ToBase64String(Encoding.UTF8.GetBytes(json));
        string text = (await RunAsync(verb, Pack(data?.ToJsonString() ?? "{}"), stop)).Trim();
        if (text.StartsWith("parts ") && text.Split(' ') is [_, var id, var count])
        {
            var all = new StringBuilder();
            for (int n = 0; n < int.Parse(count); n++) all.Append((await RunAsync("part", Pack(JsonSerializer.Serialize(new { id, n })), stop)).Trim());
            text = all.ToString();
        }
        try
        {
            using var zip = new ZLibStream(new MemoryStream(Convert.FromBase64String(text)), CompressionMode.Decompress);
            var answer = (await JsonNode.ParseAsync(zip, cancellationToken: stop))!.AsObject();
            return answer["error"] is { } error ? throw new Problem(error.GetValue<string>()) : answer;
        }
        catch (Exception ex) when (ex is FormatException or InvalidDataException or JsonException) { throw new Problem("The server gave an answer that the panel cannot read. " + text[..Math.Min(200, text.Length)]); }
    }
}

/// <summary>The server at Amazon. Orders go through Amazon's own signed service, so the server has no door for them that a stranger could try.</summary>
internal sealed class Hosted : Machine
{
    private const string Document = "eq-control";
    private readonly AmazonEC2Client _computers;
    private readonly AmazonSimpleSystemsManagementClient _orders;
    private readonly AmazonS3Client _storage;
    private readonly AmazonFreeTierClient _credit;
    private string? _id, _bucket;

    internal Hosted(string id, string secret)
    {
        var key = new BasicAWSCredentials(id, secret);
        var place = RegionEndpoint.USEast2;
        (_computers, _orders, _storage) = (new(key, place), new(key, place), new(key, place));
        _credit = new(key, RegionEndpoint.USEast1);
    }

    private static async Task<T> TryAsync<T>(Func<Task<T>> what)
    {
        try { return await what(); }
        catch (AmazonServiceException ex) when (ex.ErrorCode is "InvalidClientTokenId" or "UnrecognizedClientException" or "SignatureDoesNotMatch" or "AuthFailure" or "InvalidAccessKeyId")
        { throw new Problem("Amazon does not accept this key. Check that both parts were copied whole, or make a new one."); }
        catch (AmazonServiceException ex) when (ex.ErrorCode is "InvalidInstanceId" or "InvalidInstanceIdException" or "TargetNotConnected")
        { throw new Problem("The machine is on but does not take orders yet. That can take a minute after it starts."); }
        catch (AmazonServiceException ex) { throw new Problem($"Amazon says: {ex.Message}"); }
        catch (Exception ex) when (ex is HttpRequestException or AmazonClientException) { throw new Problem("Amazon cannot be reached. Is this computer on the internet?"); }
    }

    internal override Task<string> PowerAsync(CancellationToken stop) => TryAsync(async () =>
    {
        var all = await _computers.DescribeInstancesAsync(new DescribeInstancesRequest { Filters = [new("tag:Name", ["eq-server"]), new("instance-state-name", ["pending", "running", "stopping", "stopped"])] }, stop);
        if (all.Reservations?.FirstOrDefault() is not { } found) throw new Problem("There is no server in this Amazon account.");
        (_id, _bucket) = (found.Instances[0].InstanceId, "eq-server-" + found.OwnerId);
        return found.Instances[0].State.Name.Value;
    });

    private async Task<string> IdAsync(CancellationToken stop) { if (_id == null) await PowerAsync(stop); return _id!; }

    protected override Task<string> RunAsync(string verb, string data, CancellationToken stop) => TryAsync(async () =>
    {
        string machine = await IdAsync(stop);
        var sent = await _orders.SendCommandAsync(new SendCommandRequest { DocumentName = Document, InstanceIds = [machine], TimeoutSeconds = 30, Parameters = new() { ["verb"] = [verb], ["data"] = [data] } }, stop);
        var since = Stopwatch.StartNew();
        while (since.Elapsed < TimeSpan.FromSeconds(60))
        {
            await Task.Delay(400, stop);
            GetCommandInvocationResponse answer;
            try { answer = await _orders.GetCommandInvocationAsync(new() { CommandId = sent.Command.CommandId, InstanceId = machine }, stop); }
            catch (InvocationDoesNotExistException) { continue; }
            string state = answer.Status.Value;
            if (state == "Success") return answer.StandardOutputContent;
            if (state is not ("Pending" or "InProgress" or "Delayed")) throw new Problem($"The server could not carry that out ({state}). {answer.StandardErrorContent.Trim().Split('\n')[^1]}");
        }
        throw new Problem("The server took too long to answer.");
    });

    internal override Task SwitchAsync(bool on, CancellationToken stop) => TryAsync<object?>(async () =>
    {
        string machine = await IdAsync(stop);
        if (on) await _computers.StartInstancesAsync(new() { InstanceIds = [machine] }, stop);
        else await _computers.StopInstancesAsync(new() { InstanceIds = [machine] }, stop);
        return null;
    });

    internal override Task UploadAsync(string file, string version, Action<int> percent, CancellationToken stop) => TryAsync<object?>(async () =>
    {
        await IdAsync(stop);
        var request = new TransferUtilityUploadRequest { BucketName = _bucket, Key = $"panel-builds/{version}.tar.gz", FilePath = file };
        request.UploadProgressEvent += (_, e) => percent(e.PercentDone);
        using var transfer = new TransferUtility(_storage);
        await transfer.UploadAsync(request, stop);
        return null;
    });

    internal override Task<object?> CreditAsync(CancellationToken stop) => TryAsync<object?>(async () =>
    {
        var plan = await _credit.GetAccountPlanStateAsync(new(), stop);
        return new { left = plan.AccountPlanRemainingCredits?.Amount, until = plan.AccountPlanExpirationDate };
    });

    public override void Dispose() { _computers.Dispose(); _orders.Dispose(); _storage.Dispose(); _credit.Dispose(); }
}

/// <summary>For checks: the server's program on this computer. EQ_PANEL_LOCAL names a script that takes the verb and the data, and a folder for uploads after a "|".</summary>
internal sealed class Nearby(string script, string uploads) : Machine
{
    private bool _on = true;
    protected override async Task<string> RunAsync(string verb, string data, CancellationToken stop)
    {
        using var run = Process.Start(new ProcessStartInfo(script, [verb, data]) { RedirectStandardOutput = true, RedirectStandardError = true })!;
        string text = await run.StandardOutput.ReadToEndAsync(stop);
        return text;
    }
    internal override Task<string> PowerAsync(CancellationToken stop) => Task.FromResult(_on ? "running" : "stopped");
    internal override Task SwitchAsync(bool on, CancellationToken stop) { _on = on; return Task.CompletedTask; }
    internal override Task UploadAsync(string file, string version, Action<int> percent, CancellationToken stop) { File.Copy(file, Path.Combine(uploads, version + ".tar.gz"), true); percent(100); return Task.CompletedTask; }
    internal override Task<object?> CreditAsync(CancellationToken stop) => Task.FromResult<object?>(new { left = 97.4, until = new DateTime(2027, 6, 30, 0, 0, 0, DateTimeKind.Utc) });
}
