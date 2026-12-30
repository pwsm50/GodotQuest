using JoinedZones = CampCheck.Shared.JoinedZones;
using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Game.Quests;
using CampCheck.Net;
using CampCheck.Player;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck;

// EverQuest's own quests: talk, trades, the journal and things on the ground. The scripts run in Game/Quests.
// See docs/reference/quests.md.
public partial class GameplaySession
{
    private const int MostTopics = 6;
    private const float GoneSeconds = 5f, GrabMeters = 6f;
    /// <summary>A script that sends a creature away for good means until the next server restart. This stands in for one.</summary>
    private const float RestartSeconds = 3600f;

    internal QuestEngine? Quests { get; private set; }
    internal QuestRecord QuestRecord { get; private set; } = new();

    private SessionQuestWorld _questWorld = null!;
    private RehearsalWorld _questStage = null!;
    private QuestEngine _questTrial = null!;
    private GroundItems _ground = null!;
    private readonly List<(string Shown, string Words)> _topics = [];
    private SpawnedNpc? _topicsOf;

    // What the creature that is being spoken to said and gave.
    private SpawnedNpc? _listening;
    private readonly List<string> _heard = [];
    private readonly List<int> _received = [];
    private bool _wasRewarded;

    private void LoadQuests()
    {
        if (Content.Zone.Scripted == null) return;
        _questWorld = IsServer ? new ServedQuestWorld(this) : new SessionQuestWorld(this);
        _questStage = new RehearsalWorld(_questWorld);
        var raised = Content.Zone.Scripted.Events.SelectMany(e => e.On.Append(e.Say).Concat(e.Cycle > 0 ? e.Sets.SelectMany(s => s.Types) : [])).ToHashSet();
        var speakers = Content.Zone.Dialogs.Select(d => d.Speaker).Where(s => s != 0).ToHashSet();
        // The spawn rules and the rules of the old bosses already do what these scripts would do on a death or in a fight.
        // Away from home a script's places and helpers do not exist, so there it only talks and trades.
        // Nagafen and Vox send away whoever is too strong, and that only their scripts know.
        bool OnlyTalks(SpawnedNpc npc, string happening) => npc.Def.HomeZone is { } home && home != _world.ZoneCode || raised.Contains(npc.Def.NpcTypeId)
            || RaidMobs.Find(npc.Def.NpcTypeId) is { TypeId: not RaidMobs.Sleeper } boss && !(boss.PicksFights && happening is ("spawn" or "enter" or "combat" or "timer"));
        bool Ignored(SpawnedNpc npc) => DataZone(npc.Def) == _world.ZoneCode && speakers.Contains(npc.Def.NpcTypeId);
        Quests = new QuestEngine(_questWorld) { OnlyTalks = OnlyTalks, Ignored = Ignored };
        _questTrial = new QuestEngine(_questStage, rehearses: true) { OnlyTalks = OnlyTalks, Ignored = Ignored };
    }

    private void WireQuests()
    {
        _ground = new GroundItems { Name = "GroundItems" };
        _world.WorldRoot.AddChild(_ground);
        Content.ScriptedChoice += OnScriptedChoice;
        Journal.Notes = () => QuestRecord.Notes.Select(n => (n, QuestRecord.Entry(n, HeldByName)));
        Journal.Tracked = () => QuestRecord.Tracked;
        if (Quests == null) return;
        FollowQuestCreatures();
        var roll = Loot.Roll;
        Loot.Roll = npc =>
        {
            var loot = roll(npc);
            foreach (int item in _questWorld.LootOf(npc))
                if (DroppedItems.FindId(item) is { } id) loot.Drops.Add(new InventoryItem { Id = id });
            return loot;
        };
        BeginRelic();
    }

    /// <summary>The scripts run here. On a server's zone they run on the server, and a game only asks them.</summary>
    private bool _questsRun;

    private void FollowQuestCreatures()
    {
        Content.Appeared += npc => { _questWorld.Forget(npc); QuestArrival(npc); };
        Content.Arrived += (npc, stop) => { if (_questsRun) Quests!.Reach(npc, stop); };
        Content.Vanished += npc => { if (_questsRun) Quests!.Later(() => Quests.Leave(npc)); };
        Content.NpcKilled += (npc, _) =>
        {
            if (!_questsRun) return;
            _questWorld.Fell(npc);
            if (Awakening.IsAwake(npc)) EndAwakening(npc);
            _questWorld.Died(npc);
        };
    }

    /// <summary>Tells the scripts about a creature that has just come. Before they begin nobody needs to, since they look around then.</summary>
    private void QuestArrival(SpawnedNpc npc) { if (_questsRun) Quests!.Arrive(npc); }

    private void BeginQuests()
    {
        _questsRun = true;
        if (_world.Copy == null && (IsServer || !_opts.SelfTest || CharacterSave.TestFolder != null) && ZoneOrders.For(_serverFolder ?? WorldSave.DirectoryPath, _world.ZoneCode) is { } order)
        {
            foreach (var set in order.Set) Content.SetCondition(set[0], set[1]);
            _startsOverMs = order.EndsMs;
        }
        foreach (var npc in Content.Npcs) if (npc.IsAlive) Quests!.Arrive(npc);
        _questWorld.BringUnseen();
        _questWorld.LayGround();
        WakeHelpers();
        BeginAwakening();
        if (!IsServer) Quests!.Later(() => Quests.FirePlayer("enter_zone"));
    }

    /// <summary>When the zone gets over what an event in another zone did to it, or 0.</summary>
    private long _startsOverMs;

    /// <summary>An event in another zone changes this one while somebody is here.</summary>
    internal void Obey(int condition, int value)
    {
        Content.SetCondition(condition, value);
        _startsOverMs = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() + ZoneOrders.LastsMs;
    }

    internal void StartOver()
    {
        _startsOverMs = 0;
        Content.ResetConditions();
        _questWorld.Repop();
    }

    /// <summary>A server takes over. Whatever the scripts here made goes away, and they start anew if it gives the zone back.</summary>
    private void EndQuests()
    {
        if (!_questsRun) return;
        _questsRun = false;
        DropQuestCreatures();
        _questWorld.Unlay();
        LoadQuests();
    }

    private void DropQuestCreatures()
    {
        foreach (var npc in Content.Npcs.Where(n => n.Id.StartsWith(ContentRuntime.QuestPrefix, StringComparison.Ordinal)).ToList())
        {
            if (Content.DialogNpc == npc) Content.EndDialog();
            TakeOut(npc);
            Content.RemoveScripted(npc);
        }
    }

    private void TickQuests(float dt)
    {
        TickOmens(dt);
        if (Quests == null) return;
        // On a server the scripts wait until it has said who runs this zone.
        if (!_questsRun && Settled && !IsShared && (Online == null || _zoneKnown)) BeginQuests();
        if (_questsRun)
        {
            _questWorld.Tick(dt);
            Quests.Tick(dt);
            _questWorld.ShowReshaped();
            _questWorld.Clear(dt);
            TickAwakening(dt);
            if (_startsOverMs > 0 && DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() >= _startsOverMs) StartOver();
        }
        if (IsServer) return;
        // Whoever left or turned on the player no longer talks.
        if (Content.DialogNpc is { } npc && (!npc.IsAlive || Aggressive(npc))) Content.EndDialog();
    }

    private string HomeName(SpawnedNpc npc) => npc.Def.HomeZone is { } home ? ZoneExits.NameOf(home) : _world.Meta.ZoneName;
    private bool Aggressive(SpawnedNpc npc) => _combatMobs.TryGetValue(npc.Id, out var mob) && mob.Aggroed;

