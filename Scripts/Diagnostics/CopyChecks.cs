using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Net;
using CampCheck.Shared;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Private copies of raids. CAMP_CHECK_FEEL_ONLY=copies with --self-test in a private world, CAMP_CHECK_ONLINE_ONLY=copies for two players on a
/// server. They need the real zones of the raids with their regions files, and run for every raid of RaidGates whose zone is prepared.
/// CAMP_CHECK_COPIES=nagafen,vox names the ones to look at.
/// </summary>
internal static class CopyChecks
{
    private static IEnumerable<RaidGate> Prepared(WorldSession world)
    {
        string[] only = OS.GetEnvironment("CAMP_CHECK_COPIES").Split(',', StringSplitOptions.RemoveEmptyEntries);
        return RaidGates.All.Where(g => (only.Length == 0 || only.Contains(g.Key)) && CacheLayout.IsCacheCurrent(world.CacheRoot, g.Zone) && CacheLayout.IsCacheCurrent(world.CacheRoot, g.Out.Zone));
    }

    /// <summary>A prepared zone that has nothing to do with the entrance.</summary>
    private static string Elsewhere(WorldSession world, RaidGate gate) =>
        ((string[])["skyfire", "burningdread", "desertofro", "commonlands"]).First(z => z != gate.Zone && z != gate.Out.Zone && CacheLayout.IsCacheCurrent(world.CacheRoot, z));

    private static IEnumerable<SpawnedNpc> Bosses(GameplaySession game, RaidGate gate) => game.Content.Npcs.Where(n => gate.Bosses.Contains(n.Def.NpcTypeId));
    private static Vector3 At(SpawnedNpc npc) => new(npc.WorldX, npc.WorldY, npc.WorldZ);

