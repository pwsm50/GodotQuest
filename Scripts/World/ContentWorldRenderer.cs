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
        public float CenterY;
        public float Span;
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
        public float Still;
        public ClipLayer? Shot;
        public Skeleton3D? Rig;
        public bool Splits = true;
        public float LastX;
        public float LastY;
        public float LastZ;
        public bool HasLastPosition;
    }

    private readonly ContentRuntime _runtime;
    private readonly NearMobTemplate _fallbackTemplate;
    private readonly Dictionary<string, NearMobTemplate> _templates = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, Actor> _actors = new(StringComparer.OrdinalIgnoreCase);
    private readonly MeshInstance3D _targetRing;
    private SpawnedNpc? _target;
    private CampCheck.Player.PlayerController? _playerTarget;
    internal bool TargetOutlineVisible => _outlined.Count > 0;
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

        _targetRing = new MeshInstance3D
        {
            Name = "TargetRing",
            Mesh = new PlaneMesh { Size = new Vector2(3,3) },
            MaterialOverride = _ringShader,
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
        code = EqModelSizes.CodeOf(code);
        if (index.Mobs.TryGetValue(code, out EqMobRef? exactMob))
        {
            // Some archives hold a second copy of a model that cannot stand or walk.
            bool still = !exactMob.Animations.Contains("p01") && !exactMob.Animations.Contains("o01");
            // The invisible man is meant to have no body.
            return still && exactMob.Animations.Count < 5 && index.Mobs.TryGetValue(code + "." + code, out EqMobRef? moving)
                && moving.Animations.Contains("p01") && code != "ivm" ? moving : exactMob;
        }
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

    internal static int RegionalSkin(string zone, string code, string name)
    {
        if (code=="orc" && zone is "gfaydark" or "crushbone" or "butcher") return 1;
        return code=="spi" && zone=="gfaydark" && name.Contains("widow",StringComparison.OrdinalIgnoreCase) ? 1 : 0;
    }

    // Their numbered files hold robes and helmets instead.
    private static readonly HashSet<string> Playable = new(StringComparer.OrdinalIgnoreCase)
        { "hum", "huf", "bam", "baf", "erm", "erf", "elm", "elf", "him", "hif", "dam", "daf", "ham", "haf", "dwm", "dwf", "trm", "trf", "ogm", "ogf", "hom", "hof", "gnm", "gnf" };

    /// <summary>
    /// The same creature with another head. EverQuest keeps each head as a mesh of its own, and the extractor wrote
    /// them as &lt;code&gt;_00 for head 1, _01 for head 2 and so on.
    /// </summary>
    internal static string HeadFile(string file, int head)
    {
        string code = Path.GetFileNameWithoutExtension(file);
        if (head <= 0 || Playable.Contains(code)) return file;
        string other = Path.Combine(Path.GetDirectoryName(file)!, $"{code}_{head - 1:00}.gltf");
        return File.Exists(other) ? other : file;
    }

    private NearMobTemplate GetTemplate(NpcDef def)
    {
        string code = def.ModelCode.Trim().ToLowerInvariant();
        if (code.Length == 0) return _fallbackTemplate;
        int skin = RegionalSkin(def.HomeZone ?? _runtime.Zone.ZoneCode,code,def.Name);
        if (skin==0) skin=def.Creature?.Texture ?? def.Outfit;
        int face=code=="hum" && def.Name=="Priest of Discord" ? 4 : 0;
        int head=face>0 ? 0 : def.Creature?.Head ?? 0;
        string key = (face>0 ? $"{code}:face{face}" : skin==0 ? code : $"{code}:skin{skin}") + (head==0 ? "" : $":head{head}");
        if (_templates.TryGetValue(key, out NearMobTemplate? cached)) return cached;
        NearMobTemplate result = _fallbackTemplate;
        try
        {
            if (string.IsNullOrWhiteSpace(_assetsRoot)) { _templates[key] = result; return result; }
            _index ??= EqAssetsIndex.Load(_assetsRoot!);
            EqMobRef? mob = ResolveActorModel(_index, code);
            if (mob != null && !string.IsNullOrWhiteSpace(mob.FileFull) && File.Exists(mob.FileFull))
            {
                string file = HeadFile(mob.FileFull, head);
                var fi = new FileInfo(file);
                var meta = new MobMeta
                {
                    Code = (mob.Code.Length > 0 ? mob.Code : code) + (file == mob.FileFull ? "" : "_head" + head),
                    Name = string.IsNullOrWhiteSpace(mob.Name) ? code : mob.Name,
                    SourceFullFile = fi.FullName,
                    SourceSize = fi.Length,
                    SourceMtimeUtcTicks = fi.LastWriteTimeUtc.Ticks,
                    HeightMeters = EqRaceHeights.HeightMetersForRace(mob.Code, mob.Name),
                };
                result = NearMobTemplate.Load(meta, _assetsRoot!, _ => { },skin,face);
                GD.Print($"EverQuest: actor model '{key}' -> '{mob.Code}' ({fi.Name})");
            }
            else
            {
                GD.PushWarning($"EverQuest: no EQ mob or race model matches '{code}'; using fallback {_fallbackTemplate.SourcePath}.");
            }
        }
        catch (Exception ex)
        {
            GD.PushWarning($"EverQuest: could not load model '{code}' for zone actors ({ex.Message}); using {_fallbackTemplate.SourcePath}.");
            result = _fallbackTemplate;
        }
        _templates[key] = result;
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

    internal object? DescribeActor(string id)
    {
        if (!_actors.TryGetValue(id, out var a)) return null;
        var p = a.Model.GlobalPosition;
        return new { a.Template.SourcePath, a.HeightMeters, a.CenterY, a.Span,
            Position = new[] { p.X,p.Y,p.Z }, Scale = a.Model.Scale.X, a.AnimState, a.AnimSpeedScale,
            a.Sleeping, a.Lunging, a.ShotRemaining, Visible = a.Holder.IsVisibleInTree(),
            PlaybackRates = a.AnimPlayers.Select(x=>x.Player.SpeedScale).ToArray(),
            ActiveClips = a.AnimPlayers.Select(x=>x.Player.CurrentAnimation.ToString()).ToArray(),
            Textures = BodyTextures(id),
            Clips = a.AnimPlayers.SelectMany(x => x.Clips.Keys).Distinct().ToArray() };
    }

    internal string[] BodyTextures(string id) => NearMobTemplate.FindAll<MeshInstance3D>(_actors[id].Model)
        .Where(mesh=>mesh.Mesh!=null)
        .SelectMany(mesh=>Enumerable.Range(0,mesh.Mesh.GetSurfaceCount()).Select(mesh.GetActiveMaterial))
        .Where(mat=>mat!=null && mat.HasMeta("body_image"))
        .Select(mat=>Path.GetFileName(mat.GetMeta("body_image").AsString())).Distinct().ToArray();

    internal (Skeleton3D? Rig, AnimationPlayer Player, ClipLayer? Shot) Animation(string id)
        => (_actors[id].Rig, _actors[id].AnimPlayers[0].Player, _actors[id].Shot);

    internal bool MovingClipPlaying(string id) => _actors[id].AnimPlayers.Any(ap=>
        ap.Player.IsPlaying() && ap.Clips.GetValueOrDefault(AvatarAnimState.Run)==ap.Player.CurrentAnimation.ToString());

    internal void ReplaceActor(SpawnedNpc npc)
    {
        if (_actors.Remove(npc.Id, out var old))
        {
            old.Holder.Visible = false;
            old.Holder.QueueFree();
        }
        SpawnActor(npc);
        if (_target == npc) InvalidateMarker();
    }

    /// <summary>The name changes color when a character turns hostile or calms down.</summary>
    internal void RefreshLabel(SpawnedNpc npc)
    {
        if (!_actors.TryGetValue(npc.Id, out var actor)) return;
        actor.Label.Text = BuildLabelText(npc);
        actor.Label.Modulate = LabelColor(npc.Def.Kind, npc.Def.IsAttackable);
    }

    internal void RemoveActor(string npcId)
    {
        if (!_actors.Remove(npcId, out var gone)) return;
        gone.Holder.Visible = false;
        gone.Holder.QueueFree();
    }

    internal void SpawnActor(SpawnedNpc npc) => _actors[npc.Id]=BuildActor(npc);

    internal void RemoveTestPlayer(string id)
    {
        if (_actors.Remove(id,out var actor)) actor.Holder.QueueFree();
    }

    private Actor BuildActor(SpawnedNpc npc)
    {
        NearMobTemplate template = GetTemplate(npc.Def);
        var holder = new Node3D { Name = "Npc_" + npc.Id };
        var modelRoot = new Node3D { Name = "Model" };
        holder.AddChild(modelRoot);

        string model = Path.GetFileNameWithoutExtension(template.SourcePath).ToLowerInvariant();
        float scale = EqModelSizes.Scale(model, npc.Def.HeightFeet);
        float height = template.RestHeight * scale;
        float yOffset = -template.RestMinY * scale;
        modelRoot.Scale = Vector3.One * scale;
        modelRoot.Position = new Vector3(0f, yOffset, 0f);

        Node instance = template.Template.Duplicate();
        modelRoot.AddChild(instance);
        var animPlayers = new List<ActorPlayer>();
        AvatarAnimState[] actorStates =
        {
            AvatarAnimState.Idle, AvatarAnimState.Walk, AvatarAnimState.Run, AvatarAnimState.Attack,
            AvatarAnimState.Cast, AvatarAnimState.Damage, AvatarAnimState.Death, AvatarAnimState.Sit, AvatarAnimState.Swim,
        };

        foreach (AnimationPlayer player in NearMobTemplate.FindAll<AnimationPlayer>(instance))
        {
            var actorPlayer = new ActorPlayer { Player = player };
            // Clips leave out whatever equals the rest pose, so blend those bones to rest instead of leaving them behind.
            player.Deterministic = true;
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
        var actor = new Actor
        {
            Npc = npc, Holder = holder, Label = label, HeightMeters = height, Model = modelRoot, Rest = modelRoot.Position, Swing = swing,
            Rig = NearMobTemplate.FindFirst<Skeleton3D>(instance), Template = template, AnimPlayers = animPlayers, LastX = npc.WorldX, LastY = npc.WorldY, LastZ = npc.WorldZ, HasLastPosition = true,
            CenterY = height * .58f, Span = height
        };

        template.FitStandingPose(modelRoot, sole =>
        {
            Aabb body = template.IdleBounds ?? template.RestBounds;
            float lift = (EqModelSizes.HoverOrigin(model, body.Position.Y) ?? -sole) * scale;
            actor.Rest = modelRoot.Position = Vector3.Up * lift;
            float bottom = lift + body.Position.Y * scale;
            actor.HeightMeters = bottom + body.Size.Y * scale;
            actor.CenterY = bottom + body.Size.Y * scale * .58f;
            actor.Span = body.GetLongestAxisSize() * scale;
            label.Position = Vector3.Up * (actor.HeightMeters + .28f);
        });
        if(npc.Name=="Priest of Discord" && npc.Def.ModelCode=="hum") DressPriest(actor);
        return actor;
    }

    /// <summary>Plays a one-shot animation (for example Attack when the mob swings) and returns to locomotion/idle afterwards.</summary>
    public bool PlayOneShot(string npcId, AvatarAnimState state)
    {
        if (!_actors.TryGetValue(npcId, out Actor? actor)) return false;
        // A flinch never cuts off a swing that is already under way.
        if (state == AvatarAnimState.Damage && actor.ShotRemaining > 0f) return false;
        if (Overlay(actor) is { } shot && ShotClip(actor.AnimPlayers[0], state) is { } swing)
        {
            double seconds = NearMobTemplate.ConfigureClip(actor.AnimPlayers[0].Player, swing, loop: false);
            shot.FullBody = actor.AnimState is AvatarAnimState.Idle or (AvatarAnimState)(-1);
            shot.Play(swing, restart: true);
            actor.ShotRemaining = (float)Math.Clamp(seconds > .01 ? seconds : .5, .15, 4.0);
            if (state == AvatarAnimState.Attack) NativeAttacks++;
            return true;
        }
        double maxLength = 0;
        bool played = false;
        foreach (ActorPlayer ap in actor.AnimPlayers)
        {
            if (ShotClip(ap, state) is not { } clip) continue;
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

    private static string? ShotClip(ActorPlayer ap, AvatarAnimState state)
    {
        if (ap.Clips.TryGetValue(state, out string? clip) || state == AvatarAnimState.Attack) return clip;
        clip = NearMobTemplate.PickClip(ap.Player, state, out _);
        if (clip != null) ap.Clips[state] = clip;
        return clip;
    }

    /// <summary>
    /// Creatures that stand on two legs swing and flinch from the chest up while they move.
    /// The layer is made at the first swing, so everyone else costs nothing.
    /// </summary>
    private static ClipLayer? Overlay(Actor actor)
    {
        if (actor.Shot != null || !actor.Splits) return actor.Shot;
        if (actor.Rig != null && actor.AnimPlayers.Count == 1)
            actor.Shot = ClipLayer.Attach(actor.AnimPlayers[0].Player, actor.Rig, "Shot");
        actor.Splits = actor.Shot != null;
        if (actor.Shot != null) (actor.Shot.FadeIn, actor.Shot.FadeOut, actor.Shot.Loop) = (.06f, .15f, false);
        return actor.Shot;
    }

    private static bool Gaits(ActorPlayer ap, string from, string to)
        => ap.Clips.TryGetValue(AvatarAnimState.Walk, out string? walk) && ap.Clips.TryGetValue(AvatarAnimState.Run, out string? run)
           && (from == walk && to == run || from == run && to == walk);

    private void SetActorState(Actor actor, AvatarAnimState state, float speedScale)
    {
        if (actor.AnimState == state && MathF.Abs(actor.AnimSpeedScale - speedScale) < 0.03f) return;
        actor.AnimState = state;
        actor.AnimSpeedScale = speedScale;
        bool looping = NearMobTemplate.IsLoopingState(state);
        foreach (ActorPlayer ap in actor.AnimPlayers)
        {
            float rate=speedScale;
            if (!ap.Clips.TryGetValue(state, out string? clip))
            {
                // Many classic creatures have only L02. Preserve stride speed when
                // substituting a gait, and only stand still if neither gait exists.
                if (state==AvatarAnimState.Walk && ap.Clips.TryGetValue(AvatarAnimState.Run,out clip))
                    {
                    // A single gait serves both speeds for small creatures. Scaling it
                    // down a second time makes wings and short legs barely move.
                    if(actor.Npc.Def.ModelCode is not ("bat" or "nbt" or "drk" or "spi"))
                        rate*=PlayerController.WalkSpeed/PlayerController.RunSpeed;
                }
                else if (state==AvatarAnimState.Run && ap.Clips.TryGetValue(AvatarAnimState.Walk,out clip))
                    rate*=PlayerController.RunSpeed/PlayerController.WalkSpeed;
                else if (!ap.Clips.TryGetValue(AvatarAnimState.Idle, out clip)) continue;
            }
            if (clip == null) continue;
            bool clipLooping = state != AvatarAnimState.Idle && ap.Clips.TryGetValue(state, out string? exact) && exact == clip ? looping : true;
            NearMobTemplate.ConfigureClip(ap.Player, clip, loop: clipLooping);
            ap.Player.SpeedScale = rate;
            if (ap.CurrentClip == clip) continue;
            // Walking into a run, or back, keeps the feet in step.
            double? seek = null;
            if (actor.Rig != null && ap.CurrentClip is { } from && ap.Player.CurrentAnimation == from && Gaits(ap, from, clip)
                && ap.Player.GetAnimation(from) is { Length: > .01f } old && ap.Player.GetAnimation(clip) is { } next)
            {
                float lead = state == AvatarAnimState.Run ? GaitBlend.LeadOf(actor.Rig, old, next) : -GaitBlend.LeadOf(actor.Rig, next, old);
                seek = Mathf.PosMod(ap.Player.CurrentAnimationPosition / old.Length + lead, 1.0) * next.Length;
            }
            ap.Player.Play(clip, (seek == null ? 0.15 : 0.2) * rate); // Godot runs the fade at the clip's speed
            if (seek is { } time) ap.Player.Seek(time);
            ap.CurrentClip = clip;
        }
    }

    internal NearMobTemplate? PortraitModel(string id) => _actors.TryGetValue(id,out var actor) ? actor.Template : null;
    public float GetActorHeight(string npcId) => _actors.TryGetValue(npcId, out Actor? a) ? a.HeightMeters : 1.8f;

    public Vector3 GetActorCenter(SpawnedNpc npc)
        => new(npc.WorldX, npc.WorldY + (_actors.TryGetValue(npc.Id,out var a) ? a.CenterY : 1.044f), npc.WorldZ);

    public void SetTarget(SpawnedNpc? npc, CampCheck.Player.PlayerController? player = null)
    {
        _markerDirty = true;
        _target = npc;
        _playerTarget = player;
        UpdateMarker();
    }

    private void UpdateMarker()
    {
        Vector3 feet;
        float h;
        if (_playerTarget is { IsDead: false } player)
        {
            feet = ToLocal(player.GlobalPosition);
            h = player.VisualHeightMeters;
        }
        else if (_target is { IsAlive: true } npc)
        {
            feet = new Vector3(npc.WorldX, npc.WorldY, npc.WorldZ);
            h = GetActorHeight(npc.Id);
        }
        else
        {
            _targetRing.Visible = false;
            ClearOutline();
            return;
        }
        if (_markerDirty || _markerLevel != (_characterState?.Level ?? 0))
            RefreshMarker(h);
        _targetRing.Position = feet + Vector3.Up * 0.07f;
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
                a.Shot?.Reset();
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
                if (a.ShotRemaining <= 0f)
                {
                    a.ShotRemaining = 0f;
                    a.Shot?.Play(null);
                }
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
                float ddy = npc.Swimming ? npc.WorldY - a.LastY : 0f;
                speed = MathF.Sqrt(ddx * ddx + ddy * ddy + ddz * ddz) / delta;
            }
            a.LastX = npc.WorldX;
            a.LastY = npc.WorldY;
            a.LastZ = npc.WorldZ;
            a.HasLastPosition = true;
            if (a.ShotRemaining <= 0f || a.Shot != null)
            {
                AvatarAnimState want = speed < 0.15f ? AvatarAnimState.Idle
                    : speed <= PlayerController.WalkSpeed + 0.2f ? AvatarAnimState.Walk
                    : AvatarAnimState.Run;
                if (npc.Swimming && want != AvatarAnimState.Idle && a.AnimPlayers.Any(ap => ap.Clips.ContainsKey(AvatarAnimState.Swim)))
                    want = AvatarAnimState.Swim;
                float baseSpeed = want == AvatarAnimState.Walk ? PlayerController.WalkSpeed : PlayerController.RunSpeed;
                float scale = want == AvatarAnimState.Idle
                    ? 1f
                    : Mathf.Clamp(speed / baseSpeed, 0.25f, 2.5f) * Mathf.Clamp(AnimationSpeedMultiplier, 0.25f, 3f);
                // One frame without movement is not a stop. Changing back and forth would cut the fades short.
                a.Still = want == AvatarAnimState.Idle ? a.Still + delta : 0f;
                if (want == AvatarAnimState.Idle && a.Still < .08f && (a.AnimState is AvatarAnimState.Walk or AvatarAnimState.Run or AvatarAnimState.Swim)) continue;
                SetActorState(a, want, scale);
                if (a.Shot != null) a.Shot.FullBody = want == AvatarAnimState.Idle;
            }
        }
        if (_target is { IsAlive: false }) SetTarget(null);
        else if (_target != null || _playerTarget != null) UpdateMarker();
    }
}
