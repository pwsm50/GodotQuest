using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using Godot;

namespace CampCheck.Net;

// The server's part against cheating: it checks what the games say, writes reports for the host, and carries out what the host decides.
// It never punishes anybody by itself. docs/reference/anti-cheat.md.
internal sealed partial class GameServer
{
    private const double VouchSeconds = 60, KeepSeconds = 3600, NewsSeconds = 300;
    /// <summary>How far away a spell, a bow or a pet can still do something, with a lot to spare.</summary>
    private const float FarMeters = 150f;
    private const double FightWindow = 20;
    private const int MostEvents = 30;

    internal static readonly string[] WatchWords = ["off", "report", "prevent"];
    private static readonly string[] WatchNames = ["Off", "Report only", "Prevent and report"];
    private static readonly string[] WatchAbout = ["The server believes every game.", "The server writes reports about what looks like cheating, but lets it happen.", "The server also refuses what is impossible: blows that are too hard, and places that nobody can have got to."];

    /// <summary>What the server knows about one character while they play, and for an hour after.</summary>
    private sealed class Record
    {
        internal SaveAudit.Reading? Last;
        internal readonly Earnings Earned = new();
        internal readonly List<(double At, long Coins, double Level)> Unexplained = [];
        /// <summary>From the last saves.</summary>
        internal readonly Queue<float> Speeds = new();
        internal readonly List<double> LongJumps = [];
        /// <summary>The next saves only become the new beginning, because the server cannot know what happened before them.</summary>
        internal int Blind;
        /// <summary>The host has heard that the character has gifts of the debug tools without ever having had those.</summary>
        internal bool Claimed;
        internal readonly Queue<string> Events = new();
        internal double Seen;
        /// <summary>When they were last a game master. What they took in Sunset Home may be in the next save only.</summary>
        internal double StaffAt = double.MinValue;
        /// <summary>Since the last save: the hardest blow with a weapon, and the hardest other one that only an item can explain.</summary>
        internal (int Amount, string On)? Hardest, Strongest;
        internal readonly Dictionary<SpawnedNpc, (double From, double Sum)> Fights = new();
        internal double Burned = double.MinValue;
        internal readonly List<double> TooFar = [];
        /// <summary>A save is being read, and the newest that came meanwhile. Those between them are not looked at, or they would pile up.</summary>
        internal bool Reading;
        internal string? Next;
    }

    private readonly Dictionary<string, Record> _records = new();
    private CaseBook? _book;
    private CaseBook Book => _book ??= new(Path.Combine(_store.Folder, "reports"));
    private Task _reading = Task.CompletedTask;

    private int WatchMode => Math.Clamp(_store.Settings.Cheating, 0, 2);
    private bool Prevents => WatchMode == 2;
    /// <summary>Whoever has the debug tools from the host can do everything by right.</summary>
    private bool Watches(Guest guest) => WatchMode > 0 && guest is { Playing: true, Body: null, Account.Debug: false };

    /// <summary>They gave themselves abilities or skills while they had the debug tools, and may use them at any level.</summary>
    private static bool IsGifted(Guest guest) => guest.Account?.Gifted.Contains(guest.Character) == true;

    /// <summary>A save has come. Only with the debug tools does anybody get all abilities or change skills.</summary>
    private void NoteGifts(Guest guest)
    {
        var account = guest.Account!;
        if (_store.Of(account).FirstOrDefault(c => c.Id == guest.Character) is not { } save) return;
        bool has = save.DebugAbilities || save.DebugSkills is { Count: > 0 };
        if (account.Debug) _store.MarkGifted(account, guest.Character, has);
        else if (has && !IsGifted(guest) && WatchMode > 0 && RecordOf(guest) is { Claimed: false } record)
        {
            record.Claimed = true;
            Suspect(guest, CheatKind.Character, CheatGrade.Certain, "The character has the abilities or skills of the debug tools, which the host never gave them.", false);
        }
    }

