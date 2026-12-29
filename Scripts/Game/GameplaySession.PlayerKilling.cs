using System.Text.Json;
using CampCheck.Game.Combat;
using CampCheck.Game.Items;
using CampCheck.Net;
using CampCheck.UI;

namespace CampCheck;

// Fights with other players outside of duels. The server says whom the player may attack. docs/reference/player-killing.md.
public partial class GameplaySession
{
    private readonly HashSet<ushort> _rivalIds = [];
    private readonly Dictionary<ushort, CombatMob> _rivals = new();
    /// <summary>The pets of rivals, by their owner. They can be attacked too.</summary>
    private readonly Dictionary<ushort, CombatMob> _rivalPets = new();
    private readonly record struct KillingRule(PlayerKilling Rule, TeamRule Teams, bool Items, bool Red, string Wars = "");
    private KillingRule? _killing;
    /// <summary>What happened to the body while the player was away: who killed it, or how much health it lost.</summary>
    private (string Killer, int Lost)? _absence;
    private bool _fellAway;
    internal SpoilsWindow Spoils { get; private set; } = null!;
    private string _conditionTold = "";
    private float _conditionIn;
    private double _refusedAt;

    /// <summary>Others can attack the player.</summary>
    internal bool IsRed => _killing is { Red: true };
    internal IEnumerable<CombatMob> Rivals => _rivals.Values;
    internal IEnumerable<CombatMob> RivalPets => _rivalPets.Values;
    /// <summary>In a fight with another player, outside of a duel. Nobody camps out of one.</summary>
    internal bool FightsRival => Character.IsAlive && _rivals.Values.Concat(_rivalPets.Values).Any(Combat.IsEngaged);
    /// <summary>With the pet of a rival, the rival. 0 for anybody who is none.</summary>
    private ushort RivalIdOf(CombatMob? mob) => mob is not { IsRival: true } ? (ushort)0 : _rivals.Concat(_rivalPets).FirstOrDefault(r => r.Value == mob).Key;

    private void ShareKilling(OnlineClient net)
    {
        AddChild(Spoils = new SpoilsWindow(Sheet) { Take = (corpse, item) =>
        {
            if (Character.Inventory.Refuses(item)) { ShowMessage("You already have that Lore item."); return; }
            Online?.Tell(Msg.RivalTake, w => { w.Write(corpse); w.Write(item); });
        } });
        net.Quarrelled += HearKilling;
        net.HearAgain();
        WentOffline += () => net.Quarrelled -= HearKilling;
    }

    private bool IsHostile(ushort id) => Combat.Foe?.DefId == PeerPrefix + id || _rivals.ContainsKey(id);

    private void HearKilling(Msg kind, BinaryReader r)
    {
        if (!IsInstanceValid(Chat)) return;
        switch (kind)
        {
            case Msg.Rivals:
                var now = new KillingRule((PlayerKilling)r.ReadByte(), (TeamRule)r.ReadByte(), r.ReadBoolean(), r.ReadBoolean());
                _rivalIds.Clear();
                for (int n = r.ReadUInt16(); n > 0; n--) _rivalIds.Add(r.ReadUInt16());
                now = now with { Wars = r.ReadString() };
                Announce(_killing, _killing = now);
                _conditionTold = "";
                _conditionIn = 0f;
                MatchRivals();
                break;
            case Msg.RivalState when _rivals.TryGetValue(r.ReadUInt16(), out var rival):
                ReadCondition(rival, r);
                // Their body can be killed after they have left.
                if (!rival.IsAlive && Target?.Id == rival.DefId) Combat.StopAutoAttack();
                break;
            case Msg.RivalBlow when _rivals.TryGetValue(r.ReadUInt16(), out var striker): ReceiveBlow(striker, r); break;
            case Msg.RivalAbsence: _absence = (r.ReadString(), r.ReadInt32()); break;
            case Msg.RivalTake: GiveUpItem(r.ReadUInt16(), r.ReadString(), r.ReadString()); break;
            case Msg.RivalGift: TakeItem(r.ReadString(), r.ReadString(), ReadGoods(r.ReadText())); break;
            case Msg.RivalFall:
                string name = r.ReadString();
                int copper = Math.Clamp(r.ReadInt32(), 0, int.MaxValue - Combat.CoinsCopper);
                bool late = r.ReadBoolean();
                string corpse = r.ReadString();
                var goods = Enumerable.Range(0, r.ReadByte()).Select(_ => Inventory.Sound(new InventoryItem { Id = r.ReadString(), Count = r.ReadUInt16() })).OfType<InventoryItem>().ToList();
                Combat.AddCoins(copper);
                if (!late) Say(ChatKind.Combat, $"You have slain {name}!");
                if (copper > 0) Say(ChatKind.Loot, $"You take {Currency.Format(copper)} from {name}.");
                if (goods.Count > 0) Spoils.Open(name, corpse, goods);
                WorldChanged?.Invoke();
                break;
        }
    }

