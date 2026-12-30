using System.Buffers.Binary;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;

namespace CampCheck.Net;

/// <summary>So much at once, and so much more with every second.</summary>
internal sealed class Allowance(double most, double perSecond)
{
    private double _left = most, _at = double.NaN;

    /// <summary>False when there is not enough left. Then nothing is taken.</summary>
    internal bool Take(double much, double now)
    {
        Fill(now);
        if (_left < much) return false;
        _left -= much;
        return true;
    }

    /// <summary>For what has already been spent. False once it was too much.</summary>
    internal bool Spend(double much, double now)
    {
        Fill(now);
        _left -= much;
        return _left >= 0;
    }

    /// <summary>How much of it is left, from 1 down to 0.</summary>
    internal double Share => Math.Clamp(_left / most, 0, 1);

    internal bool IsFull(double now) { Fill(now); return _left >= most; }

    private void Fill(double now)
    {
        if (!double.IsNaN(_at)) _left = Math.Min(most, _left + Math.Max(0, now - _at) * perSecond);
        _at = now;
    }
}

/// <summary>
/// Stands at the server's port, before the network library, which has no limits of its own that would stop a stranger. It passes packets on to
/// the library, which listens on this computer only. Whoever does not begin as the game does gets no answer at all. Whoever does has to show
/// first that they are at the address they give, so nobody can use this server against somebody else or fill it from invented addresses.
/// Packets over a limit are dropped, which an honest game makes up for by sending them again. docs/reference/server-attacks.md.
/// </summary>
internal sealed class Gate : IDisposable
{
    // Estimates, far above what tools/dev/stress.py and the checks have measured. docs/reference/server-attacks.md has the numbers.
    /// <summary>Connections from one address that have not logged in. A household may log in all at once, and the list of servers asks too.</summary>
    internal const int StrangersEach = 12;
    private const int StrangersAll = 200;
    private const double NewEach = 40, NewEachPerSecond = 1, NewAll = 100, NewAllPerSecond = 20;
    /// <summary>A handshake and a login need about 5 KB.</summary>
    private const int StrangerBytes = 48 * 1024;
    /// <summary>Until then they have to be connected. The server ends those who then do not log in.</summary>
    private const double StrangerSeconds = 25;
    private const double PacketsAtOnce = 6000, PacketsPerSecond = 1000, BytesAtOnce = 6 << 20, BytesPerSecond = 384 * 1024;
    private const double QuietSeconds = 60, LingerSeconds = 3;
    private const double CookieSeconds = 30, CookiesPerSecond = 2000;
    private const int LargestPacket = 2048, SmallestHello = 60, CookieLength = 16;

    /// <summary>One connection of one player.</summary>
    internal sealed class Flow(SocketAddress from, string address, string network, Socket inner, double now)
    {
        internal readonly SocketAddress From = from;
        internal readonly string Address = address, Network = network;
        internal readonly Socket Inner = inner;
        internal readonly double Since = now;
        internal readonly Allowance Packets = new(PacketsAtOnce, PacketsPerSecond), Bytes = new(BytesAtOnce, BytesPerSecond);
        internal double Heard = now;
        internal long In, Out;
        /// <summary>Has logged in.</summary>
        internal volatile bool Known;
        /// <summary>The network library has a connection for it.</summary>
        internal volatile bool Met;
        internal volatile bool Ended;
        internal double EndAt = double.MaxValue;
    }

    private readonly Socket _outer;
    private readonly int _innerPort;
    private readonly Dictionary<SocketAddress, Flow> _flows = new();
    private readonly ConcurrentDictionary<int, Flow> _byPort = new();
    private readonly Dictionary<string, Allowance> _begun = new();
    private readonly Allowance _allBegun = new(NewAll, NewAllPerSecond), _knownBegun = new(NewAll, NewAllPerSecond), _cookies = new(CookiesPerSecond, CookiesPerSecond);
    /// <summary>Where somebody has logged in from before. A flood of strangers does not take their places.</summary>
    private readonly ConcurrentDictionary<string, bool> _familiar = new();
    private readonly ConcurrentDictionary<string, bool> _blocked = new();
    private readonly byte[] _secret = RandomNumberGenerator.GetBytes(32);
    private readonly Stopwatch _clock = Stopwatch.StartNew();
    private readonly object _lock = new();
    private volatile bool _closed;
    private double _nextSweep;
    private long _in, _out, _dropped, _turned;
    private readonly double[] _peak = new double[2];
    private double _least = 1;

    /// <summary>For the checks, which attack from this computer.</summary>
    private static readonly bool IsStrict = Environment.GetEnvironmentVariable("CAMPCHECK_GATE_STRICT") == "1";

