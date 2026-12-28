using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CampCheck.Game.Characters;
using CampCheck.Game.Items;
using CampCheck.Player;
using CampCheck.Shared;
using CampCheck.World;
using Godot;

namespace CampCheck.UI;

/// <summary>
/// Rotating 3D paper-doll preview for the character sheet. Loads the race model from the local EQ
/// asset index when available and falls back to a stylized mannequin built from primitives. Armor
/// tint/texture keys and the equipped weapon come from EquipmentVisualResolver.
/// </summary>
public partial class CharacterDollView : SubViewportContainer
{
    private const float AutoRotateSpeed = 0.28f;

    private readonly ArmorTextures _armor = new();
    private readonly EqOffHand _offHand = new();
    private readonly EqFists _fists = new();

    private sealed class MannequinPart
    {
        public StandardMaterial3D Material = null!;
        public EquipSlot? Slot;
        public string FallbackMaterial = "skin";
    }

    private readonly SubViewport _viewport = new();
    private readonly Node3D _pivot = new();
    private readonly Camera3D _camera = new();
    private readonly List<MannequinPart> _parts = new();

    private Node3D? _raceHolder;
    private Node3D? _weaponNode;
    private Aabb _raceBounds;
    private float _raceScale = 1f;
    private float _reach;
    private string _loadedKey = "";
    private float _heightMeters = 1.8f;
    private CharacterState? _character;
    private string? _assetsRoot;
    private bool _dragging;
    private bool _autoRotate = true;
    private string _appearanceSignature = "";

    /// <summary>True when the preview is showing a glTF race model instead of the fallback mannequin.</summary>
    public bool UsingRealModel => _raceHolder != null;
    public string LoadedSource { get; private set; } = "mannequin";
    public float PreviewHeightMeters => _heightMeters;
    public int TintedSurfaceCount { get; private set; }

    public CharacterDollView()
    {
        Name = "CharacterDollView";
        Stretch = true;
        CustomMinimumSize = new Vector2(620, 820);
        SizeFlagsHorizontal = SizeFlags.ExpandFill;
        SizeFlagsVertical = SizeFlags.ExpandFill;
        MouseFilter = MouseFilterEnum.Stop;
        FocusMode = FocusModeEnum.None;

        _viewport.Name = "DollViewport";
        _viewport.Size = new Vector2I(620, 820);
        _viewport.OwnWorld3D = true;
        _viewport.TransparentBg = true;
        _viewport.RenderTargetUpdateMode = SubViewport.UpdateMode.WhenVisible;
        _viewport.GuiDisableInput = true;
        AddChild(_viewport);

        var environment = new Godot.Environment
        {
            BackgroundMode = Godot.Environment.BGMode.Color,
            BackgroundColor = new Color(0.025f, 0.033f, 0.052f, 1f),
            AmbientLightSource = Godot.Environment.AmbientSource.Color,
            AmbientLightColor = new Color(0.83f, 0.89f, 1f),
            AmbientLightEnergy = 1.05f,
            TonemapMode = Godot.Environment.ToneMapper.Filmic,
            TonemapExposure = 1.08f,
            ReflectedLightSource = Godot.Environment.ReflectionSource.Disabled,
        };
        var worldEnv = new WorldEnvironment { Name = "DollEnvironment", Environment = environment };
        _viewport.AddChild(worldEnv);

        var keyLight = new DirectionalLight3D
        {
            Name = "DollKeyLight",
            LightColor = new Color(1.0f, 0.94f, 0.84f),
            LightEnergy = 1.32f,
            RotationDegrees = new Vector3(-32f, -30f, 0f),
            ShadowEnabled = false,
        };
        _viewport.AddChild(keyLight);

        var rimLight = new DirectionalLight3D
        {
            Name = "DollRimLight",
            LightColor = new Color(0.55f, 0.68f, 0.95f),
            LightEnergy = 0.65f,
            RotationDegrees = new Vector3(-12f, 145f, 0f),
            ShadowEnabled = false,
        };
        _viewport.AddChild(rimLight);

        _pivot.Name = "DollPivot";
        _viewport.AddChild(_pivot);

        _camera.Name = "DollCamera";
        _camera.Fov = 32f;
        _camera.Current = true;
        _camera.Near = 0.05f;
        _camera.Far = 60f;
        _viewport.AddChild(_camera);
        FrameCamera(1.8f);
    }

