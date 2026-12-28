using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Net;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Where spells take hold, on this screen and on those of others. Runs with <see cref="CastEffectChecks"/>.</summary>
internal static class LandingChecks
{
    private static AbilityDef First(Func<AbilityDef, bool> fits) => AbilityDatabase.All.Where(a => a is { Kind: AbilityKind.Spell, Spell: not null } && a.CastTimeSeconds is > 0f and < 4f && a.RecastSeconds < 5f && fits(a))
        .OrderBy(a => a.Level).ThenBy(a => a.Id, StringComparer.Ordinal).First();
    private static AbilityDef Heal => First(a => a is { TargetType: AbilityTarget.SingleAlly, HealMax: > 0 });

    /// <summary>Healing somebody shows on them, and not on the healer.</summary>
    internal static async Task Friend(GameplaySession game, SpawnedNpc actor, CombatEngine bot, Action<bool, string> Check, Func<Task> Frame)
    {
        var lands = new List<(string On, string Spell)>();
        game.Feedback.LandedForTest = (on, what) => lands.Add((on, what));
        var heal = Heal;
        ulong tries = Time.GetTicksMsec();
        while (!game.Combat.TryCast(heal.Id, bot) && Time.GetTicksMsec() - tries < 15000) await Frame();
        while (game.Combat.IsCasting) await Frame();
        await Frame();
        game.Feedback.LandedForTest = null;
        var healed = lands.Where(l => l.Spell == heal.Id).ToList();
        Check(healed.Count > 0 && healed.All(l => l.On == actor.Id), $"{heal.Name} on a test player shows on them alone: {string.Join(", ", healed)}");
    }

    /// <summary>A creature that the server itself plays tells everyone where its spell lands.</summary>
    internal static async Task<bool> ServedAsync(Node host, CmdLineOptions opts, string cache, string assets, string zone)
    {
        var folder = Directory.CreateTempSubdirectory("eq-landing-");
        try
        {
            var told = new List<(string Spell, ushort Number)>();
            var shared = await SharedZone.OpenAsync(host, opts, cache, assets, zone, folder.FullName, (_, data, _) =>
            {
                using var r = Wire.Open(data);
                if ((Msg)r.ReadByte() == Msg.Landed && r.ReadUInt16() == 0) { string what = r.ReadShort(); if ((LandsOn)r.ReadByte() == LandsOn.Creature) told.Add((what, r.ReadUInt16())); }
            });
            await host.ToSignal(host.GetTree(), SceneTree.SignalName.PhysicsFrame);
            shared.Join(1, new PlayerLook("Watcher", (byte)RaceId.Human, (byte)ClassId.Warrior, (byte)GenderId.Male, 0, 60), new PlayerMove(0, 0, 3000, 0, 0, 0, 100));
            shared.Tick(.2f);
            var game = shared.Game;
            var npc = game.Content.Npcs.First(n => n.IsAlive && n.Number != 0 && game.MobOf(n) != null);
            var mending = MobClassDatabase.Spells.Where(s => s.IsBeneficial && s.CastSeconds > 1f && s.Effects.Any(e => e.Kind == 0)).OrderBy(s => s.Id).First();
            game.Combat.MobCastNow(game.MobOf(npc)!, mending, game.MobOf(npc));
            bool ok = told.Contains((mending.Look.Id, npc.Number));
            GD.Print($"CASTFX {(ok ? "ok  " : "FAIL")} a server tells where the {mending.Name} of {npc.Name} lands");
            shared.Drop();
            return ok;
        }
        finally { folder.Delete(true); }
    }

