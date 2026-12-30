using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace CampCheck.Net;

/// <summary>
/// The page where the host opens and closes expansions and decides about player killing, in a browser on the server's own computer. It listens on the loopback address
/// only, so nobody else in the network can reach it. A page of another site that the host has open cannot use it either: requests must
/// be addressed to this computer, and changes must come from the page itself.
/// </summary>
/// <param name="report">The text of a report about cheating.</param>
/// <param name="choices">What can be set, by the path of the request: which numbers there are, what to say to others, and what to do.</param>
/// <param name="texts">What can be written, with what is wrong with it.</param>
/// <param name="panel">For the control panel: who is here, as JSON.</param>
/// <param name="command">Runs one of the host's commands and returns what it said.</param>
internal sealed class HostPage(Func<string> state, Dictionary<string, (Func<int, bool> Exists, string Problem, Action<int> Choose)> choices,
    Dictionary<string, (Func<string, string?> Problem, Action<string> Write)>? texts = null, Func<int, string?>? report = null,
    Func<string>? panel = null, Func<string, string>? command = null) : IDisposable
{
    private const int MostTries = 20, MostBytes = 16384, Seconds = 5;
    private readonly CancellationTokenSource _end = new();
    private readonly SemaphoreSlim _guests = new(8);
    private TcpListener? _listener;
    private int _port;

    internal string Address => $"http://127.0.0.1:{_port}/";

    /// <summary>Opens the page on this port or one of the next. False when all are taken.</summary>
    internal bool Start(int port)
    {
        for (int i = 0; i < MostTries && port + i < 65536; i++)
        {
            var listener = new TcpListener(IPAddress.Loopback, port + i);
            try { listener.Start(); }
            catch (SocketException) { continue; }
            (_listener, _port) = (listener, port + i);
            _ = Task.Run(ListenAsync);
            return true;
        }
        return false;
    }

    private async Task ListenAsync()
    {
        while (!_end.IsCancellationRequested)
        {
            try
            {
                var guest = await _listener!.AcceptTcpClientAsync(_end.Token);
                await _guests.WaitAsync(_end.Token);
                _ = Task.Run(async () => { try { await ServeAsync(guest); } finally { guest.Dispose(); _guests.Release(); } });
            }
            catch (Exception ex) when (ex is OperationCanceledException or ObjectDisposedException) { return; }
            catch (SocketException) { }
        }
    }

    private async Task ServeAsync(TcpClient guest)
    {
        using var limit = CancellationTokenSource.CreateLinkedTokenSource(_end.Token);
        limit.CancelAfter(TimeSpan.FromSeconds(Seconds));
        try
        {
            var stream = guest.GetStream();
            var data = new byte[MostBytes];
            int length = 0, head;
            while ((head = data.AsSpan(0, length).IndexOf("\r\n\r\n"u8)) < 0)
            {
                if (length == data.Length) return;
                int n = await stream.ReadAsync(data.AsMemory(length), limit.Token);
                if (n == 0) return;
                length += n;
            }
            string[] lines = Encoding.ASCII.GetString(data, 0, head).Split("\r\n");
            string Header(string name) => lines.Skip(1).FirstOrDefault(l => l.StartsWith(name + ":", StringComparison.OrdinalIgnoreCase))?[(name.Length + 1)..].Trim() ?? "";
            int body = head + 4, end = body + (int.TryParse(Header("Content-Length"), out int size) && size >= 0 ? size : 0);
            if (end > data.Length) return;
            while (length < end)
            {
                int n = await stream.ReadAsync(data.AsMemory(length, end - length), limit.Token);
                if (n == 0) return;
                length += n;
            }
            var (status, type, text) = Answer(lines[0], Header("Host"), Header("Origin"), Encoding.UTF8.GetString(data, body, end - body));
            byte[] sent = Encoding.UTF8.GetBytes(text);
            await stream.WriteAsync(Encoding.ASCII.GetBytes($"HTTP/1.1 {status}\r\nContent-Type: {type}; charset=utf-8\r\nContent-Length: {sent.Length}\r\nCache-Control: no-store\r\n"
                + "X-Frame-Options: DENY\r\nX-Content-Type-Options: nosniff\r\nConnection: close\r\n\r\n"), limit.Token);
            await stream.WriteAsync(sent, limit.Token);
        }
        catch (Exception ex) when (ex is IOException or OperationCanceledException or ObjectDisposedException) { }
    }

    private (string Status, string Type, string Text) Answer(string request, string host, string origin, string body)
    {
        const string plain = "text/plain";
        string[] names = [$"127.0.0.1:{_port}", $"localhost:{_port}"];
        if (!names.Contains(host, StringComparer.OrdinalIgnoreCase)) return ("403 Forbidden", plain, "Open this page on the server's own computer.");
        switch (request.Split(' '))
        {
            case ["GET", "/", _]: return ("200 OK", "text/html", Page.Value);
            case ["GET", "/state", _]: return ("200 OK", "application/json", state());
            case ["GET", "/panel", _] when panel != null: return panel() is { Length: > 0 } all ? ("200 OK", "application/json", all) : ("503 Service Unavailable", plain, "The server is busy.");
            case ["POST", "/command", _] when command != null:
                if (!origin.Equals("http://" + host, StringComparison.OrdinalIgnoreCase)) return ("403 Forbidden", plain, "Use the page itself.");
                string line;
                try { line = (JsonSerializer.Deserialize<string>(body) ?? "").Trim(); }
                catch (JsonException) { return ("400 Bad Request", plain, "That is not text."); }
                if (line.Length is 0 or > 1000 || line.Any(char.IsControl)) return ("400 Bad Request", plain, "That is not a command.");
                return ("200 OK", plain, command(line));
            case ["GET", var place, _] when place.StartsWith("/report/") && int.TryParse(place[8..], out int number) && report?.Invoke(number) is { } text: return ("200 OK", plain, text);
            case ["POST", var path, _] when choices.TryGetValue(path, out var choice):
                if (!origin.Equals("http://" + host, StringComparison.OrdinalIgnoreCase)) return ("403 Forbidden", plain, "Use the page itself.");
                int chosen;
                try { chosen = JsonSerializer.Deserialize<int>(body); }
                catch (JsonException) { return ("400 Bad Request", plain, "That is not a number."); }
                if (!choice.Exists(chosen)) return ("400 Bad Request", plain, choice.Problem);
                choice.Choose(chosen);
                return ("200 OK", "application/json", state());
            case ["POST", var path, _] when texts != null && texts.TryGetValue(path, out var text):
                if (!origin.Equals("http://" + host, StringComparison.OrdinalIgnoreCase)) return ("403 Forbidden", plain, "Use the page itself.");
                string written;
                try { written = (JsonSerializer.Deserialize<string>(body) ?? "").Trim(); }
                catch (JsonException) { return ("400 Bad Request", plain, "That is not text."); }
                if (text.Problem(written) is { } problem) return ("400 Bad Request", plain, problem);
                text.Write(written);
                return ("200 OK", "application/json", state());
            default: return ("404 Not Found", plain, "There is nothing here.");
        }
    }

    private static readonly Lazy<string> Page = new(() =>
    {
        using var stream = typeof(HostPage).Assembly.GetManifestResourceStream("HostPage.html") ?? throw new InvalidOperationException("HostPage.html is not embedded");
        return new StreamReader(stream, Encoding.UTF8).ReadToEnd();
    });

    public void Dispose()
    {
        _end.Cancel();
        _listener?.Stop();
    }
}