    private bool _portraitMode;
    internal void ShowActorPortrait(NearMobTemplate template)
    {
        ClearModel();
        _loadedKey = "";
        _portraitMode = true;
        SetAutoRotate(false);
        float height = Math.Max(.01f,template.RestHeight);
        var holder = new Node3D {
            Rotation = new Vector3(0,-Mathf.Pi*.5f,0),
            Position = Vector3.Down*template.RestMinY
        };
        holder.AddChild(template.Template.Duplicate());
        _pivot.AddChild(holder);
        _zoom = 2.35f;
        FrameCamera(height);
        _viewport.RenderTargetUpdateMode = SubViewport.UpdateMode.Once;
    }

    internal void ShowPortrait(CharacterState character, string? assets)
    {
        _portraitMode = true;
        SetAutoRotate(false);
        SetCharacter(character, assets);
        _zoom = 3.5f;
        FrameCamera(_heightMeters);
        _viewport.RenderTargetUpdateMode = SubViewport.UpdateMode.Once;
    }

    public void SetAutoRotate(bool enabled) => _autoRotate = enabled;

    /// <summary>Points the preview at a character. Rebuilds the model only when the race/gender changes.</summary>
    public void SetCharacter(CharacterState character, string? assetsRoot = null)
    {
        _character = character;
        _assetsRoot = assetsRoot;
        string key = $"{character.Race}|{character.Gender}|{character.FaceIndex}";
        if (key != _loadedKey || _pivot.GetChildCount() == 0)
            RebuildModel(character);
        UpdateAppearance();
    }

    private void RebuildModel(CharacterState character)
    {
        ClearModel();
        _loadedKey = $"{character.Race}|{character.Gender}|{character.FaceIndex}";
        _heightMeters = character.RaceDef.HeightMeters > 0.2f ? character.RaceDef.HeightMeters : 1.8f;
        if (!TryLoadRaceModel(character))
            BuildMannequin(character);
        FrameCamera(_heightMeters);
    }

    private void ClearModel()
    {
        foreach (Node child in _pivot.GetChildren())
        {
            _pivot.RemoveChild(child);
            child.QueueFree();
        }

        _parts.Clear();
        _raceHolder = null;
        _weaponNode = null;
        _raceScale = 1f;
        _reach = 0f;
        _raceBounds = new Aabb();
        TintedSurfaceCount = 0;
        LoadedSource = "mannequin";
        _appearanceSignature = "";
    }

    private bool TryLoadRaceModel(CharacterState character)
    {
        try
        {
            string root = EqAssetsIndex.ResolveAssetsRoot(_assetsRoot);
            if (!System.IO.File.Exists(System.IO.Path.Combine(root, "manifest.json"))) return false;
            string code = character.RaceDef.ModelCode(character.Gender);
            EqRaceModelInfo? info = EqRaceModels.Resolve(root, code, msg => GD.PushWarning("EverQuest character sheet: " + msg));
            if (info == null || !System.IO.File.Exists(info.ModelPath)) return false;

            Node3D? scene = EqGltfLoader.LoadScene(info.ModelPath, character.FaceIndex, code,
                msg => GD.PushWarning("EverQuest character sheet: " + msg), out string loadError);
            if (scene == null)
            {
                GD.PushWarning("EverQuest character sheet: race model import failed (" + loadError + "); using mannequin.");
                return false;
            }

            Aabb? bounds = MeasureBounds(scene);
            float sizeY = bounds?.Size.Y ?? 0f;
            if (!bounds.HasValue || sizeY < 1e-4f)
            {
                scene.Free();
                return false;
            }
            float scale = _heightMeters / sizeY;
            var holder = new Node3D
            {
                Name = "DollRaceModel",
                // EQ characters face local +X; rotate so they face the camera at +Z.
                Rotation = new Vector3(0f, -Mathf.Pi * 0.5f, 0f),
                Scale = Vector3.One * scale,
                Position = new Vector3(0f, -bounds.Value.Position.Y * scale, 0f),
            };
            holder.AddChild(scene);
            _pivot.AddChild(holder);
            _raceHolder = holder;
            _raceBounds = bounds.Value;
            _raceScale = scale;
            LoadedSource = info.ModelPath;

            foreach (AnimationPlayer player in FindAll<AnimationPlayer>(scene))
            {
                string? clip = PickIdleClip(player);
                if (clip == null) continue;
                Animation? anim = player.GetAnimation(clip);
                if (anim != null) anim.LoopMode = Animation.LoopModeEnum.Linear;
                player.Play(clip);
                if (anim != null) _reach = HandReach(scene, anim) * scale;
            }
            return true;
        }
        catch (Exception ex)
        {
            GD.PushWarning("EverQuest character sheet: race model preview unavailable, using mannequin. " + ex.Message);
            return false;
        }
    }

