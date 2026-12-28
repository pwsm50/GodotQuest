using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Net;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Casting effects play on every caster for as long as the spell takes, and no longer. CAMP_CHECK_CASTFX_ONLY=1, and
/// CAMP_CHECK_ONLINE_ONLY=casts for what other people see on a server.</summary>
internal static class CastEffectChecks
{
    private static AbilityDef Long => AbilityDatabase.All.Where(a => a is { Kind: AbilityKind.Spell, TargetType: AbilityTarget.Self, Spell: not null } && a.CastTimeSeconds is >= 4f and <= 7f && a.ManaCost < 200 && a.Destination == null)
        .OrderBy(a => a.Id, StringComparer.Ordinal).First();
    private static MobSpell LongMob => MobClassDatabase.Spells.Where(s => s.IsBeneficial && s.CastSeconds is >= 4f and <= 6f).OrderBy(s => s.Id).First();

    private static bool Streams(GameplaySession game, string id) => DisplayServer.GetName() == "headless" ? game.Feedback.CastersShown.Contains(id) : game.Feedback.StreamsOf(id) > 0;

    internal static async Task<bool> WorldAsync(GameplaySession game, Func<string, double, Task> picture)
    {
        int failures = 0;
        void Check(bool ok, string text) { GD.Print($"CASTFX {(ok ? "ok  " : "FAIL")} {text}"); if (!ok) failures++; }
        async Task Frame() => await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
        // Watches from start to end: shown in every frame of the cast, and gone right after.
        async Task Watch(string id, string who, Func<bool> casting, float least, string? name = null, Func<bool>? again = null)
        {
            await Frame(); await Frame();
            int frames = 0, dark = 0;
            ulong start = Time.GetTicksMsec();
            while (casting() && Time.GetTicksMsec() - start < 20000)
            {
                frames++;
                if (!Streams(game, id)) dark++;
                if (name != null && Time.GetTicksMsec() - start > least * 1000 * .6f) { await picture(name, 0); name = null; }
                await Frame();
            }
            float took = (Time.GetTicksMsec() - start) / 1000f;
            await Frame(); await Frame();
            Check(frames > 5 && dark <= 2 && took >= least && (!Streams(game, id) || again?.Invoke() == true), $"{who}: effects through {frames - dark} of {frames} frames in {took:0.0} s, then none");
        }

        while (!game.Feedback.Loaded) await Frame();
        var spell = Long;
        game.Character.SetLevel(60);
        game.Character.SetAllAbilities(true);
        game.Character.RestoreAll();
        Check(game.Combat.TryUseAbility(spell.Id), $"the player begins {spell.Name}, {spell.CastTimeSeconds} s");
        await Watch("", "the player", () => game.Combat.IsCasting, spell.CastTimeSeconds * .8f, "castfx-player");

        game.Character.RestoreAll();
        game.Combat.DismissPet();
        ulong waits = Time.GetTicksMsec();
        while (!game.Combat.TryUseAbility(spell.Id) && Time.GetTicksMsec() - waits < 30000) await Frame();
        for (int i = 0; i < 10; i++) await Frame();
        bool began = Streams(game, "");
        Check(began, "a second cast shows them again" + (began ? "" : ": " + string.Join(" | ", game.Chat.Texts.TakeLast(3))));
        game.Combat.CancelCast();
        await Frame(); await Frame();
        Check(began && !Streams(game, ""), "an interrupted spell ends its effects at once");

        var song = AbilityDatabase.All.First(a => a is { Kind: AbilityKind.Song, CastTimeSeconds: >= 2f, TargetType: AbilityTarget.Self or AbilityTarget.Group });
        for (int i = 0; i < 300 && !game.Combat.TryUseAbility(song.Id); i++) await Frame();
        await Watch("", "a song, " + song.Name, () => game.Combat.IsCasting, song.CastTimeSeconds * .8f);
        game.Combat.StopSong();

        var npc = game.Content.Npcs.Where(n => n.IsAlive && game.MobOf(n) is { Casting: null, Aggroed: false }).MinBy(n => n.WorldPosition.DistanceSquared(game))!;
        var mob = game.MobOf(npc)!;
        Check(game.Combat.MobBeginCast(mob, LongMob, mob), $"{npc.Name} begins {LongMob.Name}, {LongMob.CastSeconds} s");
        // Nobody ends this one, as when the news of its end is lost.
        await Watch(npc.Id, "a creature", () => mob.Casting != null && game.Feedback.CastersShown.Contains(npc.Id) && (mob.CastRemaining -= (float)game.GetProcessDeltaTime()) > 0f, LongMob.CastSeconds * .4f);
        game.Combat.InterruptMobCast(mob);

        game.ChatInput("/bot 1 cleric");
        await Frame();
        var (actor, state) = game.TestPlayers.Single();
        var bot = game.EngineOf(state)!;
        state.SetLevel(60);
        state.SetAllAbilities(true);
        state.RestoreAll();
        bot.CancelCast();
        for (int i = 0; i < 600 && bot.ActiveCast?.Id != spell.Id; i++) { bot.TryUseAbility(spell.Id); await Frame(); }
        await Watch(actor.Id, "a test player", () => bot.ActiveCast?.Id == spell.Id, spell.CastTimeSeconds * .8f, "castfx-bot", again: () => bot.IsCasting); // It may go on with a spell of its own choice.
        await LandingChecks.Friend(game, actor, bot, Check, Frame);
        game.ChatInput("/bot clear");

        var pet = PetChecks.Pet(game.Combat, "SumEarthR9");
        for (int i = 0; i < 120 && game.BodyOf(pet) == null; i++) await Frame();
        string body = game.BodyOf(pet)!.Id;
        float left = LongMob.CastSeconds;
        pet.Casting = LongMob;
        pet.CastLeft = left;
        await Watch(body, "the player's pet", () =>
        {
            if ((left -= (float)game.GetProcessDeltaTime()) > 0f) return true;
            pet.Casting = null;
            return false;
        }, LongMob.CastSeconds * .8f);
        game.Combat.DismissPet();
        await Reach(game, Check, Frame, picture);
        GD.Print($"CASTFX {failures} failures");
        return failures == 0;
    }

