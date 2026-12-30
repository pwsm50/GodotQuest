using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Net;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// The raid spider of South Ro: his place, his legs on uneven ground and the rules of the fight. CAMP_CHECK_FEEL_ONLY=terrorantula
/// with --self-test --zone sro. CAMP_CHECK_CLIP=walk (or turn, fight, death) writes pictures of every frame instead, best with --fixed-fps 30.
/// </summary>
internal static class TerrorantulaChecks
{
    internal static async Task<bool> Run(Node host, WorldSession world)
    {
        bool passed = true;
        void Check(bool ok, string message)
        {
            GD.Print($"TERRORANTULA {(ok ? "ok" : "FAIL")}: {message}");
            passed &= ok;
        }
        var game = world.Gameplay!;
        string clip = OS.GetEnvironment("CAMP_CHECK_CLIP");
        var npc = game.Content.Npcs.FirstOrDefault(n => n.Def.NpcTypeId == RaidMobs.Terrorantula) ?? throw new InvalidOperationException("he is not in the zone");
        Check(npc.IsAlive && game.Content.Npcs.Count(n => n.Def.NpcTypeId == RaidMobs.Terrorantula) == 1, "he is there from the start, and only once");
        Check(npc.Def is { Level: 50, IsRaidBoss: true } && npc.Def.MaxHp == RaidMobs.Find(RaidMobs.Terrorantula)!.Health, $"level {npc.Def.Level}, {npc.Def.MaxHp} health, a raid boss");
        float height = EqModelSizes.Height("spi", npc.Def.HeightFeet), length = EqModelSizes.Length("spi", npc.Def.HeightFeet);
        Check(length > 50f && height > 13f, $"{height:0.0} m high and {length:0.0} m from foot to foot");
        if (OS.GetEnvironment("CAMP_CHECK_LEASH") != "") { Leash(game, world, npc, Check); return passed; }
        if (OS.GetEnvironment("CAMP_CHECK_SLOPES") != "") { await Slopes(host, world, game, npc, Check, ""); return passed; }
        if (clip == "") Fight(game, world, npc, Check);
        if (clip is not ("illusion" or "slopes")) await Legs(host, world, game, npc, Check, clip);
        if (clip is "" or "slopes") await Slopes(host, world, game, npc, Check, clip);
        if (clip is "" or "illusion") await Illusion(host, world, game, npc, Check, clip);
        return passed;
    }

    // ------------------------------------------------------------------------------------------------ the legs