    /// <summary>A line of the table of starting notes: who gets which, and who takes it where.</summary>
    internal sealed record StartNote(int Race, int Cls, int Deity, string Zone, int Item, string At, string To);

    private static readonly Lazy<List<StartNote>> StartNotes = new(() =>
    {
        using var doc = ZonePopulation.Open("_start", "Quests");
        return doc?.RootElement.EnumerateArray().Select(e => new StartNote(e.GetProperty("race").GetInt32(), e.GetProperty("cls").GetInt32(), e.GetProperty("deity").GetInt32(),
            e.GetProperty("zone").GetString()!, e.GetProperty("item").GetInt32(), e.GetProperty("at").GetString()!, e.GetProperty("to").GetString()!)).Where(n => n.To.Length > 0).ToList() ?? [];
    });

    internal static IEnumerable<int> StartingNotes => StartNotes.Value.Select(n => n.Item);

    /// <summary>
    /// The note of EverQuest for this character. One for a guild in the home city goes before one for another city,
    /// and the character's own deity goes before a note for everyone.
    /// </summary>
    internal static StartNote? NoteFor(CharacterDraft draft)
    {
        var home = StartLocationResolver.Get(draft);
        int race = FactionBook.NumberOf(draft.Race), cls = (int)draft.Class + 1, deity = FactionTable.DeityNumber(draft.Deity);
        var fits = StartNotes.Value.Where(n => n.Race == race && n.Cls == cls)
            .GroupBy(n => (n.Deity == 0 || n.Deity == deity, n.Zone == home.ZoneCode || n.At == home.ZoneCode, n.At == home.ZoneCode) switch
            {
                (true, true, _) => n.Deity == 0 ? 1 : 0,
                (false, _, true) => 2,
                (true, false, _) => n.Deity == 0 ? 4 : 3,
                _ => 5,
            }).MinBy(g => g.Key)?.ToList();
        if (fits is not { Count: > 1 }) return fits?[0];
        // No guild of the city follows the deity, but several would take the character. The nearest hall is the one they stand in.
        var folk = ZonePopulation.Load(home.ZoneCode)?.Points;
        return fits.MinBy(n => folk?.Find(p => IsCalled(p.Name, n.To)) is { } master ? Math.Pow(master.EqX - home.EqX, 2) + Math.Pow(master.EqY - home.EqY, 2) : double.MaxValue);
    }

    /// <summary>The note that sends a new character to the guild master, as in EverQuest.</summary>
    internal void GiveStartingNote()
    {
        if (NoteFor(_draft) is not { } note || DroppedItems.FindId(note.Item) is not { } id) return;
        Character.Inventory.Grant(id);
        QuestRecord.Notes.Add(Describe(note, new QuestNote()));
        Sheet.UpdateBag();
        Journal.Refresh();
    }

    private static QuestNote Describe(StartNote from, QuestNote note)
    {
        string where = ZoneExits.NameOf(from.At);
        (note.Id, note.Title, note.Npc, note.ZoneName) = ("errand|" + from.Item, QuestRecord.NameOf(from.Item), from.To, where);
        (note.Said, note.Wants, note.Pieces, note.Errand) = ($"You carry a note for your guild. Hand it to {from.To} in {where} to be welcomed.", [from.Item], 1, true);
        return note;
    }

    internal void RestoreQuests(QuestRecord? saved)
    {
        QuestRecord = saved ?? new QuestRecord();
        MendStartingNote();
        Journal.Refresh();
    }

    /// <summary>Some characters once got a note for a guild in another city, and none was told who takes it.</summary>
    private void MendStartingNote()
    {
        var note = QuestRecord.Notes.Find(n => n is { Errand: true, Done: false, Wants.Length: 1 } && !n.Title.StartsWith("Deliver ") && StartNotes.Value.Any(s => s.Item == n.Wants[0]));
        if (note == null || NoteFor(_draft) is not { } right) return;
        if (note.Wants[0] != right.Item)
        {
            if (DroppedItems.FindId(right.Item) is not { } id || !Character.Inventory.Take(ItemId(note.Wants[0]))) return;
            Character.Inventory.Grant(id);
            int at = QuestRecord.Tracked.IndexOf(note.Id);
            if (at >= 0) QuestRecord.Tracked[at] = "errand|" + right.Item;
        }
        Describe(right, note);
    }

    private int HeldOf(int item)
        => item == 0 ? Combat.CoinsCopper : DroppedItems.FindId(item) is { } id ? Character.Inventory.AllIds().Count(i => i.Equals(id, StringComparison.OrdinalIgnoreCase)) : 0;

    private int HeldByName(int item)
        => item == 0 ? Combat.CoinsCopper : QuestRecord.NameOf(item) is var name ? Character.Inventory.AllIds().Count(i => ItemDatabase.Get(i)?.Name == name) : 0;

    // ------------------------------------------------------------------------------------------------ talk

    /// <summary>Says something to a creature and shows its answer. False when it has none.</summary>
    /// <param name="otherwise">On a server the answer takes a moment. This happens when there is none.</param>
    internal bool Converse(SpawnedNpc npc, string words, Action? otherwise = null)
    {
        if (Quests == null || IsShared && !HasCreatures) return false;
        bool hail = words.StartsWith("hail", StringComparison.OrdinalIgnoreCase);
        if (!Quests.Handles(npc, "say") && !(hail && Quests.Handles(npc, "trade"))) return false;
        // The trades are looked up first. The answer itself can end the creature's stay.
        var offers = _questTrial.Exchanges(npc, _questStage);
        if (IsShared) { AskServer(new Talk(npc, offers, hail, otherwise), Msg.QuestSay, w => w.Write(words)); return true; }
        Listen(npc);
        try { Quests.Say(npc, words); }
        finally { _listening = null; }
        return HearAnswer(npc, offers, hail);
    }

    private bool HearAnswer(SpawnedNpc npc, List<Exchange> offers, bool hail)
    {
        string text = string.Join("\n", _heard);
        foreach (int item in _received) Deliver(npc, item, text);
        if (text.Length == 0 && _received.Count == 0)
        {
            // Someone with nothing to say still takes what they wait for.
            if (!hail || !npc.IsAlive || !offers.Any(o => CanHand(npc, o))) return false;
            text = $"{npc.Name} looks at what you carry.";
        }
        Learn(npc, offers, text, hail);
        // An answer from a server may come after the player has left. It stands in the chat.
        if (StaysWith(npc) && !Aggressive(npc)) Present(npc, text, hail);
        else Content.EndDialog();
        _hudTimer = 1f;
        return true;
    }

    private void Listen(SpawnedNpc npc)
    {
        _listening = npc;
        _heard.Clear();
        _received.Clear();
        _wasRewarded = false;
        _kept.Clear();
    }

