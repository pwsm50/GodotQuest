using System.Collections.Concurrent;
using System.Diagnostics;
using System.Text.Json;
using CampCheck.Game;
using CampCheck.Game.Content;
using Godot;

namespace CampCheck.Net;

/// <summary>A server the player knows, kept in online.json. Passwords are never kept.</summary>
internal sealed class KnownServer
{
    public string Name { get; set; } = "";
    public string Address { get; set; } = "";
    public int Port { get; set; } = Wire.DefaultPort;
    public string Account { get; set; } = "";
    /// <summary>From the first visit. After that no other server can pretend to be this one.</summary>
    public string Certificate { get; set; } = "";
    /// <summary>The account belongs to a common login, which alone decides whether the player sees this server.</summary>
    public bool Common { get; set; }

    internal string Where => Port == Wire.DefaultPort ? Address : $"{Address}:{Port}";

    internal static string Folder => CharacterSave.TestFolder ?? UserFolder.Root;

    internal static List<KnownServer> Read()
    {
        try
        {
            string path = Path.Combine(Folder, "online.json");
            if (File.Exists(path)) return JsonSerializer.Deserialize<List<KnownServer>>(File.ReadAllText(path)) ?? [];
        }
        catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException) { GD.PushWarning("The list of servers could not be read: " + ex.Message); }
        return [];
    }

    /// <summary>Puts this server at the top of the list.</summary>
    internal void Remember()
    {
        var all = Read();
        all.RemoveAll(s => s.Address.Equals(Address, StringComparison.OrdinalIgnoreCase) && s.Port == Port);
        all.Insert(0, this);
        WorldSave.Store(Folder, "online", JsonSerializer.Serialize(all));
    }

    internal void Forget()
    {
        var all = Read();
        all.RemoveAll(s => s.Where.Equals(Where, StringComparison.OrdinalIgnoreCase));
        WorldSave.Store(Folder, "online", JsonSerializer.Serialize(all));
    }

    /// <summary>Splits "name:port". The port may be missing.</summary>
    internal static (string Address, int Port)? Split(string where)
    {
        where = where.Trim();
        int colon = where.LastIndexOf(':');
        if (colon >= 0 && where.IndexOf(':') == colon)
            return int.TryParse(where[(colon + 1)..], out int port) && port is > 0 and < 65536 && colon > 0 ? (where[..colon].Trim(), port) : null;
        return where.Length > 0 && !where.Any(char.IsWhiteSpace) ? (where, Wire.DefaultPort) : null;
    }
}

/// <summary>
/// The server that the setup file came with: server.txt beside the game, written by whoever made the setup. Players then only
/// choose an account name and a password. docs/reference/packaging.md.
/// </summary>
internal sealed record HandedServer(string Where, string JoinPassword, string Name)
{
    internal static HandedServer? Read()
    {
        string path = System.Environment.GetEnvironmentVariable("CAMP_CHECK_SERVER_FILE") ?? (EqTools.Packaged ? Path.Combine(Path.GetDirectoryName(OS.GetExecutablePath())!, "server.txt") : "");
        try
        {
            if (!File.Exists(path)) return null;
            var lines = File.ReadAllLines(path).Select(l => l.Split('=', 2, StringSplitOptions.TrimEntries)).Where(l => l.Length == 2 && !l[0].StartsWith('#'))
                .GroupBy(l => l[0].ToLowerInvariant()).ToDictionary(g => g.Key, g => g.Last()[1]);
            string where = lines.GetValueOrDefault("address", "");
            if (KnownServer.Split(where) == null) return null;
            return new(where, lines.GetValueOrDefault("password", ""), lines.GetValueOrDefault("name", "") is { Length: > 0 } name ? name : where);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return null; }
    }
}

/// <summary>What the player typed to log in.</summary>
/// <param name="JoinPassword">For a new account on a server whose host has set one.</param>
/// <param name="Trust">The player believes that another server than before is the right one.</param>
/// <param name="Fingerprint">What the common login says about the server's certificate, or empty. See <see cref="Ticket.Fingerprint"/>.</param>
internal sealed record LoginForm(string Address, int Port, string Account, string Password, string JoinPassword, bool Create, bool Trust = false, string Fingerprint = "");

/// <summary>The game's side of the connection. Lives as long as the player is logged in to a server. Main thread only, except where it says otherwise.</summary>
internal sealed partial class OnlineClient : Node
{
    private const double AnswerSeconds = 12, GoodbyeSeconds = 1;

