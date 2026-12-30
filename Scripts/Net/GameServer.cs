using System.Collections.Concurrent;
using System.Diagnostics;
using CampCheck.Game.Characters;
using CampCheck.Game.Content;
using Godot;

namespace CampCheck.Net;

/// <summary>
/// The server: accounts, online characters, and who is where. Runs without a window, started with --server.
/// It is one node of an otherwise empty scene. docs/reference/online.md.
/// </summary>
internal sealed partial class GameServer : Node
{
    private const double MoveSeconds = .1;
    /// <summary>So that they fit in one packet.</summary>
    private const int MovesInOne = 40;
    private const double LoginSeconds = 20;
    private const float SayMeters = 30f;

    /// <summary>One connection, and once they are in the world the player behind it.</summary>
    private sealed class Guest(ENetPacketPeer peer, string address, double since)
    {
        internal readonly ENetPacketPeer Peer = peer;
        internal readonly string Address = address;
        /// <summary>Their way through the gate. Null for test players and in a private world.</summary>
        internal Gate.Flow? Way;
        internal readonly Diligence Work = new();
        internal readonly double Since = since;
        internal ushort Id;
        internal bool Greeted, Checking, Closing;
        internal Account? Account;
        internal string Character = "", Zone = "";
        /// <summary>For a test player: whoever summoned them, whose connection this is, and the name the server chose.</summary>
        internal Guest? Keeper;
        internal string Called = "";
        /// <summary>The own test players who were in the group when this player last changed zones.</summary>
        internal (HashSet<string> Names, double Until)? Fellows;
        internal PlayerLook? Look;
        /// <summary>Their game says that they are prismatic. <see cref="Look"/> only does when it can be true.</summary>
        internal bool Shines;
        internal readonly Dictionary<byte, PetLook> Pets = [];
        internal PlayerMove? Move;
        internal bool Moved;
        /// <summary>They have left their zone and still load the next one. Nobody sees or reaches them.</summary>
        internal bool Underway;
        internal double Talked;
        /// <summary>For petitions: their window is open, what it shows, when they may write again, and what they have heard lately.</summary>
        internal bool WatchesPetitions;
        internal string PetitionsShown = "";
        /// <summary>The petitions whose shared tells they have opened.</summary>
        internal readonly HashSet<int> OpenedTells = [];
        internal double Petitioned, Refused;
        internal readonly Queue<string> Overheard = new();
        /// <summary>Their guild window is open.</summary>
        internal bool WatchesGuild;
        /// <summary>Whose points their guild window shows, whether their window for awards is open, and whether they know of items that wait.</summary>
        internal string? WatchesDkp;
        internal bool WatchesAwards, KnowsLots;
        /// <summary>They follow Discord, whatever this server makes of it.</summary>
        internal bool Discord;
        /// <summary>Whom they may attack, what they were told of the rule, and how their game says they are.</summary>
        internal ushort[] Rivals = [];
        internal (PlayerKilling Rule, TeamRule Teams, bool Items, bool Red, string Wars)? KillingTold;
        internal byte[]? Condition;
        /// <summary>Their game is gone, and only a body is left. Null for everybody else.</summary>
        internal Fugitive? Body;
        /// <summary>For the watch against cheating: which copy of the game and which system it runs on, by its own word, and where it has been.</summary>
        internal string Copy = "", System = "", Reading = "";
        internal Track Track = new();
        internal double EnteredAt;
        /// <summary>It came back after a lost connection without a new login.</summary>
        internal bool Resumed;
        /// <summary>The zone is not on the server, so nobody but this game knows what happens there.</summary>
        internal bool OwnCreatures;
        /// <summary>In a private world nothing goes over a network: the letters of the player, and what a test player does with a thing that they get.</summary>
        internal Queue<byte[]>? Post;
        internal Action<byte[]>? Gets;
        internal Func<string, bool>? Has;
        internal bool Playing => Look != null && !Closing;
    }

    private readonly ServerStore _store;
    private readonly ENetConnection _host = new();
    private readonly Dictionary<ulong, Guest> _guests = new();
    private readonly ConcurrentQueue<Action> _due = new();
    private readonly Newcomers _newcomers = new();
    private readonly Stopwatch _clock = Stopwatch.StartNew();
    private string _certificate = "";
    private ushort _lastId;
    private double _nextMoves, _nextSweep;
    private double? _stopAt;

    internal event Action<int>? Stopped;
    internal ServerStore Store => _store;
    internal int Playing => _guests.Values.Count(g => g is { Playing: true, Body: null });
    private double Now => _clock.Elapsed.TotalSeconds;

    internal GameServer(ServerStore store, CmdLineOptions opts)
    {
        // Only for checks: another time of day and another weather.
        if (double.TryParse(OS.GetEnvironment("CAMPCHECK_CLOCK_AHEAD"), System.Globalization.CultureInfo.InvariantCulture, out double ahead)) GameClock.Ahead = ahead;
        Name = "GameServer";
        _store = store;
        Expansions.Set(store.Settings.Expansions);
        RecoveryRates.Set(new(store.Settings.HealthRecovery, store.Settings.ManaRecovery, store.Settings.HealthRecoveryInCombat, store.Settings.ManaRecoveryInCombat, store.Settings.Experience, store.Settings.Respawn, store.Settings.RespawnNamed));
        _opts = opts;
        (_cache, _assets) = ZoneFolders(store.Folder, opts);
        OpenParties();
        LoadCopies();
        OpenRelic();
        OpenDkp();
    }

    private static void Log(string text)
    {
        if (_speaker is { } by && !by.Work.Lines.Take(1, Stopwatch.GetTimestamp() / (double)Stopwatch.Frequency)) { _unsaid++; return; }
        Print($"{DateTime.Now:HH:mm:ss}  {text}");
    }

    /// <summary>Opens the port. Returns what went wrong, or null.</summary>
    internal string? Open()
    {
        ServerStore.Warm();
        _store.LacksRoom = LacksRoom;
        var (key, certificate) = Identity(_store.Folder);
        _certificate = certificate.SaveToString();
        _fingerprint = Ticket.Fingerprint(_certificate);
        int port = _store.Settings.Port;
        // For tests: only this computer reaches the server, so Windows does not ask about its firewall.
        bool here = OS.GetEnvironment("CAMP_CHECK_LOCAL_SERVER") != "";
        // Only the gate talks to the network library.
        var error = _host.CreateHostBound("127.0.0.1", 0, Wire.MostConnections, Wire.Channels);
        if (error != Error.Ok) return $"No port could be opened on this computer ({error}).";
        error = _host.DtlsServerSetup(TlsOptions.Server(key, certificate));
        if (error != Error.Ok) return $"Encryption could not be set up ({error}).";
        try { _gate = Gate.Open(port, here, _host.GetLocalPort()); }
        catch (System.Net.Sockets.SocketException ex) { return $"UDP port {port} could not be opened ({ex.SocketErrorCode}). Is the server running already?"; }
        foreach (var account in _store.Accounts.Where(a => !a.Banned)) _gate.Familiar(account.Address);
        foreach (string address in _store.Settings.Blocked) _gate.Block(address, true);
        return null;
    }

