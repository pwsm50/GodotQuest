using System.Text.RegularExpressions;
using CampCheck.Shared;
using Godot;

namespace CampCheck.World;

/// <summary>
/// The five great crystals in the Sleeper's Tomb, one over each warder and the largest over the Sleeper. Takes the painted ones out of the zone
/// and puts crystals of the same shape in their place that one can look into. docs/reference/sleepers-tomb.md.
/// </summary>
internal sealed partial class WardCrystals
{
    [GeneratedRegex(@"^(d|tm|ta|tau|t\d+)_slgemtop1$")]
    private static partial Regex Name();

    /// <summary>The warders, which side of the Sleeper each lies on in x and z, and the color of the crystal, after the color of the dragon.</summary>
    internal static readonly (int Type, string Name, int X, int Z, Color Tint)[] Warders =
    [
        (128090, "Nanzata", -1, 1, new Color(.60f, .22f, 1f)), (128091, "Ventani", -1, -1, new Color(.36f, .92f, 1f)),
        (128092, "Tukaarak", 1, 1, new Color(.80f, .86f, 1f)), (128093, "Hraashna", 1, -1, new Color(.13f, .40f, 1f)),
    ];
    private static readonly Color Middle = new(.70f, .66f, 1f);

    private readonly HashSet<int> _ids = [];
    private readonly List<(Vector3 A, Vector3 B, Vector3 C)> _faces = new();

    internal WardCrystals(ZoneCacheMeta meta, string zone)
    {
        if (zone == TombMagic.Tomb) _ids = [.. meta.Materials.Where(m => Name().IsMatch(m.Name.Trim().ToLowerInvariant())).Select(m => m.Id)];
    }

    /// <summary>True when the surface belongs to a crystal and must not be drawn with the zone. Called off the main thread.</summary>
    internal bool Take(MeshSurfaceData s)
    {
        if (_ids.Count == 0 || !_ids.Contains(s.MaterialId)) return false;
        for (int i = 0; i + 2 < s.Indices.Length; i += 3)
            _faces.Add((FireVolumes.At(s, s.Indices[i]), FireVolumes.At(s, s.Indices[i + 1]), FireVolumes.At(s, s.Indices[i + 2])));
        return true;
    }

    /// <summary>Puts the crystals into the zone they were taken from. Does nothing in every other zone.</summary>
    internal void Hang(ZoneRenderer zone)
    {
        // The cells of the zone can cut a crystal into pieces, but two crystals are never near each other.
        var stones = new List<List<(Vector3 A, Vector3 B, Vector3 C)>>();
        foreach (var face in _faces)
        {
            if (stones.FirstOrDefault(s => s[0].A.DistanceTo(face.A) < 75f) is { } known) known.Add(face);
            else stones.Add([face]);
        }
        if (stones.Count == 0) return;
        var boxes = stones.Select(Box).ToArray();
        int middle = Array.IndexOf(boxes, boxes.MaxBy(b => b.Size.Y));
        var node = new WardCrystalsNode { Name = "WardCrystals" };
        zone.AddChild(node);
        for (int i = 0; i < stones.Count; i++)
        {
            var off = boxes[i].GetCenter() - boxes[middle].GetCenter();
            // A piece of the zone, as behind character select, may hold only one of them.
            int which = off.Length() < 20f ? -1 : Array.FindIndex(Warders, w => w.X == MathF.Sign(off.X) && w.Z == MathF.Sign(off.Z));
            node.Add(which, which < 0 ? Middle : Warders[which].Tint, boxes[i], Cut(stones[i], boxes[i].GetCenter()));
        }
        node.Link();
    }

    private static Aabb Box(List<(Vector3 A, Vector3 B, Vector3 C)> faces)
    {
        var box = new Aabb(faces[0].A, Vector3.Zero);
        foreach (var (a, b, c) in faces) box = box.Expand(a).Expand(b).Expand(c);
        return box;
    }

