using System.Text.Json;
using CampCheck.Game.Characters;
using CampCheck.Shared;
using Godot;

namespace CampCheck.UI;

/// <summary>
/// Rotating 3D character preview for the creation screen (left side) and reusable doll.
/// Loads the local race glTF when the EQ asset manifest is available; otherwise draws a
/// stylized mannequin built from Godot primitives. Never requires external files to work.
/// </summary>
public partial class MenuCharacterDollView : SubViewportContainer
{
    private string? _assetsRoot;
    private SubViewport _viewport = null!;
    private Camera3D _camera = null!;
    private Node3D _pivot = null!;
    private Node3D? _modelRoot;
    private bool _dragging;
    private double _resumeAutoRotateAt;
    private string _key = "";

    public bool ModelLoadedFromAssets { get; private set; }
    public string CurrentModelPath { get; private set; } = "";
    public string LastError { get; private set; } = "";
    public bool HasModel => _modelRoot != null;

    public MenuCharacterDollView()
    {
        Name = "MenuCharacterDollView";
        Stretch = true;
        CustomMinimumSize = new Vector2(520, 520);
        SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        SizeFlagsVertical = Control.SizeFlags.ExpandFill;
        MouseFilter = Control.MouseFilterEnum.Stop;
        ClipContents = true;
    }

    public void Initialize(string? assetsRoot)
    {
        _assetsRoot = assetsRoot;
        _viewport = new SubViewport
        {
            Name = "DollViewport",
            OwnWorld3D = true,
            TransparentBg = false,
            Size = new Vector2I(900, 900),
            RenderTargetUpdateMode = SubViewport.UpdateMode.Always,
        };
        AddChild(_viewport);

        var environment = new Godot.Environment
        {
            BackgroundMode = Godot.Environment.BGMode.Color,
            BackgroundColor = new Color(0.035f, 0.046f, 0.068f, 1f),
            BackgroundEnergyMultiplier = 1.0f,
            AmbientLightSource = Godot.Environment.AmbientSource.Color,
            AmbientLightColor = new Color(0.55f, 0.62f, 0.78f, 1f),
            AmbientLightEnergy = 0.62f,
            TonemapMode = Godot.Environment.ToneMapper.Filmic,
            TonemapExposure = 1.05f,
        };
        _viewport.AddChild(new WorldEnvironment { Environment = environment });

        var key = new DirectionalLight3D
        {
            RotationDegrees = new Vector3(-26f, 36f, 0f),
            LightColor = new Color(1f, 0.93f, 0.82f, 1f),
            LightEnergy = 1.45f,
            ShadowEnabled = false,
        };
        _viewport.AddChild(key);

        var fill = new OmniLight3D
        {
            Position = new Vector3(1.9f, 2.2f, 2.6f),
            LightColor = new Color(0.55f, 0.68f, 0.95f, 1f),
            LightEnergy = 1.0f,
            OmniRange = 9f,
        };
        _viewport.AddChild(fill);

        var rim = new OmniLight3D
        {
            Position = new Vector3(-2.2f, 1.8f, -2.0f),
            LightColor = new Color(1.0f, 0.72f, 0.40f, 1f),
            LightEnergy = 1.1f,
            OmniRange = 8f,
        };
        _viewport.AddChild(rim);

        _camera = new Camera3D
        {
            Name = "DollCamera",
            Fov = 34f,
            Near = 0.04f,
            Far = 80f,
            Current = true,
        };
        _viewport.AddChild(_camera);

        _pivot = new Node3D { Name = "DollPivot", Rotation = new Vector3(0f, 0.35f, 0f) };
        _viewport.AddChild(_pivot);

        GuiInput += OnDollGuiInput;
        SetProcess(true);
    }

