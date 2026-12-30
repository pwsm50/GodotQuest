using Godot;

namespace CampCheck.World;

/// <summary>
/// Everything that surrounds one epic weapon: volumes marched through 3D noise, things that come off it, and its light. It is a
/// child of the weapon's model and so follows it wherever it is held, on every player and creature. What there is to see is
/// listed in WeaponLooks. The graphics card moves all of it, and nothing is worked out for a weapon that is out of view.
/// </summary>
public sealed partial class WeaponEffect : Node3D
{
    private const float AurasUntil = 60f, MotesUntil = 35f;
    /// <summary>Weapons that light their surroundings at once, the nearest ones. A raid can hold dozens.</summary>
    private const int MostLights = 8;
    private const float Reach = 3.6f, Often = .25f;

    private static readonly Dictionary<string, (MultiMesh Mesh, Transform3D Place)[]> Volumes = new();
    private static readonly Dictionary<string, (ShaderMaterial Way, Mesh Mesh)[]> Flights = new();
    private static readonly List<WeaponEffect> Lit = new();
    private static ulong _ranked;

    private OmniLight3D? _light;
    private WeaponLooks.Look? _look;
    private bool _shines;

    /// <summary>The name of the look in WeaponLooks. Kept as metadata, which copies of a model take along.</summary>
    internal string Look { get => (string)GetMeta("look", ""); init => SetMeta("look", value); }

    /// <summary>How many volumes and how many kinds of motes it shows.</summary>
    internal (int Volumes, int Motes) Parts => (GetChildren().OfType<MultiMeshInstance3D>().Count(), GetChildren().OfType<GpuParticles3D>().Count());
    internal static int Shining => Lit.Count(l => l._shines);

    public override void _Ready()
    {
        SetProcess(false);
        if (GetChildCount() > 0 || (_look = WeaponLooks.Get(Look)) == null) return;
        foreach (var (mesh, place) in VolumesOf(Look, _look))
            AddChild(new MultiMeshInstance3D { Multimesh = mesh, Transform = place, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off, VisibilityRangeEnd = AurasUntil });
        var flights = FlightsOf(Look, _look);
        for (int i = 0; i < flights.Length; i++)
        {
            var motes = _look.Motes[i];
            AddChild(new GpuParticles3D
            {
                Amount = motes.Count, Lifetime = motes.Life, Randomness = .5f, ProcessMaterial = flights[i].Way, DrawPass1 = flights[i].Mesh,
                // They stay behind when the weapon is swung. Every frame has its own step, or they would lag behind the blade.
                LocalCoords = false, FixedFps = 0, Interpolate = false,
                VisibilityAabb = new Aabb(new Vector3(-6f, -6f, -6f), new Vector3(14f, 12f, 12f)),
                CastShadow = GeometryInstance3D.ShadowCastingSetting.Off, VisibilityRangeEnd = MotesUntil,
            });
        }
        // The character sheet draws on a clear background, where there is nothing to light.
        if (_look.Strength <= 0f || GetViewport().TransparentBg) return;
        AddChild(_light = new OmniLight3D
        {
            // TopLevel, because the weapon's own scale must not bend it.
            Name = "Light", TopLevel = true, LightColor = _look.Light, OmniRange = Reach, OmniAttenuation = 1.1f, LightSpecular = .3f, LightEnergy = 0f,
            ShadowEnabled = false, DistanceFadeEnabled = true, DistanceFadeBegin = 16f, DistanceFadeLength = 6f, Visible = false,
        });
        SetProcess(true);
    }

    public override void _EnterTree() => Lit.Add(this);

    public override void _ExitTree() => Lit.Remove(this);

    public override void _Process(double delta)
    {
        Rank();
        bool shines = _shines && IsVisibleInTree();
        if (_light!.Visible != shines) _light.Visible = shines;
        if (!shines) return;
        _light.GlobalPosition = GlobalTransform * _look!.LightAt;
        _light.LightEnergy = .55f * _look.Strength * FireLights.StrengthAt(GlobalPosition) * (1f + .12f * Mathf.Sin(Time.GetTicksMsec() * .0021f + GetInstanceId() % 97));
    }

    /// <summary>Picks the weapons nearest to the camera to give light, a few times a second.</summary>
    private void Rank()
    {
        ulong now = Time.GetTicksMsec();
        if (now - _ranked < Often * 1000f || GetViewport().GetCamera3D() is not { } camera) return;
        _ranked = now;
        var eye = camera.GlobalPosition;
        int place = 0;
        foreach (var one in Lit.Where(l => l._light != null).OrderBy(l => l.GlobalPosition.DistanceSquaredTo(eye))) one._shines = place++ < MostLights;
    }

