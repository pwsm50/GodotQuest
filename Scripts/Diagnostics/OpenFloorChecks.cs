using CampCheck.Shared;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Floors that EverQuest left open from below. CAMP_CHECK_FEEL_ONLY=floors, which also takes pictures in North Freeport.</summary>
internal static class OpenFloorChecks
{
    internal static void Rules(Action<bool, string> check)
    {
        static MeshSurfaceData Sheet(int material, float y, bool up, float side = 4) => new()
        {
            MaterialId = material, Indices = up ? [0, 2, 1, 0, 3, 2] : [0, 1, 2, 0, 2, 3],
            Positions = [0, y, 0, side, y, 0, side, y, side, 0, y, side],
            Normals = Enumerable.Repeat(new[] { 0f, up ? 1f : -1f, 0f }, 4).SelectMany(n => n).ToArray(), Uvs = new float[8],
        };
        static int Added(params MeshSurfaceData[] sheets) => OpenFloors.Close([.. sheets], material => material == 0);
        check(Added(Sheet(0, 0, true), Sheet(0, 5, true)) == 2, "a floor over a room without a ceiling gets an underside");
        check(Added(Sheet(0, 0, true), Sheet(0, 4, false), Sheet(0, 5, true)) == 0, "a floor with a ceiling under it stays as it is");
        check(Added(Sheet(0, 0, true), Sheet(0, 5, true), Sheet(0, 5, false)) == 0, "a floor and a ceiling at the same height do not get a third surface between them");
        check(Added(Sheet(0, 0, true), Sheet(1, 5, true)) == 0 && Added(Sheet(0, 0, true)) == 0, "water, glass and plain ground stay as they are");
        check(Added(Sheet(0, 0, true), Sheet(1, 4, false), Sheet(0, 5, true)) == 0, "a skylight still shows the sky");
        check(Added(Sheet(0, 0, true), Sheet(1, 1, true), Sheet(1, 1, false), Sheet(0, 5, true)) == 2, "a floor over water gets an underside");
        check(Added(Sheet(0, 0, false), Sheet(0, 5, false)) == 2, "a ceiling that shows from above gets a top");
        var pair = new List<MeshSurfaceData> { Sheet(0, 0, true), Sheet(0, 5, true) };
        OpenFloors.Close(pair, _ => true);
        var (p, n, i) = (pair[1].Positions, pair[1].Normals, pair[1].Indices);
        int a = i[6] * 3, b = i[7] * 3, c = i[8] * 3;
        float faces = (p[b + 2] - p[a + 2]) * (p[c] - p[a]) - (p[b] - p[a]) * (p[c + 2] - p[a + 2]);
        check(pair[1].TriangleCount == 4 && faces < 0 && n[a + 1] == -1f, "the underside faces down");
    }

    internal static async Task<bool> Run(GameplaySession game, WorldSession world, Func<string, double, Task> capture)
    {
        bool ok = true;
        Rules((good, text) => { GD.Print($"FLOORS {(good ? "ok  " : "FAIL")} {text}"); ok &= good; });
        GD.Print($"FLOORS {world.ZoneCode}: {world.Zone.Undersides} of {world.Zone.Triangles} triangles are undersides");
        if (world.ZoneCode != "freportn" || DisplayServer.GetName().Equals("headless", StringComparison.OrdinalIgnoreCase)) return ok;
        world.Player!.InputEnabled = false;
        world.Hud.Hide();
        game.ActionBar.Hide();
        game.Chat.Hide();
        var camera = new Camera3D { Fov = 70, Far = 1800 };
        game.AddChild(camera);
        camera.MakeCurrent();
        const float foot = .3048f;
        // Lanis Herion stands on the balcony at 342, 67.
        foreach (var (name, from) in new[] { ("pool", new Vector3(-105, -24, 352)), ("under", new Vector3(-74, -26, 349)), ("above", new Vector3(-100, 12, 352)) })
        {
            camera.GlobalPosition = from * foot;
            camera.LookAt(new Vector3(-67, 3, 344) * foot);
            await capture("floors-" + name, .8);
        }
        return ok;
    }
}
