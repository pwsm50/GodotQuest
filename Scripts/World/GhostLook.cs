using Godot;

namespace CampCheck.World;

/// <summary>
/// The ghostly look of one player's body under any invisibility. While it lasts, each EverQuest material of the body and the gear
/// is swapped for a see-through one with the same picture. docs/reference/ghost-look.md
/// </summary>
internal sealed class GhostLook : BodyCover
{
    private const float FadeSeconds = .5f;

    private static readonly Lazy<(Shader Paint, Shader Depth)> OneSided = new(() => (GD.Load<Shader>("res://Shaders/ghost.gdshader"), GD.Load<Shader>("res://Shaders/ghost_depth.gdshader")));
    private static readonly Lazy<(Shader Paint, Shader Depth)> TwoSided = new(() => (BothSides(OneSided.Value.Paint), BothSides(OneSided.Value.Depth)));
    private static Shader BothSides(Shader one) => new() { Code = one.Code.Replace("cull_back", "cull_disabled") };

    /// <summary>
    /// When the body is drawn. Flames, glows and smoke in front of it come later. The surface of water paints over everything that
    /// was drawn before and is not solid, so whoever stands in it comes after it.
    /// </summary>
    private const int OnLand = -20, InWater = 1;
    private bool _wet;

    /// <summary>One for each material, so that a body does not get a hundred.</summary>
    private readonly Dictionary<BaseMaterial3D, ShaderMaterial> _made = new();
    private float _wait;

    /// <summary>From 0, as ever, to 1.</summary>
    internal float Amount { get; private set; }

    /// <summary>Call this every frame.</summary>
    /// <param name="body">What holds the model, its gear and its mount.</param>
    /// <param name="wet">Whether it stands or swims in water.</param>
    internal void Step(Node3D? body, bool ghostly, bool wet, float seconds)
    {
        if (body != Body) { End(); Body = body; }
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

    protected override ShaderMaterial? Over(MeshInstance3D mesh, Material material)
    {
        // Armor under prismatic light is a ghost of what lies under the light.
        if ((material as BaseMaterial3D ?? PrismLook.Under(material)) is not { } own || !IsSolid(own)) return null;
        if (_made.TryGetValue(own, out var made)) return made;
        var (paint, depth) = own.CullMode == BaseMaterial3D.CullModeEnum.Disabled ? TwoSided.Value : OneSided.Value;
        var first = new ShaderMaterial { Shader = depth };
        made = new ShaderMaterial { Shader = paint, NextPass = first };
        Order(made);
        foreach (var pass in new[] { first, made }) Paint(pass, own);
        made.SetShaderParameter("roughness", own.Roughness);
        made.SetShaderParameter("metallic", own.Metallic);
        made.SetShaderParameter("specular", own.MetallicSpecular);
        made.SetShaderParameter("amount", Amount);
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
            all.Count(m => (m as BaseMaterial3D ?? PrismLook.Under(m)) is { } b && IsSolid(b)));
    }
}
