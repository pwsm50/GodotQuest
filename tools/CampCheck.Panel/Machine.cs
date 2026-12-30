using System.Diagnostics;
using System.IO.Compression;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Amazon;
using Amazon.EC2;
using Amazon.EC2.Model;
using Amazon.FreeTier;
using Amazon.Lambda;
using Amazon.Lambda.Model;
using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Transfer;
using Amazon.SimpleSystemsManagement;
using Amazon.SimpleSystemsManagement.Model;

namespace CampCheck.Panel;

/// <summary>Something that the person at the panel should read.</summary>
internal sealed class Problem(string text) : Exception(text);

/// <summary>All servers of the host. docs/reference/control-panel.md, "Several servers"</summary>
internal abstract class Fleet : IDisposable
{
    /// <summary>What everything is called while there is only one server.</summary>
    internal const string First = "main";
    /// <summary>"servers", each with "id", "name", "state" and "machine", and what else Amazon's side tells about them. "can" says whether servers can be made and removed.</summary>
    internal abstract Task<JsonObject> ListAsync(CancellationToken stop);
    internal abstract Task<JsonObject> OrderAsync(JsonObject order, CancellationToken stop);
    internal abstract Machine Of(string id);
    /// <summary>The credit that is left and until when, or null.</summary>
    internal abstract Task<object?> CreditAsync(CancellationToken stop);
    public virtual void Dispose() { }
}

/// <summary>How the panel reaches one server.</summary>
internal abstract class Machine
{
    /// <summary>Runs the program on the server and returns what it printed.</summary>
    protected abstract Task<string> RunAsync(string verb, string data, CancellationToken stop);
    /// <summary>Whether the rented machine itself is on: "running", "stopped" or something between.</summary>
    internal abstract Task<string> PowerAsync(CancellationToken stop);
    internal abstract Task SwitchAsync(bool on, CancellationToken stop);
    /// <summary>Puts a file into the private storage. The panel may only write under panel-builds and setups there, and read nothing.</summary>
    internal abstract Task UploadAsync(string file, string key, Action<int> percent, CancellationToken stop);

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
internal sealed class HostedFleet : Fleet
{
    /// <summary>Makes and removes servers within limits of its own, so that a stolen key cannot rent more. Belongs to tools/hosting.</summary>
    private const string Function = "eq-servers";
    private readonly AmazonEC2Client _computers;
    private readonly AmazonSimpleSystemsManagementClient _orders;
    private readonly AmazonS3Client _storage;
    private readonly AmazonFreeTierClient _credit;
    private readonly AmazonLambdaClient _function;

    internal HostedFleet(string id, string secret)
    {
        var key = new BasicAWSCredentials(id, secret);
        var place = RegionEndpoint.USEast2;
        (_computers, _orders, _storage) = (new(key, place), new(key, place), new(key, place));
        _credit = new(key, RegionEndpoint.USEast1);
        _function = new(key, place);
    }

    internal static async Task<T> TryAsync<T>(Func<Task<T>> what)
    {
        try { return await what(); }
        catch (AmazonServiceException ex) when (ex.ErrorCode is "InvalidClientTokenId" or "UnrecognizedClientException" or "SignatureDoesNotMatch" or "AuthFailure" or "InvalidAccessKeyId")
        { throw new Problem("Amazon does not accept this key. Check that both parts were copied whole, or make a new one."); }
        catch (AmazonServiceException ex) when (ex.ErrorCode is "InvalidInstanceId" or "InvalidInstanceIdException" or "TargetNotConnected")
        { throw new Problem("The machine is on but does not take orders yet. That can take a minute after it starts."); }
        catch (AmazonServiceException ex) { throw new Problem($"Amazon says: {ex.Message}"); }
        catch (Exception ex) when (ex is HttpRequestException or AmazonClientException) { throw new Problem("Amazon cannot be reached. Is this computer on the internet?"); }
    }