    private void Announce(KillingRule? was, KillingRule? now)
    {
        if (was == now || now is not { } rule) return;
        // The server tells of guild wars itself.
        if (was is { } before && before with { Wars = rule.Wars } == rule) return;
        if (rule.Red) Say(ChatKind.System, rule.Rule == PlayerKilling.Everyone
            ? $"On this server players can attack each other{Limits(rule)}. Type /pvp for the rules."
            : $"You follow Discord. Others who do can attack you{Limits(rule)}. Type /pvp for the rules.");
        else if (was is { Red: true }) Say(ChatKind.System, "Other players can no longer attack you.");
    }

    private static string Limits(KillingRule rule) => rule.Teams switch
    {
        TeamRule.Race => " if they are of another team, up to eight levels apart",
        TeamRule.Deity => " if they are of another team, whatever their level",
        _ => ", up to four levels apart",
    };

    private void TellKillingRules()
    {
        if (_killing is not { } now)
        {
            Say(ChatKind.System, Character.FollowsDiscord ? "You follow Discord. That counts on a server that allows it." : "You keep to Order. Nobody can attack you outside of a duel.");
            return;
        }
        Say(ChatKind.System, now.Rule switch
        {
            PlayerKilling.Off => "On this server players fight each other in duels only.",
            PlayerKilling.Everyone => $"On this server players from level 6 can attack each other{Limits(now)}.",
            _ => $"On this server only those who follow Discord can attack each other{Limits(now)}. Give the Tome of Order and Discord to a Priest of Discord to join them. Ask the priest to read the tome to go back.",
        });
        if (now.Teams != TeamRule.None && now.Rule != PlayerKilling.Off)
            Say(ChatKind.System, $"Your team: {PlayerTeams.Name(now.Teams, PlayerTeams.Of(now.Teams, LookNow()))}. Different teams cannot group or help each other.");
        bool fights = now.Red || now.Wars != "";
        if (now.Wars != "") Say(ChatKind.System, $"Your guild is at war with {now.Wars}. Its members can attack you whatever their level, and you them.");
        Say(ChatKind.System, !fights ? "Nobody can attack you outside of a duel."
            : $"You can be attacked, and so can your pet. Whoever kills you takes the coin you carry{(now.Items ? " and one item that you wear or carry outside of bags, but no weapon and nothing No Drop" : "")}. The rest stays on your corpse and you lose no experience.");
        if (fights) Say(ChatKind.System, "You cannot camp in the middle of such a fight. If you quit, your body stays behind for a minute and can be killed.");
    }

    /// <summary>The Priest of Discord takes the player in or lets them go.</summary>
    private void FollowDiscord(bool follows)
    {
        if (Character.FollowsDiscord == follows) return;
        Character.FollowsDiscord = follows;
        if (Online == null || _killing is { Rule: PlayerKilling.Off })
            Say(ChatKind.System, follows ? "You follow Discord now. Players fight each other only on a server that allows it, so nothing else changes here." : "You keep to Order again.");
        WorldChanged?.Invoke();
    }

