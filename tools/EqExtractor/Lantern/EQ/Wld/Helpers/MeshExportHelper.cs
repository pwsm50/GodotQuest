using GlmSharp;
using LanternExtractor.EQ.Wld.Fragments;
using System.Collections.Generic;

namespace LanternExtractor.EQ.Wld.Helpers
{
    public static class MeshExportHelper
    {
        /// <summary>
        /// Transforms vertices of mesh for the given animation and frame.
        /// </summary>
        /// <param name="mesh">The mesh that will have vertices shifted</param>
        /// <param name="skeleton">The SkeletonHierarchy that contains the bone transformations</param>
        /// <param name="animName">The name of the animation used for the transform</param>
        /// <param name="frame">The frame of the animation</param>
        /// <param name="singularBoneIndex">The bone index for the mesh when there is a 1:1 relationship</param>
        /// <returns>The original vertex positions</returns>
        public static List<vec3> ShiftMeshVertices(Mesh mesh, SkeletonHierarchy skeleton, bool isCharacterAnimation, 
            string animName, int frame, int singularBoneIndex = -1)
        {
            var originalVertices = new List<vec3>();
            if (!skeleton.Animations.ContainsKey(animName) ||
                mesh.Vertices.Count == 0)
            {
                return originalVertices;
            }

            var animation = skeleton.Animations[animName];
            var tracks = isCharacterAnimation ? animation.TracksCleanedStripped : animation.TracksCleaned;

            if (singularBoneIndex > -1)
            {
                var bone = skeleton.Skeleton[singularBoneIndex].CleanedName;
                // Camp Check patch: the pose of a placed object is in the bone itself. Two bones may share a name.
                if (!tracks.ContainsKey(bone) && (isCharacterAnimation || animName != "pos")) return originalVertices;
                var modelMatrix = skeleton.GetBoneMatrix(singularBoneIndex, animName, frame, isCharacterAnimation);
                originalVertices.AddRange(ShiftMeshVerticesWithIndices(
                    0, mesh.Vertices.Count - 1, mesh, modelMatrix, isCharacterAnimation));

                return originalVertices;
            }

            foreach (var mobVertexPiece in mesh.MobPieces)
            {
                var boneIndex = mobVertexPiece.Key;
                var bone = skeleton.Skeleton[boneIndex].CleanedName;

                if (!tracks.ContainsKey(bone) && (isCharacterAnimation || animName != "pos")) continue;

                var modelMatrix = skeleton.GetBoneMatrix(boneIndex, animName, frame, isCharacterAnimation);

                originalVertices.AddRange(ShiftMeshVerticesWithIndices(
                    mobVertexPiece.Value.Start,
                    mobVertexPiece.Value.Start + mobVertexPiece.Value.Count - 1, 
                    mesh, modelMatrix, isCharacterAnimation));
            }

            return originalVertices;
        }

        /// <summary>
        /// Camp Check patch: calls back with every mesh of a placed object in its resting pose, with the bone it hangs on, or -1 for
        /// one that hangs on the whole skeleton. The lamps of Luclin and the Planes of Power are of the second kind.
        /// </summary>
        public static void InPose(SkeletonHierarchy skeleton, System.Action<Mesh, int> use)
        {
            void One(Mesh mesh, int bone)
            {
                var before = new List<vec3>(mesh.Vertices);
                ShiftMeshVertices(mesh, skeleton, false, "pos", 0, bone);
                use(mesh, bone);
                mesh.Vertices = before;
            }

            for (int i = 0; i < skeleton.Skeleton.Count; i++)
                if (skeleton.Skeleton[i].MeshReference?.Mesh is { } mesh) One(mesh, i);
            foreach (var mesh in skeleton.Meshes) One(mesh, -1);
        }

        private static List<vec3> ShiftMeshVerticesWithIndices(int start, int end, Mesh mesh, mat4 boneMatrix, bool isCharacterAnimation)
        {
            // Camp Check patch: the writer adds the center of the mesh afterward, but the bone has to move that too.
            var center = isCharacterAnimation ? vec3.Zero : mesh.Center;
            var originalVertices = new List<vec3>();
            for (int i = start; i <= end; i++)
            {
                if (i >= mesh.Vertices.Count) break;

                var vertex = mesh.Vertices[i];
                originalVertices.Add(vertex);
                var newVertex = boneMatrix * new vec4(vertex + center, 1f);
                mesh.Vertices[i] = newVertex.xyz - center;
            }
            return originalVertices;
        }
    }
}
