using System.Collections.Concurrent;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using Godot;

namespace CampCheck.Net;

/// <summary>
/// The one login for several game servers, started with --login-server: accounts, the list of servers and who sees the hidden ones. It has no world
/// and does not talk to the game servers. They believe the tickets that it signs. docs/reference/login-server.md.
/// </summary>
internal sealed partial class LoginServer : Node
{
    internal const int DefaultPort = 27950, Version = 1;
    /// <summary>A game asks, gets its answer and hangs up.</summary>
    private const double StaySeconds = 60, BackupSeconds = 3600;
    private const double AskedAtOnce = 30, AskedPerSecond = .5;

    private sealed class Caller(ENetPacketPeer peer, Gate.Flow way, double since)
    {
        internal readonly ENetPacketPeer Peer = peer;
        internal readonly Gate.Flow Way = way;
        internal readonly double Since = since;
        internal readonly Allowance Messages = new(20, 1);
        internal bool Greeted, Checking;
        internal double EndAt = double.MaxValue;
        internal Account? Account;
        /// <summary>Their key is one that a computer remembers.</summary>
        internal bool Kept;
        internal string Address => Way.Address;
    }

    private readonly LoginStore _store;
    private readonly ENetConnection _host = new();
    private readonly Dictionary<ulong, Caller> _callers = new();
    private readonly ConcurrentQueue<Action> _due = new();
    private readonly Newcomers _newcomers = new();
    private readonly PasswordGuard _passwords;
    private readonly Allowance _lines = new(60, .5);
    private readonly Dictionary<string, Allowance> _asked = new(StringComparer.OrdinalIgnoreCase);
    private readonly Stopwatch _clock = Stopwatch.StartNew();
    private readonly ECDsa _signer;
    private Gate? _gate;
    private HostPage? _page;
    private string _certificate = "";
    private double _nextSweep, _nextBackup;
    private double? _stopAt;
    private int _logins, _tickets;
    private static List<string>? _heard;

    private event Action<int>? Stopped;
    private double Now => _clock.Elapsed.TotalSeconds;
    private string PublicKey => Convert.ToBase64String(_signer.ExportSubjectPublicKeyInfo());

    private LoginServer(LoginStore store)
    {
        Name = "LoginServer";
        _store = store;
        _signer = store.SigningKey();
        _passwords = new(() => Now, name => _store.Find(name)?.Address, LogOften, _due.Enqueue);
    }

    private static void Print(string text)
    {
        _heard?.Add(text);
        GD.Print(text);
    }
    private static void Log(string text) => Print($"{DateTime.Now:HH:mm:ss}  {text}");
    private void LogOften(string text) { if (_lines.Take(1, Now)) Log(text); }

    internal static LoginServer? Start(Node host, CmdLineOptions opts, Action<int> leave)
    {
        try
        {
            var server = new LoginServer(new LoginStore(opts.ServerData ?? Game.UserFolder.File("login")));
            if (opts.Port is { } port) server._store.Settings.Port = port;
            if (server.Open() is { } problem)
            {
                GD.PrintErr(problem);
                leave(1);
                return null;
            }
            Engine.MaxFps = 30;
            server.Stopped += leave;
            host.AddChild(server);
            if (server._store.Import() is > 0 and var count) Print($"{count} accounts were taken over from a game server.");
            Print($"\nThe login server is open on UDP port {server._store.Settings.Port}.\nFiles: {server._store.Folder}");
            server.ShowKeys();
            Print("Type help for commands, stop to end.\n");
            new System.Threading.Thread(() =>
            {
                while (Console.In.ReadLine() is { } line) server._due.Enqueue(() => server.Run(line.Trim()));
            }) { IsBackground = true, Name = "Host commands" }.Start();
            return server;
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException or CryptographicException or JsonException)
        {
            GD.PrintErr("The login server cannot start. " + ex.Message);
            leave(1);
            return null;
        }
    }

