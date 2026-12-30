using CampCheck.Game.Content;
using Godot;

namespace CampCheck.World;

/// <summary>
/// The shrine in the Eastern Wastes whose orb leads into the Sleeper's Tomb (SHRINEGLOBE202, door 44). Stone, place, size and the click stay as they
/// are. The ball of flat faces becomes a round one one can look into, runes are cut into the ribs, their bands glow, and power climbs up them.
/// All sizes come from EverQuest's model at run time, by the names of its pictures. docs/reference/sleepers-tomb.md.
/// </summary>
internal sealed partial class ShrineOrbNode : Node3D
{
    private const float Sight = 700f, NearSight = 220f;
    internal Vector3 Middle { get; private set; }
    internal float Radius { get; private set; }
    internal int Ribs { get; private set; }
    private readonly List<ShaderMaterial> _looks = new();
    private readonly List<OmniLight3D> _lamps = new();

    internal static ShrineOrbNode? Make(DoorDef def, DoorModel model)
    {
        if (!def.Model.StartsWith("SHRINEGLOBE", StringComparison.OrdinalIgnoreCase)) return null;
        var ball = ShrineOrb.Corners(model.Mesh, "portglobshine");
        if (ball.Count < 12) return null;
        Vector3 low = ball.Aggregate(Vector3.Inf, (a, b) => a.Min(b)), high = ball.Aggregate(-Vector3.Inf, (a, b) => a.Max(b)), size = high - low;
        float most = MathF.Max(size.X, MathF.Max(size.Y, size.Z)), least = MathF.Min(size.X, MathF.Min(size.Y, size.Z));
        if (least < most * .7f || most < .5f) return null;
        var node = new ShrineOrbNode { Name = "ShrineOrb", Middle = (low + high) * .5f, Radius = most * .5f };
        node.Build(model);
        return node;
    }

    private ShaderMaterial Look(string shader, int priority = 0)
    {
        var look = TombMagic.Look(shader, priority);
        _looks.Add(look);
        return look;
    }

    private void Build(DoorModel model)
    {
        var orb = new SphereMesh { Radius = 1f, Height = 2f, RadialSegments = 96, Rings = 48, Material = Look("ward_orb") };
        var ball = TombMagic.Part("Orb", orb, Sight);
        (ball.Position, ball.Scale) = (Middle, Vector3.One * Radius);
        AddChild(ball);

        const float Halo = 5.2f;
        var shine = Look("ward_halo", 1);
        shine.SetShaderParameter("ball", 1f / Halo);
        var halo = TombMagic.Part("Halo", new QuadMesh { Size = new Vector2(2, 2), Material = shine }, 1100f);
        (halo.Position, halo.Scale, halo.CustomAabb) = (Middle, Vector3.One * Radius * Halo, new Aabb(-Vector3.One, Vector3.One * 2));
        AddChild(halo);

        var stone = ShrineOrb.Corners(model.Mesh, "portglobbase");
        float foot = stone.Count > 0 ? stone.Min(p => p.Y) : Middle.Y - Radius * 3f, top = Middle.Y - Radius * .8f;
        float wide = stone.Count > 0 ? stone.Max(p => new Vector2(p.X - Middle.X, p.Z - Middle.Z).Length()) : Radius * 3f;
        var ribs = ShrineOrb.Ribs(model.Mesh, Middle, foot, top);
        Ribs = ribs.Count;
        Stones(model, ribs, foot, top);
        for (int i = 0; i < ribs.Count; i++)
            for (int k = 0; k < 2; k++) Wisp(ribs[i], i, k);

        var specks = Look("ward_motes", 1);
        specks.SetShaderParameter("low_wide", wide * 1.05f);
        specks.SetShaderParameter("high_wide", Radius * 1.7f);
        specks.SetShaderParameter("pace", .034f);
        specks.SetShaderParameter("grain", .05f);
        var motes = TombMagic.Motes("Motes", 260, wide * 1.1f, Middle.Y + Radius * 1.6f - foot, NearSight, specks);
        motes.Position = new Vector3(Middle.X, foot, Middle.Z);
        AddChild(motes);

        // Cold mist that lies around its foot.
        var mist = TombMagic.Look("mist");
        mist.SetShaderParameter("lit_color", new Vector3(.40f, .50f, .82f));
        mist.SetShaderParameter("shade_color", new Vector3(.16f, .17f, .42f));
        var air = TombMagic.Part("Mist", FireVolumes.UnitBox(mist), NearSight);
        (air.Position, air.Scale) = (new Vector3(Middle.X, foot - .4f, Middle.Z), new Vector3(wide * 1.55f, Radius * .85f, wide * 1.55f));
        AddChild(air);

        // One lamp in the orb for the stone and the ice around, and one low between the ribs, which would otherwise be black inside.
        Lamp("Glow", Middle + Vector3.Down * Radius * .2f, new Color(.44f, .56f, 1f), Radius * 10f, 5.5f);
        Lamp("Hearth", new Vector3(Middle.X, Mathf.Lerp(foot, top, .45f), Middle.Z), new Color(.50f, .42f, 1f), wide * 1.7f, 4f);
    }

