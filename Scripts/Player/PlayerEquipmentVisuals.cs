using CampCheck.Game.Characters;
using CampCheck.Game.Items;
using CampCheck.World;
using Godot;

namespace CampCheck.Player;

/// <summary>
/// Applies equipped-item appearance to the player avatar: chest armor texture tint modulates the
/// character materials, and the main-hand weapon loads the real EQ gequip model from manifest.equipment
/// and attaches it to the skeleton's r_point hand bone (with a hand-attached procedural fallback when
/// the local asset is missing). No EQ assets are bundled; they are read from the local asset folder.
/// </summary>
public sealed class PlayerEquipmentVisuals
{
    private readonly PlayerController _player;
    private readonly string? _assetsRoot;
    private Node3D? _weaponRoot;
    private Node? _weaponAttach;
    private readonly Dictionary<MeshInstance3D, Material?[]> _originalMaterials = new();
    private string _armorTintHex = "#FFFFFF";
    private string _armorTextureKey = "skin";
    private string _weaponKey = "unarmed";
    private string _weaponStyle = "fist";
    private float _weaponLength = 0.2f;
    private string _loggedWeaponKey = "";
    public string ResolvedWeaponModel { get; private set; } = "";
    public bool WeaponUsingEqModel { get; private set; }

    public string ArmorTintHex => _armorTintHex;
    public string ArmorTextureKey => _armorTextureKey;
    public string WeaponKey => _weaponKey;
    public string WeaponStyle => _weaponStyle;
    public bool HasWeaponMesh => _weaponRoot != null && GodotObject.IsInstanceValid(_weaponRoot);

    public PlayerEquipmentVisuals(PlayerController player, string? assetsRoot = null)
    {
        _player = player;
        _assetsRoot = assetsRoot;
    }

    /// <summary>Kept for callers from the old fixed weapon pivot; the weapon now follows the hand bone.</summary>
    public void SyncPivot()
    {
    }

    public void Refresh(CharacterState character)
    {
        if (character == null) return;
        ApplyArmor(character);
        ApplyWeapon(character);
    }

    private static Color ParseColor(string? hex, Color fallback)
    {
        if (string.IsNullOrWhiteSpace(hex)) return fallback;
        string s = hex.Trim();
        if (!s.StartsWith('#')) s = "#" + s;
        try { return Color.FromHtml(s); } catch { return fallback; }
    }

    private void ApplyArmor(CharacterState character)
    {
        ItemDef? chest = character.GetEquippedItem(EquipSlot.Chest);
        ArmorVisualDef visual = EquipmentVisualResolver.ResolveArmorVisual(EquipSlot.Chest, chest);
        _armorTintHex = visual.TintHex;
        _armorTextureKey = visual.TextureKey;
        Color tint = ParseColor(visual.TintHex, Colors.White);
        bool apply = chest != null;

        foreach (MeshInstance3D mesh in NearMobTemplate.FindAll<MeshInstance3D>(_player.ModelRoot))
        {
            if (mesh.Mesh == null) continue;
            int surfaceCount = mesh.Mesh.GetSurfaceCount();
            if (!_originalMaterials.TryGetValue(mesh, out Material?[]? originals))
            {
                originals = new Material?[surfaceCount];
                for (int s = 0; s < surfaceCount; s++)
                    originals[s] = mesh.GetSurfaceOverrideMaterial(s) ?? mesh.Mesh.SurfaceGetMaterial(s);
                _originalMaterials[mesh] = originals;
            }
            for (int s = 0; s < surfaceCount; s++)
            {
                Material? original = s < originals.Length ? originals[s] : null;
                if (!apply)
                {
                    mesh.SetSurfaceOverrideMaterial(s, null);
                    continue;
                }
                if (original == null) continue;
                if (original is BaseMaterial3D baseMat)
                {
                    var dup = baseMat.Duplicate() as BaseMaterial3D ?? new StandardMaterial3D();
                    // Keep the model's original albedo (skin and armor textures). The old dark leather
                    // tint multiplied the whole body and made the player look like he stood in the dark.
                    dup.Metallic = 0f;
                    dup.Roughness = 0.95f;
                    dup.MetallicSpecular = 0.08f;
                    mesh.SetSurfaceOverrideMaterial(s, dup);
                }
            }
        }
    }

    private static StandardMaterial3D Mat(Color color, float metallic = 0.35f, float roughness = 0.55f)
        => new()
        {
            AlbedoColor = color,
            Metallic = metallic,
            Roughness = roughness,
            MetallicSpecular = 0.6f,
        };

    private static MeshInstance3D Box(string name, Vector3 size, Vector3 pos, Material mat)
        => new()
        {
            Name = name,
            Mesh = new BoxMesh { Size = size },
            Position = pos,
            MaterialOverride = mat,
            CastShadow = GeometryInstance3D.ShadowCastingSetting.On,
        };