    /// <summary>The key and certificate of this server, made on its first start. Players remember the certificate.</summary>
    internal static (CryptoKey, X509Certificate) Identity(string folder)
    {
        string keyPath = Path.Combine(folder, "server.key"), certificatePath = Path.Combine(folder, "server.crt");
        var key = new CryptoKey();
        var certificate = new X509Certificate();
        if (File.Exists(keyPath) || File.Exists(certificatePath))
        {
            if (key.Load(keyPath) == Error.Ok && certificate.Load(certificatePath) == Error.Ok) return (key, certificate);
            throw new InvalidDataException($"The server's key in {folder} cannot be read. Restore server.key and server.crt from a backup. If you delete both, every player is asked whether they trust the new one.");
        }
        var crypto = new Crypto();
        key = crypto.GenerateRsa(2048);
        certificate = crypto.GenerateSelfSignedCertificate(key, $"CN={Wire.CertificateName}", "20200101000000", "20991231235959");
        if (key.Save(keyPath) != Error.Ok || certificate.Save(certificatePath) != Error.Ok) throw new IOException($"The server's key could not be written to {folder}.");
        return (key, certificate);
    }

    public override void _Process(double delta)
    {
        StartRound();
        Timed("tasks", () => { while (_due.TryDequeue(out var action)) action(); });
        Timed("messages", Receive);
        Timed("groups", SendParties);
        double now = Now;
        Timed("zones", () => TickZones(delta));
        SendGuildNews(now);
        SendDkpNews(now);
        if (now >= _nextMoves)
        {
            _nextMoves = now + MoveSeconds;
            Timed("movement", SendMoves);
        }
        if (now >= _nextSweep)
        {
            _nextSweep = now + 1;
            SweepOffers();
            SweepPlaces();
            SweepTrades();
            SweepStalls();
            SweepCalls();
            SweepGuilds();
            SweepDkp();
            SweepDuels();
            SweepBodies();
            SweepWars();
            SweepRivals();
            SweepWatch();
            SweepStaff();
            SweepOmens();
            SweepGuard();
            SweepCounts();
            SweepStrain();
            Sweep(now);
            if (now >= _nextName) UpdateName();
            if (now >= _nextBackup) Backup();
            if (File.Exists(UpdateFile)) { File.Delete(UpdateFile); Print("A newer version is being installed."); Stop(ForUpdate); }
        }
        CountFrame();
        if (_stopAt is not { } end || now < end && _guests.Count > 0) return;
        // The router is told to close the port, but a slow one does not hold up the end.
        if (!_door.IsCompleted && now < _stopAt + 6) return;
        _stopAt = null;
        SetProcess(false);
        // A file that cannot be written must not keep the server from ending.
        try
        {
            ShowGuard();
            CloseZones();
            WriteCounts(true);
            _page?.Dispose();
            _host.Destroy();
            // What it has said last is still on the way through the gate.
            System.Threading.Thread.Sleep(100);
            _gate?.Dispose();
        }
        catch (Exception ex) { GD.PushError("Stopping went wrong: " + ex); }
        Log("The server has stopped.");
        Stopped?.Invoke(_ending);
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
                    peer.SetTimeout(32, 10_000, 45_000);
                    // ENet takes a game that stands still for a moment, while it loads a zone, for a bad line. It then throws away all movement
                    // for seconds and slows down everything else. This little traffic needs no brake. It holds for both directions.
                    peer.ThrottleConfigure(5000, 2, 0);
                    // Whoever came in now would hold up the end and be sent away again.
                    var way = _gate?.Of(peer.GetRemotePort());
                    if (way is not { Ended: false } || _stopAt != null)
                    {
                        peer.PeerDisconnectNow();
                        if (way != null) _gate!.End(way);
                        break;
                    }
                    _gate!.Meet(way);
                    _guests[id] = new Guest(peer, way.Address, Now) { Way = way };
                    break;
                case ENetConnection.EventType.Disconnect:
                    if (_guests.TryGetValue(id, out var going) && going.Way is { } done) _gate?.End(done);
                    if (_guests.TryGetValue(id, out var fighter) && StaysBehind(fighter, (int)got[2])) break;
                    if (_guests.Remove(id, out var left) && !HoldPlace(left, (int)got[2])) Depart(left);
                    break;
                case ENetConnection.EventType.Receive:
                    byte[] data = peer.GetPacket();
                    if (!_guests.TryGetValue(id, out var guest) || guest.Closing && (data.Length == 0 || data[0] != (byte)Msg.Save)) break;
                    if (guest.Closing ? guest.Work.Tired : Overdoes(guest, data)) break;
                    double began = _step.Elapsed.TotalMilliseconds;
                    (_sent, _speaker) = (0, guest);
                    try { Handle(guest, data); }
                    catch (Exception ex) when (ex is EndOfStreamException or InvalidDataException or FormatException or ArgumentException or OverflowException)
                    {
                        LogOften($"A message from {Describe(guest)} made no sense and ended their connection: {ex.Message}");
                        Close(guest, "The server did not understand your game.");
                    }
                    catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                    {
                        // A full disk or a file that another program holds. What the others sent still counts.
                        Log($"Something from {Describe(guest)} could not be written to the disk: {ex.Message}");
                    }
                    catch (Exception ex) when (ex is not OutOfMemoryException)
                    {
                        // A mistake of the server's own, which the message only brought to light. Everybody else goes on.
                        Stumbled(guest, data[0], ex);
                    }
                    finally { Weigh(data, began); Tire(guest, began); }
                    break;
            }
        }
    }

    private static string Describe(Guest g) => g.Look?.Name ?? g.Account?.Name ?? g.Address;

    private void Send(Guest to, Msg kind, Action<BinaryWriter>? body = null) => Send(to, Wire.Pack(kind, body));
    /// <summary>Two can leave in the same moment. The second is then already gone when the others are told about the first.</summary>
    private static void Send(Guest to, byte[] data, bool steady = true)
    {
        if (to.Post is { } post) { post.Enqueue(data); return; }
        if (to.Peer == null || to.Peer.GetState() != ENetPacketPeer.PeerState.Connected) return;
        _sent += data.Length;
        to.Peer.Send(steady ? Wire.Steady : Wire.Quick, data, steady ? (int)ENetPacketPeer.FlagReliable : 0);
    }

    /// <summary>Everybody in the zone who may see them. Hidden game masters are seen only by others.</summary>
    private IEnumerable<Guest> Near(Guest who) => InZone(who).Where(g => Sees(g, who));
    private IEnumerable<Guest> InZone(Guest who) => _guests.Values.Where(g => g != who && g != who.Keeper && g.Playing && !g.Underway && g.Zone == who.Zone);

    private void Handle(Guest guest, byte[] data)
    {
        if (data.Length == 0 || data.Length > (guest.Account == null ? Wire.MaxBeforeLogin : Wire.MaxMessage)) throw new InvalidDataException("Its size is wrong.");
        using var r = Wire.Open(data);
        var kind = (Msg)r.ReadByte();
        if (!guest.Greeted && kind != Msg.Hello || guest.Account == null && kind is not (Msg.Hello or Msg.Login or Msg.Ticket or Msg.Resume)) throw new InvalidDataException("It came too early.");
        if (guest.Underway && IsOfZone(kind) || Refuses(guest, kind)) return;
        switch (kind)
        {
            case Msg.Hello:
                if (r.ReadUInt32() != Wire.Magic) throw new InvalidDataException("It is not from this game.");
                int protocol = r.ReadInt32();
                guest.Greeted = true;
                Send(guest, Msg.Welcome, w => { w.Write(Wire.Protocol); w.Write(_store.Settings.Name); w.Write(_certificate); w.Write(_guests.Values.Count(g => g is { Playing: true, Body: null } && !IsHidden(g.Character))); w.Write(_store.Settings.JoinPassword != ""); w.Write(Ticket.MarkOf(_store.Settings.LoginKey)); });
                if (protocol != Wire.Protocol) CloseSoon(guest);
                break;
            case Msg.Login: Login(guest, r.ReadShort(), r.ReadShort(100), r.ReadShort(), r.ReadBoolean()); break;
            case Msg.Ticket: TakeTicket(guest, r.ReadShort(Ticket.MostLetters), r.ReadShort()); break;
            case Msg.Resume: Resume(guest, r.ReadShort()); break;
            case Msg.Enter: Enter(guest, r.ReadShort(), r.ReadShort(), PlayerLook.Read(r), PlayerMove.Read(r)); break;
            case Msg.Leave: Depart(guest); break;
            case Msg.Underway: StepOut(guest); break;
            case Msg.Save:
                string character = r.ReadShort();
                uint number = r.ReadUInt32();
                string text = r.ReadText(ServerStore.MostCharacter);
                _longestSave = Math.Max(_longestSave, text.Length);
                if (!guest.Work.Saves.Spend(text.Length, Now)) { Dismiss(guest, "saves"); break; }
                string? stranger = null;
                string? problem = character != guest.Character ? "That character is not in the world."
                    : _store.Keep(guest.Account!, character, text, at => WhyClosed(guest, guest.Zone, at), draft => stranger = WhyOther(guest, draft));
                if (stranger != null) Suspect(guest, CheatKind.Character, CheatGrade.Certain, stranger, problem != null);
                if (problem == null) { Audit(guest, text); Reshine(guest); }
                if (problem != null) Log($"A save of {Describe(guest)} was refused: {problem}");
                Send(guest, Msg.Saved, w => { w.Write(number); w.Write(problem ?? ""); });
                break;
            case Msg.Delete: Delete(guest, r.ReadShort()); break;
            case Msg.Password: ChangePassword(guest, r.ReadShort(100), r.ReadShort(100)); break;
            case Msg.Move:
                if (guest.Look == null) break;
                var move = PlayerMove.Read(r);
                if (Strays(guest, move) || !Believes(guest, move)) break;
                // It was overtaken on the way. Without this the player would jump back for a moment.
                if (guest.Move is { } known && unchecked(known.Time - move.Time) is > 0 and < 5000) break;
                bool fell = move.Health == 0 && guest.Move is { Health: > 0 };
                guest.Move = move;
                guest.Moved = true;
                _zones.TryGetValue(guest.Zone, out var there);
                there?.Move(guest.Id, guest.Move.Value);
                if (fell) there?.Fell(guest.Id);
                break;
            case Msg.Gesture:
                byte gesture = r.ReadByte();
                if (guest.Look != null) ShowGesture(guest, gesture);
                break;
            case Msg.Reach: ShowReach(guest, r); break;
            case Msg.Gear: ShowGear(guest, r); break;
            case Msg.Landed: ShowLanding(guest, r); break;
            case Msg.Appeared:
                var look = PlayerLook.Read(r);
                if (guest.Look == null) break;
                guest.Discord = look.Red;
                guest.Look = Titled(guest.Character, look with { Name = guest.Look.Name, Prismatic = MayShine(guest, guest.Character, look), Trades = _stalls.ContainsKey(guest.Id), Red = IsRed(look.Red, look.Level) });
                NoteMember(guest);
                foreach (var other in Near(guest)) Show(other, guest);
                if (_people.TryGetValue(guest.Id, out var person)) person.SetLevel(Math.Clamp((int)look.Level, 1, ClassicLeveling.LastLevel));
                if (_zones.TryGetValue(guest.Zone, out var around)) around.Grown(guest.Id, look.Level);
                TellParties();
                break;
            case Msg.Chat: Talk(guest, r.ReadByte(), r.ReadShort(), r.ReadShort(Wire.MaxChat), Tongue.Read(r)); break;
            case Msg.Staff: HandleStaff(guest, r); break;
            case Msg.WorldSettings: ChangeSettings(guest, r.ReadByte(), r.ReadInt32()); break;
            case Msg.ShareTells: ShareTells(guest, r); break;
            case Msg.Bank: TellBank(guest); break;
            case Msg.Give: TakeGift(guest, r.ReadInt32(), r.ReadBlock()); break;
            case Msg.Who:
                Send(guest, Msg.Who, w =>
                {
                    var all = _guests.Values.Where(g => g.Playing && Sees(guest, g)).ToList();
                    w.Write((ushort)all.Count);
                    foreach (var g in all) { g.Look!.Listed.Write(w); w.Write(g.Look.Hides ? "" : g.Zone); }
                });
                break;
            case >= Msg.Hit and <= Msg.TakeDropped or >= Msg.ShopOpen and <= Msg.ShopGive or Msg.PetGift or Msg.Push or Msg.Drag or Msg.Drain or Msg.Row or Msg.Egg or Msg.Proven or Msg.Repop:
                if (guest.Look != null && _zones.TryGetValue(guest.Zone, out var zone)) zone.Handle(guest.Id, kind, r);
                break;
            case Msg.Relic: ClaimRelic(guest, r.ReadInt32()); break;
            case Msg.RainEnds:
                if (guest.Look == null) break;
                Weather.End(ZoneCopy.CodeOf(guest.Zone), _rainEnds[ZoneCopy.CodeOf(guest.Zone)] = GameClock.Exact);
                foreach (var near in _guests.Values.Where(g => g.Playing && ZoneCopy.CodeOf(g.Zone) == ZoneCopy.CodeOf(guest.Zone))) TellRain(near);
                break;
            case >= Msg.Party and <= Msg.Aid: HandleParty(guest, kind, r); break;
            case Msg.CopyAsk: AskForCopy(guest, r.ReadShort(), r.ReadBoolean(), (CopyPick)r.ReadByte()); break;
            case >= Msg.Graves and <= Msg.Consent: HandleGrave(guest, kind, r); break;
            case >= Msg.TradeAsk and <= Msg.TradeEnd: HandleTrade(guest, kind, r); break;
            case >= Msg.StallOpen and <= Msg.StallSold: HandleStall(guest, kind, r); break;
            case Msg.Pet:
                byte slot = r.ReadByte();
                var pet = PetLook.Read(r);
                if (guest.Look != null) ShowPet(guest, slot, pet);
                break;
            case Msg.PetMoves:
                if (guest.Look != null) MovePets(guest, r);
                break;
            case >= Msg.BotAsk and <= Msg.BotClear: HandleBots(guest, kind, r); break;
            case >= Msg.DuelAsk and <= Msg.DuelEnd: HandleDuel(guest, kind, r); break;
            case >= Msg.RoomJoin and <= Msg.RoomInvite: HandleRoom(guest, kind, r); break;
            case >= Msg.Split and <= Msg.Inspected: HandleSocial(guest, kind, r); break;
            case >= Msg.Rivals and <= Msg.RivalGift: HandleKilling(guest, kind, r); break;
            case >= Msg.GuildAsk and <= Msg.GuildWord: HandleGuild(guest, kind, r); break;
            case >= Msg.Vouch and <= Msg.Reports: HandleWatch(guest, kind, r); break;
            default: throw new InvalidDataException($"Its kind {(byte)kind} is unknown.");
        }
    }

    // ------------------------------------------------------------------------------------------------ login

    private void Login(Guest guest, string name, string password, string joinPassword, bool create)
    {
        if (guest.Checking || guest.Account != null) return;
        if (IsCommon) { Send(guest, Msg.Refused, w => w.Write("This server belongs to a common login. Your game may be too old for it.")); return; }
        if (WhyWait(guest.Address, name) is { } wait) { Send(guest, Msg.Refused, w => w.Write(wait)); return; }
        if (IsCrowded(guest)) { Send(guest, Msg.Refused, w => w.Write("Too many people are logging in right now. Try again in a moment.")); return; }
        if (create)
        {
            if (!_store.Admits(joinPassword)) { Fail(guest, "The server password is not right."); return; }
            string? problem = _store.IsBanned(guest.Address) ? "The host does not let new accounts in from your address." : ServerStore.WhyNotAccount(name, password)
                ?? (_store.Find(name) != null ? "That account name is taken." : LacksRoom() ? "This server has no room for new accounts right now. Tell the host." : _newcomers.Admit(guest.Address, Now));
            if (problem != null) { Send(guest, Msg.Refused, w => w.Write(problem)); return; }
        }
        var account = _store.Find(name);
        CheckPassword(guest, () => create ? (true, ServerStore.Make(name, password)) : (ServerStore.Matches(account, password), null), (right, made) =>
        {
            if (made != null)
            {
                if (!_store.Add(made)) { Send(guest, Msg.Refused, w => w.Write("That account name is taken.")); return; }
                account = made;
                Log($"New account {name}.");
            }
            // Several tries can be under way at once. The last of them do not count if the earlier ones were already too many.
            if (WhyWait(guest.Address, name) is { } later) Send(guest, Msg.Refused, w => w.Write(later));
            else if (!right) Fail(guest, "The account name or password is not right.", name);
            else if (account!.Banned) Send(guest, Msg.Refused, w => w.Write(BanText(account)));
            else if (SuspendText(account) is { } suspended) Send(guest, Msg.Refused, w => w.Write(suspended));
            else Accept(guest, account!);
        });
    }

    private ushort NextId()
    {
        do _lastId++; while (_lastId == 0 || _bots.ContainsKey(_lastId) || _guests.Values.Any(g => g.Id == _lastId) || _held.Values.Any(h => h.Id == _lastId));
        return _lastId;
    }

    /// <summary>A player changes their own password. Nobody else is logged in with the old one, because an account is only here once.</summary>
    private void ChangePassword(Guest guest, string old, string wanted)
    {
        if (guest.Checking || guest.Account is not { } account) return;
        void Answer(string problem, string key = "") => Send(guest, Msg.PasswordSet, w => { w.Write(problem); w.Write(key); });
        if (IsCommon) { Answer("Your password belongs to the login server, not to this one."); return; }
        if (WhyWait(guest.Address, account.Name) is { } wait) { Answer(wait); return; }
        if (ServerStore.WhyNotPassword(wanted, account.Name) is { } wrong) { Answer(wrong); return; }
        if (IsCrowded(guest)) { Answer("Too many people are logging in right now. Try again in a moment."); return; }
        CheckPassword(guest, () => ServerStore.Matches(account, old) ? (true, ServerStore.Make(account.Name, wanted)) : (false, null), (_, fresh) =>
        {
            if (guest.Account != account) return;
            if (fresh == null) { NoteFailure(guest, "The old password is not right.", account.Name); Answer("The old password is not right."); return; }
            ForgetFailures(guest.Address, account.Name);
            _store.ChangePassword(account, fresh);
            Log($"{account.Name} has changed their password.");
            Answer("", _store.Begin(account, guest.Address));
        });
    }

    private void Accept(Guest guest, Account account, bool resumes = false)
    {
        ForgetFailures(guest.Address, account.Name);
        if (guest.Way != null) _gate?.LoggedIn(guest.Way);
        TakeAwayBodies(account);
        if (resumes) TakeOver(guest, account);
        foreach (var old in _guests.Values.Where(g => g.Account == account).ToList())
        {
            Close(old, "Your account has logged in from somewhere else.");
            // The new game has just read the characters. A late save would only be lost again.
            old.Character = "";
        }
        guest.Account = account;
        guest.Resumed = resumes;
        guest.Id = _held.TryGetValue(account.Name, out var held) ? held.Id : NextId();
        Log(resumes ? $"{account.Name} is connected again." : $"{account.Name} logged in.");
        string key = resumes ? "" : _store.Begin(account, guest.Address);
        var own = _store.Of(account).OrderBy(c => File.GetLastWriteTimeUtc(Path.Combine(_store.CharacterFolder, c.Id + ".json"))).ToList();
        Send(guest, Msg.LoggedIn, w =>
        {
            w.Write(guest.Id);
            w.Write(_store.Settings.World);
            w.Write(GameClock.Exact);
            w.Write((byte)Expansions.Open);
            RecoveryRates.Current.Write(w);
            w.Write(account.Debug);
            w.Write(key);
            w.Write(own.Count);
            foreach (var save in own)
            {
                w.Write(save.Id);
                w.WriteText(File.ReadAllText(Path.Combine(_store.CharacterFolder, save.Id + ".json")));
            }
            var names = _store.Names.ToList();
            w.Write(names.Count);
            foreach (string name in names) w.Write(name);
        });
        if (account.WorldSettings) TellSettings(guest);
    }

    // ------------------------------------------------------------------------------------------------ in the world

    private void Enter(Guest guest, string character, string zone, PlayerLook look, PlayerMove move)
    {
        string? problem = _store.WhyNotCharacter(guest.Account!, character, look.Name)
            ?? (CharacterCreationRules.ValidateName(look.Name) is { Length: > 0 } wrong ? wrong : null);
        if (!Enum.IsDefined((RaceId)look.Race) || !Enum.IsDefined((ClassId)look.Class) || !Enum.IsDefined((GenderId)look.Gender)) problem ??= "This server does not know such a character.";
        problem ??= _guests.Values.Any(g => g != guest && g.Playing && g.Look!.Name.Equals(look.Name, StringComparison.OrdinalIgnoreCase)) || _bots.Values.Any(b => b.Called.Equals(look.Name, StringComparison.OrdinalIgnoreCase)) ? "That name is already in use on this server." : null;
        problem ??= WhyClosed(guest, guest.Zone != "" && guest.Character == character ? guest.Zone : _store.Of(guest.Account!).FirstOrDefault(c => c.Id == character)?.Zone ?? "", zone, character);
        problem ??= WhyNotCopy(guest, character, zone) ?? (_copies.TryGetValue(zone, out var copy) && !Visits(character, zone) && IsFullFor(copy, character) ? RaidCopies.NoRoom(copy.Gate) : null);
        problem ??= WhyNotTravel(guest, zone);
        Send(guest, Msg.Entered, w => w.Write(problem ?? ""));
        if (problem != null) { Log($"{Describe(guest)} may not enter: {problem}"); return; }
        bool arrives = guest.Look == null, back = _held.Remove(guest.Account!.Name, out var place) && place.Name == look.Name;
        Depart(guest, quiet: true);
        // The first visit to a zone can take longer than their test players would wait.
        if (guest.Underway && guest.Fellows is { } fellows) guest.Fellows = (fellows.Names, Now + FellowSeconds);
        guest.Underway = false;
        foreach (var other in _copies.Values) other.Coming.Remove(character);
        (guest.Discord, guest.Rivals, guest.KillingTold, guest.Condition) = (look.Red, [], null, null);
        (guest.Character, guest.Zone, guest.Look, guest.Move, guest.Moved) = (character, zone, Titled(character, look with { Prismatic = MayShine(guest, character, look), Trades = false, Red = IsRed(look.Red, look.Level) }), move, true);
        foreach (var other in Near(guest)) Show(other, guest);
        foreach (var other in InZone(guest).Where(g => Sees(guest, g))) Show(guest, other);
        foreach (var bot in _bots.Values.Where(b => b.Playing && b.Zone == zone)) Show(guest, bot);
        JoinParties(guest);
        SendDues(guest);
        OfferRaise(guest);
        TellRelic(guest);
        TellOmen(guest);
        TellRain(guest);
        TellWaits(guest);
        JoinGuild(guest, arrives);
        StartWatch(guest);
        ShareZone(guest);
        WelcomeStaff(guest, arrives);
        Log(arrives ? $"{look.Name} enters the world in {zone}." : $"{look.Name} is now in {zone}.");
        if (arrives && _store.Settings.Greeting != "") Tell([guest], _store.Settings.Greeting);
        if (arrives) Tell(MayHearOf(character).Where(g => g != guest).ToList(), back ? $"{look.Name} is back." : $"{look.Name} has come online.");
    }

    /// <summary>When a spell last ended the rain, for each zone where one has.</summary>
    private readonly Dictionary<string, double> _rainEnds = new();

    private void TellRain(Guest guest)
    {
        if (_rainEnds.TryGetValue(ZoneCopy.CodeOf(guest.Zone), out double at)) Send(guest, Msg.RainEnds, w => { w.Write(ZoneCopy.CodeOf(guest.Zone)); w.Write(at); });
    }

    private void Delete(Guest guest, string character)
    {
        string? name = _store.Of(guest.Account!).FirstOrDefault(c => c.Id == character)?.Draft.Name;
        var guild = _store.GuildOf(character);
        // The same account can be here twice.
        string? problem = _guests.Values.Any(g => g.Playing && g.Character == character) ? "That character is in the world." : _store.Delete(guest.Account!, character);
        if (problem == null)
        {
            ForgetGraves(name!);
            if (_store.Feuds.Slain.Remove(character) | _store.Feuds.Owed.Remove(character)) _store.SaveFeuds();
            // Somebody else may lead it now.
            if (guild != null)
            {
                _guildNews.Add(guild);
                Retitle(guild.Members.Select(m => m.Character));
            }
            Log($"{Describe(guest)} deleted the character {name}.");
        }
        Send(guest, Msg.Deleted, w => w.Write(problem ?? ""));
    }

    private void ShowGesture(Guest who, byte gesture)
    {
        foreach (var other in Near(who)) Send(other, Msg.Gesture, w => { w.Write(who.Id); w.Write(gesture); });
    }

    /// <summary>A spell around its caster went off. Everyone else in the zone sees how far it reaches.</summary>
    private void ShowReach(Guest who, BinaryReader r)
    {
        string spell = r.ReadShort();
        float meters = Math.Clamp(r.ReadFinite(), 0f, Wire.MaxReach);
        bool again = r.ReadBoolean();
        if (who.Look == null) return;
        byte[] news = Wire.Pack(Msg.Reach, w => { w.Write(who.Id); w.Write(spell); w.Write(meters); w.Write(again); });
        foreach (var other in Near(who)) Send(other, news, steady: false);
    }

    /// <summary>Web, an empty skin or a cocoon that a player's gear leaves in the world.</summary>
    private void ShowGear(Guest who, BinaryReader r)
    {
        var (sight, x, y, z) = (r.ReadByte(), r.ReadFinite(), r.ReadFinite(), r.ReadFinite());
        if (who.Look == null || !Enum.IsDefined((GearSight)sight)) return;
        byte[] news = Wire.Pack(Msg.Gear, w => { w.Write(who.Id); w.Write(sight); w.Write(x); w.Write(y); w.Write(z); });
        foreach (var other in Near(who)) Send(other, news, steady: (GearSight)sight != GearSight.Web);
    }

    /// <summary>The effect of a spell where it takes hold.</summary>
    private void ShowLanding(Guest who, BinaryReader r)
    {
        var (spell, on, number) = (r.ReadShort(), r.ReadByte(), r.ReadUInt16());
        if (who.Look == null || !Enum.IsDefined((LandsOn)on)) return;
        byte[] news = Wire.Pack(Msg.Landed, w => { w.Write(who.Id); w.Write(spell); w.Write(on); w.Write(number); });
        foreach (var other in Near(who)) Send(other, news, steady: false);
    }

    private void ShowPet(Guest who, byte slot, PetLook pet)
    {
        if (who.Pets.Count >= PetMove.Most && !who.Pets.ContainsKey(slot)) return;
        if (pet.Name == "") who.Pets.Remove(slot);
        else who.Pets[slot] = pet;
        if (_zones.TryGetValue(who.Zone, out var zone)) zone.ShowPet(who.Id, slot, pet);
        foreach (var other in Near(who)) Send(other, Msg.Pet, w => { w.Write(who.Id); w.Write(slot); pet.Write(w); });
    }

    private void MovePets(Guest who, BinaryReader r)
    {
        var (time, moves) = PetMove.ReadAll(r);
        if (_zones.TryGetValue(who.Zone, out var zone)) zone.MovePets(who.Id, moves);
        foreach (var other in Near(who)) Send(other, Wire.Pack(Msg.PetMoves, w => { w.Write(who.Id); PetMove.WriteAll(w, time, moves); }), steady: false);
    }

    private void Show(Guest to, Guest who)
    {
        Send(to, Msg.Appeared, w => { w.Write(who.Id); who.Look!.Write(w); (who.Move ?? default).Write(w); });
        foreach (var (slot, pet) in who.Pets) Send(to, Msg.Pet, w => { w.Write(who.Id); w.Write(slot); pet.Write(w); });
    }

    /// <summary>What a game says about the zone its player is in.</summary>
    private static bool IsOfZone(Msg kind) => kind is >= Msg.Move and <= Msg.Landed or >= Msg.Hit and <= Msg.TakeDropped or >= Msg.ShopOpen and <= Msg.ShopGive or >= Msg.TradeAsk and <= Msg.TradeEnd
        or >= Msg.StallOpen and <= Msg.StallSold or >= Msg.Pet and <= Msg.BotClear or Msg.RainEnds or Msg.Row or Msg.Egg or Msg.Proven or Msg.Drain or Msg.Gear or Msg.Repop or Msg.Jumped or Msg.RivalBlow;

    /// <summary>The player is behind the loading screen. They keep their group and stay online, but have left the zone.</summary>
    private void StepOut(Guest guest)
    {
        if (guest.Look == null || guest.Underway || guest.Body != null) return;
        LeaveZone(guest, moving: true);
        guest.Pets.Clear();
        (guest.Underway, guest.Moved) = (true, false);
    }

    private void LeaveZone(Guest guest, bool moving)
    {
        DismissBots(guest, moving);
        foreach (var other in Near(guest)) Send(other, Msg.Gone, w => w.Write(guest.Id));
        if (_zones.TryGetValue(guest.Zone, out var left)) left.Part(guest.Id);
        LeaveTrade(guest);
        _stalls.Remove(guest.Id);
        LeaveDuel(guest);
    }

    /// <param name="quiet">They only change zones.</param>
    /// <param name="dropped">They may come back in a moment, so their group waits for them.</param>
    private void Depart(Guest guest, bool quiet = false, bool dropped = false)
    {
        if (guest.Look == null) return;
        string name = guest.Look.Name;
        if (!guest.Underway) LeaveZone(guest, quiet);
        (guest.Look, guest.Move) = (null, null);
        guest.Pets.Clear();
        if (quiet) return;
        guest.Underway = false;
        guest.WatchesGuild = false;
        (guest.WatchesPetitions, guest.PetitionsShown) = (false, "");
        PartGuild(guest.Character);
        ForgetCalls(guest.Id);
        if (dropped)
        {
            TellParties();
            Log($"{name} has lost the connection.");
            Tell(MayHearOf(guest.Character).ToList(), $"{name} has lost the connection.");
            return;
        }
        LeaveParties(guest.Id);
        Log($"{name} has left.");
        Tell(MayHearOf(guest.Character).ToList(), $"{name} has gone offline.");
    }

    private void SendMoves()
    {
        foreach (var zone in _guests.Values.Where(g => g.Playing).GroupBy(g => g.Zone))
        {
            var moved = zone.Concat(_bots.Values.Where(b => b.Playing && b.Zone == zone.Key)).Where(g => g.Moved && g.Move != null).ToList();
            if (moved.Count == 0) continue;
            foreach (var to in zone)
            {
                foreach (var others in moved.Where(g => g != to && g.Keeper != to && Sees(to, g)).Chunk(MovesInOne))
                    Send(to, Wire.Pack(Msg.Moves, w =>
                    {
                        w.Write((byte)others.Length);
                        foreach (var g in others) { w.Write(g.Id); g.Move!.Value.Write(w); }
                    }), steady: false);
            }
            foreach (var g in moved) g.Moved = false;
        }
    }

    private void Tell(IEnumerable<Guest> all, string text)
    {
        foreach (var g in all) Send(g, Msg.Chat, w => { w.Write((byte)UI.ChatKind.System); w.Write(""); w.Write(text); Tongue.Common.Write(w); });
    }

    private static string Plainly(string text) => new(text.Select(c => char.IsControl(c) ? ' ' : c).ToArray());

    /// <summary>Eight lines at once, then two a second.</summary>
    /// <param name="to">Whoever is muted can still write to the staff.</param>
    private bool MayTalk(Guest from, Guest? to = null)
    {
        if (MuteText(from) is { } muted && (to == null || RankOf(to) == StaffRank.None || IsHidden(to.Character))) { Tell([from], muted); return false; }
        from.Talked = Math.Max(from.Talked, Now - 4) + .5;
        if (from.Talked <= Now) return true;
        Tell([from], "You are talking too fast. That was not sent.");
        return false;
    }

    private void Talk(Guest from, byte channel, string to, string text, Tongue tongue)
    {
        if (from.Look == null || !Enum.IsDefined((UI.ChatKind)channel) || string.IsNullOrWhiteSpace(text)) return;
        var kind = (UI.ChatKind)channel;
        if (!MayTalk(from, kind == UI.ChatKind.Tell ? Named(to) : null)) return;
        text = Plainly(text);
        IEnumerable<Guest> hear;
        string speaker = from.Look.Name;
        switch (kind)
        {
            // Through Voice Graft it is the pet that speaks, and it is heard around the pet.
            case UI.ChatKind.Say when to == Wire.FromPet && _zones.TryGetValue(from.Zone, out var zone) && zone.VoiceOf(from.Id) is { } pet:
                speaker = pet.Name;
                hear = InZone(from).Where(g => g.Move is { } m && new Vector3(m.X, m.Y, m.Z).DistanceTo(pet.At) <= SayMeters);
                break;
            case UI.ChatKind.Say or UI.ChatKind.Emote or UI.ChatKind.Yell: hear = InZone(from).Where(g => Apart(g, from) <= SayMeters); break;
            case UI.ChatKind.Shout or UI.ChatKind.Ooc or UI.ChatKind.Auction or UI.ChatKind.General: hear = InZone(from); break;
            case UI.ChatKind.Tell:
                var target = _guests.Values.FirstOrDefault(g => g.Playing && g.Look!.Name.Equals(to, StringComparison.OrdinalIgnoreCase));
                if (target == null || !Sees(from, target) && !_answerable.Contains((target.Character, from.Character))) { Tell([from], $"{to} is not online."); return; }
                if (IsHidden(from.Character)) _answerable.Add((from.Character, target.Character));
                hear = [target];
                break;
            case UI.ChatKind.Group or UI.ChatKind.Raid:
                if (!_people.TryGetValue(from.Id, out var me)) return;
                bool raid = kind == UI.ChatKind.Raid;
                if (raid ? !InRaid(me) : PartyOf(me) == null) { Tell([from], $"You are not in a {(raid ? "raid" : "group")}."); return; }
                hear = (raid ? RosterOf(me).Raiders : PartyOf(me)!.Members).Where(p => p != me).Select(p => GuestOf(IdOf(p))).OfType<Guest>();
                break;
            case UI.ChatKind.Guild:
                if (_store.GuildOf(from.Character) is not { } guild) { Tell([from], "You are not in a guild."); return; }
                if (!MayOf(guild, from.Character).HasFlag(GuildMay.Speak)) { Tell([from], "Your rank may not talk in the guild. That was not sent."); return; }
                hear = Present(guild).Where(g => g != from && MayOf(guild, g.Character).HasFlag(GuildMay.Hear));
                break;
            default: return;
        }
        // Only what is said in the open. Tells, groups, guilds and raids are private, and nothing private ever comes along with a report by itself.
        string line = kind is UI.ChatKind.Say or UI.ChatKind.Emote or UI.ChatKind.Yell or UI.ChatKind.Shout or UI.ChatKind.Ooc or UI.ChatKind.Auction or UI.ChatKind.General ? $"[{kind}] {speaker}: {text}" : "";
        Overhear(from, line);
        foreach (var g in hear.ToList()) { Overhear(g, line); Say(g); if (kind == UI.ChatKind.Tell) MarkTell(from, g, text); }
        void Say(Guest g) => Send(g, Msg.Chat, w => { w.Write(channel); w.Write(speaker); w.Write(text); tongue.Write(w); });
    }

    private static float Apart(Guest a, Guest b)
        => a.Move is { } p && b.Move is { } q ? new Vector3(p.X - q.X, p.Y - q.Y, p.Z - q.Z).Length() : float.MaxValue;

    // ------------------------------------------------------------------------------------------------ leaving

    /// <summary>Tells them why, gives their game a moment to save, and hangs up.</summary>
    private void Close(Guest guest, string why)
    {
        if (guest.Closing) return;
        Send(guest, Msg.Kicked, w => w.Write(why));
        // They stop being in the world, but the last save may still come.
        Depart(guest);
        CloseSoon(guest);
    }

    private void CloseSoon(Guest guest)
    {
        guest.Closing = true;
        double at = Now + 3;
        void Hang()
        {
            if (Now < at) { _later.Add(Hang); return; }
            // Their game may have hung up first.
            if (guest.Peer.IsActive()) guest.Peer.PeerDisconnectLater();
        }
        _later.Add(Hang);
    }

    private readonly List<Action> _later = [];

    private void Sweep(double now)
    {
        SweepRooms();
        foreach (var guest in _guests.Values.ToList())
            if (guest.Account == null && !guest.Closing && !guest.Checking && now - guest.Since > LoginSeconds) CloseSoon(guest);
        var later = _later.ToList();
        _later.Clear();
        foreach (var action in later) action();
    }

    /// <summary>What host.ps1 does after the server: nothing, ask its questions again, or leave the rest to the setup file.</summary>
    private const int ForSetup = 10, ForUpdate = 11;
    private int _ending;

    internal void Stop(int ending = 0)
    {
        if (_stopAt != null) return;
        _ending = ending;
        _stopAt = Now + 8;
        if (_store.Settings.Internet) CloseDoor();
        Log(_guests.Count > 0 ? "Stopping. Players save first." : "Stopping.");
        foreach (var guest in _guests.Values.ToList()) Close(guest, "The server is stopping.");
    }

    // ------------------------------------------------------------------------------------------------ the host's own commands

    /// <summary>Any thread may call this.</summary>
    internal void Command(string line) => _due.Enqueue(() => Run(line.Trim()));

    private void Run(string line)
    {
        string[] parts = line.TrimStart('/').Split(' ', 2, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (parts.Length == 0) return;
        string arg = parts.ElementAtOrDefault(1) ?? "";
        switch (parts[0].ToLowerInvariant())
        {
            case "help":
                Print("who                      Who is playing\nserverpassword <words>   Ask new players for this password. \"off\" asks for none, as at first\naccounts                 List the accounts\npassword <name> <new>    Give an account a new password\nkick <name>              Send a player away\nban <name> [reason]      Send a player away for good. The name of the account or a character\nunban <name>             Let them play again\ndebug <name>             Give a player the debug tools, or take them away. Without a name: who has them\nworldsettings <name> on|off  Let a player change expansions and regeneration from their game. Without a name: who may\nbans                     List who is banned\nblock <address>          Let nothing from an internet address in any more. Without one: which are blocked. unblock ends it\ngm <character> [rank]    Make a character a game master: guide, senior or gm. \"off\" ends it\ngms                      List the game masters\ngmlog [lines]            What the game masters have done\npetitions [number]       Read what players ask for. After the number: take, reply <text>, up or close [text]\nwarn <name> <text>       A warning that they read at once, or when they come back\nmute <name> <time>       They cannot talk for a while, such as 30m, 2h or 3d. unmute ends it\nfreeze <name>            They have to stand still. unfreeze ends it\nsuspend <name> <time>    They cannot log in for a while. unsuspend ends it\nfind <name>              Where somebody is\nhistory <name>           What the game masters and you have done about somebody\nnote <name> <text>       Write something down in it\ngmgive <name> <item>     Give a character an item that they have lost\ngmfought <name>          Let somebody who lost the connection loot the mythical item of the last kill\nreports [number]         Show the reports about cheating, or read one\nreports <number> <what>  Decide: dismiss, warn [text], kick, undo or ban\nreports copies           Show which copy of the game each player has\ncheating [mode]          What to do about cheating: off, report or prevent\nalerts <name>            Let a player hear of reports in the game and decide there, or not\nsay <text>               Tell everyone something\ngreeting [text]          What everybody reads who comes online. \"off\" for nothing\nservername <name>        Another name for this server\nloginkey [key]           Believe a common login, whose login server shows this key. \"off\" for accounts of this server\nzones                    Show the zones that are awake\nweather [zone]           The storm there now, or when the next one comes\nraidwait <hours>         How long whoever beats a raid boss in private waits before the next time. \"clear\" ends every wait\ncopywait <hours>         How long whoever enters a private dungeon or raid is locked to that copy\ncopies <number>          At most so many private raids at once. \"off\" for no limit, as at first\nload                     Show how busy the server is\nexpansions [name]        Show or change which expansions are open\nexperience [percent]     How much experience everybody gets. 100 is the usual, 200 twice that\nrespawn normal|named <percent>  How long creatures take to come back. 100 is the usual, 50 half of that\nrecovery [what] [percent] How fast health and mana regenerate\nsettings                 Open the page with the checkboxes\ninternet on|off          Let players in from outside your home, or not\nduckdns <name> <token>   Keep a free name of duckdns.org on this home's address\nbackup                   Make a backup now. One is made every day\nsetup                    Ask the questions of the first start again\nstop                     Save and stop the server");
                break;
            case "who":
                Print($"{Playing} playing.");
                foreach (var g in _guests.Values.Where(g => g.Playing)) Print($"  {g.Look!.Name}, level {g.Look.Level}, in {ZoneName(g.Zone)}, account {g.Account!.Name}, {g.Peer.GetStatistic(ENetPacketPeer.PeerStatistic.RoundTripTime):0} ms");
                break;
            case "serverpassword": SetJoinPassword(arg); break;
            case "accounts":
                foreach (var a in _store.Accounts) Print($"  {a.Name}: {string.Join(", ", _store.Of(a).Select(c => $"{c.Draft.Name} ({c.Level})"))}");
                if (_store.Accounts.Count == 0) Print("No accounts yet.");
                break;
            case "password" when IsCommon: Print("Passwords belong to the login server. Change it there."); break;
            case "password":
                string[] words = arg.Split(' ', 2);
                if (words.Length < 2 || _store.Find(words[0]) is not { } account) Print("Use: password <account> <new password>");
                else if (ServerStore.WhyNotAccount(account.Name, words[1]) is { } wrong) Print(wrong);
                else { _store.ChangePassword(account, words[1]); Print($"{account.Name} has a new password."); }
                break;
            case "gm": Appoint(arg, Print); break;
            case "gms": ListStaff(Print); break;
            case "gmlog": StaffCommand(null, "log", arg, 0, Print); break;
            case "gmgive": StaffCommand(null, "restore", arg, 0, Print); break;
            case "gmfought": StaffCommand(null, "fought", arg, 0, Print); break;
            case "broadcast": StaffCommand(null, "announce", arg, 0, Print); break;
            case "petition": StaffCommand(null, "petitions", arg, 0, Print); break;
            case "petitions" or "warn" or "mute" or "unmute" or "freeze" or "unfreeze" or "suspend" or "unsuspend" or "find" or "history" or "note" or "revive" or "heal":
                StaffCommand(null, parts[0].ToLowerInvariant(), arg, 0, Print);
                break;
            case "kick":
                var gone = _guests.Values.Where(g => g.Account != null && (arg.Equals(g.Look?.Name, StringComparison.OrdinalIgnoreCase) || arg.Equals(g.Account.Name, StringComparison.OrdinalIgnoreCase))).ToList();
                if (gone.Count == 0) Print("Nobody of that name is here.");
                foreach (var g in gone) { NoteDeed(null, "sends away", g.Account, g.Look?.Name ?? g.Account!.Name, ""); Close(g, "The host has sent you away."); }
                break;
            case "ban": BanSomebody(arg); break;
            case "unban":
                if (_store.Owner(arg) is not { Banned: true } free) Print("Nobody of that name is banned.");
                else { _store.Ban(free, false); NoteDeed(null, "unbans", free, free.Name, ""); Print($"{free.Name} may play here again."); }
                break;
            case "debug": LetDebug(arg); break;
            case "worldsettings": LetSettings(arg); break;
            case "reports" or "report": Reports(arg, Print); break;
            case "cheating": SetWatch(arg); break;
            case "alerts": SetAlerts(arg); break;
            case "block": BlockAddress(arg, true); break;
            case "unblock": BlockAddress(arg, false); break;
            case "bans":
                foreach (var a in _store.Accounts.Where(a => a.Banned)) Print($"  {a.Name}{(a.BanReason == "" ? "" : ": " + a.BanReason)}");
                if (!_store.Accounts.Any(a => a.Banned)) Print("Nobody is banned.");
                break;
            case "internet": SetInternet(arg); break;
            case "expansions" or "expansion": SetExpansion(arg); break;
            case "recovery" or "regen": SetRecovery(arg); break;
            case "respawn": SetRespawn(arg); break;
            case "experience" or "exp" or "xp": SetExperience(arg); break;
            case "killing" or "pvp": SetKilling(arg); break;
            case "settings":
                if (_page == null) Print("The settings page could not be opened when the server started. Use the command expansions.");
                else { Print(_page.Address); OS.ShellOpen(_page.Address); }
                break;
            case "duckdns":
                string[] duck = arg.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                if (duck.Length < 2) { Print("Use: duckdns <name> <token>"); break; }
                (_store.Settings.DuckName, _store.Settings.DuckToken) = (duck[0].ToLowerInvariant().Replace(".duckdns.org", ""), duck[1]);
                _store.SaveSettings();
                UpdateName(true);
                break;
            case "zones": ListZones(); break;
            case "weather":
                foreach (string zone in arg != "" ? [arg.ToLowerInvariant()] : _zones.Keys.Select(ZoneCopy.CodeOf).Distinct().ToArray()) Print($"  {zone}: {Weather.Outlook(zone, GameClock.Exact)}");
                break;
            case "raidwait": SetRaidWait(arg); break;
            case "copywait": SetVisitHours(arg); break;
            case "copies": SetMostCopies(arg); break;
            case "load": ShowLoad(); break;
            case "backup": Backup(); break;
            case "putback": PutBackFromFile(arg); break;
            case "servername": Rename(arg); break;
            case "loginkey": SetLoginKey(arg); break;
            case "greeting" or "motd": SetGreeting(arg); break;
            case "setup": Stop(ForSetup); break;
            case "say": if (arg != "") Tell(_guests.Values.Where(g => g.Playing), "The host says, “" + arg + "”"); break;
            case "stop": case "exit": case "quit": Stop(); break;
            default: Print("Unknown command. Type help."); break;
        }
    }

    private Task _door = Task.CompletedTask;

    private void SetInternet(string arg)
    {
        if (arg is not ("on" or "off")) { Print($"The internet is {(_store.Settings.Internet ? "on" : "off")}. Use: internet on, or internet off"); return; }
        _store.Settings.Internet = arg == "on";
        _store.SaveSettings();
        if (_store.Settings.Internet) OpenDoor();
        else { CloseDoor(); Print("Only players in your home can come in now, unless the port was opened on the router by hand."); }
    }

    private const double NameSeconds = 600;
    private double _nextName;
    private bool _nameTrouble;

    /// <summary>The address of a home changes now and then, so the name is told where it is every ten minutes.</summary>
    private void UpdateName(bool show = false)
    {
        _nextName = Now + NameSeconds;
        if (_store.Settings is not { DuckName: { Length: > 0 } name, DuckToken: { Length: > 0 } token }) return;
        Task.Run(async () =>
        {
            string? problem = await FrontDoor.Name(name, token);
            _due.Enqueue(() =>
            {
                if (problem != null ? show || !_nameTrouble : show || _nameTrouble)
                    Print(problem ?? $"Players find this server at {name}.duckdns.org{(_store.Settings.Port == Wire.DefaultPort ? "" : ":" + _store.Settings.Port)}");
                _nameTrouble = problem != null;
            });
        });
    }

    /// <summary>One order to the router after the other, whatever the host types meanwhile.</summary>
    private void OpenDoor()
    {
        int port = _store.Settings.Port;
        Print("Asking the router to let players in…");
        _door = _door.ContinueWith(_ => { string says = FrontDoor.Open(port); _due.Enqueue(() => Print(says)); });
    }

    private void CloseDoor()
    {
        int port = _store.Settings.Port;
        _door = _door.ContinueWith(_ => FrontDoor.Close(port));
    }

    private void SetJoinPassword(string arg)
    {
        if (arg != "")
        {
            string wanted = arg.Equals("off", StringComparison.OrdinalIgnoreCase) ? "" : arg;
            if (ServerStore.WhyNotJoinPassword(wanted) is { } wrong) { Print(wrong); return; }
            AskNewPlayers(wanted);
        }
        ShowJoining();
    }

    /// <summary>Whoever has an account keeps it and is not asked.</summary>
    private void AskNewPlayers(string password)
    {
        _store.Settings.JoinPassword = password;
        _store.SaveSettings();
    }

    internal void ShowJoining() => Print(_store.Settings.JoinPassword is { Length: > 0 } password
        ? $"New players need the server password: {password}\nType serverpassword off to let in everybody who has the address."
        : "Everybody who has the address can make an account here. To ask new players for a password, type serverpassword and the password.");

    private static string ZoneName(string code) => UI.ZoneNames.Of(code);

    /// <summary>The first start of the program as a server.</summary>
    internal static GameServer? Start(Node host, CmdLineOptions opts, Action<int> leave)
    {
        string folder = opts.ServerData ?? CampCheck.Game.UserFolder.File("server");
        try
        {
            Directory.CreateDirectory(folder);
            File.Delete(Path.Combine(folder, UpdateFileName));
            var server = new GameServer(new ServerStore(folder), opts);
            if (opts.Port is { } port) server._store.Settings.Port = port;
            if (server.Open() is { } problem)
            {
                GD.PrintErr(problem);
                leave(1);
                return null;
            }
            // Thirty rounds a second are plenty, and an idle server should cost nothing.
            Engine.MaxFps = 30;
            StayAwake();
            server.Stopped += leave;
            host.AddChild(server);
            Print($"\n{server._store.Settings.Name} is open on UDP port {server._store.Settings.Port}. Protocol {Wire.Protocol}.\nFiles: {folder}");
            server.ShowJoining();
            server.CountZones();
            if (server._store.Settings.Internet) server.OpenDoor();
            server.UpdateName(true);
            server.WarmWatch();
            server.OpenPage();
            Print("Type help for commands, stop to end.\n");
            new System.Threading.Thread(() =>
            {
                while (Console.In.ReadLine() is { } line) server.Command(line);
            }) { IsBackground = true, Name = "Host commands" }.Start();
            return server;
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException)
        {
            GD.PrintErr("The server cannot start. " + ex.Message);
            leave(1);
            return null;
        }
    }
}