    /// <summary>How far the farther hand is from the middle of the body in the first frame of a clip, in model units.</summary>
    private static float HandReach(Node scene, Animation clip)
    {
        float reach = 0f;
        foreach (Skeleton3D rig in FindAll<Skeleton3D>(scene))
        {
            var pose = new Transform3D[rig.GetBoneCount()];
            for (int i = 0; i < pose.Length; i++) pose[i] = rig.GetBoneRest(i);
            for (int t = 0; t < clip.GetTrackCount(); t++)
            {
                NodePath path = clip.TrackGetPath(t);
                if (path.GetSubNameCount() != 1 || clip.TrackGetKeyCount(t) == 0 || rig.FindBone(path.GetSubName(0)) is not (>= 0 and var bone)) continue;
                if (clip.TrackGetType(t) == Animation.TrackType.Rotation3D)
                    pose[bone].Basis = new Basis(clip.RotationTrackInterpolate(t, 0)).Scaled(Vector3.One * pose[bone].Basis.Scale.X);
                else if (clip.TrackGetType(t) == Animation.TrackType.Position3D)
                    pose[bone].Origin = clip.PositionTrackInterpolate(t, 0);
            }
            foreach (string hand in new[] { EqWeaponModels.MainHandBone, EqWeaponModels.OffHandBone, EqWeaponModels.ShieldBone })
            {
                int bone = rig.FindBone(hand);
                if (bone < 0) continue;
                Transform3D at = Transform3D.Identity;
                for (; bone >= 0; bone = rig.GetBoneParent(bone)) at = pose[bone] * at;
                for (Node? node = rig; node != null; node = node == scene ? null : node.GetParent())
                    if (node is Node3D part) at = part.Transform * at;
                reach = MathF.Max(reach, MathF.Abs(at.Origin.Z));
            }
        }
        return reach;
    }

    private static string? PickIdleClip(AnimationPlayer player)
    {
        string[] names = player.GetAnimationList();
        if (names.Length == 0) return null;
        foreach (string preferred in new[] { "p01", "o01", "p08", "o02", "p02" })
            foreach (string name in names)
                if (name.Equals(preferred, StringComparison.OrdinalIgnoreCase) ||
                    name.StartsWith(preferred + "_", StringComparison.OrdinalIgnoreCase))
                    return name;
        foreach (string hint in new[] { "idle", "stand", "wait" })
            foreach (string name in names)
                if (name.Contains(hint, StringComparison.OrdinalIgnoreCase)) return name;
        return names[0];
    }

