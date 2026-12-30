using CampCheck.Game.Content;
using Godot;

namespace CampCheck.World;

/// <summary>
/// The body of Kerafyrm, the Sleeper. EverQuest's file marks every part of this model as added light, so that whatever is dark in its pictures
/// was a hole: half of the wings, most of the belly. Beside those pictures lie the same ones without holes, which are used now.
/// Aerin`Dar in the Plane of Valor has the same body. The Sleeper alone shines on top of it.
/// </summary>
internal static class SleeperLook
{
    private const string Body = "pri";

    internal static bool Is(NpcDef npc) => npc.NpcTypeId == TombMagic.Sleeper && npc.ModelCode.Trim().Equals(Body, StringComparison.OrdinalIgnoreCase);

    /// <summary>His script puts another dragon called Kerafyrm in his place when he wakes.</summary>
    internal static bool IsAsleep(NpcDef npc) => npc.Name.Contains("Sleeper", StringComparison.OrdinalIgnoreCase);

    /// <summary>Gives the body its whole pictures. Called for every model, also for one that was saved to disk with holes.</summary>
    internal static void Mend(Node root, string code)
    {
        if (!code.Equals(Body, StringComparison.OrdinalIgnoreCase)) return;
        var whole = new Dictionary<string, ImageTexture?>();
        foreach (var (material, file) in WorldTextures.Materials(root).ToArray())
        {
            if (!file.EndsWith("_ta.png", StringComparison.OrdinalIgnoreCase)) continue;
            string solid = file[..^7] + ".png";
            if (!whole.TryGetValue(solid, out var picture))
            {
                using var image = WorldTextures.Load(solid);
                image?.GenerateMipmaps();
                whole[solid] = picture = image == null ? null : ImageTexture.CreateFromImage(image);
            }
            // Without the other picture the old one is drawn solid. It keeps its colors where it is clear.
            if (picture != null)
            {
                material.AlbedoTexture = picture;
                material.SetMeta("body_image", solid);
            }
            material.Transparency = BaseMaterial3D.TransparencyEnum.Disabled;
            material.BlendMode = BaseMaterial3D.BlendModeEnum.Mix;
            material.DepthDrawMode = BaseMaterial3D.DepthDrawModeEnum.OpaqueOnly;
            material.CullMode = BaseMaterial3D.CullModeEnum.Disabled; // the wings are a single sheet
        }
    }

    private static readonly List<WeakReference<ShaderMaterial>> Shown = new();

    /// <summary>Makes his scales shimmer. The model is his alone: nobody else in the world shares it.</summary>
    internal static void Shine(Node root, bool asleep)
    {
        var made = new Dictionary<BaseMaterial3D, ShaderMaterial>();
        foreach (var part in NearMobTemplate.FindAll<MeshInstance3D>(root))
            for (int i = 0; part.Mesh != null && i < part.Mesh.GetSurfaceCount(); i++)
            {
                if (part.GetActiveMaterial(i) is not BaseMaterial3D { AlbedoTexture: { } painted } own) continue;
                if (!made.TryGetValue(own, out var look))
                {
                    string file = own.HasMeta("body_image") ? Path.GetFileNameWithoutExtension(own.GetMeta("body_image").AsString()).ToLowerInvariant() : "";
                    made[own] = look = TombMagic.Look("ward_scales");
                    look.SetShaderParameter("painted", painted);
                    look.SetShaderParameter("wing", file == "prihn0001" ? 1f : 0f);
                    look.SetShaderParameter("plain", file is "prift0002" or "prihe0002" or "prihe0003" or "prihe0004" or "prihe0005" or "prihe0006" or "prihn0002" ? 1f : 0f);
                    look.SetShaderParameter("awake", asleep ? 0f : 1f);
                    if (own.HasMeta("body_image")) look.SetMeta("body_image", own.GetMeta("body_image"));
                    lock (Shown) Shown.Add(new(look));
                }
                part.SetSurfaceOverrideMaterial(i, look);
            }
    }

    /// <summary>Once a frame, from whoever keeps the breath of the tomb.</summary>
    internal static void Breathe(float breath)
    {
        lock (Shown)
            for (int i = Shown.Count - 1; i >= 0; i--)
                if (Shown[i].TryGetTarget(out var look) && GodotObject.IsInstanceValid(look)) look.SetShaderParameter("breath", breath);
                else Shown.RemoveAt(i);
    }
}