    internal static async Task<bool> Alone(CampCheckApp app)
    {
        bool passed = true;
        void Check(bool ok, string message)
        {
            GD.Print($"COPIES {(ok ? "ok" : "FAIL")}: {message}");
            passed &= ok;
        }
        async Task Wait(double seconds) => await app.ToSignal(app.GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);
        async Task Until(Func<bool> done, string what, double seconds)
        {
            ulong end = Time.GetTicksMsec() + (ulong)(seconds * 1000);
            while (!done())
            {
                if (Time.GetTicksMsec() > end) throw new TimeoutException("waited in vain for " + what + "; " + string.Join(" | ", app.World?.Gameplay?.Chat.Texts.TakeLast(6) ?? []));
                await app.ToSignal(app.GetTree(), SceneTree.SignalName.ProcessFrame);
            }
        }
        if (OS.GetEnvironment("CAMP_CHECK_COPIES_FLAGS") != "1") Rules(Check);
        if (OS.GetEnvironment("CAMP_CHECK_COPIES") == "ways") { await Ways(app, Check, Until, Wait); return passed; }
        if (OS.GetEnvironment("CAMP_CHECK_COPIES_FLAGS") == "1")
        {
            foreach (var gate in Prepared(app.World!).Where(g => CopyFlagChecks.Planes.Contains(g.Key)).ToList()) await new CopyFlagChecks(app, Check, Until, Wait).Run(gate);
            return passed;
        }
        foreach (var gate in Prepared(app.World!).ToList())
        {
            GD.Print($"COPIES -- {gate.Name}, {gate.Bosses.Length} bosses");
            if (gate.Key == RaidGates.Egg) { await Arena(app, gate, Check, Until, Wait); continue; }
            if (gate.Whole) { await Zone(app, gate, Check, Until, Wait); continue; }
            GameplaySession Game() => app.World!.Gameplay!;
            async Task Arrive(string place) => await Until(() => app.World is { Gameplay: not null } w && w.Place == place && !app.Entering, "the way to " + place, 90);
            bool asked = false;
            async Task Outside()
            {
                await app.TravelAsync(app.World!, gate.Out.Zone, gate.Out);
                await Arrive(gate.Out.Zone);
                Game().Character.DebugUnkillable = true;
                if (Game().Character.Level < 50) Game().Character.SetLevel(50);
                // It may have stayed on a corpse.
                if (asked && !Game().CarriesForTest(gate.Item)) Game().Character.Inventory.Grant(CampCheck.Game.Items.DroppedItems.FindId(gate.Item)!);
                if (gate.Item != 0 && !asked)
                {
                    asked = true;
                    Game().AskForCopy(gate);
                    await Wait(.3);
                    Check(!app.Entering && Game().Chat.Texts.Last().StartsWith("Somebody has to carry"), Game().Chat.Texts.Last());
                    Game().Character.Inventory.Grant(CampCheck.Game.Items.DroppedItems.FindId(gate.Item)!);
                    Check(Game().CarriesForTest(gate.Item), "the key is there");
                }
                Game().Character.RestoreAll();
                await Wait(1);
            }
            async Task<string> Enter()
            {
                Game().AskForCopy(gate);
                await Until(() => app.World is { Gameplay: not null, Copy: not null } && !app.Entering, "the way into the copy", 90);
                await Wait(.5);
                return app.World!.Place;
            }
            await Outside();
            var feet = app.World!.Player!.GlobalPosition;
            Check(app.World.Landing(gate.Out) is var (spot, _) && feet.DistanceTo(spot) < 2.5f, $"there is ground in front of the entrance ({feet})");
            bool open = false;
            Check(Game().ComeToGate(gate, () => open = true) && Game().Gate.Visible && Game().Gate.TitleForTest == gate.Name, "the entrance asks where to: " + Game().Gate.DetailForTest);
            Game().Gate.OpenForTest.EmitSignal(BaseButton.SignalName.Pressed);
            Check(open && !Game().Gate.Visible, "the open world is as it always was");
            if (gate.Crystal != null) Check(Game().CrystalsForTest.Any(c => c.DistanceTo(feet) < 8f), "the crystal is in reach");
            Game().ComeToGate(gate, null);
            app.World.Player.TeleportTo(feet + new Vector3(20, 0, 0));
            await Wait(.3);
            Check(!Game().Gate.Visible, "the question goes when the player does");
            app.World.Player.TeleportTo(feet);

            Check(Game().Content.Npcs.All(n => !n.Def.Grown), "nobody is stronger in the open world");
            // With a group of test players.
            Game().ChatInput("/bot 3");
            await Until(() => Game().TestPlayers.Count() == 3, "test players", 20);
            Game().ComeToGate(gate, null);
            int before = Game().Content.Npcs.Count;
            Game().Gate.PrivateForTest.EmitSignal(BaseButton.SignalName.Pressed);
            await Until(() => app.World is { Gameplay: not null, Copy: not null } && !app.Entering, "the way into the copy", 90);
            string place = app.World!.Place;
            await Wait(1);
            Check(ZoneCopy.GateOf(place) == gate && app.World.ZoneCode == gate.Zone && app.World.Gate == gate, "a private copy is another place in the same zone: " + place);
            Check(Game().Content.Npcs.All(n => gate.Bosses.Contains(n.Def.NpcTypeId) || gate.Keep.Contains(n.Def.NpcTypeId)), $"only its bosses are there ({string.Join(", ", Game().Content.Npcs.Select(n => n.Name).Take(6))}, outside {before})");
            Check(gate.First.All(b => Game().IsAliveHere(b)), "all of them live" + (gate.Keep.Length > 0 ? $", with {Game().Content.Npcs.Count(n => n.IsAlive && gate.Keep.Contains(n.Def.NpcTypeId))} others who take part" : ""));
            Check(Game().TestPlayers.Count() == 3, "the test players came along");
            Game().ChatInput("/bot clear");
            var stands = app.World.Player!.GlobalPosition;
            Check(app.World.Landing(gate.In) is var (inside, _) && stands.DistanceTo(inside) < 2.5f, $"the player stands inside ({stands})");
            var near = Game().Content.Npcs.Where(n => n.IsAlive && (gate.Bosses.Contains(n.Def.NpcTypeId) || gate.Keep.Contains(n.Def.NpcTypeId))).MinBy(n => At(n).DistanceTo(stands))!;
            await Wait(5);
            Check(!gate.Bosses.Any(Game().FightsHere), $"nobody attacks, {near.Name} is {At(near).DistanceTo(stands):0} m away");
            if (gate.WakeUnits > 0) await Line(app, gate, near, Check, Wait);

            // Death: outside again, and back into the same copy.
            Game().Character.DebugUnkillable = false;
            Game().Character.TakeDamage(1_000_000);
            await Until(() => app.World is { Gameplay: { } g, Copy: null } && g.Character.IsAlive && !app.Entering, "the bind point", 60);
            Check(Game().Graves.All.Any(c => c.Zone == place), "the corpse lies in the copy");
            Check(Game().Graves.All.All(c => !Game().IsHere(c)), "and not outside");
            await Outside();
            Check(await Enter() == place, "the entrance leads back into the same copy");
            Check(Game().Graves.All.Any(Game().IsHere), "where the corpse is");
            Check(gate.First.All(Game().IsAliveHere) && !gate.Bosses.Any(Game().FightsHere) && Bosses(Game(), gate).All(n => Game().MobOf(n) is not { } m || m.Hp == m.MaxHp), "the bosses have calmed down");
            Game().Character.DebugUnkillable = true;

            // Victory.
            foreach (int boss in gate.Bosses)
            {
                if (gate.Later.FirstOrDefault(s => s.Boss == boss) is { } stage)
                {
                    foreach (var helper in Game().Content.Npcs.Where(n => n.IsAlive && n.Def.NpcTypeId == stage.After).ToList())
                    {
                        app.World.Player!.TeleportTo(At(helper) + new Vector3(12, 1, 0));
                        await Until(() => Game().MobOf(helper) != null, helper.Name, 10);
                        Game().Combat.DebugKill(Game().MobOf(helper)!);
                        await Until(() => !helper.IsAlive, "its end", 10);
                    }
                    if (stage.After == 0) Game().BringStage(stage);
                    if (gate.Key == "shei")
                    {
                        // Whoever dies between two bosses finds the next one there.
                        Game().ComeToGate(gate, null);
                        await Arrive(gate.Out.Zone);
                        Check(await Enter() == place, "back between two bosses");
                        Game().Character.DebugUnkillable = true;
                    }
                    await Until(() => Game().IsAliveHere(boss), "the next boss " + boss, 260);
                    Check(true, Game().Content.Npcs.First(n => n.IsAlive && n.Def.NpcTypeId == boss).Name + " comes");
                    if (gate.Key == "shei")
                    {
                        await Wait(3);
                        Check(!Game().FightsHere(boss) && Game().Character.IsAlive, "and leaves whoever comes back in alone at first");
                    }
                }
                var npc = Bosses(Game(), gate).First(n => n.IsAlive && n.Def.NpcTypeId == boss);
                app.World.Player!.TeleportTo(At(npc) + new Vector3(12, 1, 0));
                await Until(() => Game().MobOf(npc) != null, npc.Name, 10);
                Game().Combat.DebugKill(Game().MobOf(npc)!);
                await Until(() => !npc.IsAlive, "its end", 10);
            }
            Check(gate.Bosses.All(Game().RaidWaits.ContainsKey), "the character has to wait for the next time");
            await Window(Game(), gate, Check, Wait);
            bool loot = Game().Loot.Pending.Count > 0;
            Check(loot || gate.Key is "ganak" or "grieg", loot ? "the loot is there" : "he had nothing with him");
            await Wait(1);
            Check(!gate.Bosses.Any(Game().IsAliveHere), "no boss comes back");
            var saved = CharacterSave.Read(CharacterSave.DirectoryPath).First(s => s.Draft.Name == Game().Character.Name);
            Check(saved.Zone == gate.Out.Zone || !ZoneCopy.Is(saved.Zone), "whoever logs out in there comes back outside");
            Check(Game().ComeToGate(gate, null), "the same entrance leads out");
            await Arrive(gate.Out.Zone);
            await Wait(1);
            Check(app.World!.Landing(gate.Out) is var (again, _) && app.World.Player!.GlobalPosition.DistanceTo(again) < 2.5f, $"back in front of it ({app.World.Player!.GlobalPosition})");
            Check(gate.Whole || Math.Abs(Game().Content.Npcs.Count - before) < 5, "the open world is unchanged");
            Check(Game().Loot.Pending.Count == 0, "the loot of the copy is not here");
            Check(await Enter() == place && Game().Loot.Pending.Count > 0 == loot && !gate.Bosses.Any(Game().IsAliveHere), "whoever forgot the loot can go back for it");
            Game().ComeToGate(gate, null);
            await Arrive(gate.Out.Zone);

            // Half an hour later.
            foreach (string file in Directory.GetFiles(WorldSave.DirectoryPath, place + ".json*")) File.SetLastWriteTimeUtc(file, DateTime.UtcNow.AddMinutes(-31));
            await app.TravelAsync(app.World!, Elsewhere(app.World!, gate), null);
            await Wait(1);
            Check(File.Exists(Path.Combine(WorldSave.DirectoryPath, place + ".json")), "a copy that nobody has been in for half an hour is kept, because the player is locked to it");
            await Outside();
            Game().ComeToGate(gate, null);
            Check(Game().Gate.ChoicesForTest is [{ Pick: CopyPick.Own, Open: true }] && Game().Gate.DetailForTest.Contains(RaidCopies.When(RaidCopies.LockedUntil(gate, Game().RaidWaits))), $"the entrance offers it alone: {Game().Gate.PrivateForTest.Text}. {Game().Gate.DetailForTest}");
            Check(await Enter() == place && !gate.Bosses.Any(Game().IsAliveHere) && Game().Graves.All.Any(Game().IsHere), "nobody has come back to life in it, and the corpse is still there");
            Game().ComeToGate(gate, null);
            await Arrive(gate.Out.Zone);

            // Three days later.
            foreach (int boss in gate.Bosses.Append(gate.Visit)) Game().RaidWaits.Remove(boss);
            foreach (string file in Directory.GetFiles(WorldSave.DirectoryPath, place + ".json*"))
            {
                File.WriteAllText(file, System.Text.RegularExpressions.Regex.Replace(File.ReadAllText(file), "\"KeptUntilMs\":\\d+", "\"KeptUntilMs\":1"));
                File.SetLastWriteTimeUtc(file, DateTime.UtcNow.AddMinutes(-31));
            }
            await app.TravelAsync(app.World!, Elsewhere(app.World!, gate), null);
            await Wait(1);
            Check(!File.Exists(Path.Combine(WorldSave.DirectoryPath, place + ".json")), "after the lockout it is gone");
            Check(Game().Graves.All.Any() && Game().Graves.All.All(c => !ZoneCopy.Is(c.Zone)), "its corpses are outside");
            await Outside();
            Check(Game().Graves.All.Where(Game().IsHere).Any(c => new Vector3(c.X, c.Y, c.Z).DistanceTo(app.World!.Player!.GlobalPosition) < 6f), "in front of the entrance");
            foreach (var c in Game().Graves.All.ToList()) Game().Graves.Remove(c);
            Game().RaidWaits[gate.Bosses[0]] = RaidCopies.Until(72);
            Game().AskForCopy(gate);
            await Wait(1);
            Check(app.World!.Copy == null && Game().Chat.Texts.TakeLast(12).Any(t => t.Contains("You are locked out of")), "a lockout without its copy lets nobody in: " + Game().Chat.Texts.Last());
            Game().RaidWaits.Remove(gate.Bosses[0]);
            Check(await Enter() != place && gate.First.All(Game().IsAliveHere), "after the wait there is a new one");
            // What a later boss still needs stays away.
            if (gate.Later.Length > 0) continue;
            var risen = Bosses(Game(), gate).First(n => n.IsAlive);
            app.World!.Player!.TeleportTo(At(risen) + new Vector3(12, 1, 0));
            await Until(() => Game().MobOf(risen) != null, risen.Name, 10);
            Game().Combat.DebugKill(Game().MobOf(risen)!);
            await Until(() => !risen.IsAlive && Game().Fallen.Count == 1, "its end", 10);
            Game().Repopulate();
            Check(risen.IsAlive && Game().Fallen.Count == 0 && Game().RaidWaits.ContainsKey(risen.Def.NpcTypeId), "/repop brings the boss back, and the lockout stays");
            Game().RaidWaits.Clear();
        }
        return passed;
    }

