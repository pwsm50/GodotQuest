using CampCheck.Shared;
using Godot;
using NumVec3 = System.Numerics.Vector3;

namespace CampCheck.World;

/// <summary>
/// Renders the simulation mobs. The nearest N mobs are individual skinned scenes (Skeleton3D +
/// AnimationPlayer, engine skinning). All remaining mobs share one MultiMesh per far-LOD material surface;
/// their motion is procedural in Shaders/mob_far.gdshader. The MultiMesh always owns every slot, and near
/// slots are parked below the world so no instance buffer reallocation is needed.
/// </summary>
public partial class MobManager : Node3D
{
    private const float MotionInterval = 1f / 30f;
    private const float NearRecheckInterval = 0.2f;
    private const float HiddenY = -5000f;

    private readonly MobSimulation _sim;
    private readonly CameraRig _camera;
    private readonly MobMeta _mobMeta;
    private readonly NearMobTemplate _template;
    private readonly int _nearLimit;
    private readonly float _nearDistance;
    private readonly float _nearScale;
    private readonly float _nearYOffset;
    private readonly float[] _bobAmplitude;
    private readonly Dictionary<int, NearActor> _actors = new();
    private readonly List<(float DistSq, int Index)> _scratch = new();
    private readonly Random _rng = new(4242);

    private MultiMesh? _multiMesh;
    private MultiMeshInstance3D? _multiMeshNode;
    private double _motionAccum;
    private double _recheckAccum;

    public int TotalMobs => _sim.Count;
    public int NearCount => _actors.Count;
    public int FarCount => _sim.Count - _actors.Count;
    public int NearLimit => _nearLimit;
    public int FarInstanceCount => _multiMesh?.InstanceCount ?? 0;
    public int FarSurfaceCount => _multiMesh?.Mesh?.GetSurfaceCount() ?? 0;
    public bool HasMultiMesh => _multiMeshNode != null;
    public int NearSpawnTotal { get; private set; }
    public float NearScale => _nearScale;
    public float TemplateRestHeight => _template.RestHeight;
    public float NearTargetHeightMeters { get; private set; }
    public int NearAnimationCount
    {
        get
        {
            int n = 0;
            foreach (NearActor actor in _actors.Values)
                if (actor.Players.Count > 0) n++;
            return n;
        }
    }

    private sealed class NearActor
    {
        public int MobIndex;
        public Node3D Holder = null!;
        public List<AnimationPlayer> Players = new();
        public AvatarAnimState State = AvatarAnimState.Idle;
        public float OneShotRemaining;
        public bool Dead;
    }