    private double Now => _clock.Elapsed.TotalSeconds;

    private Gate(Socket outer, int innerPort) => (_outer, _innerPort) = (outer, innerPort);

    /// <summary>Opens the port. A SocketException says that it is taken.</summary>
    /// <param name="innerPort">Where the network library listens on this computer.</param>
    internal static Gate Open(int port, bool here, int innerPort)
    {
        Socket outer;
        if (!here && Socket.OSSupportsIPv6)
        {
            try
            {
                outer = new Socket(AddressFamily.InterNetworkV6, SocketType.Dgram, ProtocolType.Udp) { DualMode = true };
                Bind(outer, new IPEndPoint(IPAddress.IPv6Any, port));
            }
            // A computer that knows the new addresses but has them turned off.
            catch (SocketException ex) when (ex.SocketErrorCode != SocketError.AddressAlreadyInUse) { outer = Old(port, IPAddress.Any); }
        }
        else outer = Old(port, here ? IPAddress.Loopback : IPAddress.Any);
        var gate = new Gate(outer, innerPort);
        new Thread(gate.Listen) { IsBackground = true, Name = "Gate" }.Start();
        return gate;
    }

    private static Socket Old(int port, IPAddress at)
    {
        var socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
        Bind(socket, new IPEndPoint(at, port));
        return socket;
    }

    private static void Bind(Socket socket, IPEndPoint at)
    {
        Tune(socket);
        try { socket.Bind(at); }
        catch { socket.Dispose(); throw; }
    }

    private static void Tune(Socket socket)
    {
        socket.ReceiveBufferSize = socket.SendBufferSize = 1 << 20;
        // Windows otherwise reports that some earlier packet found nobody, as an error of the next one.
        const int noResets = -1744830452;
        if (OperatingSystem.IsWindows()) socket.IOControl(noResets, [0, 0, 0, 0], null);
    }

    // ------------------------------------------------------------------------------------------------ for the server. Any thread.

    /// <summary>Who is behind a connection of the network library, by the port that it sees.</summary>
    internal Flow? Of(int port) => _byPort.GetValueOrDefault(port);

    internal void Meet(Flow flow) => flow.Met = true;

    internal void LoggedIn(Flow flow)
    {
        flow.Known = true;
        _familiar[flow.Network] = true;
    }

    internal void Familiar(string address) { if (NetworkOf(address) is { Length: > 0 } network) _familiar[network] = true; }
    internal bool IsFamiliar(string address) => _familiar.ContainsKey(NetworkOf(address));

    /// <summary>The connection is over. The last words still go out.</summary>
    internal void End(Flow flow) { lock (_lock) if (!flow.Ended) { flow.Ended = true; flow.EndAt = Now + LingerSeconds; } }

    /// <summary>Nothing from that address gets in any more.</summary>
    internal void Block(string address, bool blocked)
    {
        if (!blocked) { _blocked.TryRemove(NetworkOf(address), out _); return; }
        _blocked[NetworkOf(address)] = true;
    }

    /// <summary>For the command load.</summary>
    internal string Tell()
    {
        lock (_lock)
        {
            string text = $"{_flows.Count} at the gate, {_flows.Values.Count(f => !f.Known)} of them not logged in; {_in >> 20} MB in and {_out >> 20} MB out since the start; {_turned} turned away, {_dropped} packets dropped; "
                + $"the busiest player sent {_peak[0]:0} packets and {_peak[1] / 1024:0} KB in a second and had {_least:0%} of the limit left";
            (_peak[0], _peak[1], _least) = (0, 0, 1);
            return text;
        }
    }

    /// <summary>One home. Providers give each a whole block of the new, long addresses.</summary>
    internal static string NetworkOf(string address)
    {
        if (!IPAddress.TryParse(address, out var ip)) return address;
        if (ip.IsIPv4MappedToIPv6) ip = ip.MapToIPv4();
        return ip.AddressFamily == AddressFamily.InterNetwork ? ip.ToString() : Convert.ToHexString(ip.GetAddressBytes().AsSpan(0, 8));
    }

    // ------------------------------------------------------------------------------------------------ in

    private void Listen()
    {
        byte[] data = GC.AllocateUninitializedArray<byte>(LargestPacket);
        var from = new SocketAddress(_outer.AddressFamily);
        while (!_closed)
        {
            try
            {
                // Wakes now and then to look for connections that are over.
                if (_outer.Poll(200_000, SelectMode.SelectRead))
                {
                    int length = _outer.ReceiveFrom(data, SocketFlags.None, from);
                    Take(data.AsSpan(0, length), from);
                }
                double now = Now;
                if (now >= _nextSweep) { _nextSweep = now + 1; Sweep(now); }
            }
            // One that is larger than the game's, or a network that is gone for a moment. The door stays open.
            catch (SocketException) { Interlocked.Increment(ref _dropped); }
            catch (ObjectDisposedException) { return; }
            catch (Exception ex) { Godot.GD.PushError($"The gate stumbled: {ex}"); }
        }
    }