    private string? Open()
    {
        var (key, certificate) = GameServer.Identity(_store.Folder);
        _certificate = certificate.SaveToString();
        if (_host.CreateHostBound("127.0.0.1", 0, Wire.MostConnections, Wire.Channels) is var error && error != Error.Ok) return $"No port could be opened on this computer ({error}).";
        if (_host.DtlsServerSetup(TlsOptions.Server(key, certificate)) is var trouble && trouble != Error.Ok) return $"Encryption could not be set up ({trouble}).";
        try { _gate = Gate.Open(_store.Settings.Port, OS.GetEnvironment("CAMP_CHECK_LOCAL_SERVER") != "", _host.GetLocalPort()); }
        catch (System.Net.Sockets.SocketException ex) { return $"UDP port {_store.Settings.Port} could not be opened ({ex.SocketErrorCode}). Is the login server running already?"; }
        foreach (var account in _store.Accounts.Where(a => !a.Banned && a.Address != "")) _gate.Familiar(account.Address);
        foreach (string address in _store.Settings.Blocked) _gate.Block(address, true);
        _page = new HostPage(() => "{}", new(), panel: () => Ask(State), command: line => Ask(() =>
        {
            GD.Print($"{DateTime.Now:HH:mm:ss}  Panel: {GameServer.Discreet(line)}");
            _heard = [];
            try { Run(line.Trim()); return string.Join('\n', _heard); }
            finally { _heard = null; }
        }) ?? "The login server is busy.");
        if (!_page.Start(_store.Settings.Port + 1)) _page = null;
        return null;
    }

    private string Ask(Func<string> what)
    {
        var done = new ManualResetEventSlim();
        string answer = "";
        _due.Enqueue(() => { try { answer = what(); } finally { done.Set(); } });
        done.Wait(3000);
        return answer;
    }

    // ------------------------------------------------------------------------------------------------ the connections

    public override void _Process(double delta)
    {
        while (_due.TryDequeue(out var action))
            try { action(); }
            catch (Exception ex) when (ex is not OutOfMemoryException) { GD.PushError("Something went wrong in the login server: " + ex); }
        Receive();
        if (Now >= _nextSweep)
        {
            _nextSweep = Now + 1;
            foreach (var caller in _callers.Values.Where(c => Now > Math.Min(c.EndAt, c.Since + StaySeconds)).ToList())
                if (caller.Peer.IsActive()) caller.Peer.PeerDisconnectLater();
            _passwords.Sweep();
            foreach (string name in _asked.Where(a => a.Value.IsFull(Now)).Select(a => a.Key).ToList()) _asked.Remove(name);
            if (Now >= _nextBackup) Backup(false);
        }
        if (_stopAt is not { } end || Now < end) return;
        SetProcess(false);
        _page?.Dispose();
        _host.Destroy();
        System.Threading.Thread.Sleep(100);
        _gate?.Dispose();
        Log("The login server has stopped.");
        Stopped?.Invoke(0);
    }

    private void Receive()
    {
        for (int i = 0; i < 1000; i++)
        {
            var got = _host.Service();
            var kind = (ENetConnection.EventType)(int)got[0];
            if (kind is ENetConnection.EventType.None or ENetConnection.EventType.Error) return;
            var peer = got[1].As<ENetPacketPeer>();
            ulong id = peer.GetInstanceId();
            switch (kind)
            {
                case ENetConnection.EventType.Connect:
                    peer.SetTimeout(32, 5_000, 15_000);
                    var way = _gate?.Of(peer.GetRemotePort());
                    if (way is not { Ended: false } || _stopAt != null)
                    {
                        peer.PeerDisconnectNow();
                        if (way != null) _gate!.End(way);
                        break;
                    }
                    _gate!.Meet(way);
                    _callers[id] = new Caller(peer, way, Now);
                    break;
                case ENetConnection.EventType.Disconnect:
                    if (_callers.Remove(id, out var gone)) _gate?.End(gone.Way);
                    break;
                case ENetConnection.EventType.Receive:
                    byte[] data = peer.GetPacket();
                    if (!_callers.TryGetValue(id, out var caller) || caller.EndAt < double.MaxValue) break;
                    try
                    {
                        if (data.Length is 0 or > Wire.MaxBeforeLogin) throw new InvalidDataException("Its size is wrong.");
                        if (!caller.Messages.Take(1, Now)) { Refuse(caller, "Your game asked too much of the login server."); caller.EndAt = Now + 1; break; }
                        Handle(caller, data);
                    }
                    catch (Exception ex) when (ex is EndOfStreamException or InvalidDataException or FormatException or ArgumentException or OverflowException)
                    {
                        LogOften($"A message from {caller.Address} made no sense: {ex.Message}");
                        caller.EndAt = Now;
                    }
                    catch (Exception ex) when (ex is not OutOfMemoryException)
                    {
                        LogOften($"A message from {caller.Address} went wrong in the login server: {ex}");
                        Refuse(caller, "Something went wrong at the login. Try again in a moment.");
                    }
                    break;
            }
        }
    }