    private static async Task Legs(Node host, WorldSession world, GameplaySession game, SpawnedNpc npc, Action<bool, string> check, string clip)
    {
        var actors = game.Actors;
        if (actors.LegsOf(npc.Id) is not { } legs) { check(false, "his model has the legs"); return; }
        // Only the pictures move here, so that nothing but the legs is measured.
        host.SetProcess(false);
        // Loading holds the drawing back until the game has gone on for a moment.
        RenderingServer.RenderLoopEnabled = true;
        float Ground(float x, float z, float near) => world.ClosestFloor(x, z, near, 14f, near);
        var view = ViewFrom(clip);
        if (clip == "walk" && Steeps(world, new(npc.WorldX, npc.WorldY, npc.WorldZ), 12).FirstOrDefault(p => p.Steep < .85f) is { Steep: > 0 } dune)
        {
            // Up over the steepest dune.
            var foot = dune.At - new Vector3(MathF.Sin(dune.Up), 0, MathF.Cos(dune.Up)) * 14;
            (npc.WorldX, npc.WorldY, npc.WorldZ, npc.Yaw) = (foot.X, Ground(foot.X, foot.Z, dune.At.Y - 8), foot.Z, dune.Up);
            // Seen from below, half from the side.
            view = new Vector3(MathF.Sin(dune.Up + 2.1f), .25f, MathF.Cos(dune.Up + 2.1f)) * 46;
        }
        var start = new Vector3(npc.WorldX, npc.WorldY, npc.WorldZ);
        var camera = new Camera3D { Fov = 60, Far = 4000 };
        world.WorldRoot.AddChild(camera);
        if (clip != "") camera.MakeCurrent();
        string folder = ProjectSettings.GlobalizePath("res://BenchmarkResults/visual/clip-" + clip);
        if (clip != "") System.IO.Directory.CreateDirectory(folder);
        int shot = 0;
        float worstSlide = 0, worstGap = 0, lowest = 99, tilt = 0;
        int fewest = 8;
        Vector3[]? before = null;
        bool[]? down = null;
        float high = 0;
        const float Frame = 1f / 30;

        async Task Play(float seconds, Func<float, (float Forward, float Turn)> way, bool measures = true, SpiderLegs? watched = null)
        {
            var seen = watched ?? legs;
            for (float t = 0; t < seconds; t += Frame)
            {
                var (forward, turn) = way(t);
                npc.Yaw += turn * Frame;
                npc.WorldX += MathF.Sin(npc.Yaw) * forward * Frame;
                npc.WorldZ += MathF.Cos(npc.Yaw) * forward * Frame;
                npc.WorldY = Ground(npc.WorldX, npc.WorldZ, npc.WorldY);
                actors.Sync(Frame, new Vector3(npc.WorldX, npc.WorldY, npc.WorldZ));
                if (clip != "") View(t);
                await host.ToSignal(host.GetTree(), SceneTree.SignalName.ProcessFrame);
                if (clip != "" && shot % 10 == 0) GD.Print($"CLIP {shot} at {Time.GetTicksMsec() / 1000f:0.0} s");
                if (clip != "")
                {
                    await host.ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
                    using var image = host.GetViewport().GetTexture().GetImage();
                    image.SaveJpg(System.IO.Path.Combine(folder, $"{shot++:D4}.jpg"), .9f);
                }
                var feet = seen.FeetForTest;
                if (feet.Count > 1) high = MathF.Max(high, MathF.Max(feet[0].At.Y, feet[1].At.Y) - npc.WorldY);
                if (measures && before != null && feet.Count == before.Length)
                {
                    for (int i = 0; i < feet.Count; i++)
                    {
                        if (feet[i].Down && down![i]) worstSlide = MathF.Max(worstSlide, feet[i].At.DistanceTo(before[i]));
                        if (feet[i].Down) worstGap = MathF.Max(worstGap, MathF.Abs(feet[i].At.Y - Ground(feet[i].At.X, feet[i].At.Z, feet[i].At.Y)));
                    }
                    fewest = Math.Min(fewest, feet.Count(f => f.Down));
                    var body = seen.BodyForTest;
                    lowest = MathF.Min(lowest, body.Y - Ground(body.X, body.Z, body.Y - 4f));
                    tilt = MathF.Max(tilt, seen.TiltForTest.Length());
                }
                before = feet.Select(f => f.At).ToArray();
                down = feet.Select(f => f.Down).ToArray();
            }
        }
        void View(float t)
        {
            var at = new Vector3(npc.WorldX, npc.WorldY, npc.WorldZ);
            var from = start + view + (at - start) * .75f;
            from.Y = MathF.Max(from.Y, Ground(from.X, from.Z, at.Y) + 2.2f);
            camera.LookAtFromPosition(from, at + Vector3.Up * 5f);
        }

        await Play(clip == "" ? 2.5f : .6f, _ => (0, 0), false);
        if (clip is "" or "walk") await Play(clip == "" ? 13 : 11, t => (t < 1 ? 0 : t < 5 ? 2.2f : t < 8 ? 5.4f : GameplaySession.ChaseSpeedOf(game.MobOf(npc)!), t is > 5 and < 8 ? .25f : 0));
        if (clip is "" or "turn") await Play(6, t => (0, t is > .5f and < 5 ? .9f : 0));
        if (clip == "")
        {
            check(worstSlide < .001f, $"a foot on the ground never slides ({worstSlide * 100:0.0} cm)");
            check(worstGap < .02f, $"every standing foot is on the ground ({worstGap * 100:0.0} cm off)");
            check(fewest >= 3, $"at least {fewest} feet carry him all the time");
            check(lowest > 2.5f, $"his body stays {lowest:0.0} m above the ground");
            check(legs.WorstReach < .15f, $"the legs reach where the feet are ({legs.WorstReach * 3.05f:0.00} m short at worst)");
            check(legs.StepsForTest > 40 && tilt > .02f, $"{legs.StepsForTest} steps, tilted by up to {Mathf.RadToDeg(MathF.Atan(tilt)):0} degrees");
            int steps = legs.StepsForTest;
            await Play(3, _ => (0, 0));
            int after = legs.StepsForTest;
            await Play(3, _ => (0, 0));
            check(legs.StepsForTest == after, $"standing still he sorts his feet ({after - steps}) and is quiet then");
        }
        if (clip is "" or "fight")
        {
            float raised = 0;
            high = 0;
            for (int i = 0; i < (clip == "" ? 1 : 3); i++)
            {
                actors.PlayOneShot(npc.Id, AvatarAnimState.Attack);
                await Play(2f, _ => (0, 0), false);
            }
            check(high > 4f, $"he strikes with a front leg, raised {high:0.0} m");
            raised = 0;
            actors.PlayOneShot(npc.Id, AvatarAnimState.Cast);
            for (int k = 0; k < 9; k++) { await Play(.4f, _ => (0, 0), false); raised = MathF.Max(raised, legs.FeetForTest.Take(2).Min(f => f.At.Y) - npc.WorldY); }
            check(raised > 4f, $"he rears up to cast, with both front legs {raised:0.0} m up");
            await Play(3f, _ => (0, 0), false);
            check(legs.FeetForTest.All(f => f.Down), $"and stands on all eight again ({legs.FeetForTest.Count(f => f.Down)}, {legs.StepsForTest} steps)");
        }
        if (clip is "" or "death")
        {
            await Play(.5f, _ => (0, 0), false);
            var remains = Game.Items.Remains.Of(world.ZoneCode, npc);
            npc.IsAlive = false;
            actors.ShowCorpse(remains, false);
            var lies = actors.CorpseLegs(remains.Id);
            check(lies != null, "his corpse has the same legs");
            if (lies == null) return;
            await Play(.1f, _ => (0, 0), false, lies);
            float stood = lies.BodyForTest.Y;
            await Play(3.5f, _ => (0, 0), false, lies);
            var body = lies.BodyForTest;
            float off = body.Y - Ground(body.X, body.Z, body.Y - 3f);
            check(stood - body.Y > 1f && off is > 2f and < 4.5f, $"he falls {stood - body.Y:0.0} m and lies with his middle {off:0.0} m above the ground");
            var old = Game.Items.Remains.Of(world.ZoneCode, npc);
            actors.RemoveCorpse(remains.Id);
            actors.ShowCorpse(old, true);
            await Play(.1f, _ => (0, 0), false, actors.CorpseLegs(old.Id));
            check(MathF.Abs(actors.CorpseLegs(old.Id)!.BodyForTest.Y - body.Y) < 1f, "a corpse from a save lies there the same way at once");
        }
    }

    private static Vector3 ViewFrom(string clip) => clip switch { "walk" => new(38, 7, 34), "fight" => new(-30, 5, 24), _ => new(36, 12, 30) };

    // ------------------------------------------------------------------------------------------------ the leash