    public MobManager(MobSimulation sim, CmdLineOptions opts, CameraRig camera, ZoneCacheMeta meta,
        ArrayMesh farMesh, NearMobTemplate template)
    {
        Name = "Mobs";
        _sim = sim;
        _camera = camera;
        _mobMeta = meta.Mob;
        _template = template;
        _nearLimit = opts.NearLimit;
        _nearDistance = opts.NearDistance;
        _bobAmplitude = new float[sim.Count];

        // Normalize the near template from its imported rest-pose bounds to the EQ race height in meters.
        // Never force every mob to 1.8 m: Human is 2.16 m, Wood Elf 1.80 m, Ogre 3.24 m, Gnome 1.08 m.
        // Known races ignore a stale cached HeightMeters; the converter bakes the far LOD with the same table.
        NearTargetHeightMeters = EqRaceHeights.ResolveHeightMeters(_mobMeta.Code, _mobMeta.Name, _mobMeta.HeightMeters, out string heightSource);
        _nearScale = _template.RestHeight > 1e-3f ? NearTargetHeightMeters / _template.RestHeight : EqRaceHeights.CharacterMetersPerFoot;
        _nearYOffset = _template.RestHeight > 1e-3f
            ? -_template.RestMinY * _nearScale
            : -_mobMeta.MinYSourceUnits * _nearScale;
        GD.Print($"Camp Check: near mob '{_mobMeta.Code}' imported rest height {_template.RestHeight:0.000} -> near scale {_nearScale:0.0000} " +
                 $"(target {NearTargetHeightMeters:0.00} m: {heightSource}; cached height {_mobMeta.HeightMeters:0.00} m; " +
                 $"zone unitScale {meta.UnitScale:0.0000}; far LOD height {_mobMeta.HeightMeters:0.00} m)");
        if (MathF.Abs(meta.UnitScale - EqRaceHeights.ZoneMetersPerSceneUnit) > 0.05f)
            GD.PushWarning($"Camp Check: zone cache unitScale {meta.UnitScale:0.0000} is not the canonical " +
                           $"{EqRaceHeights.ZoneMetersPerSceneUnit:0.0000} m per scene unit (0.3048 m/EQ foot x 10). " +
                           "Re-bake with the converter so the zone is not too small next to character models.");

        // Gameplay sessions run without the benchmark stress-mob field (sim.Count == 0): no MultiMesh is built.
        if (sim.Count > 0)
        {
            _multiMesh = new MultiMesh
            {
                TransformFormat = MultiMesh.TransformFormatEnum.Transform3D,
                UseCustomData = true,
                Mesh = farMesh,
                InstanceCount = sim.Count,
            };
            _multiMeshNode = new MultiMeshInstance3D
            {
                Name = "FarMobs",
                Multimesh = _multiMesh,
                CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
                CustomAabb = ComputeFieldAabb(sim),
            };
            AddChild(_multiMeshNode);

            for (int i = 0; i < sim.Count; i++)
            {
                _bobAmplitude[i] = 0.06f + (float)_rng.NextDouble() * 0.10f;
                // Custom data: x = phase offset, y = unused, z = bob amplitude, w = unused.
                _multiMesh.SetInstanceCustomData(i, new Color(sim.Mobs[i].Phase, 0f, _bobAmplitude[i], 0f));
            }
        }

        UpdateFarTransforms();
        RecheckNear(force: true);
        UpdateNearTransforms();
        UpdateFarTransforms();
    }

    private static Aabb ComputeFieldAabb(MobSimulation sim)
    {
        if (sim.Count == 0) return new Aabb();
        float minX = float.MaxValue, minY = float.MaxValue, minZ = float.MaxValue;
        float maxX = float.MinValue, maxY = float.MinValue, maxZ = float.MinValue;
        foreach (var m in sim.Mobs)
        {
            Vector3 p = ToGodot(m.Position);
            minX = MathF.Min(minX, p.X - 3f); maxX = MathF.Max(maxX, p.X + 3f);
            minY = MathF.Min(minY, p.Y - 1f); maxY = MathF.Max(maxY, p.Y + 3.5f);
            minZ = MathF.Min(minZ, p.Z - 3f); maxZ = MathF.Max(maxZ, p.Z + 3f);
        }
        return new Aabb(new Vector3(minX, minY, minZ), new Vector3(maxX - minX, maxY - minY, maxZ - minZ));
    }

    /// <summary>Called by WorldSession after simulation ticks and every frame.</summary>
    public void Advance(double delta)
    {
        UpdateNearAnimations((float)delta);
        _motionAccum += delta;
        _recheckAccum += delta;
        bool changed = false;
        if (_recheckAccum >= NearRecheckInterval)
        {
            _recheckAccum = 0;
            changed = RecheckNear(force: false);
        }
        if (_motionAccum >= MotionInterval || changed)
        {
            _motionAccum = 0;
            UpdateNearTransforms();
            UpdateFarTransforms();
        }
    }

    /// <summary>Immediately syncs all instance transforms (used by self-test and after load).</summary>
    public void SyncNow()
    {
        UpdateNearTransforms();
        UpdateFarTransforms();
    }

