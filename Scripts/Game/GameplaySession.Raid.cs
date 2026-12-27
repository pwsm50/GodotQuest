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
        Combat.PlayerThrown += (mob, outward, upward) =>
        {
            if (_world.Player is not { } player) return;
            Vector3 away = new(player.GlobalPosition.X - mob.X, 0f, player.GlobalPosition.Z - mob.Z);
            // Standing inside the boss there is no direction, so it throws the way it faces.
            away = away.LengthSquared() < 0.01f ? new Vector3(MathF.Sin(mob.Yaw), 0f, MathF.Cos(mob.Yaw)) : away.Normalized();
            player.Launch(away * outward + Vector3.Up * upward);
        };
    }

    private void ShowRaidShout(CombatMob mob, string text)
    {
        Say(ChatKind.Shout, $"{mob.Name} shouts, '{text}'");
        ShowMessage($"{mob.Name} shouts, '{text}'", 5.0);
    }

    /// <summary>Raid bosses are known by their type, so the spawn data needs no mark for them.</summary>
    private static void PrepareRaidBoss(SpawnedNpc npc)
    {
        if (RaidMobs.Find(npc.Def.NpcTypeId) is not { } rules) return;
        NpcDef def = npc.Def;
        def.IsRaidBoss = true;
        if (rules.AggroMeters > 0f) def.AggroRangeMeters = rules.AggroMeters;
        if (rules.Level > 0) def.Level = rules.Level;
        if (rules.Hp <= 0 || def.MaxHp == rules.Hp) return;
        // A saved fight keeps its share of health.
        npc.CurrentHp = (int)Math.Ceiling(npc.CurrentHp * (double)rules.Hp / Math.Max(1, def.MaxHp));
        def.MaxHp = rules.Hp;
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