    private void BuildMannequin(CharacterState character)
    {
        float h = _heightMeters;
        float s = h / 1.8f;
        var root = new Node3D { Name = "DollMannequin" };
        _pivot.AddChild(root);

        Color skin = SkinTone(character);
        Color cloth = new(0.42f, 0.38f, 0.32f);

        // Torso / chest.
        AddPart(root, "Chest", EquipSlot.Chest, "cloth", new CapsuleMesh { Radius = 0.22f * s, Height = 0.72f * s }, new Vector3(0f, 1.15f * s, 0f), cloth);
        // Hips / waist.
        AddPart(root, "Waist", EquipSlot.Waist, "leather", new BoxMesh { Size = new Vector3(0.42f * s, 0.18f * s, 0.26f * s) }, new Vector3(0f, 0.84f * s, 0f), cloth);
        // Legs.
        AddPart(root, "LegL", EquipSlot.Legs, "cloth", new CapsuleMesh { Radius = 0.095f * s, Height = 0.82f * s }, new Vector3(-0.115f * s, 0.45f * s, 0f), cloth);
        AddPart(root, "LegR", EquipSlot.Legs, "cloth", new CapsuleMesh { Radius = 0.095f * s, Height = 0.82f * s }, new Vector3(0.115f * s, 0.45f * s, 0f), cloth);
        // Feet.
        AddPart(root, "FootL", EquipSlot.Feet, "leather", new BoxMesh { Size = new Vector3(0.16f * s, 0.11f * s, 0.30f * s) }, new Vector3(-0.115f * s, 0.055f * s, 0.06f * s), cloth);
        AddPart(root, "FootR", EquipSlot.Feet, "leather", new BoxMesh { Size = new Vector3(0.16f * s, 0.11f * s, 0.30f * s) }, new Vector3(0.115f * s, 0.055f * s, 0.06f * s), cloth);
        // Arms and hands.
        AddArm(root, s, -1f, skin, cloth);
        AddArm(root, s, 1f, skin, cloth);
        // Neck and head.
        AddPart(root, "Neck", EquipSlot.Neck, "skin", new CylinderMesh { TopRadius = 0.07f * s, BottomRadius = 0.085f * s, Height = 0.13f * s }, new Vector3(0f, 1.55f * s, 0f), skin);
        AddPart(root, "Head", EquipSlot.Head, "skin", new SphereMesh { Radius = 0.145f * s, Height = 0.29f * s }, new Vector3(0f, 1.72f * s, 0.01f * s), skin);
        // Hair cap gives the silhouette a gender/face variation without external art.
        Color hair = character.Gender == GenderId.Female ? new Color(0.32f, 0.20f, 0.12f) : new Color(0.22f, 0.15f, 0.10f);
        var hairMesh = new MeshInstance3D
        {
            Name = "Hair",
            Mesh = new SphereMesh { Radius = 0.155f * s, Height = 0.21f * s },
            Position = new Vector3(0f, 1.79f * s, -0.035f * s),
            Scale = new Vector3(1f, 0.75f, 1f),
            MaterialOverride = new StandardMaterial3D { AlbedoColor = hair, Roughness = 0.85f },
        };
        root.AddChild(hairMesh);
        // Simple face marking changes with FaceIndex so the choice is visible on the fallback doll.
        var eyes = new MeshInstance3D
        {
            Name = "Eyes",
            Mesh = new BoxMesh { Size = new Vector3(0.075f * s, 0.018f * s, 0.012f * s) },
            Position = new Vector3(0f, 1.745f * s, 0.142f * s),
            MaterialOverride = new StandardMaterial3D { AlbedoColor = new Color(0.06f, 0.07f, 0.09f), Roughness = 0.4f },
        };
        root.AddChild(eyes);
        if (character.FaceIndex % 2 == 1)
        {
            var beard = new MeshInstance3D
            {
                Name = "FaceMark",
                Mesh = new BoxMesh { Size = new Vector3(0.13f * s, 0.055f * s, 0.035f * s) },
                Position = new Vector3(0f, 1.655f * s, 0.125f * s),
                MaterialOverride = new StandardMaterial3D { AlbedoColor = hair, Roughness = 0.9f },
            };
            root.AddChild(beard);
        }
    }

    private void AddArm(Node3D root, float s, float side, Color skin, Color cloth)
    {
        var shoulder = new MeshInstance3D
        {
            Name = side < 0 ? "ArmL" : "ArmR",
            Mesh = new CapsuleMesh { Radius = 0.075f * s, Height = 0.62f * s },
            Position = new Vector3(side * 0.31f * s, 1.16f * s, 0f),
            Rotation = new Vector3(0f, 0f, side * -0.14f),
            MaterialOverride = NewArmorMaterial(side < 0 ? EquipSlot.Arms : EquipSlot.Arms, skin, cloth, "cloth"),
        };
        root.AddChild(shoulder);
        _parts.Add(new MannequinPart { Material = (StandardMaterial3D)shoulder.MaterialOverride, Slot = EquipSlot.Arms, FallbackMaterial = "cloth" });
        var hand = new MeshInstance3D
        {
            Name = side < 0 ? "HandL" : "HandR",
            Mesh = new SphereMesh { Radius = 0.07f * s, Height = 0.14f * s },
            Position = new Vector3(side * 0.36f * s, 0.84f * s, 0.02f * s),
            MaterialOverride = NewArmorMaterial(EquipSlot.Hands, skin, cloth, "skin"),
        };
        root.AddChild(hand);
        _parts.Add(new MannequinPart { Material = (StandardMaterial3D)hand.MaterialOverride, Slot = EquipSlot.Hands, FallbackMaterial = "skin" });
    }