    private void OnDollGuiInput(InputEvent @event)
    {
        if (@event is InputEventMouseButton mb && mb.ButtonIndex == MouseButton.Left)
        {
            _dragging = mb.Pressed;
            if (mb.Pressed) _resumeAutoRotateAt = double.MaxValue;
            else _resumeAutoRotateAt = Time.GetTicksMsec() / 1000.0 + 3.0;
        }
        else if (@event is InputEventMouseMotion mm && _dragging && _pivot != null)
        {
            _pivot.RotateY(mm.Relative.X * 0.011f);
        }
    }

    public override void _Process(double delta)
    {
        if (_pivot == null || !Visible) return;
        if (_dragging) return;
        double now = Time.GetTicksMsec() / 1000.0;
        if (now < _resumeAutoRotateAt) return;
        _pivot.RotateY((float)delta * 0.22f);
    }

    /// <summary>Rebuilds the doll only when race, class, gender or face changed.</summary>
    public void ShowCharacter(RaceId race, ClassId cls, GenderId gender, int faceIndex)
    {
        if (_pivot == null) Initialize(_assetsRoot);
        if (_pivot == null) return;
        string key = $"{race}|{cls}|{gender}|{faceIndex}";
        if (key == _key && _modelRoot != null) return;
        _key = key;

        foreach (Node child in _pivot.GetChildren())
        {
            _pivot.RemoveChild(child);
            child.Free();
        }

        float height = ClassicHeights.GetHeightMeters(race);
        AddPedestal();

        ModelLoadedFromAssets = false;
        CurrentModelPath = "";
        LastError = "";
        _modelRoot = null;
        if (!TryAddGltfModel(race, cls, gender, faceIndex, height))
        {
            _modelRoot = BuildMannequin(race, cls, gender, faceIndex, height);
            _pivot.AddChild(_modelRoot);
        }

        FrameCamera(height);
        _pivot.Rotation = new Vector3(0f, 0.35f, 0f);
    }

    private void FrameCamera(float height)
    {
        float targetY = height * 0.50f;
        float distance = 0.55f + height * 0.86f;
        _camera.Position = new Vector3(0f, targetY + height * 0.08f, distance);
        _camera.LookAtFromPosition(_camera.Position, new Vector3(0f, targetY, 0f), Vector3.Up);
    }

    private void AddPedestal()
    {
        var mesh = new CylinderMesh { TopRadius = 0.56f, BottomRadius = 0.64f, Height = 0.08f, RadialSegments = 36 };
        AddPart(_pivot, mesh, new Color(0.12f, 0.13f, 0.16f, 1f), new Vector3(0f, -0.04f, 0f), Vector3.Zero, 0.2f, 0.75f);
        var ring = new TorusMesh { InnerRadius = 0.55f, OuterRadius = 0.60f, Rings = 40, RingSegments = 8 };
        AddPart(_pivot, ring, new Color(0.58f, 0.46f, 0.24f, 1f), new Vector3(0f, 0.01f, 0f), Vector3.Zero, 0.7f, 0.35f);
    }

    // ------------------------------------------------------------------ local EQ model loading

    private bool TryAddGltfModel(RaceId race, ClassId cls, GenderId gender, int faceIndex, float targetHeight)
    {
        try
        {
            string path = ResolveModelPath(race, gender, faceIndex);
            if (path.Length == 0 || !File.Exists(path))
            {
                LastError = "No local race model found; using mannequin.";
                return false;
            }
            var doc = new GltfDocument();
            var state = new GltfState();
            Error err = doc.AppendFromFile(path, state);
            if (err != Error.Ok)
            {
                LastError = $"glTF import failed ({err}).";
                doc.Dispose();
                state.Dispose();
                return false;
            }
            Node? scene = doc.GenerateScene(state);
            doc.Dispose();
            state.Dispose();
            if (scene == null)
            {
                LastError = "glTF import produced no scene.";
                return false;
            }
            if (scene is not Node3D sceneRoot)
            {
                scene.Free();
                LastError = "glTF root is not a Node3D.";
                return false;
            }

            MeasureBounds(sceneRoot, out Aabb bounds, out bool hasMesh);
            float restHeight = bounds.Size.Y;
            if (!hasMesh || !float.IsFinite(restHeight) || restHeight < 0.01f || restHeight > 5000f)
            {
                sceneRoot.Free();
                LastError = $"Model bounds invalid (height {restHeight:0.###}); using mannequin.";
                return false;
            }

            float scale = targetHeight / restHeight;
            var wrapper = new Node3D { Name = "CharacterModel" };
            wrapper.Scale = Vector3.One * scale;
            float centerX = bounds.Position.X + bounds.Size.X * 0.5f;
            float centerZ = bounds.Position.Z + bounds.Size.Z * 0.5f;
            wrapper.Position = new Vector3(-centerX * scale, -bounds.Position.Y * scale, -centerZ * scale);
            wrapper.AddChild(sceneRoot);
            _pivot.AddChild(wrapper);
            _modelRoot = wrapper;
            ModelLoadedFromAssets = true;
            CurrentModelPath = path;
            PlayIdle(sceneRoot);
            return true;
        }
        catch (Exception ex)
        {
            LastError = "Model load failed: " + ex.Message;
            return false;
        }
    }

