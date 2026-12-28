using CampCheck.Game;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Net;
using CampCheck.Player;
using CampCheck.World;
using Godot;
using static CampCheck.Game.Combat.ClassSkills;

namespace CampCheck;

// Class skills that need the zone around the player: picking pockets, begging, the sense of direction and traps.
// docs/reference/class-skills.md.
public partial class GameplaySession
{
    private const float PocketMeters = 4f, TrapSenseMeters = 30f, TrapReachMeters = 6f, TrapTouchMeters = .4f;
    private const float TrapRestSeconds = 2f;
    private const double TrapDisarmedSeconds = 300;

    private readonly Dictionary<int, double> _disarmedTraps = [];
    private float _trapRest;
    /// <summary>Luck in stealing, begging and traps. Checks replace it to get a known result.</summary>
    internal Random SkillLuck { get; set; } = Random.Shared;

    private void WireClassSkills()
    {
        Combat.WeaponOf = mob => Content.FindNpc(mob.DefId) is { } npc && !mob.IsAnimal ? WeaponOn(npc) ?? ShownWeapon(npc) : null;
        Combat.IsAtHome = mob => Content.FindNpc(mob.DefId) is not { Busy: true };
        if (_world.Player is { } player) player.WantsToStand += Combat.StopFeigning;
        Combat.AbilityCast += ability =>
        {
            if (!ability.IsClassSkill) return;
            if (ability.HasFlag(StealFlag) && Target is { } victim) Steal(victim);
            else if (ability.HasFlag(BegFlag) && Target is { } giver) Beg(giver);
            else if (ability.HasFlag(HeadingFlag)) SenseHeading();
            else if (ability.HasFlag(SenseTrapFlag)) SenseTraps();
            else if (ability.HasFlag(DisarmTrapFlag)) DisarmTrap();
        };
    }

    /// <summary>What it still carries.</summary>
    internal LootRoll LeftOn(SpawnedNpc npc) => LootTables.Left(_world.ZoneCode, npc);

    private ItemDef? WeaponOn(SpawnedNpc npc)
        => LeftOn(npc).Drops.Select(d => ItemDatabase.Get(d.Id)).FirstOrDefault(i => i is { WeaponDamage: > 0 });

    /// <summary>A weapon that the creature holds but never drops.</summary>
    private ItemDef? ShownWeapon(SpawnedNpc npc)
        => LootTables.InHands(_world.ZoneCode, npc) is [var main, _] && main != "" && !EqWeaponModels.IsShield(main) ? new ItemDef { Name = "weapon" } : null;

    /// <summary>Refused here, an attempt does not start the reuse time.</summary>
    private string? WhyNoClassSkill(AbilityDef ability)
    {
        if (ability.HasFlag(DisarmTrapFlag)) return NearestTrap(TrapReachMeters) == null ? "There is no trap within reach." : null;
        bool steals = ability.HasFlag(StealFlag);
        if (!steals && !ability.HasFlag(BegFlag)) return null;
        if (Target is not { IsAlive: true } npc) return "You have no target.";
        if (npc.IsPlayer || Content.FindNpc(npc.Id) != npc) return steals ? $"You cannot steal from {npc.Name}." : $"{npc.Name} will not give you anything.";
        if (Combat.IsAutoAttacking) return "Stop attacking first.";
        if (At(npc).DistanceTo(new Vector3(Combat.PlayerX, Combat.PlayerY, Combat.PlayerZ)) > PocketMeters + BodyRadius(npc)) return $"{npc.Name} is too far away.";
        if (!steals) return null;
        if (!IsPerson(npc)) return $"{npc.Name} has no pockets.";
        return npc.Def.Level > MostRobbedLevel(Character.Level) ? $"{npc.Name} is too watchful for you." : null;
    }

    private float BodyRadius(SpawnedNpc npc) => _combatMobs.TryGetValue(npc.Id, out var mob) ? mob.BodyRadius : 0f;

    /// <summary>A living humanoid. Where no source says what it is, someone with coins counts as one.</summary>
    private bool IsPerson(SpawnedNpc npc)
    {
        var def = npc.Def;
        var profile = _combatMobs.TryGetValue(npc.Id, out var mob) ? mob.Profile : MobClassDatabase.Find(def.NpcTypeId, DataZone(def), def.Name, def.Level, def.GuildClass);
        if (profile.BodyType > 0) return profile.BodyType == 1;
        return !def.IsUndead && (def.Kind != NpcKind.Mob || LeftOn(npc).Copper > 0);
    }

    /// <summary>The character has gone too far and gets a fight.</summary>
    private void Enrage(SpawnedNpc npc, string words)
    {
        Nearby(npc, UI.ChatKind.Say, $"{npc.Name} says, “{words}”");
        // Only researched characters have the hit points and factions for a fight.
        if (npc.Def.FactionGroup != 0) Provoke(npc);
        if (_combatMobs.TryGetValue(npc.Id, out var mob)) Combat.Anger(mob, 50f);
    }

