using CampCheck.Game.Content;
using CampCheck.Shared;
using Godot;

namespace CampCheck.World;

/// <summary>
/// Renders the classic NPC/mob spawns for the current zone from ContentRuntime. Actors duplicate the
/// loaded near-mob skinned scene (or an asset-matched model when available), get a name label, and the
/// selected target gets a glowing ring. Headless-safe: no GPU resources are required to build nodes.
/// </summary>
public partial class ContentWorldRenderer : Node3D
{
    private sealed class Actor
    {
        public SpawnedNpc Npc = null!;
        public Node3D Holder = null!;
        public Label3D Label = null!;
        public float HeightMeters = 1.8f;
        public string LabelKey = "";
        public NearMobTemplate Template = null!;
        public List<AnimationPlayer> Players = new();
        public float ShotRemaining;
    }

    private readonly ContentRuntime _runtime;
    private readonly NearMobTemplate _fallbackTemplate;
    private readonly Dictionary<string, NearMobTemplate> _templates = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, Actor> _actors = new(StringComparer.OrdinalIgnoreCase);
    private readonly MeshInstance3D _targetRing;
    private SpawnedNpc? _target;
    private float _ringBaseRadius = 0.55f;
    private EqAssetsIndex? _index;
    private readonly string? _assetsRoot;

    public int ActorCount => _actors.Count;
    public int AliveActorCount
    {
        get
        {
            int n = 0;
            foreach (Actor a in _actors.Values) if (a.Npc.IsAlive) n++;
            return n;
        }
    }
    public string? TargetId => _target?.Id;
    public bool TargetRingVisible => _targetRing.Visible;

    public ContentWorldRenderer(ContentRuntime runtime, NearMobTemplate fallbackTemplate, string? assetsRoot = null)
    {
        Name = "ContentActors";
        _runtime = runtime;
        _fallbackTemplate = fallbackTemplate;
        _assetsRoot = assetsRoot;
        _templates["hum"] = fallbackTemplate;
        _templates[""] = fallbackTemplate;

        var torus = new TorusMesh { InnerRadius = 0.78f, OuterRadius = 1.0f, Rings = 40, RingSegments = 8 };
        var ringMat = new StandardMaterial3D
        {
            ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
            AlbedoColor = new Color(1.0f, 0.28f, 0.18f, 0.95f),
            EmissionEnabled = true,
            Emission = new Color(0.95f, 0.22f, 0.12f),
            EmissionEnergyMultiplier = 1.6f,
            Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
            NoDepthTest = false,
        };
        _targetRing = new MeshInstance3D
        {
            Name = "TargetRing",
            Mesh = torus,
            MaterialOverride = ringMat,
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
            Visible = false,
        };
        AddChild(_targetRing);

        foreach (SpawnedNpc npc in runtime.Npcs) SpawnActor(npc);
        Sync(0f, null);
    }

    private NearMobTemplate GetTemplate(string modelCode)
    {
        string code = (modelCode ?? "").Trim().ToLowerInvariant();
        if (code.Length == 0) return _fallbackTemplate;
        if (_templates.TryGetValue(code, out NearMobTemplate? cached)) return cached;
        NearMobTemplate result = _fallbackTemplate;
        try
        {
            if (string.IsNullOrWhiteSpace(_assetsRoot)) { _templates[code] = result; return result; }
            _index ??= EqAssetsIndex.Load(_assetsRoot!);
            string? file = null;
            if (_index.Mobs.TryGetValue(code, out EqMobRef? mob)) file = mob.FileFull;
            else if (_index.Races.TryGetValue(code, out EqMobRef? race)) file = race.FileFull;
            if (!string.IsNullOrWhiteSpace(file) && File.Exists(file))
            {
                var fi = new FileInfo(file);
                var meta = new MobMeta
                {
                    Code = code,
                    Name = code,
                    SourceFullFile = fi.FullName,
                    SourceSize = fi.Length,
                    SourceMtimeUtcTicks = fi.LastWriteTimeUtc.Ticks,
                    HeightMeters = EqRaceHeights.HeightMetersForRace(code, code),
                };
                result = NearMobTemplate.Load(meta, _assetsRoot!, _ => { });
            }
        }
        catch (Exception ex)
        {
            GD.PushWarning($"Camp Check: could not load model '{code}' for zone actors ({ex.Message}); using {_fallbackTemplate.SourcePath}.");
            result = _fallbackTemplate;
        }
        _templates[code] = result;
        return result;
    }