    private bool RecheckNear(bool force)
    {
        if (_nearLimit <= 0)
        {
            if (_actors.Count == 0) return false;
            ClearActors();
            return true;
        }

        Vector3 camPos = _camera.Camera.GlobalPosition;
        float maxDistSq = _nearDistance * _nearDistance;
        _scratch.Clear();
        for (int i = 0; i < _sim.Count; i++)
        {
            Vector3 p = ToGodot(_sim.Mobs[i].Position);
            float d = p.DistanceSquaredTo(camPos);
            if (d <= maxDistSq) _scratch.Add((d, i));
        }
        _scratch.Sort(static (a, b) => a.DistSq.CompareTo(b.DistSq));
        int wantedCount = Math.Min(_nearLimit, _scratch.Count);
        var desired = new HashSet<int>(wantedCount);
        for (int i = 0; i < wantedCount; i++) desired.Add(_scratch[i].Index);

        bool changed = false;
        if (!force && desired.Count == _actors.Count)
        {
            bool same = true;
            foreach (int id in desired)
                if (!_actors.ContainsKey(id)) { same = false; break; }
            if (same) return false;
        }

        var remove = new List<int>();
        foreach (int id in _actors.Keys)
            if (!desired.Contains(id)) remove.Add(id);
        foreach (int id in remove)
        {
            NearActor actor = _actors[id];
            actor.Holder.Visible = false;
            actor.Holder.QueueFree();
            _actors.Remove(id);
            changed = true;
        }
        foreach (int id in desired)
        {
            if (_actors.ContainsKey(id)) continue;
            _actors[id] = SpawnNearActor(id);
            changed = true;
        }
        return changed;
    }

    private void ClearActors()
    {
        foreach (NearActor actor in _actors.Values)
        {
            actor.Holder.Visible = false;
            actor.Holder.QueueFree();
        }
        _actors.Clear();
    }

    private NearActor SpawnNearActor(int mobIndex)
    {
        var holder = new Node3D { Name = $"NearMob_{mobIndex}" };
        var modelRoot = new Node3D
        {
            Name = "Model",
            Scale = Vector3.One * _nearScale,
            Position = new Vector3(0f, _nearYOffset, 0f),
        };
        Node instance = _template.Template.Duplicate();
        modelRoot.AddChild(instance);
        holder.AddChild(modelRoot);
        AddChild(holder);

        var actor = new NearActor { MobIndex = mobIndex, Holder = holder };
        SimulationMob mob = _sim.Mobs[mobIndex];
        holder.Position = ToGodot(mob.Position);
        holder.Rotation = new Vector3(0f, mob.Yaw, 0f);
        float speedScale = 0.86f + (float)_rng.NextDouble() * 0.28f;

        foreach (AnimationPlayer player in NearMobTemplate.FindAll<AnimationPlayer>(instance))
        {
            string? anim = NearMobTemplate.PickClip(player, AvatarAnimState.Idle, out double length);
            anim ??= NearMobTemplate.PickAnimationForPlayer(player, _template.AnimationName, out length);
            if (anim == null) continue;
            NearMobTemplate.ConfigureClip(player, anim, loop: true);
            player.SpeedScale = speedScale;
            player.Play(anim);
            if (length > 0.01) player.Seek(((mobIndex * 0.37 + mob.Phase * 0.2) % 1.0) * length, true);
            actor.Players.Add(player);
        }
        _template.FitStandingPose(modelRoot, sole => modelRoot.Position = Vector3.Down * (sole * _nearScale));
        actor.State = AvatarAnimState.Idle;
        NearSpawnTotal++;
        return actor;
    }

    private void UpdateNearTransforms()
    {
        foreach (NearActor actor in _actors.Values)
        {
            SimulationMob mob = _sim.Mobs[actor.MobIndex];
            actor.Holder.Position = ToGodot(mob.Position);
            actor.Holder.Rotation = new Vector3(0f, mob.Yaw, 0f);
        }
    }

    private void UpdateFarTransforms()
    {
        if (_multiMesh == null) return;
        var hidden = new Transform3D(Basis.Identity, new Vector3(0f, HiddenY, 0f));
        for (int i = 0; i < _sim.Count; i++)
        {
            if (_actors.ContainsKey(i))
            {
                _multiMesh.SetInstanceTransform(i, hidden);
                continue;
            }
            SimulationMob mob = _sim.Mobs[i];
            Vector3 pos = ToGodot(mob.Position);
            var basis = Basis.FromEuler(new Vector3(0f, mob.Yaw, 0f));
            _multiMesh.SetInstanceTransform(i, new Transform3D(basis, pos));
        }
    }

