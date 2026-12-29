using CampCheck.Game;
using CampCheck.Game.Content;
using CampCheck.Net;
using CampCheck.Player;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// The waves of the loaded zone: which waters have them, that they stay clear of everything solid, and that swimmers and small
/// boats ride them while their places on the calm water never move. CAMP_CHECK_FEEL_ONLY=waves with --zone; with a display also
/// pictures of clear weather, rain and storm.
/// </summary>
internal static class WaveChecks
{
    private static readonly (string Name, float Rough)[] Weathers = [("clear", Wind.Calm), ("rain", .6f), ("storm", 1f)];

    /// <summary>Two players swim in the Ocean of Tears on one server. CAMP_CHECK_ONLINE_ONLY=waves.</summary>
    internal static async Task Online(CampCheckApp app, OnlineClient friend, string character, PlayerLook look, Action<bool, string> check, Func<Func<bool>, string, double, Task> until, Func<double, Task> wait)
    {
        const string zone = "oot";
        await app.TravelAsync(app.World!, zone, null);
        var world = app.World!;
        var game = world.Gameplay!;
        var player = world.Player!;
        await until(() => game.IsShared && game.HasCreatures, "the zone from the server", 120);
        await until(() => world.Sea?.Map != null, "the waves", 30);
        var sea = world.Sea!;
        var at = sea.Map!.Waters[0].At;
        var spot = new Vector3(at.X, sea.Map.LevelAt(at.X, at.Y) - 1.2f, at.Y);
        SeaWaves.TestRough = 1f;
        PlayerMove? heard = null;
        friend.Moved += (_, move) => heard = move;
        player.TeleportTo(spot);
        PlayerMove Swims() => game.MoveNow() with { X = spot.X + 12f, Y = spot.Y, Z = spot.Z, State = (byte)AvatarAnimState.Swim };
        check(await friend.EnterAsync(character, zone, look, Swims()) == null, "the friend comes to the same sea");
        for (int i = 0; i < 20; i++) { friend.Move(Swims()); await wait(.1); }
        var other = game.OtherPlayers.Single();
        float low = 9f, high = -9f, off = 0f, sunk = 0f, own = 0f;
        for (int i = 0; i < 60; i++)
        {
            friend.Move(Swims());
            await wait(.1);
            (low, high) = (MathF.Min(low, other.WaveLift), MathF.Max(high, other.WaveLift));
            off = MathF.Max(off, MathF.Abs(other.WaveLift - sea.LiftOf(new(other.WorldX, other.WorldY, other.WorldZ))));
            sunk = MathF.Max(sunk, MathF.Abs(other.WorldY - spot.Y));
            if (heard is { } move) own = MathF.Max(own, MathF.Abs(move.Y - player.GlobalPosition.Y));
        }
        SeaWaves.TestRough = null;
        check(high - low > .3f && off < .05f, $"the friend rides the waves from {low:F2} to {high:F2} m, as the sea at their place does ({off * 100:F0} cm off)");
        check(sunk < .02f && player.IsSwimming, $"and stays at the calm surface for the rules ({sunk * 100:F0} cm off)");
        check(heard != null && own < .1f, $"the friend hears the player's calm height ({own * 100:F0} cm off)");
    }