    private static MeshInstance3D Cylinder(string name, float topRadius, float bottomRadius, float height, Vector3 pos, Material mat)
        => new()
        {
            Name = name,
            Mesh = new CylinderMesh { TopRadius = topRadius, BottomRadius = bottomRadius, Height = height, RadialSegments = 10, Rings = 1 },
            Position = pos,
            MaterialOverride = mat,
        };

    private void ClearWeapon()
    {
        if (_weaponAttach != null && GodotObject.IsInstanceValid(_weaponAttach))
        {
            Node attach = _weaponAttach;
            attach.GetParent()?.RemoveChild(attach);
            attach.QueueFree();
        }
        else if (_weaponRoot != null && GodotObject.IsInstanceValid(_weaponRoot))
        {
            Node3D old = _weaponRoot;
            old.GetParent()?.RemoveChild(old);
            old.QueueFree();
        }
        _weaponRoot = null;
        _weaponAttach = null;
        WeaponUsingEqModel = false;
        ResolvedWeaponModel = "";
    }

    private Vector3 RawHandFallbackPosition()
    {
        Aabb bounds = EqWeaponModels.MeasureBounds(_player.ModelRoot);
        if (bounds.Size.LengthSquared() < 1e-6f) return new Vector3(0.2f, 1.0f, 0.2f);
        // EQ characters face local +X and are roughly Z-symmetric. Right hand sits forward, low and to one side.
        return new Vector3(
            bounds.Position.X + bounds.Size.X * 0.62f,
            bounds.Position.Y + bounds.Size.Y * 0.48f,
            bounds.Position.Z + bounds.Size.Z * 0.5f + bounds.Size.Z * 0.2f);
    }

    private void AttachRoot(Node3D root, float meterScale)
    {
        BoneAttachment3D? attach = EqWeaponModels.AttachToBone(_player.ModelRoot, root, EqWeaponModels.MainHandBone);
        if (attach != null)
        {
            _weaponAttach = attach;
        }
        else
        {
            // No r_point bone (bind-pose or unusual model): put the item at the approximate hand position.
            root.Position = RawHandFallbackPosition();
            root.Scale = Vector3.One * meterScale;
            _player.ModelRoot.AddChild(root);
            _weaponAttach = root;
        }
        _weaponRoot = root;
    }