    /// <summary>The server may speak of somebody before they appear, and the other way around.</summary>
    private void MatchRivals()
    {
        foreach (var (id, rival) in _rivals.ToList())
        {
            if (_rivalIds.Contains(id) && _peers.TryGetValue(id, out var still) && still.Look.Level == rival.Level) continue;
            _rivals.Remove(id);
            Combat.RemoveRival(rival);
            if (_peers.TryGetValue(id, out var peer)) MarkFoe(peer.Actor, IsHostile(id));
            if (Target?.Id == rival.DefId) UpdateTargetFrame();
        }
        foreach (ushort id in _rivalIds)
        {
            if (_rivals.ContainsKey(id) || !_peers.TryGetValue(id, out var peer)) continue;
            var rival = _rivals[id] = CombatEngine.MakeFoe(_nextMobId++, peer.Actor.Id, PersonOf(id, peer.Look), rival: true);
            Combat.AddMob(rival);
            MarkFoe(peer.Actor, true);
            if (Target?.Id == rival.DefId) UpdateTargetFrame();
        }
        MatchPets();
        PlaceRivals();
    }

    private void MatchPets()
    {
        foreach (var (id, mob) in _rivalPets.ToList())
        {
            if (_rivals.ContainsKey(id) && _farPets.TryGetValue((id, MainPet), out var still) && still.Actor.Id == mob.DefId && still.Look.Health > 0) { mob.Hp = still.Look.Health; continue; }
            _rivalPets.Remove(id);
            Combat.RemoveRival(mob);
            if (_farPets.Values.FirstOrDefault(p => p.Actor.Id == mob.DefId) is { } gone) MarkFoe(gone.Actor, false);
            if (Target?.Id == mob.DefId) UpdateTargetFrame();
        }
        foreach (ushort id in _rivals.Keys)
        {
            if (_rivalPets.ContainsKey(id) || !_farPets.TryGetValue((id, MainPet), out var pet) || pet.Look.Health == 0) continue;
            var mob = _rivalPets[id] = CombatEngine.MakeRivalPet(_nextMobId++, pet.Actor.Id, pet.Look.Name, pet.Look.Level);
            mob.Hp = pet.Look.Health;
            Combat.AddMob(mob);
            MarkFoe(pet.Actor, true);
            if (Target == pet.Actor) UpdateTargetFrame();
        }
    }

    private void PlaceRivals()
    {
        foreach (var (id, mob) in _rivalPets)
            if (_farPets.TryGetValue((id, MainPet), out var pet)) (mob.X, mob.Y, mob.Z, mob.Yaw) = (pet.Actor.WorldX, pet.Actor.WorldY, pet.Actor.WorldZ, pet.Actor.Yaw);
        foreach (var (id, rival) in _rivals)
            if (_peers.TryGetValue(id, out var peer)) (rival.X, rival.Y, rival.Z, rival.Yaw) = (peer.Actor.WorldX, peer.Actor.WorldY, peer.Actor.WorldZ, peer.Actor.Yaw);
    }

    private void TickRivals(float dt)
    {
        if (_absence != null && !Entering && Character.IsAlive) SufferAbsence();
        if (_rivals.Count == 0 && _rivalIds.Count == 0) return;
        MatchRivals();
        foreach (var rival in _rivals.Values.Concat(_rivalPets.Values)) CombatEngine.FadeEffects(rival, dt);
        if (_rivals.Count == 0 || (_conditionIn -= dt) > 0f) return;
        _conditionIn = DuelStateSeconds;
        TellCondition(Msg.RivalState, ref _conditionTold);
    }

    /// <summary>Sends a blow to a rival. False when it is meant for somebody else.</summary>
    private bool TellRival(CombatMob mob, DuelBlow kind, Action<BinaryWriter> body)
    {
        if (!mob.IsRival) return false;
        ushort id = RivalIdOf(mob);
        if (id == 0) return true;
        Combat.EngageRival(mob);
        bool pet = _rivalPets.GetValueOrDefault(id) == mob;
        Online?.Tell(Msg.RivalBlow, w => { w.Write(id); w.Write((byte)(pet ? kind | DuelBlow.OnPet : kind)); body(w); });
        return true;
    }