    /// <summary>Leads him away in every direction, and one that was summoned as well.</summary>
    private static void Leash(GameplaySession game, WorldSession world, SpawnedNpc npc, Action<bool, string> check)
    {
        var me = game.Character;
        me.SetLevel(50);
        me.RestoreAll();
        me.DebugUnkillable = true;
        float far = RaidMobs.Find(RaidMobs.Terrorantula)!.LeashMeters;
        check(far == 240f && RaidMobs.All.Count(r => r.LeashMeters > 0) == 1, "only he follows for 240 m, four times as far as other bosses");
        float pace = GameplaySession.ChaseSpeedOf(game.MobOf(npc)!);
        check(MathF.Abs(pace - 5.6f * 1.785f) < .01f, $"he runs {pace:0.0} m/s, a player on foot {CharacterState.BaseRunSpeedMetersPerSecond:0.0} and the fastest bard {CharacterState.BaseRunSpeedMetersPerSecond * 2.57f:0.0}");
        void Lead(SpawnedNpc who, string name, int directions)
        {
            Vector3 At() => new(who.WorldX, who.WorldY, who.WorldZ);
            void Put(Vector3 at) => world.Player!.TeleportTo(at with { Y = world.HighestFloor(at.X, at.Z, at.Y, 60, 60) is var y && float.IsFinite(y) ? y + .1f : at.Y });
            var home = At();
            var ways = new List<string>();
            int whole = 0, stuck = 0, back = 0;
            for (int d = 0; d < directions; d++)
            {
                var way = new Vector3(MathF.Sin(d * MathF.Tau / directions), 0, MathF.Cos(d * MathF.Tau / directions));
                var mob = game.MobOf(who)!;
                // Only as far as there is land.
                float land = 0;
                for (float m = 5, y = home.Y; m <= far + 40; m += 5, land = m)
                {
                    var p = home + way * m;
                    y = world.ClosestFloor(p.X, p.Z, y, 8, float.NaN);
                    if (!float.IsFinite(y) || game.IsWet(p with { Y = y + 1 })) break;
                }
                Put(home + way * 9);
                game.Combat.Anger(mob, 5000);
                float led = 12, most = 0, still = 0, quick = 0;
                float level = home.Y;
                var last = At();
                bool gaveUp = false;
                for (int i = 0; i < 1500 && !gaveUp && still < 12 && led < land; i++)
                {
                    if (new Vector2(At().X - home.X - way.X * led, At().Z - home.Z - way.Z * led).Length() < 14) led += 1f;
                    var next = home + way * led;
                    level = world.ClosestFloor(next.X, next.Z, level, 8, level);
                    world.Player!.TeleportTo(next with { Y = level + .1f });
                    var here = At();
                    game.TickForTest(.1f, 1);
                    me.RestoreAll();
                    quick = MathF.Max(quick, new Vector2(At().X - here.X, At().Z - here.Z).Length() / .1f);
                    still = At().DistanceTo(last) < .2f ? still + .1f : 0;
                    if (still == 0) last = At();
                    most = MathF.Max(most, At().DistanceTo(home));
                    gaveUp = !mob.Aggroed;
                }
                if (still >= 12) stuck++;
                if (gaveUp && most > far - 5) whole++;
                ways.Add($"{d * 360 / directions}: {most:0} of {MathF.Min(far, land):0}{(gaveUp ? "" : " and on")}{(still >= 12 ? " stuck" : "")}");
                check(gaveUp ? most is > 235 and < 250 : led >= land, $"{name} follows in direction {d * 360 / directions} for {most:0} m, land for {land:0} m, at {quick:0.0} m/s, {(gaveUp ? "then gives up" : "still angry")}");
                if (!gaveUp) mob.Aggroed = false;
                Put(home - way * 150);
                for (int i = 0; i < 900 && At().DistanceTo(home) > 12; i++) game.TickForTest(.1f, 1);
                if (At().DistanceTo(home) <= 12) back++;
                else (who.WorldX, who.WorldY, who.WorldZ) = (home.X, home.Y, home.Z);
            }
            GD.Print("LEASH " + string.Join(", ", ways));
            check(whole > 0 && stuck == 0, $"{name} follows to the end {whole} times and is stuck {stuck} times");
            check(back == directions, $"{name} comes home {back} times of {directions}");
        }
        Lead(npc, "he", 8);
        // One that somebody summoned somewhere else has its home there.
        var spot = new Vector3(npc.WorldX - 200, npc.WorldY, npc.WorldZ - 100);
        npc.IsAlive = false;
        game.Escape.SetDebugEnabled(true);
        world.Player!.TeleportTo(spot with { Y = world.ClosestFloor(spot.X, spot.Z, spot.Y, 40, spot.Y) + .1f });
        game.TickForTest(.2f, 2);
        var kind = MobCatalog.Catalog.Mobs.First(m => m.Type?.Id == RaidMobs.Terrorantula || m.Character?.NpcTypeId == RaidMobs.Terrorantula);
        var made = game.Summon(kind).FirstOrDefault();
        check(made != null, "one can be summoned");
        if (made == null) return;
        Lead(made, "the summoned one", 4);
    }

    // ------------------------------------------------------------------------------------------------ steep dunes

    /// <summary>How deep any part of a leg is in the ground, measured against the highest ground there.</summary>
    /// <summary>Where a roof or a rock lies over the sand, a giant's leg may go through it.</summary>
    private static bool UnderRoof(WorldSession world, Vector3 at)
        => world.HighestFloor(at.X, at.Z, at.Y, 60, 60) is var top && float.IsFinite(top) && float.IsFinite(world.HighestFloor(at.X, at.Z, top - .3f, 60, 0));

    private static Vector3 _deepAt;
    private static float Deepest(WorldSession world, SpiderLegs legs, float scale)
    {
        float deep = 0;
        foreach (var joints in legs.JointsForTest)
            for (int j = 0; j < 4; j++)
                for (int k = j == 0 ? 2 : 0; k <= 4; k++)
                {
                    var at = joints[j].Lerp(joints[j + 1], k / 4f);
                    float floor = world.HighestFloor(at.X, at.Z, at.Y, 60, 60);
                    if (float.IsFinite(floor) && (floor - at.Y) / scale > deep && !UnderRoof(world, at)) (deep, _deepAt) = ((floor - at.Y) / scale, at);
                }
        return deep;
    }