    private ENetConnection _host = new();
    private ENetPacketPeer? _peer;
    private readonly ConcurrentQueue<(string Id, string Text)> _toSave = new();
    private readonly object _keeping = new();
    // The last saved at the end.
    private readonly List<(string Id, string Text)> _characters = new();
    private readonly HashSet<string> _names = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<Msg, TaskCompletionSource<byte[]>> _waiting = new();
    private uint _lastSave, _savedUpTo;
    private string _trouble = "";
    private bool _closed;

    internal KnownServer Server { get; }
    internal ushort Id { get; private set; }
    /// <summary>Whoever sent this character the last tell.</summary>
    internal string ToldBy { get; set; } = "";
    /// <summary>The id its characters carry.</summary>
    internal string World { get; private set; } = "";
    internal double ClockAhead { get; private set; }
    /// <summary>The last expansion that the host has opened.</summary>
    internal int Expansion { get; private set; }
    /// <summary>How fast the host lets health and mana come back.</summary>
    internal RecoveryRates Recovery { get; private set; } = new();
    internal event Action<RecoveryRates>? RecoveryChanged;
    internal event Action<int>? Unlocked;
    /// <summary>Omens that the player has not seen yet.</summary>
    internal Queue<(long Stir, int Omen)> Omens { get; } = new();
    /// <summary>Who first looted each mythical item of this server, and when, in milliseconds since 1970. None that still lies on a corpse counts.</summary>
    internal Dictionary<int, (string Name, long Ms)> Looted { get; } = [];
    /// <summary>The host lets this account use the debug tools.</summary>
    internal bool MayDebug { get; private set; }
    /// <summary>What the character is among the game masters. Null until the server says so, which it does right after they enter a zone.</summary>
    internal StaffRank? Rank { get; set; }
    /// <summary>May enter Sunset Home and use what they hand out there. The server decides about the way in by itself.</summary>
    internal bool IsStaff => MayDebug || Rank is null or >= StaffRank.GameMaster;
    internal event Action? DebugChanged;
    /// <summary>The host lets this account change the world's settings.</summary>
    internal bool MaySetWorld { get; private set; }
    internal event Action? SettingsChanged;
    /// <param name="which">0 for the expansions, then the recovery rates in their order.</param>
    internal void SetWorld(int which, int value) => Send(Msg.WorldSettings, w => { w.Write((byte)which); w.Write(value); });
    /// <summary>Of whoever takes what the server owes. Null on the way between two zones: the server sends it again on arrival.</summary>
    internal Till? Till = new();
    /// <summary>The message being handled is one that the server sends until it has arrived, so nobody may pass over it.</summary>
    internal bool Owed { get; private set; }
    /// <summary>All that the server owed has come. With the number of the last gift that it took.</summary>
    internal event Action<int>? Reckoned;
    internal event Action<int, bool>? GiftHeard;
    internal bool Connected => _peer != null && !_closed;
    /// <summary>The connection has ended, for the reason given.</summary>
    internal event Action<string>? Lost;
    /// <summary>The server wants to end it, but still takes a save.</summary>
    internal event Action<string>? Ending;
    internal event Action<ushort, PlayerLook, PlayerMove>? Appeared;
    internal event Action<ushort>? Gone;
    internal event Action<ushort, byte, PetLook>? PetSeen;
    internal event Action<ushort, uint, IReadOnlyList<PetMove>>? PetsMoved;
    internal event Action<ushort, PlayerMove>? Moved;
    internal event Action<ushort, byte>? Gestured;
    /// <summary>Somebody's spell struck everything around them: who, the spell, the meters, and whether it is a song that goes on.</summary>
    internal event Action<ushort, string, float, bool>? Reached;
    /// <summary>Whose spell, which, and on whom. Nobody's is a creature's that the server plays.</summary>
    internal event Action<ushort, string, LandsOn, ushort>? Landed;
    internal event Action<UI.ChatKind, string, string, Tongue>? Heard;
    internal event Action<IReadOnlyList<(PlayerLook Look, string Zone)>>? Listed;
    internal event Action<string>? SaveRefused;
    /// <summary>Something about the creatures of the zone.</summary>
    internal event Action<Msg, BinaryReader>? Shared;
    /// <summary>Something about groups, raids or help from another player.</summary>
    internal event Action<Msg, BinaryReader>? Partied;
    internal event Action<Msg, BinaryReader>? Traded;
    /// <summary>Something about the stalls in the Bazaar.</summary>
    internal event Action<Msg, BinaryReader>? Stalled;
    /// <summary>The shelf of a merchant.</summary>
    internal event Action<Msg, BinaryReader>? Shopped;
    /// <summary>Whether another character of the account is in the world, and the newest of the bank's shared places.</summary>
    internal event Action<bool, long, string>? Banked;
    internal event Action<Msg, BinaryReader>? Guilded;
    /// <summary>The items up for bids that have opened the loot window once. A new zone has a new window.</summary>
    internal HashSet<int> LotsSeen { get; } = [];
    internal event Action<Msg, BinaryReader>? Dueled;
    /// <summary>The server lets the player have test players. How they were asked for, and the id and name of each.</summary>
    internal event Action<ushort, IReadOnlyList<(ushort Id, string Name)>>? BotsGranted;
    internal event Action<Msg, BinaryReader>? Socialized;
    internal event Action<Msg, BinaryReader>? Roomed;
    /// <summary>From the game masters: the own rank, petitions, journeys.</summary>
    internal event Action<Msg, BinaryReader>? Staffed;
    internal event Action<Msg, BinaryReader>? Quarrelled;
    /// <summary>Something about the player's corpses.</summary>
    internal event Action<Msg, BinaryReader>? Rescued;
    internal event Action<Msg, BinaryReader>? Copied;
    /// <summary>A zone and the hour its rain ended.</summary>
    internal event Action<string, double>? RainEnded;

