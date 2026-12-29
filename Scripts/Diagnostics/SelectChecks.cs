using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Shared;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Plays through character select with made-up characters in a temporary folder: switching, entering, leaving and coming back.
/// It also saves pictures when CAMP_CHECK_SELECT_PICTURES is 1. Those slow the swing down, so take the times without them.
/// </summary>
internal static partial class SelectChecks
{
    /// <summary>Never leaves the scene.</summary>
    private sealed partial class Endless : Node
    {
        public override void _ExitTree() => Thread.Sleep(Timeout.Infinite);
    }

    internal static async Task<bool> RunAsync(CampCheckApp app, Func<Task> select, Func<string, double, Task> capture)
    {
        if (RestartChecks.IsPart) return await RestartChecks.Play(app, select);
        var folder = Directory.CreateTempSubdirectory("eq-select-");
        CharacterSave.TestFolder = folder.FullName;
        int failures = 0;
        bool pictures = OS.GetEnvironment("CAMP_CHECK_SELECT_PICTURES") == "1";
        void Check(bool ok, string text)
        {
            GD.Print($"SELECT {(ok ? "ok  " : "FAIL")} {text}");
            if (!ok) failures++;
        }
        async Task Wait(double seconds) => await app.ToSignal(app.GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);
        async Task Until(Func<bool> done, string what)
        {
            for (ulong start = Time.GetTicksMsec(); !done();)
            {
                if (Time.GetTicksMsec() - start > 90000) throw new TimeoutException(what);
                await app.ToSignal(app.GetTree(), SceneTree.SignalName.ProcessFrame);
            }
        }
        async Task Picture(string name, double delay = 0) { if (pictures) await capture("select-" + name, delay); }
        void Press(string name) => app.Menu!.FindChild(name, true, false).EmitSignal(BaseButton.SignalName.Pressed);

        try
        {
            if (OS.GetEnvironment("CAMP_CHECK_SELECT_ONLY") == "speed")
            {
                await Speed();
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_SELECT_ONLY") == "new")
            {
                await NewCharacter();
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_SELECT_ONLY") == "sight")
            {
                await Sight();
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_SELECT_ONLY") == "delete")
            {
                await Delete();
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_SELECT_ONLY") == "switch")
            {
                await Switch();
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_SELECT_ONLY") == "casts")
            {
                await Casts();
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_SELECT_ONLY") == "ahead")
            {
                await Ahead();
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_SELECT_ONLY") == "liquid")
            {
                await Liquid();
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_SELECT_ONLY") == "ladders")
            {
                await Ladders();
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_SELECT_ONLY") == "portal")
            {
                await BleedingPortal();
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_SELECT_ONLY") == "restart")
            {
                await RestartChecks.Run(app, Path.Combine(folder.FullName, "restart"), Check);
                return failures == 0;
            }
            // Quits in the middle of everything that loads for a new character.
            if (OS.GetEnvironment("CAMP_CHECK_SELECT_ONLY") == "quit")
            {
                _ = select();
                await Until(() => app.Menu != null, "the welcome page");
                app.Menu!.ShowCreation();
                await Until(() => app.SelectReady, "the first set");
                await Wait(double.TryParse(OS.GetEnvironment("CAMP_CHECK_QUIT_AFTER"), System.Globalization.CultureInfo.InvariantCulture, out double after) ? after : 1.6);
                app.Menu.Creation.Pick(RaceId.Gnome);
                await Wait(.05);
                return true;
            }
            // Quits while the races are made ready behind a saved character.
            if (OS.GetEnvironment("CAMP_CHECK_SELECT_ONLY") == "quitahead")
            {
                Make("Thessaly", RaceId.WoodElf, ClassId.Ranger, GenderId.Female, 24, "gfaydark").Write(CharacterSave.DirectoryPath);
                _ = select();
                await Until(() => app.Library is { Busy: true, Waiting: < 12 }, "the first races");
                GD.Print($"SELECT leaving with {app.Library!.Waiting} races still to make");
                return true;
            }
            if (OS.GetEnvironment("CAMP_CHECK_SELECT_ONLY") is "create" or "races")
            {
                await Create();
                return failures == 0;
            }
            string cache = EqAssetsIndex.ResolveCacheRoot(null);
            string other = new[] { "rathemtn", "southkarana", "butcher", "qey2hh1" }.FirstOrDefault(z => CacheLayout.IsCacheCurrent(cache, z)) ?? "gfaydark";
            var made = new[]
            {
                Make("Thessaly", RaceId.WoodElf, ClassId.Ranger, GenderId.Female, 24, "gfaydark"),
                Make("Aldric", RaceId.WoodElf, ClassId.Bard, GenderId.Male, 50, "gfaydark"),
                Make("Borin", RaceId.Dwarf, ClassId.Paladin, GenderId.Male, 38, other),
            };
            // The last written comes first.
            foreach (var save in made.Reverse())
            {
                save.Write(CharacterSave.DirectoryPath);
                File.SetLastWriteTimeUtc(Path.Combine(CharacterSave.DirectoryPath, save.Id + ".json"), DateTime.UtcNow.AddMinutes(-Array.IndexOf(made, save) - 1));
            }
            string Files() => string.Join("|", Directory.GetFiles(folder.FullName, "*", SearchOption.AllDirectories).Order().Select(f => f + File.GetLastWriteTimeUtc(f).Ticks));
            string before = Files();

            _ = select();
            await Until(() => app.SelectReady, "the first character");
            await Wait(1.6);
            Check(app.Menu!.Select!.Index == 0 && app.Stage!.Player!.GlobalPosition.IsFinite(), "the last played character is shown first");
            Check(app.World == null && app.Stage!.Gameplay == null && app.Stage.Mobs == null, "nothing lives in the zone");
            var spot = app.Stage!.Player!.GlobalPosition;
            await Picture("1-first");
            Press("Character1");
            await Until(() => app.SelectReady, "a character of the same zone");
            Check(app.Stage!.Draft!.Name == "Aldric" && app.Stages.Count == 1, "the second stands in the same zone");
            await Picture("2-same-zone", .9);
            Press("Character2");
            await Until(() => app.SelectReady, "another zone");
            Check(app.Stage!.ZoneCode == other && app.Stage.Draft!.Name == "Borin", $"the third stands in {other}");
            await Picture("3-other-zone", .9);
            // Quits while a zone that is not on screen waits in memory. With quithang the engine then never comes to an end.
            if (OS.GetEnvironment("CAMP_CHECK_SELECT_ONLY") is "quitparked" or "quithang")
            {
                Check(app.Stages.Any(s => s.Parked), "another zone waits outside the scene");
                GD.Print($"SELECT leaving with {Performance.GetMonitor(Performance.Monitor.ObjectOrphanNodeCount):0} nodes outside the scene");
                if (OS.GetEnvironment("CAMP_CHECK_SELECT_ONLY") == "quithang") app.AddChild(new Endless());
                return failures == 0;
            }
            Press("Character1");
            Press("Character2");
            Press("Character0");
            await Until(() => app.SelectReady, "quick changes");
            await Wait(.6);
            Check(app.Stage!.Draft!.Name == "Thessaly" && app.Stage.Player!.GlobalPosition.DistanceTo(spot) < .1f, "quick changes end on the last choice, in the same spot");
            Check(Files() == before, "choosing characters writes no file");

            if (OS.GetEnvironment("CAMP_CHECK_SELECT_ONLY") == "marks")
            {
                Press("EnterWorld");
                await Until(() => app.World?.Gameplay != null && !app.Entering, "the game");
                await MarkChecks.Keeps(app, () => string.Join("\n", Directory.GetFiles(folder.FullName, "*.json", SearchOption.AllDirectories).Select(File.ReadAllText)), Check, (done, what) => Until(done, what), () => Press("EnterWorld"));
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_SELECT_ONLY") == "chat")
            {
                Press("EnterWorld");
                await Until(() => app.World?.Gameplay != null && !app.Entering, "the game");
                await TalkChecks.Run(app, Check, (done, what) => Until(done, what), Wait, () => Press("EnterWorld"));
                return failures == 0;
            }
            if (OS.GetEnvironment("CAMP_CHECK_SELECT_ONLY") == "settings")
            {
                Press("EnterWorld");
                await Until(() => app.World?.Gameplay != null && !app.Entering, "the game");
                await SettingsKeepChecks.Run(app, Check, (done, what) => Until(done, what), Wait, () => Press("EnterWorld"));
                return failures == 0;
            }
            for (int round = 0; round < 2; round++)
            {
                spot = app.Stage!.Player!.GlobalPosition;
                var stage = app.Stage;
                var zone = stage.Zone;
                Press("EnterWorld");
                await Until(() => app.World?.Gameplay != null && app.Entering, "the game");
                Check(app.World == stage && stage.Zone == zone, "the game starts in the zone on screen");
                if (pictures) for (int i = 0; i < 5; i++) await Picture($"4-swing-{round}-{i}", .3);
                await Until(() => !app.Entering, "the swing");
                var world = app.World!;
                Check(world.Player!.GlobalPosition.DistanceTo(spot) < .3f, $"the character moved {world.Player.GlobalPosition.DistanceTo(spot):F2} m");
                Check(world.CameraRig.Camera.Current, "the game camera is on");
                Check(app.Stages.Count == 0, "the other zones are gone");
                Check(world.Gameplay!.ActionBar.GetChildren().OfType<CanvasItem>().All(c => c.Modulate.A > .99f), "the panels are fully there");
                await Wait(.3);
                Check(world.Player.InputEnabled, "the character can move");
                await Picture($"5-playing-{round}", .5);
                if (round == 1) break;
                world.Player.SetTestInput(new Vector2(0, 1));
                await Wait(1.2);
                world.Player.SetTestInput(Vector2.Zero);
                await Wait(.5);
                var left = world.Player.GlobalPosition;
                Check(left.DistanceTo(spot) > 1f, $"walked {left.DistanceTo(spot):F1} m");
                world.Gameplay.Escape.Open();
                world.Gameplay.Escape.CampToRoster();
                await Picture("6-back-swing", 1.1);
                await Until(() => app.SelectReady, "character select again");
                await Wait(1);
                Check(app.World == null && app.Stage!.Gameplay == null && app.Stage.WorldRoot.FindChild("ContentWorldRenderer", true, false) == null, "leaving empties the zone");
                Check(app.Stage!.Player!.GlobalPosition.DistanceTo(left) < .3f, $"the character stands {app.Stage.Player.GlobalPosition.DistanceTo(left):F2} m from where they left");
                await Picture("7-back", .3);
            }
        }
        catch (Exception ex) { Check(false, ex.ToString()); }
        finally
        {
            foreach (string time in app.SelectTimes) GD.Print("SELECT time " + time);
            GD.Print($"SELECT {failures} failures");
            app.StopSaving();
            CharacterSave.TestFolder = null;
            folder.Delete(true);
        }
        return failures == 0;

        // Every frame of standing at character select, entering and playing. CAMP_CHECK_SELECT_SAVES names a folder of saves to copy.
        // Someone who logged out in lava or slime swims there, and can be seen.
        async Task Liquid()
        {
            CharacterSave In(string name, RaceId race, ClassId profession, string zone, float x, float y, float z)
            {
                var save = Make(name, race, profession, GenderId.Female, 20, zone);
                save.Location = [x, y, z, 0f];
                return save;
            }
            var made = new[]
            {
                In("Deep", RaceId.WoodElf, ClassId.Ranger, "lavastorm", 403.5f, -8.5f, 252.4f),
                In("Shallow", RaceId.Dwarf, ClassId.Cleric, "lavastorm", 403.5f, -5.6f, 252.4f),
                In("Nagafen", RaceId.HighElf, ClassId.Wizard, "soldungb", 188.9f, -37f, 60.6f),
                In("Froglok", RaceId.WoodElf, ClassId.Druid, "guktop", -73.9f, -12f, 5f),
            };
            foreach (var save in made.Reverse())
            {
                save.Write(CharacterSave.DirectoryPath);
                File.SetLastWriteTimeUtc(Path.Combine(CharacterSave.DirectoryPath, save.Id + ".json"), DateTime.UtcNow.AddMinutes(-Array.IndexOf(made, save) - 1));
            }
            _ = select();
            for (int i = 0; i < made.Length; i++)
            {
                if (i > 0) Press("Character" + i);
                await Until(() => app.SelectReady && app.Stage?.Draft?.Name == made[i].Draft.Name, made[i].Draft.Name);
                await Wait(1.6);
                var stage = app.Stage!;
                var player = stage.Player!;
                var camera = app.GetViewport().GetCamera3D();
                GD.Print($"SELECT {made[i].Draft.Name} at {player.GlobalPosition}, camera {camera.GlobalPosition}, camera in lava {stage.Water!.IsLava(camera.GlobalPosition)}, fog {stage.WorldRoot.GetWorld3D().Environment?.FogDensity:F3}");
                Check(player.IsSwimming, $"{made[i].Draft.Name} swims");
                await Picture($"liquid-{i}");
            }
            Press("Character0");
            await Until(() => app.SelectReady && app.Stage?.Draft?.Name == "Deep", "the first again");
            await Wait(.6);
            Press("EnterWorld");
            await Until(() => app.World?.Gameplay != null && app.Entering, "the game");
            if (pictures) for (int i = 0; i < 4; i++) await Picture($"liquid-swing-{i}", .3);
            await Until(() => !app.Entering, "the swing");
            await Picture("liquid-playing", .3);
            // The view sees the game camera on its next frame.
            for (int i = 0; i < 2; i++) await app.ToSignal(app.GetTree(), SceneTree.SignalName.ProcessFrame);
            Check(app.World!.Player!.IsSwimming, "and still swims in the game");
            Check(app.World.Zone != null && World.LavaSurface.Of(app.World.Zone).All(m => !m.Shader.ResourcePath.Contains("veil")), "the lava is solid to the eye again");
        }

        // The zone entered from character select has its ladders too.
        async Task Ladders()
        {
            var ladder = World.Ladder.In("crushbone")[0];
            Vector3 at = ladder.At(ladder.Foot.Y + 2.5f) - ladder.Toward * .9f;
            var save = Make("Rungs", RaceId.WoodElf, ClassId.Bard, GenderId.Male, 50, "crushbone");
            (save.Location, save.DebugEnabled) = ([at.X, at.Y, at.Z, 0f], true);
            save.Write(CharacterSave.DirectoryPath);
            _ = select();
            await Until(() => app.SelectReady && app.Stage?.Draft?.Name == "Rungs", "character select");
            Press("EnterWorld");
            await Until(() => app.World?.Gameplay != null && !app.Entering, "the game");
            await Wait(.5);
            var player = app.World!.Player!;
            Check(player.Ladders.Count == World.Ladder.In("crushbone").Count, $"the player knows {player.Ladders.Count} ladders");
            void Key(bool down) { Input.ParseInputEvent(new InputEventKey { Keycode = Godot.Key.W, PhysicalKeycode = Godot.Key.W, Pressed = down }); Input.FlushBufferedEvents(); }
            player.SetFacingYaw(ladder.Yaw);
            Key(true);
            await Wait(4);
            Key(false);
            Check(player.GlobalPosition.Y > ladder.Top.Y - .5f, $"the W key climbs out of the water, from {at.Y:F1} m to {player.GlobalPosition.Y:F1} m, debug mode {player.DebugMovement}");
        }

        // Someone who logged out before the portal to the Plane of Fear sees it bleed at character select, and once in the game.
        async Task BleedingPortal()
        {
            var save = Make("Dread", RaceId.Human, ClassId.Cleric, GenderId.Female, 50, "feerrott");
            save.Location = [709f, 1.2f, 793.6f, 0f];
            save.Write(CharacterSave.DirectoryPath);
            _ = select();
            await Until(() => app.SelectReady && app.Stage?.Draft?.Name == "Dread", "character select");
            Check(World.NearMobTemplate.FindAll<World.PortalNode>(app.Stage!.WorldRoot).Count == 1, "the portal bleeds at character select");
            await Picture("portal-select");
            Press("EnterWorld");
            await Until(() => app.World?.Gameplay != null && !app.Entering, "the game");
            await Wait(.5);
            Check(World.NearMobTemplate.FindAll<World.PortalNode>(app.World!.WorldRoot).Count == 1, "there is one portal in the game");
            await Picture("portal-playing", .3);
        }

        async Task Speed()
        {
            Directory.CreateDirectory(CharacterSave.DirectoryPath);
            if (OS.GetEnvironment("CAMP_CHECK_SELECT_SAVES") is { Length: > 0 } from)
                foreach (string file in Directory.GetFiles(from, "*.json")) File.Copy(file, Path.Combine(CharacterSave.DirectoryPath, Path.GetFileName(file)));
            else Make("Thessaly", RaceId.WoodElf, ClassId.Ranger, GenderId.Female, 24, "gfaydark").Write(CharacterSave.DirectoryPath);
            DisplayServer.WindowSetVsyncMode(DisplayServer.VSyncMode.Disabled);
            _ = select();
            await Until(() => app.SelectReady, "the first character");
            DisplayServer.WindowSetVsyncMode(DisplayServer.VSyncMode.Disabled);
            var meter = new FrameMeter();
            app.AddChild(meter);
            await Wait(4);
            meter.Begin("select");
            await Wait(4);
            meter.Begin("entering");
            Press("EnterWorld");
            await Until(() => app.World?.Gameplay != null && !app.Entering, "the game");
            DisplayServer.WindowSetVsyncMode(DisplayServer.VSyncMode.Disabled);
            meter.Begin("first second");
            await Wait(1);
            meter.Begin("playing");
            await Wait(4);
            meter.Begin("leaving");
            app.World!.Gameplay!.Escape.CampToRoster();
            await Until(() => app.SelectReady, "character select again");
            meter.Begin("");
        }

        // How long it takes to make each race with its usual class and place, one after the other with nothing else going on.
        async Task Casts()
        {
            Expansions.Private = Expansions.PlanesOfPower;
            Expansions.Set(Expansions.PlanesOfPower);
            await CampCheck.World.EffectShaders.PrepareAsync(app);
            for (int round = 0; round < 2; round++)
            {
                var library = new StageLibrary(app, CmdLineOptions.Parse(OS.GetCmdlineUserArgs()));
                double total = 0;
                foreach (var race in Enum.GetValues<RaceId>())
                {
                    var draft = new CharacterDraft { Name = "Newcomer", Race = race, Class = CharacterCreationRules.GetDefaultClass(race), DeityHome = true };
                    draft.Deity = CharacterCreationRules.GetAvailableDeities(race, draft.Class)[0];
                    var clock = System.Diagnostics.Stopwatch.StartNew();
                    var cast = await library.Get(draft, PreviewGear.Usual);
                    double ms = clock.Elapsed.TotalMilliseconds;
                    total += ms;
                    Check(cast != null, $"cast {round} {race} in {StartLocationResolver.Get(draft).ZoneCode}: {ms:0} ms");
                }
                GD.Print($"SELECT casts {round}: {total:0} ms for every race, {GC.GetTotalMemory(true) / 1048576} MB in C#, {OS.GetStaticMemoryUsage() / 1048576} MB in the engine");
                library.Close(null);
                await Wait(2);
            }
        }

        // Races are made ready behind character select, shown at once on the create screen, and gone after entering.
        async Task Ahead()
        {
            Expansions.Private = Expansions.PlanesOfPower;
            Expansions.Set(Expansions.PlanesOfPower);
            Make("Thessaly", RaceId.WoodElf, ClassId.Ranger, GenderId.Female, 24, "gfaydark").Write(CharacterSave.DirectoryPath);
            _ = select();
            await Until(() => app.SelectReady, "the first character");
            var clock = System.Diagnostics.Stopwatch.StartNew();
            double wait = double.TryParse(OS.GetEnvironment("CAMP_CHECK_SWITCH_AFTER"), System.Globalization.CultureInfo.InvariantCulture, out double after) ? after : 60;
            _ = double.TryParse(OS.GetEnvironment("CAMP_CHECK_SWITCH_PACE"), System.Globalization.CultureInfo.InvariantCulture, out double pace);
            var frames = new List<double>();
            double last = 0, ready = 0;
            var paused = GC.GetTotalPauseDuration();
            while (clock.Elapsed.TotalSeconds < wait && ready == 0)
            {
                await app.ToSignal(app.GetTree(), SceneTree.SignalName.ProcessFrame);
                double now = clock.Elapsed.TotalMilliseconds;
                // The first half second belongs to the character on screen.
                if (now > 600) frames.Add(now - last);
                if (now > 600 && now - last > 40) GD.Print($"SELECT ahead: a frame of {now - last:0} ms after {now:0} ms, {app.Library?.Waiting} still to do, {(GC.GetTotalPauseDuration() - paused).TotalMilliseconds:0} ms of it C# tidying up");
                last = now;
                paused = GC.GetTotalPauseDuration();
                if (app.Library is { Waiting: 0 }) ready = now;
            }
            frames.Sort();
            if (frames.Count > 0) GD.Print($"SELECT ahead: {(ready > 0 ? $"every race ready after {ready:0} ms" : "not waited for")}, frames {frames[frames.Count / 2]:0.0} ms, 99 of 100 under {frames[(int)(frames.Count * .99)]:0.0}, longest {frames[^1]:0.0}, {OS.GetStaticMemoryUsage() / 1048576} MB in the engine, {GC.GetTotalMemory(false) / 1048576} MB in C#");
            var page = app.Menu!.Creation;
            app.Menu.ShowCreation();
            await Until(() => app.SelectReady && app.Stage is { IsSet: true }, "the create screen");
            // Twice, as somebody does who compares them.
            for (int round = 0; round < 2; round++)
            {
                var waits = new List<double>();
                foreach (var race in Enum.GetValues<RaceId>())
                {
                    if (race == page.Draft.Race) continue;
                    // Somebody who looks at each of them for a moment.
                    if (pace > 0) await Wait(pace);
                    clock.Restart();
                    page.Pick(race);
                    await Until(() => app.SelectReady, $"{race}");
                    waits.Add(clock.Elapsed.TotalMilliseconds);
                    Check(app.Stage!.Draft!.Race == race, $"{(round == 0 ? "first" : "second")} visit {race}: {waits[^1]:0} ms");
                    if (app.Stage.HomeSpawn is not { } home || home.DistanceTo(app.Stage.Player!.GlobalPosition) > 1) Check(false, $"{race} would return to {app.Stage.HomeSpawn}, not to where they stand");
                }
                GD.Print($"SELECT ahead {(round == 0 ? "first" : "second")} visit: {waits.Average():0} ms on average, {waits.Max():0} at most");
                if (wait > 1) Check(waits.Max() < 1000, "no race takes a second");
            }
            var library = app.Library;
            app.Menu.ShowTitle();
            await Until(() => app.SelectReady && app.Stage is { IsSet: false }, "character select again");
            await Wait(1);
            Press("EnterWorld");
            await Until(() => app.World?.Gameplay != null && !app.Entering, "the game");
            Check(app.Library == null && library is { Busy: false }, "nothing is made ahead in the game");
            await Wait(3);
            GC.Collect();
            GD.Print($"SELECT ahead in the game: {OS.GetStaticMemoryUsage() / 1048576} MB in the engine, {GC.GetTotalMemory(true) / 1048576} MB in C#, {Performance.GetMonitor(Performance.Monitor.ObjectOrphanNodeCount):0} nodes outside the scene");
        }

        // How long the create screen needs for another race, gender and face, and the longest stop of the picture meanwhile.
        // At midnight, so that eyes make a difference. From character select until the game runs nothing may change.
        async Task Sight()
        {
            var held = GameClock.Fixed;
            GameClock.Fixed = 0;
            string zone = OS.GetEnvironment("CAMP_CHECK_SELECT_ZONE") is { Length: > 0 } wanted ? wanted : "gfaydark";
            Weather.Force(zone, Falling.Dry, 1);
            var human = Make("Aldric", RaceId.Human, ClassId.Warrior, GenderId.Male, 50, zone);
            var gifted = Make("Borin", RaceId.Human, ClassId.Warrior, GenderId.Male, 50, zone);
            var elf = Make("Thessaly", RaceId.DarkElf, ClassId.Warrior, GenderId.Female, 50, zone);
            var state = new CharacterState(gifted.Draft);
            state.RestoreSave(gifted.Copy());
            var lens = ItemDatabase.All.Where(i => i.Worn != null).FirstOrDefault(i => { state.RestoreSave(gifted.Copy()); return state.Equip(i.Id) && state.NightSight != NightSight.None; });
            Check(lens != null, $"{lens?.Name} gives a human {state.NightSight}");
            gifted.Gear = new(state.EquippedItemIds);
            foreach (var (save, i) in new[] { human, gifted, elf }.Select((s, i) => (s, i)))
            {
                save.Write(CharacterSave.DirectoryPath);
                File.SetLastWriteTimeUtc(Path.Combine(CharacterSave.DirectoryPath, save.Id + ".json"), DateTime.UtcNow.AddMinutes(-i - 1));
            }
            _ = select();
            await Until(() => app.SelectReady, "the first character");
            foreach (var (index, sight) in new[] { (0, NightSight.None), (2, NightSight.Ultravision), (0, NightSight.None), (1, state.NightSight) })
            {
                Press("Character" + index);
                await Until(() => app.SelectReady, "a character");
                await Wait(.6);
                Check(app.Stage!.Sky.Eyes == sight, $"{app.Stage.Draft!.Name} sees with {app.Stage.Sky.Eyes} at character select, light {app.Stage.Sky.ShownLightForTest:F3}");
            }
            foreach (int index in new[] { 1, 2 })
            {
                Press("Character" + index);
                await Until(() => app.SelectReady, "a character");
                await Wait(.6);
                var sky = app.Stage!.Sky;
                var (eyes, light, frames) = (sky.Eyes, sky.ShownLightForTest, 0);
                bool same = true;
                Press("EnterWorld");
                async Task Watch(Func<bool> done)
                {
                    for (ulong start = Time.GetTicksMsec(); !done() && Time.GetTicksMsec() - start < 90000; frames++)
                    {
                        await app.ToSignal(app.GetTree(), SceneTree.SignalName.ProcessFrame);
                        bool now = sky.Eyes == eyes && Mathf.Abs(sky.ShownLightForTest - light) < .002f;
                        if (same && !now) GD.Print($"SELECT changed in frame {frames}, entering {app.Entering}: {sky.Eyes}, light {light:F4} to {sky.ShownLightForTest:F4}");
                        same &= now;
                    }
                }
                await Watch(() => app.Entering);
                await Watch(() => !app.Entering);
                ulong more = Time.GetTicksMsec() + 1500;
                await Watch(() => Time.GetTicksMsec() > more);
                Check(app.World?.Sky == sky && same && eyes != NightSight.None, $"{app.World?.Draft?.Name}: {eyes} from select into the game, unchanged in {frames} frames");
                if (index == 2) break;
                app.World!.Gameplay!.Escape.Open();
                app.World.Gameplay.Escape.CampToRoster();
                await Until(() => app.SelectReady && app.World == null, "character select again");
            }
            app.World!.Gameplay!.Escape.Open();
            app.World.Gameplay.Escape.CampToRoster();
            await Until(() => app.SelectReady && app.World == null, "character select again");
            var page = app.Menu!.Creation;
            app.Menu.ShowCreation();
            await Until(() => app.SelectReady && page.FacesReady, "the first set");
            foreach (var race in new[] { RaceId.DarkElf, RaceId.Human, RaceId.Dwarf })
            {
                page.Pick(race);
                await Until(() => app.SelectReady && page.FacesReady && app.Stage?.Draft?.Race == race, $"{race}");
                await Wait(.3);
                Check(app.Stage!.Sky.Eyes == ClassicCharacterData.SightOf(race), $"a new {race} is shown with {app.Stage.Sky.Eyes}");
            }
            GameClock.Fixed = held;
        }

        async Task Switch()
        {
            Expansions.Private = Expansions.PlanesOfPower;
            Expansions.Set(Expansions.PlanesOfPower);
            _ = select();
            await Until(() => app.Menu != null, "the welcome page");
            var page = app.Menu!.Creation;
            app.Menu.ShowCreation();
            await Until(() => app.SelectReady && page.FacesReady, "the first set");
            await Wait(double.TryParse(OS.GetEnvironment("CAMP_CHECK_SWITCH_AFTER"), System.Globalization.CultureInfo.InvariantCulture, out double after) ? after : 8);
            foreach (string what in new[] { "race", "race again", "gender", "class", "face" })
            {
                var waits = new List<double>();
                var stops = new List<double>();
                foreach (var race in Enum.GetValues<RaceId>())
                {
                    if (!what.StartsWith("race"))
                    {
                        page.Pick(race);
                        await Until(() => app.SelectReady && page.FacesReady, $"{race}");
                        await Wait(.6);
                    }
                    var clock = System.Diagnostics.Stopwatch.StartNew();
                    double longest = 0, last = 0, ready = 0;
                    if (what.StartsWith("race")) page.Pick(race);
                    else if (what == "gender") page.Pick(page.Draft.Gender == GenderId.Male ? GenderId.Female : GenderId.Male);
                    else if (what == "face") page.PickFace(page.Draft.FaceIndex == 3 ? 4 : 3);
                    else page.Pick(CharacterCreationRules.GetAvailableClasses(race).First(c => c != page.Draft.Class));
                    while (ready == 0 || clock.Elapsed.TotalMilliseconds < ready + 400)
                    {
                        await app.ToSignal(app.GetTree(), SceneTree.SignalName.ProcessFrame);
                        double now = clock.Elapsed.TotalMilliseconds;
                        longest = Math.Max(longest, now - last);
                        last = now;
                        if (ready == 0 && app.SelectReady && page.FacesReady) ready = now;
                        if (now > 30000) throw new TimeoutException($"{what} {race}");
                    }
                    GD.Print($"SELECT switch {what} {race}: ready after {ready:0} ms, longest frame {longest:0} ms");
                    waits.Add(ready);
                    stops.Add(longest);
                }
                GD.Print($"SELECT switch {what}: ready after {waits.Average():0} ms on average, {waits.Max():0} at most, longest frame {stops.Average():0} on average, {stops.Max():0} at most");
            }
        }

        // Every race and class where EverQuest starts them, the rules between race, class and face, and quick changes.
        async Task Create()
        {
            // Every race and class, so every expansion. CAMP_CHECK_SELECT_RACE looks at the places of one race alone.
            Expansions.Private = Expansions.PlanesOfPower;
            Expansions.Set(Expansions.PlanesOfPower);
            RaceId? only = Enum.TryParse<RaceId>(OS.GetEnvironment("CAMP_CHECK_SELECT_RACE"), true, out var named) ? named : null;
            _ = select();
            await Until(() => app.Menu != null, "the welcome page");
            var menu = app.Menu!;
            menu.ShowCreation();
            await Until(() => app.SelectReady && menu.Creation.FacesReady, "the first set");
            await Wait(.8);
            await Picture("create-first");
            var page = menu.Creation;
            Check(app.Stage is { Gameplay: null } && app.World == null, "nothing lives on the set");
            foreach (var profession in Enum.GetValues<ClassId>())
                foreach (var race in Enum.GetValues<RaceId>())
                {
                    page.Pick(ClassicCharacterData.Races.Values.First(r => r.PlayableClasses.Contains(profession)).Id);
                    page.Pick(profession);
                    page.Pick(race);
                    bool able = CharacterCreationRules.GetAvailableClasses(race).Contains(profession);
                    if (page.Draft.Race != race || page.Draft.Class != (able ? profession : CharacterCreationRules.GetDefaultClass(race)))
                        Check(false, $"{race} after a {profession} became {page.Draft.Race} {page.Draft.Class}");
                    if (CharacterCreationRules.GetAvailableDeities(race, page.Draft.Class) is var gods && !gods.Contains(page.Draft.Deity)) Check(false, $"{race} {page.Draft.Class} follows {page.Draft.Deity}");
                }
            await Until(() => app.SelectReady, "the end of many quick changes");
            Check(app.Stage!.Draft!.Race == page.Draft.Race && app.Stage.Draft.Class == page.Draft.Class && app.Stages.Count <= 3, "168 quick changes end on the last one");
            foreach (var race in Enum.GetValues<RaceId>().Where(r => only == null || r == only))
            {
                var starts = CharacterCreationRules.GetAvailableClasses(race).OrderBy(c => c == CharacterCreationRules.GetDefaultClass(race) ? 1 : 0).ThenBy(c => StartLocationResolver.Get(race, c).ZoneCode)
                    .Where(c => OS.GetEnvironment("CAMP_CHECK_SELECT_ONLY") != "races" || c == CharacterCreationRules.GetDefaultClass(race))
                    // Some deities start elsewhere.
                    .SelectMany(c => CharacterCreationRules.GetAvailableDeities(race, c).DistinctBy(god => WorldSession.PlaceKey(StartLocationResolver.Get(new CharacterDraft { Race = race, Class = c, Deity = god, DeityHome = true }))).Select(god => (Class: c, Deity: god)));
                foreach (var (profession, deity) in starts)
                {
                    page.Pick(race);
                    page.Pick(profession);
                    var chosen = page.Draft.Clone();
                    chosen.Deity = deity;
                    page.Use(chosen);
                    await Until(() => app.SelectReady, $"{race} {profession} of {deity}");
                    var world = app.Stage!;
                    var start = StartLocationResolver.Get(page.Draft);
                    var at = world.Player!.GlobalPosition;
                    var home = world.Home(start).Place;
                    // They come down on the ground after a physics step.
                    for (int i = 0; i < 6; i++) await app.ToSignal(app.GetTree(), SceneTree.SignalName.PhysicsFrame);
                    float distance = app.GetViewport().GetCamera3D().GlobalPosition.DistanceTo(at + Vector3.Up * world.Player.VisualHeightMeters * .55f);
                    Check(MathF.Abs(Mathf.AngleDifference(world.Player.FacingYaw, world.Home(start).Yaw)) < .02f, $"{race} {profession} of {deity} looks the right way");
                    Check(distance > world.Player.VisualHeightMeters * 1.6f, $"the camera is {distance:0.0} m from a {world.Player.VisualHeightMeters:0.0} m tall {race} {profession} of {deity}");
                    // Whoever logs out here may look any way, also at a wall.
                    float near = Enumerable.Range(0, 8).Min(i => World.CharacterShot.ClearFor(world, home, i * Mathf.Pi / 4f, world.Player.VisualHeightMeters));
                    Check(near > 1.4f, $"facing any way, the camera stays {near:0.0} body heights from a {race} {profession} of {deity}");
                    var eq = EqZoneMapper.TryLoad(world.AssetsRoot, world.ZoneCode, world.Meta.UnitScale)!.ToEq(at);
                    Check(world.ZoneCode == start.ZoneCode && at.DistanceTo(home) < 2f && MathF.Abs(eq.Z - start.EqZ + 3f) < 5f && world.Player.IsGrounded,
                        $"{race} {profession} of {deity} in {world.ZoneCode} at {eq.X:0} {eq.Y:0} {eq.Z:0}, EverQuest says {start.EqX:0} {start.EqY:0} {start.EqZ:0}");
                    if (!pictures) continue;
                    await Until(() => page.FacesReady, "the faces");
                    await Picture($"create-{race}-{profession}-{deity}", .5);
                }
            }
        }

        // No characters yet, then a new one, a death, and a way back.
        async Task Delete()
        {
            string zone = OS.GetEnvironment("CAMP_CHECK_SELECT_ZONE") is { Length: > 0 } named ? named : "gfaydark";
            var first = Make("Thessaly", RaceId.WoodElf, ClassId.Ranger, GenderId.Female, 24, zone);
            var second = Make("Aldric", RaceId.WoodElf, ClassId.Bard, GenderId.Male, 50, zone);
            // Written twice, so that each has the copy of the save before.
            for (int i = 0; i < 2; i++) { second.Write(CharacterSave.DirectoryPath); first.Write(CharacterSave.DirectoryPath); }
            File.SetLastWriteTimeUtc(Path.Combine(CharacterSave.DirectoryPath, second.Id + ".json"), DateTime.UtcNow.AddMinutes(-5));
            int Files(CharacterSave save) => Directory.GetFiles(CharacterSave.DirectoryPath, save.Id + "*").Length;
            Button Button(string name) => (Button)app.Menu!.FindChild(name, true, false);
            UI.DeleteCharacterPage? Page() => app.Menu?.FindChild("DeleteCharacterPage", true, false) as UI.DeleteCharacterPage;
            async Task Type(string text)
            {
                foreach (char c in text)
                    foreach (bool down in new[] { true, false }) app.GetViewport().PushInput(new InputEventKey { Unicode = down ? c : 0, Keycode = (Key)char.ToUpperInvariant(c), Pressed = down });
                await Wait(.1);
            }
            async Task Hit(Key key)
            {
                foreach (bool down in new[] { true, false }) app.GetViewport().PushInput(new InputEventKey { Keycode = key, PhysicalKeycode = key, Pressed = down });
                await Wait(.2);
            }
            _ = select();
            await Until(() => app.Menu?.Select != null && app.SelectReady, "character select");
            await Wait(1);
            Check(Files(first) == 2 && Files(second) == 2, "both have a file and a copy");
            await Picture("delete-1-select", .3);
            Press("DeleteCharacter");
            await Wait(.2);
            Check(Page()?.Save.Id == first.Id && Button("DeleteForever").Disabled, "it asks first, and the button waits for the name");
            await Hit(Key.Down);
            Check(app.Menu!.Select!.Index == 0, "keys do not reach the characters behind the question");
            await Type("Thessa");
            await Hit(Key.Enter);
            Check(Button("DeleteForever").Disabled && Files(first) == 2, "half of the name deletes nothing");
            await Hit(Key.Escape);
            Check(Page() == null && Files(first) == 2, "Escape keeps the character");
            Press("DeleteCharacter");
            await Wait(.2);
            await Type("thessaly");
            Check(!Button("DeleteForever").Disabled, "the whole name frees the button");
            await Picture("delete-2-question", .3);
            Press("DeleteForever");
            await Until(() => app.SelectReady && app.Stage?.Draft?.Name == "Aldric", "the other character");
            Check(Files(first) == 0 && Files(second) == 2, "the character and its copy are gone, the other one is untouched");
            await Wait(1);
            Press("DeleteCharacter");
            await Wait(.2);
            await Type("Aldric");
            await Hit(Key.Enter);
            await Until(() => app.Menu is { Select: null }, "the welcome page");
            Check(Files(second) == 0, "after the last one comes the welcome page");
            await Picture("delete-3-none", .5);
        }

        // Every preview, with all expansions open and with only the classic game. It ends on the best one.
        async Task Outfits(UI.CharacterCreationPage page)
        {
            int open = Expansions.Open;
            Check(page.Outfit == PreviewGear.Usual, "the usual preview is the first");
            var seen = new HashSet<string>();
            foreach (int era in new[] { Expansions.PlanesOfPower, Expansions.Classic })
            {
                Expansions.Set(era);
                foreach (var outfit in Enum.GetValues<Outfit>())
                {
                    Press("Outfit" + outfit);
                    await Until(() => app.SelectReady, "the preview of the " + outfit);
                    bool closed = outfit == Outfit.Legend && era == Expansions.Classic;
                    Check(page.Outfit == (closed ? Outfit.Champion : outfit), closed ? "without expansions there is no legend" : $"the {outfit} is shown with {Expansions.Names[era]}: {string.Join(", ", PreviewGear.Model(page.Draft, page.Outfit).EquippedItems().Select(i => i.Name))}");
                    if (!closed) Check(app.Stage!.Equipment!.WeaponKey == PreviewGear.Model(page.Draft, outfit).GetEquippedItem(EquipSlot.MainHand)!.WeaponVisual!.ModelKey, "with that weapon in the hand");
                    Check(app.Stage!.Equipment!.Bareheaded, "and without a helmet");
                    seen.Add(app.Stage.Equipment.WeaponKey);
                    await Picture($"7-outfit-{era}-{outfit}", .6);
                }
            }
            Check(seen.Count >= 4, $"the previews differ ({seen.Count} weapons)");
            Expansions.Set(Expansions.PlanesOfPower);
            page.Pick(Outfit.Legend);
            await Until(() => app.SelectReady, "the legend");
            Expansions.Set(Expansions.Classic);
            await Until(() => app.SelectReady, "a legend whose expansions close");
            Check(page.Outfit == Outfit.Champion, "a legend whose expansions close becomes a champion");
            Expansions.Set(open);
            int late = 0;
            foreach (int era in new[] { 0, 1, 2, 3, 4 })
            {
                Expansions.Set(era);
                foreach (var cls in Enum.GetValues<ClassId>().Where(c => ClassicCharacterData.Era(c) <= era))
                    foreach (var outfit in Enum.GetValues<Outfit>().Where(o => PreviewGear.WhyClosed(o) == null))
                        foreach (var item in PreviewGear.Model(PetChecks.Draft(cls), outfit).EquippedItems())
                            if (SummonGear.SourceOf(item)?.Era > era) { late++; GD.Print($"SELECT note: {cls} {outfit} in era {era} shows {item.Name} of era {SummonGear.SourceOf(item)?.Era}"); }
            }
            Expansions.Set(open);
            Check(late == 0, "no preview shows an item of an expansion that is not open");
        }

        async Task NewCharacter()
        {
            _ = select();
            await Until(() => app.Menu != null, "the welcome page");
            Check(app.Menu!.Select == null && app.Stage == null, "without characters there is only the welcome page");
            app.Menu.ShowCreation();
            var draft = Make("Newcomer", RaceId.WoodElf, ClassId.Druid, GenderId.Female, 1, "gfaydark").Draft;
            app.Menu.SetDraft(draft);
            await Until(() => app.SelectReady, "the set of the new character");
            Check(app.Stage is { ZoneCode: "gfaydark", Gameplay: null }, "the new character stands on a set in Greater Faydark");
            Check(app.Stage!.Equipment is { Bareheaded: true }, "no helmet hides the face of who is being made");
            await Outfits(app.Menu.Creation);
            await Wait(.6);
            var spot = app.Stage!.Player!.GlobalPosition;
            Check(app.Menu.ConfirmDraftForTest(), "a new character is accepted");
            for (int i = 0; pictures && i < 9; i++) await Picture($"7-mist-{i}", .35);
            await Until(() => app.World?.Gameplay != null && !app.Entering, "the new character's game");
            await Wait(.3);
            var world = app.World!;
            Check(world.Player!.GlobalPosition.DistanceTo(spot) < .3f, "the game begins on the same spot");
            Check(world.Gameplay!.Character.Name == "Newcomer" && world.CameraRig.Camera.Current && world.Player!.InputEnabled, "the new character can play");
            Check(world.Gameplay.Equipment is { Bareheaded: false }, "the helmet is on in the game");
            Check(CharacterSave.Read(CharacterSave.DirectoryPath) is [{ Zone: "gfaydark", Draft.Name: "Newcomer" }], "the new character is saved");
            var worn = world.Gameplay.Character.EquippedItemIds;
            Check(worn.Count == 2 && worn[EquipSlot.Chest] == "cloth_shirt" && worn[EquipSlot.MainHand] == StartingGear.Weapon(ClassId.Druid), $"they wear only {string.Join(" and ", worn.Values)}");
            Check(world.Gameplay.Equipment is { WeaponKey: var held, OffHandModel: "" } && held == ItemDatabase.Get(worn[EquipSlot.MainHand])!.WeaponVisual!.ModelKey, "and nothing of the preview is left to see");
            Check(CharacterSave.Read(CharacterSave.DirectoryPath)[0] is var kept && kept.Gear.Count == 2 && StartingGear.IsAll(Net.SaveAudit.Read(System.Text.Json.JsonSerializer.Serialize(kept), kept.Id)), "nor saved, on them or in their bags");
            await Picture("8-new");
            world.Gameplay.Character.TakeDamage(world.Gameplay.Character.MaxHp + 100);
            await Wait(.2);
            world.Gameplay.Escape.CampToRoster();
            await Until(() => app.SelectReady, "character select after a death");
            await Wait(.8);
            Check(app.Stage!.Player is { IsDead: false } && app.Stage.Player.GlobalPosition.DistanceTo(app.Stage.HomeSpawn ?? app.Stage.PlayerSpawn) < 2f, "after a death the character stands at home");
            await Picture("9-after-death", .3);
            app.Menu!.ShowCreation();
            await Picture("10-create", .5);
            app.Menu.ShowTitle();
            Press("EnterWorld");
            await Until(() => app.World?.Gameplay != null && !app.Entering, "entering again");
            Check(app.World!.Gameplay!.Character.IsAlive, "and lives again");
        }
    }

    internal static CharacterSave Make(string name, RaceId race, ClassId profession, GenderId gender, int level, string zone)
    {
        var draft = new CharacterDraft { Name = name, Race = race, Class = profession, Gender = gender, Deity = CharacterCreationRules.GetAvailableDeities(race, profession)[0] };
        draft.SetBonus(StatId.Stamina, CharacterCreationRules.BonusAttributePoints);
        var state = new CharacterState(draft);
        state.SetEquipmentSet(GearTier.Starter);
        return new CharacterSave { Draft = draft, Level = level, Zone = zone, Gear = new(state.EquippedItemIds) };
    }
}

/// <summary>Prints how smooth each stretch of time was: the rate, the slow frames and what the processor and graphics card spent.</summary>
internal sealed partial class FrameMeter : Node
{
    private readonly List<(double At, double Ms)> _frames = new();
    private readonly System.Diagnostics.Stopwatch _clock = System.Diagnostics.Stopwatch.StartNew();
    private double _last, _cpu, _gpu;
    private string _name = "";

    public override void _Ready() => RenderingServer.ViewportSetMeasureRenderTime(GetViewport().GetViewportRid(), true);

    internal void Begin(string name)
    {
        if (_name.Length > 0 && _frames.Count > 0)
        {
            double all = _frames.Sum(f => f.Ms);
            var slow = _frames.OrderByDescending(f => f.Ms).ToList();
            GD.Print($"SPEED {_name}: {_frames.Count / all * 1000:F0} fps over {all / 1000:F1} s, drawing {_cpu / _frames.Count:F1} ms processor {_gpu / _frames.Count:F1} ms card, 1 in 100 over {slow[_frames.Count / 100].Ms:F0} ms, " +
                $"{_frames.Count(f => f.Ms > 33)} frames over 33 ms, {Performance.GetMonitor(Performance.Monitor.RenderTotalDrawCallsInFrame)} draws, {Performance.GetMonitor(Performance.Monitor.RenderTotalPrimitivesInFrame) / 1e6:F1} M triangles; worst: " +
                string.Join(", ", slow.Take(14).Where(f => f.Ms > 20).OrderBy(f => f.At).Select(f => $"{f.Ms:F0} at {f.At / 1000:F2} s")));
        }
        _name = name;
        _frames.Clear();
        _cpu = _gpu = 0;
        _clock.Restart();
        _last = 0;
    }

    public override void _Process(double delta)
    {
        double now = _clock.Elapsed.TotalMilliseconds;
        _frames.Add((now, now - _last));
        _last = now;
        var view = GetViewport().GetViewportRid();
        _cpu += RenderingServer.ViewportGetMeasuredRenderTimeCpu(view) + RenderingServer.GetFrameSetupTimeCpu();
        _gpu += RenderingServer.ViewportGetMeasuredRenderTimeGpu(view);
    }
}
