using CampCheck.Game.Content;
using CampCheck.Player;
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
    private sealed class ActorPlayer
    {
        public AnimationPlayer Player = null!;
        public readonly Dictionary<AvatarAnimState, string> Clips = new();
        public string? CurrentClip;
    }

    private sealed class Actor
    {
        public SpawnedNpc Npc = null!;
        public Node3D Holder = null!;
        public Label3D Label = null!;
        public float HeightMeters = 1.8f;
        public int LastHp = -1;
        public MeleeSwing? Swing;
        public Node3D Model = null!;
        public Vector3 Rest;
        public bool Lunging;
        public bool Sleeping;
        public NearMobTemplate Template = null!;
        public List<ActorPlayer> AnimPlayers = new();
        public AvatarAnimState AnimState = AvatarAnimState.Idle;
        public float AnimSpeedScale = -1f;
        public float ShotRemaining;
        public float LastX;
        public float LastZ;
        public bool HasLastPosition;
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

    public int NativeAttacks { get; private set; }
    public int FallbackAttacks { get; private set; }
    public int SwingPoses => _actors.Values.Sum(a => a.Swing?.Poses ?? 0);
    public int SleepingCount => _actors.Values.Count(a => a.Sleeping);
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
    public bool ShowNames { get; set; } = true;
    public bool TargetRingVisible => _targetRing.Visible;
    /// <summary>Base multiplier for actor walk/run clips; the options slider sets this at runtime.</summary>
    public float AnimationSpeedMultiplier { get; set; } = PlayerController.DefaultAnimationSpeedMultiplier;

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

    /// <summary>EQ glTF models face local +X; world yaw uses the +Z convention, so rotate by -90 degrees.</summary>
    public const float ModelYawOffset = -MathF.PI * 0.5f;

    private static readonly Dictionary<string, string[]> ActorModelAliases = new(StringComparer.OrdinalIgnoreCase)
    {
        ["fairy"] = new[] { "pixie", "faerie", "fae", "fairy" },
        ["wisp"] = new[] { "will_o_wisp", "will-o-wisp", "wisp" },
        ["gfm"] = new[] { "guard", "guardian", "gfm" },
        ["hie"] = new[] { "him", "hie" },
        ["elf"] = new[] { "elf", "elm" },
        ["hum"] = new[] { "hum", "human" },
        ["drake"] = new[] { "drake", "hatchling" },
    };

    private static EqMobRef? ResolveActorModel(EqAssetsIndex index, string code)
    {
        if (index.Mobs.TryGetValue(code, out EqMobRef? exactMob)) return exactMob;
        if (index.Races.TryGetValue(code, out EqMobRef? exactRace)) return exactRace;
        var words = new List<string> { code };
        if (ActorModelAliases.TryGetValue(code, out string[]? alias)) words.AddRange(alias);
        foreach (string word in words)
        {
            if (index.Mobs.TryGetValue(word, out EqMobRef? m)) return m;
            if (index.Races.TryGetValue(word, out EqMobRef? r)) return r;
        }
        var mobs = new List<EqMobRef>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (EqMobRef m in index.Mobs.Values)
            if (!string.IsNullOrWhiteSpace(m.FileFull) && seen.Add(m.FileFull)) mobs.Add(m);
        // Exact code base first, then code prefix or a name word, then (4+ letters) a substring.
        foreach (string word in words)
            foreach (EqMobRef m in mobs)
            {
                string mc = EqAssetsIndex.CleanKey(m.Code);
                string baseCode = mc.Contains('.') ? mc[..mc.IndexOf('.')] : mc;
                if (baseCode == word) return m;
            }
        foreach (string word in words)
            foreach (EqMobRef m in mobs)
            {
                string mc = EqAssetsIndex.CleanKey(m.Code);
                string name = (m.Name ?? "").ToLowerInvariant();
                if (mc.StartsWith(word + ".") || mc.StartsWith(word + "_") || mc == word ||
                    name == word || name.StartsWith(word + " ") || name.Contains(" " + word))
                    return m;
            }
        foreach (string word in words)
        {
            if (word.Length < 4) continue;
            foreach (EqMobRef m in mobs)
            {
                string hay = EqAssetsIndex.CleanKey(m.Code) + " " + (m.Name ?? "").ToLowerInvariant();
                if (hay.Contains(word)) return m;
            }
        }
        return null;
    }

    public override void _ExitTree()
    {
        // Actors duplicate these off-tree templates. MobManager owns the shared fallback.
        foreach (var model in _templates.Values.Distinct())
            if (model != _fallbackTemplate && IsInstanceValid(model.Template))
                model.Template.Free();
        _templates.Clear();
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
            EqMobRef? mob = ResolveActorModel(_index, code);
            if (mob != null && !string.IsNullOrWhiteSpace(mob.FileFull) && File.Exists(mob.FileFull))
            {
                var fi = new FileInfo(mob.FileFull);
                var meta = new MobMeta
                {
                    Code = mob.Code.Length > 0 ? mob.Code : code,
                    Name = string.IsNullOrWhiteSpace(mob.Name) ? code : mob.Name,
                    SourceFullFile = fi.FullName,
                    SourceSize = fi.Length,
                    SourceMtimeUtcTicks = fi.LastWriteTimeUtc.Ticks,
                    HeightMeters = EqRaceHeights.HeightMetersForRace(mob.Code, mob.Name),
                };
                result = NearMobTemplate.Load(meta, _assetsRoot!, _ => { });
                GD.Print($"Camp Check: actor model '{code}' -> '{mob.Code}' ({Path.GetFileName(mob.FileFull)})");
            }
            else
            {
                GD.PushWarning($"Camp Check: no EQ mob or race model matches '{code}'; using fallback {_fallbackTemplate.SourcePath}.");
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

    internal void SpawnActor(SpawnedNpc npc)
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
        var animPlayers = new List<ActorPlayer>();
        AvatarAnimState[] actorStates =
        {
            AvatarAnimState.Idle, AvatarAnimState.Walk, AvatarAnimState.Run, AvatarAnimState.Attack,
            AvatarAnimState.Cast, AvatarAnimState.Damage, AvatarAnimState.Death, AvatarAnimState.Sit,
        };

        foreach (AnimationPlayer player in NearMobTemplate.FindAll<AnimationPlayer>(instance))
        {
            var actorPlayer = new ActorPlayer { Player = player };
            foreach (AvatarAnimState state in actorStates)
            {
                string? stateClip = NearMobTemplate.PickClip(player, state, out _);
                if (stateClip == null) continue;
                // Do not map a non-idle state onto the idle clip (the model has no clip for that state).
                if (state != AvatarAnimState.Idle && actorPlayer.Clips.TryGetValue(AvatarAnimState.Idle, out string? idleClip) && stateClip == idleClip) continue;
                if (state == AvatarAnimState.Run && actorPlayer.Clips.TryGetValue(AvatarAnimState.Walk, out string? walkClip) && stateClip == walkClip) continue;
                actorPlayer.Clips[state] = stateClip;
            }
            if (!actorPlayer.Clips.TryGetValue(AvatarAnimState.Idle, out string? idle))
            {
                string? fallback = NearMobTemplate.PickAnimationForPlayer(player, template.AnimationName, out _);
                if (fallback == null) continue;
                actorPlayer.Clips[AvatarAnimState.Idle] = fallback;
                idle = fallback;
            }
            NearMobTemplate.ConfigureClip(player, idle, loop: true);
            player.SpeedScale = 1f;
            player.Play(idle);
            double idleLength = player.GetAnimation(idle)?.Length ?? 0.0;
            if (idleLength > 0.01) player.Seek((Math.Abs(npc.Id.GetHashCode()) % 100) / 100.0 * idleLength, true);
            actorPlayer.CurrentClip = idle;
            animPlayers.Add(actorPlayer);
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
        template.FitStandingPose(modelRoot, sole =>
        {
            modelRoot.Position = Vector3.Down * (sole * scale);
            if (_actors.TryGetValue(npc.Id, out var actor)) actor.Rest = modelRoot.Position;
        });

        holder.Position = new Vector3(npc.WorldX, npc.WorldY, npc.WorldZ);
        holder.Rotation = new Vector3(0f, npc.Yaw + ModelYawOffset, 0f);
        MeleeSwing? swing = null;
        if (npc.Def.IsAttackable && !animPlayers.Any(ap => ap.Clips.ContainsKey(AvatarAnimState.Attack))
            && NearMobTemplate.FindFirst<Skeleton3D>(instance) is { } rig)
        {
            int shoulder = rig.FindBone("bi_r"), elbow = rig.FindBone("fo_r");
            if (shoulder >= 0 && elbow >= 0)
            {
                swing = new MeleeSwing { Shoulder = shoulder, Elbow = elbow, Hand = rig.FindBone("fi_r"), Active = false };
                rig.AddChild(swing);
            }
        }
        _actors[npc.Id] = new Actor
        {
            Npc = npc, Holder = holder, Label = label, HeightMeters = height, Model = modelRoot, Rest = modelRoot.Position, Swing = swing,
            Template = template, AnimPlayers = animPlayers, LastX = npc.WorldX, LastZ = npc.WorldZ, HasLastPosition = true,
        };
    }

    /// <summary>Plays a one-shot animation (for example Attack when the mob swings) and returns to locomotion/idle afterwards.</summary>
    public bool PlayOneShot(string npcId, AvatarAnimState state)
    {
        if (!_actors.TryGetValue(npcId, out Actor? actor)) return false;
        double maxLength = 0;
        bool played = false;
        foreach (ActorPlayer ap in actor.AnimPlayers)
        {
            string? clip = ap.Clips.TryGetValue(state, out string? mapped) ? mapped : null;
            if (clip == null)
            {
                if (state == AvatarAnimState.Attack) continue;
                clip = NearMobTemplate.PickClip(ap.Player, state, out _);
                if (clip == null) continue;
                ap.Clips[state] = clip;
            }
            double length = NearMobTemplate.ConfigureClip(ap.Player, clip, loop: false);
            if (ap.CurrentClip == clip) ap.Player.Stop();
            ap.Player.Play(clip, 0.08);
            ap.Player.SpeedScale = 1f;
            ap.CurrentClip = clip;
            if (length > maxLength) maxLength = length;
            played = true;
        }
        if (state == AvatarAnimState.Attack)
        {
            if (played) NativeAttacks++;
            else
            {
                FallbackAttacks++;
                actor.Lunging = true;
                actor.ShotRemaining = MeleeSwing.Duration;
                if (actor.Swing != null) actor.Swing.Active = true;
                return true;
            }
        }
        if (played)
        {
            actor.ShotRemaining = (float)Math.Clamp(maxLength > 0.01 ? maxLength : 0.5, 0.15, 4.0);
            actor.AnimState = (AvatarAnimState)(-1);
        }
        return played;
    }

    private void SetActorState(Actor actor, AvatarAnimState state, float speedScale)
    {
        if (actor.AnimState == state && MathF.Abs(actor.AnimSpeedScale - speedScale) < 0.03f) return;
        actor.AnimState = state;
        actor.AnimSpeedScale = speedScale;
        bool looping = NearMobTemplate.IsLoopingState(state);
        foreach (ActorPlayer ap in actor.AnimPlayers)
        {
            if (!ap.Clips.TryGetValue(state, out string? clip))
            {
                if (!ap.Clips.TryGetValue(AvatarAnimState.Idle, out clip)) continue;
            }
            if (clip == null) continue;
            bool clipLooping = state != AvatarAnimState.Idle && ap.Clips.TryGetValue(state, out string? exact) && exact == clip ? looping : true;
            NearMobTemplate.ConfigureClip(ap.Player, clip, loop: clipLooping);
            ap.Player.SpeedScale = speedScale;
            if (ap.CurrentClip == clip) continue;
            ap.Player.Play(clip, 0.15);
            ap.CurrentClip = clip;
        }
    }

    internal NearMobTemplate? PortraitModel(string id) => _actors.TryGetValue(id,out var actor) ? actor.Template : null;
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
            if (a.Holder.Visible != npc.IsAlive) a.Holder.Visible = npc.IsAlive;
            var position = new Vector3(npc.WorldX, npc.WorldY, npc.WorldZ);
            float distance2 = cameraPosition?.DistanceSquaredTo(position) ?? 0;
            bool sleep = !npc.IsAlive || (distance2 > 120f * 120f && a.ShotRemaining <= 0 && npc != _target);
            if (sleep != a.Sleeping)
            {
                a.Sleeping = sleep;
                foreach (var ap in a.AnimPlayers) ap.Player.Active = !sleep;
            }
            if (!npc.IsAlive)
            {
                if (a.Lunging)
                {
                    a.Lunging = false;
                    a.Model.Position = a.Rest;
                    a.Model.Rotation = Vector3.Zero;
                    if (a.Swing != null) a.Swing.Active = false;
                }
                a.ShotRemaining = 0;
                a.HasLastPosition = false;
                continue;
            }
            if (a.Holder.Position != position) a.Holder.Position = position;
            var rotation = new Vector3(0f, npc.Yaw + ModelYawOffset, 0f);
            if (!a.Holder.Rotation.IsEqualApprox(rotation)) a.Holder.Rotation = rotation;
            if (npc.Def.IsAttackable && a.LastHp != npc.CurrentHp)
            {
                a.LastHp = npc.CurrentHp;
                a.Label.Text = BuildLabelText(npc);
            }
            bool show = ShowNames && distance2 < 90f * 90f;
            if (a.Label.Visible != show) a.Label.Visible = show;
            if (sleep) { a.HasLastPosition = false; continue; }
            if (delta > 0f && a.ShotRemaining > 0f)
            {
                a.ShotRemaining -= delta;
                if (a.ShotRemaining < 0f) a.ShotRemaining = 0f;
            }
            if (a.Lunging)
            {
                float phase = 1f - a.ShotRemaining / MeleeSwing.Duration;
                float thrust = Mathf.SmoothStep(.22f, .5f, phase) - Mathf.SmoothStep(.55f, 1f, phase);
                a.Model.Position = a.Rest + Vector3.Right * a.HeightMeters * .18f * thrust;
                a.Model.Rotation = new Vector3(0, -.23f * thrust, -.17f * thrust);
                a.Lunging = a.ShotRemaining > 0f;
                if (a.Swing != null)
                {
                    a.Swing.Phase = phase;
                    a.Swing.Active = a.Lunging;
                }
            }
            // Walk/run/idle: choose the clip from the actor's real ground speed and scale it to that speed.
            float speed = 0f;
            if (delta > 1e-4f && a.HasLastPosition)
            {
                float ddx = npc.WorldX - a.LastX;
                float ddz = npc.WorldZ - a.LastZ;
                speed = MathF.Sqrt(ddx * ddx + ddz * ddz) / delta;
            }
            a.LastX = npc.WorldX;
            a.LastZ = npc.WorldZ;
            a.HasLastPosition = true;
            if (a.ShotRemaining <= 0f)
            {
                AvatarAnimState want = speed < 0.15f ? AvatarAnimState.Idle
                    : speed <= PlayerController.WalkSpeed + 0.2f ? AvatarAnimState.Walk
                    : AvatarAnimState.Run;
                float baseSpeed = want == AvatarAnimState.Walk ? PlayerController.WalkSpeed : PlayerController.RunSpeed;
                float scale = want == AvatarAnimState.Idle
                    ? 1f
                    : Mathf.Clamp(speed / baseSpeed, 0.25f, 2.5f) * Mathf.Clamp(AnimationSpeedMultiplier, 0.25f, 3f);
                SetActorState(a, want, scale);
            }
        }
        if (_target != null)
        {
            if (!_target.IsAlive) { _target = null; _targetRing.Visible = false; }
            else UpdateRing();
        }
    }
}