    private static (MultiMesh, Transform3D)[] VolumesOf(string name, WeaponLooks.Look look)
    {
        if (Volumes.TryGetValue(name, out var known)) return known;
        return Volumes[name] = look.Auras.Select(aura =>
        {
            var material = FireVolumes.Material("weapon_aura");
            material.SetShaderParameter("style", (int)aura.Style);
            material.SetShaderParameter("core", Raw(aura.Core));
            material.SetShaderParameter("edge", Raw(aura.Edge));
            material.SetShaderParameter("density", aura.Density);
            material.SetShaderParameter("solid", aura.Solid);
            material.SetShaderParameter("flow", aura.Flow);
            material.SetShaderParameter("twist", aura.Twist);
            var box = new ArrayMesh();
            using (var arrays = new BoxMesh { Size = new Vector3(1, 2, 2) }.GetMeshArrays())
            {
                var points = arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();
                for (int i = 0; i < points.Length; i++) points[i].X += .5f;
                arrays[(int)Mesh.ArrayType.Vertex] = points;
                box.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays);
            }
            box.SurfaceSetMaterial(0, material);
            // One instance of a multimesh and not a MeshInstance3D, which outlines, picking and sizes would take for a part of the body.
            var one = new MultiMesh { TransformFormat = MultiMesh.TransformFormatEnum.Transform3D, Mesh = box, InstanceCount = 1 };
            one.SetInstanceTransform(0, Transform3D.Identity);
            Vector3 along = aura.To - aura.From, x = along.Normalized(), z = x.Cross(MathF.Abs(x.Y) < .9f ? Vector3.Up : Vector3.Forward).Normalized();
            return (one, new Transform3D(new Basis(along, z.Cross(x) * aura.Radius, z * aura.Radius), aura.From));
        }).ToArray();
    }

    private static (ShaderMaterial Way, Mesh Mesh)[] FlightsOf(string name, WeaponLooks.Look look)
    {
        if (Flights.TryGetValue(name, out var known)) return known;
        return Flights[name] = look.Motes.Select(m =>
        {
            var way = new ShaderMaterial { Shader = GD.Load<Shader>("res://Shaders/weapon_motes.gdshader") };
            way.SetShaderParameter("places", Enumerable.Range(0, 4).Select(i => m.Places[Math.Min(i, m.Places.Length - 1)]).ToArray());
            way.SetShaderParameter("hues", Enumerable.Range(0, 4).Select(i => Raw(m.Hues[Math.Min(i, m.Hues.Length - 1)])).ToArray());
            way.SetShaderParameter("spots", m.Spots ? m.Places.Length : 0);
            way.SetShaderParameter("spread", m.Spread);
            way.SetShaderParameter("cling", m.Cling);
            way.SetShaderParameter("sag", m.Sag);
            way.SetShaderParameter("swirl", m.Swirl);
            way.SetShaderParameter("push", m.Push);
            way.SetShaderParameter("drift", m.Drift);
            way.SetShaderParameter("rise", m.Rise);
            way.SetShaderParameter("fall", m.Fall);
            way.SetShaderParameter("drag", m.Drag);
            way.SetShaderParameter("sway", m.Sway);
            way.SetShaderParameter("spin", m.Spin);
            way.SetShaderParameter("streak", m.Streak);
            way.SetShaderParameter("size", m.Size);
            way.SetShaderParameter("kinds", (float)(m.Shape switch { WeaponLooks.Shape.Note => WeaponShapes.NoteKinds, WeaponLooks.Shape.Stone => WeaponShapes.StoneKinds, _ => 1 }));
            return (way, Body(m));
        }).ToArray();
    }

    private static Mesh Body(WeaponLooks.Motes m)
    {
        if (m.Shape is WeaponLooks.Shape.Wisp or WeaponLooks.Shape.Skull)
        {
            var mist = FireVolumes.Material(m.Shape == WeaponLooks.Shape.Skull ? "weapon_skull" : "weapon_wisp");
            if (m.Shape == WeaponLooks.Shape.Wisp)
            {
                mist.SetShaderParameter("solid", m.Solid);
                mist.SetShaderParameter("heart", m.Heart);
                mist.SetShaderParameter("torn", m.Torn);
                mist.SetShaderParameter("streak", m.Streak);
            }
            return new QuadMesh { Size = new Vector2(2, 2), Material = mist };
        }
        var solid = new ShaderMaterial { Shader = GD.Load<Shader>("res://Shaders/weapon_shape.gdshader") };
        solid.SetShaderParameter("glow", m.Glow);
        solid.SetShaderParameter("gloss", m.Gloss);
        solid.SetShaderParameter("clear", m.Clear);
        solid.SetShaderParameter("facing", m.Shape == WeaponLooks.Shape.Note ? 1f : 0f);
        var mesh = (ArrayMesh)(m.Shape switch { WeaponLooks.Shape.Note => WeaponShapes.Notes, WeaponLooks.Shape.Leaf => WeaponShapes.Leaves, WeaponLooks.Shape.Drop => WeaponShapes.Drops, _ => WeaponShapes.Stones }).Duplicate();
        mesh.SurfaceSetMaterial(0, solid);
        return mesh;
    }

    /// <summary>Shaders reckon in linear light, the list in the colors one sees.</summary>
    private static Vector3 Raw(Color c) => c.SrgbToLinear() is var l ? new(l.R, l.G, l.B) : default;
}