    /// <summary>Flat faces, and for every corner how far it is from each edge that is a real one. The two halves of a side have none between them.</summary>
    private static (Vector3[] Points, Vector3[] Normals, float[] Edges) Cut(List<(Vector3 A, Vector3 B, Vector3 C)> faces, Vector3 middle)
    {
        static Vector3I Key(Vector3 p) => (Vector3I)(p * 20f).Round();
        var ways = faces.Select(f => (f.B - f.A).Cross(f.C - f.A).Normalized()).ToArray();
        // Outward, whichever way the triangle is wound.
        for (int i = 0; i < ways.Length; i++)
        {
            var off = (faces[i].A + faces[i].B + faces[i].C) / 3f - middle;
            if (ways[i].Dot(off with { Y = off.Y * .25f }) < 0) ways[i] = -ways[i];
        }
        var beside = new Dictionary<(Vector3I, Vector3I), List<int>>();
        static (Vector3I, Vector3I) Edge(Vector3 a, Vector3 b) => Key(a) < Key(b) ? (Key(a), Key(b)) : (Key(b), Key(a));
        for (int i = 0; i < faces.Count; i++)
            foreach (var edge in new[] { Edge(faces[i].A, faces[i].B), Edge(faces[i].B, faces[i].C), Edge(faces[i].C, faces[i].A) })
            {
                if (!beside.TryGetValue(edge, out var list)) beside[edge] = list = [];
                list.Add(i);
            }
        var points = new Vector3[faces.Count * 3];
        var normals = new Vector3[points.Length];
        var edges = new float[points.Length * 4];
        for (int i = 0; i < faces.Count; i++)
        {
            var (a, b, c) = faces[i];
            // Godot draws the side from which the corners run clockwise.
            if ((b - a).Cross(c - a).Dot(ways[i]) > 0) (b, c) = (c, b);
            Vector3[] corners = [a, b, c];
            for (int k = 0; k < 3; k++)
            {
                (points[i * 3 + k], normals[i * 3 + k]) = (corners[k] - middle, ways[i]);
                for (int e = 0; e < 3; e++)
                {
                    var (from, to) = (corners[(e + 1) % 3], corners[(e + 2) % 3]);
                    bool flat = beside[Edge(from, to)].Any(o => o != i && ways[o].Dot(ways[i]) > .985f);
                    float away = e != k ? 0 : (corners[k] - from).Cross(to - from).Length() / MathF.Max(from.DistanceTo(to), .01f);
                    edges[(i * 3 + k) * 4 + e] = flat ? 50f : away;
                }
            }
        }
        return (points, normals, edges);
    }
}

/// <summary>The crystals in the zone, with the light under them and the power that runs from the warders to the one in the middle.</summary>
internal sealed partial class WardCrystalsNode : Node3D
{
    private const float Sight = 420f, LampSight = 200f, FadeSeconds = 4f;

    internal sealed class Stone
    {
        internal int Warder = -1;
        internal Aabb Box;
        internal float Power = 1f, Wanted = 1f;
        internal MeshInstance3D Body = null!;
        internal readonly List<ShaderMaterial> Looks = new();
        internal SpotLight3D Lamp = null!;
        internal OmniLight3D Glow = null!;
        internal float LampEnergy, GlowEnergy;
        internal Vector3 Tip => Box.GetCenter() with { Y = Box.Position.Y };
    }

    internal List<Stone> Stones { get; } = new();

    internal void Add(int warder, Color tint, Aabb box, (Vector3[] Points, Vector3[] Normals, float[] Edges) cut)
    {
        var stone = new Stone { Warder = warder, Box = box };
        var color = TombMagic.Of(tint);
        float wide = MathF.Max(box.Size.X, box.Size.Z) * .5f, tall = box.Size.Y, seed = .37f + .61f * (warder + 1);
        ShaderMaterial Look(string shader, string name)
        {
            var look = TombMagic.Look(shader);
            look.SetShaderParameter(name, color);
            stone.Looks.Add(look);
            return look;
        }
        var body = Look("ward_crystal", "tint");
        body.SetShaderParameter("wide", wide);
        body.SetShaderParameter("tall", tall);
        body.SetShaderParameter("seed", seed);
        string own = warder < 0 ? "Middle" : WardCrystals.Warders[warder].Name;
        stone.Body = TombMagic.Part($"Crystal{own}", TombMagic.Made(cut.Points, cut.Normals, null, cut.Edges, [.. Enumerable.Range(0, cut.Points.Length)], body));
        stone.Body.Position = box.GetCenter();
        AddChild(stone.Body);

        // Down to the dragon, and a little past the floor, which hides the rest.
        float deep = warder < 0 ? 88f : 44f, foot = warder < 0 ? 15f : 13f;
        var beam = TombMagic.Part($"Beam{own}", Cone(wide * .55f, foot, deep, Look("ward_beam", "color")), LampSight);
        beam.Position = stone.Tip + Vector3.Up * wide * .8f;
        AddChild(beam);
        var specks = Look("ward_motes", "color");
        specks.SetShaderParameter("other", new Vector3(.85f, .9f, 1f));
        specks.SetShaderParameter("low_wide", wide * 1.2f);
        specks.SetShaderParameter("high_wide", foot * .8f);
        specks.SetShaderParameter("pace", .022f);
        specks.SetShaderParameter("grain", .055f);
        var motes = TombMagic.Motes($"Motes{own}", warder < 0 ? 130 : 90, foot, -deep * .85f, 110f, specks);
        motes.Position = stone.Tip + Vector3.Up * 2f;
        AddChild(motes);

        AddChild(stone.Lamp = new SpotLight3D
        {
            Name = $"Lamp{own}", Position = stone.Tip + Vector3.Up * 2f, Rotation = new Vector3(-MathF.PI / 2, 0, 0), LightColor = tint.Lerp(Colors.White, .15f), SpotRange = deep * 1.5f,
            SpotAngle = Mathf.RadToDeg(MathF.Atan(foot * 1.5f / deep)), SpotAngleAttenuation = .7f, SpotAttenuation = .45f, LightSpecular = .7f, ShadowEnabled = false,
            DistanceFadeEnabled = true, DistanceFadeBegin = LampSight * .8f, DistanceFadeLength = LampSight * .2f,
        });
        AddChild(stone.Glow = TombMagic.Lamp($"Glow{own}", tint, tall * 1.25f, LampSight * .8f));
        stone.Glow.Position = box.GetCenter();
        (stone.LampEnergy, stone.GlowEnergy) = warder < 0 ? (8f, 2f) : (10f, 2f);
        Stones.Add(stone);
    }

