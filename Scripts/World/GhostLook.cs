using System.Runtime.CompilerServices;
using Godot;

namespace CampCheck.World;

/// <summary>
/// The ghostly look of one player's body under any invisibility. While it lasts, each EverQuest material of the body and the gear
/// is swapped for a see-through one with the same picture. docs/reference/ghost-look.md
/// </summary>
internal sealed class GhostLook
{
    private const float FadeSeconds = .5f, LookAgainSeconds = .1f;

    private readonly record struct Swap(MeshInstance3D Mesh, int Surface, Material? Before, ShaderMaterial Ghost);

    /// <summary>Which look covers a mesh now. Armor is also put on by other threads, on bodies that no look covers yet.</summary>
    private static readonly ConditionalWeakTable<MeshInstance3D, GhostLook> Covered = new();
    private static readonly Lazy<(Shader Paint, Shader Depth)> OneSided = new(() => (GD.Load<Shader>("res://Shaders/ghost.gdshader"), GD.Load<Shader>("res://Shaders/ghost_depth.gdshader")));
    private static readonly Lazy<(Shader Paint, Shader Depth)> TwoSided = new(() => (BothSides(OneSided.Value.Paint), BothSides(OneSided.Value.Depth)));
    private static Shader BothSides(Shader one) => new() { Code = one.Code.Replace("cull_back", "cull_disabled") };

    /// <summary>
    /// When the body is drawn. Flames, glows and smoke in front of it come later. The surface of water paints over everything that
    /// was drawn before and is not solid, so whoever stands in it comes after it.
    /// </summary>
    private const int OnLand = -20, InWater = 1;
    private bool _wet;

    private readonly List<Swap> _swaps = new();
    /// <summary>One for each material, so that a body does not get a hundred.</summary>
    private readonly Dictionary<BaseMaterial3D, ShaderMaterial> _made = new();
    private Node3D? _body;
    private float _wait;

    /// <summary>From 0, as ever, to 1.</summary>
    internal float Amount { get; private set; }

    /// <summary>Call this every frame.</summary>
    /// <param name="body">What holds the model, its gear and its mount.</param>
    /// <param name="wet">Whether it stands or swims in water.</param>
    internal void Step(Node3D? body, bool ghostly, bool wet, float seconds)
    {
        if (body != _body) { End(); _body = body; }
        if (body == null || !ghostly && Amount <= 0f) return;
        float before = Amount;
        Amount = Mathf.MoveToward(Amount, ghostly ? 1f : 0f, seconds / FadeSeconds);
        if (Amount <= 0f && !ghostly) { End(); return; }
        if (Amount != before) foreach (var ghost in _made.Values) ghost.SetShaderParameter("amount", Amount);
        if (wet != _wet)
        {
            _wet = wet;
            foreach (var ghost in _made.Values) Order(ghost);
        }
        // Now and then again, for whatever was put on since.
        if ((_wait -= seconds) > 0f) return;
        _wait = LookAgainSeconds;
        Cover();
    }

    internal void End()
    {
        Uncover();
        _made.Clear();
        (Amount, _wait) = (0f, 0f);
    }

    /// <summary>
    /// Gives a body its own materials back while its armor changes, which reads and remembers them. Pass the result to
    /// <see cref="Cover(GhostLook)"/> afterwards.
    /// </summary>
    internal static GhostLook? Lift(Node root)
    {
        foreach (var mesh in NearMobTemplate.FindAll<MeshInstance3D>(root))
            if (Covered.TryGetValue(mesh, out var look)) { look.Uncover(); return look; }
        return null;
    }

    internal static void Cover(GhostLook? look) => look?.Cover();

    private void Uncover()
    {
        foreach (var (mesh, surface, before, ghost) in _swaps)
        {
            Covered.Remove(mesh);
            if (!GodotObject.IsInstanceValid(mesh)) continue;
            // Somebody else may have put another material there.
            if (surface < 0) { if (mesh.MaterialOverride == ghost) mesh.MaterialOverride = before; }
            else if (mesh.Mesh != null && surface < mesh.Mesh.GetSurfaceCount() && mesh.GetSurfaceOverrideMaterial(surface) == ghost) mesh.SetSurfaceOverrideMaterial(surface, before);
        }
        _swaps.Clear();
    }