    private static Color LabelColor(NpcKind kind, bool attackable)
    {
        if (attackable) return new Color(1.0f, 0.42f, 0.34f);
        return kind switch
        {
            NpcKind.GuildMaster => new Color(1.0f, 0.84f, 0.36f),
            NpcKind.Merchant => new Color(0.45f, 0.86f, 1.0f),
            NpcKind.Guard => new Color(0.50f, 0.95f, 0.55f),
            NpcKind.QuestNpc => new Color(0.92f, 0.86f, 0.45f),
            _ => new Color(0.86f, 0.92f, 0.82f),
        };
    }

    private static string BuildLabelText(SpawnedNpc npc)
    {
        if (npc.Def.IsAttackable)
            return $"{npc.Name}  [Lv {npc.Def.Level}]  {Math.Max(0, npc.CurrentHp)}/{npc.MaxHp}";
        string role = npc.Def.Kind switch
        {
            NpcKind.GuildMaster => $"<{npc.Def.GuildClass} Guild Master>",
            NpcKind.Merchant => npc.Def.SellsSpells.Length > 0 ? $"<Spell Merchant>" : "<Merchant>",
            NpcKind.Guard => "<Guard>",
            _ => "",
        };
        return role.Length > 0 ? $"{npc.Name}  {role}" : npc.Name;
    }

    private void SpawnActor(SpawnedNpc npc)
    {
        NearMobTemplate template = GetTemplate(npc.Def.ModelCode);
        var holder = new Node3D { Name = "Npc_" + npc.Id };
        var modelRoot = new Node3D { Name = "Model" };
        holder.AddChild(modelRoot);

        float feet = npc.Def.HeightFeet > 0.25f ? npc.Def.HeightFeet : 6f;
        float height = Mathf.Clamp(feet * EqRaceHeights.CharacterMetersPerFoot, EqRaceHeights.MinHeightMeters, EqRaceHeights.MaxHeightMeters);
        float scale = template.RestHeight > 1e-3f ? height / template.RestHeight : EqRaceHeights.CharacterMetersPerFoot;
        float yOffset = template.RestHeight > 1e-3f ? -template.RestMinY * scale : 0f;
        modelRoot.Scale = Vector3.One * scale;
        modelRoot.Position = new Vector3(0f, yOffset, 0f);

        Node instance = template.Template.Duplicate();
        modelRoot.AddChild(instance);
        var players = new List<AnimationPlayer>();

        foreach (AnimationPlayer player in NearMobTemplate.FindAll<AnimationPlayer>(instance))
        {
            string? clip = NearMobTemplate.PickAnimationForPlayer(player, template.AnimationName, out double length);
            if (clip == null) continue;
            player.SpeedScale = 0.85f + (Math.Abs(npc.Id.GetHashCode()) % 25) / 100f;
            player.Play(clip);
            if (length > 0.01) player.Seek((Math.Abs(npc.Id.GetHashCode()) % 100) / 100.0 * length, true);
            players.Add(player);
        }

        var label = new Label3D
        {
            Name = "NameLabel",
            Text = BuildLabelText(npc),
            FontSize = 30,
            PixelSize = 0.0026f,
            OutlineSize = 10,
            Modulate = LabelColor(npc.Def.Kind, npc.Def.IsAttackable),
            Billboard = BaseMaterial3D.BillboardModeEnum.Enabled,
            Position = new Vector3(0f, height + 0.28f, 0f),
            NoDepthTest = false,
        };
        holder.AddChild(label);
        AddChild(holder);

        holder.Position = new Vector3(npc.WorldX, npc.WorldY, npc.WorldZ);
        holder.Rotation = new Vector3(0f, npc.Yaw, 0f);
        _actors[npc.Id] = new Actor
        {
            Npc = npc, Holder = holder, Label = label, HeightMeters = height, LabelKey = label.Text,
            Template = template, Players = players,
        };
    }