    private void AddPart(Node3D root, string name, EquipSlot slot, string fallbackMaterial, PrimitiveMesh mesh, Vector3 position, Color fallbackColor)
    {
        var material = NewArmorMaterial(slot, fallbackColor, fallbackColor, fallbackMaterial);
        var mi = new MeshInstance3D
        {
            Name = name,
            Mesh = mesh,
            Position = position,
            MaterialOverride = material,
        };
        root.AddChild(mi);
        _parts.Add(new MannequinPart { Material = material, Slot = slot, FallbackMaterial = fallbackMaterial });
    }

    private static StandardMaterial3D NewArmorMaterial(EquipSlot slot, Color primary, Color secondary, string fallbackMaterial)
    {
        _ = slot;
        return new StandardMaterial3D
        {
            AlbedoColor = primary,
            Roughness = 0.78f,
            Metallic = 0.05f,
        };
    }

    private static Color SkinTone(CharacterState character)
    {
        int tone = Math.Abs((int)character.Race * 7 + (int)character.Gender * 3 + character.FaceIndex) % 4;
        return tone switch
        {
            0 => new Color(0.74f, 0.58f, 0.45f),
            1 => new Color(0.62f, 0.46f, 0.34f),
            2 => new Color(0.82f, 0.68f, 0.55f),
            _ => new Color(0.52f, 0.40f, 0.31f),
        };
    }

    /// <summary>Re-applies armor textures and weapon visuals after equipment or level changes.</summary>
    public void UpdateAppearance()
    {
        CharacterState? character = _character;
        if (character == null) return;

        EquippedLook look = EquipmentVisualResolver.BuildLook(character.EquippedItemIds);
        var signatureBuilder = new StringBuilder();
        foreach (KeyValuePair<EquipSlot, string> pair in character.EquippedItemIds.OrderBy(p => p.Key))
            signatureBuilder.Append(pair.Key).Append('=').Append(pair.Value).Append(';');
        signatureBuilder.Append(look.BaseMaterial).Append('|').Append(look.BaseTexture).Append('|').Append(look.BaseTint).Append('|').Append(look.WeaponModelKey);
        if (character.HidesHelmet) signatureBuilder.Append("|bareheaded");
        string appearanceSignature = signatureBuilder.ToString();
        if (appearanceSignature == _appearanceSignature) return;
        _appearanceSignature = appearanceSignature;
        Color chestTint = ParseColor(look.BaseTint, new Color(0.72f, 0.66f, 0.58f));
        TintedSurfaceCount = 0;

        if (_raceHolder != null) _armor.Apply(_raceHolder, character);
        TintedSurfaceCount = _armor.Count;

        if (_raceHolder == null)
        {
            foreach (MannequinPart part in _parts)
            {
                if (part.Slot == null) continue;
                EquipSlot slot = part.Slot.Value;
                ItemDef? item = character.ShownItem(slot);
                if (item == null)
                {
                    part.Material.AlbedoColor = part.FallbackMaterial == "skin" ? SkinTone(character) : new Color(0.42f, 0.38f, 0.32f);
                    part.Material.Metallic = 0f;
                    part.Material.Roughness = 0.82f;
                    continue;
                }
                ArmorVisualDef visual = EquipmentVisualResolver.ResolveArmorVisual(slot, item);
                part.Material.AlbedoColor = ParseColor(visual.TintHex, chestTint);
                part.Material.Metallic = visual.Material is "plate" or "chain" or "bronze" ? 0.55f : 0.05f;
                part.Material.Roughness = visual.Material is "plate" or "chain" or "bronze" ? 0.45f : 0.82f;
            }
        }

        if (!_portraitMode) RebuildWeapon(character, look);
        if (_portraitMode || _raceHolder == null) return;
        _offHand.Apply(_raceHolder, character, _assetsRoot);
        _fists.Apply(_raceHolder, character.GetEquippedItem);
    }