    // ------------------------------------------------------------------------------------------------ picking pockets

    private void Steal(SpawnedNpc npc)
    {
        int skill = Character.GetSkill(SkillDatabase.PickPocket);
        Combat.Practice(SkillDatabase.PickPocket);
        if (SkillLuck.NextDouble() < StealNoticed) { Enrage(npc, $"Stop thief! {Character.Name}"); return; }
        if (SkillLuck.NextDouble() >= StealChance(skill, npc.Def.Level)) { ShowMessage($"You fail to pick {npc.Name}'s pocket."); return; }
        var left = LeftOn(npc);
        var items = left.Drops.Where(d => ItemDatabase.Get(d.Id) is { IsMagic: false, IsNoDrop: false, WeaponDamage: 0, BagSlots: 0 }).ToArray();
        var coins = ClassSkills.Coins(skill).Where(c => c <= left.Copper).ToArray();
        if (items.Length == 0 && coins.Length == 0) { ShowMessage($"{npc.Name} has nothing worth taking."); return; }
        int copper = 0;
        string item = "";
        if (coins.Length == 0 || items.Length > 0 && SkillLuck.Next(2) == 0) item = items[SkillLuck.Next(items.Length)].Id;
        else
        {
            int coin = coins[SkillLuck.Next(coins.Length)];
            copper = coin * Math.Min(SkillLuck.Next(1, skill / 25 + 2), left.Copper / coin);
        }
        // Two thieves may reach for the same purse, so the server says who has it.
        if (npc.IsRemote) Online?.Tell(Msg.Steal, w => { w.Write(npc.Number); w.Write(copper); w.Write(item); });
        else (copper, item) = npc.Rob(left, copper, item);
        if (!npc.IsRemote) Pocket(npc, copper, item);
    }

    private void HearTheft(BinaryReader r)
    {
        var npc = _tracks.GetValueOrDefault(r.ReadUInt16())?.Npc;
        ushort by = r.ReadUInt16();
        int copper = r.ReadInt32();
        string item = r.ReadShort(100);
        if (npc == null) return;
        if (copper > 0 || item != "") npc.NoteTheft(copper, item);
        if (by != 0 && by == Online?.Id) Pocket(npc, copper, item);
    }

    private void Pocket(SpawnedNpc npc, int copper, string item)
    {
        if (copper <= 0 && item == "") { ShowMessage($"{npc.Name} has nothing worth taking."); return; }
        if (copper > 0) Combat.AddCoins(copper);
        if (item != "" && !Character.Inventory.Grant(item)) { ShowMessage(ItemDatabase.Get(item)!.AlreadyOwned); return; }
        ShowMessage($"You steal {(item != "" ? ItemDatabase.Get(item)?.Name ?? item : Currency.Format(copper))} from {npc.Name}.");
        Sheet.UpdateBag();
        WorldChanged?.Invoke();
    }

    // ------------------------------------------------------------------------------------------------ begging

    private void Beg(SpawnedNpc npc)
    {
        // Shopkeepers and trainers have heard it all before.
        if (npc.Def.IsMerchant || npc.Def.Kind == NpcKind.GuildMaster) { ShowMessage($"{npc.Name} will not give you anything."); return; }
        int skill = Character.GetSkill(SkillDatabase.Begging);
        Combat.Practice(SkillDatabase.Begging);
        bool person = IsPerson(npc);
        if (SkillLuck.Next(100) < BegAnger(Character.Level, npc.Def.Level, SkillLuck))
        {
            if (person) Enrage(npc, "You have the audacity to beg from me??!");
            else if (_combatMobs.TryGetValue(npc.Id, out var mob)) Combat.Anger(mob, 50f);
            return;
        }
        if (!person || SkillLuck.NextDouble() >= BegChance(skill)) { ShowMessage($"{npc.Name} ignores you."); return; }
        int copper = SkillLuck.Next(1, 11);
        Nearby(npc, UI.ChatKind.Say, $"{npc.Name} says, “Here {Character.Name} take this and LEAVE ME ALONE!”");
        Combat.AddCoins(copper);
        ShowMessage($"{npc.Name} gives you {Currency.Format(copper)}.");
        WorldChanged?.Invoke();
    }

    // ------------------------------------------------------------------------------------------------ direction

    // EverQuest's headings run from north over west.
    private static readonly string[] Winds = ["North", "Northwest", "West", "Southwest", "South", "Southeast", "East", "Northeast"];

    internal static string WindOf(float yaw) => Winds[Mathf.PosMod(Mathf.RoundToInt((yaw - YawOf(0f)) / Mathf.Tau * 8f), 8)];

    private void SenseHeading()
        => ShowMessage(SkillLuck.NextDouble() < HeadingChance(Character.GetSkill(SkillDatabase.SenseHeading))
            ? $"You think you are heading {WindOf(_world.Player?.FacingYaw ?? 0f)}." : "You have no idea what direction you are facing.");