    private static void Send(Caller to, LoginMsg kind, Action<BinaryWriter> body)
    {
        if (to.Peer.IsActive() && to.Peer.GetState() == ENetPacketPeer.PeerState.Connected) to.Peer.Send(Wire.Steady, Wire.Pack((Msg)(byte)kind, body), (int)ENetPacketPeer.FlagReliable);
    }

    /// <param name="again">The game has to ask for the password again.</param>
    private static void Refuse(Caller caller, string why, bool again = false) => Send(caller, LoginMsg.Refused, w => { w.Write(why); w.Write(again); });

    private void Fail(Caller caller, string why, string name = "", bool again = false)
    {
        _passwords.Note(caller.Address, why, name);
        Refuse(caller, why, again);
    }

    private void Handle(Caller caller, byte[] data)
    {
        using var r = Wire.Open(data);
        var kind = (LoginMsg)r.ReadByte();
        if (caller.Greeted == (kind == LoginMsg.Hello)) throw new InvalidDataException("It came at the wrong time.");
        switch (kind)
        {
            case LoginMsg.Hello:
                if (r.ReadUInt32() != Wire.Magic) throw new InvalidDataException("It is not from this game.");
                r.ReadInt32();
                caller.Greeted = true;
                Send(caller, LoginMsg.Welcome, w => { w.Write(Version); w.Write(_store.Settings.MovedTo); });
                break;
            case var _ when _store.Settings.MovedTo != "": Refuse(caller, "The login has moved. Try again."); break;
            case LoginMsg.SignIn: SignIn(caller, r.ReadShort(), r.ReadShort(100), r.ReadBoolean(), r.BaseStream.Position < r.BaseStream.Length && r.ReadBoolean()); break;
            case LoginMsg.Return: Return(caller, r.ReadShort(100)); break;
            case LoginMsg.Ticket: GiveTicket(caller, r.ReadShort()); break;
            case LoginMsg.Password: ChangePassword(caller, r.ReadShort(100), r.ReadShort(100)); break;
            default: throw new InvalidDataException("There is no such message.");
        }
    }

    // ------------------------------------------------------------------------------------------------ logging in

    private static string BanText(Account account) => "Your account is banned." + (account.BanReason == "" ? "" : " " + account.BanReason);
    private bool IsFamiliar(Caller caller) => _gate?.IsFamiliar(caller.Address) == true;
    private const string Crowded = "Too many people are logging in right now. Try again in a moment.";

    private void Check(Caller caller, Func<(bool, Account?)> check, Action<bool, Account?> then)
    {
        caller.Checking = true;
        _passwords.Check(IsFamiliar(caller), check, (right, made) =>
        {
            caller.Checking = false;
            if (_callers.ContainsValue(caller)) then(right, made);
        });
    }

