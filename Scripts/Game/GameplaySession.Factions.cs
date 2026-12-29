using CampCheck.Game;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.UI;
using Godot;

namespace CampCheck;

// What standing with a faction does in the world: who attacks, who trades and what they say. See docs/reference/factions.md.
public partial class GameplaySession
{
    public FactionBook Factions { get; private set; } = null!;

    /// <summary>A threatening creature looks at a player beside it once a second and attacks one time in four.</summary>
    private const float WaryLookSeconds = 1f, WaryChance = .25f;
    private const double TurnSeconds = 5;

    private bool _reweigh;
    private readonly List<SpawnedNpc> _called = new();
    private (SpawnedNpc Npc, double Until)? _turning;

    private void WireFactions()
    {
        Factions.Message += text => Say(ChatKind.Faction, text);
        // A kill can change standings while the spawns are being walked through, so this waits for the next tick.
        Factions.Changed += () => _reweigh = true;
        Character.EquipmentChanged += () => _reweigh = true;
        Factions.Overlooks = npc => Combat.IsFeigned || (_combatMobs.TryGetValue(npc.Id, out var mob) ? Combat.GoesUnnoticedBy(mob) : Character.IsInvisible || Combat.Unseen(npc.WorldX, npc.WorldZ, npc.Yaw));
        Factions.Serves = npc => _combatMobs.TryGetValue(npc.Id, out var mob) && mob.IsCharmed;
        Combat.FriendTarget = ChooseFriend;
        Combat.Befriended += Befriend;
        Factions.IsFighting = npc => _combatMobs.TryGetValue(npc.Id, out var mob) && mob.IsAlive && mob.Aggroed;
    }

    internal FactionWindow Standings { get; private set; } = null!;

    private void AddStandings()
    {
        AddWindow(Standings);
        Sheet.OpenFactions += Standings.Toggle;
    }

    private void SettleFactions()
    {
        foreach (var npc in _called) if (npc.IsAlive) Provoke(npc);
        _called.Clear();
        if (_reweigh) Reweigh();
    }

    /// <summary>Everyone decides again whether to attack. A fight that has begun goes on.</summary>
    private void Reweigh()
    {
        _reweigh = false;
        foreach (SpawnedNpc npc in Content.Npcs)
        {
            if (npc.IsAlive && npc.Def.FactionGroup != 0) Reweigh(npc);
        }
    }

    private void Reweigh(SpawnedNpc npc)
    {
        if (!Content.Weigh(npc)) return;
        if (_combatMobs.TryGetValue(npc.Id, out var foe) && foe.IsAlive && foe.Aggroed) npc.Def.Provoked |= npc.Def.Kind != NpcKind.Mob;
        SyncFighter(npc);
        Actors?.RefreshLabel(npc);
        if (!_combatMobs.TryGetValue(npc.Id, out var mob) || mob.Raid != null) return;
        mob.AttacksOnSight = npc.Def.AttacksOnSight;
        mob.Wary = npc.Def.Wary;
    }

    /// <summary>A quest script moves a character to another faction group, or to none, until it comes up again.</summary>
    internal void ChangeSides(SpawnedNpc npc, int group)
    {
        if (!npc.IsAlive || npc.Def.FactionGroup == group) return;
        npc.Def.Allegiance = group;
        Reweigh(npc);
    }

    // ------------------------------------------------------------------------------------------------ Alliance and its kind

    private SpawnedNpc? _friend;

    /// <summary>The target of a spell such as Alliance. Says what is wrong with it, or nothing.</summary>
    private string? ChooseFriend(float range)
    {
        if (TargetingSelf || Target is not { IsAlive: true } npc) return "You have no valid target.";
        if (_world.Player is { } player && At(npc).DistanceTo(player.GlobalPosition) > range * MobClassDatabase.MetersPerUnit) return "Your target is too far away.";
        _friend = npc;
        return null;
    }

    private void Befriend(int points, bool aloud)
    {
        if (_friend is not { IsAlive: true } npc) return;
        if (FactionTable.Primary(npc.Def.FactionGroup) is not (> 0 and var faction))
        {
            if (aloud) ShowMessage("Your target looks unaffected.");
            return;
        }
        Factions.Befriend(faction, points);
        if (aloud) Nearby(npc, ChatKind.Combat, $"{npc.Name} looks friendly.");
    }