    private void Present(SpawnedNpc npc, string text, bool fresh)
    {
        if (fresh || _topicsOf != npc) _topics.Clear();
        _topicsOf = npc;
        int at = 0;
        foreach (var topic in _questTrial.Topics(npc, text, _questStage))
        {
            _topics.RemoveAll(t => t.Shown.Equals(topic.Shown, StringComparison.OrdinalIgnoreCase));
            _topics.Insert(Math.Min(at++, _topics.Count), topic);
        }
        if (_topics.Count > MostTopics) _topics.RemoveRange(MostTopics, _topics.Count - MostTopics);

        var node = new DialogNodeDef { Id = "quest", NpcText = text, Heard = true };
        foreach (var offer in _questTrial.Exchanges(npc, _questStage).Where(o => CanHand(npc, o)).DistinctBy(QuestRecord.List))
            node.Options.Add(new DialogOptionDef { Text = $"Give {QuestRecord.List(offer, npc.Holding)}.", Action = DialogAction.Hand, Offer = offer });
        foreach (var (shown, words) in _topics)
            node.Options.Add(new DialogOptionDef { Text = char.ToUpperInvariant(shown[0]) + shown[1..], Action = DialogAction.Ask, Words = words });
        // The game's own errands and services stay, next to what EverQuest had.
        if (npc.Def.DialogId is { Length: > 0 } own && Content.Zone.FindDialogNode(own) is { } authored)
            node.Options.AddRange(authored.Options.Where(o => o.Action != DialogAction.End && (o.Action != DialogAction.None || o.NextNodeId.Length > 0)));
        if (npc.Def.IsMerchant && node.Options.All(o => o.Action != DialogAction.OpenVendor))
            node.Options.Add(new DialogOptionDef { Text = "Show me your wares.", Action = DialogAction.OpenVendor });
        else if (npc.Def.IsBanker) node.Options.Add(new DialogOptionDef { Text = "I would like to see my things.", Action = DialogAction.OpenVendor });
        if (Training.ClassTaughtBy(npc.Def) != null && node.Options.All(o => o.Action != DialogAction.Train))
            node.Options.Add(new DialogOptionDef { Text = "I seek training.", Action = DialogAction.Train });
        if (Quests!.Handles(npc, "trade")) node.Options.Add(new DialogOptionDef { Text = "I have something for you.", Action = DialogAction.Hand });
        node.Options.Add(new DialogOptionDef { Text = "Farewell.", Action = DialogAction.End });
        Content.ShowScripted(npc, node);
    }

    private void OnScriptedChoice(SpawnedNpc npc, DialogOptionDef option)
    {
        if (!InTalkRange(npc)) { ShowMessage($"Move closer to {npc.Name} first."); return; }
        if (option.Offer is { } offer) { Hand(npc, offer); return; }
        if (option.Action == DialogAction.Hand) { OpenGive(npc); return; }
        Say(ChatKind.Say, $"{Character.Name} says, “{option.Text}”");
        _topics.RemoveAll(t => t.Words == option.Words);
        void Nothing() => Present(npc, $"{npc.Name} has nothing more to say about that.", fresh: false);
        if (!Converse(npc, option.Words, Nothing)) Nothing();
    }

    // ------------------------------------------------------------------------------------------------ trades

    /// <summary>The player has what is missing, next to what the creature holds already.</summary>
    private bool CanHand(SpawnedNpc npc, Exchange e)
        => Combat.CoinsCopper >= e.Copper && (e.AnyOf ? e.Wants.Any(i => HeldOf(i) > 0)
            : e.Missing(npc.Holding) is var missing && missing.Count + e.Copper > 0 && missing.GroupBy(i => i).All(g => HeldOf(g.Key) >= g.Count()));

    internal bool Hand(SpawnedNpc npc, Exchange e)
    {
        if (!CanHand(npc, e)) { ShowMessage("You no longer have everything for that."); return false; }
        var items = e.AnyOf ? e.Wants.SelectMany(i => Enumerable.Repeat(i, HeldOf(i))).Take(4).ToList() : e.Missing(npc.Holding);
        return HandItems(npc, items, e.Copper, e);
    }

    private bool HandItems(SpawnedNpc npc, List<int> items, int copper, Exchange? known)
    {
        if (Quests == null || _talk != null || IsShared && (!HasCreatures || _afterDoor != null) || Combat.CoinsCopper < copper) return false;
        Sheet.PutBack();
        _handed.Clear();
        foreach (int item in items)
        {
            if (Character.Inventory.Take(ItemId(item), out int used)) { _handed.Add((item, used)); continue; }
            // Not all of it is there. What was taken so far comes back.
            foreach (var (had, spent) in _handed) Character.Inventory.Keep(ItemId(had), spent);
            _handed.Clear();
            return false;
        }
        return SendItems(npc, _handed.ToList(), copper, known);
    }

    /// <summary>These things have left the inventory. Whatever the creature does not take or keep comes back.</summary>
    private bool SendItems(SpawnedNpc npc, List<(int Item, int Used)> handed, int copper, Exchange? known)
    {
        var items = handed.Select(h => h.Item).ToList();
        _handed.Clear();
        _handed.AddRange(handed);
        if (copper > 0) Combat.TrySpendCoins(copper);
        string given = string.Join(", ", items.GroupBy(i => i).Select(g => (g.Count() > 1 ? g.Count() + " " : "") + QuestRecord.NameOf(g.Key)).Append(copper > 0 ? Currency.Format(copper) : "").Where(s => s.Length > 0));
        Say(ChatKind.Loot, $"You hand {given} to {npc.Name}.");
        if (IsShared)
        {
            var spent = handed;
            var talk = new Talk(npc, [], false, null) { Items = items, Copper = copper, Known = known };
            if (GiveAway(Msg.QuestTrade, w =>
            {
                w.Write(npc.Number);
                w.Write((byte)spent.Count);
                foreach (var (item, used) in spent) { w.Write(item); w.Write(used); }
                w.Write(copper);
                Myself().Write(w);
            }, spent.Select(s => new InventoryItem { Id = ItemId(s.Item), Used = s.Used, Slots = new InventoryItem?[ItemDatabase.Get(ItemId(s.Item))?.BagSlots ?? 0] }), copper))
            {
                _talk = talk;
                Listen(npc);
                return true;
            }
            foreach (var (item, used) in spent) Character.Inventory.Keep(ItemId(item), used);
            Combat.AddCoins(copper);
            Sheet.Refresh();
            ShowMessage("The server is not listening. Try again in a moment.");
            return false;
        }
        Listen(npc);
        bool taken;
        try { taken = Quests!.Trade(npc, items, copper, IsWhole(npc, items, copper)); }
        finally { _listening = null; }
        return EndTrade(npc, items, known, taken);
    }

    /// <summary>What a creature was handed last, with the charges that it had spent, so that nothing comes back better than it was.</summary>
    private readonly List<(int Item, int Used)> _handed = [];
    internal int SpentOf(int item)
    {
        int at = _handed.FindIndex(h => h.Item == item);
        if (at < 0) return 0;
        int used = _handed[at].Used;
        _handed.RemoveAt(at);
        return used;
    }

    private bool EndTrade(SpawnedNpc npc, List<int> items, Exchange? known, bool taken)
    {
        string text = string.Join("\n", _heard);
        _handed.Clear();
        if (taken)
        {
            var type = _questWorld.TypeOf(npc);
            foreach (var note in QuestRecord.Notes.Where(n => !n.Done && n.Errand && items.Contains(n.Wants[0]))) note.Done = true;
            if (known != null)
            {
                QuestRecord.Learn(npc, type, DataZone(npc.Def), HomeName(npc), known, text);
                var note = QuestRecord.Find(QuestRecord.IdOf(type, DataZone(npc.Def), known))!;
                note.Done = true;
                Say(ChatKind.Quest, $"Quest complete: {note.Title}.");
            }
            foreach (int item in _received) if (!items.Contains(item)) Deliver(npc, item, text);
        }
        else if (QuestRecord.Notes.Find(n => !n.Done && n.Errand && items.Contains(n.Wants[0]) && !n.Title.StartsWith("Deliver ") && !IsCalled(npc.Name, n.Npc)) is { } meant)
            ShowMessage($"{meant.Title} is for {meant.Npc} in {meant.ZoneName}.", 6.0);
        else if (_kept.Count > 0) TellKept(npc);
        else if (text.Length == 0) ShowMessage($"{npc.Name} has no use for that and gives it back.", 5.0);
        Sheet.Refresh();
        ActionBar.Refresh();
        Journal.Refresh();
        RefreshHudNow();
        WorldChanged?.Invoke();
        if (StaysWith(npc) && !Aggressive(npc) && text.Length > 0) Present(npc, text, fresh: false);
        else Content.EndDialog();
        return taken;
    }

