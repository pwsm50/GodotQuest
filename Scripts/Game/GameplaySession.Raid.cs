using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Player;
using CampCheck.UI;
using Godot;

namespace CampCheck;

// What raid bosses and frightening spells do to the world. The rules of the fights are in CombatEngine.Raid.cs.
public partial class GameplaySession
{
    private float _fearTurn;
    private Vector3 _fearDirection;

    private void WireRaids()
    {
        Combat.RaidShout += ShowRaidShout;
        Combat.RaidNoise += (_, line) => Say(ChatKind.Emote, line);
        Combat.MobPushed += PushBack;
        Combat.PlayerThrown += (mob, outward, upward) =>
        {
            if (_world.Player is not { } player) return;
            Vector3 away = new(player.GlobalPosition.X - mob.X, 0f, player.GlobalPosition.Z - mob.Z);
            // Standing inside the boss there is no direction, so it throws the way it faces.
            away = away.LengthSquared() < 0.01f ? new Vector3(MathF.Sin(mob.Yaw), 0f, MathF.Cos(mob.Yaw)) : away.Normalized();
            player.Launch(away * outward + Vector3.Up * upward);
        };
    }

    /// <summary>How far Dragon Punch knocks its target back: 3 of EverQuest's units.</summary>
    private const float PushMeters = 3f * MobClassDatabase.MetersPerUnit;

    /// <summary>Knocks a creature away from somebody, as far as there is ground and no wall.</summary>
    internal void PushBack(CombatMob mob, CombatEngine by)
    {
        if (mob.IsRemote || Content.FindNpc(mob.DefId) is not { IsAlive: true } npc || !mob.IsAlive) return;
        Vector3 at = At(npc), away = new(at.X - by.PlayerX, 0f, at.Z - by.PlayerZ);
        away = away.LengthSquared() < .01f ? new Vector3(-MathF.Sin(npc.Yaw), 0f, -MathF.Cos(npc.Yaw)) : away.Normalized();
        Vector3 next = at + away * PushMeters;
        if (!ClearPath(at, next + away * .3f)) return;
        float floor = _world.ClosestFloor(next.X, next.Z, at.Y, StepMeters, float.NaN);
        if (float.IsNaN(floor))
        {
            // The edge of a ledge holds it, unless it stands on nothing to begin with.
            if (!float.IsNaN(_world.ClosestFloor(at.X, at.Z, at.Y, StepMeters, float.NaN))) return;
            floor = at.Y;
        }
        Place(npc, next with { Y = npc.Swimming ? MathF.Max(at.Y, floor) : floor });
    }

    internal void ShowRaidShout(CombatMob mob, string text)
    {
        Say(ChatKind.Shout, $"{mob.Name} shouts, '{text}'");
    }

    /// <summary>Raid bosses are known by their type, so the spawn data needs no mark for them.</summary>
    private void PrepareRaidBoss(SpawnedNpc npc)
    {
        PrepareKnownBoss(npc);
        GrowInCopy(npc);
        // Players gather inside a private copy, so its boss notices nobody before they have crossed a line.
        if (_world.Gate is { WakeUnits: > 0 } gate && gate.Bosses.Contains(npc.Def.NpcTypeId))
            npc.Def.AggroRangeMeters = MathF.Min(npc.Def.AggroRangeMeters > .1f ? npc.Def.AggroRangeMeters : 8f, gate.WakeUnits * MobClassDatabase.MetersPerUnit);
    }

    /// <summary>Some ordinary creatures are a raid of their own in a private copy.</summary>
    private void GrowInCopy(SpawnedNpc npc)
    {
        if (npc.Def.Grown || RaidTuning.InCopy(_world.Gate?.Key, npc.Def.NpcTypeId) is not { } growth) return;
        var def = npc.Def;
        def.Grown = true;
        // A saved fight keeps its share of health.
        double share = (double)npc.CurrentHp / Math.Max(1, def.MaxHp);
        def.MaxHp = Math.Max(1, (int)(def.MaxHp * growth.Health));
        npc.CurrentHp = (int)Math.Ceiling(def.MaxHp * Math.Min(1, share));
        (def.DamageMin, def.DamageMax) = (Math.Max(1, (int)(def.DamageMin * growth.Blows)), Math.Max(1, (int)(def.DamageMax * growth.Blows)));
    }

    private static void PrepareKnownBoss(SpawnedNpc npc)
    {
        if (RaidMobs.Find(npc.Def.NpcTypeId) is not { } rules) return;
        NpcDef def = npc.Def;
        def.IsRaidBoss = true;
        if (rules.AggroMeters > 0f) def.AggroRangeMeters = rules.AggroMeters;
        if (rules.Level > 0) def.Level = rules.Level;
        // The dragons of the Arena have their own.
        int health = rules.Health;
        if (health <= 0 || def.MaxHp == health || Game.ArenaFight.Flies(def.Id)) return;
        // A saved fight keeps its share of health.
        npc.CurrentHp = (int)Math.Ceiling(npc.CurrentHp * (double)health / Math.Max(1, def.MaxHp));
        def.MaxHp = health;
    }

    /// <summary>A frightened player runs about, mostly away from whatever is near, and has no say in it.</summary>
    private void RunInFear()
    {
        PlayerController player = _world.Player!;
        bool runs = Character.IsAlive && _reviveTimer <= 0f && Character.IsFeared && !Character.IsRooted && !Character.IsStunned && !Character.IsMezzed;
        if (!runs)
        {
            player.DrivenDirection = null;
            _fearTurn = 0f;
            return;
        }
        _fearTurn -= (float)GetProcessDeltaTime();
        if (_fearTurn <= 0f)
        {
            _fearTurn = 1.5f + Random.Shared.NextSingle() * 1.5f;
            Vector3 at = player.GlobalPosition;
            CombatMob? terror = Combat.Mobs.Where(m => m.IsAlive && m.Aggroed && m.Holder == null).MinBy(m => m.DistanceTo(at.X, at.Y, at.Z));
            Vector3 away = terror == null ? Vector3.Zero : new Vector3(at.X - terror.X, 0f, at.Z - terror.Z);
            away = away.LengthSquared() < 0.01f ? Vector3.Forward.Rotated(Vector3.Up, Random.Shared.NextSingle() * MathF.Tau) : away.Normalized();
            _fearDirection = away.Rotated(Vector3.Up, (Random.Shared.NextSingle() - 0.5f) * 2f);
        }
        player.DrivenDirection = _fearDirection;
    }
}