    private Record RecordOf(Guest guest) => RecordOf(guest.Character);
    private Record RecordOf(string character)
    {
        if (_records.TryGetValue(character, out var record)) return record;
        record = _records[character] = new() { Seen = Now };
        // It was promised before the server began to remember.
        foreach (var due in _store.LedgerOf(character).Dues) record.Earned.Hear(Now, due.Data, null);
        return record;
    }

    private void Remember(Guest guest, string what)
    {
        var events = RecordOf(guest).Events;
        events.Enqueue($"{DateTime.UtcNow:HH:mm:ss} UTC  {what}");
        while (events.Count > MostEvents) events.Dequeue();
    }

    // ------------------------------------------------------------------------------------------------ what the games tell

    private void HandleWatch(Guest guest, Msg kind, BinaryReader r)
    {
        switch (kind)
        {
            case Msg.Vouch: (guest.Copy, guest.System) = (Plainly(r.ReadShort()), Plainly(r.ReadShort())); TakeTraits(guest, r); break;
            case Msg.Jumped: HearJump(guest, new Vector3(r.ReadFinite(), r.ReadFinite(), r.ReadFinite()), Plainly(r.ReadShort())); break;
            case Msg.Tampered:
                string sort = r.ReadShort(), what = Plainly(r.ReadShort()), detail = Plainly(r.ReadShort(OnlineClient.MostSign));
                int times = r.ReadInt32();
                if (WatchMode == 0 || guest.Account is not { Debug: false }) break;
                var (found, sure) = sort switch
                {
                    "memory" => (CheatKind.Memory, CheatGrade.Certain), "clock" => (CheatKind.Clock, CheatGrade.Likely),
                    "debugger" => (CheatKind.Tool, CheatGrade.Unclear), _ => (CheatKind.Tool, CheatGrade.Certain),
                };
                Suspect(guest, found, sure, $"{detail}{(times > 1 ? $" ({times} times)" : "")} [{what}]", sort == "memory");
                break;
            case Msg.Reports:
                string words = r.ReadShort(200);
                if (guest.Account is not { } account || !HearsReports(guest)) { Tell([guest], "Only the host sees the reports about cheating, and players whom the host has named."); break; }
                // Nobody decides about themselves, and a game master not about another one.
                if (int.TryParse(words.Split(' ')[0], out int asked) && Book.Get(asked) is { } about && !MayJudge(guest, about.Account)) { Tell([guest], "That report is for the host."); break; }
                Log($"{account.Name} asks for reports {words}".TrimEnd());
                if (words.Contains(' ')) NoteDeed(guest, "decides about report", null, words, "");
                Reports(words, text => { foreach (string line in text.Split('\n').Take(60)) Tell([guest], line); }, account.Name);
                break;
        }
    }

    /// <summary>Whoever the host has named with alerts, and characters who are a GM.</summary>
    private bool HearsReports(Guest guest) => _store.Settings.Watchers.Contains(guest.Account!.Name, StringComparer.OrdinalIgnoreCase) || RankOf(guest) == StaffRank.GameMaster;
    private bool MayJudge(Guest guest, string account)
        => !account.Equals(guest.Account!.Name, StringComparison.OrdinalIgnoreCase) && (_store.Find(account) is not { } about || _store.HighestOf(about) < StaffRank.GameMaster || _store.Settings.Watchers.Contains(guest.Account.Name, StringComparer.OrdinalIgnoreCase));

    private void StartWatch(Guest guest)
    {
        guest.Track = new();
        guest.EnteredAt = guest.EnteredAt == 0 ? Now : guest.EnteredAt;
        var record = RecordOf(guest);
        record.Seen = Now;
        Remember(guest, $"entered {ZoneName(guest.Zone)}");
        LookForEvader(guest);
        if (record.Last != null || guest.Reading == guest.Character) return;
        guest.Reading = guest.Character;
        string id = guest.Character;
        // A game that comes back after the server was gone may have gone on by itself for a moment.
        if (guest.Resumed) record.Blind = 1;
        string path = Path.Combine(_store.CharacterFolder, id + ".json");
        if (!File.Exists(path)) { record.Last = SaveAudit.Nothing(GameplaySession.Sketch(guest.Look!.Name, (RaceId)guest.Look.Race, (ClassId)guest.Look.Class, (GenderId)guest.Look.Gender)); return; }
        string text = File.ReadAllText(path);
        Study(text, id, reading => { if (record.Last == null) TakeSpeed(record, record.Last = reading); });
    }

