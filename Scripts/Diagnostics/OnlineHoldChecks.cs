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

        // Dragon Punch, struck by the friend, who stands where the player does.
        var stood = At(npc);
        walk(stood + new Vector3(-2, 0, 0));
        await Task.Delay(400);
        stood = At(npc);
        for (int i = 0; i < 5; i++) Ask(Msg.Push, _ => { });
        await Until(() => At(npc).DistanceTo(stood) > .5f, "the push", 5);
        Check(At(npc).X > stood.X, $"a friend's Dragon Punch knocks it back {At(npc).DistanceTo(stood):0.0} m");

        // A warrior shields the other.
        ushort me = app.Online!.Id;
        var covers = new List<(AidKind Kind, int Share)>();
        friend.Partied += (kind, r) =>
        {
            if (kind != Msg.Aid) return;
            r.ReadUInt16(); r.ReadUInt16();
            var what = (AidKind)r.ReadByte();
            int share = 0;
            if (what == AidKind.ShieldBlow) { r.ReadUInt16(); r.ReadString(); r.ReadInt32(); share = r.ReadInt32(); }
            covers.Add((what, share));
        };
        void Cover(AidKind kind, Action<BinaryWriter>? body = null) => friend.Tell(Msg.Aid, w => { w.Write(me); w.Write((byte)kind); body?.Invoke(w); });
        walk(player.GlobalPosition + new Vector3(0, 0, 1.5f));
        await Task.Delay(500);
        Cover(AidKind.Shield);
        await Until(() => game.Combat.ShieldedBy != null, "the friend in front", 5);
        int was = game.Character.Hp;
        game.Combat.StruckBy(mob, 100, melee: true, jolts: false);
        await Until(() => covers.Any(c => c is { Kind: AidKind.ShieldBlow, Share: 50 }), "the friend's share of the blow", 5);
        Check(true, "a friend who shields the player hears of their half of the blow");
        Cover(AidKind.Unshield);
        await Until(() => game.Combat.ShieldedBy == null, "the end of it", 5);
        game.Character.RestoreAll();
        game.SelectTarget(game.OtherPlayers.Single());
        // Where a stand-in zone has no floor the player sinks, so the friend keeps up.
        await Until(() => { walk(player.GlobalPosition); return player.GlobalPosition.DistanceTo(At(game.OtherPlayers.Single())) < 3f; }, "the friend at the player's side", 5);
        game.ChatInput("/shield");
        Check(game.Combat.Shields != null, "/shield protects the targeted player: " + game.Chat.Texts.LastOrDefault());
        await Until(() => covers.Any(c => c.Kind == AidKind.Shield), "/shield to reach the friend", 5);
        game.Character.DebugUnkillable = false;
        game.Character.SetHp(1000);
        int share = 0;
        void Watch(CombatMob by, int amount) { if (by.Name == "a far foe") share = amount; }
        game.Combat.DamageReceived += Watch;
        Cover(AidKind.ShieldBlow, w => { w.Write((ushort)0); w.Write("a far foe"); w.Write(20); w.Write(40); });
        await Until(() => share > 0, "the blow that was meant for the friend", 5);
        game.Combat.DamageReceived -= Watch;
        Check(share is >= 40 and <= 60, $"the player takes {share} of a blow whose other half, 40, hit the friend");
        Cover(AidKind.ShieldRefused);
        await Until(() => game.Combat.Shields == null, "the friend's refusal", 5);
        Check(game.Combat.GetCooldownRemaining("shielding") == 0, "a friend who cannot be shielded leaves the skill ready");
        game.Character.DebugUnkillable = true;
        game.Character.RestoreAll();
        player.TeleportTo(At(npc) + new Vector3(-2.5f, .1f, 0));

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
