using CampCheck.Game.Characters;
using CampCheck.Game.Items;
using CampCheck.World;
using Godot;

namespace CampCheck.Player;

/// <summary>
/// Applies equipped-item appearance to the player avatar: chest armor texture tint modulates the
/// character materials, and the main-hand weapon builds a styled mesh (sword, dagger, mace, staff,
/// axe, bow, fist) from ItemDatabase visual metadata. True EQ item meshes are not bundled; local
/// assets can replace the procedural fallback later.
/// </summary>
public sealed class PlayerEquipmentVisuals
{
    private readonly PlayerController _player;
    private readonly Node3D _pivot;
    private Node3D? _weaponRoot;
    private readonly Dictionary<MeshInstance3D, Material?[]> _originalMaterials = new();
    private string _armorTintHex = "#FFFFFF";
    private string _armorTextureKey = "skin";
    private string _weaponKey = "unarmed";
    private string _weaponStyle = "fist";
    private float _weaponLength = 0.2f;

    public string ArmorTintHex => _armorTintHex;
    public string ArmorTextureKey => _armorTextureKey;
    public string WeaponKey => _weaponKey;
    public string WeaponStyle => _weaponStyle;
    public bool HasWeaponMesh => _weaponRoot != null && GodotObject.IsInstanceValid(_weaponRoot);

    public PlayerEquipmentVisuals(PlayerController player)
    {
        _player = player;
        _pivot = new Node3D { Name = "WeaponPivot" };
        player.AddChild(_pivot);
        SyncPivot();
    }

    public void SyncPivot()
    {
        float h = _player.VisualHeightMeters;
        _pivot.Position = new Vector3(0f, h * 0.64f, 0f);
        _pivot.Rotation = new Vector3(0f, _player.FacingYaw + PlayerController.ModelFacingOffsetYaw, 0f);
    }

    public void Refresh(CharacterState character)
    {
        if (character == null) return;
        ApplyArmor(character);
        ApplyWeapon(character);
        SyncPivot();
    }

    private static Color ParseColor(string? hex, Color fallback)
    {
        if (string.IsNullOrWhiteSpace(hex)) return fallback;
        string s = hex.Trim();
        if (!s.StartsWith("#")) s = "#" + s;
        return Color.FromHtml(s);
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
                    dup.AlbedoColor = new Color(
                        Mathf.Clamp(tint.R * 1.15f, 0f, 1f),
                        Mathf.Clamp(tint.G * 1.15f, 0f, 1f),
                        Mathf.Clamp(tint.B * 1.15f, 0f, 1f),
                        1f);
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
        if (_weaponRoot != null && GodotObject.IsInstanceValid(_weaponRoot))
        {
            Node3D old = _weaponRoot;
            old.GetParent()?.RemoveChild(old);
            old.QueueFree();
        }
        _weaponRoot = null;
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

        string key = $"{_weaponKey}|{style}|{length:0.00}|{visual.TintHex}";
        if (_weaponRoot != null && GodotObject.IsInstanceValid(_weaponRoot) && (string)_weaponRoot.GetMeta("look_key", "") == key) return;
        ClearWeapon();
        if (item == null || item.Kind != ItemKind.Weapon)
        {
            _weaponKey = "unarmed";
            _weaponStyle = "fist";
            return;
        }

        Color tint = ParseColor(visual.TintHex, new Color(0.78f, 0.78f, 0.82f));
        Color wood = new(0.32f, 0.20f, 0.11f);
        StandardMaterial3D metal = Mat(tint, 0.65f, 0.32f);
        StandardMaterial3D woodMat = Mat(wood, 0.05f, 0.8f);

        var root = new Node3D { Name = "EquippedWeapon" };
        root.SetMeta("look_key", key);
        root.Position = new Vector3(0.24f * (length / 0.9f), 0.02f, -0.28f);
        root.Rotation = new Vector3(0f, 0f, -0.28f);
        _pivot.AddChild(root);
        _weaponRoot = root;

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
                root.AddChild(Cylinder("Shaft", 0.022f, 0.028f, shaft, new Vector3(0f, shaft * 0.5f - shaft * 0.25f, 0f), woodMat));
                if (style == "spear" || style == "polearm")
                {
                    root.AddChild(Cylinder("Head", 0.0f, 0.065f, 0.30f, new Vector3(0f, shaft * 0.5f + 0.02f, 0f), metal));
                }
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
    }
}