    /// <summary>One save after the other, on another thread, because it takes a moment.</summary>
    private void Study(string text, string id, Action<SaveAudit.Reading> then, Action? failed = null)
        => _reading = _reading.ContinueWith(_ =>
        {
            try
            {
                var reading = SaveAudit.Read(text, id);
                _due.Enqueue(() => then(reading));
            }
            catch (Exception ex) { _due.Enqueue(() => { LogOften($"A character could not be checked: {ex}"); failed?.Invoke(); }); }
        }, TaskScheduler.Default);

    private static void TakeSpeed(Record record, SaveAudit.Reading reading)
    {
        record.Speeds.Enqueue(reading.Speed);
        while (record.Speeds.Count > 4) record.Speeds.Dequeue();
    }

    /// <summary>The server has kept a new save. Compares it with the one before.</summary>
    private void Audit(Guest guest, string text)
    {
        NoteGifts(guest);
        if (WatchMode == 0) { _records.Remove(guest.Character); return; }
        Audit(guest, guest.Character, text);
    }

    private void Audit(Guest guest, string id, string text)
    {
        var record = RecordOf(id);
        if (record.Reading) { record.Next = text; return; }
        record.Reading = true;
        void Done()
        {
            record.Reading = false;
            if (record.Next is not { } next) return;
            record.Next = null;
            if (WatchMode > 0) Audit(guest, id, next);
        }
        record.Seen = Now;
        if (guest.Account!.Debug) record.Blind = Math.Max(record.Blind, 1);
        if (IsStaff(guest.Account, id)) record.StaffAt = Now;
        if (guest.OwnCreatures) record.Blind = Math.Max(record.Blind, 2);
        bool blind = record.Blind > 0;
        if (blind) record.Blind--;
        var account = guest.Account;
        Study(text, id, reading =>
        {
            Done();
            var before = record.Last;
            record.Last = reading;
            TakeSpeed(record, reading);
            record.Earned.Forget(Now);
            if (before != null && !blind)
            {
                var shared = (_vaults.GetValueOrDefault(account.Name) ?? before.Save.Bank, Newest(account, reading));
                List<string>? taken = Now - record.StaffAt < 60 ? [] : null;
                foreach (var finding in SaveAudit.Compare(before, reading, record.Earned, record.Unexplained, Now, shared, id => QuestDatabase(id), taken))
                    Suspect(guest, finding.Kind, finding.Grade, finding.Text, false, before.Text == "" ? null : before.Text, reading.Text);
                if (taken?.Count > 0) NoteDeed(guest, "takes from Sunset Home", null, string.Join(", ", taken), "");
                bool gifted = account.Gifted.Contains(id);
                int hard = Math.Max(gifted ? FightLimits.Blow(FightLimits.Most) : before.Blow, reading.Blow);
                int strong = Math.Max(FightLimits.Blow(gifted ? FightLimits.Most : reading.Save.Level), Math.Max(before.Magic, reading.Magic));
                if (record.Strongest is { } spell && spell.Amount > strong)
                    Suspect(guest, CheatKind.Damage, CheatGrade.Likely, $"Struck {spell.On} for {spell.Amount:N0} with a spell. Nothing that the character can cast or has does more than {strong:N0}.", false, before.Text, reading.Text);
                if (record.Hardest is { } blow && blow.Amount > hard)
                    Suspect(guest, CheatKind.Damage, CheatGrade.Unclear, $"Struck {blow.On} for {blow.Amount} with a weapon. With everything that the character has, about {hard} is the most.", false, before.Text, reading.Text);
            }
            (record.Hardest, record.Strongest) = (null, null);
            _vaults[account.Name] = Newest(account, reading);
            if (guest.Look != null) JudgeSpeed(guest);
        }, Done);
    }