    /// <summary>The egg in the Arena, which has a fight of its own.</summary>
    /// <summary>
    /// The flame in Oasis and the wind in East Freeport, and the level that the older planes ask for. CAMP_CHECK_COPIES=ways. It needs the real
    /// oasis, freporte, hateplane and airplane. With a window it also takes pictures of the wind.
    /// </summary>
    private static async Task Ways(CampCheckApp app, Action<bool, string> check, Func<Func<bool>, string, double, Task> until, Func<double, Task> wait)
    {
        GameplaySession Game() => app.World!.Gameplay!;
        async Task Arrive(Func<WorldSession, bool> there, string what)
        {
            await until(() => app.World is { Gameplay: not null } w && there(w) && !app.Entering, what, 90);
            await wait(1);
            Game().Character.DebugUnkillable = true;
        }
        // Frames that nobody looks at take almost all of the time where there is no graphics card. Look() draws what it needs.
        RenderingServer.RenderLoopEnabled = false;
        GameplaySession.SendsOutForTest = true;
        string[] only = OS.GetEnvironment("CAMP_CHECK_WAYS").Split(',', StringSplitOptions.RemoveEmptyEntries);
        foreach (var way in ZoneExits.Portals.Where(p => p.AtOnce && (only.Length == 0 || only.Contains(p.Zone))))
        {
            var gate = RaidGates.ByZone(way.To.To)!;
            // Beside it, as somebody stands or swims who has come there on their own.
            bool wet = way.Zone == "freporte";
            async Task Come(int level)
            {
                await app.TravelAsync(app.World!, way.Zone, new SpellDestination(way.Zone, way.At[0] - way.Reach - (wet ? 25 : 7), way.At[1] - (wet ? 0 : 7), way.At[2] + 1, 128));
                await Arrive(w => w.Place == way.Zone, "the way to " + way.Zone);
                Game().Character.SetLevel(level);
                Game().Character.RestoreAll();
            }
            // Step by step, through the real check of the zone lines.
            async Task Walk()
            {
                var body = app.World!.Player!;
                Vector3 from = body.GlobalPosition, to = app.World.Places!.ToWorld(way.At[0] - way.Reach * .5f, way.At[1], way.At[2] + 1);
                for (int i = 1; i <= 30 && app.World is { } w && w.Place == way.Zone && !app.Entering && !Game().Gate.Visible; i++)
                {
                    body.TeleportTo(from.Lerp(to, i / 30f), "check");
                    await wait(.05);
                }
                await wait(.3);
            }
            await Come(45);
            var stands = app.World!.Player!.GlobalPosition;
            check(!Game().Gate.Visible && app.World.Place == way.Zone, $"nothing happens beside the way to {way.Name} ({stands})");
            if (wet) await Look(app, wait, check);
            if (OS.GetEnvironment("CAMP_CHECK_WAYS_PICTURES") == "1") continue;
            await Walk();
            check(!Game().Gate.Visible && !app.Entering && app.World!.Place == way.Zone, $"level 45 stays in {way.Zone}");
            Game().Teleported(way.To.From(0, 0, 0, 0));
            await wait(.5);
            check(!Game().Gate.Visible && !app.Entering && app.World!.Place == way.Zone, "no spell takes level 45 there either");
            Game().AskForCopy(gate);
            await wait(1);
            check(!app.Entering && app.World!.Place == way.Zone, "nor a private copy");
            if (Game().Online is { } net)
            {
                // Past the game's own rule. The server has one too.
                await wait(2);
                int heard = Game().Chat.Texts.Count(t => t.Contains("You must be level 46"));
                net.Tell(Msg.CopyAsk, w => { w.Write(gate.Key); w.Write(true); w.Write((byte)CopyPick.Any); });
                await wait(1.5);
                check(!app.Entering && Game().Chat.Texts.Count(t => t.Contains("You must be level 46")) > heard, "the server says the same");
            }
            Game().Character.SetLevel(46);
            app.World!.Player!.TeleportTo(stands, "check");
            await wait(.3);
            await Walk();
            await until(() => Game().Gate.ChoicesForTest.Count > 0, "the private copies", 5);
            check(Game().Gate.Visible && Game().Gate.TitleForTest == gate.Name, $"level 46 is asked where to: {Game().Gate.TitleForTest}, {Game().Gate.PrivateForTest.Text}");
            Game().Gate.OpenForTest.EmitSignal(BaseButton.SignalName.Pressed);
            await Arrive(w => w.Place == way.To.To, "the open world of " + way.Name);
            var landed = app.World!.Player!.GlobalPosition;
            check(app.World.Landing(way.To.From(0, 0, 0, 0)) is var (spot, _) && landed.DistanceTo(spot) < 3f, $"the way ends where the wizards' does ({landed})");

            await Come(46);
            if (!wet)
            {
                Game().ChatInput("/bot 2");
                await until(() => Game().TestPlayers.Count() == 2, "test players", 20);
                int nth = 0;
                foreach (var (_, state) in Game().TestPlayers.ToList()) state.SetLevel(nth++ == 0 ? 45 : 46);
            }
            await Walk();
            Game().Gate.PrivateForTest.EmitSignal(BaseButton.SignalName.Pressed);
            await Arrive(w => ZoneCopy.GateOf(w.Place) == gate, "a private copy of " + way.Name);
            check(app.World!.Copy != null, "and to a private copy: " + app.World.Place);
            if (!wet)
            {
                await wait(2);
                check(Game().TestPlayers.Count() == 1 && Game().TestPlayers.First().State.Level == 46, "of two test players the one of level 45 stays behind");
                Game().ChatInput("/bot clear");
            }
            string left = app.World.Place;
            bool closed = false;
            if (gate.FallsOut)
            {
                check(!Game().CrystalsForTest.Any(), "no crystal stands in it");
                Game().ChatInput("/bot 2");
                await until(() => Game().TestPlayers.Count() == 2, "test players", 20);
                // Off the edge of the first island, and the rest is falling.
                var edge = app.World.Player!.GlobalPosition;
                Vector3? air = null;
                for (int i = 0; i < 32 && air == null; i++)
                    foreach (float far in new[] { 80f, 120f, 160f })
                    {
                        var at = edge + new Vector3(MathF.Cos(i * MathF.Tau / 32), 0f, MathF.Sin(i * MathF.Tau / 32)) * far;
                        if (float.IsNaN(app.World.ClosestFloor(at.X, at.Z, at.Y, 400f, float.NaN)) && app.World.Regions!.LineAt(at + Vector3.Down * 400) is null or { Exit: not null }) air ??= at;
                    }
                check(air != null, $"there is open air beside the island ({air})");
                Game().Character.DebugUnkillable = false;
                app.World.Player.TeleportTo(air ?? edge, "check");
            }
            else Game().UseCrystal(gate);
            await Arrive(w => w.Place == gate.Out.Zone, "the way out");
            Game().CopyClosed += place => closed |= place == left;
            await wait(1.5);
            var outside = app.World!.Player!.GlobalPosition;
            if (gate.FallsOut)
            {
                check(app.World.Copy == null && !Game().Gate.Visible, $"falling off leads out of the copy to {app.World.Place} ({outside})");
                await until(() => Game().TestPlayers.Count() == 2, "the test players to come along", 10);
                Game().ChatInput("/bot clear");
                if (Game().Online != null)
                {
                    await until(() => closed, "the empty copy to close", 40);
                    check(closed, "the server closes the copy after everybody has fallen out of it");
                }
            }
            else check(app.World.Landing(gate.Out) is var (foot, _) && outside.DistanceTo(foot) < 2.5f && !Game().Gate.Visible, $"its crystal leads back beside the entrance ({outside})");

            // As after a login: the character is simply there.
            Game().Character.SetLevel(45);
            await app.TravelAsync(app.World!, way.To.To, way.To.From(0, 0, 0, 0));
            await Arrive(w => w.Place == gate.Out.Zone, "the way out for level 45");
            check(Game().Character.Level == 45, "level 45 that wakes up there finds itself outside");
        }
    }

    /// <summary>Pictures of the wind over the lone rock.</summary>
    private static async Task Look(CampCheckApp app, Func<double, Task> wait, Action<bool, string> check)
    {
        var world = app.World!;
        var wind = world.Zone.GetNodeOrNull<Node3D>(SkyDraft.Name);
        check(wind != null, "wind rises over the rock");
        if (wind == null || DisplayServer.GetName().Equals("headless", StringComparison.OrdinalIgnoreCase)) return;
        var game = world.Gameplay!;
        foreach (var layer in game.FindChildren("*", "CanvasLayer", true, false).OfType<CanvasLayer>()) layer.Hide();
        world.Hud.Hide();
        game.ActionBar.Hide();
        game.Chat.Hide();
        var camera = new Camera3D { Fov = 70, Far = 1800 };
        game.AddChild(camera);
        camera.MakeCurrent();
        var foot = wind.GlobalPosition;
        string folder = ProjectSettings.GlobalizePath("res://BenchmarkResults/visual");
        Directory.CreateDirectory(folder);
        foreach (var (name, eye, look, hour) in new[]
        {
            ("day", new Vector3(30, 4, 34), new Vector3(0, 13, 0), 12.0), ("near", new Vector3(12, 2.2f, 10), new Vector3(0, 8, 0), 12.0), ("far", new Vector3(-20, 14, 150), new Vector3(0, 25, 0), 12.0),
            ("inside", new Vector3(3, 2, 5), new Vector3(0, 20, -2), 12.0), ("night", new Vector3(30, 4, 34), new Vector3(0, 13, 0), 0.0),
        })
        {
            GameClock.SkipTo(hour);
            camera.GlobalPosition = foot + eye;
            camera.LookAt(foot + look);
            await wait(1.5);
            RenderingServer.RenderLoopEnabled = true;
            for (int i = 0; i < 4; i++) await app.ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
            RenderingServer.RenderLoopEnabled = false;
            using var image = app.GetViewport().GetTexture().GetImage();
            image.SaveJpg(Path.Combine(folder, $"updraft-{name}.jpg"), .92f);
        }
        camera.QueueFree();
        world.CameraRig.Camera.MakeCurrent();
    }