    private void ApplyWeapon(CharacterState character)
    {
        ItemDef? item = character.GetEquippedItem(EquipSlot.MainHand);
        WeaponVisualDef visual = EquipmentVisualResolver.ResolveWeaponVisual(item);
        string style = (visual.Style ?? "sword").Trim().ToLowerInvariant();
        float length = Mathf.Clamp(visual.LengthMeters > 0.1f ? visual.LengthMeters : 0.8f, 0.25f, 2.4f);
        _weaponKey = visual.ModelKey ?? "unarmed";
        _weaponStyle = style;
        _weaponLength = length;

        if (item == null || item.Kind != ItemKind.Weapon)
        {
            ClearWeapon();
            _weaponKey = "unarmed";
            _weaponStyle = "fist";
            return;
        }

        string key = $"{item.Id}|{_weaponKey}|{style}|{length:0.00}|{visual.TintHex}";
        if (_weaponRoot != null && GodotObject.IsInstanceValid(_weaponRoot) && (string)_weaponRoot.GetMeta("look_key", "") == key) return;
        ClearWeapon();

        // 1) Real EQ item model from manifest.equipment, attached raw to r_point.
        if (EqWeaponModels.TryLoad(_assetsRoot, visual, msg => GD.Print("Camp Check weapon: " + msg),
                out string resolvedCode, out string missingCode, out string error) is { } eqModel)
        {
            eqModel.SetMeta("look_key", key);
            AttachRoot(eqModel, 1f);
            WeaponUsingEqModel = true;
            ResolvedWeaponModel = resolvedCode;
            if (_loggedWeaponKey != key)
            {
                _loggedWeaponKey = key;
                GD.Print($"Camp Check: main-hand '{item.Name}' uses EQ item model {resolvedCode} attached to r_point ({((bool)eqModel.GetMeta("eq_scaled8", false) ? "scaled 8x (longest side < 1 unit)" : "raw scale")}).");
            }
            return;
        }

        if (_loggedWeaponKey != key)
        {
            _loggedWeaponKey = key;
            GD.Print($"Camp Check: main-hand '{item.Name}' uses the procedural fallback attached to r_point; wanted {missingCode} ({error}). Add the gequip model to the local EQ assets to see the EverQuest weapon.");
        }

        // 2) Procedural fallback, sized in meters but attached to the same hand bone so the grip stays in the hand.
        Color tint = ParseColor(visual.TintHex, new Color(0.78f, 0.78f, 0.82f));
        Color wood = new(0.32f, 0.20f, 0.11f);
        StandardMaterial3D metal = Mat(tint, 0.65f, 0.32f);
        StandardMaterial3D woodMat = Mat(wood, 0.05f, 0.8f);
        var root = new Node3D { Name = "EquippedWeapon" };
        root.SetMeta("look_key", key);
        bool twoHand = visual.IsTwoHanded || length > 1.25f;
        switch (style)
        {
            case "fist":
                root.AddChild(Box("Knuckle", new Vector3(0.10f, 0.10f, 0.11f), new Vector3(0.05f, 0.04f, 0f), metal));
                break;
            case "staff":
            case "polearm":
            case "spear":
            {
                float shaft = length;
                root.AddChild(Cylinder("Shaft", 0.022f, 0.028f, shaft, new Vector3(0f, shaft * 0.25f, 0f), woodMat));
                if (style == "spear" || style == "polearm")
                    root.AddChild(Cylinder("Head", 0.0f, 0.065f, 0.30f, new Vector3(0f, shaft * 0.5f + 0.17f, 0f), metal));
                else
                {
                    root.AddChild(Box("Cap", new Vector3(0.07f, 0.10f, 0.07f), new Vector3(0f, shaft * 0.5f + 0.02f, 0f), metal));
                    root.AddChild(Box("Orb", new Vector3(0.13f, 0.13f, 0.13f), new Vector3(0f, shaft * 0.5f - 0.10f, 0f), metal));
                }
                break;
            }
            case "mace":
            case "hammer":
            case "club":
            case "blunt":
            {
                float shaft = Mathf.Clamp(length * 0.75f, 0.35f, 1.4f);
                root.AddChild(Cylinder("Shaft", 0.022f, 0.026f, shaft, new Vector3(0f, shaft * 0.2f, 0f), woodMat));
                root.AddChild(Box("Head", new Vector3(0.18f, 0.17f, 0.18f), new Vector3(0f, shaft * 0.72f, 0f), metal));
                if (style == "mace") root.AddChild(Box("Flange", new Vector3(0.26f, 0.06f, 0.06f), new Vector3(0f, shaft * 0.72f, 0f), metal));
                break;
            }
            case "axe":
            {
                float shaft = Mathf.Clamp(length * 0.8f, 0.5f, 1.8f);
                root.AddChild(Cylinder("Shaft", 0.024f, 0.028f, shaft, new Vector3(0f, shaft * 0.22f, 0f), woodMat));
                root.AddChild(Box("Blade", new Vector3(0.24f, 0.26f, 0.035f), new Vector3(0.10f, shaft * 0.66f, 0f), metal));
                break;
            }
            case "bow":
                root.AddChild(Cylinder("Stave", 0.018f, 0.018f, length, new Vector3(0f, 0f, 0f), woodMat));
                root.AddChild(Box("Grip", new Vector3(0.05f, 0.16f, 0.05f), Vector3.Zero, woodMat));
                break;
            case "dagger":
            {
                float blade = Mathf.Clamp(length, 0.25f, 0.55f);
                root.AddChild(Box("Grip", new Vector3(0.036f, 0.16f, 0.036f), new Vector3(0f, -0.02f, 0f), woodMat));
                root.AddChild(Box("Guard", new Vector3(0.12f, 0.028f, 0.05f), new Vector3(0f, 0.08f, 0f), metal));
                root.AddChild(Box("Blade", new Vector3(0.055f, blade, 0.016f), new Vector3(0f, 0.10f + blade * 0.5f, 0f), metal));
                break;
            }
            case "twohandsword":
            case "greatsword":
            {
                float blade = Mathf.Clamp(length * 0.8f, 0.8f, 1.8f);
                root.AddChild(Cylinder("Grip", 0.024f, 0.026f, twoHand ? 0.34f : 0.20f, new Vector3(0f, -0.04f, 0f), woodMat));
                root.AddChild(Box("Guard", new Vector3(0.28f, 0.04f, 0.06f), new Vector3(0f, 0.14f, 0f), metal));
                root.AddChild(Box("Blade", new Vector3(0.075f, blade, 0.018f), new Vector3(0f, 0.16f + blade * 0.5f, 0f), metal));
                break;
            }
            default:
            {
                float blade = Mathf.Clamp(length, 0.5f, 1.4f);
                root.AddChild(Box("Grip", new Vector3(0.036f, 0.20f, 0.036f), new Vector3(0f, -0.02f, 0f), woodMat));
                root.AddChild(Box("Pommel", new Vector3(0.065f, 0.06f, 0.065f), new Vector3(0f, -0.15f, 0f), metal));
                root.AddChild(Box("Guard", new Vector3(0.22f, 0.04f, 0.06f), new Vector3(0f, 0.10f, 0f), metal));
                root.AddChild(Box("Blade", new Vector3(0.065f, blade, 0.018f), new Vector3(0f, 0.12f + blade * 0.5f, 0f), metal));
                break;
            }
        }
        float inv = 1f / MathF.Max(0.0001f, _player.ModelScale);
        AttachRoot(root, inv);
    }
}