    /// <summary>The bank places that the characters of an account share, as they were at the last save of one of them.</summary>
    private readonly Dictionary<string, Vault?> _vaults = new(StringComparer.OrdinalIgnoreCase);
    private Vault? Newest(Account account, SaveAudit.Reading reading)
        => _store.Of(account).Where(c => c.Id != reading.Save.Id).Select(c => c.Bank).Append(reading.Save.Bank).OfType<Vault>().MaxBy(v => v.SharedStamp);

    private QuestDef? QuestDatabase(string id) => _zones.Values.Select(z => z.Game.Content.Zone.Quests.FirstOrDefault(q => q.Id == id)).FirstOrDefault(q => q != null);

    /// <summary>A creature is dead, and the server knows who learns from it and who may take what it had.</summary>
    private void Credit(SpawnedNpc npc, string zone, IReadOnlyCollection<ushort> shares, ushort looter, IEnumerable<int> extra, LootRoll left)
    {
        if (WatchMode == 0) return;
        foreach (ushort id in shares)
            if (GuestOf(id) is { } guest && RecordOf(guest) is { Last: { } last } record)
            {
                var who = last.Who ?? new CharacterState(last.Save.Draft);
                int modifier = Experience.ZoneModifier(Shared.EqAssetsIndex.CleanKey(zone)), level = Math.Max(1, npc.Def.Level);
                record.Earned.Xp(Now, (long)(1.1 * Math.Max(Experience.ForKill(who, level, modifier, shares.Count), Experience.ForKill(who, level, modifier, Math.Min(6, shares.Count)))) + 10);
            }
        if (GuestOf(looter) is not { } winner) return;
        var earned = RecordOf(winner).Earned;
        earned.Coins(Now, left.Copper);
        foreach (var drop in left.Drops) earned.Things(Now, drop);
        foreach (int item in extra) earned.Item(Now, DroppedItems.FindId(item));
    }

    // ------------------------------------------------------------------------------------------------ fights

    /// <summary>Somebody says that they have struck a creature. Returns how much of that counts.</summary>
    private int Judge(ushort id, SpawnedNpc npc, int hp, Vector3 at, int amount, bool melee, bool pet)
    {
        var someone = SomeoneOf(id);
        var guest = someone?.Keeper ?? someone;
        if (guest == null || !Watches(guest) || amount <= 0) return amount;
        var record = RecordOf(guest);
        int level = someone == guest && IsGifted(guest) ? FightLimits.Most : Math.Max(someone!.Look!.Level, pet ? npc.Def.Level : 0), usual = FightLimits.Blow(level), most = Math.Max(usual, FightLimits.AnyItem);
        string name = npc.Def.Name;
        float far = at.DistanceTo(new Vector3(npc.WorldX, npc.WorldY, npc.WorldZ));
        if (far > FarMeters)
        {
            record.TooFar.RemoveAll(t => Now - t > 60);
            record.TooFar.Add(Now);
            // One or two may have been on the way when a spell took them elsewhere.
            if (record.TooFar.Count == 5) Suspect(guest, CheatKind.Reach, CheatGrade.Likely, $"Struck {name} five times within a minute from more than {FarMeters:0} m away, last from {far:0} m.", Prevents);
            return Prevents ? 0 : amount;
        }
        if (FightLimits.MayKillAtOnce(level, npc.Def.Level, amount) && amount > most) return amount;
        if (amount > most && level >= FightLimits.BurnFrom && amount <= FightLimits.BurnDamage && Now - record.Burned > FightLimits.BurnSeconds) { record.Burned = Now; return amount; }
        if (amount > most)
        {
            Suspect(guest, CheatKind.Damage, CheatGrade.Certain, $"Struck {name} (level {npc.Def.Level}) for {amount:N0}{(melee ? " with a weapon" : " with a spell")}. At level {level} no blow can do more than {most:N0}.", Prevents);
            return Prevents ? 0 : amount;
        }
        if (amount > usual && !melee && !pet && guest == someone && amount > (record.Strongest?.Amount ?? 0)) record.Strongest = (amount, name);
        if (melee && !pet && guest == someone && amount > (record.Hardest?.Amount ?? 0)) record.Hardest = (amount, name);
        // More than it has left does nothing, and several blows can be on the way when it dies.
        int counts = Math.Min(amount, Math.Max(0, hp));
        var fight = record.Fights.GetValueOrDefault(npc, (Now, 0));
        double seconds = Now - fight.From;
        if (seconds > FightWindow) (fight, seconds) = ((Now, 0), 0);
        fight.Sum += counts;
        double may = 2.0 * Math.Max(usual, guest == someone && !pet && record.Last is { } last ? last.Magic : most) + FightWindow * FightLimits.PerSecond(level);
        if (fight.Sum > may)
        {
            // A test player's blows are their keeper's, and several can strike the same creature.
            int hands = 1 + _bots.Values.Count(b => b.Keeper == guest && b.Playing);
            if (fight.Sum > may * hands)
            {
                Suspect(guest, CheatKind.Damage, CheatGrade.Likely, $"Did {fight.Sum:N0} damage to {name} (level {npc.Def.Level}) within {Math.Max(1, seconds):0} seconds. At level {level} about {may:N0} is the most.", Prevents);
                record.Fights[npc] = (Now, may * hands);
                return Prevents ? 0 : amount;
            }
        }
        record.Fights[npc] = fight;
        return amount;
    }

