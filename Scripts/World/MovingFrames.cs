using System.Text.RegularExpressions;
using CampCheck.Shared;
using Godot;

namespace CampCheck.World;

/// <summary>
/// Plays the painted animations that have no shader of their own: mud, water in buckets, plasma lamps, burning coals and rain in the later zones.
/// The frames are EverQuest's, at its own pace, and lie next to the first one in the extracted textures.
/// </summary>
internal static partial class MovingFrames
{
    internal enum Look { Liquid, Plasma, Coals, Rain }

    /// <param name="Bounce">Forward and back, instead of around.</param>
    internal readonly record struct Film(Look Look, string First, int Count, float Seconds, bool Bounce);

    [GeneratedRegex(@"^(d|tm|ta|tau|t\d+)_")]
    private static partial Regex Prefix();

    private static readonly Dictionary<string, Texture2DArray> Loaded = new();

    internal static Film? Of(string material) => Prefix().Replace(material.Trim().ToLowerInvariant(), "") switch
    {
        "amud01" => new(Look.Liquid, "01", 24, .12f, false),
        "pojwater01" => new(Look.Liquid, "01", 4, .1f, true),
        "poiplasma01" => new(Look.Plasma, "01", 6, .2f, true),
        "trancoals01" => new(Look.Coals, "01", 6, .1f, true),
        "potranrain01a" => new(Look.Rain, "01a", 4, .1f, true),
        "potranrain02" => new(Look.Rain, "02", 16, .1f, false),
        _ => null,
    };

    internal static ShaderMaterial? TryCreate(MaterialMeta meta)
    {
        if (Of(meta.Name) is not { } film || Frames(meta.OriginalTexturePath, film.First, film.Count) is not { } frames) return null;
        var material = FireVolumes.Material(film.Look == Look.Rain ? "moving_light" : "moving");
        material.ResourceName = meta.Name;
        material.SetShaderParameter("frames", frames);
        material.SetShaderParameter("count", film.Count);
        material.SetShaderParameter("pace", film.Seconds);
        material.SetShaderParameter("bounce", film.Bounce);
        if (film.Look == Look.Liquid) material.SetShaderParameter("wet", 1f);
        if (film.Look == Look.Plasma) material.SetShaderParameter("glow", .9f);
        if (film.Look == Look.Coals) material.SetShaderParameter("embers", 2.2f);
        return material;
    }

    /// <summary>All frames in one texture, or null when one is missing, which leaves the still picture in place.</summary>
    internal static Texture2DArray? Frames(string? first, string number1, int count)
    {
        if (string.IsNullOrWhiteSpace(first)) return null;
        if (Loaded.TryGetValue(first, out var known) && GodotObject.IsInstanceValid(known)) return known;
        // The first frame can be stored with its render method behind the name, as in potranrain02_ta.png.
        string folder = Path.GetDirectoryName(first)!, name = Regex.Replace(Path.GetFileNameWithoutExtension(first).ToLowerInvariant(), @"_(tm|ta|tau|t\d+)$", "");
        if (!name.EndsWith(number1, StringComparison.Ordinal)) return null;
        string stem = name[..^number1.Length];
        var images = new Image?[count];
        Parallel.For(0, count, i =>
        {
            string number = number1.Length == 3 ? $"{number1[..2]}{(char)(number1[2] + i)}" : $"{int.Parse(number1) + i:D2}";
            string file = Path.Combine(folder, stem + number + ".png");
            if (!File.Exists(file)) return;
            var image = Image.LoadFromFile(file);
            if (image == null || image.IsEmpty()) return;
            image.Convert(Image.Format.Rgba8);
            image.GenerateMipmaps();
            images[i] = image;
        });
        if (images.Any(i => i == null || i.GetSize() != images[0]!.GetSize()))
        {
            GD.Print($"EverQuest: {name} stands still, because not all of its {count} frames are there");
            return null;
        }
        var frames = new Texture2DArray();
        if (frames.CreateFromImages(new Godot.Collections.Array<Image>(images!)) != Error.Ok) return null;
        foreach (var image in images) EngineWork.Release(image!);
        return Loaded[first] = frames;
    }
}