    private static async Task Arena(CampCheckApp app, RaidGate gate, Action<bool, string> check, Func<Func<bool>, string, double, Task> until, Func<double, Task> wait)
    {
        GameplaySession Game() => app.World!.Gameplay!;
        async Task Arrive(Func<WorldSession, bool> there, string what)
        {
            await until(() => app.World is { Gameplay: not null } w && there(w) && !app.Entering, what, 90);
            Game().Character.DebugUnkillable = true;
            await wait(.5);
        }
        await app.TravelAsync(app.World!, gate.Out.Zone, gate.Out);
        await Arrive(w => w.Place == "arena", "the Arena");
        Game().ComeToEgg();
        check(!Game().Gate.Visible && Game().DragonFight!.Phase == ArenaPhase.Quiet, "the egg offers nothing to somebody who has not beaten both");
        foreach (var d in ArenaFight.Both) ArenaFight.Note(Game().QuestRecord.Memory, d.Type);
        Game().ComeToEgg();
        check(Game().Gate.Visible, "to others it offers a private Arena: " + Game().Gate.DetailForTest);
        Game().Gate.PrivateForTest.EmitSignal(BaseButton.SignalName.Pressed);
        await Arrive(w => w.Copy != null, "the private Arena");
        Game().ComeToEgg();
        check(!Game().Gate.Visible && Game().DragonFight!.Phase == ArenaPhase.Arriving, "in there it calls them at once");
        check(Game().CrystalsForTest.Count() == 1 && Game().CrystalsForTest.First().DistanceTo(Game().EggAt) >= 5f, "a crystal leads out before the victory too");
        await until(() => Game().FightsHere(RaidGates.BothDragons), "the dragons", 60);
        foreach (var d in ArenaFight.Both)
        {
            var npc = Game().Content.FindNpc(d.Id)!;
            await until(() => Game().MobOf(npc) != null, d.Name, 10);
            Game().Combat.DebugKill(Game().MobOf(npc)!);
            await wait(.5);
        }
        await until(() => Game().RaidWaits.ContainsKey(RaidGates.BothDragons), "the end of the fight", 20);
        double hours = (Game().RaidWaits[RaidGates.BothDragons] - DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()) / 3_600_000.0;
        check(hours is > 69.9 and <= 70 && Game().RaidWaits.Count == 1, $"the player waits {hours:0.0} hours, and not for the lairs");
        await Window(Game(), gate, check, wait);
        app.World!.Player!.SetDebugMovement(true, true);
        app.World.Player.TeleportTo(Game().EggAt + new Vector3(3, .3f, 3));
        await wait(.2);
        Game().ComeToEgg();
        await Arrive(w => w.Copy == null, "the way out");
        check(!Game().CrystalsForTest.Any(), "the open world's Arena has no crystal");
        check(!Game().DragonFight!.Rests, "the egg of the open world does not rest");
    }

    /// <summary>Nagafen, Vox and the dragons of the open land notice nobody before they have crossed a line.</summary>
    private static async Task Line(CampCheckApp app, RaidGate gate, SpawnedNpc near, Action<bool, string> check, Func<double, Task> wait)
    {
        GameplaySession Game() => app.World!.Gameplay!;
            // On its own ground and in its sight, whichever way that is.
            Vector3 On(float meters)
            {
                for (int i = 0; i < 72; i++)
                {
                    var at = At(near) + new Vector3(MathF.Cos(i * MathF.Tau / 72), 0, MathF.Sin(i * MathF.Tau / 72)) * meters;
                    at.Y = app.World!.ClosestFloor(at.X, at.Z, At(near).Y + 1f, 6f, float.NaN) + .1f;
                    if (float.IsFinite(at.Y) && Game().HasLineOfSight(near, at)) return at;
                }
                GD.Print($"COPIES      no ground in its sight at {meters:0} m");
                return app.World!.Player!.GlobalPosition;
            }
            float line = gate.WakeUnits * .3048f;
            app.World!.Player!.TeleportTo(On(line + 3f));
            await wait(3);
            check(!gate.Bosses.Any(Game().FightsHere), $"nor {line + 3f:0} m from it");
            if (Game().MobOf(near) is { AttacksOnSight: false }) check(true, $"{near.Name} has nothing against this character and waits for the first blow");
            else
            {
                // A boss is afraid of nobody, however far above its level. In debug mode Nagafen and Vox do not send such players away.
                int level = Game().Character.Level;
                Game().Character.SetLevel(65);
                Game().Escape.SetDebugEnabled(true);
                // Those who roam walk on in the meantime.
                for (int i = 0; i < 6 && !gate.Bosses.Any(Game().FightsHere); i++)
                {
                    app.World!.Player!.TeleportTo(On(line - 4f));
                    await wait(2.5);
                }
                check(gate.Bosses.Any(Game().FightsHere), $"but closer than {line:0} m it does, also against level 65");
                Game().Escape.SetDebugEnabled(false);
                Game().Character.SetLevel(level);
            }
    }

