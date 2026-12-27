using CampCheck.Game;
using CampCheck.Game.Content;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// The sludge of whichever zone is loaded: nothing painted left, swimming as before, the view from under it, filth that sticks
/// and comes off, pictures, and what it costs. CAMP_CHECK_FEEL_ONLY=sludge. CAMP_CHECK_SLUDGE_AT=x,y picks the place by server coordinates.
/// </summary>
internal static class SludgeChecks
{
    internal static async Task<bool> Run(GameplaySession game, WorldSession world, Func<string, double, Task> capture)
    {
        bool ok = true;
        void Check(bool good, string text) { GD.Print($"SLUDGE {(good ? "ok  " : "FAIL")} {text}"); ok &= good; }
        async Task Wait(double seconds) => await game.ToSignal(game.GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);
        string zone = world.ZoneCode;
        bool display = !DisplayServer.GetName().Equals("headless", StringComparison.OrdinalIgnoreCase);
        var sheets = SludgeSurface.In(world.Zone);
        Check(sheets.Count > 0 && sheets.Count == world.Meta.Materials.Count(m => SludgeSurface.Classify(m.Name)), $"{zone}: {sheets.Count} materials of sludge: {string.Join(' ', sheets.Select(m => m.ResourceName))}");

        // In the afternoon, so that pictures can be compared.
        GameClock.Fixed = 16 * 60 + 3 * 24 * 60;
        var player = world.Player!;
        game.Character.DebugUnkillable = true;
        player.SetTestInput(Vector2.Zero);
        Camera3D? camera = null;
        if (display)
        {
            foreach (var window in game.FindChildren("*", "CanvasLayer", true, false).OfType<CanvasLayer>()) window.Hide();
            world.Hud.Hide();
            camera = new Camera3D { Fov = 68, Far = 1800 };
            game.AddChild(camera);
            camera.MakeCurrent();
        }
        if (world.Water is not { HasSludge: true } water)
        {
            // Only sheets to look at, with no volume of their own.
            GD.Print($"SLUDGE {zone} has nothing to swim in that is sludge");
            if (camera != null)
                foreach (bool falls in new[] { false, true })
                    if (Sheet(world.Zone, falls) is { } sheet)
                    {
                        camera.GlobalPosition = sheet.At + (sheet.Out * (falls ? 9f : 3f) + (falls ? Vector3.Zero : new Vector3(3, 0, 3)));
                        camera.LookAt(sheet.At, MathF.Abs(sheet.Out.Y) > .95f && falls ? Vector3.Forward : Vector3.Up);
                        await capture($"sludge-{zone}-{(falls ? "fall" : "sheet")}", 1);
                    }
            return ok;
        }

        var spots = LavaChecks.Spots(world, water.IsSludge);
        Check(spots.Count > 0, $"{spots.Count} places in it, deepest {(spots.Count > 0 ? spots.Max(s => s.Top - s.Bed.Y) : 0):F1} m");
        if (spots.Count == 0) return false;
        bool Open(Vector3 bed, float top) => Enumerable.Range(0, 8).All(a => water.IsSludge(new Vector3(bed.X, top - .5f, bed.Z) + Vector3.Forward.Rotated(Vector3.Up, a * Mathf.Pi / 4) * 6f));
        var deep = spots.OrderByDescending(s => Open(s.Bed, s.Top)).ThenByDescending(s => MathF.Min(s.Top - s.Bed.Y, 9f)).First();
        if (OS.GetEnvironment("CAMP_CHECK_SLUDGE_AT") is { Length: > 0 } wanted)
        {
            float[] at = wanted.Split(',').Select(v => float.Parse(v, System.Globalization.CultureInfo.InvariantCulture)).ToArray();
            var spot = spots[0].Bed;
            Vector3 zero = water.ToServer(Vector3.Zero), east = water.ToServer(Vector3.Right) - zero, south = water.ToServer(Vector3.Back) - zero;
            float turn = east.X * south.Y - east.Y * south.X;
            (float a, float b) = (at[0] - zero.X, at[1] - zero.Y);
            (spot.X, spot.Z) = ((a * south.Y - b * south.X) / turn, (east.X * b - east.Y * a) / turn);
            for (spot.Y = world.Meta.Bounds.MaxY; spot.Y > world.Meta.Bounds.MinY && !water.IsSludge(spot);) spot.Y -= .05f;
            float bed = world.SampleFloorNear(spot.X, spot.Z, spot.Y, 80, .1f, float.NaN);
            if (!float.IsNaN(bed)) deep = (spot with { Y = bed }, spot.Y);
        }
        foreach (var n in game.Content.Npcs.Where(n => n.IsAlive && new Vector2(n.WorldX - deep.Bed.X, n.WorldZ - deep.Bed.Z).Length() < 60).ToArray()) game.Content.NotifyNpcKilled(n.Id);
        float depth = deep.Top - deep.Bed.Y;
        var life = game.Sounds.GetNode<SludgeLife>("SludgeLife");
        var view = world.WorldRoot.GetNode<UnderwaterView>("UnderwaterView");
        player.TeleportTo(new Vector3(deep.Bed.X, MathF.Max(deep.Bed.Y + .1f, deep.Top - 1.5f), deep.Bed.Z));
        await Wait(4);
        GD.Print($"SLUDGE at {deep.Bed}, {depth:F1} m deep, server {water.ToServer(deep.Bed)}");
        Check(depth < 1.6f || player.IsSwimming, $"swims in it: {player.IsSwimming}, burns: {player.IsBurning}");
        Check(life.Filth > .99f && life.Reach > (depth < 1.6f ? .2f : 1f), $"filthy {life.Filth:F2} up to {life.Reach:F2} of the body");
        Check(NearMobTemplate.FindAll<MeshInstance3D>(player.ModelRoot).All(m => m.MaterialOverlay != null), "all of the body and gear is covered");
        Check(life.Alive > 20, $"{life.Alive} bubbles, {life.Burst} big ones burst so far");

        if (camera != null)
        {
            var body = player.GlobalPosition;
            var away = Enumerable.Range(0, 24).Select(a => Vector3.Forward.Rotated(Vector3.Up, a * Mathf.Pi / 12))
                .MaxBy(d => Enumerable.Range(1, 30).TakeWhile(m => water.IsSludge(new Vector3(body.X, deep.Top - .3f, body.Z) + d * m)).Count());
            var middle = new Vector3(body.X, deep.Top, body.Z);
            // Some pools are small.
            float room = Math.Clamp(Enumerable.Range(1, 30).TakeWhile(m => water.IsSludge(new Vector3(body.X, deep.Top - .3f, body.Z) - away * m * .5f)).Count() * .5f, 1f, 5.5f);
            camera.GlobalPosition = middle - away * room + Vector3.Up * 2.6f;
            camera.LookAt(middle + away * 2f);
            await capture($"sludge-{zone}-surface", .5);
            camera.GlobalPosition = middle + away * 2f + Vector3.Up * 1.1f;
            camera.LookAt(middle + away * 6f + Vector3.Down * .6f);
            await capture($"sludge-{zone}-near", 1);
            // From the shore, across to the other side.
            var shore = middle;
            while (water.IsSludge(shore + Vector3.Down * .3f) && shore.DistanceTo(middle) < 60f) shore -= away * .5f;
            camera.GlobalPosition = shore - away * 1.5f + Vector3.Up * 3.4f;
            camera.LookAt(shore + away * 9f);
            await capture($"sludge-{zone}-bank", 1);
            var side = away.Rotated(Vector3.Up, Mathf.Pi / 2);
            var edge = middle;
            while (water.IsSludge(edge + Vector3.Down * .3f) && edge.DistanceTo(middle) < 60f) edge += side * .5f;
            camera.GlobalPosition = edge - side * 4f + Vector3.Up * 1.8f - away * 3f;
            camera.LookAt(edge);
            await capture($"sludge-{zone}-edge", 1);

            // As thin as on the character select screen, where someone who logged out in it is on show.
            foreach (var m in sheets) m.SetShaderParameter("veil", .2f);
            camera.GlobalPosition = middle - away * MathF.Min(room, 4f) + Vector3.Up * 1.6f;
            camera.LookAt(middle + Vector3.Down * .6f);
            await capture($"sludge-{zone}-select", .3);
            foreach (var m in sheets) m.SetShaderParameter("veil", 1f);

            float down = MathF.Max(deep.Bed.Y + .3f, deep.Top - 4f);
            player.TeleportTo(new Vector3(deep.Bed.X, down, deep.Bed.Z));
            var chest = new Vector3(deep.Bed.X, down + 1f, deep.Bed.Z);
            foreach (float far in new[] { 3f, CameraRig.FollowDistance })
            {
                camera.GlobalPosition = chest - away * MathF.Min(far, room < 5.5f ? room : far) + Vector3.Up * MathF.Min(far * .1f, deep.Top - chest.Y - .3f);
                camera.LookAt(chest);
                await capture($"sludge-{zone}-under{far:F0}", .6);
                Check(view is { Submerged: true, InSludge: true, InLava: false }, $"the view is in sludge {far:F1} m behind the character");
                player.TeleportTo(new Vector3(deep.Bed.X, down, deep.Bed.Z));
            }
            camera.LookAt(middle + away * 3f);
            await capture($"sludge-{zone}-up", .3);
            camera.GlobalPosition = middle - away * room + Vector3.Up * 2.6f;
            camera.LookAt(middle + away * 2f);
            await capture($"sludge-{zone}-surfacing", .25);
            Check(!view.Submerged, "the view clears above it");
        }

        // On dry land it drips, dries and falls off.
        Vector3 dry = world.PlayerSpawn;
        player.TeleportTo(dry);
        await Wait(1.5);
        Check(life.Filth > .99f && !player.IsSwimming, $"still filthy on land, {life.Filth:F2}");
        if (camera != null)
        {
            Vector3 chest = player.GlobalPosition + Vector3.Up * player.VisualHeightMeters * .55f;
            for (int turn = 0; turn < 2; turn++)
            {
                camera.GlobalPosition = chest + new Vector3(turn == 0 ? 2.2f : -2.2f, .5f, 1.4f);
                camera.LookAt(chest);
                await capture($"sludge-{zone}-coat{turn}", .3);
            }
        }
        // The rest of it at eight times the pace.
        double pace = Engine.TimeScale;
        Engine.TimeScale = 8;
        await Wait(SludgeLife.StickSeconds + SludgeLife.ShedSeconds / 2);
        float half = life.Filth;
        if (camera != null) { Engine.TimeScale = pace; await capture($"sludge-{zone}-coat-half", .1); Engine.TimeScale = 8; }
        await Wait(SludgeLife.ShedSeconds / 2 + 3);
        Engine.TimeScale = pace;
        Check(half is > .3f and < .7f && life.Filth == 0f, $"half of it is off later ({half:F2}), and in the end all ({life.Filth:F2})");
        Check(NearMobTemplate.FindAll<MeshInstance3D>(player.ModelRoot).All(m => m.MaterialOverlay == null), "the body is clean again");

        if (camera != null)
        {
            GD.Print($"SLUDGE {life.Burst} big bubbles burst near the player");
            // What it costs, against a flat color in its place and nothing else moving.
            camera.GlobalPosition = new Vector3(deep.Bed.X, deep.Top + 5f, deep.Bed.Z);
            camera.LookAt(new Vector3(deep.Bed.X + 14, deep.Top, deep.Bed.Z + 10));
            var rid = game.GetViewport().GetViewportRid();
            RenderingServer.ViewportSetMeasureRenderTime(rid, true);
            var flat = new Shader { Code = "shader_type spatial; void fragment() { ALBEDO = vec3(0.1, 0.1, 0.02); }" };
            var shaders = sheets.Select(m => m.Shader).ToArray();
            var times = new[] { new List<double>(), new List<double>() };
            for (int turn = 0; turn < 12; turn++)
            {
                for (int i = 0; i < sheets.Count; i++) sheets[i].Shader = turn % 2 == 0 ? shaders[i] : flat;
                for (int i = 0; i < 40; i++)
                {
                    await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
                    if (i >= 15) times[turn % 2].Add(RenderingServer.ViewportGetMeasuredRenderTimeGpu(rid));
                }
            }
            for (int i = 0; i < sheets.Count; i++) sheets[i].Shader = shaders[i];
            foreach (var list in times) list.Sort();
            GD.Print($"SLUDGE frame on the graphics card: {times[0][times[0].Count / 2]:F2} ms with sludge, {times[1][times[1].Count / 2]:F2} ms with a flat color, fastest tenth {times[0][times[0].Count / 10]:F2} and {times[1][times[1].Count / 10]:F2}, at {game.GetViewport().GetVisibleRect().Size}");
        }
        GD.Print($"SLUDGE finished {zone}: {(ok ? "ok" : "problems")}");
        return ok;
    }

