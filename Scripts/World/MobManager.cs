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

        // Normalize the near template from its imported rest-pose bounds to the same height the far LOD
        // uses (converter height in meters). This keeps near and far mobs the same size even if Godot's
        // glTF import applies node/skeleton transforms that differ from the bind-pose positions.
        NearTargetHeightMeters = _mobMeta.HeightMeters > 0.05f ? _mobMeta.HeightMeters : 1.8f;
        _nearScale = _template.RestHeight > 1e-3f ? NearTargetHeightMeters / _template.RestHeight : meta.UnitScale;
        _nearYOffset = _template.RestHeight > 1e-3f
            ? -_template.RestMinY * _nearScale
            : -_mobMeta.MinYSourceUnits * meta.UnitScale;
        GD.Print($"Camp Check: near mob '{_mobMeta.Code}' imported rest height {_template.RestHeight:0.000} -> near scale {_nearScale:0.0000} " +
                 $"(target {NearTargetHeightMeters:0.00} m; zone unitScale {meta.UnitScale:0.0000}; far LOD height {_mobMeta.HeightMeters:0.00} m)");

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

        UpdateFarTransforms();
        RecheckNear(force: true);
        UpdateNearTransforms();
        UpdateFarTransforms();
    }

    private static Aabb ComputeFieldAabb(MobSimulation sim)
    {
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
            string? anim = NearMobTemplate.PickAnimationForPlayer(player, _template.AnimationName, out double length);
            if (anim == null) continue;
            player.SpeedScale = speedScale;
            player.Play(anim);
            if (length > 0.01) player.Seek(((mobIndex * 0.37 + mob.Phase * 0.2) % 1.0) * length, true);
            actor.Players.Add(player);
        }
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

    public bool IsMobNear(int mobIndex) => _actors.ContainsKey(mobIndex);

    public override void _ExitTree()
    {
        // The template scene is never added to the tree; free it explicitly so exit is leak-free.
        if (IsInstanceValid(_template.Template)) _template.Template.Free();
    }

    private static Vector3 ToGodot(NumVec3 v) => new(v.X, v.Y, v.Z);
}