    internal static async Task Online(CampCheckApp app, OnlineClient friend, SpawnedNpc npc, Func<string, bool> streams, Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until, Func<double, Task> Wait)
    {
        var game = app.World!.Gameplay!;
        var player = app.World.Player!;
        ushort me = app.Online!.Id;
        string peer = game.OtherPlayers.Single().Id;
        var lands = new List<(string On, string Spell)>();
        game.Feedback.LandedForTest = (on, what) => lands.Add((on, what));

        // What others do.
        var ward = First(a => a.TargetType == AbilityTarget.Self && a.Destination == null && !a.IsPetSummon);
        void Lands(string what, byte on, ushort number) => friend.Tell(Msg.Landed, w => { w.Write(what); w.Write(on); w.Write(number); });
        async Task<bool> Shows(LandsOn on, ushort number, string? where)
        {
            lands.Clear();
            Lands(ward.Id, (byte)on, number);
            await Wait(.4);
            var seen = lands.Where(l => l.Spell == ward.Id).ToList();
            return where == null ? seen.Count == 0 : seen.Count == 1 && seen[0].On == where;
        }
        Check(await Shows(LandsOn.Creature, npc.Number, npc.Id), "a friend's spell lands on the creature it hits");
        Check(await Shows(LandsOn.Caster, 0, peer), "or on the friend");
        Check(await Shows(LandsOn.Foe, me, ""), "or on the player, as in a duel");
        Check(await Shows(LandsOn.Friend, me, null), "help for the player is left to the help itself, so it shows once");
        lands.Clear();
        Lands("no_such_spell", 0, 0);
        Lands(ward.Id, 77, 0);
        Lands(ward.Id, (byte)LandsOn.Creature, 65000);
        Lands(ward.Id, (byte)LandsOn.Foe, 65000);
        await Wait(.4);
        Check(lands.All(l => l.Spell != ward.Id && l.Spell != "no_such_spell"), "nonsense shows nothing");

        // A creature that the friend holds by a charm.
        void Charm(PetLook look) => friend.Tell(Msg.Pet, w => { w.Write((byte)0); look.Write(w); });
        void Casts(string what) => friend.Tell(Msg.PetMoves, w => PetMove.WriteAll(w, (uint)Time.GetTicksMsec(), [new(0, npc.WorldX, npc.WorldY, npc.WorldZ, 0, false, 0, what)]), steady: false);
        await Until(() => !streams(npc.Id), "a creature at rest", 10);
        Charm(new PetLook(npc.Name, "", 0, 10, 100, 0f, false, npc.Number));
        await Wait(.2);
        Casts(ward.Id);
        await Until(() => streams(npc.Id), "the charmed creature's casting effects", 3);
        Casts("");
        await Until(() => !streams(npc.Id), "their end", 3);
        Casts(ward.Id);
        await Until(() => streams(npc.Id), "them again", 3);
        Charm(PetLook.None);
        await Until(() => !streams(npc.Id), "their end with the charm", 3);
        Check(!game.OtherPets.Any(), "a creature that a friend has charmed shows its spells, until the charm ends");

        // What the player does.
        var told = new List<(ushort By, string Spell, LandsOn On, ushort Number)>();
        void Hears(ushort by, string what, LandsOn on, ushort number) => told.Add((by, what, on, number));
        friend.Landed += Hears;
        game.Character.SetLevel(60);
        game.Character.SetAllAbilities(true);
        async Task<bool> Cast(AbilityDef what, LandsOn on, ushort number)
        {
            told.Clear();
            lands.Clear();
            for (int i = 0; i < 60 && !told.Any(t => t.Spell == what.Id); i++)
            {
                game.Character.RestoreAll();
                if (!game.Combat.IsCasting) game.Combat.TryUseAbility(what.Id);
                await Wait(.2);
            }
            var mine = told.Where(t => t.By == me && t.Spell == what.Id).ToList();
            return mine.Count > 0 && mine.All(t => t.On == on && t.Number == number);
        }
        game.SelectTarget(null);
        Check(await Cast(ward, LandsOn.Caster, 0), $"the friend hears where the player's {ward.Name} lands: {string.Join(", ", told)}");
        var here = player.GlobalPosition;
        friend.Move(new PlayerMove((uint)Time.GetTicksMsec(), here.X + 2, here.Y, here.Z, 0, (byte)AvatarAnimState.Idle, 80));
        await Wait(.5);
        game.SelectTarget(game.OtherPlayers.Single());
        var heal = Heal;
        Check(await Cast(heal, LandsOn.Friend, friend.Id), $"and that {heal.Name} is for them: {string.Join(", ", told)}");
        var healed = lands.Where(l => l.Spell == heal.Id).ToList();
        Check(healed.Count > 0 && healed.All(l => l.On == peer), "the player sees it on the friend alone: " + string.Join(", ", healed));
        player.TeleportTo(new Vector3(npc.WorldX + 3, npc.WorldY + .2f, npc.WorldZ));
        await Wait(.3);
        game.SelectTarget(npc);
        var bolt = First(a => a is { TargetType: AbilityTarget.SingleEnemy, DamageMax: > 0 } && CombatEngine.Suits(a, game.MobOf(npc)!));
        Check(await Cast(bolt, LandsOn.Creature, npc.Number), $"and what {bolt.Name} hits: {string.Join(", ", told)} {string.Join(" | ", game.Chat.Texts.TakeLast(2))}");

        // A test player is somebody of their own to others.
        game.ChatInput("/bot 1 cleric");
        await Until(() => game.TestPlayers.Any(), "a test player", 5);
        var bot = game.EngineOf(game.TestPlayers.Single().State)!;
        bot.Player.SetLevel(60);
        bot.Player.SetAllAbilities(true);
        bot.Player.RestoreAll();
        told.Clear();
        await Until(() => { bot.TryUseAbility(ward.Id); return told.Any(t => t.By != me && t.By != 0 && t.Spell == ward.Id && t.On == LandsOn.Caster); }, "word of the test player's spell", 20);
        Check(true, "a test player's spells are told too");
        game.ChatInput("/bot clear");
        friend.Landed -= Hears;
        game.Feedback.LandedForTest = null;
        game.Character.SetAllAbilities(false);
    }
}
