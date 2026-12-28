using CampCheck.Game;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// The shadowed men: what they hold, whether they can be clicked, and how faint they are by day and by night.
/// CAMP_CHECK_FEEL_ONLY=shadow with --zone. With a display it also takes pictures. docs/reference/shadowmen.md
/// </summary>
internal static class ShadowmanChecks
{
    private static bool _ok;
    private static void Check(bool good, string text) { GD.Print($"SHADOW {(good ? "ok  " : "FAIL")} {text}"); _ok &= good; }

    /// <summary>A dry, flat and open place, the way it is longest, and what finds the ground there.</summary>
    internal static (Vector3 Spot, Vector3 Way, Func<Vector3, Vector3?> Ground) Clearing(GameplaySession game, WorldSession world)
    {
        var space = game.GetViewport().World3D.DirectSpaceState;
        float Free(Vector3 from, Vector3 way) => space.IntersectRay(PhysicsRayQueryParameters3D.Create(from, from + way * 14f, 1)) is { Count: > 0 } hit ? from.DistanceTo((Vector3)hit["position"]) : 14f;
        Vector3? Ground(Vector3 at) => space.IntersectRay(PhysicsRayQueryParameters3D.Create(at + Vector3.Up * 3, at + Vector3.Down * 4, 1)) is { Count: > 0 } hit ? (Vector3)hit["position"] : null;
        var ways = Enumerable.Range(0, 16).Select(i => Vector3.Forward.Rotated(Vector3.Up, i * Mathf.Pi / 8)).ToArray();
        float Open(Vector3 at) => ways.Min(w => Free(at + Vector3.Up * 1.4f, w)) - ways.Max(w => Ground(at + w * 4) is { } g ? MathF.Abs(g.Y - at.Y) * 3 : 20);
        var spot = game.Content.Npcs.Where(n => n.IsAlive).Select(n => new Vector3(n.WorldX, n.WorldY, n.WorldZ)).Append(world.PlayerSpawn).Take(150).MaxBy(Open);
        var way = ways.MaxBy(w => Free(spot + Vector3.Up * 1.4f, w) + Free(spot + Vector3.Up * 1.4f, -w));
        return (spot, way, Ground);
    }

    internal static async Task<bool> Run(GameplaySession game, WorldSession world, Func<string, double, Task>? capture)
    {
        _ok = true;
        async Task Frames(int count) { for (int i = 0; i < count; i++) await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame); }
        var player = world.Player!;
        game.Character.DebugUnkillable = true;
        player.InputEnabled = false;

        var (spot, way, Ground) = Clearing(game, world);
        var side = way.Cross(Vector3.Up);
        player.TeleportTo(spot - way * 6.5f - side * 3.4f);