    private void RebuildWeapon(CharacterState character, EquippedLook look)
    {
        if (_weaponNode != null)
        {
            Node? oldParent = _weaponNode.GetParent();
            if (oldParent != null)
            {
                Node? attach = oldParent.Name.ToString().StartsWith("Attach_", StringComparison.Ordinal) ? oldParent : _weaponNode;
                attach.GetParent()?.RemoveChild(attach);
                attach.QueueFree();
            }
            _weaponNode = null;
        }
        ItemDef? weapon = character.GetEquippedItem(EquipSlot.MainHand);
        // Horns, orbs and wands are held too, though they do no damage.
        if (weapon?.WeaponVisual == null) return;

        WeaponVisualDef visual = look.Weapon ?? EquipmentVisualResolver.ResolveWeaponVisual(weapon);
        if (_raceHolder != null)
        {
            BuildRaceWeapon(weapon, visual);
            return;
        }
        Color tint = ParseColor(visual.TintHex, new Color(0.75f, 0.77f, 0.80f));
        float length = Mathf.Clamp(visual.LengthMeters > 0.05f ? visual.LengthMeters : 0.9f, 0.2f, 2.6f);
        string style = (visual.Style ?? "").ToLowerInvariant();
        string key = (visual.ModelKey ?? "").ToLowerInvariant();
        string shape = style.Length > 0 ? style : key;

        var node = new Node3D
        {
            Name = "EquippedWeapon",
            Position = new Vector3(-0.34f * _heightMeters / 1.8f, 0.46f * _heightMeters, 0.12f * _heightMeters),
            Rotation = new Vector3(-0.18f, 0f, 0.22f),
        };
        _pivot.AddChild(node);
        _weaponNode = node;

        var metal = new StandardMaterial3D { AlbedoColor = tint, Metallic = 0.72f, Roughness = 0.34f };
        var wood = new StandardMaterial3D { AlbedoColor = new Color(0.32f, 0.21f, 0.12f), Metallic = 0f, Roughness = 0.8f };

        bool staff = shape.Contains("staff") || shape.Contains("pole") || shape.Contains("spear");
        bool mace = shape.Contains("mace") || shape.Contains("hammer") || shape.Contains("club");
        bool bow = shape.Contains("bow") || visual.IsRanged;
        bool axe = shape.Contains("axe");
        bool dagger = shape.Contains("dagger");
        bool fist = shape.Contains("fist") || shape.Contains("unarmed") || shape.Contains("wrap");

        if (fist)
        {
            node.Position = new Vector3(-0.36f * _heightMeters / 1.8f, 0.84f * _heightMeters / 1.8f, 0.04f);
            node.Rotation = Vector3.Zero;
            AddWeaponBox(node, new Vector3(0.13f, 0.13f, 0.13f), new Vector3(0f, 0.02f, 0f), tint, 0.35f);
            return;
        }
        if (bow)
        {
            node.Position = new Vector3(-0.28f * _heightMeters / 1.8f, 0.55f * _heightMeters, 0.10f);
            node.Rotation = new Vector3(0f, 0f, -0.12f);
            AddWeaponBox(node, new Vector3(0.035f, length, 0.035f), new Vector3(0f, 0f, 0.06f), new Color(0.45f, 0.30f, 0.16f), 0.0f);
            AddWeaponBox(node, new Vector3(0.012f, length * 0.95f, 0.012f), new Vector3(0f, 0f, -0.12f), new Color(0.85f, 0.83f, 0.76f), 0.0f, wood);
            return;
        }
        if (staff)
        {
            AddWeaponBox(node, new Vector3(0.045f, length, 0.045f), new Vector3(0f, length * 0.35f, 0f), tint, 0.15f, wood);
            AddWeaponBox(node, new Vector3(0.11f, 0.16f, 0.11f), new Vector3(0f, length * 0.86f, 0f), tint, 0.7f);
            return;
        }
        if (mace)
        {
            float shaft = Mathf.Max(0.35f, length * 0.72f);
            AddWeaponBox(node, new Vector3(0.04f, shaft, 0.04f), new Vector3(0f, shaft * 0.42f, 0f), tint, 0.45f, wood);
            AddWeaponBox(node, new Vector3(0.16f, 0.17f, 0.16f), new Vector3(0f, shaft * 0.92f, 0f), tint, 0.75f);
            return;
        }
        float blade = Mathf.Max(0.22f, length - 0.18f);
        if (dagger) blade = Mathf.Max(0.2f, Mathf.Min(blade, 0.42f));
        AddWeaponBox(node, new Vector3(0.045f, 0.16f, 0.045f), new Vector3(0f, 0.02f, 0f), new Color(0.28f, 0.18f, 0.10f), 0f, wood);
        AddWeaponBox(node, new Vector3(dagger ? 0.035f : 0.055f, blade, dagger ? 0.014f : 0.022f), new Vector3(0f, 0.10f + blade * 0.5f, 0f), tint, 0.78f);
        if (!dagger)
            AddWeaponBox(node, new Vector3(axe ? 0.26f : 0.20f, 0.035f, 0.045f), new Vector3(0f, 0.10f, 0f), tint, 0.65f);
        if (axe)
        {
            AddWeaponBox(node, new Vector3(0.16f, blade * 0.55f, 0.03f), new Vector3(0.11f, 0.32f + blade * 0.28f, 0f), tint, 0.75f);
            AddWeaponBox(node, new Vector3(0.16f, blade * 0.55f, 0.03f), new Vector3(-0.11f, 0.32f + blade * 0.28f, 0f), tint, 0.75f);
        }
    }