    private void UpdateNearAnimations(float dt)
    {
        if (dt <= 0f || _actors.Count == 0) return;
        foreach (NearActor actor in _actors.Values)
        {
            if (actor.Dead || actor.OneShotRemaining <= 0f) continue;
            actor.OneShotRemaining -= dt;
            if (actor.OneShotRemaining > 0f) continue;
            actor.OneShotRemaining = 0f;
            if (actor.State is AvatarAnimState.Attack or AvatarAnimState.Ranged or AvatarAnimState.Damage or AvatarAnimState.Jump or AvatarAnimState.Fall)
                SetMobAnimation(actor.MobIndex, AvatarAnimState.Idle, oneShot: false);
        }
    }

    /// <summary>
    /// Drive a near actor's animation (attack, hit, death, idle, ...). Missing clips fall back to Idle.
    /// One-shot states return to Idle after their clip length; death holds its final pose.
    /// </summary>
    public bool SetMobAnimation(int mobIndex, AvatarAnimState state, bool oneShot = false)
    {
        if (!_actors.TryGetValue(mobIndex, out NearActor? actor)) return false;
        if (actor.Dead && state != AvatarAnimState.Death) return false;
        bool isOneShot = oneShot || NearMobTemplate.IsOneShotState(state);
        if (state == AvatarAnimState.Death) { actor.Dead = true; actor.OneShotRemaining = 0f; }
        else if (actor.State == state && actor.OneShotRemaining > 0f) return true;

        double maxLength = 0;
        bool playedAny = false;
        foreach (AnimationPlayer player in actor.Players)
        {
            string? clip = NearMobTemplate.PickClip(player, state, out double length);
            if (clip == null && state != AvatarAnimState.Idle)
            {
                clip = NearMobTemplate.PickClip(player, AvatarAnimState.Idle, out length);
                if (clip != null) { state = AvatarAnimState.Idle; isOneShot = false; }
            }
            if (clip == null) continue;
            double clipLength = NearMobTemplate.ConfigureClip(player, clip, loop: !isOneShot && state != AvatarAnimState.Death);
            player.Play(clip, 0.1);
            if (clipLength > maxLength) maxLength = clipLength;
            playedAny = true;
        }
        if (!playedAny) return false;
        actor.State = state;
        actor.OneShotRemaining = isOneShot && state != AvatarAnimState.Idle && state != AvatarAnimState.Death
            ? (float)Math.Clamp(maxLength > 0.01 ? maxLength : 0.5, 0.08, 8.0)
            : 0f;
        return true;
    }

    public bool PlayMobAttack(int mobIndex) => SetMobAnimation(mobIndex, AvatarAnimState.Attack, oneShot: true);
    public bool PlayMobDamage(int mobIndex) => SetMobAnimation(mobIndex, AvatarAnimState.Damage, oneShot: true);
    public bool PlayMobDeath(int mobIndex) => SetMobAnimation(mobIndex, AvatarAnimState.Death, oneShot: true);
    public bool ResetMobAnimation(int mobIndex) => !_actors.TryGetValue(mobIndex, out NearActor? actor) || actor.Dead
        ? false
        : SetMobAnimation(mobIndex, AvatarAnimState.Idle, oneShot: false);

    public AvatarAnimState GetMobAnimation(int mobIndex)
        => _actors.TryGetValue(mobIndex, out NearActor? actor) ? actor.State : AvatarAnimState.Idle;

    public bool IsMobNear(int mobIndex) => _actors.ContainsKey(mobIndex);

    public override void _ExitTree()
    {
        // The template scene is never added to the tree; free it explicitly so exit is leak-free.
        if (IsInstanceValid(_template.Template)) _template.Template.Free();
    }

    private static Vector3 ToGodot(NumVec3 v) => new(v.X, v.Y, v.Z);
}