    private OnlineClient(KnownServer server)
    {
        Name = "OnlineClient";
        Server = server;
        ProcessPriority = -10;
    }

    /// <summary>Where the zones of this server are remembered, apart from single player.</summary>
    internal string ZoneFolder => ZonesOf(Server);

    private static string ZonesOf(KnownServer server) => Path.Combine(KnownServer.Folder, "online", string.Concat(server.Where.Select(c => char.IsLetterOrDigit(c) || c is '.' or '-' ? c : '_')), "zones");

    // ------------------------------------------------------------------------------------------------ connecting

    /// <summary>Connects and logs in. The node is in the scene afterwards. Failure is an exception whose message is for the player.</summary>
    internal static async Task<OnlineClient> LogInAsync(Node parent, LoginForm form)
    {
        if (!ProjectCopy.Is && form.Fingerprint == "") throw new OnlineException("Choose a server from the list.", final: true);
        var known = KnownServer.Read().Find(s => s.Address.Equals(form.Address, StringComparison.OrdinalIgnoreCase) && s.Port == form.Port);
        var server = new KnownServer { Address = form.Address, Port = form.Port, Account = form.Account, Certificate = form.Trust ? "" : known?.Certificate ?? "" };
        if (form.Fingerprint != "" && Ticket.Fingerprint(server.Certificate) != form.Fingerprint) server.Certificate = "";
        // The first visit believes that this is the server. After that nobody else can pose as it.
        if (server.Certificate == "") server.Certificate = await CertificateAsync(parent, server);
        if (form.Fingerprint != "" && Ticket.Fingerprint(server.Certificate) != form.Fingerprint) throw new OnlineException("Another server answers there than the one in the list. Tell the host.", final: true);
        var client = new OnlineClient(server);
        parent.AddChild(client);
        try
        {
            try { await client.GreetAsync(trusted: true); }
            catch (OnlineException ex) when (!ex.Final)
            {
                if (await IsAnotherAsync(parent, server))
                    throw new OnlineException("Another server answers at this address than before. Go on only if the host says that the server was set up anew.", final: true) { Another = true };
                throw;
            }
            if (client._login != "") { await client.ShowTicketAsync(parent, form.JoinPassword); return client; }
            if (form.Account == "" || form.Password == "") throw new OnlineException("Enter your account name and password.", final: true);
            if (form.Create && client.Locked && form.JoinPassword == "") throw new OnlineException("New players need this server's password. Ask the host for it.", final: true) { AsksPassword = true };
            var answer = client.Await(Msg.LoggedIn);
            client.Send(Msg.Login, w => { w.Write(form.Account); w.Write(form.Password); w.Write(form.Create ? form.JoinPassword : ""); w.Write(form.Create); });
            client.ReadLogin(await answer);
            server.Remember();
            MoveFrom(server);
            return client;
        }
        catch
        {
            client.Close();
            throw;
        }
    }

    /// <summary>What the server says which common login it belongs to, or nothing.</summary>
    private string _login = "";

    /// <summary>In place of a password.</summary>
    private async Task ShowTicketAsync(Node parent, string joinPassword)
    {
        if (LoginSession.Current is not { } session) throw new OnlineException("Log in first. This server belongs to a common login.", final: true) { LogInAgain = true };
        if (session.Mark != _login) throw new OnlineException("This server belongs to another login than yours.", final: true);
        string ticket = await LoginClient.TicketAsync(parent, Server.Certificate);
        var answer = Await(Msg.LoggedIn);
        Send(Msg.Ticket, w => { w.Write(ticket); w.Write(joinPassword); });
        try { ReadLogin(await answer); }
        catch (OnlineException ex) when (Locked && ex.Message.Contains("server password")) { throw new OnlineException(ex.Message, final: true) { AsksPassword = true }; }
        (Server.Account, Server.Common) = (session.Account, true);
        Server.Remember();
        MoveFrom(Server);
    }

