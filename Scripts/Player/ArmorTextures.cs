using System.Text.RegularExpressions;
using CampCheck.Game.Characters;
using CampCheck.Game.Items;
using CampCheck.World;
using Godot;

namespace CampCheck.Player;

/// <summary>
/// Worn gear on an EverQuest body, shared by the avatar and the character preview. Each body part takes the
/// texture of its item's material. Robes and helmets have meshes of their own, which replace parts of the body.
/// See docs/reference/equipment-looks.md.
/// </summary>
internal sealed class ArmorTextures
{
    // <race><part><material><piece>. The human male chain forearm has "base" at the end of its name.
    // A bare Vah Shir has fur there, <race><part>sk<fur><piece>.
    private static readonly Regex Part = new(@"^([a-z]{3})(ch|ua|fa|hn|lg|ft)(\d{2}(?=\d{2})|(?<=^ke[mf]..)sk\d)(\d{1,2}).*$", RegexOptions.IgnoreCase);
    private static readonly Regex Robe = new(@"^clk04(\d{2})\.png$", RegexOptions.IgnoreCase);
    private static readonly StandardMaterial3D Hidden = new()
    {
        AlbedoColor = new Color(0, 0, 0, 0), Transparency = BaseMaterial3D.TransparencyEnum.AlphaScissor, AlphaScissorThreshold = .5f,
        ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
    };
    private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, Lazy<EqBodyVariant?>> Variants = new();

    private readonly List<(MeshInstance3D Mesh, int Index, Material? Previous)> _changes = new();
    private readonly List<MeshInstance3D> _added = new();
    private readonly Dictionary<(string File, string Tint), Texture2D?> _textures = new();
    /// <summary>What somebody wears now, so that two in the same armor share its pictures.</summary>
    private static readonly System.Collections.Concurrent.ConcurrentDictionary<(string File, string Tint), WeakReference<Texture2D>> Shared = new();

    /// <summary>Body surfaces that show an item.</summary>
    public int Count { get; private set; }
    /// <summary>Surfaces in Velious armor that show the older kind, because the local assets lack its texture.</summary>
    public int Fallbacks { get; private set; }
    /// <summary>Surfaces whose texture or mesh is not in the local assets.</summary>
    public int Missing { get; private set; }
    /// <summary>The extra mesh in use, such as "hum_00" for a robe.</summary>
    public string Meshes { get; private set; } = "";

    public void Apply(Node root, CharacterState character) => Apply(root, character.ShownItem, character.FaceIndex);

    /// <param name="worn">What is in each slot.</param>
    internal void Apply(Node root, Func<EquipSlot, ItemDef?> worn, int face)
    {
        var ghost = GhostLook.Lift(root);
        try { PutOn(root, worn, face); }
        finally { GhostLook.Cover(ghost); }
    }

