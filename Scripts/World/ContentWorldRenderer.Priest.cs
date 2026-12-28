using CampCheck.Game.Items;
using CampCheck.Player;
using CampCheck.Shared;
using Godot;

namespace CampCheck.World;

public partial class ContentWorldRenderer
{
    // Robe of Discord is armor material 11 (clk05 textures). Staff of Discord is item model IT29.
    private const string DiscordRobe = "clk05";
    private const string DiscordStaff = "it29";

    /// <summary>
    /// Dress the plain human in the Robe and Staff of Discord. The extractor stores the robe
    /// geometry in hum_00.gltf beside the ordinary body, on the same skeleton but without a head.
    /// </summary>
    private void DressPriest(Actor actor)
    {
        if (string.IsNullOrWhiteSpace(_assetsRoot)) return;
        try
        {
            WearRobe(actor);
            var visual = new WeaponVisualDef { ModelKey="staff_of_discord", EqModelCode=DiscordStaff, Style="staff", LengthMeters=1.8f, IsTwoHanded=true };
            var staff = EqWeaponModels.TryLoad(_assetsRoot, visual, null, out _, out _, out string error);
            if (staff == null) GD.PushWarning("EverQuest: Staff of Discord unavailable: "+error);
            else if (EqWeaponModels.AttachToBone(actor.Model, staff, EqWeaponModels.MainHandBone) == null) staff.Free();
        }
        catch (Exception ex) { GD.PushWarning("EverQuest: could not dress the Priest of Discord: "+ex.Message); }
    }

    private static void WearRobe(Actor actor)
    {
        string folder = Path.GetDirectoryName(actor.Template.SourcePath)!;
        string source = Path.Combine(folder,"hum_00.gltf");
        if (!File.Exists(source)) return;
        var body = NearMobTemplate.FindAll<MeshInstance3D>(actor.Model).FirstOrDefault(m=>m.Mesh!=null && m.Skin!=null);
        if (body == null) return;
        var scene = EqGltfLoader.LoadScene(source,0,null,null,out string error);
        if (scene == null) { GD.PushWarning("EverQuest: robe model unavailable: "+error); return; }
        try
        {
            var cut = NearMobTemplate.FindAll<MeshInstance3D>(scene).FirstOrDefault(m=>m.Mesh!=null && m.Skin!=null);
            if (cut == null) return;
            static bool IsRobe(string file) => file.StartsWith("clk",StringComparison.OrdinalIgnoreCase);
            // Robe panels sit exactly on the torso, arms and legs. Keep only what shows outside the cloth.
            static bool IsExposed(string file) => file.StartsWith("humhe",StringComparison.OrdinalIgnoreCase) ||
                file.StartsWith("humhn",StringComparison.OrdinalIgnoreCase) || file.Equals("humft0002.png",StringComparison.OrdinalIgnoreCase);
            var cloth = PickSurfaces(cut,IsRobe);
            if (cloth.Mesh.GetSurfaceCount() == 0) return;
            for (int i=0;i<cloth.Materials.Count;i++)
            {
                if (cloth.Materials[i] is not BaseMaterial3D original) continue;
                string file = Path.GetFileName(original.GetMeta("body_image").AsString());
                string path = Path.Combine(folder,"Textures",DiscordRobe+file[5..]);
                if (!File.Exists(path)) continue;
                if (WorldTextures.Load(path) is not { } image) continue;
                image.GenerateMipmaps();
                var material = (BaseMaterial3D)original.Duplicate();
                material.AlbedoTexture = EngineWork.Texture(image);
                WorldTextures.Follow(material.AlbedoTexture,()=>WorldTextures.Load(path),body:true);
                material.SetMeta("body_image",path);
                cloth.Materials[i] = material;
            }
            var robe = new MeshInstance3D { Name="RobeOfDiscord", Mesh=cloth.Mesh, Skin=cut.Skin, Transform=body.Transform };
            body.GetParent().AddChild(robe);
            robe.Skeleton = body.Skeleton;
            for (int i=0;i<cloth.Materials.Count;i++) robe.SetSurfaceOverrideMaterial(i,cloth.Materials[i]);

            var exposed = PickSurfaces(body,IsExposed);
            body.Mesh = exposed.Mesh;
            for (int i=0;i<exposed.Materials.Count;i++) body.SetSurfaceOverrideMaterial(i,exposed.Materials[i]);
        }
        finally { scene.Free(); }
    }

    // Template meshes are shared between actors, so build a separate mesh.
    private static (ArrayMesh Mesh, List<Material?> Materials) PickSurfaces(MeshInstance3D part, Func<string,bool> keep)
    {
        var mesh = new ArrayMesh();
        var materials = new List<Material?>();
        for (int i=0;i<part.Mesh.GetSurfaceCount();i++)
        {
            var material = part.GetActiveMaterial(i);
            if (material == null || !material.HasMeta("body_image") ||
                !keep(Path.GetFileName(material.GetMeta("body_image").AsString()))) continue;
            using var arrays = part.Mesh.SurfaceGetArrays(i);
            mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles,arrays);
            materials.Add(material);
        }
        return (mesh,materials);
    }

    internal bool HoldsItem(string id, string code) => NearMobTemplate.FindAll<BoneAttachment3D>(_actors[id].Model)
        .Any(a=>a.GetChildren().Any(c=>c.HasMeta("eq_code") && c.GetMeta("eq_code").AsString().Equals(code,StringComparison.OrdinalIgnoreCase)));

    /// <summary>Lowest point of the posed body relative to the spawn's feet, in metres.</summary>
    internal float? LowestPoint(string id)
    {
        var model = _actors[id].Model;
        return NearMobTemplate.SkinBounds(model,null) is {} box ? model.Position.Y + box.Position.Y*model.Scale.Y : null;
    }
}