    /// <summary>Attaches the real EQ weapon model to the race doll's hand bone, or a meter-sized fallback near the hand.</summary>
    private void BuildRaceWeapon(ItemDef weapon, WeaponVisualDef visual)
    {
        if (_raceHolder == null) return;
        string assets = _assetsRoot ?? "";
        if (string.IsNullOrWhiteSpace(assets))
        {
            try { assets = EqAssetsIndex.ResolveAssetsRoot(null); } catch { assets = ""; }
        }
        Node3D? eqWeapon = EqWeaponModels.TryLoad(assets, visual, msg => GD.Print("EverQuest character sheet weapon: " + msg),
            out string resolvedCode, out string missingCode, out string error);
        if (eqWeapon != null)
        {
            BoneAttachment3D? attach = EqWeaponModels.AttachToBone(_raceHolder, eqWeapon, EqWeaponModels.MainHandBone);
            if (attach != null)
            {
                _weaponNode = eqWeapon;
                return;
            }
            _raceHolder.AddChild(eqWeapon);
            _weaponNode = eqWeapon;
            return;
        }
        GD.Print($"EverQuest character sheet weapon: {weapon.Name} uses procedural fallback ({error}; wanted {missingCode}).");

        // Fallback: meter-sized sword attached near the right hand of the EQ model (model faces +X).
        var node = new Node3D
        {
            Name = "EquippedWeapon",
            Scale = Vector3.One / MathF.Max(0.0001f, _raceScale),
            Position = new Vector3(
                _raceBounds.Position.X + _raceBounds.Size.X * 0.62f,
                _raceBounds.Position.Y + _raceBounds.Size.Y * 0.46f,
                _raceBounds.Position.Z + _raceBounds.Size.Z * 0.5f + _raceBounds.Size.Z * 0.22f),
            Rotation = new Vector3(0f, 0f, -0.25f),
        };
        if (EqWeaponModels.AttachToBone(_raceHolder, node, EqWeaponModels.MainHandBone) != null)
            node.Position = Vector3.Zero;
        else
            _raceHolder.AddChild(node);
        _weaponNode = node;
        Color tint = ParseColor(visual.TintHex, new Color(0.75f, 0.77f, 0.80f));
        var metal = new StandardMaterial3D { AlbedoColor = tint, Metallic = 0.7f, Roughness = 0.35f };
        var wood = new StandardMaterial3D { AlbedoColor = new Color(0.32f, 0.21f, 0.12f), Roughness = 0.8f };
        float length = Mathf.Clamp(visual.LengthMeters > 0.1f ? visual.LengthMeters : 0.8f, 0.3f, 2.2f);
        bool twoHand = visual.IsTwoHanded || length > 1.25f;
        float blade = Mathf.Clamp(length - 0.18f, 0.25f, 1.6f);
        string style = (visual.Style ?? "").ToLowerInvariant();
        if (style is "staff" or "polearm" or "spear")
        {
            AddWeaponBox(node, new Vector3(0.04f, length, 0.04f), new Vector3(0f, length * 0.4f - 0.25f, 0f), new Color(0.32f, 0.21f, 0.12f), 0.05f, wood);
            AddWeaponBox(node, new Vector3(0.08f, 0.16f, 0.08f), new Vector3(0f, length * 0.9f - 0.25f, 0f), tint, 0.7f, metal);
            return;
        }
        if (style is "mace" or "hammer" or "club" or "blunt")
        {
            AddWeaponBox(node, new Vector3(0.038f, length * 0.7f, 0.038f), new Vector3(0f, length * 0.15f, 0f), new Color(0.32f, 0.21f, 0.12f), 0.05f, wood);
            AddWeaponBox(node, new Vector3(0.16f, 0.16f, 0.16f), new Vector3(0f, length * 0.56f, 0f), tint, 0.72f, metal);
            return;
        }
        if (style == "bow")
        {
            AddWeaponBox(node, new Vector3(0.035f, length, 0.035f), new Vector3(0f, 0f, 0f), new Color(0.45f, 0.30f, 0.16f), 0.05f, wood);
            AddWeaponBox(node, new Vector3(0.012f, length * 0.95f, 0.012f), new Vector3(0f, 0f, -0.06f), new Color(0.85f, 0.83f, 0.76f), 0.1f, metal);
            return;
        }
        AddWeaponBox(node, new Vector3(0.036f, 0.20f, 0.036f), new Vector3(0f, -0.02f, 0f), new Color(0.28f, 0.18f, 0.10f), 0.05f, wood);
        AddWeaponBox(node, new Vector3(twoHand ? 0.28f : 0.20f, 0.04f, 0.05f), new Vector3(0f, 0.10f, 0f), tint, 0.65f, metal);
        AddWeaponBox(node, new Vector3(0.06f, blade, 0.02f), new Vector3(0f, 0.12f + blade * 0.5f, 0f), tint, 0.78f, metal);
    }