    private void Cover()
    {
        if (_body == null || !GodotObject.IsInstanceValid(_body)) return;
        _swaps.RemoveAll(s => !GodotObject.IsInstanceValid(s.Mesh));
        foreach (var mesh in NearMobTemplate.FindAll<MeshInstance3D>(_body))
        {
            if (mesh.Mesh == null) continue;
            if (mesh.MaterialOverride is { } whole)
            {
                if (whole is BaseMaterial3D plain && Ghost(plain) is { } ghost) { Remember(mesh, -1, whole, ghost); mesh.MaterialOverride = ghost; }
                continue;
            }
            for (int i = 0; i < mesh.Mesh.GetSurfaceCount(); i++)
                if (mesh.GetActiveMaterial(i) is BaseMaterial3D own && Ghost(own) is { } ghost)
                {
                    Remember(mesh, i, mesh.GetSurfaceOverrideMaterial(i), ghost);
                    mesh.SetSurfaceOverrideMaterial(i, ghost);
                }
        }
    }

    private void Remember(MeshInstance3D mesh, int surface, Material? before, ShaderMaterial ghost)
    {
        _swaps.RemoveAll(s => s.Mesh == mesh && s.Surface == surface);
        _swaps.Add(new(mesh, surface, before, ghost));
        Covered.AddOrUpdate(mesh, this);
    }

    /// <summary>Null for what is already see-through, such as the parts of a body that a robe hides, and for glows.</summary>
    private ShaderMaterial? Ghost(BaseMaterial3D own)
    {
        if (own.Transparency == BaseMaterial3D.TransparencyEnum.Alpha || own.BlendMode != BaseMaterial3D.BlendModeEnum.Mix || own.AlbedoColor.A <= 0f) return null;
        if (_made.TryGetValue(own, out var made)) return made;
        var (paint, depth) = own.CullMode == BaseMaterial3D.CullModeEnum.Disabled ? TwoSided.Value : OneSided.Value;
        var first = new ShaderMaterial { Shader = depth };
        made = new ShaderMaterial { Shader = paint, NextPass = first };
        Order(made);
        foreach (var pass in new[] { first, made })
        {
            pass.SetShaderParameter("skin", own.AlbedoTexture);
            pass.SetShaderParameter("tint", own.AlbedoColor);
            pass.SetShaderParameter("cutout", own.Transparency == BaseMaterial3D.TransparencyEnum.AlphaScissor ? own.AlphaScissorThreshold : 0f);
        }
        made.SetShaderParameter("roughness", own.Roughness);
        made.SetShaderParameter("metallic", own.Metallic);
        made.SetShaderParameter("specular", own.MetallicSpecular);
        made.SetShaderParameter("amount", Amount);
        // Which body part and which armor this is, for everybody who asks.
        foreach (var name in own.GetMetaList()) made.SetMeta(name, own.GetMeta(name));
        return _made[own] = made;
    }

    private void Order(ShaderMaterial ghost)
    {
        int when = _wet ? InWater : OnLand;
        (ghost.NextPass.RenderPriority, ghost.RenderPriority) = (when, when + 1);
    }

    /// <summary>The materials of a body that are ghostly, and those that could be but are not.</summary>
    internal static (int Ghostly, int Plain) CheckForTest(Node body)
    {
        var all = NearMobTemplate.FindAll<MeshInstance3D>(body).Where(m => m.Mesh != null)
            .SelectMany(m => m.MaterialOverride != null ? [m.MaterialOverride] : Enumerable.Range(0, m.Mesh.GetSurfaceCount()).Select(m.GetActiveMaterial)).ToArray();
        return (all.Count(m => m is ShaderMaterial s && (s.Shader == OneSided.Value.Paint || s.Shader == TwoSided.Value.Paint)),
            all.Count(m => m is BaseMaterial3D b && b.Transparency != BaseMaterial3D.TransparencyEnum.Alpha && b.BlendMode == BaseMaterial3D.BlendModeEnum.Mix && b.AlbedoColor.A > 0f));
    }
}