        SpawnedNpc Place(int type, int number, string name = "a shadowed man", string id = "shadow")
        {
            var at = spot + side * (number * 1.9f - 2.85f);
            at = Ground(at) ?? at;
            var npc = game.SpawnForTest(new NpcDef
            {
                Id = $"debug_{id}_{number}", Name = name, Kind = NpcKind.Mob, IsAttackable = true, ModelCode = "ivm", Level = 24, HeightFeet = 6, MaxHp = 700, SourceType = type,
                AttackDelaySeconds = 2, RespawnSeconds = float.PositiveInfinity, OffsetX = at.X - game.Content.OriginX, OffsetZ = at.Z - game.Content.OriginZ, GroundHintY = at.Y,
            });
            npc.Yaw = MathF.Atan2(-way.X, -way.Z) + (number - 1.5f) * .25f;
            return npc;
        }
        // Nobody else walks through the pictures.
        foreach (var other in game.Content.Npcs.Where(n => new Vector3(n.WorldX, n.WorldY, n.WorldZ).DistanceTo(spot) < 60).ToArray()) game.Content.Vanish(other);
        // Two weapons, one for both hands, the book and the ball.
        var men = new[] { 21033, 21002, 21001, 21000 }.Select((type, i) => Place(type, i)).ToArray();
        await Frames(3);
        foreach (var man in men)
        {
            var held = LootTables.InHands(world.ZoneCode, man)!;
            var drops = LootTables.Roll(world.ZoneCode, man.Def, new Random(man.LootSeed)).Drops.Select(d => ItemDatabase.Get(d.Id)!).ToArray();
            GD.Print($"SHADOW {man.Id} holds {string.Join(" ", game.Actors.InHands(man.Id))}, carries {string.Join(", ", drops.Select(d => d.Name))}");
            Check(game.Actors.InHands(man.Id).Length == held.Count(h => h != "") && held[0] != "", $"{man.Id} shows what it holds");
            float low = NearMobTemplate.SkinBounds(game.Actors.BodyOf(man.Id)!, null)?.Position.Y ?? 9;
            Check(low is > -.08f and < .08f, $"{man.Id} stands on the ground ({low:0.00} m), {game.Actors.GetActorHeight(man.Id):0.00} m tall");
        }
        Check(game.Actors.InHands(men[0].Id).Length == 2 && game.Actors.InHands(men[1].Id).Length == 1, "two weapons and a two-handed one");
        var seeds = Enumerable.Range(0, 400).Select(seed => { men[0].LootSeed = seed; return string.Join("+", LootTables.InHands(world.ZoneCode, men[0])!); }).ToArray();
        Check(seeds.Distinct().Count() > 20 && seeds.All(s => !s.StartsWith('+') && !s.EndsWith('+')), $"{seeds.Distinct().Count()} different pairs of weapons");
        await Frames(2);
        Check(string.Join("+", game.Actors.InHands(men[0].Id).Select(h => h.Split(':')[1])) == seeds[^1], "new weapons after coming up again");
        int before = men[0].LootSeed;
        string folder = Path.Combine(CharacterSave.TestFolder!, "world");
        game.CaptureWorld("check").Write(folder);
        men[0].LootSeed = before + 1;
        game.RestoreWorld(folder, "check");
        Check(men[0].LootSeed == before, "the same weapons after loading");
        var hidden = Place(0, 4, "", "nobody");
        Check(NearMobTemplate.FindAll<MeshInstance3D>(game.Actors.BodyOf(hidden.Id)!).All(m => m.Mesh == null), "a trigger without a name stays unseen");
        game.Actors.RemoveActor(hidden.Id);

        var camera = new Camera3D { Fov = 60 };
        game.AddChild(camera);
        camera.MakeCurrent();
        void Look(Vector3 from, Vector3 at) { camera.GlobalPosition = from; camera.LookAt(at); }
        var front = spot - way * 6f + Vector3.Up * 2f;
        Look(front, spot + Vector3.Up * 1f);
        await Frames(3);
        game.Actors.ShowNames = false;
        await Frames(2);
        foreach (var man in men)
        {
            // Spread over the body as it is drawn, swings included. Skeleton3D's own bones leave those out.
            var skin = NearMobTemplate.FindAll<MeshInstance3D>(game.Actors.BodyOf(man.Id)!).First(m => m.Mesh != null && m.Skin != null);
            var shape = BodyShape.Read(skin.Mesh);
            var surface = shape.Surfaces.MaxBy(s => s.Corners.Length);
            var points = shape.Posed(skin, surface).ToArray();
            var hits = Enumerable.Range(0, 40).Select(n => n * (surface.Corners.Length / 3) / 40 * 3)
                .Select(t => skin.GlobalTransform * ((points[surface.Corners[t]] + points[surface.Corners[t + 1]] + points[surface.Corners[t + 2]]) / 3))
                .Select(at => game.Actors.PickVisible(camera, camera.UnprojectPosition(at))?.Id ?? "nothing").ToArray();
            Check(hits.Count(id => id == man.Id) >= 38, $"{man.Id} can be clicked all over the body ({hits.Count(id => id == man.Id)} of 40)");
        }
        game.Actors.ShowNames = true;
        if (capture == null) return Fight();