    private void Take(ReadOnlySpan<byte> data, SocketAddress from)
    {
        double now = Now;
        Flow? flow;
        lock (_lock)
        {
            if (!_flows.TryGetValue(from, out flow))
            {
                flow = Admit(data, from, now);
                if (flow == null) return;
            }
            if (flow.Ended) { _dropped++; return; }
            if (!flow.Known && flow.In + data.Length > StrangerBytes || !flow.Packets.Take(1, now) || !flow.Bytes.Take(data.Length, now)) { _dropped++; return; }
            flow.Heard = now;
            flow.In += data.Length;
            _in += data.Length;
            Count(flow, data.Length, now);
            _least = Math.Min(_least, Math.Min(flow.Packets.Share, flow.Bytes.Share));
        }
        flow.Inner.Send(data, SocketFlags.None, out _);
    }

    private readonly Dictionary<Flow, (double From, int Packets, int Bytes)> _seconds = new();

    private void Count(Flow flow, int length, double now)
    {
        var (from, packets, bytes) = _seconds.GetValueOrDefault(flow, (now, 0, 0));
        if (now - from >= 1)
        {
            (_peak[0], _peak[1]) = (Math.Max(_peak[0], packets / (now - from)), Math.Max(_peak[1], bytes / (now - from)));
            (from, packets, bytes) = (now, 0, 0);
        }
        _seconds[flow] = (from, packets + 1, bytes + length);
    }

    /// <summary>Somebody new. Null when they do not get in, or not yet.</summary>
    private Flow? Admit(ReadOnlySpan<byte> data, SocketAddress from, double now)
    {
        if (!ReadHello(data, out var cookie)) { _dropped++; return null; }
        if (cookie.Length != CookieLength || !IsOurs(cookie, from, now))
        {
            // The answer is shorter than the question, and nothing is kept.
            if (_cookies.Take(1, now)) SendCookie(data, from, now);
            return null;
        }
        var end = (IPEndPoint)new IPEndPoint(_outer.AddressFamily == AddressFamily.InterNetworkV6 ? IPAddress.IPv6Any : IPAddress.Any, 0).Create(from);
        string address = (end.Address.IsIPv4MappedToIPv6 ? end.Address.MapToIPv4() : end.Address).ToString(), network = NetworkOf(address);
        bool familiar = _familiar.ContainsKey(network);
        if (_blocked.ContainsKey(network)) { _turned++; return null; }
        int strangers = 0, here = 0;
        foreach (var other in _flows.Values)
        {
            if (other.Known || other.Ended) continue;
            if (!_familiar.ContainsKey(other.Network)) strangers++;
            if (other.Network == network) here++;
        }
        // This computer itself. Test games come from there by the hundred.
        bool free = IPAddress.IsLoopback(IPAddress.Parse(address)) && !IsStrict;
        if (!free && (here >= StrangersEach || !familiar && strangers >= StrangersAll)) { _turned++; return null; }
        if (!_begun.TryGetValue(network, out var begun)) _begun[network] = begun = new(NewEach, NewEachPerSecond);
        if (!free && (!begun.Take(1, now) || !(familiar ? _knownBegun : _allBegun).Take(1, now))) { _turned++; return null; }

        var inner = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
        try
        {
            Tune(inner);
            inner.Bind(new IPEndPoint(IPAddress.Loopback, 0));
            inner.Connect(IPAddress.Loopback, _innerPort);
        }
        catch { inner.Dispose(); throw; }
        var copy = new SocketAddress(from.Family, from.Size);
        from.Buffer.Span[..from.Size].CopyTo(copy.Buffer.Span);
        var flow = new Flow(copy, address, network, inner, now);
        _flows[copy] = _byPort[((IPEndPoint)inner.LocalEndPoint!).Port] = flow;
        _ = AnswerAsync(flow);
        return flow;
    }

    // ------------------------------------------------------------------------------------------------ out

