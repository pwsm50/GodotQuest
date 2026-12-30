using System.Text.Json;

namespace CampCheck.World;

/// <summary>
/// How big EverQuest draws each model: its own geometry times size / 5. The size of a creature is not its height,
/// so a size 6 rat stays knee high and a size 6 human is 6 feet tall. See docs/reference/model-sizes.md.
/// </summary>
public static class EqModelSizes
{
    /// <summary>EverQuest draws characters and zones in the same units.</summary>
    public const float MetersPerUnit = 0.3048f;

    private const float DefaultSize = 6f;

    /// <summary>Ground models stand this far below their own origin, so flyers hang this far above the ground.</summary>
    private const float OriginAboveGround = 3.125f, FixedOriginAboveGround = 20f;

    /// <summary>A model whose lowest point is above this never touches the ground.</summary>
    private const float HoverLimit = -2.6f;

    // Height, lowest point and longest side in model units, from tools/measure-models.cjs.
    private static readonly Lazy<Dictionary<string, float[]>> Shapes = new(() =>
    {
        using var stream = typeof(EqModelSizes).Assembly.GetManifestResourceStream("ModelSizes.json")
            ?? throw new InvalidDataException("ModelSizes.json is not embedded.");
        return new(JsonSerializer.Deserialize<Dictionary<string, float[]>>(stream)!, StringComparer.OrdinalIgnoreCase);
    });

    private static readonly float[] Person = { 6.71f, -3.12f, 6.71f };

    // The hand-written zones name some models by word or by an older race code.
    private static readonly Dictionary<string, string> Words = new(StringComparer.OrdinalIgnoreCase)
    {
        ["bar"] = "bam", ["def"] = "dam", ["erd"] = "erm", ["hfl"] = "hom", ["hie"] = "him", ["ogr"] = "ogm", ["trl"] = "trm",
        ["bear"] = "bea", ["beetle"] = "bet", ["clockwork"] = "clm", ["gnoll"] = "gnn", ["lizard"] = "liz", ["skeleton"] = "ske",
        ["snake"] = "sna", ["spider"] = "spi", ["wasp"] = "was", ["wolf"] = "wol",
    };

    /// <summary>The EverQuest model code for a creature's model name or file. dra_00 is the same model with another head.</summary>
    public static string CodeOf(string name)
    {
        name = name.Trim().ToLowerInvariant();
        if (name.Length > 3 && name[^3] == '_') name = name[..^3];
        return Words.GetValueOrDefault(name) ?? name;
    }

    /// <summary>EverQuest ignores the size of the old dragons. Their models are drawn as they are.</summary>
    public static bool IsFixedSize(string code) => code is "dra" or "wur" or "gdr";

    private static readonly HashSet<string> Swimmers = new() { "fis", "sha", "pir", "swo", "ked", "sea", "mer", "bac", "krk" };

    // The small wolf stands higher above its origin than any other model on legs, as high as things that fly.
    private static readonly HashSet<string> Walkers = new() { "woe" };

    /// <summary>Meters per model unit for a creature of the given EverQuest size.</summary>
    public static float Scale(string code, float size)
    {
        code = CodeOf(code);
        if (IsFixedSize(code)) return MetersPerUnit;
        // The tiger and the genderless wolf are drawn smaller than their size says.
        float extra = code is "tig" or "wol" ? .45f : 1f;
        return MetersPerUnit * (size > .25f ? size : DefaultSize) / 5f * extra;
    }

    /// <summary>How far above the ground EverQuest keeps the origin of a flying model, or null for one that stands or swims.</summary>
    public static float? HoverOrigin(string code, float lowest)
        => IsFixedSize(CodeOf(code)) || Swimmers.Contains(CodeOf(code)) || Walkers.Contains(CodeOf(code)) || lowest < HoverLimit ? null : OriginAboveGround;

    /// <summary>
    /// How high above the ground, in meters, the origin has to be once the body lies dead, or null where it stays as it was.
    /// The small wolf falls as deep as if it had stood where everything else does.
    /// </summary>
    internal static float? CorpseOrigin(string code, float size) => Walkers.Contains(CodeOf(code)) ? OriginAboveGround * Scale(code, size) : null;

    /// <summary>The body's height in meters, wings and tail included.</summary>
    public static float Height(string code, float size) => ShapeOf(code)[0] * Scale(code, size);

    /// <summary>The body's longest side in meters.</summary>
    public static float Length(string code, float size) => ShapeOf(code)[2] * Scale(code, size);

    /// <summary>The body's lowest point in model units, seen from its origin.</summary>
    internal static float Lowest(string code) => ShapeOf(code)[1];

    public static bool IsMeasured(string code) => Shapes.Value.ContainsKey(CodeOf(code));

    private static float[] ShapeOf(string code) => Shapes.Value.GetValueOrDefault(CodeOf(code)) ?? Person;
}
