using CampCheck.Game.Social;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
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
        public WaveRide Waves;
        /// <summary>The health and mana below its name.</summary>
        public NameBars? Bars;
        /// <summary>What its name was last written and colored for, the player's level first.</summary>
        public (int Mine, int Its, string Name, int Loot, bool Foe) Named;
        public bool Veiled;
        public GhostLook? Ghost;
        public MeleeSwing? Swing;
        public Node3D Model = null!;
        public Vector3 Rest;
        public bool Lunging;
        public bool Sleeping;
        /// <summary>Out of view, for how long it has not moved, and how long it still has to after a blow.</summary>
        public bool Resting;
        public double Missed;
        public float Busy;
        /// <summary>For how long walls have been in front of all of it, and what of it is left out since.</summary>
        public float Covered;
        public List<(GeometryInstance3D Part, uint Layers)>? Walled;
        public NearMobTemplate Template = null!;
        public List<ActorPlayer> AnimPlayers = new();
        public AvatarAnimState AnimState = AvatarAnimState.Idle;
        public float AnimSpeedScale = -1f;
        public float ShotRemaining;
        public float Still;
        public ClipLayer? Shot;
        public Skeleton3D? Rig;
        public bool Splits = true;
        /// <summary>It is always in the air and moves as in <see cref="DragonFlight"/>, however far away the player is.</summary>
        public bool Flies;
        /// <summary>For such a dragon: what bends its neck and tail, and how long it is still busy with a move.</summary>
        public DragonPose? Pose;
        /// <summary>For Terrorantula: the legs that step on the real ground.</summary>
        public SpiderLegs? Legs;
        public Tween? PoseWay;
        public float Gathers;
        /// <summary>Set for those whose body follows the way they swim.</summary>
        public SwimTilt? Tilt;
        public SwimShape? Shape;
        public Vector3 Swum;
        public float LastX;
        public float LastY;
        public float LastZ;
        public bool HasLastPosition;
        public int LootSeed, Gifts;
        public bool Disarmed;
        public readonly List<BoneAttachment3D> InHands = new();
        /// <summary>For players, what they were last dressed in.</summary>
        public WornGear? Wears;
        public ArmorTextures? Armor;
        public CampCheck.Game.Characters.MountDef? Rides;
        public MountBody? Mount;
        public float LabelY;
        /// <summary>What it is shown to hold, and with which pictures.</summary>
        public int[] Holding = [];
        public int HoldingIcons;
        public readonly List<Sprite3D> Held = [];
    }

    private readonly ContentRuntime _runtime;
    private readonly ActorModels _models;
    private readonly Dictionary<string, Actor> _actors = new(StringComparer.OrdinalIgnoreCase);
    private readonly TargetRing _targetRing;
    internal TargetRing Ring => _targetRing;
    private SpawnedNpc? _target;
    private CampCheck.Player.PlayerController? _playerTarget;
    internal bool TargetOutlineVisible => _outlined.Count > 0;
    private readonly string? _assetsRoot;
    internal ZoneRegions? Water { get; init; }
    /// <summary>What the target's ring is drawn on.</summary>
    internal Func<ZoneWalls?>? Surfaces { get; init; }
    /// <summary>The ground at a place, nearest to a height. NaN where there is none.</summary>
    internal Func<float, float, float, float>? Ground { get; init; }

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
    /// <summary>Further away than this from the camera, bodies hold their pose. Targets, blows and flying dragons move anyway.</summary>
    public float AnimationMeters { get; set; } = CampCheck.UI.GraphicsPreset.Usual.AnimationDistance;
    public bool ShowNames { get; set; } = true;
    public bool TargetRingVisible => _targetRing.Visible;

    internal ContentWorldRenderer(ContentRuntime runtime, ActorModels models, string? assetsRoot = null)
    {
        Name = "ContentActors";
        _runtime = runtime;
        _models = models;
        _assetsRoot = assetsRoot;

        _targetRing = new TargetRing { Surfaces = () => Surfaces?.Invoke(), Water = () => Water };
        AddChild(_targetRing);

    }

    // Built, but not in the scene yet.
    private List<Node3D>? _waiting;

    /// <summary>Creates the zone's actors without putting them into the scene. Any thread may do this.</summary>
    internal void SpawnAll()
    {
        _waiting = new();
        foreach (SpawnedNpc npc in _runtime.Npcs.ToArray()) SpawnActor(npc);
        Sync(0f, null);
    }

    /// <summary>Frees the creatures of a zone that nobody entered. The rest goes with this node.</summary>
    internal void DropWaiting()
    {
        if (_waiting is not { } unused) return;
        _waiting = null;
        foreach (var holder in unused) if (IsInstanceValid(holder)) holder.Free();
        _models.Free();
    }

    /// <summary>Raised for each creature that <see cref="AttachAll"/> puts into the scene, before anyone sees it.</summary>
    internal event Action<Node3D>? Attached;

    /// <summary>Puts the actors into the scene, the nearest first. Stops now and then, so that a frame can be drawn in between.</summary>
    /// <param name="near">Those further away follow in the next frames, see <see cref="Follow"/>.</param>
    internal IEnumerable<object?> AttachAll(Vector3 from, float near = float.MaxValue)
    {
        var all = _waiting!.OrderBy(h => h.Position.DistanceSquaredTo(from)).ToList();
        int now = all.FindIndex(h => h.Position.DistanceTo(from) > near);
        if (now >= 0)
        {
            for (int i = now; i < all.Count; i++) _following.Enqueue(all[i]);
            all.RemoveRange(now, all.Count - now);
        }
        _waiting = null;
        var clock = System.Diagnostics.Stopwatch.StartNew();
        foreach (var holder in all)
        {
            AddChild(holder);
            Attached?.Invoke(holder);
            if (clock.Elapsed.TotalMilliseconds < 4) continue;
            yield return null;
            clock.Restart();
        }
    }

    private const double FollowMs = 2;
    private readonly Queue<Node3D> _following = [];
    internal int Following => _following.Count;
    internal bool AllThereForTest => _actors.Values.All(a => a.Holder.IsInsideTree());

    private void Follow()
    {
        var clock = System.Diagnostics.Stopwatch.StartNew();
        while (_following.Count > 0 && clock.Elapsed.TotalMilliseconds < FollowMs)
        {
            var holder = _following.Dequeue();
            // Its creature may have died or gone meanwhile.
            if (!IsInstanceValid(holder) || holder.IsQueuedForDeletion() || holder.GetParent() != null) continue;
            AddChild(holder);
            Attached?.Invoke(holder);
        }
    }

    /// <summary>How many times its own height away a creature can be seen. At this distance it is about five pixels high.</summary>
    private const float SeenHeights = 200f;
    /// <summary>Even the smallest creature shows as far as Tab can target it.</summary>
    private const float LeastSeenMeters = Game.Combat.TabTargetSelector.TabRangeMeters;

    /// <summary>EQ glTF models face local +X; world yaw uses the +Z convention, so rotate by -90 degrees.</summary>
    public const float ModelYawOffset = -MathF.PI * 0.5f;

    public override void _ExitTree()
    {
        foreach (var holder in _following) if (IsInstanceValid(holder) && holder.GetParent() == null) holder.Free();
        _following.Clear();
        _models.Free();
    }

    /// <summary>How hard a creature is for this character. Players keep their own colors, which say who can be attacked.</summary>
    private Color LabelColor(SpawnedNpc npc)
    {
        if (!npc.IsPlayer) return _characterState is { } me ? ColorOf(Experience.Con(me.Level, npc.Def.Level)) : Colors.White;
        if (npc.Def.IsAttackable || npc.IsRed) return new Color(1.0f, 0.42f, 0.34f);
        if ((npc.Marks & (PlayerMarks.Anonymous | PlayerMarks.Roleplaying)) != 0) return new Color(0.78f, 0.55f, 1.0f);
        return new Color(0.86f, 0.92f, 0.82f);
    }

    private const int LabelFont = 30;

    /// <summary>Whether somebody has bars below the name: every creature that can be fought. Players show theirs in the group and target windows.</summary>
    private static bool HasBars(SpawnedNpc npc) => npc.Def.IsAttackable && !npc.IsPlayer;

    private static void ShowBars(Actor a, float delta)
    {
        if (!HasBars(a.Npc))
        {
            a.Bars?.Remove();
            a.Bars = null;
            return;
        }
        (a.Bars ??= new(a.Label)).Show(a.Label, Math.Clamp(a.Npc.CurrentHp / (float)Math.Max(1, a.Npc.MaxHp), 0f, 1f), a.Npc.ManaPart, delta);
    }

    /// <summary>For the checks: how full its bars are. Mana is below zero without one.</summary>
    internal (float Health, float Mana)? BarsForTest(string id) => _actors.TryGetValue(id, out var a) && a.Label.Visible && a.Bars is { } bars ? (bars.HealthPart, bars.ManaPart) : null;

    /// <summary>The name of a player has their guild below it, and then sits a line higher.</summary>
    private static void Write(Label3D label, SpawnedNpc npc)
    {
        label.Text = BuildLabelText(npc);
        label.Offset = npc.Title == "" ? new Vector2(0, HeldLift(npc) / label.PixelSize) : new Vector2(0, LabelFont * .6f);
    }

    private static string BuildLabelText(SpawnedNpc npc)
    {
        if (npc.IsPlayer) return Net.Staff.Tag(npc.Staff) + (npc.Marks.HasFlag(PlayerMarks.Away) ? "AFK " : "") + (npc.Veiled ? $"({npc.Name})" : npc.Name) + (npc.Surname == "" ? "" : " " + npc.Surname) + (npc.Marks.HasFlag(PlayerMarks.Seeking) ? "  LFG" : "")
            + (npc.Trades ? "  (Trader)" : "") + (npc.Title == "" ? "" : $"\n<{npc.Title}>");
        if (npc.Def.IsAttackable)
            return $"{(npc.LootSeed == SpawnedNpc.NoLoot ? "Shadow of " : "")}{npc.Name}  [Lv {npc.Def.Level}]";
        string role = npc.Def.Kind switch
        {
            NpcKind.GuildMaster => $"<{npc.Def.GuildClass} Guild Master>",
            NpcKind.Merchant => npc.Def.SellsSpells.Length > 0 ? $"<Spell Merchant>" : "<Merchant>",
            NpcKind.Guard => "<Guard>",
            _ => "",
        };
        return role.Length > 0 ? $"{npc.Name}  {role}" : npc.Name;
    }

    internal bool? IsShownForTest(string id) => _actors.TryGetValue(id, out var a) ? a.Holder.Visible : null;
    internal Color? NameColorForTest(string id) => _actors.TryGetValue(id, out var a) ? a.Label.Modulate : null;
    internal string NameForTest(string id) => _actors.TryGetValue(id, out var a) ? a.Label.Text : "";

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

    internal string[] BodyTextures(string id) => BodyTextures(_actors[id].Model);

    internal static string[] BodyTextures(Node body) => NearMobTemplate.FindAll<MeshInstance3D>(body)
        .Where(mesh=>mesh.Mesh!=null)
        .SelectMany(mesh=>Enumerable.Range(0,mesh.Mesh.GetSurfaceCount()).Select(mesh.GetActiveMaterial))
        .Where(mat=>mat!=null && mat.HasMeta("body_image"))
        .Select(mat=>Path.GetFileName(mat.GetMeta(mat.HasMeta("worn_image") ? "worn_image" : "body_image").AsString())).Distinct().ToArray();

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

    /// <summary>For the checks: what a creature's body does, or null when it has none.</summary>
    internal AvatarAnimState? ActOf(string npcId) => _actors.TryGetValue(npcId, out var actor) ? actor.AnimState : null;

    /// <summary>The name changes color when a character turns hostile or calms down.</summary>
    internal void RefreshLabel(SpawnedNpc npc)
    {
        if (!_actors.TryGetValue(npc.Id, out var actor)) return;
        Write(actor.Label, npc);
        actor.Label.Modulate = LabelColor(npc);
    }

    internal void RemoveActor(string npcId)
    {
        if (!_actors.Remove(npcId, out var gone)) return;
        gone.Holder.Visible = false;
        gone.Holder.QueueFree();
    }

    internal void SpawnActor(SpawnedNpc npc)
    {
        var actor=_actors[npc.Id]=BuildActor(npc);
        if (actor.Flies) TakeOver(actor);
        if (npc.Gear != null) Dress(npc);
    }

    internal void RemoveTestPlayer(string id)
    {
        if (_actors.Remove(id,out var actor)) actor.Holder.QueueFree();
    }

    /// <param name="held">What is in its hands, when that is known already.</param>
    private Actor BuildActor(SpawnedNpc npc, string[]? held = null)
    {
        NearMobTemplate template = _models.Get(npc.Def);
        var holder = new Node3D { Name = "Npc_" + npc.Id };
        var modelRoot = new Node3D { Name = "Model" };
        holder.AddChild(modelRoot);

        string model = Path.GetFileNameWithoutExtension(template.SourcePath).ToLowerInvariant();
        float scale = EqModelSizes.Scale(model, npc.Def.HeightFeet);
        float height = template.RestHeight * scale;
        float yOffset = -template.RestMinY * scale;
        modelRoot.Scale = Vector3.One * scale;
        modelRoot.Position = new Vector3(0f, yOffset, 0f);

        Node instance = Pace.Share("copies", template.Copy);
        modelRoot.AddChild(instance);
        var animPlayers = new List<ActorPlayer>();
        AvatarAnimState[] actorStates =
        {
            AvatarAnimState.Idle, AvatarAnimState.Walk, AvatarAnimState.Run, AvatarAnimState.Attack,
            AvatarAnimState.Cast, AvatarAnimState.Damage, AvatarAnimState.Death, AvatarAnimState.Sit, AvatarAnimState.Swim,
        };

        foreach (var (number, player) in NearMobTemplate.FindAll<AnimationPlayer>(instance).Index())
        {
            var actorPlayer = new ActorPlayer { Player = player };
            // Clips leave out whatever equals the rest pose, so blend those bones to rest instead of leaving them behind.
            player.Deterministic = true;
            foreach (AvatarAnimState state in actorStates)
            {
                string? stateClip = template.ClipFor(number, player, state);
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
            FontSize = LabelFont,
            PixelSize = 0.0026f,
            OutlineSize = 10,
            Modulate = LabelColor(npc),
            Billboard = BaseMaterial3D.BillboardModeEnum.Enabled,
            Position = new Vector3(0f, height + 0.28f, 0f),
            NoDepthTest = false,
        };
        Write(label, npc);
        holder.AddChild(label);
        if (_waiting != null) _waiting.Add(holder);
        else AddChild(holder);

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
            CenterY = height * .58f, Span = height, LootSeed = npc.LootSeed, Gifts = npc.Gifts.Count
        };
        Pace.Share("hands", () => { FillHands(actor, held ?? LootTables.InHands(_models.Zone, npc)); return true; });
        if (CampCheck.Game.ArenaFight.Flies(npc.Id)) GiveWings(actor);
        GiveLegs(actor);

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
        if (npc.IsPlayer)
        {
            (actor.Tilt, actor.Shape) = (new SwimTilt(), SwimShape.Of(template));
            foreach (var ap in animPlayers)
            {
                string? tread = actor.Shape.TreadsLying ? ap.Clips.GetValueOrDefault(AvatarAnimState.Swim) : NearMobTemplate.PickClip(ap.Player, AvatarAnimState.SwimIdle, out _);
                if (tread != null) ap.Clips[AvatarAnimState.SwimIdle] = tread;
            }
        }
        if(npc.Name=="Priest of Discord" && npc.Def.ModelCode=="hum") DressPriest(actor);
        // Clicking needs the shape of everything worn. Reading it now, while loading, spares the first click a wait.
        foreach (var part in NearMobTemplate.FindAll<MeshInstance3D>(modelRoot))
            if (part.Mesh != null) template.ShapeOf(part.Mesh);
        // Further away they are a few pixels high and still cost as much to draw as close by.
        foreach (var part in NearMobTemplate.FindAll<GeometryInstance3D>(instance)) part.VisibilityRangeEnd = MathF.Max(LeastSeenMeters, height * SeenHeights);
        return actor;
    }

    internal AvatarAnimState? StateOf(string npcId) => _actors.GetValueOrDefault(npcId)?.AnimState;
    internal bool CanSwim(string npcId) => _actors.GetValueOrDefault(npcId)?.AnimPlayers.Any(ap => ap.Clips.ContainsKey(AvatarAnimState.Swim)) == true;

    /// <summary>Plays a one-shot animation (for example Attack when the mob swings) and returns to locomotion/idle afterwards.</summary>
    public bool PlayOneShot(string npcId, AvatarAnimState state)
    {
        if (!_actors.TryGetValue(npcId, out Actor? actor)) return false;
        // A flinch never cuts off a swing that is already under way.
        if (state == AvatarAnimState.Damage && actor.ShotRemaining > 0f) return false;
        // A dragon in the middle of a move neither bites nor flinches.
        if (actor.Gathers > 0f && state is AvatarAnimState.Damage or AvatarAnimState.Attack && actor.Gathers > 0f) return true;
        if (Overlay(actor) is { } shot && ShotClip(actor.AnimPlayers[0], state) is { } swing)
        {
            double seconds = NearMobTemplate.ConfigureClip(actor.AnimPlayers[0].Player, swing, loop: false);
            shot.FullBody = actor.Mount == null && actor.AnimState is AvatarAnimState.Idle or (AvatarAnimState)(-1);
            shot.Play(swing, restart: true);
            actor.ShotRemaining = (float)Math.Clamp(seconds > .01 ? seconds : .5, .15, 4.0);
            if (state == AvatarAnimState.Attack) NativeAttacks++;
            return true;
        }
        actor.Legs?.Act(state);
        CatchUp(actor);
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
        var from = actor.AnimState;
        actor.AnimState = state;
        actor.AnimSpeedScale = speedScale;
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
                    // One stride of the old dragons covers so much ground that their walk keeps up as it is.
                    rate*=EqModelSizes.IsFixedSize(actor.Npc.Def.ModelCode) ? 1f : PlayerController.RunSpeed/PlayerController.WalkSpeed;
                else if (!ap.Clips.TryGetValue(AvatarAnimState.Idle, out clip)) continue;
            }
            if (clip == null) continue;
            bool clipLooping = state == AvatarAnimState.Idle || clip != ap.Clips.GetValueOrDefault(state) || clip == ap.Clips.GetValueOrDefault(AvatarAnimState.Idle)
                || NearMobTemplate.Repeats(ap.Player, clip, state);
            NearMobTemplate.ConfigureClip(ap.Player, clip, loop: clipLooping);
            if (actor.Flies) rate = 1f;
            ap.Player.SpeedScale = rate;
            if (ap.CurrentClip == clip) continue;
            CatchUp(actor);
            // Walking into a run, or back, keeps the feet in step.
            double? seek = null;
            if (actor.Rig != null && ap.CurrentClip is { } before && ap.Player.CurrentAnimation == before && Gaits(ap, before, clip)
                && ap.Player.GetAnimation(before) is { Length: > .01f } old && ap.Player.GetAnimation(clip) is { } next)
            {
                float lead = state == AvatarAnimState.Run ? GaitBlend.LeadOf(actor.Rig, old, next) : -GaitBlend.LeadOf(actor.Rig, next, old);
                seek = Mathf.PosMod(ap.Player.CurrentAnimationPosition / old.Length + lead, 1.0) * next.Length;
            }
            bool swims = state is AvatarAnimState.Swim or AvatarAnimState.SwimIdle || from is AvatarAnimState.Swim or AvatarAnimState.SwimIdle;
            ap.Player.Play(clip, (actor.Flies ? .4 : swims ? .3 : seek == null ? 0.15 : 0.2) * rate); // Godot runs the fade at the clip's speed
            if (seek is { } time) ap.Player.Seek(time);
            ap.CurrentClip = clip;
        }
    }

    internal NearMobTemplate? PortraitModel(string id) => _actors.TryGetValue(id,out var actor) ? actor.Template : null;
    /// <summary>The creature whose eyes the camera looks out of. Its own body would be in the way.</summary>
    internal string? SeenThrough { get; set; }

    internal Node3D? BodyOf(string id) => _actors.TryGetValue(id,out var actor) ? actor.Model : null;
    public float GetActorHeight(string npcId) => _actors.TryGetValue(npcId, out Actor? a) ? a.HeightMeters : 1.8f;

    /// <summary>The waves of the zone, and the lift of the deck below somebody who is aboard a boat.</summary>
    internal Func<Sea?>? Sea { get; init; }
    internal Func<SpawnedNpc, float?>? DeckLift { get; init; }

    private void RideWaves(Actor a, float distance2, float delta)
    {
        var npc = a.Npc;
        if (Sea?.Invoke() is not { Map: not null } sea || distance2 > 400f * 400f) { npc.WaveLift = 0f; return; }
        var at = new Vector3(npc.WorldX, npc.WorldY, npc.WorldZ);
        if (DeckLift?.Invoke(npc) is { } deck) a.Waves.Step(WaveRide.On.Deck, deck, delta);
        else if (npc.Swimming || npc.Def.Point is { InWater: true } || npc.Hover > 0f && Water?.Contains(at + Vector3.Down * .2f) == true) a.Waves.Step(WaveRide.On.Water, sea.LiftOf(at), delta);
        else a.Waves.Step(WaveRide.On.Land, 0f, delta);
        npc.WaveLift = a.Waves.Lift;
    }

    /// <summary>How far above their place somebody is drawn who levitates, with the sway, or who rides the waves.</summary>
    internal static float HoverOf(SpawnedNpc npc)
        => npc.Hover <= 0f ? npc.WaveLift : npc.WaveLift + npc.Hover + Hover.Sway(Time.GetTicksMsec() / 1000.0, npc.Hover, npc.Id.Sum(c => c));
    internal float HoverOf(string id) => _actors.TryGetValue(id, out var actor) ? HoverOf(actor.Npc) : 0f;

    public Vector3 GetActorCenter(SpawnedNpc npc)
        => new(npc.WorldX, npc.WorldY + HoverOf(npc) + (_actors.TryGetValue(npc.Id,out var a) ? a.CenterY : 1.044f), npc.WorldZ);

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
            feet = ToLocal(player.FloorPosition);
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
        if (_markerDirty || _markerLevel != (_characterState?.Level ?? 0) || _markerTargetLevel != (_target?.Def.Level ?? 0))
            RefreshMarker(h);
        _targetRing.Follow(ToGlobal(feet));
    }

    /// <summary>The body of a mount in this zone's models.</summary>
    internal MountBody Stable(CampCheck.Game.Characters.MountDef mount)
        => new(_models.Get(new NpcDef { ModelCode = mount.IsDrogmor ? CampCheck.Game.Characters.Mounts.DrogmorModel : CampCheck.Game.Characters.Mounts.HorseModel, Look = (mount.Texture, 0) }), CampCheck.Game.Characters.Mounts.HeightFeet);

    /// <summary>What holds the model of somebody, with their gear and mount.</summary>
    internal Node3D? HolderOf(string id) => _actors.GetValueOrDefault(id) is { } a && a.Holder.IsInsideTree() ? a.Holder : null;

    internal MountBody? MountOf(string id) => _actors.GetValueOrDefault(id)?.Mount;

    private void Saddle(Actor a)
    {
        a.Rides = a.Npc.Mount;
        a.Mount?.QueueFree();
        if (a.Mount != null) (a.Model.Position, a.Label.Position) = (a.Rest, Vector3.Up * a.LabelY);
        else a.LabelY = a.Label.Position.Y;
        a.Mount = null;
        if (a.Rides is not { } mount) return;
        a.Holder.AddChild(a.Mount = Stable(mount));
        foreach (var ap in a.AnimPlayers) ShotClip(ap, AvatarAnimState.Ride);
        a.Model.Rotation = Vector3.Zero;
    }

    private static void SitOn(Actor a, MountBody mount, float speed, float delta)
    {
        mount.Move(speed, delta);
        var seat = mount.Seat(a.Model, a.Rest);
        a.Model.Position = a.Rest + seat;
        a.Label.Position = Vector3.Up * (a.LabelY + seat.Y);
    }

    /// <summary>Turns a swimmer's body toward the way it moves, with the name staying where it is.</summary>
    private void Tip(Actor a, Vector3 velocity, float speed, float delta)
    {
        if (a.Tilt is not { } tilt || a.Shape is not { } shape || a.Lunging) return;
        // One frame without movement is not a stop.
        if (speed >= .15f) a.Swum = velocity;
        else if (a.Still >= .08f) a.Swum = Vector3.Zero;
        if (!a.Npc.Swimming && tilt.IsLevel) return;
        bool atSurface = Water?.Contains(a.Holder.Position + Vector3.Up * (a.HeightMeters * .65f - a.Npc.WaveLift)) == false;
        tilt.Step(a.Npc.Swimming ? shape : null, a.Swum, atSurface, false, delta);
        a.Model.Rotation = new Vector3(0f, 0f, tilt.Pitch);
        a.Model.Position = a.Rest + tilt.Shift(shape, a.Rest.Y, a.Model.Scale.X);
    }

    /// <summary>Syncs actor transforms, labels, visibility and target ring from ContentRuntime.</summary>
    public void Sync(float delta, Vector3? cameraPosition)
    {
        TickFlights(delta);
        TickArrival(delta);
        TickJets(delta);
        if (_following.Count > 0) Follow();
        foreach (Actor a in _actors.Values)
        {
            if (_following.Count > 0 && !a.Holder.IsInsideTree()) continue;
            SpawnedNpc npc = a.Npc;
            bool seen = npc.IsAlive && !npc.Unseen && !npc.LeftBody && npc.Id != SeenThrough && HiddenForTest?.Contains(npc.Id) != true;
            if (a.Holder.Visible != seen) a.Holder.Visible = seen;
            var position = new Vector3(npc.WorldX, npc.WorldY, npc.WorldZ);
            float distance2 = cameraPosition?.DistanceSquaredTo(position) ?? 0;
            float moves = a.Legs != null ? LegsMeters : AnimationMeters;
            bool sleep = !npc.IsAlive || (distance2 > moves * moves && !a.Flies && a.ShotRemaining <= 0 && npc != _target);
            if (sleep != a.Sleeping)
            {
                a.Sleeping = sleep;
                CatchUp(a);
                Animate(a);
                a.Mount?.Rest(sleep);
            }
            if (!npc.IsAlive)
            {
                a.Bars?.Forget();
                if (a.Lunging)
                {
                    a.Lunging = false;
                    (a.Model.Position, a.Model.Rotation) = (a.Rest, Vector3.Zero);
                    if (a.Swing != null) a.Swing.Active = false;
                }
                a.ShotRemaining = 0;
                a.Shot?.Reset();
                a.HasLastPosition = false;
                continue;
            }
            if (a.LootSeed != npc.LootSeed || a.Disarmed != npc.Disarmed || a.Gifts != npc.Gifts.Count)
            {
                // The same kind came up again, with other things in its hands, or it has lost them or was given some.
                (a.LootSeed, a.Disarmed, a.Gifts) = (npc.LootSeed, npc.Disarmed, npc.Gifts.Count);
                if (npc.Gear == null) FillHands(a, LootTables.InHands(_models.Zone, npc));
            }
            RideWaves(a, distance2, delta);
            position.Y += HoverOf(npc);
            if (a.Holder.Position != position) a.Holder.Position = position;
            var rotation = new Vector3(0f, npc.Yaw + ModelYawOffset, 0f);
            if (!a.Holder.Rotation.IsEqualApprox(rotation)) a.Holder.Rotation = rotation;
            var named = (_characterState?.Level ?? 0, npc.Def.Level, npc.Name, npc.LootSeed, npc.Def.IsAttackable);
            if (a.Named != named)
            {
                (a.Named, a.Label.Modulate) = (named, LabelColor(npc));
                Write(a.Label, npc);
            }
            if (a.Veiled != npc.Veiled)
            {
                a.Veiled = npc.Veiled;
                Write(a.Label, npc);
            }
            if (npc.Ghostly || a.Ghost != null) (a.Ghost ??= new()).Step(a.Holder, npc.Ghostly, Water?.Contains(position + Vector3.Up * (.1f - npc.WaveLift)) == true, delta);
            bool show = ShowNames && distance2 < 90f * 90f;
            if (a.Label.Visible != show) a.Label.Visible = show;
            ShowHolding(a);
            if (show) ShowBars(a, delta);
            if (sleep) { a.HasLastPosition = false; continue; }
            if (a.Gathers > 0f) a.Gathers -= delta;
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
                float ddx = npc.WorldX - a.LastX - npc.Carried.X;
                float ddz = npc.WorldZ - a.LastZ - npc.Carried.Z;
                float ddy = npc.Swimming ? npc.WorldY - a.LastY : 0f;
                speed = MathF.Sqrt(ddx * ddx + ddy * ddy + ddz * ddz) / delta;
            }
            var moved = new Vector3(npc.WorldX - a.LastX - npc.Carried.X, npc.WorldY - a.LastY, npc.WorldZ - a.LastZ - npc.Carried.Z);
            npc.Carried = default;
            bool known = a.HasLastPosition;
            a.LastX = npc.WorldX;
            a.LastY = npc.WorldY;
            a.LastZ = npc.WorldZ;
            a.HasLastPosition = true;
            if (a.Rides != npc.Mount) Saddle(a);
            if (a.Mount != null) SitOn(a, a.Mount, speed, delta);
            else if (known && delta > 1e-4f) Tip(a, moved / delta, speed, delta);
            if (a.ShotRemaining <= 0f || a.Shot != null)
            {
                AvatarAnimState want = a.Mount != null ? AvatarAnimState.Ride : speed < 0.15f ? AvatarAnimState.Idle
                    : speed <= PlayerController.WalkSpeed + 0.2f ? AvatarAnimState.Walk
                    : AvatarAnimState.Run;
                // Fish have an idle animation of their own, and players one for treading water. Everyone else swims slowly on the spot.
                bool treads = npc.Swimming && npc.Bearing == null && !npc.IsPlayer && want == AvatarAnimState.Idle && !ContentRuntime.IsFish(npc);
                if (npc.Swimming && (treads || want != AvatarAnimState.Idle) && a.AnimPlayers.Any(ap => ap.Clips.ContainsKey(AvatarAnimState.Swim)))
                    want = AvatarAnimState.Swim;
                else if (npc.Swimming && npc.IsPlayer && want == AvatarAnimState.Idle && npc.Pose == null) want = AvatarAnimState.SwimIdle;
                float baseSpeed = want == AvatarAnimState.Walk ? PlayerController.WalkSpeed : PlayerController.RunSpeed;
                float scale = want == AvatarAnimState.Swim && treads ? .5f : want is AvatarAnimState.Idle or AvatarAnimState.Ride
                    ? 1f
                    : want == AvatarAnimState.SwimIdle ? a.Shape is { TreadsLying: true } ? PlayerController.SwimIdleRate : 1f
                    : Mathf.Clamp(speed / baseSpeed, 0.25f, 2.5f) * PlayerController.AnimationSpeedMultiplier;
                // One frame without movement is not a stop. Changing back and forth would cut the fades short.
                bool still = want is AvatarAnimState.Idle or AvatarAnimState.SwimIdle;
                a.Still = still ? a.Still + delta : 0f;
                if (still && a.Still < .08f && (a.AnimState is AvatarAnimState.Walk or AvatarAnimState.Run or AvatarAnimState.Swim or AvatarAnimState.CrouchWalk)) continue;
                // Someone in the air or on a ladder does not run there.
                if (npc.Bearing is { } pose && (want == AvatarAnimState.Idle || want != AvatarAnimState.Ride && pose is AvatarAnimState.Jump or AvatarAnimState.Fall or AvatarAnimState.Climb))
                {
                    scale = pose == AvatarAnimState.Climb && delta > 1e-4f ? moved.Y / delta / PlayerController.ClimbClipSpeed : 1f;
                    foreach (var ap in a.AnimPlayers) ShotClip(ap, pose);
                    want = pose;
                }
                else if (npc.Bearing == AvatarAnimState.Crouch && want is AvatarAnimState.Walk or AvatarAnimState.Run)
                {
                    foreach (var ap in a.AnimPlayers) ShotClip(ap, AvatarAnimState.CrouchWalk);
                    if (a.AnimPlayers.Any(ap => ap.Clips.ContainsKey(AvatarAnimState.CrouchWalk)))
                        (want, scale) = (AvatarAnimState.CrouchWalk, PlayerController.CrouchRate(speed) * PlayerController.AnimationSpeedMultiplier);
                }
                // Its legs find their own way, and the body rides on them.
                if (a.Legs != null) (want, scale) = (AvatarAnimState.Idle, 1f);
                bool settled = want is AvatarAnimState.Death or AvatarAnimState.Sit or AvatarAnimState.Crouch or AvatarAnimState.Kneel && !known && a.AnimState != want;
                SetActorState(a, want, scale);
                // Whoever lies or sits there already has not just gone down.
                if (settled) foreach (var ap in a.AnimPlayers) if (ap.CurrentClip is { } fall && ap.Player.GetAnimation(fall) is { LoopMode: Godot.Animation.LoopModeEnum.None } clip) ap.Player.Seek(clip.Length, true);
                if (a.Shot != null) a.Shot.FullBody = want == AvatarAnimState.Idle && a.Mount == null;
            }
        }
        if (_target is { IsAlive: false }) SetTarget(null);
        else if (_target != null || _playerTarget != null) UpdateMarker();
    }
}