    private void Lamp(string name, Vector3 at, Color color, float range, float energy)
    {
        var lamp = TombMagic.Lamp(name, color, range, 320f);
        lamp.Position = at;
        lamp.SetMeta("energy", energy);
        _lamps.Add(lamp);
        AddChild(lamp);
    }

    /// <summary>EverQuest's own stone and bands, with the place on its rib noted at every corner.</summary>
    private void Stones(DoorModel model, List<ShrineOrb.Rib> ribs, float foot, float top)
    {
        for (int s = 0; s < model.Mesh.GetSurfaceCount(); s++)
        {
            var own = model.Mesh.SurfaceGetMaterial(s) as StandardMaterial3D;
            string picture = own?.ResourceName ?? "";
            if (picture.StartsWith("portglobshine", StringComparison.OrdinalIgnoreCase)) continue;
            bool band = picture.StartsWith("portgloblight", StringComparison.OrdinalIgnoreCase);
            using var arrays = model.Mesh.SurfaceGetArrays(s);
            if (own?.AlbedoTexture is not { } painted || !band && !picture.StartsWith("portglobbase", StringComparison.OrdinalIgnoreCase))
            {
                // Nothing of the shrine may go missing: what is unknown stays as EverQuest painted it.
                var plain = new ArrayMesh();
                plain.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays);
                if (own != null) plain.SurfaceSetMaterial(0, own);
                AddChild(TombMagic.Part($"Painted{s}", plain, 450f));
                continue;
            }
            var points = arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();
            var places = new float[points.Length * 4];
            for (int i = 0; i < points.Length; i++)
            {
                var off = points[i] - Middle;
                float angle = MathF.Atan2(off.Z, off.X), away = new Vector2(off.X, off.Z).Length();
                int rib = ribs.Count == 0 ? 0 : Enumerable.Range(0, ribs.Count).MinBy(r => MathF.Abs(Mathf.AngleDifference(ribs[r].Angle, angle)));
                float aside = ribs.Count == 0 ? 9f : Mathf.AngleDifference(ribs[rib].Angle, angle) * away;
                (places[i * 4], places[i * 4 + 1], places[i * 4 + 2], places[i * 4 + 3]) = (aside, points[i].Y - foot, rib, (points[i].Y - foot) / (top - foot));
            }
            var look = Look(band ? "ward_bands" : "ward_stone");
            look.SetShaderParameter("painted", painted);
            if (!band) look.SetShaderParameter("rune_size", Math.Clamp((top - foot) * .085f, .3f, 1.2f));
            // The bands lie on the stone.
            var mesh = TombMagic.Made(points, arrays[(int)Mesh.ArrayType.Normal].AsVector3Array(), arrays[(int)Mesh.ArrayType.TexUV].AsVector2Array(), places,
                arrays[(int)Mesh.ArrayType.Index].AsInt32Array(), look);
            var part = TombMagic.Part(band ? $"Bands{s}" : $"Stone{s}", mesh, 450f);
            if (!band) part.CastShadow = GeometryInstance3D.ShadowCastingSetting.On;
            AddChild(part);
        }
    }

    /// <summary>Power that climbs one rib and goes on around the orb.</summary>
    private void Wisp(ShrineOrb.Rib rib, int index, int which)
    {
        var path = rib.Path.Select(p => p + (p - Middle with { Y = p.Y }).Normalized() * .25f).ToList();
        for (int i = 1; i <= 16; i++)
        {
            float h = Mathf.Lerp(-.85f, .55f, i / 16f), a = rib.Angle + i / 16f * (which == 0 ? .8f : -1.1f);
            path.Add(Middle + new Vector3(MathF.Cos(a) * MathF.Cos(h), MathF.Sin(h), MathF.Sin(a) * MathF.Cos(h)) * Radius * (1.05f + .05f * which));
        }
        var look = Look("ward_wisp", 1);
        look.SetShaderParameter("color", which == 0 ? new Vector3(.30f, .60f, 1f) : new Vector3(.55f, .40f, 1f));
        look.SetShaderParameter("wide", which == 0 ? .34f : .24f);
        look.SetShaderParameter("power", .5f);
        look.SetShaderParameter("sway", .28f + .2f * which);
        look.SetShaderParameter("curls", 4f + which);
        AddChild(TombMagic.Ribbon($"Wisp{index}_{which}", path, index * .37f + which * .5f, 1f, NearSight, look));
    }

    public override void _Process(double delta)
    {
        float breath = TombMagic.Breath(TombMagic.Now(delta));
        foreach (var look in _looks) look.SetShaderParameter("breath", breath);
        // By day the snow is bright already.
        foreach (var lamp in _lamps) lamp.LightEnergy = lamp.GetMeta("energy").AsSingle() * (.7f + .5f * breath) * MathF.Max(FireLights.Strength, .35f);
    }
}