    /// <summary>The steepest places of open sand around a point.</summary>
    private static List<(Vector3 At, float Steep, float Up)> Steeps(WorldSession world, Vector3 around, float wide)
    {
        var found = new List<(Vector3 At, float Steep, float Up)>();
        for (float x = -500; x <= 500; x += 25)
            for (float z = -500; z <= 500; z += 25)
            {
                float H(float dx, float dz) => world.HighestFloor(around.X + x + dx, around.Z + z + dz, around.Y, 150, 150);
                float y = H(0, 0), gx = (H(wide, 0) - H(-wide, 0)) / (2 * wide), gz = (H(0, wide) - H(0, -wide)) / (2 * wide);
                float steep = MathF.Sqrt(gx * gx + gz * gz);
                if (!float.IsFinite(y + steep) || steep > 1.1f) continue;
                // Sand, not pillars, huts or the rim of the zone.
                bool open = true;
                for (int i = 0; i < 16 && open; i++)
                    for (float far = 4; far <= 40 && open; far += 4)
                    {
                        var way = Vector2.FromAngle(i * MathF.Tau / 16) * far;
                        float next = H(way.X, way.Y), before = H(way.X * (1 - 4 / far), way.Y * (1 - 4 / far));
                        open = float.IsFinite(next) && MathF.Abs(next - before) < 6f;
                    }
                if (open) found.Add((new(around.X + x, y, around.Z + z), steep, MathF.Atan2(gx, gz)));
            }
        return found.OrderByDescending(f => f.Steep).ToList();
    }

    private static async Task Slopes(Node host, WorldSession world, GameplaySession game, SpawnedNpc npc, Action<bool, string> check, string clip)
    {
        host.SetProcess(false);
        RenderingServer.RenderLoopEnabled = true;
        var actors = game.Actors;
        npc.IsAlive = true;
        var home = new Vector3(npc.WorldX, npc.WorldY, npc.WorldZ);
        // Whoever died before stands up anew.
        for (int i = 0; i < 5; i++) await Frame();
        var places = new List<(Vector3 At, float Steep, float Up)>();
        foreach (var one in Steeps(world, home, 12))
            if (places.Count < (clip == "" ? 6 : 3) && places.All(p => p.At.DistanceTo(one.At) > 60)) places.Add(one);
        check(places.Count > 2, $"steep dunes: {string.Join(", ", places.Select(p => $"{Mathf.RadToDeg(MathF.Atan(p.Steep)):0} degrees at {p.At.X:0} {p.At.Z:0}"))}");
        var camera = new Camera3D { Fov = 60, Far = 4000 };
        world.WorldRoot.AddChild(camera);
        if (clip != "") camera.MakeCurrent();
        string folder = ProjectSettings.GlobalizePath("res://BenchmarkResults/visual/clip-slopes");
        if (clip != "") System.IO.Directory.CreateDirectory(folder);
        int shot = 0;
        async Task Frame()
        {
            actors.Sync(1f / 30, new Vector3(npc.WorldX, npc.WorldY, npc.WorldZ));
            await host.ToSignal(host.GetTree(), SceneTree.SignalName.ProcessFrame);
        }
        async Task Shoot(Vector3 from)
        {
            var at = new Vector3(npc.WorldX, npc.WorldY, npc.WorldZ);
            from.Y = MathF.Max(from.Y, world.HighestFloor(from.X, from.Z, at.Y, 60, 60) + 3f);
            camera.LookAtFromPosition(from, at + Vector3.Up * 4f);
            await host.ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
            using var image = host.GetViewport().GetTexture().GetImage();
            image.SaveJpg(System.IO.Path.Combine(folder, $"{shot++:D4}.jpg"), .9f);
        }
        float standing = 0, walking = 0, gap = 0;
        int restless = 0;
        string worst = "", worstWalk = "";
        foreach (var place in places)
        {
            GD.Print($"SLOPES before {place.At}: standing {standing:0.00}, walking {walking:0.00}, feet {gap:0.00}");
            for (int turn = 0; turn < (clip == "" ? 8 : 2); turn++)
            {
                // As if somebody had summoned him right there.
                (npc.WorldX, npc.WorldY, npc.WorldZ) = (home.X, home.Y, home.Z);
                await Frame(); await Frame();
                (npc.WorldX, npc.WorldY, npc.WorldZ, npc.Yaw) = (place.At.X, place.At.Y, place.At.Z, place.Up + turn * MathF.Tau / (clip == "" ? 8 : 4));
                await Frame(); await Frame();
                if (actors.LegsOf(npc.Id) is not { } legs) { check(false, "he has his legs there"); return; }
                float scale = legs.ScaleForTest;
                for (int i = 0; i < 20; i++)
                {
                    float deep = Deepest(world, legs, scale);
                    if (deep > .1f && OS.GetEnvironment("CAMP_CHECK_SLOPES") == "2") GD.Print($"SLOPES {place.At.X:0} {place.At.Z:0} turned {turn * 45} standing {i}: {deep:0.00} deep, at {_deepAt} ground {world.HighestFloor(_deepAt.X, _deepAt.Z, _deepAt.Y, 60, 60):0.0} near {world.ClosestFloor(_deepAt.X, _deepAt.Z, _deepAt.Y, 14, float.NaN):0.0} he {npc.WorldY:0.0}, {legs.StateForTest}");
                    if (deep > standing) (standing, worst) = (deep, $"{place.At.X:0} {place.At.Z:0}, turned {turn * 45}, frame {i}");
                    await Frame();
                }
                foreach (var foot in legs.FeetForTest.Where(f => f.Down && !UnderRoof(world, f.At))) gap = MathF.Max(gap, MathF.Abs(foot.At.Y - world.HighestFloor(foot.At.X, foot.At.Z, foot.At.Y, 60, 60)));
                if (clip != "") { var side = new Vector3(MathF.Cos(place.Up), 0, -MathF.Sin(place.Up)); await Shoot(place.At + side * 38 + Vector3.Up * 12); continue; }
                if (clip == "")
                {
                    for (int i = 0; i < 60; i++) await Frame();
                    int steps = legs.StepsForTest;
                    for (int i = 0; i < 30; i++) await Frame();
                    if (legs.StepsForTest != steps) { restless++; GD.Print($"SLOPES {place.At} turned {turn * 45} restless: {legs.StepsForTest - steps} steps, he {npc.WorldX:0} {npc.WorldZ:0}, body {legs.BodyForTest}, {string.Join(" ", legs.FeetForTest.Select(f => f.Down ? 1 : 0))}, {legs.ReachForTest}"); }
                }
                for (int i = 0; i < 75; i++)
                {
                    npc.WorldX += MathF.Sin(npc.Yaw) * 4f / 30;
                    npc.WorldZ += MathF.Cos(npc.Yaw) * 4f / 30;
                    npc.WorldY = world.ClosestFloor(npc.WorldX, npc.WorldZ, npc.WorldY, 14f, npc.WorldY);
                    await Frame();
                    float deep = Deepest(world, legs, scale);
                    if (deep > .25f && OS.GetEnvironment("CAMP_CHECK_SLOPES") == "2") GD.Print($"SLOPES {place.At.X:0} {place.At.Z:0} turned {turn * 45} frame {i}: {deep:0.00} deep, at {_deepAt} ground {world.HighestFloor(_deepAt.X, _deepAt.Z, _deepAt.Y, 60, 60):0.0} near {world.ClosestFloor(_deepAt.X, _deepAt.Z, _deepAt.Y, 14, float.NaN):0.0}, {legs.StateForTest}");
                    if (deep > walking) (walking, worstWalk) = (deep, $"{place.At.X:0} {place.At.Z:0}, turned {turn * 45}, frame {i}");
                }
            }
        }
        check(standing < .15f, $"summoned on a steep dune, no part of a leg is in the ground ({standing * 3.05f:0.00} m, {worst})");
        check(gap < .05f, $"and every foot is on it ({gap:0.00} m off)");
        if (clip == "") check(restless == 0, $"standing there he is quiet ({restless} times not)");
        if (clip == "") check(walking < .25f, $"walking there, a leg is {walking * 3.05f:0.00} m in the ground at worst ({worstWalk})");
        (npc.WorldX, npc.WorldY, npc.WorldZ) = (home.X, home.Y, home.Z);
        await Frame();
    }