    /// <summary>The machines as Amazon sees them right now.</summary>
    internal Task<List<(string Id, string Machine, string State, string Owner)>> MachinesAsync(CancellationToken stop) => TryAsync(async () =>
    {
        var all = await _computers.DescribeInstancesAsync(new DescribeInstancesRequest { Filters = [new("tag:eq", ["server"]), new("instance-state-name", ["pending", "running", "stopping", "stopped"])] }, stop);
        return (all.Reservations ?? []).SelectMany(r => r.Instances.Select(i => (i.Tags?.FirstOrDefault(t => t.Key == "eq-id")?.Value ?? First, i.InstanceId, i.State.Name.Value, r.OwnerId))).ToList();
    });

    private static string State(string amazon) => amazon switch { "running" => "on", "stopped" => "off", "pending" => "starting", _ => amazon };

    internal override async Task<JsonObject> ListAsync(CancellationToken stop)
    {
        try
        {
            var all = await OrderAsync(new JsonObject { ["verb"] = "list" }, stop);
            all["can"] = true;
            return all;
        }
        // The panel runs the servers that there are, also while that function is missing or broken.
        catch (Problem)
        {
            var servers = (await MachinesAsync(stop)).Select(m => (JsonNode)new JsonObject { ["id"] = m.Id, ["name"] = m.Id, ["state"] = State(m.State), ["machine"] = m.Machine });
            return new JsonObject { ["servers"] = new JsonArray([.. servers]), ["can"] = false };
        }
    }

    internal override Task<JsonObject> OrderAsync(JsonObject order, CancellationToken stop) => TryAsync(async () =>
    {
        var answer = await _function.InvokeAsync(new InvokeRequest { FunctionName = Function, Payload = order.ToJsonString() }, stop);
        var said = await JsonNode.ParseAsync(answer.Payload, cancellationToken: stop) as JsonObject ?? throw new Problem("Amazon gave no answer about the servers.");
        if (!string.IsNullOrEmpty(answer.FunctionError)) throw new Problem("Amazon could not do that: " + said["errorMessage"]);
        return said["ok"]?.GetValue<bool>() == true ? said : throw new Problem(said["text"]?.GetValue<string>() ?? "Amazon could not do that.");
    });

    internal override Machine Of(string id) => new Hosted(this, id, _computers, _orders, _storage);

    internal override Task<object?> CreditAsync(CancellationToken stop) => TryAsync<object?>(async () =>
    {
        var plan = await _credit.GetAccountPlanStateAsync(new(), stop);
        return new { left = plan.AccountPlanRemainingCredits?.Amount, until = plan.AccountPlanExpirationDate };
    });

    public override void Dispose() { _computers.Dispose(); _orders.Dispose(); _storage.Dispose(); _credit.Dispose(); _function.Dispose(); }
}

internal sealed class Hosted(HostedFleet fleet, string server, AmazonEC2Client _computers, AmazonSimpleSystemsManagementClient _orders, AmazonS3Client _storage) : Machine
{
    private const string Document = "eq-control";
    private string? _id, _bucket;
    private static Task<T> TryAsync<T>(Func<Task<T>> what) => HostedFleet.TryAsync(what);

    internal override async Task<string> PowerAsync(CancellationToken stop)
    {
        var all = await fleet.MachinesAsync(stop);
        if (all.Count == 0) throw new Problem("There is no server in this Amazon account.");
        if (all.FirstOrDefault(m => m.Id == server) is not { Machine: not null } found) throw new Problem("This server is gone. Choose another one.");
        (_id, _bucket) = (found.Machine, "eq-server-" + found.Owner);
        return found.State;
    }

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

    internal override Task UploadAsync(string file, string key, Action<int> percent, CancellationToken stop) => TryAsync<object?>(async () =>
    {
        await IdAsync(stop);
        var request = new TransferUtilityUploadRequest { BucketName = _bucket, Key = key, FilePath = file };
        request.UploadProgressEvent += (_, e) => percent(e.PercentDone);
        using var transfer = new TransferUtility(_storage);
        await transfer.UploadAsync(request, stop);
        return null;
    });
}

/// <summary>For checks: servers on this computer, and an Amazon that is made up. EQ_PANEL_LOCAL names a script that takes the verb, the data and the server, and a folder for uploads after a "|".</summary>
internal sealed class NearbyFleet(string script, string uploads) : Fleet
{
    private readonly List<JsonObject> _servers = [Entry(First, "CampCheck", "on"), Entry("beta", "Beta", "off")];
    private readonly List<JsonObject> _removed = [];