    /// <summary>Plays a one-shot animation (for example Attack when the mob swings) and returns to idle afterwards.</summary>
    public bool PlayOneShot(string npcId, AvatarAnimState state)
    {
        if (!_actors.TryGetValue(npcId, out Actor? actor)) return false;
        double maxLength = 0;
        bool played = false;
        foreach (AnimationPlayer player in actor.Players)
        {
            string? clip = NearMobTemplate.PickClip(player, state, out double length);
            if (clip == null) continue;
            NearMobTemplate.ConfigureClip(player, clip, loop: false);
            player.Play(clip, 0.08);
            if (length > maxLength) maxLength = length;
            played = true;
        }
        if (played) actor.ShotRemaining = (float)Math.Clamp(maxLength > 0.01 ? maxLength : 0.5, 0.15, 4.0);
        return played;
    }

    public float GetActorHeight(string npcId) => _actors.TryGetValue(npcId, out Actor? a) ? a.HeightMeters : 1.8f;

    public Vector3 GetActorCenter(SpawnedNpc npc)
        => new(npc.WorldX, npc.WorldY + GetActorHeight(npc.Id) * 0.58f, npc.WorldZ);

    public void SetTarget(SpawnedNpc? npc)
    {
        _target = npc;
        if (npc == null || !npc.IsAlive)
        {
            _targetRing.Visible = false;
            return;
        }
        _targetRing.Visible = true;
        UpdateRing();
    }

    private void UpdateRing()
    {
        if (_target == null || !_target.IsAlive) { _targetRing.Visible = false; return; }
        float h = GetActorHeight(_target.Id);
        _ringBaseRadius = Mathf.Clamp(h * 0.42f, 0.45f, 1.5f);
        _targetRing.Position = new Vector3(_target.WorldX, _target.WorldY + 0.07f, _target.WorldZ);
        _targetRing.Scale = new Vector3(_ringBaseRadius, 1f, _ringBaseRadius);
        _targetRing.Visible = true;
    }

    /// <summary>Syncs actor transforms, labels, visibility and target ring from ContentRuntime.</summary>
    public void Sync(float delta, Vector3? cameraPosition)
    {
        foreach (Actor a in _actors.Values)
        {
            SpawnedNpc npc = a.Npc;
            a.Holder.Visible = npc.IsAlive;
            if (!npc.IsAlive) continue;
            a.Holder.Position = new Vector3(npc.WorldX, npc.WorldY, npc.WorldZ);
            a.Holder.Rotation = new Vector3(0f, npc.Yaw, 0f);
            string wanted = BuildLabelText(npc);
            if (wanted != a.LabelKey)
            {
                a.LabelKey = wanted;
                a.Label.Text = wanted;
            }
            if (cameraPosition.HasValue)
            {
                float dx = npc.WorldX - cameraPosition.Value.X;
                float dz = npc.WorldZ - cameraPosition.Value.Z;
                a.Label.Visible = dx * dx + dz * dz < 90f * 90f;
            }
            if (a.ShotRemaining > 0f && delta > 0f)
            {
                a.ShotRemaining -= delta;
                if (a.ShotRemaining <= 0f)
                {
                    foreach (AnimationPlayer player in a.Players)
                    {
                        string? clip = NearMobTemplate.PickAnimationForPlayer(player, a.Template.AnimationName, out _);
                        if (clip == null) continue;
                        NearMobTemplate.ConfigureClip(player, clip, loop: true);
                        player.Play(clip, 0.15);
                    }
                }
            }
        }
        if (_target != null)
        {
            if (!_target.IsAlive) { _target = null; _targetRing.Visible = false; }
            else UpdateRing();
        }
    }
}