        foreach (var window in game.FindChildren("*", "CanvasLayer", true, false).OfType<CanvasLayer>()) window.Hide();
        game.ActionBar.Hide();
        game.Chat.Hide();
        world.Hud.Hide();
        string zone = world.ZoneCode;
        Task Shoot(string name) => capture($"shadow-{zone}-{name}", .15);
        var bodies = men.SelectMany(m => NearMobTemplate.FindAll<MeshInstance3D>(game.Actors.BodyOf(m.Id)!)).Where(m => m.MaterialOverride is ShaderMaterial).ToArray();
        Check(bodies.Length == 4, "four faint bodies");
        // How far each pixel of the bodies differs from the same picture without them, on the 0 to 255 scale of the screen.
        async Task Measure(string name)
        {
            Engine.TimeScale = 0;
            async Task<Image> Grab() { await Frames(3); await game.ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw); return game.GetViewport().GetTexture().GetImage(); }
            using var with = await Grab();
            foreach (var body in bodies) body.Hide();
            using var without = await Grab();
            // Rain and glows move by themselves. What differs between two pictures without the bodies does not count.
            using var again = await Grab();
            foreach (var body in bodies) body.Show();
            Engine.TimeScale = 1;
            var differences = new List<float>();
            double behind = 0;
            int moving = 0;
            for (int y = 0; y < with.GetHeight(); y += 2)
                for (int x = 0; x < with.GetWidth(); x += 2)
                {
                    Color a = with.GetPixel(x, y), b = without.GetPixel(x, y), c = again.GetPixel(x, y);
                    if (MathF.Abs(b.R - c.R) + MathF.Abs(b.G - c.G) + MathF.Abs(b.B - c.B) > .004f) { moving++; continue; }
                    float d = (a.R - b.R + a.G - b.G + a.B - b.B) * 85f;
                    if (MathF.Abs(d) < .9f) continue;
                    differences.Add(d);
                    behind += (b.R + b.G + b.B) * 85f;
                }
            differences.Sort();
            float At(double part) => differences.Count == 0 ? 0 : differences[(int)(part * (differences.Count - 1))];
            float typical = differences.Count == 0 ? 0 : differences.Average(MathF.Abs);
            GD.Print($"SHADOW {zone} {name}: {differences.Count} points differ by {typical:0.0}, from {At(.02):0} to {At(.98):0}, before a background of {behind / Math.Max(1, differences.Count):0}, {moving} points moved by themselves");
            Check(differences.Count > 1500 && typical is > 1.5f and < 22f, $"{name}: faint but there");
        }
        foreach (double hour in world.Sky.Mood.Indoors || world.Sky.Mood.Hour != null ? new[] { 13.0 } : [13.0, 0.0])
        {
            string time = hour == 0 ? "night" : "day";
            GameClock.SkipTo(hour);
            Weather.Force(zone, Falling.Dry, 0);
            Look(front, spot + Vector3.Up);
            await game.ToSignal(game.GetTree().CreateTimer(1.2), SceneTreeTimer.SignalName.Timeout);
            game.Actors.ShowNames = false;
            await Measure(time);
            await Shoot(time + "-still");
            Look(spot + side * -1.9f - way * 2.6f + Vector3.Up * 1.7f, spot + side * -1.9f + Vector3.Up * 1.1f);
            await Shoot(time + "-close");
            Look(front, spot + Vector3.Up);
            // Walking, by moving them as the server would.
            for (int i = 0; i < 40; i++)
            {
                float step = (float)game.GetProcessDeltaTime() * 2.2f * (hour == 0 ? -1 : 1);
                foreach (var man in men) (man.WorldX, man.WorldZ) = (man.WorldX + side.X * step, man.WorldZ + side.Z * step);
                await Frames(1);
            }
            await capture($"shadow-{zone}-{time}-walk", 0);
            foreach (var man in men) game.Actors.PlayOneShot(man.Id, AvatarAnimState.Attack);
            await capture($"shadow-{zone}-{time}-fight", .3);
            foreach (var man in men) game.Actors.PlayOneShot(man.Id, AvatarAnimState.Cast);
            await capture($"shadow-{zone}-{time}-cast", .6);
            game.Actors.ShowNames = true;
        }
        var settings = new GameSettings(false) { OutlineTargets = false };
        game.Actors.ConfigureMarker(settings, game.Character);
        game.Actors.SetTarget(men[2]);
        await Shoot("ring");
        settings.OutlineTargets = true;
        game.Actors.InvalidateMarker();
        await Shoot("outline");
        game.Actors.SetTarget(null);
        bool fought = Fight();
        foreach (var window in game.FindChildren("*", "CanvasLayer", true, false).OfType<CanvasLayer>()) window.Hide();
        Look(front, spot);
        await capture($"shadow-{zone}-corpse", 2.2);
        return fought;

        bool Fight()
        {
            string[] held = LootTables.InHands(world.ZoneCode, men[0])!;
            foreach (var man in men.Take(2)) game.Combat.DebugKill(game.Combat.Mobs.First(m => m.DefId == man.Id));
            Check(!men[0].IsAlive && game.Actors.CorpseCount >= 2, "they die and leave a body");
            var remains = game.Loot.Pending.FirstOrDefault(r => r.Held?.SequenceEqual(held) == true);
            Check(remains != null, "the body still holds the same weapons");
            Check(remains != null && held.All(h => remains.Drops.Any(d => ItemDatabase.Get(d.Id)?.WeaponVisual?.EqModelCode == h)), "and they can be looted");
            return _ok;
        }
    }
}