    // ------------------------------------------------------------------------------------------------ traps

    /// <summary>EverQuest's data does not say what its traps do. These follow the levels of the creatures around them.</summary>
    internal static (int Least, int Most) TrapDamage(string zone) => zone switch
    {
        "soldunga" => (20, 60), "soldungb" => (40, 120), _ => (10, 30),
    };

    // Something wider than this is a barrier around a hall, such as the one in Sleeper's Tomb, and no trap.
    private const float WidestTrap = 20f, FallReachMeters = 6f;

    /// <summary>What can hurt somebody here.</summary>
    internal IEnumerable<ZoneDoors.Placed> Traps
        => Doors?.All.Where(d => d.Def.Kind == DoorKind.Trap && MathF.Max(d.Model.Bounds.Size.X, d.Model.Bounds.Size.Z) < WidestTrap) ?? [];

    internal bool IsArmed(ZoneDoors.Placed trap) => _disarmedTraps.GetValueOrDefault(trap.Def.Id) <= Time.GetTicksMsec() / 1000.0;

    private ZoneDoors.Placed? NearestTrap(float within)
    {
        var here = new Vector3(Combat.PlayerX, Combat.PlayerY, Combat.PlayerZ);
        return Traps.Where(IsArmed).Select(d => (Trap: d, Away: ZoneDoors.Distance(d, here)))
            .Where(t => t.Away <= within).OrderBy(t => t.Away).Select(t => t.Trap).FirstOrDefault();
    }

    /// <summary>Whoever touches a trap is hurt, at most once every two seconds.</summary>
    private void TickTraps(float dt)
    {
        _trapRest = Math.Max(0f, _trapRest - dt);
        if (_trapRest > 0f || Doors is not { } doors || !Character.IsAlive || _reviveTimer > 0f || _world.Player is not { } player) return;
        foreach (var trap in Traps)
        {
            if (trap.Body.GlobalPosition.DistanceSquaredTo(player.GlobalPosition) > 900f) continue;
            if (!(trap.Falls ? IsBelow(trap, player.GlobalPosition) && !doors.IsFalling(trap) : Touches(trap, player.GlobalPosition)) || !IsArmed(trap)) continue;
            if (trap.Falls) doors.Fall(trap, trap.Bounds.Position.Y - player.GlobalPosition.Y);
            Spring();
            return;
        }
    }

    private static bool IsBelow(ZoneDoors.Placed block, Vector3 feet)
    {
        Aabb box = block.Bounds;
        return feet.X >= box.Position.X && feet.X <= box.End.X && feet.Z >= box.Position.Z && feet.Z <= box.End.Z
            && feet.Y < box.Position.Y && feet.Y > box.Position.Y - FallReachMeters;
    }

    private static bool Touches(ZoneDoors.Placed trap, Vector3 feet)
    {
        // In the trap's own space, because a swinging blade is long and thin.
        var into = trap.Body.GlobalTransform.AffineInverse();
        Aabb box = trap.Model.Bounds.Grow(TrapTouchMeters);
        foreach (float height in new[] { .2f, .9f, 1.6f }) if (box.HasPoint(into * (feet + Vector3.Up * height))) return true;
        return false;
    }

    private void Spring()
    {
        _trapRest = TrapRestSeconds;
        var (least, most) = TrapDamage(_world.ZoneCode);
        Combat.HurtByTrap(SkillLuck.Next(least, most + 1));
        if (Character.IsAlive && _world.Player is { InOneShot: false, IsLying: false } player) player.PlayOneShot(AvatarAnimState.Damage);
    }

    private void SenseTraps()
    {
        var trap = NearestTrap(TrapSenseMeters);
        if (trap != null) Combat.Practice(SkillDatabase.SenseTraps);
        if (trap == null || SkillLuck.NextDouble() >= TrapChance(Character.GetSkill(SkillDatabase.SenseTraps))) { ShowMessage("You sense no traps."); return; }
        Vector3 way = trap.Bounds.GetCenter() - new Vector3(Combat.PlayerX, Combat.PlayerY, Combat.PlayerZ);
        ShowMessage($"You sense a trap to the {WindOf(MathF.Atan2(way.X, way.Z))}.");
    }

    private void DisarmTrap()
    {
        if (NearestTrap(TrapReachMeters) is not { } trap) return;
        Combat.Practice(SkillDatabase.DisarmTraps);
        if (SkillLuck.NextDouble() < TrapChance(Character.GetSkill(SkillDatabase.DisarmTraps)))
        {
            _disarmedTraps[trap.Def.Id] = Time.GetTicksMsec() / 1000.0 + TrapDisarmedSeconds;
            ShowMessage("You have disarmed the trap.");
            return;
        }
        ShowMessage("You fail to disarm the trap.");
        // A clumsy hand sets it off now and then.
        if (SkillLuck.Next(4) == 0) Spring();
    }
}