    private static AbilityDef Around(AbilityKind kind, float cast) => AbilityDatabase.All.Where(a => a.Kind == kind && a is { TargetType: AbilityTarget.PBAE, Spell: not null } && a.CastTimeSeconds <= cast && a.Level <= 60)
        .OrderByDescending(a => a.Spell!.AreaMeters).ThenBy(a => a.Id, StringComparer.Ordinal).First();

    /// <summary>Whatever strikes around its caster shows how far it reaches, once for each time it does.</summary>
    private static async Task Reach(GameplaySession game, Action<bool, string> Check, Func<Task> Frame, Func<string, double, Task> picture)
    {
        var pulses = game.Feedback.Pulses;
        async Task Calm() { while (pulses.Running.Any()) await Frame(); }
        async Task<bool> Until(Func<bool> done, double seconds)
        {
            for (ulong start = Time.GetTicksMsec(); !done() && Time.GetTicksMsec() - start < seconds * 1000;) await Frame();
            return done();
        }
        await Calm();
        var player = game.Combat;
        var spell = Around(AbilityKind.Spell, 6f);
        game.Character.RestoreAll();
        await Until(() => player.TryUseAbility(spell.Id), 15);
        int before = pulses.Started;
        await Until(() => pulses.Started > before, spell.CastTimeSeconds + 3);
        var own = pulses.Running.FirstOrDefault(p => p.Caster == "" && p.Spell == spell.Id);
        Check(pulses.Started == before + 1 && MathF.Abs(own.Meters - spell.Spell!.AreaMeters) < .01f && !own.Quiet && own.At.DistanceTo(new Vector3(player.PlayerX, player.PlayerY, player.PlayerZ)) < 1f,
            $"{spell.Name} shows its reach of {spell.Spell!.AreaMeters:0.0} m around the player when it lands, {pulses.GroundMs:0.00} ms to find the ground");
        Check(pulses.GroundForTest.Select((g, i) => MathF.Abs(g.Length() - own.Meters * (i % 8 + 1) / 8f)).Max() < .05f, "its rings are as far away in a straight line as the spell reaches, on any slope");
        for (int i = 1; i <= 5; i++)
        {
            await Until(() => pulses.AgeForTest >= i * .17f, 3);
            await picture("reach-" + i, 0);
        }
        await Calm();
        Check(pulses.Started == before + 1, "it is gone after that, and came once");

        // A song shows it again and again, but faintly.
        var song = Around(AbilityKind.Song, 9f);
        before = pulses.Started;
        await Until(() => player.TryUseAbility(song.Id), 15);
        bool loud = await Until(() => pulses.Running.Any(p => p.Spell == song.Id && !p.Quiet), 8), quiet = await Until(() => pulses.Running.Any(p => p.Spell == song.Id && p.Quiet), 12);
        await picture("reach-song", .3);
        Check(loud && quiet, $"{song.Name} shows it when it begins, and faintly while it goes on");
        player.StopSong();
        await Calm();

        var plain = AbilityDatabase.All.First(a => a is { Kind: AbilityKind.Spell, TargetType: AbilityTarget.Self, Spell: not null, Destination: null, IsPetSummon: false } && a.CastTimeSeconds is > 0f and < 3f);
        before = pulses.Started;
        await Until(() => player.TryUseAbility(plain.Id), 15);
        await Until(() => !player.IsCasting, 6);
        Check(pulses.Started == before, $"{plain.Name}, which does not strike around, shows none");

        var npc = game.Content.Npcs.Where(n => n.IsAlive && game.MobOf(n) is { Casting: null, Aggroed: false }).MinBy(n => n.WorldPosition.DistanceSquared(game))!;
        var blast = MobClassDatabase.Spells.Where(s => s is { IsAroundCaster: true, IsBeneficial: false, DurationFormula: 0 } && s.AreaMeters is > 8f and < 20f).OrderBy(s => s.Id).First();
        player.MobCastNow(game.MobOf(npc)!, blast);
        Check(pulses.Running.Any(p => p.Caster == npc.Id && MathF.Abs(p.Meters - blast.AreaMeters) < .01f) || npc.WorldPosition.DistanceSquared(game) > 10000f, $"a creature's {blast.Name} shows {blast.AreaMeters:0.0} m around it");
        game.Character.RestoreAll();

        game.ChatInput("/bot 1 wizard");
        await Until(() => game.TestPlayers.Any(), 3);
        var (actor, state) = game.TestPlayers.Single();
        var bot = game.EngineOf(state)!;
        state.SetLevel(60);
        state.SetAllAbilities(true);
        state.RestoreAll();
        bot.CancelCast();
        for (int i = 0; i < 900 && !pulses.Running.Any(p => p.Caster == actor.Id); i++) { bot.TryUseAbility(spell.Id); await Frame(); }
        Check(pulses.Running.Any(p => p.Caster == actor.Id && p.Spell == spell.Id), "a test player's spell shows it around them");
        game.ChatInput("/bot clear");
        await Calm();

        for (int i = 0; i < 40; i++) pulses.Show("somebody" + i, "x", Colors.White, own.At, 10f, false);
        int crowd = pulses.Running.Count();
        pulses.Show("", "y", Colors.White, own.At, 10f, false);
        Check(crowd <= 12 && pulses.Running.Any(p => p.Caster == ""), $"of 40 at once {crowd} show, and the player's always does");
        await Calm();
    }

