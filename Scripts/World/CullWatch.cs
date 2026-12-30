using CampCheck.Player;
using Godot;

namespace CampCheck.World;

/// <summary>
/// Works out what a camera leaves out, by the same rule and the same boxes as Godot: a piece is skipped when its box lies
/// outside of one side of the view, or when it is beyond the distance at which it still shows. Godot itself does not tell.
/// Only for the debug camera, see docs/reference/detached-camera.md.
/// </summary>
internal sealed class CullWatch
{
    internal enum Kind { Zone, Bodies, Other }

    internal sealed class Piece
    {
        internal required GeometryInstance3D Node { get; init; }
        internal required Rid Rid { get; init; }
        /// <summary>Walls are in front of it.</summary>
        internal bool Walled;
        internal required Kind Kind { get; init; }
        internal int Triangles;
        internal bool Seen = true, Marked, Still;
        internal Aabb Box;
    }

    private readonly Dictionary<ulong, Piece> _pieces = new();
    private readonly Dictionary<Mesh, (Aabb Whole, (int Bone, Aabb Box)[] Bones)> _skins = new();
    private readonly List<ulong> _gone = new();

    internal IReadOnlyCollection<Piece> Pieces => _pieces.Values;

    /// <summary>Everything that Godot could draw in this world now. Whatever is switched off is not among it.</summary>
    /// <param name="mask">The layers that the camera sees.</param>
    /// <param name="left">Told of each piece that is gone or switched off.</param>
    internal void Gather(World3D world, uint mask, Predicate<GeometryInstance3D> leaveOut, Action<Piece>? left = null)
    {
        foreach (long id in RenderingServer.InstancesCullAabb(new Aabb(Vector3.One * -2e5f, Vector3.One * 4e5f), world.Scenario))
        {
            if (_pieces.ContainsKey((ulong)id) || GodotObject.InstanceFromId((ulong)id) is not GeometryInstance3D node) continue;
            if (!Counts(node, mask) || leaveOut(node)) continue;
            var kind = KindOf(node);
            _pieces[(ulong)id] = new Piece
            {
                Node = node, Rid = node.GetInstance(), Kind = kind, Still = kind == Kind.Zone,
                Triangles = kind == Kind.Zone && node is MeshInstance3D { Mesh: ArrayMesh mesh } ? Enumerable.Range(0, mesh.GetSurfaceCount()).Sum(s => mesh.SurfaceGetArrayIndexLen(s) / 3) : 0,
            };
        }
        _gone.Clear();
        foreach (var (id, piece) in _pieces)
            if (!GodotObject.IsInstanceValid(piece.Node) || !piece.Node.IsInsideTree() || !piece.Node.IsVisibleInTree() || !Counts(piece.Node, mask)) _gone.Add(id);
        foreach (ulong id in _gone)
        {
            _pieces.Remove(id, out var piece);
            left?.Invoke(piece!);
        }
    }

    internal void Clear() => _pieces.Clear();

    // What only throws a shadow is never drawn itself.
    private static bool Counts(GeometryInstance3D node, uint mask)
        => (node.Layers & (mask | WallCulling.HiddenLayer)) != 0 && node.CastShadow != GeometryInstance3D.ShadowCastingSetting.ShadowsOnly && node is not MeshInstance3D { Mesh: null };

    private static Kind KindOf(Node node)
    {
        for (Node? up = node; up != null; up = up.GetParent())
            switch (up)
            {
                case ZoneRenderer: return Kind.Zone;
                case ContentWorldRenderer or PlayerController or MobManager: return Kind.Bodies;
            }
        return Kind.Other;
    }

    /// <summary>Decides for each piece whether this camera draws it.</summary>
    internal void Judge(Camera3D camera)
    {
        var sides = camera.GetFrustum();
        var planes = new Plane[sides.Count];
        sides.CopyTo(planes, 0);
        var eye = camera.GlobalPosition;
        foreach (var piece in _pieces.Values)
        {
            if (!GodotObject.IsInstanceValid(piece.Node)) continue;
            if (!piece.Still || piece.Box.Size == Vector3.Zero) piece.Box = BoxOf(piece.Node);
            piece.Walled = piece.Node.Layers == WallCulling.HiddenLayer;
            piece.Seen = !piece.Walled && Touches(planes, piece.Box) && InRange(piece.Node, piece.Box, eye);
        }
    }