    // ------------------------------------------------------------------------------------------------ a player as a spider

    private static async Task Illusion(Node host, WorldSession world, GameplaySession game, SpawnedNpc npc, Action<bool, string> check, string clip)
    {
        host.SetProcess(false);
        RenderingServer.RenderLoopEnabled = true;
        var player = world.Player!;
        float Ground(float x, float z, float near) => world.ClosestFloor(x, z, near, 14f, near);
        // Away from him, up and down the dunes.
        var at = new Vector3(npc.WorldX + 45, 0, npc.WorldZ + 45);
        at.Y = Ground(at.X, at.Z, npc.WorldY) + .1f;
        player.TeleportTo(at);
        game.ShowIllusion(player, 38);
        if (player.Legs is not { } legs) { check(false, "a player in a spider's shape has the legs"); return; }
        check(true, "a player in a spider's shape has the legs");
        var camera = new Camera3D { Fov = 45, Far = 4000 };
        world.WorldRoot.AddChild(camera);
        if (clip != "") camera.MakeCurrent();
        string folder = ProjectSettings.GlobalizePath("res://BenchmarkResults/visual/clip-" + clip);
        if (clip != "") System.IO.Directory.CreateDirectory(folder);
        int shot = 0, fewest = 8, landed = 9;
        float slide = 0, gap = 0, far = 0;
        (Vector3 At, bool Down)[]? before = null;

        async Task Play(float seconds, Vector2 move, bool jump = false, bool measures = true, bool walk = false)
        {
            for (float t = 0; t < seconds; t += 1f / 30)
            {
                player.SetTestInput(move, jump && t < .2f, walk);
                await host.ToSignal(host.GetTree(), SceneTree.SignalName.ProcessFrame);
                var p = player.VisualPosition;
                if (clip != "")
                {
                    var from = p + new Vector3(3.2f, 1.6f, 4.2f);
                    from.Y = MathF.Max(from.Y, Ground(from.X, from.Z, p.Y) + .7f);
                    camera.LookAtFromPosition(from, p + Vector3.Up * .5f);
                    await host.ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
                    using var image = host.GetViewport().GetTexture().GetImage();
                    image.SaveJpg(System.IO.Path.Combine(folder, $"{shot++:D4}.jpg"), .9f);
                }
                if (player.Legs is not { } now) continue;
                var feet = now.FeetForTest.Select(f => (f.At, f.Down)).ToArray();
                if (measures && before != null)
                {
                    for (int i = 0; i < feet.Length; i++)
                    {
                        if (!feet[i].Down) continue;
                        if (before[i].Down && feet[i].At.DistanceTo(before[i].At) > .1f) GD.Print($"SLIDES {feet[i].At.DistanceTo(before[i].At):0.00} at {t:0.00}, they {p}, aim {player.GlobalPosition}, foot {i}");
                        if (before[i].Down) slide = MathF.Max(slide, feet[i].At.DistanceTo(before[i].At));
                        gap = MathF.Max(gap, MathF.Abs(feet[i].At.Y - Ground(feet[i].At.X, feet[i].At.Z, feet[i].At.Y)));
                        far = MathF.Max(far, new Vector2(feet[i].At.X - p.X, feet[i].At.Z - p.Z).Length());
                    }
                    // Over a crest they may fly for a moment.
                    if (now.AloftForTest) landed = 0;
                    else if (++landed > 6) fewest = Math.Min(fewest, feet.Count(f => f.Down));
                }
                before = feet;
            }
        }

        await Play(1f, Vector2.Zero, measures: false);
        float size = legs.ScaleForTest;
        var began = player.VisualPosition;
        await Play(3f, new Vector2(0, 1), walk: true);
        await Play(5f, new Vector2(0, 1));
        check(began.DistanceTo(player.VisualPosition) > 20, $"they walk and run {began.DistanceTo(player.VisualPosition):0} m over the dunes, {size:0.00} of a meter to a unit");
        check(slide < .002f && gap < .02f, $"their feet stand on the ground ({slide * 100:0.0} cm sliding, {gap * 100:0.0} cm off)");
        check(fewest >= 1 && far < 14 * size, $"at least {fewest} feet carry them at a run, no foot farther than {far:0.0} m away");
        check(legs.WorstReach < 1.3f, $"the legs reach where the feet are ({legs.WorstReach * size * 100:0} cm short at worst)");
        if (clip == "")
        {
            // The steepest places of sand: standing right after they come there, and running in all directions.
            float stands = 0, runs = 0;
            var spots = new List<Vector3>();
            foreach (var one in Steeps(world, at, 1.5f))
                if (spots.Count < 4 && spots.All(s => s.DistanceTo(one.At) > 60)) spots.Add(one.At);
            foreach (var spot in spots)
                foreach (var way in new Vector2[] { new(0, 1), new(1, 0), new(0, -1), new(-1, 0) })
                {
                    player.TeleportTo(spot + Vector3.Up * .1f);
                    await Play(.4f, Vector2.Zero, measures: false);
                    stands = MathF.Max(stands, Deepest(world, legs, size));
                    for (int i = 0; i < 12; i++) { await Play(.1f, way, measures: false); float now = Deepest(world, legs, size); if (now > .3f) GD.Print($"SLOPES player {spot} way {way} {i}: {now:0.00} at {_deepAt}, they {player.VisualPosition}, ground {world.HighestFloor(_deepAt.X, _deepAt.Z, _deepAt.Y, 60, 60):0.0}, {legs.StateForTest}"); runs = MathF.Max(runs, now); }
                }
            check(spots.Count > 2 && stands < .1f && runs < .5f, $"on steep dunes no leg is in the ground: {stands * size * 100:0} cm standing, {runs * size * 100:0} cm at a run");
            player.TeleportTo(at);
            await Play(1f, Vector2.Zero, measures: false);
            before = null;
        }
        await Play(1.5f, Vector2.Zero);
        int steps = legs.StepsForTest;
        await Play(1.5f, Vector2.Zero);
        check(legs.StepsForTest == steps && legs.FeetForTest.All(f => f.Down), "standing still they are quiet, on all eight");
        await Play(.45f, Vector2.Zero, jump: true, measures: false);
        check(legs.FeetForTest.All(f => !f.Down), $"in a jump no foot stands ({legs.FeetForTest.Count(f => f.Down)})");
        await Play(2.5f, Vector2.Zero, measures: false);
        check(legs.FeetForTest.All(f => f.Down), $"and after it all eight do ({legs.FeetForTest.Count(f => f.Down)})");
        float stood = legs.BodyForTest.Y;
        player.PlayOneShot(AvatarAnimState.Attack);
        await Play(.35f, Vector2.Zero, measures: false);
        if (clip != "") await Play(1f, Vector2.Zero, measures: false);
        player.PlayOneShot(AvatarAnimState.Death);
        await Play(3f, Vector2.Zero, measures: false);
        check(stood - legs.BodyForTest.Y > .3f * size, $"dying they sink by {(stood - legs.BodyForTest.Y) * 100:0} cm");
        player.Revive();
        await Play(2f, Vector2.Zero, measures: false);
        check(MathF.Abs(stood - legs.BodyForTest.Y) < .3f * size && legs.FeetForTest.All(f => f.Down), "and stand again when they are back");
        game.ShowIllusion(player, 0);
        check(player.Legs == null, "their own shape has no such legs");
        await Play(.2f, Vector2.Zero, measures: false);
    }