    private async Task AnswerAsync(Flow flow)
    {
        byte[] data = new byte[LargestPacket];
        while (true)
        {
            try
            {
                int length = await flow.Inner.ReceiveAsync(data.AsMemory(), SocketFlags.None).ConfigureAwait(false);
                Interlocked.Add(ref flow.Out, length);
                Interlocked.Add(ref _out, length);
                _outer.SendTo(data.AsSpan(0, length), SocketFlags.None, flow.From);
            }
            catch (ObjectDisposedException) { return; }
            catch (SocketException) when (!_closed && !flow.Ended)
            {
                // No way to them right now, or the network library is just closing. Not in a tight circle.
                await Task.Delay(5).ConfigureAwait(false);
            }
            catch (SocketException) { return; }
        }
    }

    // ------------------------------------------------------------------------------------------------ the end

    private void Sweep(double now)
    {
        List<Flow> over = [];
        lock (_lock)
        {
            foreach (var flow in _flows.Values)
            {
                if (!flow.Ended && (now - flow.Heard > QuietSeconds || !flow.Met && now - flow.Since > StrangerSeconds)) (flow.Ended, flow.EndAt) = (true, now);
                if (now >= flow.EndAt) over.Add(flow);
            }
            foreach (var flow in over)
            {
                _flows.Remove(flow.From);
                _seconds.Remove(flow);
                _byPort.TryRemove(((IPEndPoint)flow.Inner.LocalEndPoint!).Port, out _);
                flow.Inner.Dispose();
            }
            foreach (string network in _begun.Where(b => b.Value.IsFull(now)).Select(b => b.Key).ToList()) _begun.Remove(network);
        }
    }

    public void Dispose()
    {
        _closed = true;
        _outer.Dispose();
        lock (_lock)
        {
            foreach (var flow in _flows.Values) { flow.Ended = true; flow.Inner.Dispose(); }
            _flows.Clear();
        }
    }

    // ------------------------------------------------------------------------------------------------ the first words of DTLS (RFC 6347, 4.2.1)

    // Record: kind, version (2), epoch (2), number (6), length (2). Handshake: kind, length (3), number (2), offset (3), part (3).
    // Hello: version (2), random (32), session, cookie.
    private const int Head = 13, HandshakeHead = 12, SessionAt = Head + HandshakeHead + 34;

    /// <summary>Whether this is how a game begins to talk, and the cookie in it.</summary>
    internal static bool ReadHello(ReadOnlySpan<byte> data, out ReadOnlySpan<byte> cookie)
    {
        cookie = default;
        if (data.Length < SmallestHello || data[0] != 22 || data[1] != 0xfe || data[3] != 0 || data[4] != 0 || data[Head] != 1) return false;
        int record = BinaryPrimitives.ReadUInt16BigEndian(data[11..]), whole = data[14] << 16 | data[15] << 8 | data[16], offset = data[19] << 16 | data[20] << 8 | data[21], part = data[22] << 16 | data[23] << 8 | data[24];
        if (record + Head > data.Length || offset != 0 || part != whole || part + HandshakeHead > record) return false;
        int at = SessionAt + 1 + data[SessionAt];
        if (at >= Head + record || at + 1 + data[at] > Head + record) return false;
        cookie = data.Slice(at + 1, data[at]);
        return true;
    }

    private void MakeCookie(SocketAddress from, long time, Span<byte> into)
    {
        Span<byte> text = stackalloc byte[from.Size + 8], hash = stackalloc byte[32];
        from.Buffer.Span[..from.Size].CopyTo(text);
        BinaryPrimitives.WriteInt64LittleEndian(text[from.Size..], time);
        HMACSHA256.HashData(_secret, text, hash);
        hash[..CookieLength].CopyTo(into);
    }

    private bool IsOurs(ReadOnlySpan<byte> cookie, SocketAddress from, double now)
    {
        Span<byte> right = stackalloc byte[CookieLength];
        for (int age = 0; age < 2; age++)
        {
            MakeCookie(from, (long)(now / CookieSeconds) - age, right);
            if (CryptographicOperations.FixedTimeEquals(right, cookie)) return true;
        }
        return false;
    }

    private void SendCookie(ReadOnlySpan<byte> hello, SocketAddress from, double now)
    {
        const int body = 3 + CookieLength;
        Span<byte> answer = stackalloc byte[Head + HandshakeHead + body];
        answer.Clear();
        (answer[0], answer[1], answer[2]) = (22, 0xfe, 0xff);
        hello.Slice(5, 6).CopyTo(answer[5..]);
        answer[12] = HandshakeHead + body;
        (answer[13], answer[16], answer[24]) = (3, body, body);
        hello.Slice(17, 2).CopyTo(answer[17..]);
        (answer[25], answer[26], answer[27]) = (0xfe, 0xff, CookieLength);
        MakeCookie(from, (long)(now / CookieSeconds), answer[28..]);
        _outer.SendTo(answer, SocketFlags.None, from);
    }
}
