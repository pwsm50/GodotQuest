using CampCheck.Game.Characters;
using CampCheck.Game.Items;
using CampCheck.World;
using Godot;

namespace CampCheck.Player;

/// <summary>Per-part skin selection shared by the avatar and character preview.</summary>
internal sealed class ArmorTextures
{
    private static readonly System.Text.RegularExpressions.Regex Part = new(
        @"^([a-z]{3})(ch|ua|fa|hn|lg|ft)\d{2}(\d{2}.*)$",
        System.Text.RegularExpressions.RegexOptions.IgnoreCase);
    private readonly List<(MeshInstance3D Mesh, int Index, Material? Previous)> _changes = new();
    public int Count => _changes.Count;
    public int Missing { get; private set; }

    public void Apply(Node root, CharacterState character)
    {
        foreach (var change in _changes)
            if (GodotObject.IsInstanceValid(change.Mesh))
                change.Mesh.SetSurfaceOverrideMaterial(change.Index, change.Previous);
        _changes.Clear();
        Missing = 0;
        var cache = new Dictionary<(string, string), Texture2D>();
        foreach (var body in NearMobTemplate.FindAll<MeshInstance3D>(root))
        {
            if (body.Mesh == null) continue;
            for (int i = 0; i < body.Mesh.GetSurfaceCount(); i++)
            {
                if (body.GetActiveMaterial(i) is not BaseMaterial3D original || !original.HasMeta("body_image")) continue;
                string path = original.GetMeta("body_image").AsString();
                var match = Part.Match(System.IO.Path.GetFileName(path));
                if (!match.Success) continue;
                var slot = match.Groups[2].Value.ToLowerInvariant() switch
                {
                    "lg" => EquipSlot.Legs, "ft" => EquipSlot.Feet, "hn" => EquipSlot.Hands,
                    "ua" => EquipSlot.Arms, "fa" => character.GetEquippedItem(EquipSlot.Wrist1) != null
                        ? EquipSlot.Wrist1 : EquipSlot.Wrist2,
                    _ => EquipSlot.Chest
                };
                var item = character.GetEquippedItem(slot);
                if (item == null) continue;
                var visual = EquipmentVisualResolver.ResolveArmorVisual(slot, item);
                int tier = visual.Material switch { "plate" or "bronze" => 3, "chain" => 2, "skin" => 0, _ => 1 };
                if (tier == 0) continue;
                string variant = $"{match.Groups[1].Value}{match.Groups[2].Value}{tier:00}{match.Groups[3].Value}";
                string file = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(path)!, variant);
                if (!cache.TryGetValue((file, visual.TintHex), out var texture))
                {
                    if (!System.IO.File.Exists(file)) { Missing++; continue; }
                    using var image = Image.LoadFromFile(file);
                    if (image == null || image.IsEmpty()) { Missing++; continue; }
                    Tint(image, Color.FromString(visual.TintHex, Colors.White));
                    image.GenerateMipmaps();
                    texture = ImageTexture.CreateFromImage(image);
                    cache[(file, visual.TintHex)] = texture;
                }
                var material = (BaseMaterial3D)original.Duplicate();
                material.AlbedoTexture = texture;
                material.TextureFilter = BaseMaterial3D.TextureFilterEnum.NearestWithMipmaps;
                _changes.Add((body, i, body.GetSurfaceOverrideMaterial(i)));
                body.SetSurfaceOverrideMaterial(i, material);
            }
        }
    }

    // Same luminance curve as the supplied Java renderer. Preserve transparency.
    private static void Tint(Image image, Color tint)
    {
        image.Convert(Image.Format.Rgba8);
        byte[] pixels = image.GetData();
        for (int i = 0; i < pixels.Length; i += 4)
        {
            float light = Math.Min(255f, 1.35f * (.299f * pixels[i] + .587f * pixels[i+1] + .114f * pixels[i+2]));
            pixels[i] = (byte)MathF.Round(light * tint.R);
            pixels[i+1] = (byte)MathF.Round(light * tint.G);
            pixels[i+2] = (byte)MathF.Round(light * tint.B);
        }
        image.SetData(image.GetWidth(), image.GetHeight(), false, Image.Format.Rgba8, pixels);
    }
}
