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
}
