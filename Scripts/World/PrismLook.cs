using Godot;

namespace CampCheck.World;

/// <summary>The prismatic light of the Sleeper's breastplate: on the armor itself, and on the body of whoever used it.</summary>
internal static class PrismLook
{
    /// <summary>The same armor picture under prismatic light.</summary>
    internal static ShaderMaterial Armor(BaseMaterial3D own, int style)
    {
        var look = FireVolumes.Material("prism_armor");
        look.SetShaderParameter("skin", own.AlbedoTexture);
        look.SetShaderParameter("style", style);
        foreach (var name in own.GetMetaList()) look.SetMeta(name, own.GetMeta(name));
        return look;
    }

    internal static ShaderMaterial Body(BaseMaterial3D own)
    {
        var look = FireVolumes.Material("prism_body");
        look.SetShaderParameter("skin", own.AlbedoTexture);
        look.SetShaderParameter("tint", own.AlbedoColor);
        look.SetShaderParameter("cutout", own.Transparency == BaseMaterial3D.TransparencyEnum.AlphaScissor ? own.AlphaScissorThreshold : 0f);
        foreach (var name in own.GetMetaList()) look.SetMeta(name, own.GetMeta(name));
        return look;
    }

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