    /// <summary>A current of power from the crystal of each warder to the one over the Sleeper.</summary>
    internal void Link()
    {
        if (Stones.Find(s => s.Warder < 0) is not { } middle) return;
        foreach (var stone in Stones)
        {
            if (stone == middle || stone.Warder < 0) continue;
            Vector3 from = stone.Box.GetCenter() + Vector3.Up * stone.Box.Size.Y * .1f, to = middle.Box.GetCenter();
            var path = Enumerable.Range(0, 49).Select(i => i / 48f).Select(t => from.Lerp(to, t) + Vector3.Down * 9f * 4f * t * (1 - t)).ToArray();
            for (int i = 0; i < 2; i++)
            {
                var look = TombMagic.Look("ward_wisp");
                look.SetShaderParameter("color", TombMagic.Of(WardCrystals.Warders[stone.Warder].Tint.Lerp(Colors.White, .1f)));
                look.SetShaderParameter("wide", i == 0 ? 1.7f : .9f);
                look.SetShaderParameter("sway", i == 0 ? 1.6f : 3.2f);
                look.SetShaderParameter("curls", 7f);
                look.SetShaderParameter("speed", .16f);
                look.SetMeta("strong", i == 0 ? .5f : .35f);
                stone.Looks.Add(look);
                AddChild(TombMagic.Ribbon($"Current{WardCrystals.Warders[stone.Warder].Name}{i}", path, .21f + .37f * stone.Warder + .5f * i, 4f, 0f, look));
            }
        }
    }

    private static ArrayMesh Cone(float top, float foot, float deep, ShaderMaterial look)
    {
        const int Around = 40;
        var points = new Vector3[(Around + 1) * 2];
        var normals = new Vector3[points.Length];
        var uvs = new Vector2[points.Length];
        var indices = new List<int>();
        for (int i = 0; i <= Around; i++)
        {
            var way = new Vector3(MathF.Cos(i * MathF.Tau / Around), 0, MathF.Sin(i * MathF.Tau / Around));
            for (int k = 0; k < 2; k++)
                (points[i * 2 + k], normals[i * 2 + k], uvs[i * 2 + k]) = (way * (k == 0 ? top : foot) + Vector3.Down * deep * k, way, new Vector2(i / (float)Around, k));
            if (i < Around) indices.AddRange([i * 2, i * 2 + 1, i * 2 + 2, i * 2 + 2, i * 2 + 1, i * 2 + 3]);
        }
        return TombMagic.Made(points, normals, uvs, null, [.. indices], look);
    }

    /// <summary>What the crystals show. The one in the middle has as much power as there are warders left, and none without the Sleeper.</summary>
    internal void Show(bool[] living, bool sleeps, bool atOnce)
    {
        foreach (var stone in Stones)
        {
            stone.Wanted = stone.Warder >= 0 ? (living[stone.Warder] ? 1f : 0f) : sleeps ? .4f + .6f * living.Count(l => l) / living.Length : 0f;
            if (atOnce) stone.Power = stone.Wanted;
        }
    }

    public override void _Process(double delta)
    {
        double now = TombMagic.Now(delta);
        float breath = TombMagic.Breath(now);
        SleeperLook.Breathe(breath);
        foreach (var stone in Stones)
        {
            stone.Power = Mathf.MoveToward(stone.Power, stone.Wanted, (float)delta / FadeSeconds);
            // A dying crystal flickers.
            float shown = stone.Power;
            if (stone.Power > stone.Wanted) shown *= .55f + .45f * MathF.Abs(MathF.Sin((float)now * 13f) * MathF.Sin((float)now * 7.3f + 1f));
            foreach (var look in stone.Looks)
            {
                look.SetShaderParameter("power", shown * (look.HasMeta("strong") ? look.GetMeta("strong").AsSingle() : 1f));
                look.SetShaderParameter("breath", breath);
            }
            (stone.Lamp.Visible, stone.Glow.Visible) = (shown > .01f, shown > .01f);
            stone.Lamp.LightEnergy = stone.LampEnergy * shown * (.8f + .35f * breath);
            stone.Glow.LightEnergy = stone.GlowEnergy * shown * (.8f + .35f * breath);
        }
    }
}