    /// <summary>Whether another player struck the last blow.</summary>
    /// <param name="slayer">Who gets the coin: 0 for whoever killed the body while the player was away, null if they are gone.</param>
    private bool FellToRival(out ushort? slayer)
    {
        slayer = null;
        bool away = _fellAway;
        _fellAway = false;
        if (!Combat.SlainByRival(out var mob) && !away) return false;
        foreach (var rival in _rivals.Values.Concat(_rivalPets.Values)) rival.EngagedUntil = 0;
        if (away) slayer = 0;
        else if (RivalIdOf(mob) is > 0 and var id) slayer = id;
        return true;
    }

    /// <summary>The slayer's game gets the coin, which leaves this one, and hears what is on the corpse if its player may choose from it.</summary>
    private void TellFall(ushort slayer, int copper, PlayerCorpse corpse)
    {
        var goods = _killing is { Items: true } ? corpse.Spoils().Take(200).ToList() : [];
        SaveFirst?.Invoke();
        Online?.Tell(Msg.RivalFall, w =>
        {
            w.Write(slayer); w.Write(copper); w.Write(corpse.Id); w.Write((byte)goods.Count);
            foreach (var item in goods) { w.Write(item.Id); w.Write((ushort)Math.Clamp(item.Count, 1, ushort.MaxValue)); }
        });
    }

    internal void HearAbsenceForTest(string killer, int lost) => _absence = (killer, lost);

    /// <summary>The player left in the middle of a fight, and this is how it went on.</summary>
    private void SufferAbsence()
    {
        var (killer, lost) = _absence!.Value;
        _absence = null;
        if (killer != "")
        {
            Say(ChatKind.Combat, $"You left in the middle of a fight, and {killer} has slain you.");
            _fellAway = true;
            Combat.GiveLife();
            return;
        }
        int hurt = Math.Min(lost, Character.Hp - 1);
        if (hurt <= 0) return;
        Character.SetHp(Character.Hp - hurt);
        Say(ChatKind.Combat, $"You left in the middle of a fight, and your body took {hurt} points of damage.");
    }

    /// <summary>The slayer has chosen an item. If it is still on the corpse, it goes to them.</summary>
    private void GiveUpItem(ushort to, string corpseId, string id)
    {
        var item = _killing is { Items: true } ? Graves.All.Find(c => c.Id == corpseId)?.TakeSpoil(id) : null;
        void Body(BinaryWriter w) { w.Write(to); w.Write(corpseId); w.WriteText(item == null ? "" : JsonSerializer.Serialize(new[] { item })); }
        if (item == null) { Online?.Tell(Msg.RivalGift, Body); return; }
        if (!GiveAway(Msg.RivalGift, Body, [item])) { Character.Inventory.Receive(item); return; }
        Say(ChatKind.Loot, $"{(_peers.TryGetValue(to, out var peer) ? peer.Look.Name : "Your slayer")} takes {ItemDatabase.Get(id)?.Name ?? "an item"} from your corpse.");
        _gravesChanged = _tombstonesStale = true;
        WorldChanged?.Invoke();
    }

    private void TakeItem(string from, string corpse, List<InventoryItem> goods)
    {
        foreach (var item in goods)
        {
            Character.Inventory.Receive(item);
            Say(ChatKind.Loot, from == "" ? $"{ItemDatabase.Get(item.Id)!.Name} came back to you, because your slayer is gone." : $"You take {ItemDatabase.Get(item.Id)!.Name} from {from}.");
        }
        if (from != "") Spoils.Done(corpse);
        AfterTrade();
    }

    /// <summary>Those who keep to Order cannot help those who follow Discord. The server would not pass it on.</summary>
    private bool MayHelp(ushort id)
    {
        if (!_peers.TryGetValue(id, out var peer) || !peer.Look.Red) return true;
        bool apart = _killing is { } rule && PlayerTeams.AreApart(rule.Teams, LookNow() with { Red = IsRed }, peer.Look);
        if (IsRed && !apart) return true;
        double now = Godot.Time.GetTicksMsec() / 1000.0;
        if (now > _refusedAt + 5) Say(ChatKind.System, $"Your spells cannot help {peer.Look.Name}, who {(apart ? "belongs to another team" : "follows Discord")}.");
        _refusedAt = now;
        return false;
    }
}