    // ------------------------------------------------------------------------------------------------ journal

    /// <summary>An answer that names what the creature wants opens a journal entry.</summary>
    private void Learn(SpawnedNpc npc, List<Exchange> offers, string text, bool hail)
    {
        var real = offers.Where(o => o.Rewards).ToList();
        foreach (var offer in real)
        {
            bool named = offer.Wants.Any(i => Mentions(text, QuestRecord.NameOf(i)));
            if (!named && (hail || real.Count > 1)) continue;
            if (QuestRecord.Learn(npc, _questWorld.TypeOf(npc), DataZone(npc.Def), HomeName(npc), offer, text) is not { } note) continue;
            Say(ChatKind.Quest, $"Journal: {note.Title}. Press {CampCheck.UI.KeyBindings.Name(CampCheck.UI.GameAction.Journal)} to read it.");
        }
        Journal.Refresh();
    }

    /// <summary>The scripts' data writes "O`Danos" where the game has "O'Danos".</summary>
    internal static bool IsCalled(string shown, string name) => shown.Replace('`', '\'').Equals(name.Replace('`', '\''), StringComparison.OrdinalIgnoreCase);

    internal static bool Mentions(string text, string item)
    {
        if (text.Contains(item, StringComparison.OrdinalIgnoreCase)) return true;
        // "Bone Chips" is also named by "four bone chip" or "some bone-chips".
        var words = item.Split([' ', '-', '\''], StringSplitOptions.RemoveEmptyEntries).Where(w => w.Length > 3).Select(w => w.TrimEnd('s')).ToList();
        return words.Count > 1 && words.All(w => text.Contains(w, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>Something for someone else goes into the journal as an errand.</summary>
    private void Deliver(SpawnedNpc npc, int item, string text)
    {
        if (!QuestScripts.Wanted.Contains(item) || DroppedItems.FindId(item) is not { } id || ItemDatabase.Get(id)?.Kind != ItemKind.Other) return;
        if (QuestRecord.Carry(npc, HomeName(npc), item, text) is { } note) Say(ChatKind.Quest, $"Journal: {note.Title}. Press {CampCheck.UI.KeyBindings.Name(CampCheck.UI.GameAction.Journal)} to read it.");
        Journal.Refresh();
    }

    // ------------------------------------------------------------------------------------------------ things on the ground

    private bool ClickGround(Vector2 screen) => _ground.Pick(_world.CameraRig.Camera, screen) is { } thing && PickUp(thing);

    internal bool PickUp(GroundThing thing)
    {
        if (thing.Taken || _ground.PlaceOf(thing) is not { } at || !Character.IsAlive) return false;
        if (_world.Player is { } player && player.GlobalPosition.DistanceTo(at) > GrabMeters) { ShowMessage("You are too far away to pick that up."); return true; }
        if (TakeDropped(thing)) return true;
        if (Character.Inventory.Refuses(ItemId(thing.Item))) { ShowMessage(ItemDatabase.Get(ItemId(thing.Item))!.AlreadyOwned); return true; }
        if (IsShared) { ReachFor(thing); return true; }
        Say(ChatKind.Loot, $"You pick up {QuestRecord.NameOf(thing.Item)}.");
        _questWorld.Lift(thing);
        LiftUp(Inventory.Create(ItemId(thing.Item)));
        return true;
    }

    internal List<Exchange> ExchangesForTest(SpawnedNpc npc) => _questTrial.Exchanges(npc, _questStage);
    internal int TypeForTest(SpawnedNpc npc) => _questWorld.TypeOf(npc);
    /// <summary>Another race, class and deity, with nothing done yet. The body stays.</summary>
    internal void BecomeForTest(CharacterDraft draft)
    {
        (_draft.Race, _draft.Class, _draft.Deity, _draft.DeityHome) = (draft.Race, draft.Class, draft.Deity, draft.DeityHome);
        Factions.Restore(null);
        QuestRecord = new QuestRecord();
    }
    internal void CalmForTest() { foreach (var mob in _combatMobs.Values) mob.Aggroed = mob.AggroPet = false; }
    /// <summary>Whoever is after the player forgets it, and this creature likes them.</summary>
    internal void TrustForTest(SpawnedNpc npc)
    {
        CalmForTest();
        Factions.Add(FactionTable.Primary(npc.Def.FactionGroup), 2000);
    }
    private void ShowOnGround(GroundThing thing, Vector3 at)
        => _ground.Show(thing, QuestRecord.NameOf(thing.Item), at, Actors?.HeldModel(CreatureGear.OnGround(thing.Item)));
    internal void ShowOnGroundForTest(GroundThing thing, Vector3 at) => ShowOnGround(thing, at);
    internal Aabb GroundBoxForTest(GroundThing thing) => _ground.BoxOf(thing);
    internal IEnumerable<string> GroundWordsForTest(GroundThing thing) => _ground.WordsOf(thing);
    internal string? GroundModelForTest(GroundThing thing) => _ground.ModelOf(thing);

    internal List<GroundThing> GroundForTest => _questWorld.Ground.ToList();
    internal Vector3 PlaceForTest(GroundThing thing) => _ground.PlaceOf(thing) ?? Vector3.Zero;

    /// <summary>The zone has a script for the player, which may care about doors.</summary>
    private bool IsQuestDoor => Quests != null && QuestScripts.Folders(_world.ZoneCode).Any(z => QuestScripts.Exists(z + "/player"));
    /// <summary>What waits until the server's script has seen the player at a door or on the way out.</summary>
    private Action? _afterDoor;

    /// <summary>Some doors open others or need more than a key.</summary>
    /// <param name="then">Happens after the script.</param>
    private void AskQuestDoor(int door, Action? then = null) => AskQuests(Msg.QuestDoor, door, () => FireDoor(door), then);

    /// <summary>Leaving for a plane by a zone line can give the flag for it.</summary>
    private void AskQuestLeave(int zone, Action then) => AskQuests(Msg.QuestLeave, zone, () => FireLeave(zone), then);

    private void AskQuests(Msg kind, int number, Action fire, Action? then)
    {
        if (!IsQuestDoor) { then?.Invoke(); return; }
        if (!IsShared)
        {
            Quests!.Later(() => { fire(); then?.Invoke(); });
            return;
        }
        // One answer at a time. The first is on its way.
        if (_talk != null || _afterDoor != null) return;
        _afterDoor = then ?? (() => { });
        TellQuests(kind, w => w.Write(number));
    }

    private void FireDoor(int door) => Quests!.ClickDoor(door);
    private void FireLeave(int zone) => Quests!.FirePlayer("zone", e => e["zone_id"] = zone);

    /// <summary>Whoever killed the player may have something to say about it, and some fights change with it.</summary>
    private void TellSlayer()
    {
        if (Combat.Slayer is not { } mob || Content.FindNpc(mob.DefId) is not { } npc) return;
        if (IsShared) TellQuests(Msg.QuestSlain, w => w.Write(npc.Number));
        else if (_questsRun) Quests?.Later(() => Quests.Slay(npc));
    }

    /// <summary>The player says something out loud, and creatures that watch a place may hear it.</summary>
    private void SayNearQuests(string words)
    {
        if (IsShared) TellQuests(Msg.QuestHear, w => w.Write(words));
        else Quests?.Overhear(words);
    }

    // ------------------------------------------------------------------------------------------------ the world for the scripts

    private class SessionQuestWorld : QuestWorld
    {
        protected readonly GameplaySession _game;
        private readonly Dictionary<string, int> _typesByName = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<int, SpawnedNpc> _points = new();
        protected readonly List<SpawnedNpc> _unseen = [];
        private readonly List<(NpcDef Def, double Due)> _unseenLater = [];
        private readonly List<GroundThing> _ground = [];
        private readonly List<(double Due, Action Act)> _groundLater = [];
        private readonly Dictionary<string, float> _leaving = new();
        private readonly Dictionary<SpawnedNpc, List<int>> _loot = new();
        private double _now;
        private int _open = Expansions.Open;
        /// <summary>Those who live here and were sent off by a script, not killed.</summary>
        private readonly HashSet<SpawnedNpc> _sentAway = [];

        private ContentRuntime Content => _game.Content;
        private float Unit => _game._world.Meta.UnitScale;

        internal SessionQuestWorld(GameplaySession game)
        {
            _game = game;
            Scripted = game.Content.Zone.Scripted;
            foreach (var type in (Scripted?.Types.Values.AsEnumerable() ?? []).OrderBy(t => JoinedZones.Find(Zone) != null && JoinedContent.HomeOf(Zone, t.Id) != "gfaydark").ThenBy(t => QuestScripts.Find(Zone, t.Id, t.Name) == null)) _typesByName.TryAdd(type.Name, type.Id);
            foreach (var npc in Content.Npcs) if (npc.Def.SourcePoint is { } point) _points.TryAdd(point, npc);
        }

        public override string Zone => _game._world.ZoneCode;
        public override int ZoneId => NumberOf(JoinedZones.Like(Zone));
        public override int NumberOf(string zone) => ZoneIds.GetValueOrDefault(zone);
        public override ZonePopulation? Scripted { get; }
        public override IEnumerable<SpawnedNpc> Living => Content.Npcs.Concat(_unseen).Where(n => n.IsAlive);
        public override double Now => _now;
        public override int Hour => GameClock.HourOf(GameClock.Minutes);
        public override int Minute => (int)(GameClock.Minutes % 60);

        private static readonly Dictionary<int, string> ZoneCodes = ReadZones();
        private static readonly Dictionary<string, int> ZoneIds = ZoneCodes.ToDictionary(p => p.Value, p => p.Key);
        private static Dictionary<int, string> ReadZones()
        {
            using var doc = ZonePopulation.Open("_zones", "Quests")!;
            return doc.RootElement.EnumerateObject().ToDictionary(p => int.Parse(p.Name), p => p.Value[0].GetString()!);
        }

        /// <summary>Greater Faydark's own spawns carry ProjectEQ's numbers, so they are matched by name.</summary>
        public override int TypeOf(SpawnedNpc npc)
            => npc.Def.SummonedAs != null ? MobCatalog.Catalog.ScriptType(npc.Def) : npc.Def.IsOfFaydark(Zone) && npc.Def.Point == null ? _typesByName.GetValueOrDefault(npc.Name) : npc.Def.NpcTypeId;

        internal void Tick(float dt)
        {
            _now += dt;
            if (Expansions.Open < _open) ClearClosedGround();
            _open = Expansions.Open;
            foreach (var due in _groundLater.Where(g => g.Due <= _now).ToList()) { _groundLater.Remove(due); due.Act(); }
            foreach (var due in _unseenLater.Where(u => u.Due <= _now).ToList()) { _unseenLater.Remove(due); Bring(due.Def); }
        }

        // ---- places

        private Vector3 ToWorld(EqPlace at)
        {
            float z = at.Z - ZonePopulation.StandingUnits;
            return _game._mapper?.ToWorld(at.X, at.Y, z) ?? new Vector3(at.X, z, at.Y) * Unit;
        }

        protected EqPlace ToEq(Vector3 at, float yaw)
        {
            Vector3 eq = _game._mapper?.ToEq(at) ?? new Vector3(at.X, at.Z, at.Y) / Unit;
            float heading = (yaw + MathF.PI / 2) / MathF.Tau * 256f % 256f;
            return new EqPlace(eq.X, eq.Y, eq.Z + ZonePopulation.StandingUnits, heading < 0 ? heading + 256f : heading);
        }

        private static float Yaw(float heading) => heading * MathF.Tau / 256f - MathF.PI / 2;
        private static System.Numerics.Vector3 Plain(Vector3 v) => new(v.X, v.Y, v.Z);

        /// <summary>Scripts place creatures by server height, which can be off the floor by a step.</summary>
        protected Vector3 Floor(EqPlace place)
        {
            Vector3 at = ToWorld(place);
            float floor = _game._world.ClosestFloor(at.X, at.Z, at.Y, 3f, float.NaN);
            return float.IsNaN(floor) ? at : at with { Y = floor };
        }

        public override EqPlace PlaceOf(SpawnedNpc npc) => ToEq(At(npc), npc.Yaw);
        public override EqPlace HomeOf(SpawnedNpc npc) => ToEq(new Vector3(npc.HomeX + npc.OriginX, npc.HomeY, npc.HomeZ + npc.OriginZ), npc.HomeYaw);
        public override EqPlace PlayerPlace => _game._world.Player is { } p ? ToEq(p.GlobalPosition, p.FacingYaw) : default;

        // ---- speech

        public override void Speak(SpawnedNpc npc, string words, Speech how)
        {
            words = words.Trim();
            if (words.Length == 0) return;
            string line = how == Speech.Emote ? $"{npc.Name} {words}" : words;
            if (npc == _game._listening) _game._heard.Add(line);
            if (how == Speech.Emote) _game.Nearby(npc, ChatKind.Emote, line);
            else if (how == Speech.Say) _game.Nearby(npc, ChatKind.Say, $"{npc.Name} says, “{words}”");
            else _game.Say(ChatKind.Shout, $"{npc.Name} shouts, “{words}”");
        }

        public override void Notice(SpawnedNpc npc, string text) => _game.Nearby(npc, ChatKind.Emote, text);

        public override void Tell(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return;
            if (_game._listening != null) _game._heard.Add(text.Trim());
            _game.Say(ChatKind.System, text.Trim());
        }

        public override void Announce(string text) => _game.Say(ChatKind.System, text.Trim());

        // ---- creatures

        internal void BringUnseen()
        {
            // In a lair only those come who take part in the fight. Others would fill it with their creatures.
            var gate = _game._world.Gate is { Whole: false } lair ? lair : null;
            foreach (var def in Scripted!.Triggers) if (gate == null || gate.Keep.Contains(def.Creature!.Id)) Bring(def);
        }

        private void Bring(NpcDef def)
        {
            var at = new EqPlace(def.EqX, def.EqY, def.EqZ, 0);
            var npc = Content.AddScripted(Scripted!, def.Creature!, Plain(Floor(at)), def.SpawnYaw, null);
            _unseen.Add(npc);
            if (def.SourcePoint is { } point) _points[point] = npc;
            _game.Quests!.Arrive(npc);
        }

        public override SpawnedNpc? Spawn(int type, int grid, EqPlace at)
        {
            if ((Scripted!.Types.GetValueOrDefault(type) ?? Awakening.Visitor(Zone, type)) is not { } kind) { Log($"{Zone}: no creature {type}"); return null; }
            var npc = Content.AddScripted(Scripted, kind, Plain(Floor(at)), Yaw(at.Heading), grid > 0 ? RouteOf(grid) : null);
            if (kind.Unseen) _unseen.Add(npc);
            else _game.PlaceCreated(npc);
            if (_game.InTomb && Awakening.IsAwake(npc)) _game.WriteAwake();
            _game.Quests!.Arrive(npc);
            return npc;
        }

        private RoamPathDef? RouteOf(int grid) => Content.Zone.RoamPaths.Find(r => r.Id == $"{Zone}_grid_{grid}");

        public override void Remove(SpawnedNpc npc, bool timer)
        {
            if (_unseen.Remove(npc))
            {
                npc.IsAlive = false;
                if (timer && Scripted!.Triggers.Find(d => d.SourcePoint is { } p && _points.GetValueOrDefault(p) == npc) is { } def)
                    _unseenLater.Add((def, _now + Math.Max(1, def.Point?.RespawnSeconds ?? def.RespawnSeconds)));
                return;
            }
            Content.Vanish(npc);
            if (!timer) npc.RespawnTimer = RestartSeconds;
            if (Made(npc)) _leaving[npc.Id] = 0;
            else _sentAway.Add(npc);
        }

        /// <summary>The zone starts over. Whoever was killed still takes the usual time, and nobody walks out of a fight with a player.</summary>
        public override void Repop()
        {
            foreach (var npc in Living.Where(n => Made(n) || _unseen.Contains(n)).ToList()) _game.Quests!.Remove(npc, false);
            _unseenLater.Clear();
            foreach (var npc in Content.Npcs.Where(n => !Made(n) && !n.Off && n.Def.Point != null).ToList())
            {
                if (npc.IsAlive ? Mob(npc) is { Aggroed: true } : !_sentAway.Contains(npc) && !npc.Cleared) { npc.Cleared = false; continue; }
                Content.Renew(npc);
            }
            _sentAway.Clear();
            BringUnseen();
        }

        /// <summary>Whether somebody whom a script took away has to stay away: what it brought instead is still here.</summary>
        internal bool KeepsAway(SpawnedNpc npc) => (npc.Cleared || _sentAway.Contains(npc)) && Content.Npcs.Any(n => n.IsAlive && Made(n));
        internal void CameBack() => _sentAway.RemoveWhere(n => n.IsAlive);

        private static bool Made(SpawnedNpc npc) => IsScripted(npc);
        /// <summary>Tells the scripts of a death.</summary>
        internal virtual void Fell(SpawnedNpc npc)
        {
            bool mine = npc.KillCredited;
            var slayer = _game._striker;
            _game.Quests!.Falls(npc);
            _game.Quests.Later(() => Tell(npc, mine, slayer));
        }
        protected void Tell(SpawnedNpc npc, bool byPlayer, SpawnedNpc? slayer)
        {
            _game.Quests!.Die(npc, byPlayer, slayer);
            if (slayer != null) _game.Quests.Slay(slayer, npc);
        }
        internal void Died(SpawnedNpc npc) { _sentAway.Remove(npc); if (Made(npc)) _leaving[npc.Id] = GoneSeconds; }
        internal void Forget(SpawnedNpc npc) => _loot.Remove(npc);

        /// <summary>Takes creatures that scripts brought out of the game once they are gone.</summary>
        internal virtual void Clear(float dt)
        {
            foreach (string id in _leaving.Keys.ToList())
            {
                if ((_leaving[id] -= dt) > 0f) continue;
                _leaving.Remove(id);
                if (Content.FindNpc(id) is not { } npc) continue;
                _loot.Remove(npc);
                _game.TakeOut(npc);
                Content.RemoveScripted(npc);
            }
        }

        public override SpawnedNpc? AtPoint(int spawnPoint) => _points.GetValueOrDefault(spawnPoint);
        public override void SetPointTimer(int spawnPoint, float seconds) { if (AtPoint(spawnPoint) is { IsAlive: false } npc) npc.RespawnTimer = seconds; }
        public override void FillPoint(int spawnPoint) { if (AtPoint(spawnPoint) is { } npc && !_unseen.Contains(npc)) Content.Refill(npc); }
        public override void SwitchPoint(int spawnPoint, bool on)
        {
            if (AtPoint(spawnPoint) is not { } npc) return;
            if (npc.Off && on) npc.RespawnTimer = 0f;
            npc.Off = !on;
        }
        public override void SetCondition(int id, int value) => Content.SetCondition(id, value);
        public override void SetConditionIn(string zone, int id, int value)
        {
            // What happens in a private copy changes nothing in the world outside.
            if (_game._world.Copy != null || !ZoneOrders.Has(zone, id)) return;
            // Checks must not empty a town in somebody's own world.
            if (_game.IsServer || !_game._opts.SelfTest || CharacterSave.TestFolder != null) ZoneOrders.Add(_game._serverFolder ?? WorldSave.DirectoryPath, zone, id, value);
            _game.Ear?.Order(zone, id, value);
        }

        public override void MoveTo(SpawnedNpc npc, EqPlace to, bool facing, bool stays)
        {
            if (npc.IsAlive) Content.Send(npc, Plain(Floor(to)), facing ? Yaw(to.Heading) : null, stays);
        }
        public override void Put(SpawnedNpc npc, EqPlace to) => Content.Place(npc, Plain(Floor(to)), Yaw(to.Heading));
        public override void SetHome(SpawnedNpc npc, EqPlace to) => Content.SetHome(npc, Plain(Floor(to)), Yaw(to.Heading));
        public override PathPointDef StopAt(SpawnedNpc npc, EqPlace at, float pause)
        {
            var (stop, to) = (base.StopAt(npc, at, pause), Floor(at));
            (stop.OffsetX, stop.OffsetZ, stop.FloorHint) = (to.X - npc.OriginX, to.Z - npc.OriginZ, to.Y);
            return stop;
        }
        public override void Walk(SpawnedNpc npc, int grid)
        {
            npc.Errand = null;
            npc.Halted = grid == 0;
            npc.WaitTimer = 0f;
            if (grid == 0 || RouteOf(grid) is not { } route) return;
            (npc.Route, npc.PathIndex, npc.PathDirection) = (route, 0, 1);
        }
        public override void Face(SpawnedNpc npc, EqPlace to)
        {
            var from = PlaceOf(npc);
            if (from.X != to.X || from.Y != to.Y) npc.Yaw = Yaw(BodyThing.HeadingTo(from, to.X, to.Y));
        }
        public override void Play(SpawnedNpc npc, int animation)
        {
            AvatarAnimState? shown = animation switch { >= 1 and <= 11 => AvatarAnimState.Attack, >= 42 and <= 44 => AvatarAnimState.Cast, _ => null };
            if (shown is { } state) _game.Act(npc.Id, state);
        }
        public override void Resize(SpawnedNpc npc, float feet)
        {
            if (feet <= 0f || _unseen.Contains(npc)) return;
            npc.Def.Resize(feet);
            _reshaped.Add(npc);
        }
        public override void TurnInto(SpawnedNpc npc, CreatureShape shape)
        {
            if (_unseen.Contains(npc) || shape == npc.Def.Shape) return;
            if (shape.Race > 0 && !CreatureLooks.Knows(shape.Race)) { Log($"{Zone}: no model for race {shape.Race}"); return; }
            npc.Def.Reshape(shape);
            _reshaped.Add(npc);
        }

        private readonly HashSet<SpawnedNpc> _reshaped = [];
        /// <summary>Scripts change race, color and size one after the other, so the new body waits until they are done.</summary>
        internal void ShowReshaped()
        {
            if (_reshaped.Count == 0) return;
            foreach (var npc in _reshaped) if (npc.IsAlive) _game.ShowShape(npc);
            _reshaped.Clear();
        }
        public override void AddLoot(SpawnedNpc npc, int item)
        {
            if (!_loot.TryGetValue(npc, out var items)) _loot[npc] = items = [];
            items.Add(item);
        }
        public override void Strip(SpawnedNpc npc) { _loot.Remove(npc); npc.LootSeed = SpawnedNpc.NoLoot; }
        internal IReadOnlyList<int> LootOf(SpawnedNpc npc) => _loot.GetValueOrDefault(npc) ?? [];

        // ---- fights

        protected CombatMob? Mob(SpawnedNpc npc) => _game._combatMobs.GetValueOrDefault(npc.Id);
        public override bool Fighting(SpawnedNpc npc) => Mob(npc) is { IsAlive: true, Aggroed: true } || FoeOf(npc) != null;
        public override SpawnedNpc? FoeOf(SpawnedNpc npc) => Mob(npc) is { Aggroed: true } ? null : _game.RivalOf(npc);
        public override void AttackCreature(SpawnedNpc npc, SpawnedNpc foe) { if (!_unseen.Contains(npc) && !_unseen.Contains(foe)) _game.StartQuarrel(npc, foe, toDeath: true); }
        public override void ChangeSides(SpawnedNpc npc, int group) { if (!_unseen.Contains(npc)) _game.ChangeSides(npc, group); }
        public override void Attack(SpawnedNpc npc)
        {
            if (!npc.IsAlive || _unseen.Contains(npc) || !PlayerAlive) return;
            _game.Provoke(npc);
            if (Mob(npc) is { IsAlive: true } mob) _game.Combat.Anger(mob);
        }
        public override void Calm(SpawnedNpc npc) { if (Mob(npc) is { IsRemote: true } far) _game.Combat.Forget(far); else if (Mob(npc) is { } mob) mob.Aggroed = mob.AggroPet = false; _game.EndQuarrel(npc); }
        public override int Hp(SpawnedNpc npc) => Mob(npc)?.Hp ?? npc.CurrentHp;
        public override int MaxHp(SpawnedNpc npc) => Mob(npc)?.MaxHp ?? npc.MaxHp;
        public override void SetHp(SpawnedNpc npc, int hp)
        {
            hp = Math.Clamp(hp, 1, MaxHp(npc));
            npc.CurrentHp = hp;
            if (Mob(npc) is { IsAlive: true, IsRemote: false } mob) mob.Hp = hp;
        }
        public override void SetStat(SpawnedNpc npc, string stat, string value)
        {
            if (Mob(npc) is not { } mob || !float.TryParse(value, System.Globalization.CultureInfo.InvariantCulture, out float number)) return;
            // The scripts have EverQuest's numbers.
            if (RaidTuning.Find(npc.Def.NpcTypeId) is { } tuned)
                number *= stat.ToLowerInvariant() switch { "max_hp" => tuned.Health, "min_hit" or "max_hit" => tuned.Blows, _ => 1f };
            switch (stat.ToLowerInvariant())
            {
                case "max_hp": bool full = mob.Hp >= mob.MaxHp; mob.MaxHp = npc.Def.MaxHp = Math.Max(1, (int)number); mob.Hp = full ? mob.MaxHp : Math.Min(mob.Hp, mob.MaxHp); break;
                case "min_hit": mob.DamageMin = Math.Max(1, (int)number); break;
                case "max_hit": mob.DamageMax = Math.Max(1, (int)number); break;
                case "ac": mob.Ac = Math.Max(CombatEngine.MobMitigation(mob.Level), (int)number > 200 ? (int)number : 0); break;
                case "level": mob.Level = npc.Def.Level = Math.Max(1, (int)number); mob.Ac = CombatEngine.MobMitigation(mob.Level); break;
                case "mr" or "fr" or "cr" or "pr" or "dr":
                    var kind = stat.ToLowerInvariant() switch { "mr" => ResistType.Magic, "fr" => ResistType.Fire, "cr" => ResistType.Cold, "pr" => ResistType.Poison, _ => ResistType.Disease };
                    mob.Profile = mob.Profile with { Resists = new Dictionary<ResistType, int>(mob.Profile.Resists) { [kind] = (int)number } };
                    break;
                case "attack_delay": mob.AttackDelaySeconds = Math.Max(.4f, number / 10f); break;
            }
        }
        public override void SetSafe(SpawnedNpc npc, bool safe)
        {
            if (Mob(npc) is not { } mob) return;
            mob.DebugUnkillable = safe;
            mob.Shield = safe;
            if (safe && !mob.IsRemote) mob.Aggroed = false;
        }
        public override void Cast(SpawnedNpc npc, int spell, SpawnedNpc? target)
        {
            if (MobClassDatabase.Spell(spell) is not { } magic) { Log($"{Zone}: spell {spell} is not in the game"); return; }
            if (target == null && magic.Destination is { } place) { _game.Travel(place); return; }
            if (target != null && target != npc && Mob(target) == null) return;
            if (!_unseen.Contains(npc)) _game.Act(npc.Id, AvatarAnimState.Cast);
            _game.Combat.MobCastNow(Mob(npc) ?? Caster(npc), magic, target == null ? null : Mob(target) ?? Caster(target));
        }

        /// <summary>Someone peaceful has no place in combat, so a stand-in casts for them.</summary>
        protected static CombatMob Caster(SpawnedNpc npc) => new()
        {
            Id = -1, DefId = npc.Id, Name = npc.Name, Level = Math.Max(1, npc.Def.Level), X = npc.WorldX, Y = npc.WorldY, Z = npc.WorldZ, IsNpc = true, IsAttackable = false,
        };

        // ---- the player

        private CharacterState Player => _game.Character;
        public override string PlayerName => Player.Name;
        public override int Level => Player.Level;
        public override int Race => _game.SeenRace;
        public override int Class => (int)Player.Class + 1;
        public override int Deity => FactionTable.DeityNumber(_game._draft.Deity);
        public override int Gender => (int)_game._draft.Gender;
        public override bool InDebugMode => _game.Escape.DebugEnabled;
        public override bool PlayerAlive => Player.IsAlive;
        public override int PlayerHp => Player.Hp;
        public override int PlayerMaxHp => Player.MaxHp;
        public override int Companions => _game.Parties.Of(Player)?.Members.Count - 1 ?? 0;
        public override bool InParty => base.InParty || _game.Parties.InRaid(Player);
        public override int Tongue => Player.Tongue;
        public override int Speaks(int language) => Player.Speaks(language);
        public override int SkillOf(int eqSkill) => Player.Skills.GetValueOrDefault(eqSkill switch
        {
            56 => SkillDatabase.Alchemy, 60 => SkillDatabase.Baking, 61 => SkillDatabase.Tailoring, 63 => SkillDatabase.Blacksmithing,
            64 => SkillDatabase.Fletching, 65 => SkillDatabase.Brewing, 68 => SkillDatabase.Jewelcraft, _ => "",
        });
        public override bool Has(int item) => _game.HeldOf(item) > 0;
        public override void Give(int item, int count)
        {
            if (DroppedItems.FindId(item) is not { } id) { Log($"{Zone}: no item {item}"); return; }
            int given = 0;
            while (given < count && Player.Inventory.Grant(id, _game.SpentOf(item))) given++;
            if (given == 0) { if (count > 0) _game.Say(ChatKind.Loot, ItemDatabase.Get(id)!.AlreadyOwned); return; }
            count = given;
            _game._received.Add(item);
            _game.Say(ChatKind.Loot, $"You receive {QuestRecord.NameOf(item)}{(count > 1 ? $" ×{count}" : "")}.");
            _game.Sheet.UpdateBag();
        }
        public override void Keep(SpawnedNpc npc, int[] items) { if (npc == _game._listening) _game._kept.AddRange(items); }
        public override bool Take(int item) => DroppedItems.FindId(item) is { } id && Player.Inventory.Take(id);
        public override void AddCopper(int copper)
        {
            _game.Combat.AddCoins(copper);
            _game.Say(ChatKind.Loot, $"You receive {Currency.Format(copper)}.");
        }
        /// <summary>EverQuest limits one reward to a quarter of a level, before the faster pace of the first levels.</summary>
        public override void AddExperience(int xp) => Learn(Math.Min(xp, LevelXp(Player.Level) / 4));
        public override void AddExperiencePercent(int percent, int level) => Learn(LevelXp(Math.Clamp(level, 1, Player.Level)) * percent / 100);
        private long LevelXp(int level) => ClassicLeveling.XpForLevel(Player.Race, Player.Class, level);
        private void Learn(long xp)
        {
            if (xp <= 0) return;
            xp = Experience.Paced(Player.Level, xp);
            _game.Say(ChatKind.Quest, $"You gain {Player.AddExperience(xp):N0} experience.");
        }
        public override void HurtPlayer(int damage) { if (damage > 0 && Player.IsAlive) Player.SetHp(Math.Max(1, Player.Hp - damage)); }
        public override void FollowDiscord(bool follows) => _game.FollowDiscord(follows);
        public override void SetPlayerHp(int hp) { if (Player.IsAlive) Player.SetHp(Math.Clamp(hp, 1, Player.MaxHp)); }
        public override void CastOnPlayer(int spell)
        {
            if (MobClassDatabase.Spell(spell) is not { } magic) { Log($"{Zone}: spell {spell} is not in the game"); return; }
            if (magic.Destination is { } place) { _game.Travel(place); return; }
            var at = _game._world.Player?.GlobalPosition ?? Vector3.Zero;
            _game.Combat.MobCastNow(new CombatMob { Id = -1, Name = Player.Name, Level = Player.Level, X = at.X, Y = at.Y, Z = at.Z, IsAttackable = false }, magic);
        }
        public override void Move(int zone, EqPlace to)
        {
            if (!ZoneCodes.TryGetValue(zone, out string? code)) { Log($"{Zone}: no zone {zone}"); return; }
            _game.Travel(Destination(code, to));
        }
        public override void BindHere(int zone, EqPlace to)
        {
            if (!ZoneCodes.TryGetValue(zone, out string? code)) return;
            _game.QuestRecord.Bind = Destination(code, to);
            _game.ShowMessage($"Gate will now bring you back to {ZoneExits.NameOf(code)}.", 5.0);
        }
        private SpellDestination Destination(string code, EqPlace to)
        {
            // Scripts still name the parts of a joined zone, with their coordinates.
            if (JoinedZones.Around(code) is { } now) (code, to) = (now.Zone.Code, to with { X = to.X + now.Part.ShiftX, Y = to.Y + now.Part.ShiftY, Z = to.Z + now.Part.ShiftZ });
            return new(code, to.X, to.Y, to.Z, to.Heading * 2);
        }
        public override void Rewarded(QuestGift gift) => _game._wasRewarded |= gift.Items.Count > 0 || gift.Copper > 0 || gift.Experience > 0;

        public override int Standing(int faction) => _game.Factions.Value(faction);
        public override int StandingWith(SpawnedNpc npc) => _game.Factions.Value(FactionTable.Primary(npc.Def.FactionGroup));
        public override void ChangeStanding(int faction, int amount) => _game.Factions.Add(faction, amount);
        public override bool IsCopy => _game._world.Copy != null;
        public override string CopyName => _game._world.Copy?.Split('~')[^1] ?? "";
        public override void Remember()
        {
            _game.Changed = true;
            _game.WorldChanged?.Invoke();
        }
        public override QuestMemory Memory => _game.QuestRecord.Memory;

        // ---- things

        public override IEnumerable<GroundThing> Ground => _ground;

        internal void LayGround()
        {
            foreach (var spawn in Scripted!.Ground)
                for (int i = 0; i < spawn.Count; i++) Lay(spawn);
        }

        internal void Unlay() { foreach (var thing in _ground) Hide(thing); }

        /// <summary>The host has closed an expansion: what it brought goes, and comes back when it opens again.</summary>
        private void ClearClosedGround()
        {
            foreach (var thing in _ground.Where(g => _regrow.TryGetValue(g, out var from) && !Expansions.Has(from.Opens)).ToList()) Lift(thing);
        }

        private void Lay(GroundSpawn spawn)
        {
            if (!Expansions.Has(spawn.Opens)) { _groundLater.Add((_now + ContentRuntime.ClosedSeconds, () => Lay(spawn))); return; }
            float x = spawn.X1 + (spawn.X2 - spawn.X1) * GD.Randf(), y = spawn.Y1 + (spawn.Y2 - spawn.Y1) * GD.Randf();
            Add(new GroundThing { Item = spawn.Item, At = new EqPlace(x, y, spawn.Z, 0) }, spawn);
        }

        private readonly Dictionary<GroundThing, GroundSpawn> _regrow = new();
        private void Add(GroundThing thing, GroundSpawn? from)
        {
            if (DroppedItems.FindId(thing.Item) == null) { Log($"{Zone}: no item {thing.Item}"); return; }
            _ground.Add(thing);
            if (from != null) _regrow[thing] = from;
            // Unlike creatures, things are listed at the floor itself.
            Show(thing, Floor(thing.At with { Z = thing.At.Z + ZonePopulation.StandingUnits }));
        }

        protected virtual void Show(GroundThing thing, Vector3 at) => _game.ShowOnGround(thing, at);
        protected virtual void Hide(GroundThing thing) => _game._ground.Hide(thing);

        public override void Drop(int item, EqPlace at, float seconds)
        {
            var thing = new GroundThing { Item = item, At = at };
            Add(thing, null);
            if (seconds > 0) _groundLater.Add((_now + seconds, () => Lift(thing)));
        }

        public override void Lift(GroundThing thing)
        {
            if (thing.Taken) return;
            thing.Taken = true;
            _ground.Remove(thing);
            Hide(thing);
            if (_regrow.Remove(thing, out var spawn)) _groundLater.Add((_now + spawn.RespawnSeconds, () => Lay(spawn)));
        }

        public override void UseDoor(int door, bool open)
        {
            _game.Doors?.Force(door, open);
        }
        public override void Log(string text) => GD.Print("QUEST " + text);
    }
}