    /// <summary>A dungeon or a whole raid zone. It may be a stand-in, because nobody has to walk anywhere.</summary>
    private static async Task Zone(CampCheckApp app, RaidGate gate, Action<bool, string> check, Func<Func<bool>, string, double, Task> until, Func<double, Task> wait)
    {
        GameplaySession Game() => app.World!.Gameplay!;
        async Task Arrive(Func<WorldSession, bool> there, string what)
        {
            await until(() =>
            {
                // On a stand-in's ground a whole zone may come at once.
                if (app.World is { Gameplay: { } g }) g.Character.DebugUnkillable = true;
                return app.World is { Gameplay: not null } w && there(w) && !app.Entering;
            }, what, 90);
            Game().Character.RestoreAll();
            // The stand-ins have places without a floor.
            app.World!.Player!.SetDebugMovement(true, true);
            await wait(.5);
        }
        var door = gate.In with { X = gate.In.X + 40 };
        async Task Outside()
        {
            await app.TravelAsync(app.World!, gate.Out.Zone, gate.Out);
            await Arrive(w => w.Place == gate.Out.Zone, "the zone in front");
            // Whoever wants to go to such a place is strong enough, and Kunark and its followers are open.
            PlaneAccess.SetAll(Game().QuestRecord.Memory, true);
            Game().Character.SetLevel(65);
        }
        await Outside();
        check(Game().Travel(door, onFoot: true) && Game().Gate.Visible && app.World!.Place == gate.Out.Zone, "the way in asks where to: " + Game().Gate.DetailForTest);
        check(!gate.Locks || Game().Gate.DetailForTest.Contains("locks you to it for 12 hours"), "and says beforehand what that means");
        Game().Gate.OpenForTest.EmitSignal(BaseButton.SignalName.Pressed);
        await Arrive(w => w.Place == gate.Zone, "the open world's zone");
        int all = Game().Content.Npcs.Count(n => n.Def.Point != null);
        await Outside();
        var ground = app.World!.Player!.GlobalPosition;
        bool company = float.IsFinite(app.World.ClosestFloor(ground.X, ground.Z, ground.Y, 4f, float.NaN));
        if (company)
        {
            Game().ChatInput("/bot 2");
            await until(() => Game().TestPlayers.Count() == 2, "test players", 20);
        }
        // The open dungeon is loaded while the player walks up to it, and used or dropped, as they choose.
        bool ahead = gate.IsDungeon && ZoneExits.Of(gate.Out.Zone).Any(e => e.Value.To == gate.Zone) && OS.GetEnvironment("CAMP_CHECK_COPIES_AHEAD") == "1" && app.World!.Landing(gate.Out) != null;
        if (ahead)
        {
            CampCheckApp.AheadInChecks = true;
            app.World!.Player!.TeleportTo(app.World.Landing(gate.Out) is var (front, _) ? front : app.World.Player.GlobalPosition);
            await until(() => app.AheadReady, "the open dungeon to be loaded ahead", 60);
        }
        Game().Travel(door, onFoot: true);
        Game().Gate.PrivateForTest.EmitSignal(BaseButton.SignalName.Pressed);
        await Arrive(w => w.Copy != null, "the copy");
        if (ahead) check(app.AheadForTest?.StartsWith(gate.Zone + " ") != true, "the open dungeon had been loaded ahead and is dropped");
        CampCheckApp.AheadInChecks = false;
        string place = app.World!.Place;
        GD.Print($"COPIES      {Game().Content.Npcs.Count} creatures, {all} outside");
        // A few places stay empty by chance, in some zones.
        check(ZoneCopy.GateOf(place) == gate && Math.Abs(Game().Content.Npcs.Count(n => n.Def.Point != null) - all - (gate.Brings != null ? 1 : 0)) <= 3, $"all {all} creatures of the zone are in the copy, with room for {gate.Most} players");
        long visit = Game().RaidWaits.GetValueOrDefault(gate.Visit);
        check((visit - DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()) / 3_600_000.0 is > 11.9 and <= 12 && Game().Chat.Texts.Any(t => t.Contains("You are locked to this private copy of " + gate.Name)), "the player is locked to it from now on for 12 hours: " + RaidCopies.When(visit));
        Game().Lockouts.Open();
        check(Game().Lockouts.RowsForTest.Any(r => r.Contains(gate.Name) && r.Contains("11 hr 5")), "the window of lockouts shows it: " + Game().Lockouts.RowsForTest.FirstOrDefault(r => r.Contains(gate.Name)));
        Game().Lockouts.Hide();
        foreach (var strong in Game().Content.Npcs.Where(n => RaidTuning.InCopy(gate.Key, n.Def.NpcTypeId) != null).GroupBy(n => n.Def.NpcTypeId).Select(g => g.First()))
        {
            var (now, plain, growth) = (strong.Def, new NpcDef().As(strong.Def.Creature!, strong.Def.Level), RaidTuning.InCopy(gate.Key, strong.Def.NpcTypeId)!.Value);
            check(Math.Abs(now.MaxHp - plain.MaxHp * growth.Health) <= 1 && Math.Abs(now.DamageMax - plain.DamageMax * growth.Blows) <= 1, $"{strong.Name} is a raid's foe here: {now.MaxHp} health, blows up to {now.DamageMax}, {plain.MaxHp} and {plain.DamageMax} in the open world");
        }
        check(!company || app.World.Landing(door) is not var (spot, _) || !float.IsFinite(app.World.ClosestFloor(spot.X, spot.Z, spot.Y, 4f, float.NaN)) || new Vector2(spot.X - app.World.Player!.GlobalPosition.X, spot.Z - app.World.Player.GlobalPosition.Z).Length() < 3f, "the player arrives where the way in leads");
        // They need ground, which a stand-in does not have everywhere.
        var feet = app.World.Player!.GlobalPosition;
        if (company && float.IsFinite(app.World.ClosestFloor(feet.X, feet.Z, feet.Y, 4f, float.NaN))) await until(() => Game().TestPlayers.Count() == 2, "the test players to come along", 10);
        Game().ChatInput("/bot clear");
        var boss = Bosses(Game(), gate).Where(n => n.IsAlive).OrderBy(n => n.Def.Level).FirstOrDefault();
        if (boss == null && gate.Bosses.Length > 0) GD.Print("COPIES      its bosses need the real water, or come from a script");
        // Lockouts of the zones before this one.
        foreach (int old in Game().RaidWaits.Keys.Except(gate.Bosses.Append(gate.Visit)).ToList()) Game().RaidWaits.Remove(old);
        int others = Bosses(Game(), gate).Count(n => n.IsAlive);
        var small = Game().Content.Npcs.First(n => n is { IsAlive: true, Def: { IsRaidBoss: false, Kind: NpcKind.Mob, Point.Event: null } } && !gate.Bosses.Contains(n.Def.NpcTypeId));
        // The Spiroc Guardian of the Plane of Sky comes back as long as his lord stands idle.
        bool Gone(SpawnedNpc npc) => !npc.IsAlive && (npc.RespawnTimer < 0f || npc.Def.NpcTypeId == 71013);
        foreach (var npc in new[] { small, boss }.OfType<SpawnedNpc>())
        {
            app.World.Player!.TeleportTo(At(npc) + new Vector3(6, 1, 0));
            await until(() => Game().MobOf(npc) != null, npc.Name, 10);
            Game().Combat.DebugKill(Game().MobOf(npc)!);
            await until(() => !npc.IsAlive, "its end", 10);
        }
        check(Game().RaidWaits.Keys.SequenceEqual(boss == null ? [gate.Visit] : [gate.Visit, boss.Def.NpcTypeId]) && Game().RaidWaits[gate.Visit] == visit && Gone(small) && (boss == null || Gone(boss)), $"nothing comes back, neither {boss?.Name ?? "a boss"} nor {small.Name}");
        if (boss != null) await Window(Game(), gate, check, wait);
        if (gate.FallsOut) check(!Game().CrystalsForTest.Any(), "no crystal stands there");
        else check(Game().CrystalsForTest.ToList() is [var exit] && app.World.Landing(gate.In) is var (arrival, _) && exit.DistanceTo(arrival) is > 2f and < 9f, $"a crystal stands where players arrive: {string.Join(" ", Game().CrystalsForTest)}, {app.World.Landing(gate.In)}");
        var window = Game().Gate;
        // Out of Lower Guk one comes into Upper Guk, which asks by itself.
        if (gate.Bosses.Length < 2 && RaidGates.ByZone(gate.Out.Zone) == null) check(Game().Travel(gate.Out, onFoot: true) && !window.Visible, "nobody is asked on the way out");
        else if (gate.FallsOut) { check(Game().Travel(ZoneExits.Of(gate.Zone)[0].From(0, 0, 0, 0), onFoot: true) && !window.Visible, "nobody is asked on the way out"); }
        else { Game().UseCrystal(gate); check(!window.Visible, "the crystal leads out without a question"); }
        await Arrive(w => w.Place == gate.Out.Zone, "the zone in front");
        foreach (string file in Directory.GetFiles(WorldSave.DirectoryPath, place + ".json*")) File.SetLastWriteTimeUtc(file, DateTime.UtcNow.AddMinutes(-31));
        Game().Travel(door);
        if (Game().Gate.ChoicesForTest.Count == 0) GD.Print($"COPIES      no choice: {Game().Gate.Visible}, {Game().Gate.DetailForTest}, {string.Join(" ", Directory.GetFiles(WorldSave.DirectoryPath).Select(Path.GetFileName))}, {place}, {string.Join(" ", Game().RaidPlaces)}, {string.Join(" | ", Game().Chat.Texts.TakeLast(5))}");
        check(Game().Gate.Visible && Game().Gate.ChoicesForTest is [{ Pick: CopyPick.Own }] && Game().Gate.DetailForTest.Contains("until"), $"a port asks too: {Game().Gate.PrivateForTest.Text}. {Game().Gate.DetailForTest}");
        Game().Gate.PrivateForTest.EmitSignal(BaseButton.SignalName.Pressed);
        await Arrive(w => w.Place == place, "the same copy");
        bool Still(SpawnedNpc npc) => Game().Content.Npcs.First(n => n.Id == npc.Id).IsAlive;
        check(!Still(small) && Game().RaidWaits[gate.Visit] == visit, small.Name + " is still dead there, and the 12 hours have not begun again");
        if (boss != null) GD.Print($"COPIES      raid bosses alive: {string.Join(", ", Bosses(Game(), gate).Where(n => n.IsAlive).Select(n => n.Name))}, {others} before");
        if (boss != null) check(!Game().IsAliveHere(boss.Def.NpcTypeId) && Bosses(Game(), gate).Count(n => n.IsAlive) == others - 1 + gate.Later.Count(l => l.After == boss.Def.NpcTypeId), $"{boss.Name} is still dead there, everybody else is still alive");
        if (RaidGates.Planes.Contains(gate.Key) || gate.Key == gate.Zone && gate.Bosses.Length is > 0 and < 10) await AllOfThem(app, gate, check, until, wait);
        // When the time is over the next copy is a new one, although the old one was left just now.
        if (gate.FallsOut) Game().Travel(gate.Out, onFoot: true); else Game().UseCrystal(gate);
        await Arrive(w => w.Place == gate.Out.Zone, "the zone in front");
        foreach (int old in Game().RaidWaits.Keys.ToList()) Game().RaidWaits[old] = 1;
        Game().Travel(door, onFoot: true);
        Game().Gate.PrivateForTest.EmitSignal(BaseButton.SignalName.Pressed);
        await Arrive(w => w.Copy != null, "the next copy");
        check(app.World!.Place != place && Still(small), "after the lockout there is a new copy, with everybody in it");
        if (gate.WakeUnits > 0)
        {
            var dragon = Game().Content.Npcs.First(n => n.IsAlive && n.Def.NpcTypeId == gate.Bosses[0]);
            await until(() => At(dragon) != default, dragon.Name, 5);
            await Line(app, gate, dragon, check, wait);
        }
        Game().RaidWaits.Clear();
    }