    /// <summary>Forgets where this server was before, when the list of servers has it somewhere else now.</summary>
    private static void MoveFrom(KnownServer server)
    {
        if (!ServerList.Has(server.Where)) return;
        foreach (var old in KnownServer.Read().Where(s => s.Certificate == server.Certificate && s.Where != server.Where && !ServerList.Has(s.Where)))
        {
            try
            {
                string from = ZonesOf(old), to = ZonesOf(server);
                if (Directory.Exists(from) && !Directory.Exists(to))
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(to)!);
                    Directory.Move(from, to);
                }
                old.Forget();
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { GD.PushWarning("What was seen on the server at its old address stays there: " + ex.Message); }
        }
    }

    /// <summary>What the server at that address proves itself with, over a connection that proves nothing. Nothing secret is sent on it.</summary>
    private static async Task<string> CertificateAsync(Node parent, KnownServer server)
    {
        var scout = new OnlineClient(new KnownServer { Address = server.Address, Port = server.Port });
        parent.AddChild(scout);
        try { return await scout.GreetAsync(trusted: false); }
        finally { scout.Close(); }
    }

    /// <summary>The remembered server did not answer. Whether a different one is there.</summary>
    private static async Task<bool> IsAnotherAsync(Node parent, KnownServer server)
    {
        try { return await CertificateAsync(parent, server) != server.Certificate; }
        catch (OnlineException) { return false; }
    }

    private async Task<string> GreetAsync(bool trusted)
    {
        string? address = Resolve(Server.Address) ?? await Task.Run(() => Resolve(Server.Address, ask: true));
        if (address == null) throw new OnlineException($"No computer called {Server.Address} was found.");
        if (_host.CreateHost(1, Wire.Channels) is var error && error != Error.Ok) throw new OnlineException($"No connection can be opened ({error}).");
        TlsOptions options;
        if (trusted)
        {
            var certificate = new X509Certificate();
            if (certificate.LoadFromString(Server.Certificate) != Error.Ok) throw new OnlineException("The remembered certificate of this server is damaged. Delete online.json in the game's folder of saves, and log in again.");
            options = TlsOptions.Client(certificate, Wire.CertificateName);
        }
        else options = TlsOptions.ClientUnsafe();
        if (_host.DtlsClientSetup(Wire.CertificateName, options) != Error.Ok) throw new OnlineException("The connection could not be encrypted.");
        _trouble = "The server does not answer. It may be turned off.";
        var welcome = Await(Msg.Welcome);
        _peer = _host.ConnectToHost(address, Server.Port, Wire.Channels);
        if (_peer == null) throw new OnlineException(_trouble);
        using var r = Wire.Open(await welcome);
        r.ReadByte();
        int protocol = r.ReadInt32();
        Server.Name = r.ReadShort(200);
        string sent = r.ReadString();
        ServerList.Remember(Server.Where, Server.Name);
        if (protocol == Wire.Protocol)
        {
            (Players, Locked) = (r.ReadInt32(), r.ReadBoolean());
            // Older servers do not send it.
            _login = r.BaseStream.Position < r.BaseStream.Length ? r.ReadShort() : "";
        }
        else
            throw new OnlineException(protocol > Wire.Protocol
                ? EqTools.Packaged ? $"This server needs a newer version of CampCheck than {GameVersion.Text}. Get the new setup file from whoever gave you the game, and run it. Your characters stay."
                    : "The server is newer than this game. Close the game and start play.cmd again."
                : EqTools.Packaged ? "This server still runs an older version of CampCheck than yours. Its host has to update it."
                    : "The server still runs the version of the last release. Close the game and start play.cmd without -Private: it brings the fitting version.", final: true) { Outdated = protocol > Wire.Protocol };
        _trouble = "The connection to the server was lost.";
        return sent;
    }

    internal static string? Resolve(string name, bool ask = false)
    {
        if (System.Net.IPAddress.TryParse(name, out var number)) return number.ToString();
        if (!ask) return null;
        try { return System.Net.Dns.GetHostAddresses(name).OrderBy(a => a.AddressFamily != System.Net.Sockets.AddressFamily.InterNetwork).FirstOrDefault()?.ToString(); }
        catch (Exception ex) when (ex is System.Net.Sockets.SocketException or ArgumentException) { return null; }
    }

    private void ReadLogin(byte[] data)
    {
        using var r = Wire.Open(data);
        r.ReadByte();
        Id = r.ReadUInt16();
        World = r.ReadShort();
        // The day passes on the server's clock, however wrong this computer's is.
        ClockAhead = r.ReadDouble() - (GameClock.Exact - GameClock.Ahead);
        Expansion = r.ReadByte();
        Recovery = RecoveryRates.Read(r);
        MayDebug = r.ReadBoolean();
        if (r.ReadShort(100) is { Length: > 0 } key) _key = key;
        _vouched = false;
        int count = r.ReadInt32();
        var sent = Enumerable.Range(0, count).Select(_ => (Id: r.ReadShort(), Text: r.ReadText())).ToList();
        // After a lost connection this game has the newer ones.
        lock (_keeping) _characters.InsertRange(0, sent.Where(s => _characters.All(c => c.Id != s.Id)).ToList());
        count = r.ReadInt32();
        for (int i = 0; i < count; i++) _names.Add(r.ReadShort());
    }

    // ------------------------------------------------------------------------------------------------ sending and receiving

    private void Send(Msg kind, Action<BinaryWriter>? body = null, bool steady = true)
    {
        if (!Connected || _peer!.GetState() != ENetPacketPeer.PeerState.Connected) return;
        _peer.Send(steady ? Wire.Steady : Wire.Quick, Wire.Pack(kind, body), steady ? (int)ENetPacketPeer.FlagReliable : 0);
    }

    /// <summary>The next message of this kind. A refusal, a lost connection or silence is an exception.</summary>
    private Task<byte[]> Await(Msg kind)
    {
        var answer = new TaskCompletionSource<byte[]>();
        _waiting[kind] = answer;
        GetTree().CreateTimer(AnswerSeconds).Timeout += () => answer.TrySetException(new OnlineException(_trouble));
        return answer.Task;
    }

    public override void _Process(double delta)
    {
        if (Connected) TickWatch();
        Pump();
    }

    private void Pump()
    {
        // While a name is being looked up there is no connection yet that could be served.
        if (_closed || _peer == null) return;
        SendSaves();
        for (int i = 0; i < 1000 && !_closed; i++)
        {
            var got = _host.Service();
            switch ((ENetConnection.EventType)(int)got[0])
            {
                case ENetConnection.EventType.None: return;
                case ENetConnection.EventType.Error: End(_trouble); return;
                case ENetConnection.EventType.Connect:
                    _peer!.SetTimeout(32, 10_000, 45_000);
                    Send(Msg.Hello, w => { w.Write(Wire.Magic); w.Write(Wire.Protocol); });
                    break;
                case ENetConnection.EventType.Disconnect: End(_trouble); return;
                case ENetConnection.EventType.Receive:
                    byte[] data = _peer!.GetPacket();
                    try { if (data.Length > 0) Handle((Msg)data[0], data); }
                    catch (Exception ex) when (ex is EndOfStreamException or InvalidDataException) { GD.PushWarning($"A message from the server made no sense: {ex.Message}"); }
                    break;
            }
        }
    }

    private void Handle(Msg kind, byte[] data)
    {
        if (_waiting.Remove(kind, out var waiting) && kind != Msg.Refused) { waiting.TrySetResult(data); return; }
        using var r = Wire.Open(data);
        r.ReadByte();
        switch (kind)
        {
            case Msg.Refused:
                string why = r.ReadString();
                foreach (var w in _waiting.Values.ToList()) w.TrySetException(new OnlineException(why, final: true));
                _waiting.Clear();
                break;
            case Msg.Saved:
                _savedUpTo = Math.Max(_savedUpTo, r.ReadUInt32());
                if (r.ReadString() is { Length: > 0 } problem) SaveRefused?.Invoke(problem);
                break;
            case Msg.Kicked:
                _trouble = r.ReadString();
                _key = "";
                Ending?.Invoke(_trouble);
                break;
            case Msg.Appeared: Appeared?.Invoke(r.ReadUInt16(), PlayerLook.Read(r), PlayerMove.Read(r)); break;
            case Msg.Pet: PetSeen?.Invoke(r.ReadUInt16(), r.ReadByte(), PetLook.Read(r)); break;
            case Msg.PetMoves:
                ushort whose = r.ReadUInt16();
                var (when, pets) = PetMove.ReadAll(r);
                PetsMoved?.Invoke(whose, when, pets);
                break;
            case Msg.BotGrant:
                ushort asked = r.ReadUInt16();
                BotsGranted?.Invoke(asked, Enumerable.Range(0, r.ReadByte()).Select(_ => (r.ReadUInt16(), r.ReadShort())).ToList());
                break;
            case Msg.Gone: Gone?.Invoke(r.ReadUInt16()); break;
            case Msg.Moves:
                for (int n = r.ReadByte(); n > 0; n--) Moved?.Invoke(r.ReadUInt16(), PlayerMove.Read(r));
                break;
            case Msg.Gesture: Gestured?.Invoke(r.ReadUInt16(), r.ReadByte()); break;
            case Msg.Reach: Reached?.Invoke(r.ReadUInt16(), r.ReadShort(), r.ReadFinite(), r.ReadBoolean()); break;
            case Msg.Landed: Landed?.Invoke(r.ReadUInt16(), r.ReadShort(), (LandsOn)r.ReadByte(), r.ReadUInt16()); break;
            case Msg.Chat: Heard?.Invoke((UI.ChatKind)r.ReadByte(), r.ReadString(), r.ReadString(), Tongue.Read(r)); break;
            case Msg.Who:
                var all = new List<(PlayerLook, string)>();
                for (int n = r.ReadUInt16(); n > 0; n--) all.Add((PlayerLook.Read(r), r.ReadString()));
                Listed?.Invoke(all);
                break;
            case Msg.RainEnds:
                var (dry, ended) = (r.ReadShort(), r.ReadDouble());
                Game.Content.Weather.End(dry, ended);
                RainEnded?.Invoke(dry, ended);
                break;
            case Msg.Recovery:
                Recovery = RecoveryRates.Read(r);
                RecoveryChanged?.Invoke(Recovery);
                break;
            case Msg.Omen: Omens.Enqueue((r.ReadInt64(), r.ReadByte())); break;
            case Msg.Relic:
                Looted.Clear();
                for (int n = r.ReadUInt16(); n > 0; n--) { int item = r.ReadInt32(); long at = r.ReadInt64(); Looted[item] = (r.ReadString(), at); }
                break;
            case Msg.Unlocked:
                Expansion = r.ReadByte();
                Unlocked?.Invoke(Expansion);
                break;
            case Msg.Due:
                int number = r.ReadInt32();
                byte[] due = r.ReadBlock();
                if (Till is not { } till || number <= till.Settled || due.Length == 0) break;
                // Before the rest, because a deed can take the player to another zone, and they are saved on the way.
                till.Settled = number;
                Owed = true;
                try { Handle((Msg)due[0], due); }
                finally { Owed = false; }
                break;
            case Msg.Deeds:
                foreach (byte[] deed in Wire.Parts(data).OrderBy(d => (Deed)d[1] is Deed.Move or Deed.Spell or Deed.Cast)) Handle(Msg.Deed, deed);
                break;
            case Msg.PutBack: PutBack?.Invoke(new Vector3(r.ReadFinite(), r.ReadFinite(), r.ReadFinite())); break;
            case Msg.Ledger: Reckoned?.Invoke(r.ReadInt32()); break;
            case Msg.Heard: GiftHeard?.Invoke(r.ReadInt32(), r.ReadBoolean()); break;
            case Msg.WorldSettings:
                MaySetWorld = r.ReadBoolean();
                SettingsChanged?.Invoke();
                break;
            case Msg.Debugging:
                MayDebug = r.ReadBoolean();
                DebugChanged?.Invoke();
                break;
            case >= Msg.Zone and <= Msg.Dropped or Msg.PetGift or Msg.Holding or Msg.Rowed or Msg.Egg or Msg.DragonMoves or Msg.Gear: Shared?.Invoke(kind, r); break;
            case >= Msg.CopyOpen and <= Msg.RaidWaits: Copied?.Invoke(kind, r); break;
            case Msg.RaiseOffer or Msg.GraveMoved: Rescued?.Invoke(kind, r); break;
            case Msg.Bank: Banked?.Invoke(r.ReadBoolean(), r.ReadInt64(), r.ReadText()); break;
            case Msg.TradeState or Msg.TradeEnd: Traded?.Invoke(kind, r); break;
            case >= Msg.StallOpen and <= Msg.StallSold: Stalled?.Invoke(kind, r); break;
            case Msg.ShopShelf or Msg.ShopTaken: Shopped?.Invoke(kind, r); break;
            case >= Msg.DuelAsk and <= Msg.DuelEnd: Dueled?.Invoke(kind, r); break;
            case >= Msg.Staff and <= Msg.TellSent: Staffed?.Invoke(kind, r); break;
            case >= Msg.RoomJoin and <= Msg.RoomInvite: Roomed?.Invoke(kind, r); break;
            case >= Msg.Split and <= Msg.Inspected: Socialized?.Invoke(kind, r); break;
            // On the way between two zones nobody listens, and an item or a death must not get lost.
            case >= Msg.RivalFall and <= Msg.RivalGift when Quarrelled == null: _unheard.Add(data); break;
            case >= Msg.Rivals and <= Msg.RivalGift: Quarrelled?.Invoke(kind, r); break;
            case >= Msg.GuildAsk and <= Msg.DkpKill: Guilded?.Invoke(kind, r); break;
            case >= Msg.Party and <= Msg.Aid: Partied?.Invoke(kind, r); break;
        }
    }

    private readonly List<byte[]> _unheard = [];

    /// <summary>For whoever has just begun to listen.</summary>
    internal void HearAgain()
    {
        var all = _unheard.ToList();
        _unheard.Clear();
        foreach (byte[] data in all) Handle((Msg)data[0], data);
    }

    private void End(string why)
    {
        if (_closed) return;
        _closed = true;
        foreach (var w in _waiting.Values.ToList()) w.TrySetException(new OnlineException(why));
        _waiting.Clear();
        _host.Destroy();
        Lost?.Invoke(why);
    }

    /// <summary>Hangs up without telling anyone here.</summary>
    internal void Close()
    {
        if (!_closed)
        {
            _closed = true;
            if (_peer != null && _peer.GetState() == ENetPacketPeer.PeerState.Connected)
            {
                // Waits for the server's answer. A goodbye that got lost would look like a broken connection, and the group would wait.
                _peer.PeerDisconnectLater(Wire.Goodbye);
                for (var clock = Stopwatch.StartNew(); clock.Elapsed.TotalSeconds < GoodbyeSeconds;)
                {
                    var got = (ENetConnection.EventType)(int)_host.Service(20)[0];
                    if (got is ENetConnection.EventType.Disconnect or ENetConnection.EventType.Error) break;
                    if (got == ENetConnection.EventType.Receive) _peer.GetPacket();
                }
            }
            if (_peer != null) _host.Destroy();
        }
        // The second time it is gone already.
        if (IsInstanceValid(this)) QueueFree();
    }

    // ------------------------------------------------------------------------------------------------ characters

    /// <summary>The characters of this account, the last played first. Any thread.</summary>
    internal List<CharacterSave> Characters()
    {
        lock (_keeping)
            return Enumerable.Reverse(_characters).Select(c =>
            {
                try { return CharacterSave.Parse(c.Text, c.Id); }
                catch (Exception ex) when (ex is JsonException or InvalidDataException)
                {
                    GD.PushWarning($"The server sent a character that cannot be read: {ex.Message}");
                    return null;
                }
            }).OfType<CharacterSave>().ToList();
    }

    internal bool NameTaken(string name) => _names.Contains(name);

    /// <summary>Notes the character as it is now. The returned step hands it to the server and may run on another thread.</summary>
    internal Action Writer(CharacterSave save)
    {
        string text = JsonSerializer.Serialize(save), id = save.Id;
        _names.Add(save.Draft.Name);
        return () =>
        {
            lock (_keeping)
            {
                _characters.RemoveAll(c => c.Id == id);
                _characters.Add((id, text));
            }
            _toSave.Enqueue((id, text));
        };
    }

    /// <summary>Has the server delete a character of this account for good. Returns why not, or null.</summary>
    internal async Task<string?> DeleteAsync(string character)
    {
        // The save of a character who just left goes first.
        SendSaves();
        try
        {
            var answer = Await(Msg.Deleted);
            Send(Msg.Delete, w => w.Write(character));
            using var r = Wire.Open(await answer);
            r.ReadByte();
            if (r.ReadString() is { Length: > 0 } problem) return problem;
        }
        catch (OnlineException ex) { return ex.Message; }
        string? name = Characters().Find(c => c.Id == character)?.Draft.Name;
        lock (_keeping) _characters.RemoveAll(c => c.Id == character);
        if (name != null) _names.Remove(name);
        return null;
    }

    /// <summary>Changes the password of this account. Returns why not, or null.</summary>
    internal async Task<string?> ChangePasswordAsync(string old, string wanted)
    {
        try
        {
            var answer = Await(Msg.PasswordSet);
            Send(Msg.Password, w => { w.Write(old); w.Write(wanted); });
            using var r = Wire.Open(await answer);
            r.ReadByte();
            if (r.ReadString() is { Length: > 0 } problem) return problem;
            _key = r.ReadShort(100);
            return null;
        }
        catch (OnlineException ex) { return ex.Message; }
    }

    /// <summary>Gives something to the server for good. <see cref="Reckoned"/> and <see cref="GiftHeard"/> say whether it has arrived.</summary>
    internal void Give(int number, byte[] message) => Send(Msg.Give, w => { w.Write(number); w.WriteBlock(message); });

    internal void SendSaves()
    {
        if (_holdSaves) return;
        while (_toSave.TryDequeue(out var save))
        {
            uint number = ++_lastSave;
            Send(Msg.Save, w => { w.Write(save.Id); w.Write(number); w.WriteText(save.Text); });
        }
    }

    /// <summary>Waits until the server has written everything to its disk. False when it does not say so in time.</summary>
    internal bool Flush(double seconds = 5)
    {
        // On the way back into the world: they go out once the player is there.
        if (_holdSaves) return !_closed;
        var clock = Stopwatch.StartNew();
        do
        {
            Pump();
            if (_toSave.IsEmpty && _savedUpTo >= _lastSave) return true;
            System.Threading.Thread.Sleep(5);
        } while (!_closed && clock.Elapsed.TotalSeconds < seconds);
        return false;
    }

    // ------------------------------------------------------------------------------------------------ in the world

    /// <summary>Comes into a zone, from character select or from another zone. Returns why not, or null.</summary>
    private string _entered = "";

    internal async Task<string?> EnterAsync(string character, string zone, PlayerLook look, PlayerMove move)
    {
        try
        {
            if (character != _entered) (Rank, ToldBy) = (null, "");
            var answer = Await(Msg.Entered);
            Send(Msg.Enter, w => { w.Write(character); w.Write(zone); look.Write(w); move.Write(w); });
            using var r = Wire.Open(await answer);
            r.ReadByte();
            if (r.ReadString() is { Length: > 0 } problem) return problem;
            _holdSaves = false;
            _entered = character;
            return null;
        }
        catch (OnlineException ex) { return ex.Message; }
    }

    /// <summary>What the player does to creatures.</summary>
    internal void Tell(Msg kind, Action<BinaryWriter> body, bool steady = true) => Send(kind, body, steady);
    internal void Leave() => Send(Msg.Leave);
    /// <summary>The player is on the way to another zone, and nothing can happen to them until they enter it.</summary>
    internal void StepOut() => Send(Msg.Underway);
    /// <summary>For what is soon out of date. It may get lost.</summary>
    internal void Mention(Msg kind, Action<BinaryWriter> body) => Send(kind, body, steady: false);
    internal void Move(PlayerMove move, bool steady = false) => Send(Msg.Move, move.Write, steady);
    internal void Look(PlayerLook look) => Send(Msg.Appeared, look.Write);
    internal void Gesture(byte state) => Send(Msg.Gesture, w => w.Write(state));
    internal void Who() => Send(Msg.Who);
    internal void Say(UI.ChatKind kind, string to, string text, Tongue? tongue = null)
        => Send(Msg.Chat, w => { w.Write((byte)kind); w.Write(to.Length > 60 ? to[..60] : to); w.Write(text.Length > Wire.MaxChat ? text[..Wire.MaxChat] : text); (tongue ?? Tongue.Common).Write(w); });
}

