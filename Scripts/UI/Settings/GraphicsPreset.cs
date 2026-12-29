using CampCheck.World;

namespace CampCheck.UI;

/// <summary>
/// One of the ready mixes of graphics settings. Whatever costs time on the graphics card belongs in here. Matters of taste
/// and of the screen, such as brightness, field of view and V-Sync, stay as the player has them.
/// </summary>
public sealed record GraphicsPreset(string Name, string Note, int RenderScale, float ViewDistance, float AnimationDistance, SunShadows SunShadows, int LightShadows, EdgeSmoothing EdgeSmoothing, TextureLook Textures, WorldEffects Effects)
{
    public static readonly GraphicsPreset[] All =
    [
        new("Low", "The fastest. No shadows and no effects, drawn at three quarters of the screen's resolution.", 75, 900f, 120f, SunShadows.Off, 0, EdgeSmoothing.Fast, TextureLook.Smooth, new WorldEffects { Waves = true }),
        new("Medium", "Shadows close by, bloom and sun rays.", 100, 1400f, 140f, SunShadows.Near, 2, EdgeSmoothing.Fast, TextureLook.Redrawn,
            new WorldEffects { Bloom = 50, SunRays = 50, RichColors = true, Waves = true, StormDetail = StormDetail.Medium }),
        new("High", "Farther shadows, shaded corners and water that mirrors the shore.", 100, 1800f, 140f, SunShadows.Far, 4, EdgeSmoothing.Fine, TextureLook.Redrawn,
            new WorldEffects { Bloom = 50, SunRays = 50, RichColors = true, Waves = true, StormDetail = StormDetail.High, ContactShading = true, WaterReflections = true }),
        new("Best", "Everything, for a strong graphics card.", 100, 1800f, 200f, SunShadows.Finest, 8, EdgeSmoothing.Finest, TextureLook.Redrawn,
            new WorldEffects { Bloom = 50, SunRays = 50, RichColors = true, Waves = true, StormDetail = StormDetail.High, ContactShading = true, WaterReflections = true, BouncedLight = true, LitAir = true }),
    ];

    /// <summary>What a new player starts with.</summary>
    public static GraphicsPreset Usual => All[2];

    public void ApplyTo(GameSettings settings)
    {
        settings.RenderScalePercent = RenderScale;
        settings.ViewDistanceMeters = ViewDistance;
        settings.AnimationDistanceMeters = AnimationDistance;
        settings.SunShadows = SunShadows;
        settings.LightShadows = LightShadows;
        settings.EdgeSmoothing = EdgeSmoothing;
        settings.TextureLook = Textures;
        settings.Effects = Effects.WithTasteOf(settings.Effects);
    }

    private bool Fits(GameSettings s) => s.AnimationDistanceMeters == AnimationDistance && FitsWithoutAnimations(s);

    /// <summary>Settings saved before the animation distance was one of them match a preset in everything else.</summary>
    internal bool FitsWithoutAnimations(GameSettings s) => s.RenderScalePercent == RenderScale && s.ViewDistanceMeters == ViewDistance && s.SunShadows == SunShadows && s.LightShadows == LightShadows
        && s.EdgeSmoothing == EdgeSmoothing && s.TextureLook == Textures && s.Effects == Effects.WithTasteOf(s.Effects);

    /// <summary>The one that the settings match, or null once the player has a mix of their own.</summary>
    public static GraphicsPreset? Of(GameSettings settings) => Array.Find(All, p => p.Fits(settings));
}