    /// <summary>Every boss of a plane falls in the one copy, also those whom a script brings.</summary>
    private static async Task AllOfThem(CampCheckApp app, RaidGate gate, Action<bool, string> check, Func<Func<bool>, string, double, Task> until, Func<double, Task> wait)
    {
        GameplaySession Game() => app.World!.Gameplay!;
        foreach (int boss in gate.Bosses.Where(b => !Game().RaidWaits.ContainsKey(b)))
        {
            if (gate.Later.FirstOrDefault(s => s.Boss == boss) is { } stage)
            {
                foreach (var helper in Game().Content.Npcs.Where(n => n.IsAlive && n.Def.NpcTypeId == stage.After).ToList())
                {
                    app.World!.Player!.TeleportTo(At(helper) + new Vector3(12, 1, 0));
                    await until(() => Game().MobOf(helper) != null, helper.Name, 10);
                    // Vallon's shadow gives way at half its health and does not die.
                    if (stage.After == 214316) Game().MobOf(helper)!.Hp = Game().MobOf(helper)!.MaxHp * 45 / 100;
                    else Game().Combat.DebugKill(Game().MobOf(helper)!);
                    await until(() => !helper.IsAlive, "its end", 10);
                }
                if (stage.After == 0) Game().BringStage(stage);
            }
            await until(() => Game().IsAliveHere(boss), RaidCopies.NameOf(gate, boss), 260);
            var npc = Bosses(Game(), gate).First(n => n.IsAlive && n.Def.NpcTypeId == boss);
            app.World!.Player!.TeleportTo(At(npc) + new Vector3(12, 1, 0));
            await until(() => Game().MobOf(npc) != null, npc.Name, 10);
            Game().Combat.DebugKill(Game().MobOf(npc)!);
            await until(() => Game().RaidWaits.ContainsKey(boss), "the wait", 20);
        }
        await wait(2);
        check(gate.Bosses.All(b => Game().RaidWaits.ContainsKey(b) && !Game().IsAliveHere(b)), $"all {gate.Bosses.Length} raid bosses fall in the same copy: {string.Join(", ", gate.Bosses.Select(b => RaidCopies.NameOf(gate, b)))}");
        check(RaidCopies.Lockouts(Game().RaidWaits).Count(l => l.Gate == gate) == 1, "and count as one lockout");
    }

    /// <summary>The window of lockouts shows every boss who has just fallen, how long it lasts, and the day and time.</summary>
    private static async Task Window(GameplaySession game, RaidGate gate, Action<bool, string> check, Func<double, Task> wait, bool told = true)
    {
        game.Lockouts.Hide();
        if (!game.Sheet.Visible) game.Sheet.Toggle();
        await wait(.2);
        var button = game.Sheet.FindChildren("*", "Button", true, false).OfType<Button>().First(b => b.Text == "Lockouts");
        button.EmitSignal(BaseButton.SignalName.Pressed);
        await wait(.2);
        var rows = game.Lockouts.RowsForTest.ToList();
        var fallen = RaidCopies.Lockouts(game.RaidWaits).Where(l => l.Gate == gate).ToList();
        check(game.Lockouts.Visible && fallen.Count > 0 && fallen.All(l => rows.Any(r => l.Bosses.All(b => r.Contains(RaidCopies.NameOf(gate, b))) && r.Contains("2 days 21 hr 5") && r.Contains(RaidCopies.When(l.Until)))),
            "the character sheet's button shows the lockout: " + rows.FirstOrDefault());
        check(fallen.All(l => (DateTimeOffset.FromUnixTimeMilliseconds(l.Until) - DateTimeOffset.UtcNow).TotalHours is > 69.8 and <= 70), "it ends 2 hours before the 3 days are over");
        if (told) check(game.Chat.Texts.Any(t => t.Contains("You are locked to that private copy") && t.Contains(RaidCopies.When(fallen[0].Until))), "the chat names the day and time as well");
        game.Lockouts.Hide();
        if (game.Sheet.Visible) game.Sheet.Toggle();
    }

    private static void Rules(Action<bool, string> check)
    {
        foreach (var gate in RaidGates.All)
        {
            string place = ZoneCopy.Make(gate);
            check(ZoneCopy.Is(place) && ZoneCopy.CodeOf(place) == gate.Zone && ZoneCopy.GateOf(place) == gate && ZoneCopy.Make(gate) != place && Math.Abs((DateTimeOffset.UtcNow - ZoneCopy.MadeAt(place)).TotalSeconds) < 5, $"{place} tells what it is");
            check(place.IndexOfAny(Path.GetInvalidFileNameChars()) < 0, "and can be a file");
            long now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            check(gate.Bosses.Append(gate.Visit).All(b => RaidGates.With(b) == gate) && gate.Out.Zone != gate.Zone == (gate.Whole && gate.Key != RaidGates.Egg) && gate.Most is 12 or 24, $"{gate.Name}, {gate.Bosses.Length} raid bosses, for {gate.Most}, out to {gate.Out}");
            check(RaidCopies.LockedUntil(gate, gate.Bosses.Append(gate.Visit).Select((b, i) => (b, i)).ToDictionary(b => b.b, b => now + 3_600_000 + b.i)) == now + 3_600_000 + gate.Bosses.Length && RaidCopies.LockedUntil(gate, gate.Bosses.ToDictionary(b => b, _ => now - 1)) == 0
                && RaidCopies.LockedUntil(gate, null) == 0, "a lockout lasts as long as that of the last boss");
        }
        check(RaidCopies.Real(168) == 166 && RaidCopies.Real(72) == 70 && RaidCopies.Real(24) == 22 && RaidCopies.Real(5) == 5 && RaidCopies.Real(0) == 0, "a lockout of a day or more ends 2 hours early");
        long later = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        check(ZoneCopy.GateOf("potorment~saryrn~6b3413aa0001") is { Key: "torment" } && ZoneCopy.GateOf("solrotower~jiva~6b3413aa0001") is { Key: "solusek" } && ZoneCopy.GateOf("podisease~grummus~6b3413aa0001") is { Whole: true },
            "a copy of a former lair belongs to its whole plane now");
        check(ZoneCopy.GateOf("soldungb~giants~6b3413aa0001") is { Key: "soldungb" } && ZoneCopy.GateOf("kael~war~6b3413aa0001") is { Key: "kael" }, "or to its dungeon");
        check(RaidGates.All.Select(g => g.Key).Distinct().Count() == RaidGates.All.Length && RaidGates.All.Select(g => g.Visit).Distinct().Count() == RaidGates.All.Length, "no two entrances share a name");
        check(RaidCopies.Lockouts(new Dictionary<int, long> { [207001] = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() + 3_600_000 }) is [{ Gate.Key: "torment" }], "and so does the lockout");
        var war = RaidGates.Of("kael")!;
        check(RaidCopies.Lockouts(new Dictionary<int, long> { [war.Bosses[0]] = later + 3_600_000, [war.Bosses[1]] = later + 7_200_000, [32040] = later + 60_000, [73057] = later - 1 }) is [{ Gate.Key: "soldungb" }, { Gate.Key: "kael" } both]
            && both.Bosses.Length == 2 && both.Until == later + 7_200_000, "bosses of one fight share a lockout, the first to end comes first, and old ones are gone");
        check(!ZoneCopy.Is("soldungb") && ZoneCopy.CodeOf("soldungb") == "soldungb" && ZoneCopy.GateOf("soldungb") == null, "a zone is no copy");
    }

