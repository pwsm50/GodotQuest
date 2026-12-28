using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Player;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Bridles, steeds and the ride. CAMP_CHECK_MOUNTS_ONLY=1 needs no EverQuest files for the rules. A zone code rides there,
/// and with a window it saves pictures of every coat and every race in the saddle.
/// </summary>
internal static class MountChecks
{
    private static int _failures;

    private static void Check(bool ok, string text)
    {
        GD.Print($"MOUNTS {(ok ? "ok  " : "FAIL")} {text}");
        if (!ok) _failures++;
    }

    private static CharacterState Rider(ClassId cls, RaceId race = RaceId.Human)
    {
        var draft = new CharacterDraft { Name = "Rider", Race = race, Class = cls, Deity = CharacterCreationRules.GetAvailableDeities(race, cls)[0] };
        draft.SetBonus(StatId.Stamina, CharacterCreationRules.BonusAttributePoints);
        var state = new CharacterState(draft);
        state.SetLevel(60);
        SkillDatabase.SetAllSkillsToCap(state);
        state.RestoreAll();
        return state;
    }

    private static bool Click(CombatEngine engine, ItemDef bridle)
    {
        bool started = engine.TryUseItem(new ItemUse(bridle, false, () => -1, () => { }));
        for (int i = 0; i < 100 && engine.IsCasting; i++) engine.Tick(.1f);
        return started;
    }

    internal static bool RunRules()
    {
        _failures = 0;
        var bridles = ItemDatabase.All.Where(i => i.Click is { } click && Mounts.Get(click.SpellId) != null).ToList();
        Check(bridles.Count >= 20, $"{bridles.Count} items call a mount");
        var rider = Rider(ClassId.Wizard);
        var engine = new CombatEngine(rider);
        var said = new List<string>();
        engine.Message += said.Add;
        foreach (var bridle in bridles)
        {
            engine.Dismount();
            bool started = Click(engine, bridle);
            if (!started || rider.Mount is not { } on || rider.RunSpeedPercent != on.SpeedPercent) Check(false, $"{bridle.Name}: {said.LastOrDefault()}");
        }
        Check(rider.Mount != null, "every one of them works");
        Check(bridles.Select(b => Mounts.Get(b.Click!.SpellId)!.SpeedPercent).Distinct().Count() == 5, "in five speeds");
        engine.Dismount();

        var slow = bridles.First(b => Mounts.Get(b.Click!.SpellId)!.SpeedPercent == 43);
        rider.AddEffect(new ActiveEffect { Id = "wolf", Name = "Wolf", RunSpeedPct = 55f, DurationSeconds = 600f });
        Check(rider.RunSpeedPercent == 55f, "Spirit of Wolf on foot");
        Click(engine, slow);
        Check(rider.RunSpeedPercent == 43f, "a mount runs at its own speed whatever is on the rider");
        rider.AddEffect(new ActiveEffect { Id = "snare", Name = "Snare", SlowPct = 50f, IsSnare = true, IsDebuff = true, DurationSeconds = 600f });
        Check(rider.RunSpeedPercent == 43f, "a snare does not hold it back");
        rider.RemoveEffect("snare");
        rider.RemoveEffect("wolf");
        said.Clear();
        Check(!Click(engine, slow) && said[^1] == "You are already on a mount.", "one mount at a time");

        (int Health, int Mana) Gain(bool moving)
        {
            rider.RestoreAll();
            rider.SetHp(1);
            rider.SpendMana(rider.Mana);
            engine.PlayerMoving = moving;
            for (int i = 0; i < 60; i++) engine.Tick(.2f);
            return (rider.Hp - 1, rider.Mana);
        }
        var still = Gain(false);
        var riding = Gain(true);
        engine.PlayerMoving = false;
        Check(still.Health == riding.Health * 2 && still.Mana == riding.Mana && still.Mana > 10, $"two ticks of health and mana: {still} on a standing mount, {riding} on a moving one");
        for (int i = 0; i < 40000 && rider.Mount != null; i++) engine.Tick(5f);
        Check(rider.Mount != null, "it does not run out");

        float Hunger()
        {
            rider.Appetite.Restore(6000, 6000);
            engine.TickAppetite(600f);
            return 6000 - rider.Appetite.Food;
        }
        float mounted = Hunger();
        Check(rider.ActiveEffects.Any(e => e.Clone().MountSpell != 0), "a save knows the mount");
        engine.Dismount();
        float walking = Hunger();
        Check(rider.Mount == null && rider.RunSpeedPercent == 0f, "and back on foot");
        Check(walking > 0f && Math.Abs(mounted / walking - 3f) < .1f, $"hunger in ten minutes: {walking} on foot, {mounted} mounted");

        rider.AddEffect(new ActiveEffect { Id = "earth", Name = "Elemental", IllusionRace = 75, DurationSeconds = 600f });
        said.Clear();
        Check(!Click(engine, slow) && said[^1].Contains("this form"), "an elemental cannot ride");
        rider.RemoveEffect("earth");
        engine.NoRiding = () => "Not here.";
        Check(!Click(engine, slow) && said[^1] == "Not here.", "the zone can forbid it");
        engine.NoRiding = null;
        Click(engine, slow);
        rider.TakeDamage(rider.Hp + 100);
        engine.Tick(.2f);
        Check(rider.Mount == null, "death takes the mount away");
        Check(!Mounts.Allows("sseru") && !Mounts.Allows("soldungb") && Mounts.Allows("bazaar") && Mounts.Allows("gfaydark"), "outdoors only, and not in Sanctus Seru");

        foreach (var (cls, name) in new[] { (ClassId.Paladin, "Holy Steed"), (ClassId.ShadowKnight, "Unholy Steed") })
        {
            var knight = Rider(cls);
            knight.SetLevel(65);
            knight.Alternate.BuyAll();
            var own = new CombatEngine(knight);
            bool used = own.TryUseAbility(AlternateAbilities.Prefix + AlternateAbilities.Named(name)!.Id);
            for (int i = 0; i < 50; i++) own.Tick(.1f);
            Check(used && knight.Mount is { SpeedPercent: 150 }, $"{name} calls the fastest horse");
        }
        GD.Print($"MOUNTS {_failures} failures");
        return _failures == 0;
    }

