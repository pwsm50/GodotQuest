using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Net;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Sleep, roots and walls with creatures of a server. CAMP_CHECK_ONLINE_ONLY=holds runs only this.</summary>
internal static class OnlineHoldChecks
{
    internal static async Task Run(CampCheckApp app, OnlineClient friend, Action<Vector3> walk, Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until)
    {
        var game = app.World!.Gameplay!;
        await Until(() => game.HasCreatures, "the server's creatures", 30);
        var player = app.World.Player!;
        game.Character.SetLevel(50);
        game.Character.RestoreAll();
        game.Character.DebugUnkillable = true;
        static Vector3 At(SpawnedNpc npc) => new(npc.WorldX, npc.WorldY, npc.WorldZ);
        var npc = game.Content.Npcs.Where(n => n.IsRemote && n.IsAlive && n.Def.Kind == NpcKind.Mob && n.Route == null && game.MobOf(n) is { MaxHp: > 100, Owner: null, Raid: null, Aggroed: false, IsAttackable: true })
            .MaxBy(n => game.MobOf(n)!.MaxHp)!;
        var mob = game.MobOf(npc)!;
        void Ask(Msg kind, Action<BinaryWriter> body) => friend.Tell(kind, w => { w.Write(npc.Number); body(w); });
        void Hit(bool melee, bool jolts) => Ask(Msg.Hit, w => { w.Write(1); w.Write(melee); w.Write(false); w.Write(jolts); });
        void Enchant(ActiveEffect effect) => Ask(Msg.Enchant, w => { w.Write(false); SharedZone.WriteEffect(w, effect); });
        ActiveEffect sleep = new() { Id = "test_sleep", Name = "Sleep", IsMez = true, IsDebuff = true, DurationSeconds = 600, RemainingSeconds = 600 };
        ActiveEffect Root(int level) => new() { Id = "test_root", Name = "Root", IsRoot = true, RootLevel = level, IsDebuff = true, DurationSeconds = 600, RemainingSeconds = 600 };

        walk(At(npc) + new Vector3(20, 0, 0));
        player.TeleportTo(At(npc) + new Vector3(-2.5f, .1f, 0));
        await Until(() => !mob.Aggroed, "peace", 20);

        Enchant(sleep);
        await Until(() => mob.IsMezzed, "its sleep", 5);
        Hit(true, false);
        await Until(() => !mob.IsMezzed, "it to wake", 5);
        Check(true, $"the friend's blow wakes {npc.Name} for both");
        Enchant(sleep);
        await Until(() => mob.IsMezzed, "its sleep", 5);
        game.Combat.DamageMob(mob, 1, "melee", melee: true);
        Check(!mob.IsMezzed, "the player's own blow wakes it at once");

        // The friend is hated far more, but stands further off.
        Ask(Msg.Anger, w => { w.Write(100_000f); w.Write(false); });
        await Until(() => mob.Aggroed && mob.Holder != null, "the creature to turn to the friend", 5);

        // The creature is after the friend, but its blast does not stop there.
        MobSpell blast = MobClassDatabase.Spells.First(x => x is { IsAroundCaster: true, IsDirectDamage: true, AreaMeters: > 8 and < 60, IgnoresWalls: false } && !x.Has(22, 31));
        int struck = 0;
        game.Combat.DamageReceived += (by, _) => { if (by == mob) struck++; };
        void Blast(Vector3 at) => Ask(Msg.CastPhase, w => { w.Write(blast.Id); w.Write((byte)CastPhase.Done); AreaCast.Write(w, new(at.X, at.Y, at.Z, -1000)); });
        var spot = player.GlobalPosition;
        Blast(spot + new Vector3(blast.AreaMeters + 30, 0, 0));
        Blast(spot);
        await Until(() => struck > 0, "the blast", 5);
        Check(struck == 1, $"{blast.Name} aimed at the friend also hits the player who stands in it, and not the one that falls elsewhere");
        bool told = false;
        friend.Shared += (kind, r) =>
        {
            if (kind != Msg.Cast) return;
            var (number, spell, phase) = (r.ReadUInt16(), r.ReadInt32(), (CastPhase)r.ReadByte());
            told |= number == npc.Number && spell == blast.Id && phase == CastPhase.Done && AreaCast.Read(r) is { ResistAdjust: -1000 };
        };

        player.TeleportTo(At(npc) + new Vector3(-2.5f, .1f, 0));
        Enchant(Root(200));
        await Until(() => mob.IsRooted && mob.Aggroed && mob.Holder == null, "the rooted creature to turn to the player beside it", 10);
        Check(true, "a rooted creature turns from the friend to the player, who stands closer");
        game.Combat.MobCastNow(mob, blast, resistAdjust: -1000);
        await Until(() => told, "word of the blast to reach the friend", 5);
        Check(true, "a blast at the player is told to the friend with its place");
        for (int i = 0; i < 10; i++) Hit(true, false);
        await Until(() => mob.Hp <= mob.MaxHp - 10, "ten blows", 5);
        Check(mob.IsRooted, "blows do not free it");
        int casts = 0;
        await Until(() => { if (casts < 200) { casts++; Hit(false, true); } return !mob.IsRooted; }, "the roots to break", 15);
        Check(true, $"spells that hurt do, here within {casts}");

        // A wall between the two.
        string said = "";
        game.Combat.Message += text => said = text;
        game.Character.SetAllAbilities(true);
        var here = At(npc);
        player.TeleportTo(here + new Vector3(-6, .1f, 0));
        await Until(() => player.GlobalPosition.DistanceTo(here + new Vector3(-6, .1f, 0)) < 2, "the player's new place", 5);
        bool open = game.Combat.Sees(mob);
        var wall = new StaticBody3D { CollisionLayer = 1, Position = here + new Vector3(-3, 0, 0) };
        wall.AddChild(new CollisionShape3D { Shape = new BoxShape3D { Size = new Vector3(.5f, 40, 40) } });
        app.World.WorldRoot.AddChild(wall);
        await Until(() => !game.Combat.Sees(mob), "the wall", 3);
        bool cast = game.Combat.TryUseAbility("wizard_shock_of_frost", mob);
        Check(open && !cast && said == "You cannot see your target.", "no spell goes through a wall of the world");
        wall.QueueFree();
        game.Character.SetAllAbilities(false);

        Ask(Msg.Forget, w => w.Write(false));
        game.Combat.Forget(mob);
        game.Character.DebugUnkillable = false;
    }
}