    // ------------------------------------------------------------------------------------------------ the fight

    private static void Fight(GameplaySession game, WorldSession world, SpawnedNpc npc, Action<bool, string> check)
    {
        Vector3 at = new(npc.WorldX, npc.WorldY, npc.WorldZ);
        var me = game.Character;
        me.SetLevel(50);
        me.RestoreAll();
        me.DebugUnkillable = true;
        void Stand(float away) => world.Player!.TeleportTo(new Vector3(npc.WorldX + away, world.ClosestFloor(npc.WorldX + away, npc.WorldZ, npc.WorldY, 12f, npc.WorldY) + .1f, npc.WorldZ));
        Stand(80);
        game.TickForTest(.5f, 5);
        var mob = game.MobOf(npc)!;
        check(!mob.Aggroed, "he leaves whoever passes 80 m away alone");
        check(mob.BodyRadius == 8f && CombatEngine.MeleeRange(mob) < 14f, $"swords reach him from {CombatEngine.MeleeRange(mob):0.0} m, under his legs");
        check(mob.Profile.Has(MobSpecial.MezImmune) && mob.Profile.Has(MobSpecial.CharmImmune) && !mob.Profile.Has(MobSpecial.TauntImmune) && mob.Profile.Spells.Entries.Count == 2, "spells on the mind do nothing to him, taunts may");
        var said = new List<string>();
        var cast = new List<(string Name, float At)>();
        float clock = 0, bite = 0;
        int counters = 0, warned = game.WarningsForTest;
        game.Combat.Message += said.Add;
        var noises = new List<string>();
        game.Combat.RaidNoise += (_, line) => noises.Add(line);
        var begun = new List<(MobSpell Spell, float At)>();
        game.Combat.MobCastStarted += (m, s, _) => { if (m == mob) begun.Add((s, m.FightSeconds)); };
        game.Combat.MobCastFinished += (m, s, _, _) => { if (m == mob) cast.Add((s.Name, clock)); };
        Stand(9);
        void Pass(float seconds) { for (float t = 0; t < seconds; t += .1f) { game.TickForTest(.1f, 1); clock += .1f; me.RestoreAll(); if (me.ActiveEffects.FirstOrDefault(e => e.Name == RaidSpells.Cloud.Name) is { } caught) (bite, counters) = (-caught.HpPerTick * 100f / me.MaxHp, caught.PoisonCounters); } }
        Pass(.5f);
        check(mob.Aggroed, "he goes for whoever stands under him");
        check(!mob.ShrugsOffStuns, "he can be stunned right at the start");
        Pass(11);
        check(mob.ShrugsOffStuns, "and no more after ten seconds");
        float hate = 5000f;
        game.Combat.Anger(mob, hate);
        Pass(40);
        check(mob.Threat.GetValueOrDefault(game.Combat) >= hate, "he remembers for a while whom he hates");
        Pass(12);
        check(mob.Aggroed && mob.Threat.GetValueOrDefault(game.Combat) < hate && noises.Count == 1, "after a minute he has forgotten, and the fight goes on");
        Pass(62);
        check(noises.Count == 2 && noises.All(n => n == $"{npc.Name} {mob.Raid!.ForgetsNoise}"), "and again a minute later, with the same noise in the chat");
        var stuns = cast.Where(c => c.Name == RaidSpells.Venom.Name).ToList();
        var clouds = cast.Where(c => c.Name == RaidSpells.Cloud.Name).ToList();
        check(stuns.Count == 3 && clouds.Count == 4, $"his venom came at {string.Join(", ", stuns.Select(c => $"{c.At:0}"))} s, his cloud at {string.Join(", ", clouds.Select(c => $"{c.At:0}"))} s");
        check(RaidMobs.Find(RaidMobs.Terrorantula)!.Timed.All(t => begun.Where(b => b.Spell == t.Spell).Select((b, i) => MathF.Abs(b.At - t.First - i * t.Every)).DefaultIfEmpty(99f).Max() < .3f), $"each of them comes at its fixed time ({string.Join(", ", begun.Select(b => $"{b.Spell.Name} {b.At:0.0}"))})");
        check(RaidMobs.Find(RaidMobs.Terrorantula)!.Timed.Select(t => t.Spell.Noise).Append(mob.Raid!.ForgetsNoise).Where(n => n != "").Distinct().Count() == 3, "each has a noise of its own");
        check(game.WarningsForTest > warned && RaidSpells.Cloud.CastSeconds >= 4f, $"a warning stands on the screen four seconds before a cloud");
        check(bite is > 44f and < 46f && counters == 1, $"each bite of the cloud takes {bite:0}% of all health, and one cure ends it");
        check(RaidSpells.Cloud.AreaMeters < 30f && MobClassDatabase.Spell(RaidSpells.Cloud.Id) == RaidSpells.Cloud, "a server knows his spells by number");
        game.Combat.Taunt(mob, always: true);
        check(me.Class == ClassId.Warrior && said[^1].Contains("ignores your taunts") && mob.Raid!.IgnoresTauntsOf == ClassId.Warrior, "a warrior taunts him in vain");
        Stand(70);
        mob.Aggroed = false;
        mob.Hp = npc.CurrentHp = mob.MaxHp;
        game.TickForTest(.2f, 2);
        (npc.WorldX, npc.WorldY, npc.WorldZ) = (at.X, at.Y, at.Z);
    }