    private string ResolveModelPath(RaceId race, GenderId gender, int faceIndex)
    {
        RaceDef def = ClassicCharacterData.GetRace(race);
        string assets = _assetsRoot ?? "";
        if (string.IsNullOrWhiteSpace(assets))
        {
            try { assets = EqAssetsIndex.ResolveAssetsRoot(null); } catch { assets = ""; }
        }
        if (assets.Length == 0 || !Directory.Exists(assets)) return "";

        var paths = new List<string>();
        string manifestPath = Path.Combine(assets, "manifest.json");
        if (File.Exists(manifestPath))
        {
            try
            {
                using var doc = JsonDocument.Parse(File.ReadAllText(manifestPath));
                if (doc.RootElement.ValueKind == JsonValueKind.Object && doc.RootElement.TryGetProperty("races", out JsonElement races) && races.ValueKind == JsonValueKind.Object)
                {
                    string[] keys = RaceKeys(def);
                    JsonElement? entry = null;
                    foreach (JsonProperty prop in races.EnumerateObject())
                    {
                        string clean = EqAssetsIndex.CleanKey(prop.Name);
                        if (keys.Any(k => string.Equals(k, clean, StringComparison.OrdinalIgnoreCase)))
                        {
                            entry = prop.Value;
                            break;
                        }
                    }
                    if (entry.HasValue && entry.Value.ValueKind == JsonValueKind.Object && entry.Value.TryGetProperty("models", out JsonElement models) && models.ValueKind == JsonValueKind.Array)
                    {
                        foreach (JsonElement model in models.EnumerateArray())
                        {
                            string? file = null;
                            if (model.ValueKind == JsonValueKind.Object && model.TryGetProperty("file", out JsonElement f) && f.ValueKind == JsonValueKind.String)
                                file = f.GetString();
                            else if (model.ValueKind == JsonValueKind.String)
                                file = model.GetString();
                            if (string.IsNullOrWhiteSpace(file)) continue;
                            string full = Path.IsPathRooted(file) ? file : Path.Combine(assets, file.Replace('/', Path.DirectorySeparatorChar));
                            paths.Add(Path.GetFullPath(full));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LastError = "Manifest read failed: " + ex.Message;
            }
        }

        if (paths.Count == 0)
        {
            try
            {
                EqAssetsIndex assetIndex = EqAssetsIndex.Load(assets);
                foreach (string key in RaceKeys(def))
                {
                    if (assetIndex.Races.TryGetValue(key, out EqMobRef? raceRef) && !string.IsNullOrWhiteSpace(raceRef.FileFull))
                    {
                        paths.Add(raceRef.FileFull);
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                if (LastError.Length == 0) LastError = "Asset index unavailable: " + ex.Message;
            }
        }

        paths = paths.Where(File.Exists).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        if (paths.Count == 0) return "";
        if (paths.Count == 1) return paths[0];

        int genderIndex = gender == GenderId.Female ? 1 : 0;
        int faces = Math.Max(1, def.FaceCount);
        int face = ((faceIndex % faces) + faces) % faces;
        int perGender = paths.Count % 2 == 0 ? paths.Count / 2 : paths.Count;
        int index = genderIndex * perGender + (face % perGender);
        if (index < 0 || index >= paths.Count) index = 0;
        return paths[index];
    }

    private static string[] RaceKeys(RaceDef def)
    {
        var keys = new List<string>
        {
            EqAssetsIndex.CleanKey(def.EqModelCode),
            EqAssetsIndex.CleanKey(def.Id.ToString()),
            EqAssetsIndex.CleanKey(def.Name),
            EqAssetsIndex.CleanKey(def.Name.Replace(" ", "")),
        };
        if (def.Id == RaceId.WoodElf) keys.AddRange(new[] { "elm", "elf", "woodelf", "wood_elf" });
        if (def.Id == RaceId.HighElf) keys.AddRange(new[] { "hie", "highelf", "high_elf" });
        if (def.Id == RaceId.DarkElf) keys.AddRange(new[] { "def", "darkelf", "dark_elf" });
        if (def.Id == RaceId.HalfElf) keys.AddRange(new[] { "hef", "halfelf", "half_elf" });
        if (def.Id == RaceId.Human) keys.AddRange(new[] { "hum", "human" });
        return keys.Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
    }

    private static void PlayIdle(Node root)
    {
        foreach (AnimationPlayer player in FindAll<AnimationPlayer>(root))
        {
            string[] list = player.GetAnimationList();
            if (list.Length == 0) continue;
            string? chosen = list.FirstOrDefault(n => n.Equals("Idle", StringComparison.OrdinalIgnoreCase))
                ?? list.FirstOrDefault(n => n.StartsWith("p01", StringComparison.OrdinalIgnoreCase))
                ?? list.FirstOrDefault(n => n.StartsWith("o01", StringComparison.OrdinalIgnoreCase))
                ?? list.FirstOrDefault(n => n.Contains("idle", StringComparison.OrdinalIgnoreCase) || n.Contains("stand", StringComparison.OrdinalIgnoreCase))
                ?? list[0];
            Animation? anim = player.GetAnimation(chosen);
            if (anim != null) anim.LoopMode = Animation.LoopModeEnum.Linear;
            player.Play(chosen);
            break;
        }
    }

    private static void MeasureBounds(Node node, out Aabb total, out bool hasMesh)
    {
        Aabb? merged = null;
        void Walk(Node n, Transform3D parent)
        {
            Transform3D world = n is Node3D n3 ? parent * n3.Transform : parent;
            if (n is MeshInstance3D mi && mi.Mesh != null)
            {
                Aabb box = world * mi.Mesh.GetAabb();
                merged = merged.HasValue ? merged.Value.Merge(box) : box;
            }
            foreach (Node child in n.GetChildren()) Walk(child, world);
        }
        Walk(node, Transform3D.Identity);
        hasMesh = merged.HasValue;
        total = merged ?? new Aabb();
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

    // ------------------------------------------------------------------ stylized fallback mannequin

    private static Node3D BuildMannequin(RaceId race, ClassId cls, GenderId gender, int faceIndex, float targetHeight)
    {
        float scale = targetHeight / 1.8f;
        var root = new Node3D { Name = "Mannequin", Scale = Vector3.One * scale };

        Color skin = SkinColor(race);
        (Color primary, Color trim, Color cloth, string style) = ClassPalette(cls);
        bool female = gender == GenderId.Female;
        bool robe = style is "robe" or "druid" or "shaman";
        float shoulder = female ? 0.215f : 0.245f;
        Color hair = HairColor(faceIndex);
        Color metal = primary.Lerp(new Color(0.75f, 0.78f, 0.82f), 0.35f);

        // Boots and legs.
        AddPart(root, new BoxMesh { Size = new Vector3(0.16f, 0.12f, 0.27f) }, new Color(0.16f, 0.12f, 0.09f), new Vector3(-0.11f, 0.06f, 0.035f));
        AddPart(root, new BoxMesh { Size = new Vector3(0.16f, 0.12f, 0.27f) }, new Color(0.16f, 0.12f, 0.09f), new Vector3(0.11f, 0.06f, 0.035f));
        if (!robe)
        {
            AddPart(root, new CapsuleMesh { Radius = 0.083f, Height = 0.78f }, cloth, new Vector3(-0.105f, 0.47f, 0f));
            AddPart(root, new CapsuleMesh { Radius = 0.083f, Height = 0.78f }, cloth, new Vector3(0.105f, 0.47f, 0f));
            AddPart(root, new BoxMesh { Size = new Vector3(0.14f, 0.22f, 0.18f) }, metal, new Vector3(-0.105f, 0.32f, 0.01f), Vector3.Zero, 0.35f, 0.55f);
            AddPart(root, new BoxMesh { Size = new Vector3(0.14f, 0.22f, 0.18f) }, metal, new Vector3(0.105f, 0.32f, 0.01f), Vector3.Zero, 0.35f, 0.55f);
        }
        else
        {
            // Long robe skirt with a trim band.
            AddPart(root, new CylinderMesh { TopRadius = 0.19f, BottomRadius = 0.34f, Height = 0.84f, RadialSegments = 20 }, primary, new Vector3(0f, 0.47f, 0f), Vector3.Zero, 0.05f, 0.85f);
            AddPart(root, new CylinderMesh { TopRadius = 0.335f, BottomRadius = 0.345f, Height = 0.06f, RadialSegments = 20 }, trim, new Vector3(0f, 0.08f, 0f), Vector3.Zero, 0.15f, 0.6f);
        }

        // Belt, torso and chest trim.
        AddPart(root, new BoxMesh { Size = new Vector3(0.39f, 0.08f, 0.25f) }, trim, new Vector3(0f, 0.90f, 0f), Vector3.Zero, 0.3f, 0.5f);
        AddPart(root, new CapsuleMesh { Radius = female ? 0.185f : 0.205f, Height = 0.70f }, primary, new Vector3(0f, 1.20f, 0f), Vector3.Zero, style is "plate" ? 0.5f : 0.15f, style is "plate" ? 0.42f : 0.75f);
        AddPart(root, new BoxMesh { Size = new Vector3(female ? 0.28f : 0.32f, 0.30f, 0.05f) }, trim, new Vector3(0f, 1.27f, 0.175f), Vector3.Zero, 0.35f, 0.48f);

        // Shoulders and arms.
        AddPart(root, new SphereMesh { Radius = 0.10f, Height = 0.20f }, metal, new Vector3(-shoulder, 1.44f, 0f), Vector3.Zero, 0.4f, 0.45f);
        AddPart(root, new SphereMesh { Radius = 0.10f, Height = 0.20f }, metal, new Vector3(shoulder, 1.44f, 0f), Vector3.Zero, 0.4f, 0.45f);
        float armX = female ? 0.27f : 0.30f;
        AddPart(root, new CapsuleMesh { Radius = 0.055f, Height = 0.58f }, cloth, new Vector3(-armX, 1.17f, 0f), new Vector3(0f, 0f, -7f));
        AddPart(root, new CapsuleMesh { Radius = 0.055f, Height = 0.58f }, cloth, new Vector3(armX, 1.17f, 0f), new Vector3(0f, 0f, 7f));
        AddPart(root, new SphereMesh { Radius = 0.065f, Height = 0.13f }, skin, new Vector3(-armX - 0.045f, 0.88f, 0.02f));
        AddPart(root, new SphereMesh { Radius = 0.065f, Height = 0.13f }, skin, new Vector3(armX + 0.045f, 0.88f, 0.02f));

        // Neck, head and hair.
        AddPart(root, new CylinderMesh { TopRadius = 0.055f, BottomRadius = 0.065f, Height = 0.10f }, skin, new Vector3(0f, 1.54f, 0f));
        AddPart(root, new SphereMesh { Radius = 0.132f, Height = 0.27f, RadialSegments = 24, Rings = 12 }, skin, new Vector3(0f, 1.67f, 0.005f));
        AddPart(root, new SphereMesh { Radius = 0.143f, Height = 0.17f, IsHemisphere = true }, hair, new Vector3(0f, 1.72f, -0.012f));
        if (female)
            AddPart(root, new CapsuleMesh { Radius = 0.085f, Height = 0.36f }, hair, new Vector3(0f, 1.57f, -0.10f));
        AddPart(root, new BoxMesh { Size = new Vector3(0.22f, 0.035f, 0.05f) }, hair, new Vector3(0f, 1.735f, 0.10f), new Vector3(-12f, 0f, 0f));

        // Simple eyes so the doll reads as a person.
        AddPart(root, new SphereMesh { Radius = 0.018f, Height = 0.036f }, new Color(0.08f, 0.07f, 0.07f), new Vector3(-0.048f, 1.675f, 0.122f));
        AddPart(root, new SphereMesh { Radius = 0.018f, Height = 0.036f }, new Color(0.08f, 0.07f, 0.07f), new Vector3(0.048f, 1.675f, 0.122f));

        // Race features.
        if (race is RaceId.WoodElf or RaceId.HighElf or RaceId.DarkElf or RaceId.HalfElf)
        {
            Color ear = skin.Lerp(new Color(0.85f, 0.70f, 0.58f), 0.2f);
            AddPart(root, new CylinderMesh { TopRadius = 0f, BottomRadius = 0.026f, Height = 0.14f }, ear, new Vector3(-0.16f, 1.69f, -0.01f), new Vector3(0f, 0f, 68f));
            AddPart(root, new CylinderMesh { TopRadius = 0f, BottomRadius = 0.026f, Height = 0.14f }, ear, new Vector3(0.16f, 1.69f, -0.01f), new Vector3(0f, 0f, -68f));
        }
        if (race == RaceId.Dwarf && !female)
            AddPart(root, new BoxMesh { Size = new Vector3(0.20f, 0.16f, 0.09f) }, hair, new Vector3(0f, 1.58f, 0.105f));
        if (race is RaceId.Troll or RaceId.Ogre)
        {
            AddPart(root, new CylinderMesh { TopRadius = 0f, BottomRadius = 0.024f, Height = 0.09f }, new Color(0.92f, 0.88f, 0.76f), new Vector3(-0.06f, 1.605f, 0.125f), new Vector3(-18f, 0f, 0f));
            AddPart(root, new CylinderMesh { TopRadius = 0f, BottomRadius = 0.024f, Height = 0.09f }, new Color(0.92f, 0.88f, 0.76f), new Vector3(0.06f, 1.605f, 0.125f), new Vector3(-18f, 0f, 0f));
        }
        if (race == RaceId.Barbarian && !female)
            AddPart(root, new BoxMesh { Size = new Vector3(0.19f, 0.04f, 0.06f) }, hair, new Vector3(0f, 1.60f, 0.11f));

        // Class silhouette: weapons, shields and instruments.
        switch (style)
        {
            case "plate":
            case "knight":
            case "ranger":
            case "bard":
                AddWeaponSword(root, trim, style == "bard" ? 0.78f : 0.92f);
                if (style is "plate" or "knight")
                    AddPart(root, new CapsuleMesh { Radius = 0.24f, Height = 0.44f }, metal, new Vector3(-armX - 0.10f, 1.12f, 0.08f), new Vector3(0f, 0f, 0f));
                break;
            case "rogue":
                AddWeaponSword(root, trim, 0.45f);
                break;
            case "monk":
                AddPart(root, new BoxMesh { Size = new Vector3(0.11f, 0.07f, 0.11f) }, trim, new Vector3(armX + 0.045f, 0.87f, 0.02f));
                AddPart(root, new BoxMesh { Size = new Vector3(0.11f, 0.07f, 0.11f) }, trim, new Vector3(-armX - 0.045f, 0.87f, 0.02f));
                break;
            case "priest":
                AddWeaponStaff(root, trim, metal, 1.62f);
                break;
            case "caster":
                AddWeaponStaff(root, trim, metal, 1.72f);
                AddPart(root, new SphereMesh { Radius = 0.055f, Height = 0.11f }, trim, new Vector3(armX + 0.07f, 1.60f, 0.03f), Vector3.Zero, 0.4f, 0.35f);
                break;
            default:
                AddWeaponStaff(root, trim, metal, 1.55f);
                break;
        }
        return root;
    }

    private static void AddWeaponSword(Node3D root, Color trim, float bladeLength)
    {
        float x = 0.405f;
        float y = 1.06f;
        AddPart(root, new CylinderMesh { TopRadius = 0.022f, BottomRadius = 0.024f, Height = 0.20f }, new Color(0.22f, 0.15f, 0.09f), new Vector3(x, y, 0.10f), new Vector3(0f, 0f, -14f));
        AddPart(root, new BoxMesh { Size = new Vector3(0.19f, 0.035f, 0.05f) }, trim, new Vector3(x - 0.04f, y + 0.14f, 0.10f), new Vector3(0f, 0f, -14f), 0.5f, 0.4f);
        AddPart(root, new BoxMesh { Size = new Vector3(0.06f, bladeLength, 0.022f) }, new Color(0.76f, 0.79f, 0.83f), new Vector3(x - 0.20f, y + 0.15f + bladeLength * 0.5f, 0.10f), new Vector3(0f, 0f, -14f), 0.75f, 0.28f);
    }

    private static void AddWeaponStaff(Node3D root, Color trim, Color metal, float length)
    {
        float x = 0.43f;
        AddPart(root, new CylinderMesh { TopRadius = 0.022f, BottomRadius = 0.028f, Height = length }, new Color(0.25f, 0.17f, 0.10f), new Vector3(x, 0.10f + length * 0.5f, 0.08f), new Vector3(0f, 0f, -4f));
        AddPart(root, new SphereMesh { Radius = 0.07f, Height = 0.14f }, trim, new Vector3(x + 0.06f, 0.12f + length, 0.08f), Vector3.Zero, 0.45f, 0.4f);
        AddPart(root, new TorusMesh { InnerRadius = 0.035f, OuterRadius = 0.065f, Rings = 16, RingSegments = 6 }, metal, new Vector3(x + 0.01f, 0.12f + length * 0.78f, 0.08f), new Vector3(90f, 0f, 0f), 0.6f, 0.35f);
    }

    private static void AddPart(Node3D parent, Mesh mesh, Color color, Vector3 position, Vector3? rotationDegrees = null, float metallic = 0.05f, float roughness = 0.8f)
    {
        var material = new StandardMaterial3D
        {
            AlbedoColor = color,
            Metallic = metallic,
            Roughness = roughness,
            MetallicSpecular = 0.5f,
        };
        var instance = new MeshInstance3D
        {
            Mesh = mesh,
            MaterialOverride = material,
            Position = position,
            RotationDegrees = rotationDegrees ?? Vector3.Zero,
        };
        parent.AddChild(instance);
    }

    private static Color SkinColor(RaceId race) => race switch
    {
        RaceId.Human => new Color(0.80f, 0.62f, 0.50f),
        RaceId.Barbarian => new Color(0.78f, 0.59f, 0.46f),
        RaceId.Erudite => new Color(0.72f, 0.67f, 0.63f),
        RaceId.WoodElf => new Color(0.82f, 0.68f, 0.55f),
        RaceId.HighElf => new Color(0.88f, 0.79f, 0.69f),
        RaceId.DarkElf => new Color(0.36f, 0.33f, 0.50f),
        RaceId.HalfElf => new Color(0.79f, 0.64f, 0.52f),
        RaceId.Dwarf => new Color(0.79f, 0.60f, 0.48f),
        RaceId.Troll => new Color(0.36f, 0.50f, 0.34f),
        RaceId.Ogre => new Color(0.64f, 0.55f, 0.40f),
        RaceId.Halfling => new Color(0.85f, 0.68f, 0.55f),
        RaceId.Gnome => new Color(0.80f, 0.64f, 0.52f),
        _ => new Color(0.80f, 0.62f, 0.50f),
    };

    private static Color HairColor(int faceIndex)
    {
        Color[] colors =
        {
            new(0.20f, 0.13f, 0.08f), new(0.44f, 0.28f, 0.14f), new(0.66f, 0.52f, 0.28f),
            new(0.12f, 0.11f, 0.11f), new(0.55f, 0.30f, 0.18f), new(0.75f, 0.70f, 0.62f),
            new(0.34f, 0.20f, 0.13f), new(0.52f, 0.44f, 0.36f),
        };
        return colors[((faceIndex % colors.Length) + colors.Length) % colors.Length];
    }

    private static (Color Primary, Color Trim, Color Cloth, string Style) ClassPalette(ClassId cls) => cls switch
    {
        ClassId.Warrior => (new Color(0.42f, 0.45f, 0.52f), new Color(0.62f, 0.24f, 0.20f), new Color(0.22f, 0.20f, 0.19f), "plate"),
        ClassId.Cleric => (new Color(0.82f, 0.78f, 0.66f), new Color(0.78f, 0.62f, 0.28f), new Color(0.36f, 0.33f, 0.28f), "robe"),
        ClassId.Paladin => (new Color(0.58f, 0.60f, 0.70f), new Color(0.86f, 0.72f, 0.34f), new Color(0.27f, 0.28f, 0.36f), "knight"),
        ClassId.Ranger => (new Color(0.27f, 0.42f, 0.25f), new Color(0.58f, 0.46f, 0.26f), new Color(0.20f, 0.24f, 0.16f), "ranger"),
        ClassId.ShadowKnight => (new Color(0.23f, 0.19f, 0.30f), new Color(0.55f, 0.22f, 0.50f), new Color(0.13f, 0.11f, 0.17f), "knight"),
        ClassId.Druid => (new Color(0.30f, 0.44f, 0.22f), new Color(0.64f, 0.52f, 0.28f), new Color(0.22f, 0.28f, 0.18f), "druid"),
        ClassId.Monk => (new Color(0.62f, 0.42f, 0.22f), new Color(0.82f, 0.66f, 0.32f), new Color(0.40f, 0.28f, 0.18f), "monk"),
        ClassId.Bard => (new Color(0.50f, 0.20f, 0.28f), new Color(0.82f, 0.68f, 0.34f), new Color(0.26f, 0.17f, 0.22f), "bard"),
        ClassId.Rogue => (new Color(0.22f, 0.22f, 0.26f), new Color(0.56f, 0.46f, 0.32f), new Color(0.14f, 0.14f, 0.17f), "rogue"),
        ClassId.Shaman => (new Color(0.24f, 0.44f, 0.40f), new Color(0.70f, 0.60f, 0.34f), new Color(0.17f, 0.26f, 0.24f), "shaman"),
        ClassId.Necromancer => (new Color(0.16f, 0.14f, 0.20f), new Color(0.48f, 0.32f, 0.66f), new Color(0.10f, 0.09f, 0.13f), "robe"),
        ClassId.Wizard => (new Color(0.16f, 0.28f, 0.58f), new Color(0.85f, 0.72f, 0.34f), new Color(0.12f, 0.17f, 0.33f), "caster"),
        ClassId.Magician => (new Color(0.60f, 0.25f, 0.15f), new Color(0.88f, 0.64f, 0.26f), new Color(0.32f, 0.16f, 0.12f), "caster"),
        ClassId.Enchanter => (new Color(0.46f, 0.28f, 0.58f), new Color(0.80f, 0.70f, 0.40f), new Color(0.25f, 0.17f, 0.32f), "caster"),
        _ => (new Color(0.4f, 0.4f, 0.45f), new Color(0.7f, 0.6f, 0.35f), new Color(0.2f, 0.2f, 0.2f), "robe"),
    };
}