    /// <summary>A spell that hurts a creature over time.</summary>
    private void Judge(ushort id, SpawnedNpc npc, ActiveEffect effect)
    {
        var someone = SomeoneOf(id);
        var guest = someone?.Keeper ?? someone;
        if (guest == null || !Watches(guest)) return;
        int level = someone == guest && IsGifted(guest) ? FightLimits.Most : someone!.Look!.Level, most = FightLimits.Tick(level);
        if (-effect.HpPerTick <= most) return;
        Suspect(guest, CheatKind.Effect, CheatGrade.Certain, $"Put {Plainly(effect.Name)} on {npc.Def.Name}, which takes {-effect.HpPerTick:N0} every six seconds. At level {level} no spell takes more than {most:N0}.", Prevents);
        if (Prevents) effect.HpPerTick = -most;
    }

    // ------------------------------------------------------------------------------------------------ reports

    /// <summary>At the start: the open reports for the page, and the tables that the first save needs.</summary>
    internal void WarmWatch()
    {
        ShowCases();
        if (_cases.Length > 0) GD.Print($"{_cases.Length} open reports about cheating. Type reports.");
        _reading = Task.Run(SaveAudit.Warm);
    }

    /// <summary>Whether a save is about somebody else than the character was, or null.</summary>
    private string? WhyOther(Guest guest, CharacterDraft draft)
    {
        if (WatchMode == 0 || guest.Account!.Debug || _store.Of(guest.Account).FirstOrDefault(c => c.Id == guest.Character) is not { } old) return null;
        return SaveAudit.Changed(old.Draft, draft) is { } change ? $"The character {change}." : null;
    }

    private void SweepWatch()
    {
        if (WatchMode == 0) return;
        SweepMoves();
        foreach (var guest in _guests.Values.Where(g => g is { Playing: true, Body: null, Copy: "" } && Now - g.EnteredAt > VouchSeconds).ToList())
        {
            guest.Copy = "?";
            if (Watches(guest)) Suspect(guest, CheatKind.Silent, CheatGrade.Certain, $"The game has not said which copy it is, {VouchSeconds:0} seconds after it entered the world.", false);
        }
        foreach (var record in _records.Values)
            foreach (var npc in record.Fights.Where(f => Now - f.Value.From > FightWindow).Select(f => f.Key).ToList()) record.Fights.Remove(npc);
        foreach (string id in _records.Where(r => Now - r.Value.Seen > KeepSeconds && !_guests.Values.Any(g => g.Character == r.Key)).Select(r => r.Key).ToList()) _records.Remove(id);
    }