    private void SignIn(Caller caller, string name, string password, bool create, bool keep)
    {
        if (caller.Checking || caller.Account != null) return;
        if (_passwords.WhyWait(caller.Address, name) is { } wait) { Refuse(caller, wait); return; }
        if (_passwords.IsCrowded(IsFamiliar(caller))) { Refuse(caller, Crowded); return; }
        if (create && (_store.IsBanned(caller.Address) ? "New accounts from your address are not let in." : ServerStore.WhyNotAccount(name, password)
            ?? (_store.Find(name) != null ? "That account name is taken." : _newcomers.Admit(caller.Address, Now))) is { } problem) { Refuse(caller, problem); return; }
        var account = _store.Find(name);
        Check(caller, () => create ? (true, ServerStore.Make(name, password)) : (ServerStore.Matches(account, password), null), (right, made) =>
        {
            if (made != null)
            {
                if (!_store.Add(made)) { Refuse(caller, "That account name is taken."); return; }
                account = made;
                Log($"New account {name}.");
            }
            if (_passwords.WhyWait(caller.Address, name) is { } later) Refuse(caller, later);
            else if (!right) Fail(caller, "The account name or password is not right.", name);
            else if (account!.Banned) Refuse(caller, BanText(account));
            else
            {
                _passwords.Forget(caller.Address, account.Name);
                _logins++;
                LogOften($"{account.Name} logged in.");
                caller.Kept = keep;
                Admit(caller, account, _store.Begin(account, caller.Address, keep));
            }
        });
    }

    private void Return(Caller caller, string key)
    {
        if (caller.Checking || caller.Account != null) return;
        if (_passwords.WhyWait(caller.Address, "") is { } wait) { Refuse(caller, wait); return; }
        if (_store.ByKey(key) is { } account) { caller.Kept = _store.IsKept(key); Admit(caller, account, key); }
        else Fail(caller, "You have to log in again.", again: true);
    }

    private void Admit(Caller caller, Account account, string key)
    {
        caller.Account = account;
        _gate?.LoggedIn(caller.Way);
        var seen = _store.Settings.Servers.Where(s => s.IsFor(account.Name)).ToList();
        Send(caller, LoginMsg.SignedIn, w =>
        {
            w.Write(account.Name);
            w.Write(key);
            w.Write(Ticket.MarkOf(PublicKey));
            w.Write((byte)seen.Count);
            foreach (var server in seen) { w.Write(server.Name); w.Write(server.Address); w.Write(server.Fingerprint); }
        });
    }

    private void GiveTicket(Caller caller, string fingerprint)
    {
        if (caller.Account is not { } account) throw new InvalidDataException("It came at the wrong time.");
        if (!Ticket.IsFingerprint(fingerprint)) throw new InvalidDataException("That is no server.");
        if (account.Banned || _store.Settings.Servers.Any(s => s.Fingerprint == fingerprint && !s.IsFor(account.Name))) { Refuse(caller, "You cannot get into this server."); return; }
        if (!_asked.TryGetValue(account.Name, out var asked)) _asked[account.Name] = asked = new(AskedAtOnce, AskedPerSecond);
        if (!asked.Take(1, Now)) { Refuse(caller, "You have changed servers very often. Wait a moment."); return; }
        _tickets++;
        string ticket = Ticket.Write(_signer, account.Name, account.Central, fingerprint);
        Send(caller, LoginMsg.TicketGiven, w => w.Write(ticket));
    }

    private void ChangePassword(Caller caller, string old, string wanted)
    {
        if (caller.Checking || caller.Account is not { } account) return;
        void Answer(string problem, string key = "") => Send(caller, LoginMsg.PasswordSet, w => { w.Write(problem); w.Write(key); });
        if (_passwords.WhyWait(caller.Address, account.Name) is { } wait) { Answer(wait); return; }
        if (ServerStore.WhyNotPassword(wanted, account.Name) is { } wrong) { Answer(wrong); return; }
        if (_passwords.IsCrowded(IsFamiliar(caller))) { Answer(Crowded); return; }
        Check(caller, () => ServerStore.Matches(account, old) ? (true, ServerStore.Make(account.Name, wanted)) : (false, null), (_, fresh) =>
        {
            if (fresh == null) { _passwords.Note(caller.Address, "The old password is not right.", account.Name); Answer("The old password is not right."); return; }
            _passwords.Forget(caller.Address, account.Name);
            _store.ChangePassword(account, fresh);
            Log($"{account.Name} has changed their password.");
            Answer("", _store.Begin(account, caller.Address, caller.Kept));
        });
    }

    // ------------------------------------------------------------------------------------------------ the host

