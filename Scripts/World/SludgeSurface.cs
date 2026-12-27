using System.Text.RegularExpressions;
using CampCheck.Shared;
using Godot;

namespace CampCheck.World;

/// <summary>Swaps the painted sewage of the Planes of Power zones for the sludge shader, and knows its colours.</summary>
internal static partial class SludgeSurface
{
    /// <summary>The liquid, the skin on it, froth and mould, and the lumps, as plain light and not as screen colours.</summary>
    internal readonly record struct Filth(Vector3 Bile, Vector3 Scum, Vector3 Curd, Vector3 Clot);

    // Green in the Plane of Disease and brown everywhere else, as EverQuest painted them.
    private static readonly Filth Green = new(new(.026f, .029f, .003f), new(.112f, .100f, .014f), new(.31f, .27f, .10f), new(.046f, .023f, .005f));
    private static readonly Filth Brown = new(new(.020f, .012f, .004f), new(.082f, .052f, .016f), new(.21f, .165f, .080f), new(.030f, .015f, .005f));

    // One animated texture for pools and one for falls, in the same names in every zone that has them.
    [GeneratedRegex(@"^(d|tm|ta|tau|t\d+)_(a12_01|(?<fall>cd_falls01))$")]
    private static partial Regex Names();

    internal static bool Classify(string material) => Names().IsMatch(material.Trim().ToLowerInvariant());

    internal static Filth Of(string zone) => zone.Equals("podisease", StringComparison.OrdinalIgnoreCase) ? Green : Brown;

    internal static ShaderMaterial? TryCreate(MaterialMeta meta, string zone)
    {
        var name = Names().Match(meta.Name.Trim().ToLowerInvariant());
        if (!name.Success) return null;
        var material = Dress("sludge", Of(zone));
        material.ResourceName = meta.Name;
        if (name.Groups["fall"].Success) material.SetShaderParameter("fall_speed", .9f);
        return material;
    }

    /// <summary>A material of one of the sludge shaders in the colours of a zone.</summary>
    internal static ShaderMaterial Dress(string shader, Filth filth)
    {
        var material = new ShaderMaterial { Shader = GD.Load<Shader>($"res://Shaders/{shader}.gdshader") };
        material.SetShaderParameter("plates", LavaSurface.Plates);
        material.SetShaderParameter("clouds", LavaSurface.Clouds);
        material.SetShaderParameter("bile", filth.Bile);
        material.SetShaderParameter("scum", filth.Scum);
        material.SetShaderParameter("curd", filth.Curd);
        material.SetShaderParameter("clot", filth.Clot);
        return material;
    }

    /// <summary>The sludge of a zone.</summary>
    internal static List<ShaderMaterial> In(Node zone) => NearMobTemplate.FindAll<MeshInstance3D>(zone)
        .Where(node => node.Mesh != null)
        .SelectMany(node => Enumerable.Range(0, node.Mesh.GetSurfaceCount()).Select(i => node.Mesh.SurfaceGetMaterial(i)))
        .OfType<ShaderMaterial>().Where(m => Classify(m.ResourceName)).Distinct().ToList();
}