/// <summary>The language that something is said in, and how well the speaker knows it. Each listener's own game decides what they make of it.</summary>
internal readonly record struct Tongue(byte Language, byte Skill)
{
    internal static readonly Tongue Common = new(Game.Characters.Languages.Common, Game.Characters.Languages.Fluent);
    internal void Write(BinaryWriter w) { w.Write(Language); w.Write(Skill); }
    internal static Tongue Read(BinaryReader r)
    {
        byte language = r.ReadByte(), skill = r.ReadByte();
        if (!Game.Characters.Languages.Exists(language) || skill > Game.Characters.Languages.Fluent) throw new InvalidDataException("There is no such language.");
        return new(language, skill);
    }
}

/// <summary>Something went wrong online. The message is for the player.</summary>
internal sealed class OnlineException(string message, bool final = false) : Exception(message)
{
    /// <summary>The server has said no, so trying again does not help.</summary>
    internal bool Final => final;
    /// <summary>This game is too old for the server.</summary>
    internal bool Outdated { get; init; }
    /// <summary>A server with another certificate than the remembered one.</summary>
    internal bool Another { get; init; }
    /// <summary>The server lets nobody make an account without its password.</summary>
    internal bool AsksPassword { get; init; }
    /// <summary>Nobody is logged in at the login server any more.</summary>
    internal bool LogInAgain { get; init; }
}
