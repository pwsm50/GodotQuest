using Godot;

namespace CampCheck.World;

/// <summary>The prismatic light of the Sleeper's breastplate: on the armor itself, and in the air around whoever used it. docs/reference/sleepers-breastplate.md</summary>
internal static class PrismLook
{
    private const string Plain = "prism_under";

    /// <summary>The same armor picture under prismatic light.</summary>
    internal static ShaderMaterial Armor(BaseMaterial3D own)
    {
        var look = FireVolumes.Material("prism_armor");
        look.SetShaderParameter("skin", own.AlbedoTexture);
        foreach (var name in own.GetMetaList()) look.SetMeta(name, own.GetMeta(name));
        look.SetMeta(Plain, own);
        return look;
    }

    /// <summary>The armor as it is without the light, or null for anything else.</summary>
    internal static BaseMaterial3D? Under(Material? look) => look?.HasMeta(Plain) == true ? look.GetMeta(Plain).As<BaseMaterial3D>() : null;

    /// <summary>The air around them: sunlight in drifting ice crystals. Stands at their feet; both follow the parameter "amount".</summary>
    internal static MeshInstance3D[] Air(float tall, out ShaderMaterial[] looks)
    {
        var glow = FireVolumes.Material("prism_air");
        var dust = FireVolumes.Material("prism_dust");
        looks = [glow, dust];
        float size = tall * .82f;
        var behind = new MeshInstance3D
        {
            Name = "PrismAir", Mesh = new QuadMesh { Size = new Vector2(2, 2), Material = glow }, Scale = Vector3.One * size,
            Position = new Vector3(0, tall * .52f, 0), CastShadow = GeometryInstance3D.ShadowCastingSetting.Off, CustomAabb = new Aabb(-Vector3.One, Vector3.One * 2),
        };
        var specks = TombMagic.Motes("PrismDust", 150, tall * .7f, tall, 60, dust);
        return [behind, specks];
    }
}

/// <summary>All that somebody is, wears and rides, under a thin film of prismatic colors. The breastplate keeps its own light.</summary>
internal sealed class PrismBody : BodyCover
{
    private static readonly Lazy<Shader> TwoSided = new(() => BothSides(GD.Load<Shader>("res://Shaders/prism_body.gdshader")));
    private readonly Dictionary<(MeshInstance3D, BaseMaterial3D), ShaderMaterial> _made = new();
    private readonly HashSet<ShaderMaterial> _armor = new();
    private float _wait, _amount;
    private bool _shadowless;

    /// <param name="shadowless">Another shadow stands in for theirs.</param>
    internal void Step(Node3D? body, float amount, bool shadowless, float seconds)
    {
        if (body != Body) { End(); Body = body; }
        if (body == null || amount <= 0f) { if (_made.Count > 0 || _armor.Count > 0) End(); return; }
        if (amount != _amount || shadowless != _shadowless)
        {
            (_amount, _shadowless) = (amount, shadowless);
            foreach (var look in _made.Values.Concat(_armor)) Set(look);
        }
        if ((_wait -= seconds) > 0f) return;
        _wait = LookAgainSeconds;
        Cover();
    }

    private void Set(ShaderMaterial look)
    {
        look.SetShaderParameter("amount", _amount);
        look.SetShaderParameter("shadowless", _shadowless);
    }

    internal void End()
    {
        Uncover();
        _made.Clear();
        (_wait, _amount) = (0f, 0f);
    }

    protected override void Uncover()
    {
        base.Uncover();
        foreach (var look in _armor) look.SetShaderParameter("shadowless", false);
        _armor.Clear();
    }

    protected override ShaderMaterial? Over(MeshInstance3D mesh, Material material)
    {
        if (material is ShaderMaterial armor && PrismLook.Under(armor) != null) { if (_armor.Add(armor)) Set(armor); return null; }
        if (material is not BaseMaterial3D own || !IsSolid(own) || own.ShadingMode == BaseMaterial3D.ShadingModeEnum.Unshaded) return null;
        if (_made.TryGetValue((mesh, own), out var look)) return look;
        look = FireVolumes.Material("prism_body");
        if (own.CullMode == BaseMaterial3D.CullModeEnum.Disabled) look.Shader = TwoSided.Value;
        Paint(look, own);
        var box = mesh.GetAabb();
        look.SetShaderParameter("foot", box.Position.Y);
        look.SetShaderParameter("tall", Math.Max(box.Size.Y, .01f));
        Set(look);
        return _made[(mesh, own)] = look;
    }

    /// <summary>The surfaces under the film, and those that could be but are not.</summary>
    internal static (int Film, int Plain) CheckForTest(Node body)
    {
        var all = NearMobTemplate.FindAll<MeshInstance3D>(body).Where(m => m.Mesh != null)
            .SelectMany(m => m.MaterialOverride != null ? [m.MaterialOverride] : Enumerable.Range(0, m.Mesh.GetSurfaceCount()).Select(m.GetActiveMaterial)).ToArray();
        return (all.Count(m => m is ShaderMaterial { Shader: { } s } && (s.ResourcePath.EndsWith("prism_body.gdshader") || TwoSided.IsValueCreated && s == TwoSided.Value)),
            all.Count(m => m is BaseMaterial3D b && IsSolid(b) && b.ShadingMode != BaseMaterial3D.ShadingModeEnum.Unshaded));
    }
}
