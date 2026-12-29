using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CampCheck.Game.Content;
using Godot;

namespace CampCheck.World;

/// <summary>
/// Draws trees that bend in the wind. The graphics card moves their corners, so it costs the processor nothing, and walls,
/// paths and everything else that the server knows stay where they are. <see cref="ZoneTrees"/> says how far each corner may go.
/// docs/reference/wind.md
/// </summary>
internal static class SwayingTrees
{
    /// <summary>How the two numbers of each corner are stored.</summary>
    internal const Mesh.ArrayFormat Format = (Mesh.ArrayFormat)((long)Mesh.ArrayCustomFormat.RgHalf << (int)Mesh.ArrayFormat.FormatCustom0Shift);

    private static readonly ConditionalWeakTable<StandardMaterial3D, ShaderMaterial> Made = new();
    private static readonly Lazy<Shader> Trunk = new(() => GD.Load<Shader>("res://Shaders/sway_tree.gdshader")), Leaves = new(() => GD.Load<Shader>("res://Shaders/sway_leaves.gdshader"));

    /// <summary>The same look as the plain material, but it moves. Null for what light shines through.</summary>
    internal static ShaderMaterial? Material(StandardMaterial3D plain)
    {
        bool leaves = plain.Transparency == BaseMaterial3D.TransparencyEnum.AlphaScissor;
        if (!leaves && plain.Transparency != BaseMaterial3D.TransparencyEnum.Disabled) return null;
        return Made.GetValue(plain, from =>
        {
            var made = new ShaderMaterial { ResourceName = from.ResourceName, Shader = leaves ? Leaves.Value : Trunk.Value };
            made.SetShaderParameter("albedo", from.AlbedoColor);
            if (from.AlbedoTexture is { } painted) made.SetShaderParameter("painted", painted);
            return made;
        });
    }

    internal static bool Is(Material? material) => material is ShaderMaterial own && (Trunk.IsValueCreated && own.Shader == Trunk.Value || Leaves.IsValueCreated && own.Shader == Leaves.Value);

    internal static StandardMaterial3D? PlainForTest(Material? material) => Is(material) ? Made.FirstOrDefault(m => m.Value == material).Key : null;

    internal static byte[] Pack(float[] sway)
    {
        var half = new Half[sway.Length];
        for (int i = 0; i < half.Length; i++) half[i] = (Half)sway[i];
        return MemoryMarshal.AsBytes(half.AsSpan()).ToArray();
    }

    /// <summary>Another strength or time, for the checks.</summary>
    internal static (float Strength, double Time)? ForTest { get; set; }

    /// <summary>Tells the shaders about the wind of the zone on screen.</summary>
    internal static void Blow(string zone, float strength)
    {
        double time = Wind.Clock;
        if (ForTest is { } test) (strength, time) = test;
        if (WorldEffects.Now.StillTrees) strength = 0f;
        var (x, z) = Wind.Way(zone);
        RenderingServer.GlobalShaderParameterSet("wind", new Vector4(x, z, strength, MathF.Sqrt(strength)));
        RenderingServer.GlobalShaderParameterSet("wind_time", (float)time);
    }
}