    private void PutOn(Node root, Func<EquipSlot, ItemDef?> worn, int face)
    {
        foreach (var change in _changes)
            if (GodotObject.IsInstanceValid(change.Mesh))
                change.Mesh.SetSurfaceOverrideMaterial(change.Index, change.Previous);
        _changes.Clear();
        foreach (var mesh in _added)
            if (GodotObject.IsInstanceValid(mesh)) { mesh.GetParent()?.RemoveChild(mesh); mesh.QueueFree(); }
        _added.Clear();
        _textures.Clear();
        Count = Missing = Fallbacks = 0;
        Meshes = "";

        ArmorVisualDef? chest = Look(worn, EquipSlot.Chest), head = Look(worn, EquipSlot.Head);
        int wornRobe = chest?.Look is >= 10 and <= 16 ? chest.Look : 0;
        int wornHelm = head?.OlderLook is >= 1 and <= 4 ? head.OlderLook : 0;
        foreach (var body in NearMobTemplate.FindAll<MeshInstance3D>(root))
        {
            if (body.Mesh == null || body.Skin == null) continue;
            var surfaces = new List<(int Index, BaseMaterial3D Material, string Path, Match Part)>();
            for (int i = 0; i < body.Mesh.GetSurfaceCount(); i++)
                if (body.GetActiveMaterial(i) is BaseMaterial3D material && material.HasMeta("body_image"))
                {
                    string path = material.GetMeta("body_image").AsString();
                    surfaces.Add((i, material, path, Part.Match(System.IO.Path.GetFileName(path))));
                }
            if (surfaces.Count(s => s.Part.Success) < 6) continue; // Not the body, but something it holds.
            string code = surfaces.First(s => s.Part.Success).Part.Groups[1].Value.ToLowerInvariant();
            string models = System.IO.Path.GetDirectoryName(System.IO.Path.GetDirectoryName(surfaces[0].Path)!)!;

            // EverQuest has neither robes nor helmets for the Vah Shir. A robe shows as cloth on them, and kem_00 is a mane.
            bool fur = surfaces.Any(s => IsFur(s.Part));
            int robe = fur ? 0 : wornRobe, helm = fur ? 0 : wornHelm;
            EqBodyVariant? robeMesh = robe == 0 ? null : Variant(models, code, 0, 0, body);
            EqBodyVariant? helmMesh = helm == 0 ? null : Variant(models, code, helm, face, body) ?? (helm == 4 ? Variant(models, code, 1, face, body) : null);
            if (robe != 0 && robeMesh == null) Missing++;
            if (helm != 0 && helmMesh == null) Missing++;

            foreach (var (index, original, path, part) in surfaces)
            {
                if (!part.Success)
                {
                    if (helmMesh != null) Change(body, index, Hidden);
                    // Erudites wear the hood of their robe.
                    else if (robeMesh != null && System.IO.Path.GetFileName(path).StartsWith("clk", StringComparison.OrdinalIgnoreCase))
                        Wear(body, index, original, RobeFile(path, robe, "06") ?? path, chest!.TintHex);
                    continue;
                }
                if (robeMesh != null) { Change(body, index, Hidden); continue; }
                if (Visual(worn, part) is not { } visual) continue;
                string? file = BodyFile(path, part, visual.Look);
                // The scales on an iksar's tail have no armor.
                if (file == null) { if (!part.Value.StartsWith("ik", StringComparison.OrdinalIgnoreCase) || part.Groups[2].Value != "lg" || part.Groups[4].Value != "04") Missing++; continue; }
                if (visual.Look >= 17 && VeliousFile(path, part, visual.Look) == null) Fallbacks++;
                if (file == path && (IsWhite(visual.TintHex) || IsFur(part))) continue; // Plain cloth is what the body already wears, and fur has no dye.
                Wear(body, index, original, file, visual.TintHex, visual.Prism);
            }

            if (robeMesh != null)
                Add(body, robeMesh, s =>
                {
                    string name = System.IO.Path.GetFileName(s.Image);
                    if (Robe.Match(name) is { Success: true } cloth) return (RobeFile(s.Image, robe, cloth.Groups[1].Value) ?? s.Image, chest!.TintHex);
                    if (Part.Match(name) is not { Success: true } part) return null;
                    return Visual(worn, part) is { } visual && BodyFile(s.Image, part, visual.Look) is { } file ? (file, visual.TintHex) : (s.Image, "#FFFFFF");
                });
            if (helmMesh != null)
            {
                // What the bare head also has is skin or hair and keeps its color.
                var bare = surfaces.Where(s => !s.Part.Success).Select(s => Piece(s.Path)).ToHashSet(StringComparer.OrdinalIgnoreCase);
                Add(body, helmMesh, s => Part.IsMatch(System.IO.Path.GetFileName(s.Image)) ? null
                    : (s.Image, bare.Contains(Piece(s.Image)) && !System.IO.Path.GetFileName(s.Image).Contains("helm", StringComparison.OrdinalIgnoreCase) ? "#FFFFFF" : head!.TintHex));
            }
        }
    }

    private static ArmorVisualDef? Look(Func<EquipSlot, ItemDef?> worn, EquipSlot slot)
        => worn(slot) is { } item ? EquipmentVisualResolver.ResolveArmorVisual(slot, item) : null;

