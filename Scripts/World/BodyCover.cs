using System.Runtime.CompilerServices;
using Godot;

namespace CampCheck.World;

/// <summary>
/// A look that covers one player's body, gear and mount for a while: it swaps their materials for its own and gives them back afterwards.
/// Only one covers a body at a time. docs/reference/ghost-look.md
/// </summary>
internal abstract class BodyCover
{
    protected const float LookAgainSeconds = .1f;

    private readonly record struct Swap(MeshInstance3D Mesh, int Surface, Material? Before, ShaderMaterial Over);

    /// <summary>Which look covers a mesh now. Armor is also put on by other threads, on bodies that no look covers yet.</summary>
    private static readonly ConditionalWeakTable<MeshInstance3D, BodyCover> Covered = new();

    private readonly List<Swap> _swaps = new();
    protected Node3D? Body { get; set; }

    /// <summary>What goes over a material, or null where it stays.</summary>
    protected abstract ShaderMaterial? Over(MeshInstance3D mesh, Material own);

    /// <summary>
    /// Gives a body its own materials back while its armor changes, which reads and remembers them. Pass the result to
    /// <see cref="Cover(BodyCover)"/> afterwards.
    /// </summary>
    internal static BodyCover? Lift(Node root)
    {
        foreach (var mesh in NearMobTemplate.FindAll<MeshInstance3D>(root))
            if (Covered.TryGetValue(mesh, out var look)) { look.Uncover(); return look; }
        return null;
    }

    internal static void Cover(BodyCover? look) => look?.Cover();

    protected virtual void Uncover()
    {
        foreach (var (mesh, surface, before, over) in _swaps)
        {
            Covered.Remove(mesh);
            if (!GodotObject.IsInstanceValid(mesh)) continue;
            // Somebody else may have put another material there.
            if (surface < 0) { if (mesh.MaterialOverride == over) mesh.MaterialOverride = before; }
            else if (mesh.Mesh != null && surface < mesh.Mesh.GetSurfaceCount() && mesh.GetSurfaceOverrideMaterial(surface) == over) mesh.SetSurfaceOverrideMaterial(surface, before);
        }
        _swaps.Clear();
    }

    protected void Cover()
    {
        if (Body == null || !GodotObject.IsInstanceValid(Body)) return;
        _swaps.RemoveAll(s => !GodotObject.IsInstanceValid(s.Mesh));
        foreach (var mesh in NearMobTemplate.FindAll<MeshInstance3D>(Body))
        {
            if (mesh.Mesh == null) continue;
            if (mesh.MaterialOverride is { } whole)
            {
                if (Over(mesh, whole) is { } over) { Remember(mesh, -1, whole, over); mesh.MaterialOverride = over; }
                continue;
            }
            for (int i = 0; i < mesh.Mesh.GetSurfaceCount(); i++)
                if (mesh.GetActiveMaterial(i) is { } own && Over(mesh, own) is { } over)
                {
                    Remember(mesh, i, mesh.GetSurfaceOverrideMaterial(i), over);
                    mesh.SetSurfaceOverrideMaterial(i, over);
                }
        }
    }

    private void Remember(MeshInstance3D mesh, int surface, Material? before, ShaderMaterial over)
    {
        _swaps.RemoveAll(s => s.Mesh == mesh && s.Surface == surface);
        _swaps.Add(new(mesh, surface, before, over));
        Covered.AddOrUpdate(mesh, this);
    }

    /// <summary>Not what is see-through already, such as the parts of a body that a robe hides, and not glows.</summary>
    protected static bool IsSolid(BaseMaterial3D own)
        => own.Transparency != BaseMaterial3D.TransparencyEnum.Alpha && own.BlendMode == BaseMaterial3D.BlendModeEnum.Mix && own.AlbedoColor.A > 0f;

    /// <summary>The same for flat things that are seen from behind as well.</summary>
    protected static Shader BothSides(Shader one) => new() { Code = one.Code.Replace("cull_back", "cull_disabled") };

    /// <summary>The picture and color of a material, and which body part and which armor it is, for everybody who asks.</summary>
    protected static void Paint(ShaderMaterial over, BaseMaterial3D own)
    {
        over.SetShaderParameter("skin", own.AlbedoTexture);
        over.SetShaderParameter("tint", own.AlbedoColor);
        over.SetShaderParameter("cutout", own.Transparency == BaseMaterial3D.TransparencyEnum.AlphaScissor ? own.AlphaScissorThreshold : 0f);
        foreach (var name in own.GetMetaList()) over.SetMeta(name, own.GetMeta(name));
    }
}