    private static void AddWeaponBox(Node3D parent, Vector3 size, Vector3 position, Color color, float metallic, Material? material = null)
    {
        var mesh = new MeshInstance3D
        {
            Mesh = new BoxMesh { Size = size },
            Position = position,
            MaterialOverride = material ?? new StandardMaterial3D { AlbedoColor = color, Metallic = metallic, Roughness = 0.36f },
        };
        parent.AddChild(mesh);
    }

    private float _zoom=1;
    public void AdjustZoom(float factor)
    {
        _zoom=factor==0 ? 1 : Math.Clamp(_zoom*factor,.8f,4.4f);
        FrameCamera(_heightMeters);
    }
    private void FrameCamera(float height)
    {
        Vector3 target = new(0f, height * Mathf.Clamp(1.05f-.55f/_zoom,.5f,.916f), 0f);
        // A dwarf's hands reach past the sides of the window, and his shield with them. The camera steps back until they fit.
        float wide = _portraitMode ? 1f : MathF.Max(1f, (_reach + height * .1f) / (height * .355f));
        Vector3 pos = new(0f, target.Y, height * 2.18f * wide / _zoom);
        _camera.LookAtFromPosition(pos, target, Vector3.Up);
    }

    public override void _Process(double delta)
    {
        if (!IsVisibleInTree() || _dragging || !_autoRotate) return;
        _pivot.RotateY(AutoRotateSpeed * (float)delta);
    }

    public override void _GuiInput(InputEvent @event)
    {
        if (@event is InputEventMouseButton {Pressed:true} wheel && wheel.ButtonIndex is MouseButton.WheelUp or MouseButton.WheelDown)
        {
            AdjustZoom(wheel.ButtonIndex==MouseButton.WheelUp?1.2f:1/1.2f);
            AcceptEvent();
            return;
        }
        if (@event is InputEventMouseButton button && button.ButtonIndex == MouseButton.Left)
        {
            _dragging = button.Pressed;
            AcceptEvent();
            return;
        }
        if (@event is InputEventMouseMotion motion && _dragging)
        {
            _pivot.RotateY(motion.Relative.X * 0.012f);
            AcceptEvent();
        }
    }

    private static Aabb? MeasureBounds(Node root)
    {
        Aabb? total = null;
        void Walk(Node node, Transform3D parent)
        {
            Transform3D world = node is Node3D n3 ? parent * n3.Transform : parent;
            if (node is MeshInstance3D mi && mi.Mesh != null)
            {
                Aabb box = world * mi.Mesh.GetAabb();
                total = total.HasValue ? total.Value.Merge(box) : box;
            }
            foreach (Node child in node.GetChildren()) Walk(child, world);
        }
        Walk(root, Transform3D.Identity);
        return total;
    }

    private static List<T> FindAll<T>(Node root) where T : Node
    {
        var result = new List<T>();
        void Walk(Node node)
        {
            if (node is T typed) result.Add(typed);
            foreach (Node child in node.GetChildren()) Walk(child);
        }
        Walk(root);
        return result;
    }

    public static Color ParseColor(string? hex, Color fallback)
    {
        if (string.IsNullOrWhiteSpace(hex)) return fallback;
        string value = hex.Trim();
        if (!value.StartsWith('#')) value = "#" + value;
        try
        {
            return Color.FromHtml(value);
        }
        catch
        {
            return fallback;
        }
    }

    public static string FormatHex(Color color) => color.ToHtml(false).ToUpperInvariant();
}