    /// <summary>Gives a character who can be fought a place in combat, and takes it away again.</summary>
    private void SyncFighter(SpawnedNpc npc)
    {
        bool fights = _combatMobs.ContainsKey(npc.Id);
        if (npc.Def.IsAttackable == fights) return;
        if (_npcToCandidateId.Remove(npc.Id, out int old)) _candidateToNpc.Remove(old);
        if (fights && _combatMobs.Remove(npc.Id, out var gone)) Combat.RemoveMob(gone.Id);
        RegisterActor(npc);
        if (_combatMobs.TryGetValue(npc.Id, out var mob) && npc.IsAlive) mob.Hp = Math.Clamp(npc.CurrentHp, 1, mob.MaxHp);
        if (Target == npc) Combat.SetTarget(mob);
    }

    /// <summary>A peaceful character becomes someone to fight, and a guard an enemy. Merchants stay out of every fight.</summary>
    internal void Provoke(SpawnedNpc npc)
    {
        if (npc.Def.IsMerchant || (npc.Def.IsAttackable && !npc.Def.IsPeacefulGuard)) return;
        npc.Def.Provoked = true;
        SyncFighter(npc);
        Actors?.RefreshLabel(npc);
    }

    /// <summary>Attacking someone peaceful who is no guard takes a second press, so nobody loses their home city to a stray key.</summary>
    private bool TurnOn(SpawnedNpc npc)
    {
        // Only researched characters have the hit points and factions for it.
        if (npc.Def.IsMerchant || npc.Def.FactionGroup == 0 || Content.FindNpc(npc.Id) != npc)
        {
            ShowMessage($"{npc.Name} is not an attackable enemy.");
            return false;
        }
        double now = Time.GetTicksMsec() / 1000.0;
        if (_turning is not { } turning || turning.Npc != npc || now > turning.Until)
        {
            _turning = (npc, now + TurnSeconds);
            ShowMessage($"{npc.Name} is not your enemy. Attack again to turn on them. Their friends will remember it.");
            return false;
        }
        _turning = null;
        Provoke(npc);
        return true;
    }

    private static bool LosesPatience(CombatMob mob)
    {
        double now = Time.GetTicksMsec() / 1000.0;
        if (now < mob.NextWaryLook) return false;
        mob.NextWaryLook = now + WaryLookSeconds;
        return GD.Randf() < WaryChance;
    }

    /// <summary>Peaceful friends within their own watch distance join in. They fight from the next tick on.</summary>
    private void CallTownspeople(SpawnedNpc victim, CombatMob fighter, Vector3 at)
    {
        int group = victim.Def.FactionGroup;
        if (group == 0) return;
        foreach (SpawnedNpc npc in Content.Npcs)
        {
            if (!npc.IsAlive || npc == victim || npc.Def.Kind == NpcKind.Mob || npc.Def.IsMerchant || npc.Def.FactionGroup == 0) continue;
            if (npc.Def.IsAttackable && !_combatMobs.ContainsKey(npc.Id)) continue;
            float reach = npc.Def.HearingMeters > 0f ? npc.Def.HearingMeters : npc.Def.AggroRangeMeters > .1f ? npc.Def.AggroRangeMeters : CallMeters;
            if (At(npc).DistanceTo(at) > reach || MathF.Abs(npc.WorldY - at.Y) > 4f || !FactionTable.Helps(npc.Def.FactionGroup, group) || !HasLineOfSight(npc, at)) continue;
            if (!npc.Def.IsAttackable) { _called.Add(npc); continue; }
            var mob = _combatMobs[npc.Id];
            if (mob.Aggroed || mob.IsControlled || mob.IsLulled) continue;
            (fighter.Holder ?? Combat).Anger(mob);
            mob.AttackTimer = MathF.Max(mob.AttackTimer, 1f);
            Announce(npc, fighter, $"{npc.Name} comes to the aid of {victim.Name}!");
        }
    }

    // ------------------------------------------------------------------------------------------------ talk and trade