    /// <summary>Godot's own test: the corner of the box that reaches furthest inward has to be within each side.</summary>
    internal static bool Touches(Plane[] planes, Aabb box)
    {
        Vector3 low = box.Position, high = box.End;
        foreach (var plane in planes)
        {
            var n = plane.Normal;
            var corner = new Vector3(n.X > 0f ? low.X : high.X, n.Y > 0f ? low.Y : high.Y, n.Z > 0f ? low.Z : high.Z);
            if (plane.DistanceTo(corner) >= 0f) return false;
        }
        return true;
    }

    internal static bool InRange(GeometryInstance3D node, Aabb box, Vector3 eye)
    {
        float from = node.VisibilityRangeBegin, until = node.VisibilityRangeEnd;
        if (from <= 0f && until <= 0f) return true;
        float away = box.GetCenter().DistanceTo(eye);
        return (until <= 0f || away <= until) && (from <= 0f || away >= from);
    }

    /// <summary>The box that Godot tests, in the world. That of a body follows its bones.</summary>
    internal Aabb BoxOf(GeometryInstance3D node)
    {
        Aabb box;
        if (node.CustomAabb.Size != Vector3.Zero) box = node.CustomAabb;
        else if (node is MeshInstance3D { Mesh: { } mesh } body && body.GetSkinReference() is { } skin) box = Bent(mesh, skin, body);
        else if (node is CpuParticles3D { VisibilityAabb: var room } && room.Size != Vector3.Zero) box = room;
        else box = node.GetAabb();
        if (node.ExtraCullMargin > 0f) box = box.Grow(node.ExtraCullMargin);
        return node.GlobalTransform * box;
    }

    /// <summary>Whether drawing has its own thread. Every question to the renderer then waits for that.</summary>
    private static readonly bool Apart = !RenderingServer.IsOnRenderThread();

    private Aabb Bent(Mesh mesh, SkinReference worn, MeshInstance3D body)
    {
        if (!_skins.TryGetValue(mesh, out var skin)) _skins[mesh] = skin = Read(mesh);
        if (Apart && worn.GetSkin() is { } binds && body.GetNodeOrNull<Skeleton3D>(body.Skeleton) is { } bones) return Bent(skin, binds, bones);
        var skeleton = worn.GetSkeleton();
        int count = RenderingServer.SkeletonGetBoneCount(skeleton);
        if (skin.Bones.Length == 0 || count == 0) return skin.Whole;
        Aabb? all = null;
        foreach (var (bone, box) in skin.Bones)
        {
            if (bone >= count) continue;
            var there = RenderingServer.SkeletonBoneGetTransform(skeleton, bone) * box;
            all = all?.Merge(there) ?? there;
        }
        return all ?? skin.Whole;
    }

    /// <summary>From the bones of the scene, which lack only the bend of a swing.</summary>
    private static Aabb Bent((Aabb Whole, (int Bone, Aabb Box)[] Bones) skin, Skin binds, Skeleton3D bones)
    {
        Aabb? all = null;
        int count = binds.GetBindCount();
        foreach (var (bind, box) in skin.Bones)
        {
            if (bind >= count) continue;
            int bone = binds.GetBindName(bind) is { IsEmpty: false } name ? bones.FindBone(name) : binds.GetBindBone(bind);
            if (bone < 0) continue;
            var there = bones.GetBoneGlobalPose(bone) * binds.GetBindPose(bind) * box;
            all = all?.Merge(there) ?? there;
        }
        return all ?? skin.Whole;
    }

    private static (Aabb, (int, Aabb)[]) Read(Mesh mesh)
    {
        var bones = new Dictionary<int, Aabb>();
        if (mesh is ArrayMesh { CustomAabb: var own } && own.Size != Vector3.Zero) return (own, []);
        for (int s = 0; s < mesh.GetSurfaceCount(); s++)
        {
            using var surface = RenderingServer.MeshGetSurface(mesh.GetRid(), s);
            if (!surface.TryGetValue("bone_aabbs", out var boxes)) continue;
            int bone = 0;
            foreach (var box in boxes.AsGodotArray<Aabb>())
            {
                // Bones that move nothing here have a size below zero.
                if (box.Size.X >= 0f) bones[bone] = bones.TryGetValue(bone, out var before) ? before.Merge(box) : box;
                bone++;
            }
        }
        return (mesh.GetAabb(), bones.Select(b => (b.Key, b.Value)).ToArray());
    }
}
