using CampCheck.Shared;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Banners and fences that EverQuest made of two sheets back to back. CAMP_CHECK_FEEL_ONLY=banners, which also takes pictures in Chardok.</summary>
internal static class TwoSidesChecks
{
    private const int Holes = 0, Cloth = 1, Glass = 2;

    internal static void Rules(Action<bool, string> check)
    {
        // An upright sheet 2 m wide and 1 m high. Turned ones look toward -Z and are cut along the other diagonal.
        static MeshSurfaceData Sheet(int material, float y, bool turned, float z = 0) => new()
        {
            MaterialId = material, Indices = turned ? [1, 0, 3, 1, 3, 2] : [0, 1, 2, 0, 2, 3],
            Positions = [0, y, z, 2, y, z, 2, y + 1, z, 0, y + 1, z], Normals = Enumerable.Repeat(new[] { 0f, 1f, 0f }, 4).SelectMany(n => n).ToArray(), Uvs = [0, 1, 1, 1, 1, 0, 0, 0],
        };
        static (int Paired, List<MeshSurfaceData> Parts, List<Material> Materials) Part(params MeshSurfaceData[] sheets)
        {
            var materials = new List<Material>
            {
                new StandardMaterial3D { Transparency = BaseMaterial3D.TransparencyEnum.AlphaScissor, CullMode = BaseMaterial3D.CullModeEnum.Disabled },
                new StandardMaterial3D { CullMode = BaseMaterial3D.CullModeEnum.Back },
                new StandardMaterial3D { Transparency = BaseMaterial3D.TransparencyEnum.Alpha, CullMode = BaseMaterial3D.CullModeEnum.Disabled },
            };
            // Each in a cell of its own, as front and back can fall into two.
            var cells = sheets.Select(s => new List<MeshSurfaceData> { s }).ToArray();
            int paired = TwoSides.Part(cells, materials);
            return (paired, [.. cells.SelectMany(c => c)], materials);
        }

        var pair = Part(Sheet(Holes, 0, false), Sheet(Holes, 0, true));
        check(pair.Paired == 4 && pair.Parts.Sum(p => p.TriangleCount) == 4 && pair.Parts.All(p => pair.Materials[p.MaterialId] is StandardMaterial3D { CullMode: BaseMaterial3D.CullModeEnum.Back, Transparency: BaseMaterial3D.TransparencyEnum.AlphaScissor }), "two sheets back to back show from their front only");
        check(pair.Parts.All(p => p.Normals[1] == 1f), "leaves keep the light of the ground");
        check(Part(Sheet(Holes, 0, false)).Paired == 0 && Part(Sheet(Holes, 0, false), Sheet(Holes, 0, false)).Paired == 0, "a sheet without another side still shows from both");
        check(Part(Sheet(Holes, 0, false), Sheet(Holes, 0, true, .5f)).Paired == 0, "a sheet farther behind is not its other side");
        check(Part(Sheet(Glass, 0, false), Sheet(Glass, 0, true)).Paired == 0, "glass and water stay as they are");
        var mixed = Part(Sheet(Holes, 0, false), Sheet(Cloth, 0, true));
        check(mixed.Paired == 2 && mixed.Parts.Any(p => p.MaterialId == Cloth), "a solid sheet can be the other side");
        var swaying = Sheet(Holes, 0, false);
        swaying.Sway = new float[8];
        check(Part(swaying, Sheet(Holes, 5, true)).Paired == 0, "swaying leaves are left alone");
        var banner = Part(Sheet(Holes, 0, false), Sheet(Holes, 0, true), Sheet(Holes, 1, false), Sheet(Holes, 1, true), Sheet(Cloth, 2, false), Sheet(Cloth, 2, true));
        var fringe = banner.Parts.Where(p => p.MaterialId != Cloth).ToList();
        check(banner.Paired == 8 && fringe.Sum(p => p.TriangleCount) == 8 && fringe.All(p => Mathf.Abs(p.Normals[2]) > .99f && p.Normals[2] == (Faces(p) ? 1 : -1)), "the fringe of a banner is lit like the cloth above it");

        static bool Faces(MeshSurfaceData s)
        {
            int a = s.Indices[0] * 3, b = s.Indices[1] * 3, c = s.Indices[2] * 3;
            var p = s.Positions;
            return (p[b] - p[a]) * (p[c + 1] - p[a + 1]) - (p[b + 1] - p[a + 1]) * (p[c] - p[a]) > 0;
        }
    }

    internal static async Task<bool> Run(GameplaySession game, WorldSession world, Func<string, double, Task> capture)
    {
        bool ok = true;
        void Check(bool good, string text) { GD.Print($"BANNERS {(good ? "ok  " : "FAIL")} {text}"); ok &= good; }
        Rules(Check);
        int paired = world.Zone.GetChildren().OfType<MeshInstance3D>().Sum(block => Enumerable.Range(0, block.Mesh.GetSurfaceCount())
            .Where(i => block.Mesh.SurfaceGetMaterial(i) is StandardMaterial3D { CullMode: BaseMaterial3D.CullModeEnum.Back, Transparency: BaseMaterial3D.TransparencyEnum.AlphaScissor })
            .Sum(i => ((ArrayMesh)block.Mesh).SurfaceGetArrayIndexLen(i) / 3));
        GD.Print($"BANNERS {world.ZoneCode}: {paired} sheets have their other side");
        if (world.ZoneCode != "chardok") return ok;
        // Eight banners with a fringe of 72 triangles each.
        Check(paired >= 576, "the fringes of the banners show from their front only");
        if (DisplayServer.GetName().Equals("headless", StringComparison.OrdinalIgnoreCase)) return ok;
        world.Player!.InputEnabled = false;
        world.Hud.Hide();
        game.ActionBar.Hide();
        game.Chat.Hide();
        var camera = new Camera3D { Fov = 60, Far = 1800 };
        game.AddChild(camera);
        camera.MakeCurrent();
        const float foot = .3048f;
        foreach (var (name, banner, from) in new[]
        {
            ("near", new Vector3(32.3f, -267, 398.4f), new Vector3(6, -6, -24)), ("aside", new Vector3(32.3f, -267, 398.4f), new Vector3(16, -6.5f, -22)),
            ("other", new Vector3(1024.6f, -253, 950.9f), new Vector3(4, -6, 26)), ("far", new Vector3(1024.9f, -253, 1028.1f), new Vector3(6, -4, -60)),
        })
        {
            camera.GlobalPosition = (banner + from) * foot;
            camera.LookAt((banner + Vector3.Down * 4) * foot);
            await capture("banners-" + name, .8);
        }
        return ok;
    }
}