    internal static async Task<bool> RunZone(GameplaySession game, WorldSession world, Func<string, Task>? capture)
    {
        _failures = 0;
        var (player, c) = (world.Player!, game.Character);
        async Task Wait(double seconds) => await game.ToSignal(game.GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);
        void Mount(int spell)
        {
            game.Combat.Dismount();
            c.AddEffect(new ActiveEffect { Id = "mount", Name = "Mount", MountSpell = spell });
        }
        string Seat() => $"seat {player.Mount!.SeatHeight:F2} m, clip {player.CurrentClip}";
        player.SetTestInput(Vector2.Zero);
        // Open ground. The start of Greater Faydark is indoors.
        if (world.ZoneCode == "gfaydark" && world.ClosestFloor(-104.68f, 69.2f, -1.17f, 2f, -99f) is > -99f and var ground) player.TeleportTo(new Vector3(-104.68f, ground + .05f, 69.2f));
        GameClock.SkipTo(12.5);
        await Wait(1);
        Mount(2866);
        await Wait(.6);
        Check(player.Mount != null && (player.CurrentState == AvatarAnimState.Ride || !player.HasClip(AvatarAnimState.Ride)), $"in the saddle: {Seat()}");
        Check(!player.IsSitting && game.LookNow().Mount == 2866, "others hear of it");
        if (capture != null) await capture("stand");
        var from = player.GlobalPosition;
        player.SetTestInput(new Vector2(0, 1));
        await Wait(1.5);
        Check(player.MoveSpeedMetersPerSecond > 13f && player.Mount!.State == AvatarAnimState.Run, $"gallops {player.GlobalPosition.DistanceTo(from):F1} m in 1.5 s");
        if (capture != null) await capture("run");
        player.SetTestInput(Vector2.Zero);
        await Wait(.5);

        if (capture != null)
        {
            world.CameraRig.SetFirstPerson(true);
            await Wait(.5);
            await capture("first-person");
            world.CameraRig.SetFirstPerson(false);
        }

        // Others: every coat in front, every race behind.
        var actors = new List<SpawnedNpc>();
        var coats = new[] { 2866, 2871, 2918, 2923, 3817, 3822, 3827, 3832 };
        var races = Enum.GetValues<RaceId>().SelectMany(r => new[] { (r, GenderId.Male), (r, GenderId.Female) }).ToArray();
        var ahead = player.VisualForward;
        Vector3 aside = new(-ahead.Z, 0f, ahead.X), center = player.GlobalPosition;
        for (int i = 0; i < races.Length; i++)
        {
            var (race, gender) = races[i];
            var at = center + ahead * (5f + 5f * (i / 7)) + aside * ((i % 7 - 3) * 3f);
            float floor = world.ClosestFloor(at.X, at.Z, at.Y, 6f, at.Y);
            var npc = new SpawnedNpc
            {
                Def = new NpcDef { Id = "rider" + i, Name = $"{race}", Kind = NpcKind.Npc, ModelCode = ClassicCharacterData.GetRace(race).ModelCode(gender), HeightFeet = ClassicHeights.GetHeightFeet(race), Level = 60, MaxHp = 100 },
                CurrentHp = 100, IsPlayer = true, Mount = Mounts.Get(coats[i % coats.Length]),
                WorldX = at.X, WorldY = floor, WorldZ = at.Z, Yaw = player.FacingYaw + 1.9f,
            };
            actors.Add(npc);
            game.Actors.SpawnActor(npc);
        }
        await Wait(.8);
        Check(actors.All(a => game.Actors.MountOf(a.Id) != null && game.Actors.StateOf(a.Id) == AvatarAnimState.Ride), $"{actors.Count} others ride");
        if (capture != null)
        {
            await capture("riders");
            // One row after the other, close by.
            for (int row = 0; row < (races.Length + 6) / 7; row++)
                for (int part = 0; part < 2; part++)
                {
                    var at = center + ahead * (5f + 5f * row - 4.2f) + aside * ((part * 4 - 1.5f) * 1.8f - .9f);
                    player.TeleportTo(at with { Y = world.ClosestFloor(at.X, at.Z, at.Y, 6f, at.Y) + .05f });
                    world.CameraRig.SetFirstPerson(true);
                    await Wait(.6);
                    await capture($"row{row}-{part}");
                }
            world.CameraRig.SetFirstPerson(false);
        }
        game.Actors.PlayOneShot(actors[0].Id, AvatarAnimState.Attack);
        await Wait(.2);
        Check(game.Actors.StateOf(actors[0].Id) == AvatarAnimState.Ride, "a swing leaves the legs in the saddle");
        actors[0].Mount = null;
        await Wait(1.5);
        Check(game.Actors.MountOf(actors[0].Id) == null && game.Actors.StateOf(actors[0].Id) != AvatarAnimState.Ride, $"and one gets off, now {game.Actors.StateOf(actors[0].Id)}");
        foreach (var npc in actors) game.Actors.RemoveTestPlayer(npc.Id);
        game.Combat.Dismount();
        await Wait(.4);
        Check(player.Mount == null && player.CurrentState != AvatarAnimState.Ride, "the player gets off");
        player.ClearTestInput();
        GD.Print($"MOUNTS zone {_failures} failures");
        return _failures == 0;
    }
}