    private void ShowKeys() => Print($"Game servers believe this login with: loginkey {PublicKey}");

    /// <summary>For the control panel.</summary>
    private string State() => JsonSerializer.Serialize(new
    {
        login = true, port = _store.Settings.Port, up = (int)Now, moved = _store.Settings.MovedTo, key = PublicKey,
        servers = _store.Settings.Servers.Select(s => new { id = s.Id, name = s.Name, address = s.Address, fingerprint = s.Fingerprint, hidden = s.Hidden, seenBy = s.SeenBy }),
        accounts = _store.Accounts.Select(a => new { name = a.Name, banned = a.Banned, reason = a.BanReason }),
    });

    private void Backup(bool say)
    {
        _nextBackup = Now + BackupSeconds;
        try { string file = _store.Backup(); if (say) Print("Backup: " + file); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { Log("The backup did not work: " + ex.Message); }
    }

    private void Run(string line)
    {
        string[] words = line.TrimStart('/').Split(' ', StringSplitOptions.RemoveEmptyEntries);
        string Word(int i) => words.ElementAtOrDefault(i) ?? "";
        string Rest(int i) => string.Join(' ', words.Skip(i));
        var settings = _store.Settings;
        OfferedServer? Of(string id) => settings.Servers.Find(s => s.Id.Equals(id, StringComparison.OrdinalIgnoreCase));
        switch (Word(0).ToLowerInvariant())
        {
            case "": break;
            case "help":
                Print("servers                                 The list of servers, and who sees the hidden ones\nservers add <id> <address> <fingerprint> <name>   Offer a server, hidden at first, or change one. The server's command \"loginkey\" shows its fingerprint\nservers remove <id>                     Take one off the list\nhidden <id> on|off                      Only chosen accounts see it and get in\nallow <id> <account>, forget <id> <account>       Choose them\naccounts                                List the accounts\npassword <account> <new password>       Give an account a new password\nban <account> [reason], unban <account>           On all servers\nblock <address>, unblock <address>      Let nothing from an internet address in\nkey                                     What game servers need to believe this login\nmoved <address>, moved off              Send games to the login server's new place\nload                                    How busy it is\nbackup                                  Make a backup now. One is made every hour\nstop                                    End the login server");
                break;
            case "servers" when Word(1).Equals("add", StringComparison.OrdinalIgnoreCase):
                string print = Word(4).Replace(":", "").ToUpperInvariant(), name = Rest(5);
                if (!Word(2).All(c => char.IsAsciiLetterOrDigit(c) || c == '-') || !ServerList.Fits(Word(3)) || !Ticket.IsFingerprint(print) || name.Length is 0 or > ServerList.LongestName) { Print("Use: servers add <id> <address> <fingerprint> <name>"); break; }
                if (Of(Word(2)) is not { } entry)
                {
                    if (settings.Servers.Count >= ServerList.Most) { Print($"The list holds at most {ServerList.Most} servers."); break; }
                    // Nobody sees a server that is not ready yet. "hidden <id> off" opens it.
                    settings.Servers.Add(entry = new() { Id = Word(2).ToLowerInvariant(), Hidden = true });
                }
                (entry.Address, entry.Fingerprint, entry.Name) = (Word(3), print, name);
                _store.SaveSettings();
                ShowServer(entry);
                break;
            case "servers" when Word(1).Equals("remove", StringComparison.OrdinalIgnoreCase):
                int removed = settings.Servers.RemoveAll(s => s.Id.Equals(Word(2), StringComparison.OrdinalIgnoreCase));
                _store.SaveSettings();
                Print(removed > 0 ? $"{Word(2)} is not in the list any more." : $"There is no server {Word(2)}.");
                break;
            case "servers":
                if (settings.Servers.Count == 0) Print("The list of servers is empty.");
                foreach (var server in settings.Servers) ShowServer(server);
                break;
            case "hidden" or "allow" or "forget" when Of(Word(1)) == null: Print($"There is no server {Word(1)}. Type servers to see them."); break;
            case "hidden":
                if (Word(2).ToLowerInvariant() is not ("on" or "off")) { Print("Use: hidden <id> on, or hidden <id> off"); break; }
                Of(Word(1))!.Hidden = Word(2).Equals("on", StringComparison.OrdinalIgnoreCase);
                _store.SaveSettings();
                ShowServer(Of(Word(1))!);
                break;
            case "allow" when _store.Find(Word(2)) is not { } known: Print($"There is no account {Word(2)}."); break;
            case "allow" or "forget":
                var seen = Of(Word(1))!.SeenBy;
                seen.RemoveAll(s => s.Equals(Word(2), StringComparison.OrdinalIgnoreCase));
                if (Word(0).Equals("allow", StringComparison.OrdinalIgnoreCase)) seen.Add(_store.Find(Word(2))!.Name);
                _store.SaveSettings();
                ShowServer(Of(Word(1))!);
                break;
            case "accounts":
                Print($"{_store.Accounts.Count} accounts.");
                foreach (var account in _store.Accounts.OrderBy(a => a.Name)) Print($"  {account.Name}{(account.Banned ? ", banned" + (account.BanReason == "" ? "" : ": " + account.BanReason) : "")}");
                break;
            case "password" or "ban" or "unban" when _store.Find(Word(1)) == null: Print($"There is no account {Word(1)}."); break;
            case "password":
                if (ServerStore.WhyNotPassword(Word(2), Word(1)) is { } wrong) { Print(wrong); break; }
                _store.ChangePassword(_store.Find(Word(1))!, ServerStore.Make(Word(1), Word(2)));
                Print($"{Word(1)} has a new password.");
                break;
            case "ban":
                _store.Ban(_store.Find(Word(1))!, true, Rest(2));
                Print($"{Word(1)} cannot log in to any server any more. Whoever is playing right now stays until they leave or are kicked there.");
                break;
            case "unban":
                _store.Ban(_store.Find(Word(1))!, false);
                Print($"{Word(1)} may log in again.");
                break;
            case "block" or "unblock":
                if (Word(1) == "") { Print(settings.Blocked.Count == 0 ? "No address is blocked." : "Blocked: " + string.Join(", ", settings.Blocked)); break; }
                if (!System.Net.IPAddress.TryParse(Word(1), out var ip)) { Print("That is no internet address."); break; }
                bool block = Word(0).Equals("block", StringComparison.OrdinalIgnoreCase);
                settings.Blocked.RemoveAll(b => Gate.NetworkOf(b) == Gate.NetworkOf(ip.ToString()));
                if (block) settings.Blocked.Add(ip.ToString());
                _store.SaveSettings();
                _gate?.Block(ip.ToString(), block);
                Print(block ? $"Nothing from {ip} gets in any more." : $"{ip} may come in again.");
                break;
            case "key": ShowKeys(); break;
            case "moved":
                if (Word(1).Equals("off", StringComparison.OrdinalIgnoreCase)) settings.MovedTo = "";
                else if (ServerList.Fits(Word(1))) settings.MovedTo = Word(1);
                else { Print(settings.MovedTo == "" ? "The login server is here. Use: moved <address>, once it runs somewhere else with these files" : $"Games are sent to {settings.MovedTo}."); break; }
                _store.SaveSettings();
                Print(settings.MovedTo == "" ? "Players log in here again." : $"Games are sent to {settings.MovedTo}, and nobody can log in here.");
                break;
            case "load":
                using (var self = Process.GetCurrentProcess()) Print($"{_callers.Count} connections, {_logins} logins and {_tickets} tickets since the start, {self.WorkingSet64 >> 20} MB. {_passwords.Checking} passwords being checked, {_passwords.Failures} counts of wrong tries.\n  Gate: {_gate?.Tell()}");
                break;
            case "backup": Backup(true); break;
            case "stop" or "exit" or "quit": _stopAt = Now; break;
            default: Print("Unknown command. Type help."); break;
        }
    }

    private static void ShowServer(OfferedServer server) => Print($"  {server.Id}: {server.Name}, {server.Address}{(server.Hidden ? ", hidden, seen by " + (server.SeenBy.Count == 0 ? "nobody" : string.Join(", ", server.SeenBy)) : "")}");
}
