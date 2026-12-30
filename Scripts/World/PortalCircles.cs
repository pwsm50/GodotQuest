using CampCheck.Game.Content;
using CampCheck.Shared;
using Godot;

namespace CampCheck.World;

/// <summary>
/// Violet specks of light that rise in every circle one waits in to be taken away, such as the spires to the Nexus, so that people
/// see it is a portal. They stand where ZoneLines.json has the portal, only while its way is open, and shine brighter the longer
/// somebody waits. Only a picture that each player's game draws. See docs/reference/zone-lines.md.
/// </summary>
internal static class PortalCircles
{
    internal const string Name = "PortalCircles";
    private const float Tall = 9f, Calm = 3.5f, Ready = 9f;
    private const int Motes = 320;
    private static readonly Vector3 Hue = new(.72f, .50f, 1f);

    internal static IEnumerable<Portal> In(string zone) => ZoneExits.Portals.Where(p => p.Zone == zone && !p.AtOnce);

    internal static void Hang(ZoneRenderer zone, string zoneCode, string assetsRoot, float unitScale)
    {
        if (!In(zoneCode).Any() || EqZoneMapper.TryLoad(assetsRoot, zoneCode, unitScale) is not { } mapper) return;
        float unit = mapper.ToWorld(1f, 0f, 0f).DistanceTo(mapper.ToWorld(0f, 0f, 0f));
        var all = new Node3D { Name = Name };
        foreach (var way in In(zoneCode))
        {
            float reach = way.Reach * unit;
            var node = new Node3D { Name = "Circle", Position = mapper.ToWorld(way.At[0], way.At[1], way.At[2]), Visible = ZoneExits.IsOpen(way.Zone, way.To.To) };
            var wind = FireVolumes.Material("updraft");
            wind.SetShaderParameter("tint", new Vector3(.95f, .60f, 1.1f));
            wind.SetShaderParameter("dense", 2.8f);
            node.AddChild(new MeshInstance3D { Name = "Wind", Mesh = FireVolumes.UnitBox(wind), Scale = new Vector3(reach, Tall, reach), CastShadow = GeometryInstance3D.ShadowCastingSetting.Off });
            var motes = new ShaderMaterial { Shader = GD.Load<Shader>("res://Shaders/updraft_motes.gdshader") };
            motes.SetShaderParameter("wide", reach * .95f);
            motes.SetShaderParameter("tall", Tall);
            motes.SetShaderParameter("hue", Hue);
            motes.SetShaderParameter("glow", Calm);
            motes.SetShaderParameter("large", 3.2f);
            motes.SetShaderParameter("seen", 160f);
            // Most of them at the edge, so that one sees where the circle ends.
            motes.SetShaderParameter("middle", .7f);
            motes.SetShaderParameter("spread", 0f);
            node.AddChild(new MeshInstance3D
            {
                Name = "Motes", Mesh = SkyDraft.Specks(motes, Motes), CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
                CustomAabb = new Aabb(new Vector3(-reach, 0f, -reach) * 1.1f, new Vector3(reach * 2.2f, Tall * 1.1f, reach * 2.2f)),
            });
            node.AddChild(new OmniLight3D
            {
                Name = "Glow", Position = Vector3.Up * 2.5f, LightColor = new Color(Hue.X, Hue.Y, Hue.Z), LightEnergy = .5f, OmniRange = reach * 1.4f, ShadowEnabled = false,
                DistanceFadeEnabled = true, DistanceFadeBegin = 90f, DistanceFadeLength = 40f,
            });
            all.AddChild(node);
        }
        zone.AddChild(all);
    }

    /// <summary>Opens and closes them with the way itself, for a server may open an expansion while one is there.</summary>
    /// <param name="waits">The circle that the player waits in, and how much of the wait is over.</param>
    internal static void Show(ZoneRenderer zone, string zoneCode, Portal? waits, float part)
    {
        if (zone.GetNodeOrNull<Node3D>(Name) is not { } all) return;
        int i = 0;
        foreach (var way in In(zoneCode))
        {
            var node = all.GetChild<Node3D>(i++);
            node.Visible = ZoneExits.IsOpen(way.Zone, way.To.To);
            float now = ReferenceEquals(way, waits) ? part : 0f;
            ((ShaderMaterial)((MeshInstance3D)node.GetChild(1)).Mesh.SurfaceGetMaterial(0)).SetShaderParameter("glow", Mathf.Lerp(Calm, Ready, now));
            node.GetChild<OmniLight3D>(2).LightEnergy = Mathf.Lerp(.5f, 1.6f, now);
        }
    }
}
