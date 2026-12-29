using Godot;

namespace CampCheck.World;

/// <summary>How far the shadows of the sun and the moon reach, and how fine they are.</summary>
public enum SunShadows { Off, Near, Far, Finest }

/// <summary>How the stairs along edges are smoothed: after the picture is done, or by drawing every edge four times.</summary>
public enum EdgeSmoothing { Off, Fast, Fine, Finest }

/// <summary>How much of the graphics card a great storm may take.</summary>
public enum StormDetail { Low, Medium, High }

/// <summary>
/// What is added to the plain picture of the world, all of it a choice of the player at this computer. A server draws nothing.
/// <see cref="ZoneSky"/> reads <see cref="Now"/> and applies it to its zone. docs/reference/graphics.md.
/// </summary>
public readonly record struct WorldEffects
{
    /// <summary>In percent, 0 for none.</summary>
    public int Bloom { get; init; }
    /// <summary>In percent, 0 for none.</summary>
    public int SunRays { get; init; }
    /// <summary>Corners and the ground below things are darker.</summary>
    public bool ContactShading { get; init; }
    /// <summary>Lit surfaces color those beside them.</summary>
    public bool BouncedLight { get; init; }
    /// <summary>Fires glow in the air around them, and the sun falls in shafts between trees.</summary>
    public bool LitAir { get; init; }
    public bool WaterReflections { get; init; }
    /// <summary>Lakes and seas rise and fall.</summary>
    public bool Waves { get; init; }
    public bool RichColors { get; init; }
    /// <summary>Trees and plants stand still, whatever the wind does.</summary>
    public bool StillTrees { get; init; }

    /// <summary>How many percent of a great storm's air and drops are left out. The player's taste, so no preset changes it.</summary>
    public int StormsLess { get; init; }
    /// <summary>The same for the light that lightning throws over everything. At 100 only the bolts are left, and they fade slowly.</summary>
    public int FlashesLess { get; init; }
    /// <summary>How finely the air of a storm is drawn, and with how many drops.</summary>
    public StormDetail StormDetail { get; init; }

    /// <summary>These effects with what is a matter of taste taken from others.</summary>
    internal WorldEffects WithTasteOf(WorldEffects other) => this with { StormsLess = other.StormsLess, FlashesLess = other.FlashesLess };

    /// <summary>Plain until the settings are applied, so that the benchmark still compares with older ones.</summary>
    internal static WorldEffects Now { get; private set; }
    /// <summary>Changes with <see cref="Now"/>.</summary>
    internal static int Version { get; private set; }

    internal static void Use(WorldEffects chosen)
    {
        if (chosen == Now) return;
        Now = chosen;
        Version++;
        RenderingServer.GlobalShaderParameterSet("water_mirror", chosen.WaterReflections ? 1f : 0f);
    }

    internal static void Smooth(Viewport view, EdgeSmoothing how)
    {
        view.ScreenSpaceAA = how switch
        {
            EdgeSmoothing.Off => Viewport.ScreenSpaceAAEnum.Disabled,
            EdgeSmoothing.Fast => Viewport.ScreenSpaceAAEnum.Fxaa,
            _ => Viewport.ScreenSpaceAAEnum.Smaa,
        };
        view.Msaa3D = how == EdgeSmoothing.Finest ? Viewport.Msaa.Msaa4X : Viewport.Msaa.Disabled;
    }

    private static SunShadows _room = SunShadows.Near;

    /// <summary>Room on the graphics card for the shadows of the sun, shared by all zones: 16, 64 or 256 MB.</summary>
    internal static void MakeRoom(SunShadows shadows)
    {
        if (shadows == SunShadows.Off || shadows == _room) return;
        _room = shadows;
        RenderingServer.DirectionalShadowAtlasSetSize(shadows switch { SunShadows.Near => 2048, SunShadows.Far => 4096, _ => 8192 }, false);
        RenderingServer.DirectionalSoftShadowFilterSetQuality(shadows == SunShadows.Finest ? RenderingServer.ShadowQuality.SoftHigh : RenderingServer.ShadowQuality.SoftLow);
    }

    /// <summary>Gives a sun the shadows that the player chose.</summary>
    internal static void Shade(DirectionalLight3D sun, SunShadows shadows)
    {
        sun.ShadowEnabled = shadows != SunShadows.Off;
        bool four = shadows >= SunShadows.Far;
        sun.DirectionalShadowMode = four ? DirectionalLight3D.ShadowMode.Parallel4Splits : DirectionalLight3D.ShadowMode.Parallel2Splits;
        (sun.DirectionalShadowSplit1, sun.DirectionalShadowSplit2, sun.DirectionalShadowSplit3) = four ? (.08f, .22f, .5f) : (.32f, .68f, .8f);
        sun.DirectionalShadowMaxDistance = shadows switch { SunShadows.Far => 200f, SunShadows.Finest => 320f, _ => 110f };
    }
}
