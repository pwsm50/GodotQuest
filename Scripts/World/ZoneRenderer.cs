using Godot;

namespace CampCheck.World;

/// <summary>A square of the zone as one mesh, with one surface for each material.</summary>
/// <param name="Solid">False for what light passes through, such as water. It casts no shadow.</param>
/// <param name="Ground">What rain can lie on or run down, three points for each triangle. For water, its surface.</param>
internal sealed record ZoneBlock(int X, int Z, ArrayMesh Mesh, int Triangles, bool Solid, Vector3[] Ground)
{
    /// <summary>The still water in it, by material.</summary>
    internal List<(ShaderMaterial Look, Vector3[] Tops)> Waters { get; init; } = [];
    /// <summary>For a solid block, what its mesh was made of, surface by surface.</summary>
    internal CampCheck.Shared.MeshSurfaceData[] Surfaces { get; init; } = [];
    internal Material[] Materials { get; init; } = [];
}

/// <summary>
/// Draws the zone. A whole EverQuest zone has fewer triangles than one modern character, but thousands of small pieces,
/// and each piece costs the processor a draw call. So the zone is drawn in full detail at any distance, in large blocks.
/// </summary>
public partial class ZoneRenderer : Node3D
{
    /// <summary>The side of a block. Smaller ones hide more behind the camera, but make more draw calls.</summary>
    internal static readonly float BlockMeters = float.TryParse(OS.GetEnvironment("CAMP_CHECK_BLOCK_METERS"), out float side) ? side : 512f;

    public int BlockCount { get; private set; }
    public int DrawCount { get; private set; }
    public int Triangles { get; private set; }
    /// <summary>How many of the triangles close a floor that EverQuest left open from below.</summary>
    public int Undersides { get; private set; }

    /// <summary>The upper sides of the opaque blocks and of all water.</summary>
    internal Vector3[][] Ground { get; private set; } = [];
    internal Vector3[] Pools { get; private set; } = [];

    /// <summary>All still water by material, for the waves.</summary>
    internal List<(ShaderMaterial Look, Vector3[] Tops)> Waters { get; private set; } = [];

    /// <summary>What keeps the light of fires and lamps in.</summary>
    internal ZoneWalls Walls { get; private set; } = null!;
    /// <summary>Leaves out what walls hide from the camera.</summary>
    internal WallCulling Culling { get; private set; } = null!;
    /// <summary>The bleeding portal in the Feerrott.</summary>
    internal PortalNode? FearPortal { get; set; }

    internal void Build(List<ZoneBlock> blocks, int undersides, ZoneWalls walls)
    {
        Walls = walls;
        Undersides = undersides;
        Name = "Zone";
        Ground = blocks.Where(b => b.Solid && b.Ground.Length > 0).Select(b => b.Ground).ToArray();
        Pools = blocks.Where(b => !b.Solid).SelectMany(b => b.Ground).ToArray();
        Waters = blocks.SelectMany(b => b.Waters).GroupBy(w => w.Look).Select(g => (g.Key, g.SelectMany(w => w.Tops).ToArray())).ToList();
        Culling = new WallCulling();
        foreach (var block in blocks)
        {
            MeshInstance3D drawn;
            AddChild(drawn = new MeshInstance3D
            {
                Name = $"Block_{block.X}_{block.Z}_{(block.Solid ? "solid" : "clear")}",
                Mesh = block.Mesh,
                Layers = LightShadows.ZoneLayer,
                // Trees at its border lean out of it.
                ExtraCullMargin = 3f,
                CastShadow = block.Solid ? GeometryInstance3D.ShadowCastingSetting.On : GeometryInstance3D.ShadowCastingSetting.Off,
            });
            Limit(drawn, null);
            Culling.Take(drawn, block);
            BlockCount++;
            DrawCount += block.Mesh.GetSurfaceCount();
            Triangles += block.Triangles;
        }
        AddChild(Culling);
    }

    /// <summary>
    /// How far the view goes. The camera's own limit is a flat plane, so toward the sides of a wide picture it lets through what is
    /// up to twice as far away, and what is gone as soon as one looks at it.
    /// </summary>
    internal static float Reach
    {
        get => _reach;
        set
        {
            if (_reach == value) return;
            _reach = value;
            foreach (var zone in InWorld) zone.LimitAll();
        }
    }
    private static float _reach = CampCheck.UI.GameSettings.DefaultViewDistanceMeters;
    private static readonly List<ZoneRenderer> InWorld = new();
    private float _limited = _reach;
    public override void _EnterTree() { InWorld.Add(this); if (_limited != _reach) LimitAll(); }
    public override void _ExitTree() => InWorld.Remove(this);

    private void LimitAll()
    {
        _limited = _reach;
        Culling.Wake();
        // Other things hang here too, and have limits of their own.
        foreach (var drawn in GetChildren().Concat(Culling.GetChildren()).OfType<MeshInstance3D>()) if (drawn.HasMeta(Beyond)) Limit(drawn);
    }

    /// <summary>Godot measures to the middle of a piece, so everything within reach stays for sure.</summary>
    /// <param name="block">For a part of a block that takes its place: it shows wherever the block would.</param>
    internal static void Limit(MeshInstance3D drawn, Aabb? block)
    {
        Aabb box = drawn.Mesh.GetAabb(), whole = block ?? box;
        drawn.SetMeta(Beyond, whole.Size.Length() / 2f + whole.GetCenter().DistanceTo(box.GetCenter()) + 5f);
        Limit(drawn);
    }

    /// <summary>How much farther than <see cref="Reach"/> the middle of this piece may be, for whoever asks often. Asking Godot takes longer.</summary>
    internal static float BeyondOf(MeshInstance3D drawn) => RoundForTest ? (float)drawn.GetMeta(Beyond) : float.MaxValue;

    private static readonly StringName Beyond = "beyond";
    private static void Limit(MeshInstance3D drawn) => drawn.VisibilityRangeEnd = RoundForTest ? _reach + (float)drawn.GetMeta(Beyond) : 0f;
    internal static readonly bool RoundForTest = OS.GetEnvironment("CAMP_CHECK_REACH") != "flat";
}