    private static float DistanceSquared(this System.Numerics.Vector3 at, GameplaySession game) => System.Numerics.Vector3.DistanceSquared(at, new(game.Combat.PlayerX, game.Combat.PlayerY, game.Combat.PlayerZ));

    /// <summary>What two games on a server show each other.</summary>
    internal static async Task Online(CampCheckApp app, OnlineClient friend, Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until, Func<double, Task> Wait, Func<string, double, Task> Picture)
    {
        var game = app.World!.Gameplay!;
        var here = app.World.Player!.GlobalPosition + new Vector3(2, 0, 0);
        void Move(string casting) => friend.Move(new((uint)Time.GetTicksMsec(), here.X, here.Y, here.Z, 0, (byte)(casting == "" ? AvatarAnimState.Idle : AvatarAnimState.Cast), 80, Spell: casting));
        // Shown all the time, not just at some moment.
        async Task<(int Shown, int Of)> Look(string id, double seconds, Action? each = null)
        {
            int shown = 0, of = 0;
            for (int i = 0; i < seconds * 10; i++) { each?.Invoke(); await Wait(.1); of++; if (Streams(game, id)) shown++; }
            return (shown, of);
        }
        await Until(() => game.Feedback.Loaded, "the effects", 20);

        // The friend casts.
        var spell = Long;
        Move("");
        await Wait(.5);
        string peer = game.OtherPlayers.Single().Id;
        Check(!Streams(game, peer), "a friend who does nothing has no casting effects");
        Move(spell.Id);
        await Until(() => Streams(game, peer), "the friend's casting effects", 3);
        var seen = await Look(peer, 4, () => Move(spell.Id));
        await Picture("casts-friend", 0);
        Check(seen.Shown == seen.Of, $"the friend's effects play the whole time, {seen.Shown} of {seen.Of} looks");
        Move("");
        await Until(() => !Streams(game, peer), "the end of the friend's effects", 2);
        Move("no_such_spell");
        await Wait(.6);
        Check(!Streams(game, peer), "they end with the spell, and an unknown spell shows nothing");
        Move("mob:" + LongMob.Id);
        await Until(() => Streams(game, peer), "the effects of an item's spell", 3);
        Move("");

        // The friend's spell strikes around them.
        var pulses = game.Feedback.Pulses;
        var around = Around(AbilityKind.Spell, 6f);
        void Strikes(string id, float meters) => friend.Tell(Msg.Reach, w => { w.Write(id); w.Write(meters); w.Write(false); });
        Strikes(around.Id, around.Spell!.AreaMeters);
        await Until(() => pulses.Running.Any(p => p.Caster == peer && p.Spell == around.Id && MathF.Abs(p.Meters - around.Spell.AreaMeters) < .01f), "the reach of the friend's spell", 3);
        Check(pulses.Running.First(p => p.Caster == peer).At.DistanceTo(here) < 2f, "it is around the friend");
        await Picture("casts-reach", 0);
        await Until(() => !pulses.Running.Any(), "its end", 5);
        Strikes("no_such_spell", 5f);
        Strikes(around.Id, 5000f);
        await Until(() => pulses.Running.Any(), "an absurd reach", 3);
        Check(pulses.Running.Single().Meters <= Wire.MaxReach, "an unknown spell shows nothing, and an absurd reach is cut");

        // The friend's pet casts.
        friend.Tell(Msg.Pet, w => { w.Write((byte)0); new PetLook("Skeleton", "ske", 0, 12, 70, 5, false, 0).Write(w); });
        await Until(() => game.OtherPets.Any(), "the friend's pet", 5);
        string pet = game.OtherPets.Single().Id;
        void Goes(string casting) => friend.Tell(Msg.PetMoves, w => PetMove.WriteAll(w, (uint)Time.GetTicksMsec(), [new(0, here.X, here.Y, here.Z + 2, 0, false, 0, casting)]), steady: false);
        Goes("mob:" + LongMob.Id);
        await Until(() => Streams(game, pet), "the pet's casting effects", 3);
        Goes("");
        await Until(() => !Streams(game, pet), "the end of the pet's effects", 3);
        Check(true, "a friend's pet shows its spells too");
        friend.Tell(Msg.Pet, w => { w.Write((byte)0); PetLook.None.Write(w); });

        // The player casts, and the friend hears of it for as long as it takes.
        var told = new List<(double At, string Spell)>();
        void Note(ushort _, PlayerMove move) => told.Add((Time.GetTicksMsec() / 1000.0, move.Spell));
        friend.Moved += Note;
        game.Character.SetAllAbilities(true);
        game.Character.RestoreAll();
        for (int i = 0; i < 20 && !game.Combat.IsCasting; i++) { game.Combat.TryUseAbility(spell.Id); await Wait(.2); }
        await Until(() => !game.Combat.IsCasting, "the end of the player's spell", 15);
        await Until(() => told.Count > 0 && told[^1].Spell == "", "word of that", 3);
        friend.Moved -= Note;
        game.Character.SetAllAbilities(false);
        var during = told.Where(t => t.Spell == spell.Id).ToList();
        Check(during.Count > 2 && during[^1].At - during[0].At > spell.CastTimeSeconds * .6, $"the friend hears of the player's spell {during.Count} times, over {(during.Count > 0 ? during[^1].At - during[0].At : 0):0.0} of {spell.CastTimeSeconds} s, and of its end");

        // The friend hears of the player's spell that strikes around them.
        var reached = new List<(string Spell, float Meters)>();
        void Hears(ushort _, string id, float meters, bool __) => reached.Add((id, meters));
        friend.Reached += Hears;
        game.Character.SetAllAbilities(true);
        game.Character.RestoreAll();
        for (int i = 0; i < 40 && !game.Combat.IsCasting; i++) { game.Combat.TryUseAbility(around.Id); await Wait(.2); }
        await Until(() => reached.Count > 0, "word of the player's reach", 12);
        friend.Reached -= Hears;
        game.Character.SetAllAbilities(false);
        Check(reached is [var heard] && heard.Spell == around.Id && MathF.Abs(heard.Meters - around.Spell.AreaMeters) < .01f, $"the friend hears once that {around.Name} reaches {around.Spell.AreaMeters:0.0} m");

        // A creature that the friend fights casts. Their game says when it begins and ends.
        var npc = game.Content.Npcs.Where(n => n.IsAlive && n.Number != 0 && n.Def.IsAttackable && game.MobOf(n) is { AttacksOnSight: false, Aggroed: false }).MinBy(n => n.WorldPosition.DistanceSquared(game))!;
        here = new Vector3(npc.WorldX + 2, npc.WorldY, npc.WorldZ);
        app.World.Player.TeleportTo(here + new Vector3(2, .2f, 0));
        Move("");
        await Wait(.5);
        void Phase(CastPhase phase) => friend.Tell(Msg.CastPhase, w => { w.Write(npc.Number); w.Write(LongMob.Id); w.Write((byte)phase); w.Write(false); });
        friend.Tell(Msg.Anger, w => { w.Write(npc.Number); w.Write(500f); w.Write(false); });
        await Until(() => game.MobOf(npc) is { Aggroed: true, Holder: not null }, "its anger at the friend", 5);
        Phase(CastPhase.Begun);
        await Until(() => Streams(game, npc.Id), "the creature's casting effects", 3);
        seen = await Look(npc.Id, LongMob.CastSeconds - 1, () => { here = new Vector3(npc.WorldX + 2, npc.WorldY, npc.WorldZ); Move(""); });
        Phase(CastPhase.Broken);
        await Until(() => !Streams(game, npc.Id), "the end of its effects", 2);
        var blast = MobClassDatabase.Spells.Where(s => s is { IsAroundCaster: true, IsBeneficial: false } && s.AreaMeters is > 8f and < 20f).OrderBy(s => s.Id).First();
        friend.Tell(Msg.CastPhase, w => { w.Write(npc.Number); w.Write(blast.Id); w.Write((byte)CastPhase.Done); w.Write(false); });
        await Until(() => pulses.Running.Any(p => p.Caster == npc.Id), "the reach of the creature's blast at the friend", 3);
        Check(seen.Shown == seen.Of, $"a creature that fights somebody else shows its spell the whole time, {seen.Shown} of {seen.Of} looks, and stops when interrupted");
        friend.Tell(Msg.Forget, w => { w.Write(npc.Number); w.Write(false); });
        await LandingChecks.Online(app, friend, npc, id => Streams(game, id), Check, Until, Wait);
    }
}