/// <summary>Finds the parts of the shrine in EverQuest's model.</summary>
internal static class ShrineOrb
{
    /// <summary>One rib: where it stands around the axis, and the way up its outer side.</summary>
    internal sealed record Rib(float Angle, IReadOnlyList<Vector3> Path);

    internal static List<Vector3> Corners(ArrayMesh mesh, string picture)
    {
        var all = new List<Vector3>();
        for (int s = 0; s < mesh.GetSurfaceCount(); s++)
            if (mesh.SurfaceGetMaterial(s)?.ResourceName.StartsWith(picture, StringComparison.OrdinalIgnoreCase) == true)
            {
                using var arrays = mesh.SurfaceGetArrays(s);
                var points = arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();
                foreach (int i in arrays[(int)Mesh.ArrayType.Index].AsInt32Array()) all.Add(points[i]);
            }
        return all;
    }

    /// <summary>
    /// Looks at the stone between a quarter and seven tenths of its height, where there are gaps between the ribs, and takes every stretch
    /// without a gap for one rib.
    /// </summary>
    internal static List<Rib> Ribs(ArrayMesh mesh, Vector3 middle, float foot, float top)
    {
        const int Turns = 180, Rows = 14;
        var corners = Corners(mesh, "portglobbase");
        var spots = new List<Vector3>();
        for (int i = 0; i + 2 < corners.Count; i += 3)
            for (int u = 0; u <= 12; u++)
                for (int v = 0; u + v <= 12; v++)
                    spots.Add(corners[i] + (corners[i + 1] - corners[i]) * (u / 12f) + (corners[i + 2] - corners[i]) * (v / 12f));
        float Angle(Vector3 p) => MathF.Atan2(p.Z - middle.Z, p.X - middle.X);
        float Up(Vector3 p) => (p.Y - foot) / (top - foot);
        var filled = new bool[Turns];
        foreach (var p in spots)
            if (Up(p) is > .25f and < .7f) filled[(int)(Mathf.PosMod(Angle(p), MathF.Tau) / MathF.Tau * Turns) % Turns] = true;
        int start = Array.IndexOf(filled, false);
        var ribs = new List<Rib>();
        if (start < 0 || !filled.Contains(true)) return ribs;
        for (int i = 0, run = 0; i <= Turns; i++)
        {
            if (i < Turns && filled[(start + i) % Turns]) { run++; continue; }
            if (run >= 3)
            {
                float angle = Mathf.Wrap((start + i - run * .5f) / Turns * MathF.Tau, -MathF.PI, MathF.PI);
                var beside = spots.Where(p => MathF.Abs(Mathf.AngleDifference(angle, Angle(p))) < .14f).ToArray();
                var path = new List<Vector3>();
                for (int row = 0; row < Rows; row++)
                {
                    float at = .03f + .94f * row / (Rows - 1f);
                    var near = beside.Where(p => MathF.Abs(Up(p) - at) < .06f).Select(p => new Vector2(p.X - middle.X, p.Z - middle.Z).Length()).ToArray();
                    if (near.Length > 0) path.Add(new Vector3(middle.X + MathF.Cos(angle) * near.Max(), foot + (top - foot) * at, middle.Z + MathF.Sin(angle) * near.Max()));
                }
                if (path.Count > 3) ribs.Add(new Rib(angle, path));
            }
            run = 0;
        }
        return ribs;
    }
}