    // ------------------------------------------------------------------------------------------------ on a server

    /// <summary>CAMP_CHECK_ONLINE_ONLY=terrorantula with --zone sro.</summary>
    internal static async Task Online(CampCheckApp app, OnlineClient friend, PlayerLook look, Action<Vector3> run, Action<bool, string> check, Func<Func<bool>, string, double, Task> until)
    {
        var (world, game) = (app.World!, app.World!.Gameplay!);
        await until(() => game.HasCreatures && game.Content.Npcs.Any(n => n is { IsRemote: true, IsAlive: true } && n.Def.NpcTypeId == RaidMobs.Terrorantula && game.MobOf(n) != null), "Terrorantula", 30);
        var npc = game.Content.Npcs.First(n => n.IsRemote && n.Def.NpcTypeId == RaidMobs.Terrorantula);
        var mob = game.MobOf(npc)!;
        check(game.Content.Npcs.Count(n => n.IsAlive && n.Def.NpcTypeId == RaidMobs.Terrorantula) == 1 && mob.MaxHp == RaidMobs.Find(RaidMobs.Terrorantula)!.Health, $"he is there once, with {mob.MaxHp} health");
        var me = game.Character;
        me.SetLevel(50);
        me.RestoreAll();
        me.DebugUnkillable = true;
        Vector3 Beside(float x, float z) { float wx = npc.WorldX + x, wz = npc.WorldZ + z; return new(wx, world.ClosestFloor(wx, wz, npc.WorldY, 12f, npc.WorldY) + .1f, wz); }

        // A second player who looks like a spider. The stand-ins of the cloud have no model with such legs.
        bool legged = game.Actors.LegsOf(npc.Id) != null;
        if (!legged) GD.Print("TERRORANTULA skipped: no model with legs here");
        friend.Look(look with { Illusion = 38 });
        world.Player!.TeleportTo(Beside(70, 0));
        run(Beside(76, -12));
        if (legged)
        {
        await until(() => PeerLegs() != null, "the other player's spider legs", 15);
        var legs = PeerLegs()!;
        for (int i = 0; i < 60; i++)
        {
            run(Beside(76, -12 + i * .4f));
            await Task.Delay(60);
        }
        check(legs.StepsForTest > 8 && legs.ScaleForTest < 1f, $"the other player walks as a spider on their own feet ({legs.StepsForTest} steps)");
        friend.Look(look);
        await until(() => PeerLegs() == null, "their own shape", 10);
        }
        else friend.Look(look);
        SpiderLegs? PeerLegs() => game.OtherPlayers.Select(n => game.Actors.LegsOf(n.Id)).FirstOrDefault(l => l != null);

        // Both stand under him. The other one has angered him far more.
        var heard = new List<int>();
        var starts = new List<(int Spell, double At)>();
        friend.Shared += (kind, r) =>
        {
            if (kind != Msg.Cast) return;
            r.BaseStream.Position = 1;
            r.ReadUInt16();
            heard.Add(r.ReadInt32());
            if ((CastPhase)r.ReadByte() == CastPhase.Begun) starts.Add((heard[^1], Time.GetTicksMsec() / 1000.0));
        };
        world.Player!.TeleportTo(Beside(7, 0));
        run(Beside(-7, 0));
        void Anger(float hate) => friend.Tell(Msg.Anger, w => { w.Write(npc.Number); w.Write(hate); w.Write(false); });
        Anger(100_000);
        await until(() => mob.Aggroed && mob.Holder != null, "him to go for the other player", 10);
        double began = Time.GetTicksMsec() / 1000.0;
        var said = new List<string>();
        friend.Shared += (kind, r) =>
        {
            if (kind != Msg.Told) return;
            r.BaseStream.Position = 2;
            said.Add(r.ReadString());
        };
        check(npc.IsAlive && (!legged || game.Actors.LegsOf(npc.Id) != null), "and he has his legs in a player's game");
        game.Combat.Anger(mob, 2000);
        await until(() => mob.ShrugsOffStuns, "him to be steady", 15);
        double steady = Time.GetTicksMsec() / 1000.0 - began;
        check(steady is > 5 and < 13, $"he can be stunned for the first {steady:0} s on a server too");
        await Task.Delay(3000);
        int before = game.WarningsForTest;
        friend.Tell(Msg.CastPhase, w => { w.Write(npc.Number); w.Write(RaidSpells.Cloud.Id); w.Write((byte)CastPhase.Begun); AreaCast.Write(w, null); });
        await until(() => game.WarningsForTest > before, "his shout before a cloud, when he fights the other player", 5);
        check(true, "everybody near hears his shout before the cloud, whoever holds him");
        check(mob.Holder != null, "2,000 hate do not turn him from the other player");
        // The other player has a hundred thousand. Only a wipe lets a little more take him over.
        await until(() => { if (mob.Holder != null && Time.GetTicksMsec() / 1000.0 - began > 58) game.Combat.Anger(mob, 100); return mob.Holder == null; }, "his forgetting", 80);
        double turned = Time.GetTicksMsec() / 1000.0 - began;
        check(turned is > 57 and < 72, $"after {turned:0} s he has forgotten the other player's hate");
        await until(() => heard.Contains(RaidSpells.Venom.Id) && heard.Contains(RaidSpells.Cloud.Id), "word of his spells in the other player's game", 50);
        check(true, "the other player hears of his venom and his cloud");
        check(said.Any(s => s.EndsWith(mob.Raid!.ForgetsNoise)), "the server sends the noise that comes with his forgetting");
        await until(() => starts.Count(s => s.Spell == RaidSpells.Cloud.Id) >= 2, "a second cloud", 40);
        var clouds = starts.Where(s => s.Spell == RaidSpells.Cloud.Id).ToList();
        check(Math.Abs(clouds[^1].At - clouds[^2].At - 30) < 1.5, $"{clouds[^1].At - clouds[^2].At:0.0} s from one cloud to the next, though he has turned to somebody else");
        // The server moves him. Past the old 60 m he still follows, and quickly.
        var home = new Vector3(npc.WorldX, npc.WorldY, npc.WorldZ);
        game.Combat.Anger(mob, 100_000);
        run(Beside(-300, 0));
        float most = 0, quick = 0, led = 20, level = npc.WorldY;
        var was = home;
        double since = Time.GetTicksMsec() / 1000.0, told = 0;
        await until(() =>
        {
            var at = new Vector3(npc.WorldX, npc.WorldY, npc.WorldZ);
            double now = Time.GetTicksMsec() / 1000.0;
            if (now - since > 1.5) { quick = MathF.Max(quick, (float)(new Vector2(at.X - was.X, at.Z - was.Z).Length() / (now - since))); (was, since) = (at, now); }
            most = MathF.Max(most, at.DistanceTo(home));
            if (now - told > 3) { told = now; GD.Print($"ONLINE      he {at} from {home}, led {led}, me {world.Player!.GlobalPosition}, his holder {(mob.Holder == null ? "me" : "the other")}, angry {mob.Aggroed}, casting {mob.Casting?.Name}, {quick:0.0} m/s"); }
            if (at.X - home.X >= led - 20)
            {
                led += 4;
                level = world.ClosestFloor(home.X + led, home.Z, level, 8, level);
                world.Player!.TeleportTo(new(home.X + led, level + .1f, home.Z));
            }
            return most > 120;
        }, "him to follow", 60);
        check(quick is > 8f and < 12.5f, $"on a server he follows for {most:0} m, twice the old leash, at {quick:0.0} m/s");
        if (legged) check(game.Actors.LegsOf(npc.Id)!.FeetForTest.Count(f => f.Down) >= 2, "on his own feet");
        me.DebugUnkillable = false;
        world.Player!.TeleportTo(Beside(120, 0));
    }
}