    private static JsonObject Entry(string id, string name, string state) => new() { ["id"] = id, ["name"] = name, ["state"] = state, ["type"] = "t3.small", ["address"] = "10.0.0." + (id == First ? 1 : 1 + id.Length), ["monthlyOn"] = 20.8, ["monthlyOff"] = 5.6 };

    internal override Task<JsonObject> ListAsync(CancellationToken stop)
    {
        lock (_servers) return Task.FromResult(new JsonObject { ["servers"] = new JsonArray([.. _servers.Select(s => s.DeepClone())]), ["removed"] = new JsonArray([.. _removed.Select(s => s.DeepClone())]), ["most"] = 3, ["newMonthlyOn"] = 20.8, ["newMonthlyOff"] = 5.6, ["can"] = true });
    }

    internal override Task<JsonObject> OrderAsync(JsonObject order, CancellationToken stop)
    {
        string id = order["id"]!.GetValue<string>();
        lock (_servers)
        {
            if (order["verb"]!.GetValue<string>() == "create")
            {
                if (_servers.Count >= 3) throw new Problem("There can be three servers at most.");
                if (_servers.Any(s => s["id"]!.GetValue<string>() == id)) throw new Problem("There is a server with that short name already.");
                var made = Entry(id, order["name"]!.GetValue<string>(), "creating");
                _servers.Add(made);
                Later(() => made["state"] = "on");
            }
            else
            {
                var gone = _servers.First(s => s["id"]!.GetValue<string>() == id);
                gone["state"] = "removing";
                Later(() => { _servers.Remove(gone); _removed.Add(new JsonObject { ["key"] = id + "-1", ["id"] = id, ["name"] = gone["name"]!.DeepClone(), ["when"] = DateTime.UtcNow.ToString("O") }); });
            }
        }
        return Task.FromResult(new JsonObject());
    }

    private void Later(Action what) => Task.Run(async () => { await Task.Delay(6000); lock (_servers) what(); });

    internal override Machine Of(string id) => new Nearby(script, uploads, id, () => { lock (_servers) return _servers.FirstOrDefault(s => s["id"]!.GetValue<string>() == id); });
    internal override Task<object?> CreditAsync(CancellationToken stop) => Task.FromResult<object?>(new { left = 97.4, until = new DateTime(2027, 6, 30, 0, 0, 0, DateTimeKind.Utc) });
}

internal sealed class Nearby(string script, string uploads, string server, Func<JsonObject?> entry) : Machine
{
    protected override async Task<string> RunAsync(string verb, string data, CancellationToken stop)
    {
        using var run = Process.Start(new ProcessStartInfo(script, [verb, data, server]) { RedirectStandardOutput = true, RedirectStandardError = true })!;
        return await run.StandardOutput.ReadToEndAsync(stop);
    }
    internal override Task<string> PowerAsync(CancellationToken stop) => Task.FromResult(entry()?["state"]?.GetValue<string>() switch { "on" => "running", "off" => "stopped", null => throw new Problem("This server is gone. Choose another one."), _ => "pending" });
    internal override Task SwitchAsync(bool on, CancellationToken stop) { entry()!["state"] = on ? "on" : "off"; return Task.CompletedTask; }
    internal override Task UploadAsync(string file, string key, Action<int> percent, CancellationToken stop)
    {
        // The setups go beside the folder with the builds.
        string place = key.StartsWith("setups/") ? Path.Combine(Path.GetDirectoryName(uploads)!, key) : Path.Combine(uploads, Path.GetFileName(key));
        if (!Directory.Exists(Path.GetDirectoryName(place))) throw new Problem("Amazon refuses this.");
        File.Copy(file, place, true);
        percent(100);
        return Task.CompletedTask;
    }
}