    internal static async Task<bool> Run(GameplaySession game, WorldSession world, Func<string, double, Task>? capture)
    {
        int failures = 0;
        var tree = game.GetTree();
        void Check(bool good, string what) { GD.Print($"WAVES {(good ? "ok  " : "FAIL")} {what}"); if (!good) failures++; }
        async Task Frames(int n) { for (int i = 0; i < n; i++) await game.ToSignal(tree, SceneTree.SignalName.ProcessFrame); }

        Check(WaveMap.SizeOf(WaveMap.CalmMeters) == 0f && WaveMap.SizeOf(100) is > 0f and < .5f && WaveMap.SizeOf(5000) == 1f && WaveMap.SizeOf(WaveMap.OceanMeters) == 1f, $"ponds get none, 100 m to shore {WaveMap.SizeOf(100):F2}, 250 m {WaveMap.SizeOf(250):F2}, the ocean 1 and never more");
        var (one, two) = (new SeaWaves(world.ZoneCode), new SeaWaves(world.ZoneCode));
        float before = 0f;
        foreach (var (name, rough) in Weathers)
        {
            float high = 0f, small = 0f;
            for (int i = 0; i < 4000; i++)
            {
                one.Set(i * .37, rough);
                high = MathF.Max(high, one.Lift(i * 3.1f, i * 1.7f, 1f));
                small = MathF.Max(small, one.Lift(i * 3.1f, i * 1.7f, .3f));
            }
            Check(high > before * 1.2f && small < high * .6f, $"{name}: the highest crest at sea {high:F2} m, on a lake of size .3 {small:F2} m");
            before = high;
        }
        one.Set(1234.5, 1f); two.Set(1234.5, 1f);
        Check(one.Lift(50, 60, 1f) == two.Lift(50, 60, 1f), "two games see the same wave at the same time");

        if (world.Sea is not { } sea) { Check(false, "the zone has a sea"); return false; }
        await sea.Ready;
        await Frames(3);
        if (sea.Map is not { } map) { GD.Print($"WAVES {world.ZoneCode}: no water here is large enough"); return failures == 0; }
        foreach (var w in map.Waters.Take(8)) GD.Print($"WAVES {world.ZoneCode}: {w.Open:F0} m to the shore at {w.At}, waves of size {w.Size:F2}, level {map.LevelAt(w.At.X, w.At.Y):F2}");
        GD.Print($"WAVES {world.ZoneCode}: {map.Waters.Count} waters, {map.Width} x {map.Height} cells of {map.Cell:F1} m, pools {string.Join(' ', map.Used)}");

        // The highest and lowest that waves get must be clear of everything solid.
        var rng = new Random(3);
        int looked = 0, struck = 0;
        Vector3 example = default;
        var space = world.WorldRoot.GetWorld3D().DirectSpaceState;
        for (int i = 0; i < 400000 && looked < 20000; i++)
        {
            float x = map.From.X + rng.NextSingle() * map.Width * map.Cell, z = map.From.Y + rng.NextSingle() * map.Height * map.Cell, size = map.SizeAt(x, z);
            if (size < .02f) continue;
            looked++;
            float level = map.LevelAt(x, z), reach = 2f * size;
            using var ray = PhysicsRayQueryParameters3D.Create(new(x, level + reach, z), new(x, level - reach, z), PlayerController.Solids);
            if (space.IntersectRay(ray).Count == 0) continue;
            struck++;
            example = new(x, level, z);
        }
        Check(struck <= looked / 2000, $"waves meet something solid in {struck} of {looked} places{(struck > 0 ? $", such as {example}" : "")}");

        var player = world.Player!;
        game.Character.DebugUnkillable = true;
        player.SetTestInput(Vector2.Zero);
        var (_, _, at) = map.Waters[0];
        float calm = map.LevelAt(at.X, at.Y);
        SeaWaves.TestRough = 1f;
        player.TeleportTo(new Vector3(at.X, calm - 1.2f, at.Y));
        await game.ToSignal(tree.CreateTimer(1.5), SceneTreeTimer.SignalName.Timeout);
        float lowest = 9f, highest = -9f, bodyLow = 9e9f, bodyHigh = -9e9f, jump = 0f, last = player.WaveLift;
        int dry = 0;
        ulong until = Time.GetTicksMsec() + 8000, then = Time.GetTicksMsec();
        while (Time.GetTicksMsec() < until)
        {
            await Frames(1);
            float seconds = MathF.Max(.001f, (Time.GetTicksMsec() - then) / 1000f);
            then = Time.GetTicksMsec();
            (lowest, highest) = (MathF.Min(lowest, player.WaveLift), MathF.Max(highest, player.WaveLift));
            (bodyLow, bodyHigh) = (MathF.Min(bodyLow, player.GlobalPosition.Y), MathF.Max(bodyHigh, player.GlobalPosition.Y));
            jump = MathF.Max(jump, MathF.Abs(player.WaveLift - last) / MathF.Max(seconds, .016f));
            last = player.WaveLift;
            if (!player.IsSwimming) dry++;
        }
        Check(highest - lowest > .5f * map.Waters[0].Size * map.Waters[0].Size && jump < 6f, $"a swimmer rides from {lowest:F2} to {highest:F2} m, at most {jump:F1} m/s");
        Check(dry == 0 && bodyHigh - bodyLow < .3f, $"for the rules they keep swimming at the calm surface ({bodyHigh - bodyLow:F2} m, {dry} frames not swimming)");
        var wave = new Vector3(at.X, calm, at.Y);
        float lift = sea.LiftAt(at.X, at.Y);
        Check(world.LooksUnderWater(wave + Vector3.Up * (lift - .25f)) && !world.LooksUnderWater(wave + Vector3.Up * (lift + .25f)), "the eye is under water exactly below the wave");

        foreach (var ship in game.Ferries?.Fleet.Where(s => s.Small == null).DistinctBy(s => s.Def.Model) ?? [])
        {
            // On the roughest water of the zone, as deep as its route has it.
            var place = new Transform3D(new Basis(Vector3.Up, .7f), new Vector3(at.X, EqZoneMapper.TryLoad(world.AssetsRoot, world.ZoneCode, world.Meta.UnitScale)!.ToWorld(0, 0, ship.Leg.Z).Y, at.Y));
            float Wash(Transform3D ride)
            {
                float over = -99f;
                for (float x = -.5f; x <= .5f; x += .03f)
                    for (float z = -.5f; z <= .5f; z += .1f)
                    {
                        Vector3 spot = ride * new Vector3(ship.Size.X * x, ship.Size.Y, ship.Size.Z * z);
                        over = MathF.Max(over, map.LevelAt(spot.X, spot.Z) + sea.LiftAt(spot.X, spot.Z) - spot.Y);
                    }
                return over;
            }
            float washed = -99f, kept = -99f, rise = 0f, fastest = 0f;
            float? height = null;
            ulong started = Time.GetTicksMsec(), step = started;
            while (Time.GetTicksMsec() < started + 8000)
            {
                await Frames(1);
                float seconds = MathF.Max(.016f, (Time.GetTicksMsec() - step) / 1000f);
                step = Time.GetTicksMsec();
                var ride = sea.Afloat(place, ship.Hull, ship.Deck);
                washed = MathF.Max(washed, Wash(sea.Afloat(place, ship.Hull)));
                kept = MathF.Max(kept, Wash(ride));
                rise = MathF.Max(rise, ride.Origin.Y - place.Origin.Y);
                if (height is { } was) fastest = MathF.Max(fastest, MathF.Abs(ride.Origin.Y - was) / seconds);
                height = ride.Origin.Y;
            }
            Check(kept < -.02f && fastest < 4f, $"{ship.Def.Name}: in a storm the highest crest stays {-kept:F2} m below the deck ({-washed:F2} without the extra lift), it rises up to {rise:F1} m at most {fastest:F1} m/s");
        }

        foreach (var ship in game.Ferries?.Fleet.Where(s => s.Small != null && s.Here).Take(3) ?? [])
        {
            // Out where the waves are.
            float worst = -9f, tilt = 0f;
            var hull = ship.Hull;
            for (int i = 0; i < 400; i++)
            {
                sea.Waves.Set(i * 1.3, 1f);
                var place = new Transform3D(new Basis(Vector3.Up, i * .7f), new Vector3(at.X, ship.Drawn.Origin.Y, at.Y));
                var ride = sea.Afloat(place, hull);
                tilt = MathF.Max(tilt, ride.Basis.Y.AngleTo(Vector3.Up));
                for (int k = 0; k < 16; k++)
                {
                    var (s, c) = MathF.SinCos(k * MathF.Tau / 16);
                    var side = ride * new Vector3(hull.GetCenter().X + c * hull.Size.X * .42f, 0f, s * hull.Size.Z * .42f);
                    worst = MathF.Max(worst, calm + sea.LiftAt(side.X, side.Z) - side.Y);
                }
            }
            Check(ship.Look.GetNodeOrNull("Lid") != null, $"small boat {ship.Small!.Number + 1}: a sheet keeps the sea out of the picture of its floor");
            Check(worst < Ferries.LidUnits * .3048f && tilt < .4f, $"small boat {ship.Small!.Number + 1} tilts up to {Mathf.RadToDeg(tilt):F0} degrees, and the water comes {worst:F2} m up its sides, under the rim");
        }

        // The Barrel Barge: its deck is 0.8 m over the calm water.
        var raft = new Aabb(new Vector3(-12.2f, 0f, -4.3f), new Vector3(24.4f, 6f, 8.6f));
        float wet = -9f, plain = -9f, hop = 0f, before2 = float.NaN;
        for (int i = 0; i < 1200; i++)
        {
            // Every tenth of a second, from another time each minute.
            sea.Waves.Set(i * .1 + i / 100 * 977, 1f);
            var flat = new Transform3D(new Basis(Vector3.Up, i / 100 * .7f), new Vector3(at.X, calm - 5.2f, at.Y));
            Transform3D ride = sea.Afloat(flat, raft, 6f), low = sea.Afloat(flat, raft);
            for (int k = 0; k < 9 * 25; k++)
            {
                var spot = new Vector3(raft.Position.X + k % 25 / 24f * raft.Size.X, 6f, raft.Position.Z + k / 25 / 8f * raft.Size.Z);
                Vector3 deck = ride * spot, bare = low * spot;
                wet = MathF.Max(wet, calm + sea.LiftAt(deck.X, deck.Z) - deck.Y);
                plain = MathF.Max(plain, calm + sea.LiftAt(bare.X, bare.Z) - bare.Y);
            }
            if (i % 100 != 0) hop = MathF.Max(hop, MathF.Abs(ride.Origin.Y - before2) * 10f);
            before2 = ride.Origin.Y;
        }
        Check(wet < 0f && hop < 3f, $"a barge keeps its deck {-wet:F2} m over the crests of a storm (without help {-plain:F2} m), and moves at most {hop:F1} m/s");

        var effects = WorldEffects.Now;
        WorldEffects.Use(effects with { Waves = false });
        await Frames(120);
        Check(!sea.Visible && sea.LiftAt(at.X, at.Y) == 0f && MathF.Abs(player.WaveLift) < .01f, "turned off in the settings, the water is flat again and the swimmer lies still");
        WorldEffects.Use(effects);
        await Frames(2);
        Check(sea.Visible, "and turned on again it moves");

        if (capture != null) await Pictures();
        SeaWaves.TestRough = null;
        GD.Print($"WAVES finished {world.ZoneCode}: {failures} failures");
        return failures == 0;

        async Task Pictures()
        {
            foreach (var window in game.FindChildren("*", "CanvasLayer", true, false).OfType<CanvasLayer>()) window.Hide();
            world.Hud.Hide();
            var camera = new Camera3D { Fov = 68, Far = 3000 };
            world.WorldRoot.AddChild(camera);
            camera.MakeCurrent();
            // From the middle, toward the shore that is nearest.
            var way = Enumerable.Range(0, 32).Select(a => Vector3.Forward.Rotated(Vector3.Up, a * Mathf.Pi / 16)).MinBy(d => Enumerable.Range(1, 60).TakeWhile(m => map.SizeAt(at.X + d.X * m * 10, at.Y + d.Z * m * 10) > 0f).Count());
            int far = Enumerable.Range(1, 200).TakeWhile(m => map.SizeAt(at.X + way.X * m * 10, at.Y + way.Z * m * 10) > 0f).Count() * 10;
            var shore = new Vector3(at.X, calm, at.Y) + way * far;
            foreach (var (name, rough) in Weathers)
            {
                if (OS.GetEnvironment("CAMP_CHECK_WAVES") is { Length: > 0 } only && !only.Contains(name)) continue;
                SeaWaves.TestRough = rough;
                Weather.Force(world.ZoneCode, name == "clear" ? Falling.Dry : Falling.Rain, name == "storm" ? 3 : 2);
                GameClock.SkipTo(13);
                camera.LookAtFromPosition(new Vector3(at.X, calm + 30f, at.Y), shore);
                await game.ToSignal(tree.CreateTimer(3), SceneTreeTimer.SignalName.Timeout);
                async Task Shot(string view, Vector3 from, Vector3 to)
                {
                    camera.LookAtFromPosition(from, to);
                    await capture!($"waves-{world.ZoneCode}-{view}-{name}", .5);
                }
                var middle = new Vector3(at.X, calm, at.Y);
                player.TeleportTo(middle + way * 6f + Vector3.Down * 1.2f);
                if (OS.GetEnvironment("CAMP_CHECK_WAVES").Contains("wide"))
                {
                    // Only the open water, as somebody sees it who floats over it.
                    await Shot("wide", middle + Vector3.Up * 17f, middle + way * 40f + Vector3.Up * 4f);
                    await Shot("wide2", middle + Vector3.Up * 6f, middle - way.Rotated(Vector3.Up, 1f) * 40f + Vector3.Up * 1f);
                    continue;
                }
                await Shot("low", middle + Vector3.Up * 2.2f, middle + way * 20f + Vector3.Up * .8f);
                await Shot("high", middle + Vector3.Up * 14f, middle + way * 60f);
                if (game.Ferries?.Fleet.FirstOrDefault(s => s.Small != null && s.Here) is { } boat)
                {
                    // Only for the picture: out on the open water, with nothing else that moves it.
                    var there = new Transform3D(new Basis(Vector3.Up, .6f), new Vector3(at.X, boat.Drawn.Origin.Y, at.Y));
                    game.Ferries!.ProcessMode = Node.ProcessModeEnum.Disabled;
                    boat.Look.Visible = true;
                    boat.Look.ResetPhysicsInterpolation();
                    foreach (var (view, from) in new[] { ("boat-above", new Vector3(-4f, 4.5f, 1f)), ("boat-beside", new Vector3(-6f, 2f, 5f)), ("boat-aboard", new Vector3(-2.6f, 2f, 0)) })
                    {
                        var shot = Shot(view, there * from, there * new Vector3(.8f, .3f, 0));
                        while (!shot.IsCompleted) { await Frames(1); boat.Look.GlobalTransform = sea.Afloat(there, boat.Hull); }
                        await shot;
                    }
                    game.Ferries.ProcessMode = Node.ProcessModeEnum.Inherit;
                }
                if (name == "rain") continue;
                await Shot("shore", shore - way * 45f + Vector3.Up * 5f, shore);
                await Shot("out", shore + way * 6f + Vector3.Up * 5f, shore - way * 60f);
                await Shot("under", middle + Vector3.Down * 3f, middle + way * 20f + Vector3.Up * 2f);
            }
            Weather.Release(world.ZoneCode);
        }
    }
}