    private readonly Dictionary<int, double> _told = new();

    private void Suspect(Guest guest, CheatKind kind, CheatGrade grade, string text, bool prevented, string? before = null, string? after = null, string other = "")
    {
        if (guest.Account == null) return;
        text = Plainly(text);
        var record = guest.Character == "" ? null : RecordOf(guest);
        string name = guest.Look?.Name ?? record?.Last?.Save.Draft.Name ?? "";
        var (one, news) = Book.Note(kind, grade, guest.Account.Name, text, prevented, c =>
        {
            c.Other = other;
            (c.Address, c.Character, c.CharacterId, c.Level, c.Zone) = (guest.Address, name, guest.Character, guest.Look?.Level ?? record?.Last?.Save.Level ?? 0, guest.Zone);
            var about = c.Circumstances;
            about.Add($"Server: {_store.Settings.Name}, protocol {Wire.Protocol}, copy {OwnProcess.Copy.Value}, up {TimeSpan.FromSeconds(Now):d\\.hh\\:mm\\:ss}. {WatchNames[WatchMode]}.");
            about.Add($"Player's game: copy {(guest.Copy is "" or "?" ? "not told" : guest.Copy + (guest.Copy == OwnProcess.Copy.Value ? ", the same as the server's" : ", not the same as the server's, which is usual when either was built on its own computer"))}, {(guest.System == "" ? "system not told" : guest.System)}.");
            about.Add($"Connection: {guest.Peer.GetStatistic(ENetPacketPeer.PeerStatistic.RoundTripTime):0} ms, {100 * guest.Peer.GetStatistic(ENetPacketPeer.PeerStatistic.PacketLoss) / ENetPacketPeer.PacketLossScale:0.0}% lost, for {TimeSpan.FromSeconds(Now - guest.Since):hh\\:mm\\:ss}.");
            if (guest.Move is { } m) about.Add($"Place: {Spot(At(m))} in {ZoneName(guest.Zone)}, {(World.AvatarAnimState)m.State}, {m.Health}% health.");
            if (_people.TryGetValue(guest.Id, out var me) && PartyOf(me) is { } group) about.Add("Group: " + string.Join(", ", group.Members.Select(p => p.Name)));
            var others = Book.All.Where(o => o != c && o.Account == c.Account).ToList();
            if (others.Count > 0) about.Add("Other reports about this account: " + string.Join(", ", others.TakeLast(20).Select(o => $"{o.Number} ({CaseBook.Title(o.Kind)}{(o.IsOpen ? "" : ", " + o.Outcome)})")));
            if (record is { Events.Count: > 0 }) { about.Add("What came before:"); about.AddRange(record.Events.Select(e => "  " + e)); }
        }, before, after);
        if (record != null && news) Remember(guest, $"report {one.Number}: {CaseBook.Title(kind)}");
        if (other != "") Book.Point(one, other);
        ShowCases();
        // The same thing over and over is counted on the report, but the host does not hear of it each time.
        if (!news && _told.TryGetValue(one.Number, out double last) && Now - last < NewsSeconds) return;
        _told[one.Number] = Now;
        string line = $"Report {one.Number}: {name} ({one.Account}). {CaseBook.Title(kind)}, {CaseBook.Sure(one.Grade)}{(one.Times > 1 ? $", {one.Times} times" : "")}.";
        Log($"CHEATING? {line} {text}\n          Type report {one.Number} to read it.");
        foreach (var watcher in _guests.Values.Where(g => g.Playing && g != guest && HearsReports(g) && MayJudge(g, one.Account)))
            Tell([watcher], $"{line} Type /reports {one.Number} to read it.");
    }

    // ------------------------------------------------------------------------------------------------ what the host decides

    private const string ReportHelp = "Use: reports <number> to read one, and reports <number> dismiss, warn [text], kick, undo or ban to decide.";