    private static ArmorVisualDef? Visual(Func<EquipSlot, ItemDef?> worn, Match part) => part.Groups[2].Value.ToLowerInvariant() switch
    {
        "lg" => Look(worn, EquipSlot.Legs),
        "ft" => Look(worn, EquipSlot.Feet),
        "hn" => Look(worn, EquipSlot.Hands),
        "ua" => Look(worn, EquipSlot.Arms),
        "fa" => Look(worn, EquipSlot.Wrist1) ?? Look(worn, EquipSlot.Wrist2),
        _ => Look(worn, EquipSlot.Chest),
    };

    private static string Bare(MeshInstance3D body, int surface)
        => body.GetActiveMaterial(surface) is { } material && material.HasMeta("body_image") ? System.IO.Path.GetFileName(material.GetMeta("body_image").AsString()) : "";

    // The picture of a face has its number in the name.
    private static string Piece(string image) => Regex.Replace(System.IO.Path.GetFileName(image), @"^([a-z]{3}he0)\d(\d)\.", "${1}0$2.", RegexOptions.IgnoreCase);

    private static EqBodyVariant? Variant(string models, string code, int number, int face, MeshInstance3D body)
    {
        string file = System.IO.Path.Combine(models, $"{code}_{number:00}.gltf");
        return Variants.GetOrAdd(file, _ => new(() =>
        {
            var ordinary = new Dictionary<string, Godot.Collections.Array>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < body.Mesh.GetSurfaceCount(); i++)
                if (Bare(body, i) is var image && Part.IsMatch(image)) ordinary[image] = body.Mesh.SurfaceGetArrays(i);
            return EqBodyVariant.Load(file, code, 0, ordinary);
        })).Value?.WithFace(code, face);
    }

    private static bool IsFur(Match part) => part.Success && part.Groups[3].Value.StartsWith("sk", StringComparison.OrdinalIgnoreCase);

    /// <summary>The texture of one body part in an EverQuest material, or null when the race has none.</summary>
    internal static string? BodyFile(string path, Match part, int look)
    {
        if (VeliousFile(path, part, look) is { } velious) return velious;
        string folder = System.IO.Path.GetDirectoryName(path)!;
        // Only humans, erudites and iksar have monk armor. A robe's number means nothing on other parts.
        foreach (int material in ArmorVisualDef.Older(look) switch { 4 => new[] { 4, 1 }, >= 1 and <= 3 and var older => new[] { older }, _ => new[] { 0 } })
        {
            if (IsFur(part))
            {
                // Their cloth leaves the hands bare: its picture for them is an empty dummy.
                if (material == 0 && part.Groups[2].Value.Equals("hn", StringComparison.OrdinalIgnoreCase)) return path;
                if (EqGltfLoader.FurArmor(path, material) is { } armor) return armor;
                continue;
            }
            if (material == 0) return path;
            string name = $"{part.Groups[1].Value}{part.Groups[2].Value}{material:00}{part.Groups[4].Value}";
            foreach (string end in new[] { ".png", "base.png" })
                if (System.IO.Path.Combine(folder, name + end) is var file && System.IO.File.Exists(file)) return file;
        }
        return null;
    }

    /// <summary>
    /// The armor of Velious lies in the folders of the Quarm client, one for each material: quarm/global17 to global23. Where that
    /// client is the only one, its folder is called world.
    /// </summary>
    private static string? VeliousFile(string path, Match part, int look)
    {
        if (look is < 17 or > 23) return null;
        // <assets>/lantern/global/Characters/Textures/humch0001.png
        string? root = System.IO.Path.GetDirectoryName(path);
        for (int up = 0; up < 4 && root != null; up++) root = System.IO.Path.GetDirectoryName(root);
        if (root == null) return null;
        string name = $"{part.Groups[1].Value}{part.Groups[2].Value}{look}{part.Groups[4].Value}.png";
        return new[] { "quarm", "world" }.Select(from => System.IO.Path.Combine(root, from, "global" + look, "Characters", "Textures", name)).FirstOrDefault(System.IO.File.Exists);
    }

    private static string? RobeFile(string path, int look, string piece)
    {
        string file = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(path)!, $"clk{look - 6:00}{piece}.png");
        return System.IO.File.Exists(file) ? file : null;
    }

    private void Change(MeshInstance3D mesh, int index, Material material)
    {
        _changes.Add((mesh, index, mesh.GetSurfaceOverrideMaterial(index)));
        mesh.SetSurfaceOverrideMaterial(index, material);
    }

    private void Wear(MeshInstance3D body, int index, BaseMaterial3D original, string file, string tint, int prism = 0)
    {
        if (Dressed(original, file, tint) is not { } material) { Missing++; return; }
        Change(body, index, prism > 0 ? PrismLook.Armor(material, prism) : material);
        Count++;
    }

    private BaseMaterial3D? Dressed(BaseMaterial3D original, string file, string tint)
    {
        if (!_textures.TryGetValue((file, tint), out var texture) && Shared.TryGetValue((file, tint), out var known) && known.TryGetTarget(out texture) && GodotObject.IsInstanceValid(texture))
            _textures[(file, tint)] = texture;
        if (texture == null && !_textures.ContainsKey((file, tint)))
        {
            if (Picture(file, tint) is { } image)
            {
                image.GenerateMipmaps();
                texture = EngineWork.Texture(image);
                WorldTextures.Follow(texture, () => Picture(file, tint), body: true, fine: EqGltfLoader.IsHeadTexture(System.IO.Path.GetFileName(file)));
                Shared[(file, tint)] = new(texture);
            }
            _textures[(file, tint)] = texture;
        }
        if (texture == null) return null;
        var material = (BaseMaterial3D)original.Duplicate();
        material.AlbedoTexture = texture;
        // "body_image" stays the bare body's, so that it can be dressed again.
        material.SetMeta("worn_image", file);
        material.TextureFilter = BaseMaterial3D.TextureFilterEnum.LinearWithMipmapsAnisotropic;
        return material;
    }

    private static Image? Picture(string file, string tint)
    {
        var image = WorldTextures.Load(file);
        if (image != null) Tint(image, Color.FromString(tint, Colors.White));
        return image;
    }

    private void Add(MeshInstance3D body, EqBodyVariant variant, Func<EqBodyVariant.Surface, (string File, string Tint)?> look)
    {
        var mesh = new ArrayMesh();
        foreach (var surface in variant.Surfaces)
        {
            if (look(surface) is not { } chosen) continue;
            var (file, tint) = chosen;
            var material = Dressed(surface.Material, file, tint);
            if (material == null) { Missing++; continue; }
            mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, surface.Arrays);
            mesh.SurfaceSetMaterial(mesh.GetSurfaceCount() - 1, material);
            if (surface.Image != file || !IsWhite(tint)) Count++;
        }
        if (mesh.GetSurfaceCount() == 0) { Missing++; return; }
        var piece = new MeshInstance3D
        {
            Name = "Worn_" + variant.Name, Mesh = mesh, Skin = variant.Skin, Skeleton = body.Skeleton, Transform = body.Transform,
            Layers = body.Layers, CastShadow = body.CastShadow, ExtraCullMargin = body.ExtraCullMargin, CustomAabb = body.CustomAabb,
        };
        body.GetParent().AddChild(piece);
        _added.Add(piece);
        Meshes = (Meshes + " " + variant.Name).Trim();
    }

    private static bool IsWhite(string tint) => tint.Equals("#FFFFFF", StringComparison.OrdinalIgnoreCase);

    // EverQuest multiplies the texture by the item's color. White changes nothing.
    private static void Tint(Image image, Color tint)
    {
        image.Convert(Image.Format.Rgba8);
        if (tint is { R: 1, G: 1, B: 1 }) return;
        byte[] pixels = image.GetData();
        for (int i = 0; i < pixels.Length; i += 4)
        {
            pixels[i] = (byte)MathF.Round(pixels[i] * tint.R);
            pixels[i + 1] = (byte)MathF.Round(pixels[i + 1] * tint.G);
            pixels[i + 2] = (byte)MathF.Round(pixels[i + 2] * tint.B);
        }
        image.SetData(image.GetWidth(), image.GetHeight(), false, Image.Format.Rgba8, pixels);
    }
}