    /// <summary>The server closes an empty copy after CAMPCHECK_COPY_SECONDS here.</summary>
    internal static async Task Online(CampCheckApp app, OnlineClient friend, string character, PlayerLook look, List<PlayerMove> moves, Action<string> tell, Func<string, bool> said, Action<bool, string> check, Func<Func<bool>, string, double, Task> until, Func<double, Task> wait, string files)
    {
        if (OS.GetEnvironment("CAMP_CHECK_COPIES") == "ways") { await Ways(app, check, until, wait); return; }
        var gate = Prepared(app.World!).First();
        GameplaySession Game() => app.World!.Gameplay!;
        (string Place, string Why)? answer = null;
        string gone = "", offer = "";
        Dictionary<int, long> waits = [];
        friend.Copied += (kind, r) =>
        {
            if (kind == Msg.CopyOpen) answer = (r.ReadString(), r.ReadString());
            else if (kind == Msg.CopyGone) gone = r.ReadString();
            else if (kind == Msg.RaidWaits && r.ReadInt64() > 0) waits = Enumerable.Range(0, r.ReadUInt16()).Select(_ => (r.ReadInt32(), r.ReadInt64())).ToDictionary(w => w.Item1, w => w.Item2);
        };
        friend.Partied += (kind, r) => { if (kind == Msg.PartyOffer) offer = r.ReadString(); };
        async Task<(string Place, string Why)> Ask(RaidGate? other = null)
        {
            answer = null;
            friend.Tell(Msg.CopyAsk, w => { w.Write((other ?? gate).Key); w.Write(true); w.Write((byte)CopyPick.Any); });
            await until(() => answer != null, "the server's answer", 10);
            return answer!.Value;
        }
        async Task Arrive(Func<WorldSession, bool> there, string what)
        {
            await until(() =>
            {
                // The way in front of most lairs is full of creatures.
                if (app.World is { Gameplay: { } g }) g.Character.DebugUnkillable = true;
                return app.World is { Gameplay: not null } w && there(w) && !app.Entering;
            }, what, 90);
            await until(() => Game().IsShared && Game().HasCreatures, "the server's creatures", 60);
            Game().Character.DebugUnkillable = true;
        }
        async Task Outside()
        {
            await app.TravelAsync(app.World!, gate.Out.Zone, gate.Out);
            await Arrive(w => w.Place == gate.Out.Zone, "the zone outside");
        }

        if (gate.Whole)
        {
            tell("expansions planes");
            await wait(.5);
            await Outside();
            // Nagafen and Vox send those above level 52 away.
            Game().Character.SetLevel(gate.WakeUnits > 0 ? 50 : 60);
            PlaneAccess.SetAll(Game().QuestRecord.Memory, true);
            Game().ChatInput("/invite " + look.Name);
            check(await friend.EnterAsync(character, gate.Out.Zone, look, Game().MoveNow()) == null, "the friend comes along");
            if (offer == "") { await wait(1); Game().ChatInput("/invite " + look.Name); }
            await until(() => offer != "", "the invitation", 5);
            friend.Tell(Msg.PartyAnswer, w => w.Write(true));
            await until(() => Game().Parties.Own?.Members.Count == 2, "the group", 5);
            if (OS.GetEnvironment("CAMP_CHECK_COPIES_FLAGS") == "1")
            {
                await new CopyFlagChecks(app, check, until, wait) { Friend = friend, FriendId = character, FriendLook = look, FriendAsks = g => Ask(g), Files = files }.Run(gate);
                return;
            }
            bool egg = gate.Key == RaidGates.Egg;
            if (egg)
            {
                foreach (var d in ArenaFight.Both) ArenaFight.Note(Game().QuestRecord.Memory, d.Type);
                Game().ComeToEgg();
            }
            else Game().Travel(gate.In, onFoot: true);
            await until(() => Game().Gate.ChoicesForTest.Count > 0, "the private copies", 5);
            check(Game().Gate.PrivateForTest.Text == "Open for your group", Game().Gate.PrivateForTest.Text);
            Game().Gate.PrivateForTest.EmitSignal(BaseButton.SignalName.Pressed);
            await Arrive(w => w.Copy != null, "the copy");
            string shared = app.World!.Place;
            app.World.Player!.SetDebugMovement(true, true);
            check((await Ask()).Place == shared && await friend.EnterAsync(character, shared, look, Game().MoveNow()) == null, "the friend is led into the same one: " + shared);
            await until(() => Game().OtherPlayers.Any(), "the two to see each other", 10);
            if (gate.Locks) await until(() => waits.ContainsKey(gate.Visit) && Game().RaidWaits.ContainsKey(gate.Visit), "the lockout for coming in", 10);
            if (gate.Zone == "fearplane" && app.World.Regions is { } fire && LavaChecks.Spots(app.World, fire.Burns).Count > 0)
            {
                await OnlineFireChecks.InFire(app, friend, moves, check, until, wait);
                app.World.Player.SetDebugMovement(true, true);
            }
            int expected = 0;
            if (egg)
            {
                app.World.Player.TeleportTo(Game().EggAt + new Vector3(3, .3f, 3));
                await wait(.5);
                Game().ComeToEgg();
                await until(() => ArenaFight.Both.All(d => Game().Content.FindNpc(d.Id) is { IsAlive: true }), "the dragons", 60);
                app.World.Player.TeleportTo(Game().RingMiddle + new Vector3(0, .5f, 12));
                await until(() => ArenaFight.Both.All(d => Game().MobOf(Game().Content.FindNpc(d.Id)!) != null), "both", 10);
                await wait(1.5);
                var both = ArenaFight.Both.Select(d => Game().Content.FindNpc(d.Id)!).ToArray();
                foreach (var npc in both) Game().Combat.DamageMob(Game().MobOf(npc)!, (int)(ArenaFight.Health * .985f), "a check");
                await until(() => both.All(n => Game().MobOf(n)!.Hp <= ArenaFight.Health * .02f), "both to be nearly beaten", 10);
                foreach (var npc in both)
                {
                    Game().Combat.DebugKill(Game().MobOf(npc)!);
                    await until(() => !npc.IsAlive, "a dragon's end", 10);
                }
                expected = RaidGates.BothDragons;
            }
            else
            {
                var weak = (gate.Bosses.Length > 0 ? Bosses(Game(), gate) : Game().Content.Npcs.Where(n => n.Def is { Kind: NpcKind.Mob, Point.Event: null })).Where(n => n.IsAlive).OrderBy(n => n.Def.Level).First();
                app.World.Player.TeleportTo(At(weak) + new Vector3(6, 1, 0));
                await until(() => Game().MobOf(weak) != null, weak.Name, 10);
                Game().Combat.DebugKill(Game().MobOf(weak)!);
                await until(() => !weak.IsAlive, "its end", 10);
                expected = gate.Bosses.Length > 0 ? weak.Def.NpcTypeId : 0;
            }
            int[] all = [.. new[] { gate.Locks ? gate.Visit : 0, expected }.Where(b => b != 0)];
            await until(() => all.All(b => waits.ContainsKey(b) && Game().RaidWaits.ContainsKey(b)), "word of the wait to both", 20);
            string Hours(int b) => $"{(waits[b] - DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()) / 3_600_000.0:0.0}";
            check(waits.Count == all.Length && Game().RaidWaits.Count == all.Length && all.All(b => Hours(b) == (b == gate.Visit ? "12.0" : "70.0")), $"both are locked to it, {string.Join(" and ", all.Select(Hours))} hours for coming in and for the victory");
            if (expected != 0) await Window(Game(), gate, check, wait);
            tell("load");
            var again = await Ask();
            check(again.Place == shared, "they are locked to it and may go back");
            if (egg)
            {
                app.World.Player.TeleportTo(Game().EggAt + new Vector3(3, .3f, 3));
                await wait(.5);
                Game().ComeToEgg();
            }
            else Game().UseCrystal(gate);
            await Arrive(w => w.Place == gate.Out.Zone, "the way out by the crystal");
            await wait(1);
            if (expected != 0) await Window(Game(), gate, check, wait, told: false);
            check(!egg || Game().DragonFight is { Phase: ArenaPhase.Quiet } fight && Game().Egg is { Awake: true } or null, "outside nothing has changed");
            return;
        }

        check((await Ask()).Why.Contains("not at that entrance"), "nobody opens a raid from somewhere else");
        tell("expansions planes");
        await wait(.5);
        await Outside();
        Game().Character.SetLevel(50);
        Game().Character.RestoreAll();
        check(await friend.EnterAsync(character, gate.Out.Zone, look, Game().MoveNow()) == null, "the friend comes to the entrance");
        await until(() => Game().OtherPlayers.Any(), "the two to see each other", 10);
        Game().BindHere();
        int before = Game().Content.Npcs.Count(n => n.IsAlive);

        Game().ComeToGate(gate, null);
        await until(() => Game().Gate.ChoicesForTest.Count > 0, "the private copies", 5);
        check(Game().Gate.PrivateForTest.Text == "Private", Game().Gate.PrivateForTest.Text);
        Game().Gate.PrivateForTest.EmitSignal(BaseButton.SignalName.Pressed);
        await Arrive(w => w.Copy != null, "the copy");
        string place = app.World!.Place;
        check(ZoneCopy.GateOf(place) == gate, "the server opens a copy: " + place);
        check(gate.Whole || Game().Content.Npcs.Where(n => n.IsAlive).All(n => gate.Bosses.Contains(n.Def.NpcTypeId) || gate.Keep.Contains(n.Def.NpcTypeId)), $"only the bosses are in it, {before} creatures outside");
        check(gate.First.All(Game().IsAliveHere), "alive");
        check(!Game().OtherPlayers.Any(), "the friend outside is not seen inside");
        check(await friend.EnterAsync(character, place, look, Game().MoveNow()) == RaidCopies.Parted, "a stranger who knows its name does not get in");
        check(await friend.EnterAsync(character, gate.Out.Zone, look, Game().MoveNow()) == null, "but goes on outside");
        var own = await Ask();
        check(own.Why == "" && own.Place != place, "without a group they get a copy of their own: " + own.Place);

        // As a group they come to the same one.
        Game().ChatInput("/invite " + look.Name);
        await until(() => offer != "", "the invitation", 5);
        friend.Tell(Msg.PartyAnswer, w => w.Write(true));
        await until(() => Game().Parties.Own?.Members.Count == 2, "the group", 5);
        check((await Ask()).Place == place, "a friend of the group is led into the same copy");
        // It loads for a moment.
        await wait(1);
        Vector3 inside = app.World.Player!.GlobalPosition;
        check(await friend.EnterAsync(character, place, look, Game().MoveNow()) == null, "and gets in");
        await until(() => Game().OtherPlayers.Any(), "the friend in the copy", 10);
        check(true, "the two see each other");
        await wait(4);
        check(!gate.Bosses.Any(Game().FightsHere), "nobody is attacked at the entrance");

        // The player dies in there. The friend stays, so that the copy does.
        var boss = Bosses(Game(), gate).First(n => n.IsAlive);
        Game().Character.DebugUnkillable = false;
        Game().Character.TakeDamage(1_000_000);
        await until(() => app.World is { Gameplay: { } g, Copy: null } && g.Character.IsAlive && !app.Entering, "the bind point", 60);
        await Outside();
        check(Game().Graves.All.Any(c => c.Zone == place), "the corpse stays in the copy");
        Game().AskForCopy(gate);
        await Arrive(w => w.Copy != null, "the copy again");
        check(app.World!.Place == place && Game().Graves.All.Any(Game().IsHere), "the entrance leads back to it");

        // Within the line, the boss attacks, and everybody who is there has to wait afterwards.
        boss = Bosses(Game(), gate).First(n => n.IsAlive && n.Def.NpcTypeId == boss.Def.NpcTypeId);
        for (int i = 0; i < 24 && !Game().FightsHere(boss.Def.NpcTypeId); i++)
        {
            // On ground that it can see.
            var spot = At(boss) + new Vector3(MathF.Cos(i * MathF.Tau / 8), 0, MathF.Sin(i * MathF.Tau / 8)) * (12f - i / 8 * 3f);
            spot.Y = app.World!.ClosestFloor(spot.X, spot.Z, At(boss).Y + 1f, 6f, float.NaN) + .1f;
            if (!float.IsFinite(spot.Y) || !Game().HasLineOfSight(boss, spot)) continue;
            app.World.Player!.TeleportTo(spot);
            await wait(2);
        }
        var foe = Game().MobOf(boss);
        if (RaidTuning.InCopy(gate.Key, boss.Def.NpcTypeId) is { } growth && foe != null)
        {
            var plain = new NpcDef().As(boss.Def.Creature!, boss.Def.Level);
            check(Math.Abs(boss.Def.MaxHp - plain.MaxHp * growth.Health) <= 1 && Math.Abs(foe.DamageMax - plain.DamageMax * growth.Blows) <= 1 && foe.SpellPower == growth.Blows,
                $"{boss.Name} is a raid's foe in the player's game as well: {boss.Def.MaxHp} health, blows up to {foe.DamageMax}, {plain.MaxHp} and {plain.DamageMax} in the open world");
        }
        // The statue of Rallos Zek notices from 0.3 m.
        if (foe is { AttacksOnSight: false } || boss.Def.AggroRangeMeters is > .1f and < 3f) check(true, $"{boss.Name} waits for the first blow");
        else check(Game().FightsHere(boss.Def.NpcTypeId), $"{boss.Name} attacks whoever comes near (notices from {boss.Def.AggroRangeMeters:0} m, player {At(boss).DistanceTo(app.World!.Player!.GlobalPosition):0.0} m away)");
        await wait(2);
        foreach (int type in gate.Bosses)
        {
            await until(() => Game().IsAliveHere(type), "the next boss " + type, 60);
            var npc = Bosses(Game(), gate).First(n => n.IsAlive && n.Def.NpcTypeId == type);
            await until(() => Game().MobOf(npc) != null, npc.Name, 10);
            Game().Combat.DebugKill(Game().MobOf(npc)!);
            await until(() => !npc.IsAlive, "its end", 10);
        }
        await until(() => gate.Bosses.All(b => Game().RaidWaits.ContainsKey(b) && waits.ContainsKey(b)), "word of the wait to both", 10);
        double hours = (waits[gate.Bosses[0]] - DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()) / 3_600_000.0;
        check(hours is > 69.9 and <= 70, $"both players wait {hours:0.0} hours");
        await Window(Game(), gate, check, wait);
        tell("zones");
        tell("load");
        tell("copies 1");
        await wait(1);
        check(said("(private)"), "the host sees the copies in the list of zones");

        // Out. The corpse is left behind.
        Game().ComeToGate(gate, null);
        await Arrive(w => w.Place == gate.Out.Zone, "the way out");
        check(Game().Content.Npcs.Count(n => n.IsAlive && gate.Bosses.Contains(n.Def.NpcTypeId)) > 0, "the bosses of the open world live");
        check(await friend.EnterAsync(character, gate.Out.Zone, look, Game().MoveNow()) == null, "the friend leaves too");
        await until(() => said("players are locked to it"), "the empty copy to sleep", 40);
        check(gone != place && (await Ask()).Place == place, "both are locked to it, so it is kept");
        Game().ComeToGate(gate, null);
        await until(() => Game().Gate.ChoicesForTest.Count > 0, "the private copies", 5);
        check(Game().Gate.ChoicesForTest is [{ Pick: CopyPick.Own, Kind: CopyKind.Group, Open: true, Inside: 0 }], Game().Gate.PrivateForTest.Text + ". " + Game().Gate.DetailForTest);
        Game().Gate.PrivateForTest.EmitSignal(BaseButton.SignalName.Pressed);
        await Arrive(w => w.Place == place, "the copy after its sleep");
        check(!gate.Bosses.Any(Game().IsAliveHere) && Game().Graves.All.Any(Game().IsHere), "nobody has come back to life in it, and the corpse is still there");
        Game().ComeToGate(gate, null);
        await Arrive(w => w.Place == gate.Out.Zone, "the way out");
        tell("raidwait clear");
        await until(() => waits.Count == 0 && Game().RaidWaits.Count == 0, "the host's mercy", 5);
        await until(() => gone == place, "the end of the empty copy", 40);
        await until(() => Game().Graves.All.Any() && Game().Graves.All.All(Game().IsHere), "the corpse to come out", 10);
        var lies = Game().Graves.All.First();
        check(new Vector3(lies.X, lies.Y, lies.Z).DistanceTo(app.World!.Player!.GlobalPosition) < 6f, "the corpse lies in front of the entrance");
        check(await friend.EnterAsync(character, place, look, Game().MoveNow()) == RaidCopies.Gone, "nobody gets into a closed copy");
        check(await friend.EnterAsync(character, gate.Out.Zone, look, Game().MoveNow()) == null, "the friend is outside");
        tell("raidwait 5");
        Game().AskForCopy(gate);
        await Arrive(w => w.Copy != null, "a new copy");
        check(app.World!.Place != place && gate.First.All(Game().IsAliveHere), "then there is a new one");
        friend.Tell(Msg.PartyAsk, w => { w.Write((byte)PartyAct.Leave); w.Write(""); w.Write(""); w.Write(0); });
        await wait(1);
        check((await Ask()).Why.Contains("no more private raids"), "the host can set a limit");
        tell("copies off");
        await wait(.5);
        check((await Ask()).Why == "", "and take it away");
    }
}