    /// <summary>The middle of the largest triangle of sludge that lies flat or stands upright, and the way it faces.</summary>
    private static (Vector3 At, Vector3 Out)? Sheet(Node zone, bool upright)
    {
        (Vector3, Vector3)? best = null;
        float most = 0f;
        foreach (var node in NearMobTemplate.FindAll<MeshInstance3D>(zone))
            for (int i = 0; i < node.Mesh.GetSurfaceCount(); i++)
            {
                if (!SludgeSurface.Classify(node.Mesh.SurfaceGetMaterial(i)?.ResourceName ?? "")) continue;
                var data = node.Mesh.SurfaceGetArrays(i);
                var at = data[(int)Mesh.ArrayType.Vertex].AsVector3Array();
                var index = data[(int)Mesh.ArrayType.Index].AsInt32Array();
                for (int t = 0; t + 2 < index.Length; t += 3)
                {
                    Vector3 a = node.GlobalTransform * at[index[t]], b = node.GlobalTransform * at[index[t + 1]], c = node.GlobalTransform * at[index[t + 2]];
                    // Godot's front faces go clockwise.
                    Vector3 way = (c - a).Cross(b - a);
                    float size = way.Length();
                    way /= MathF.Max(size, 1e-6f);
                    if (size <= most || (upright ? MathF.Abs(way.Y) > .4f : way.Y < .9f)) continue;
                    (most, best) = (size, ((a + b + c) / 3f, way));
                }
            }
        return best;
    }
}