    /// <summary>EverQuest's own refusals, by what the merchant dislikes most.</summary>
    private bool RefusesTrade(SpawnedNpc npc)
    {
        string? words = null;
        if (Factions.IsFighting(npc)) words = "I'm sorry, I am busy right now.";
        else if (Character.IsInvisible)
        {
            ShowMessage($"{npc.Name} cannot see you.");
            return true;
        }
        else if (Factions.Con(npc) >= FactionCon.Dubious)
        {
            int faction = FactionTable.Primary(npc.Def.FactionGroup), deeds = Factions.Earned(faction);
            var (race, cls, _) = Factions.Opinion(faction);
            string[] lines;
            if (deeds <= race && deeds <= cls)
                lines = ["Creatures like you make me sick..the things you do..get out of here Pagan!", "After all the things you've done..the things you believe in..leave my shop!",
                    "Actions speak louder than beliefs, and I despise both your actions and all you believe in.", "Get out of here now!",
                    "I am tolerant by nature..but infidels like you push me past my limit..get out!", "I cannot abide you or your actions against all that is right..BE GONE!"];
            else if (cls <= race)
            {
                string kind = Character.ClassName + "s";
                lines = [$"It's {kind} like you that are ruining the continent...get OUT!", $"Isn't there some kind of ordinance against {kind} crawling out from under their rocks?",
                    $"{kind} like you don't have any place in my shop..now make way for welcome customers.", $"I thought scumbag {kind} like you just stole whatever they need.  Now GET OUT!"];
            }
            else if (SeenRace > 12 && SeenRace is not (128 or 130))
                lines = ["I don't have anything to do with your little gang..move along.", "Members of your little \"club\" have ruined things around here..get lost!", "I don't have anything to do with your damned club..move along."];
            else
            {
                string kind = SeenRace switch { 1 => "Humans", 2 => "Barbarians", 3 => "Erudites", 4 => "Wood Elves", 5 => "High Elves", 6 => "Dark Elves",
                    7 => "Half Elves", 8 => "Dwarves", 9 => "Trolls", 10 => "Ogres", 11 => "Halflings", 128 => "Iksar", 130 => "Vah Shir", _ => "Gnomes" };
                lines = [$"I don't like to speak to {kind} much less sell to them!", $"It's not enough that you {kind} have ruined your own land. Now get lost!",
                    $"I have something here that {kind} use..let me see...it's the EXIT, now get LOST!", $"Don't you {kind} have your own merchants?  Whatever, I'm not selling anything to you!",
                    $"I don't have anything to do with {kind}..move along."];
            }
            words = lines[Random.Shared.Next(lines.Length)];
        }
        if (words == null) return false;
        Nearby(npc, ChatKind.Say, $"{npc.Name} says, “{words}”");
        return true;
    }

    internal void TryTradeForTest(SpawnedNpc npc) => OnVendorRequested(npc);

    private string Consider(SpawnedNpc npc)
    {
        string manner = Factions.Con(npc) switch
        {
            FactionCon.Ally => "regards you as an ally", FactionCon.Warmly => "looks upon you warmly", FactionCon.Kindly => "kindly considers you",
            FactionCon.Amiable => "judges you amiably", FactionCon.Indifferent => "regards you indifferently", FactionCon.Apprehensive => "looks your way apprehensively",
            FactionCon.Dubious => "glowers at you dubiously", FactionCon.Threatening => "glares at you threateningly", _ => "scowls at you, ready to attack",
        };
        return $"{npc.Name} {manner}.";
    }

    private string Standing(int faction)
        => $"{FactionTable.Name(faction)} · {Factions.ConOf(faction)} · standing {Factions.Value(faction)}, earned {Factions.Earned(faction):+#;-#;0}";

    /// <summary>/faction lists earned standings, /faction name looks one up, and /faction name +50 changes it in debug mode.</summary>
    private void FactionCommand(string text)
    {
        void Info(string line) => Say(ChatKind.System, line);
        if (text.Length == 0)
        {
            var known = Factions.AllEarned.OrderByDescending(f => Math.Abs(f.Value)).ToList();
            if (known.Count == 0) Info("Your deeds have not changed any faction yet. /faction name looks one up.");
            foreach (var (faction, _) in known.Take(20)) Info(Standing(faction));
            if (known.Count > 20) Info($"{known.Count - 20} more. /faction name looks one up.");
            return;
        }
        int space = text.LastIndexOf(' '), change = 0;
        bool changes = space > 0 && text[space + 1] is ('+' or '-') && int.TryParse(text[(space + 1)..], out change);
        string name = changes ? text[..space].Trim() : text;
        var found = FactionTable.Ids.Where(id => FactionTable.Name(id).Equals(name, StringComparison.OrdinalIgnoreCase)).ToList();
        if (found.Count == 0) found = FactionTable.Ids.Where(id => FactionTable.Name(id).Contains(name, StringComparison.OrdinalIgnoreCase)).ToList();
        if (found.Count == 0) { Info($"No faction is called “{name}”."); return; }
        if (changes)
        {
            if (!Escape.DebugEnabled) Info("Enable Debug Mode in the Escape menu to change a standing.");
            else if (found.Count > 1) Info($"{found.Count} factions match “{name}”. Type the whole name.");
            else Factions.Add(found[0], change);
        }
        foreach (int id in found.Take(10)) Info(Standing(id));
        if (found.Count > 10) Info($"{found.Count - 10} more. Type more of the name.");
    }
}