    /// <param name="by">The account that asks from the game, or empty for the host at the server.</param>
    private void Reports(string arg, Action<string> say, string by = "")
    {
        string[] words = arg.Split(' ', 3, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (words.Length == 0 || words[0] == "all")
        {
            var some = (words.Length == 0 ? Book.Open : Book.All.TakeLast(50)).ToList();
            if (some.Count == 0) say(words.Length == 0 ? "No open reports. Type reports all for older ones." : "There are no reports.");
            foreach (var c in some) say($"  {c.Number}  {c.Last:yyyy-MM-dd HH:mm} UTC  {c.Character} ({c.Account})  {CaseBook.Title(c.Kind)}, {CaseBook.Sure(c.Grade)}, {c.Times} times{(c.IsOpen ? "" : "  closed: " + c.Outcome)}");
            if (some.Count > 0) say(ReportHelp);
            return;
        }
        if (words[0] == "copies")
        {
            foreach (var g in _guests.Values.Where(g => g.Playing)) say($"  {g.Look!.Name}: {(g.Copy is "" or "?" ? "not told" : g.Copy)}{(g.Copy == OwnProcess.Copy.Value ? ", the same as the server's" : "")}");
            say($"The server's copy is {OwnProcess.Copy.Value}. Players with the same setup file have the same copy. Whoever builds the game has their own.");
            return;
        }
        if (!int.TryParse(words[0], out int number) || Book.Get(number) is not { } one) { say(ReportHelp); return; }
        if (words.Length == 1)
        {
            say(CaseBook.Write(one));
            if (by == "") say($"Folder: {Book.FolderOf(one)}");
            return;
        }
        say(Decide(one, words[1].ToLowerInvariant(), words.ElementAtOrDefault(2) ?? "", by));
    }

    private string Decide(CheatCase one, string what, string more, string by = "")
    {
        if (!one.IsOpen) return $"Report {one.Number} is closed already: {one.Outcome}.";
        string who = by == "" ? "" : $" by {by}";
        var account = _store.Find(one.Account);
        var here = _guests.Values.Where(g => g.Account != null && g.Account == account).ToList();
        string answer;
        switch (what)
        {
            case "dismiss":
                // They are somebody else, so the server does not ask again.
                if (one.Other != "" && account != null) { _store.TraceOf(account).Cleared.Add(one.Other); _store.SaveTraces(); }
                Book.Close(one, "nothing wrong" + who);
                answer = $"Report {one.Number} is closed.";
                break;
            case "warn":
                if (!here.Any(g => g.Playing)) return $"{one.Character} is not here to read a warning.";
                string warning = more == "" ? "The host has a report that your game was changed or a cheating tool was used. Please stop that, or you may lose your place on this server." : Plainly(more);
                Tell(here, "Warning from the host: " + warning);
                Book.Close(one, "warned" + who);
                answer = $"{one.Character} has been warned.";
                break;
            case "kick":
                if (here.Count == 0) return $"{one.Account} is not here.";
                foreach (var g in here) Close(g, "The host has sent you away because of a report about cheating.");
                Book.Close(one, "sent away" + who);
                answer = $"{one.Account} has been sent away. They can come back.";
                break;
            case "undo":
                if (account == null || !one.CanUndo || Book.Before(one) is not { } text) return $"Report {one.Number} has no character from before.";
                foreach (var g in here)
                {
                    Close(g, "The host has put your character back to how it was before.");
                    // Its last save would undo that again.
                    g.Character = "";
                }
                _held.Remove(account.Name);
                // A save that is being looked at right now belongs to the old story.
                _records.Remove(one.CharacterId);
                _vaults.Remove(account.Name);
                var hadRelic = MythicalOf(one.CharacterId);
                if (_store.Restore(account, one.CharacterId, BeforeRestore(text, hadRelic)) is { } problem) return problem;
                AfterRestore(one.CharacterId, hadRelic);
                Book.Close(one, "character put back" + who);
                answer = $"{one.Character} is as before {one.First:yyyy-MM-dd HH:mm} UTC. Everything since then is gone, also what was earned honestly. What they have given to others since is still there.";
                break;
            case "ban":
                if (account == null) return $"The account {one.Account} is gone.";
                BanSomebody(account.Name + (more == "" ? " Cheating." : " " + more));
                Book.Close(one, "banned" + who);
                answer = $"{account.Name} is banned. unban {account.Name} lets them back in.";
                break;
            default: return ReportHelp;
        }
        ShowCases();
        Log($"Report {one.Number}: {one.Outcome}.");
        return answer;
    }

    private void SetWatch(string arg)
    {
        int chosen = Array.IndexOf(WatchWords, arg.ToLowerInvariant());
        if (chosen >= 0) SetWatch(chosen);
        else if (arg != "") GD.Print("Use: cheating off, cheating report or cheating prevent");
        GD.Print($"{WatchNames[WatchMode]}. {WatchAbout[WatchMode]}");
    }

    private void SetWatch(int chosen)
    {
        if (chosen == WatchMode || chosen < 0 || chosen >= WatchWords.Length) return;
        if (WatchMode == 0) foreach (var guest in _guests.Values) (guest.Track, guest.Reading) = (new(), "");
        _store.Settings.Cheating = chosen;
        _store.SaveSettings();
        Log($"Cheating: {WatchNames[chosen]}.");
        if (chosen == 0) _records.Clear();
        else foreach (var guest in _guests.Values.Where(g => g.Playing)) StartWatch(guest);
    }

    /// <summary>Names a player who hears of reports in the game and can decide there, or takes that away.</summary>
    private void SetAlerts(string name)
    {
        var all = _store.Settings.Watchers;
        if (name != "")
        {
            var account = _guests.Values.FirstOrDefault(g => g.Look?.Name.Equals(name, StringComparison.OrdinalIgnoreCase) == true)?.Account ?? _store.Owner(name);
            if (account == null) { GD.Print("There is nobody of that name."); return; }
            bool had = all.RemoveAll(a => a.Equals(account.Name, StringComparison.OrdinalIgnoreCase)) > 0;
            if (!had) all.Add(account.Name);
            _store.SaveSettings();
            GD.Print($"{account.Name} {(had ? "no longer hears of reports in the game" : "now hears of reports in the game, and can decide about them with /reports")}.");
        }
        else GD.Print("Use: alerts <account or character>. They hear of reports in the game and can decide about them with /reports. The same again takes it away.");
        foreach (string a in all) GD.Print($"  {a}");
    }

    // ------------------------------------------------------------------------------------------------ the settings page

    private sealed record CaseView(int Number, string Title, string Who, string When, string Summary, bool CanUndo);
    /// <summary>The page reads this from another thread, so it is always replaced as a whole.</summary>
    private volatile CaseView[] _cases = [];

    private void ShowCases()
        => _cases = [.. Book.Open.OrderByDescending(c => c.Last).Select(c => new CaseView(c.Number, $"{CaseBook.Title(c.Kind)}, {CaseBook.Sure(c.Grade)}", $"{c.Character} (account {c.Account})",
            $"{c.Last.ToLocalTime():yyyy-MM-dd HH:mm}, {(c.Times == 1 ? "once" : c.Times + " times")}{(c.Prevented ? ", prevented" : "")}", c.Summary, c.CanUndo))];

    private object CheatState() => new { mode = new { open = WatchMode, choices = Choices(WatchNames, WatchAbout) }, cases = _cases.Select(c => new { number = c.Number, title = c.Title, who = c.Who, when = c.When, summary = c.Summary, canUndo = c.CanUndo }) };

    private Action<int> Decides(string what) => number => _due.Enqueue(() => { if (Book.Get(number) is { } one) GD.Print(Decide(one, what, "")); });

    private string? ReportText(int number)
    {
        try { return File.ReadAllText(Path.Combine(_store.Folder, "reports", number.ToString(), "report.txt")); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return null; }
    }
}
