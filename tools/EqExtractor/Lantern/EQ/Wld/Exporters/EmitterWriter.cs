using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json.Nodes;
using GlmSharp;
using LanternExtractor.EQ.Wld.Fragments;

namespace LanternExtractor.EQ.Wld.Exporters
{
    /// <summary>
    /// Camp Check addition: writes where the objects of a zone give off particles, such as the flames of torches in the later zones,
    /// to "zone_emitters.json" next to its glTF and in the same units.
    /// </summary>
    internal static class EmitterWriter
    {
        public static IEnumerable<JsonObject> Of(SkeletonHierarchy skeleton, ObjectInstance instance)
        {
            for (int i = 0; i < skeleton.Skeleton.Count; i++)
            {
                if (skeleton.Skeleton[i].ParticleCloud is not { } cloud) continue;
                var bone = skeleton.GetBoneMatrix(i, "pos", 0, false);
                var at = GltfWriter.PlaceOf(instance, (bone * new vec4(0, 0, 0, 1)).xyz);
                yield return new JsonObject
                {
                    ["on"] = instance.ObjectName,
                    ["at"] = new JsonArray(at.X, at.Y, at.Z),
                    ["pictures"] = new JsonArray(cloud.Pictures.Select(p => (JsonNode)p).ToArray()),
                    ["size"] = instance.Scale.y,
                    ["movement"] = cloud.Movement, ["particles"] = cloud.Particles, ["radius"] = cloud.Radius, ["angle"] = cloud.Angle,
                    ["life"] = cloud.LifeMs, ["speed"] = cloud.Speed, ["direction"] = new JsonArray(cloud.Direction.Select(d => (JsonNode)d).ToArray()),
                    ["rate"] = cloud.Rate, ["scale"] = cloud.Scale, ["tint"] = new JsonArray(cloud.Tint.Select(t => (JsonNode)(int)t).ToArray()),
                };
            }
        }

        public static void Write(List<JsonObject> emitters, string gltf)
        {
            string file = Path.Combine(Path.GetDirectoryName(gltf) ?? "", Path.GetFileNameWithoutExtension(gltf) + "_emitters.json");
            if (emitters.Count == 0) { File.Delete(file); return; }
            File.WriteAllText(file, "[\n" + string.Join(",\n", emitters.Select(e => e.ToJsonString())) + "\n]\n");
        }
    }
}
