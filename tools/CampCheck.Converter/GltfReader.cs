using System.Buffers.Binary;
using System.Numerics;
using System.Text;
using System.Text.Json;

namespace CampCheck.Converter;

/// <summary>
/// Minimal glTF 2.0 reader used by the offline converter. Reads external .gltf or .glb, node transforms,
/// triangle primitives, PNG textures, and skin bind-pose vertices. It does not import animations; the
/// runtime uses Godot's GLTFDocument for the near skinned actor.
/// </summary>
internal static class GltfReader
{
    /// <param name="placed">What stands where in a zone. Objects placed too often go to <see cref="GltfContent.Doubled"/>.</param>
    public static GltfContent Read(string path, List<DoubledObjects.Placed>? placed = null)
    {
        byte[] fileBytes = File.ReadAllBytes(path);
        string gltfDir = Path.GetDirectoryName(Path.GetFullPath(path)) ?? ".";
        using var doc = ParseDocument(fileBytes, out byte[]? glbBin, out string jsonText);
        _ = jsonText;
        var reader = new Reader(doc.RootElement, gltfDir, glbBin, fileBytes.Length);
        return reader.ReadAll(placed);
    }

    /// <summary>For reading a file node by node.</summary>
    public static Parts Open(string path)
    {
        byte[] bytes = File.ReadAllBytes(path);
        var reader = new Reader(ParseDocument(bytes, out byte[]? glb, out _).RootElement, Path.GetDirectoryName(Path.GetFullPath(path)) ?? ".", glb, bytes.Length);
        reader.LoadAll();
        return new Parts(reader.ReadNode, reader.PlaceOf);
    }

    /// <param name="Read">What hangs on a node, in the units of the scene.</param>
    /// <param name="PlaceOf">Where a node stands.</param>
    public sealed record Parts(Func<int, IEnumerable<RawPrimitive>> Read, Func<int, Vector3> PlaceOf);

    private static JsonDocument ParseDocument(byte[] bytes, out byte[]? glbBin, out string jsonText)
    {
        glbBin = null;
        jsonText = "";
        if (bytes.Length >= 12 && bytes[0] == 'g' && bytes[1] == 'l' && bytes[2] == 'T' && bytes[3] == 'F')
        {
            uint version = BinaryPrimitives.ReadUInt32LittleEndian(bytes.AsSpan(4, 4));
            if (version != 2) throw new InvalidDataException($"Unsupported GLB version {version}.");
            int offset = 12;
            byte[]? jsonChunk = null;
            while (offset + 8 <= bytes.Length)
            {
                int length = (int)BinaryPrimitives.ReadUInt32LittleEndian(bytes.AsSpan(offset, 4));
                uint type = BinaryPrimitives.ReadUInt32LittleEndian(bytes.AsSpan(offset + 4, 4));
                offset += 8;
                if (length < 0 || offset + length > bytes.Length) throw new InvalidDataException("Truncated GLB chunk.");
                if (type == 0x4E4F534A) jsonChunk = bytes.AsSpan(offset, length).ToArray();
                else if (type == 0x004E4942) glbBin = bytes.AsSpan(offset, length).ToArray();
                offset += length;
            }
            if (jsonChunk == null) throw new InvalidDataException("GLB has no JSON chunk.");
            jsonText = Encoding.UTF8.GetString(jsonChunk).TrimEnd('\0', ' ');
            return JsonDocument.Parse(jsonChunk);
        }
        int start = bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF ? 3 : 0;
        jsonText = Encoding.UTF8.GetString(bytes, start, bytes.Length - start);
        return JsonDocument.Parse(bytes.AsMemory(start));
    }

    private sealed class Reader
    {
        private readonly JsonElement _root;
        private readonly string _gltfDir;
        private readonly byte[]? _glbBin;
        private readonly List<byte[]> _buffers = new();
        private readonly List<JsonElement> _nodes = new();
        private readonly List<JsonElement> _meshes = new();
        private readonly List<JsonElement> _accessors = new();
        private readonly List<JsonElement> _bufferViews = new();
        private readonly List<SourceMaterial> _materials = new();
        private readonly List<int> _textureSources = new();
        private readonly List<SourceMaterial> _images = new();
        private int _defaultMaterial = -1;

        public Reader(JsonElement root, string gltfDir, byte[]? glbBin, int fileLength)
        {
            _root = root;
            _gltfDir = gltfDir;
            _glbBin = glbBin;
            _ = fileLength;
        }

        private HashSet<int> _extras = new();

        public void LoadAll()
        {
            LoadBuffers();
            LoadArrays();
            LoadImagesAndMaterials();
        }

        public Vector3 PlaceOf(int node) => LocalMatrix(_nodes[node]).Translation;

        public List<RawPrimitive> ReadNode(int node)
        {
            var found = new GltfContent();
            TraverseNode(node, Matrix4x4.Identity, new HashSet<int>(), found, 0);
            return found.Primitives;
        }

        public GltfContent ReadAll(List<DoubledObjects.Placed>? placed)
        {
            LoadAll();

            var result = new GltfContent();
            result.Materials.AddRange(_materials);
            result.Warnings.AddRange(_warnings);

            var visited = new HashSet<int>();
            List<int> roots = new();
            if (_root.TryGetProperty("scenes", out var scenes) && scenes.ValueKind == JsonValueKind.Array && scenes.GetArrayLength() > 0)
            {
                int sceneIndex = GetInt(_root, "scene", 0);
                if (sceneIndex < 0 || sceneIndex >= scenes.GetArrayLength()) sceneIndex = 0;
                if (scenes[sceneIndex].TryGetProperty("nodes", out var sceneNodes) && sceneNodes.ValueKind == JsonValueKind.Array)
                    foreach (var n in sceneNodes.EnumerateArray()) if (n.ValueKind == JsonValueKind.Number) roots.Add(n.GetInt32());
            }
            if (roots.Count == 0)
            {
                var children = new HashSet<int>();
                foreach (var n in _nodes)
                    if (n.TryGetProperty("children", out var ch) && ch.ValueKind == JsonValueKind.Array)
                        foreach (var c in ch.EnumerateArray()) if (c.ValueKind == JsonValueKind.Number) children.Add(c.GetInt32());
                for (int i = 0; i < _nodes.Count; i++) if (!children.Contains(i)) roots.Add(i);
            }

            if (placed is { Count: > 0 }) _extras = FindExtras(placed, roots);
            result.DoubledObjects = _extras.Count;
            foreach (int rootIdx in roots)
                TraverseNode(rootIdx, Matrix4x4.Identity, visited, result, 0);

            if (result.Primitives.Count == 0 && _nodes.Count == 0)
            {
                // Some exporters omit scenes/nodes and put one mesh at the root.
                for (int meshIdx = 0; meshIdx < _meshes.Count; meshIdx++)
                    ReadMesh(meshIdx, Matrix4x4.Identity, result, result.Primitives);
            }
            // EnsureDefaultMaterial appends after result.Materials was copied; keep the indices aligned.
            for (int i = result.Materials.Count; i < _materials.Count; i++) result.Materials.Add(_materials[i]);
            return result;
        }

        private readonly List<string> _warnings = new();
        private bool _warnedNoMaterial, _warnedNoPosition, _warnedNoUv;

        private void LoadBuffers()
        {
            if (!_root.TryGetProperty("buffers", out var buffers) || buffers.ValueKind != JsonValueKind.Array) return;
            for (int i = 0; i < buffers.GetArrayLength(); i++)
            {
                var b = buffers[i];
                string? uri = GetString(b, "uri");
                byte[] data;
                if (string.IsNullOrEmpty(uri))
                {
                    if (i == 0 && _glbBin != null) data = _glbBin;
                    else throw new InvalidDataException($"glTF buffer {i} has no URI and no GLB binary chunk.");
                }
                else if (uri.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
                {
                    int comma = uri.IndexOf(',');
                    if (comma < 0) throw new InvalidDataException("Bad data URI buffer.");
                    data = Convert.FromBase64String(uri[(comma + 1)..]);
                }
                else
                {
                    string rel = Uri.UnescapeDataString(uri).Replace('\\', '/');
                    string full = Path.GetFullPath(Path.Combine(_gltfDir, rel.Replace('/', Path.DirectorySeparatorChar)));
                    if (!File.Exists(full)) throw new FileNotFoundException($"glTF buffer not found: {full}");
                    data = File.ReadAllBytes(full);
                }
                _buffers.Add(data);
            }
        }

        private void LoadArrays()
        {
            if (_root.TryGetProperty("nodes", out var nodes) && nodes.ValueKind == JsonValueKind.Array) _nodes.AddRange(nodes.EnumerateArray());
            if (_root.TryGetProperty("meshes", out var meshes) && meshes.ValueKind == JsonValueKind.Array) _meshes.AddRange(meshes.EnumerateArray());
            if (_root.TryGetProperty("accessors", out var accessors) && accessors.ValueKind == JsonValueKind.Array) _accessors.AddRange(accessors.EnumerateArray());
            if (_root.TryGetProperty("bufferViews", out var views) && views.ValueKind == JsonValueKind.Array) _bufferViews.AddRange(views.EnumerateArray());
        }

        private void LoadImagesAndMaterials()
        {
            // Image source records are kept separately; texture entries map texture index -> image index.
            var images = new List<SourceMaterial>();
            if (_root.TryGetProperty("images", out var imageArray) && imageArray.ValueKind == JsonValueKind.Array)
            {
                foreach (var img in imageArray.EnumerateArray())
                {
                    var sm = new SourceMaterial { Name = GetString(img, "name") ?? "image" };
                    string? uri = GetString(img, "uri");
                    if (!string.IsNullOrEmpty(uri))
                    {
                        if (uri.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
                        {
                            int comma = uri.IndexOf(',');
                            if (comma > 0) sm.EmbeddedImageBytes = Convert.FromBase64String(uri[(comma + 1)..]);
                        }
                        else
                        {
                            sm.TextureFullPath = ResolveTexture(uri);
                        }
                    }
                    else if (img.TryGetProperty("bufferView", out var bv) && bv.ValueKind == JsonValueKind.Number)
                    {
                        byte[]? bytes = ReadBufferViewBytes(bv.GetInt32());
                        if (bytes != null) sm.EmbeddedImageBytes = bytes;
                    }
                    images.Add(sm);
                }
            }

            if (_root.TryGetProperty("textures", out var textureArray) && textureArray.ValueKind == JsonValueKind.Array)
            {
                foreach (var tex in textureArray.EnumerateArray())
                    _textureSources.Add(GetInt(tex, "source", -1));
            }

            if (_root.TryGetProperty("materials", out var materialArray) && materialArray.ValueKind == JsonValueKind.Array)
            {
                foreach (var mat in materialArray.EnumerateArray())
                {
                    var sm = new SourceMaterial
                    {
                        Name = GetString(mat, "name") ?? $"material_{_materials.Count}",
                        AlphaMode = (GetString(mat, "alphaMode") ?? "OPAQUE").ToUpperInvariant(),
                        DoubleSided = mat.TryGetProperty("doubleSided", out var ds) && ds.ValueKind == JsonValueKind.True,
                    };
                    if (mat.TryGetProperty("pbrMetallicRoughness", out var pbr) && pbr.ValueKind == JsonValueKind.Object)
                    {
                        if (pbr.TryGetProperty("baseColorFactor", out var factor) && factor.ValueKind == JsonValueKind.Array && factor.GetArrayLength() >= 4)
                        {
                            sm.BaseColorFactor = new[]
                            {
                                factor[0].GetSingle(), factor[1].GetSingle(), factor[2].GetSingle(), factor[3].GetSingle(),
                            };
                        }
                        if (pbr.TryGetProperty("baseColorTexture", out var bct) && bct.ValueKind == JsonValueKind.Object)
                        {
                            int texIndex = GetInt(bct, "index", -1);
                            if (texIndex >= 0 && texIndex < _textureSources.Count)
                            {
                                int imgIndex = _textureSources[texIndex];
                                if (imgIndex >= 0 && imgIndex < images.Count)
                                {
                                    sm.TextureFullPath = images[imgIndex].TextureFullPath;
                                    sm.EmbeddedImageBytes = images[imgIndex].EmbeddedImageBytes;
                                    if (string.IsNullOrEmpty(sm.Name) || sm.Name.StartsWith("material_", StringComparison.Ordinal))
                                        sm.Name = images[imgIndex].Name;
                                }
                            }
                        }
                    }
                    _materials.Add(sm);
                }
            }
        }

        private string? ResolveTexture(string uri)
        {
            string rel = Uri.UnescapeDataString(uri).Replace('\\', '/');
            string baseName = Path.GetFileName(rel);
            var candidates = new List<string>
            {
                Path.GetFullPath(Path.Combine(_gltfDir, rel.Replace('/', Path.DirectorySeparatorChar))),
                Path.GetFullPath(Path.Combine(_gltfDir, "Textures", baseName)),
            };
            DirectoryInfo? parent = Directory.GetParent(_gltfDir);
            if (parent != null) candidates.Add(Path.GetFullPath(Path.Combine(parent.FullName, "Textures", baseName)));
            foreach (string c in candidates)
                if (File.Exists(c)) return c;
            // Keep the primary path so TextureBaker can report it as missing and use a fallback color.
            return candidates[0];
        }

        private int EnsureDefaultMaterial()
        {
            if (_defaultMaterial >= 0) return _defaultMaterial;
            var sm = new SourceMaterial { Name = "untextured", BaseColorFactor = new[] { 0.72f, 0.70f, 0.64f, 1f } };
            _materials.Add(sm);
            _defaultMaterial = _materials.Count - 1;
            return _defaultMaterial;
        }

        /// <summary>The objects of a zone all hang on its scene directly. A mesh has the name of its model.</summary>
        private HashSet<int> FindExtras(List<DoubledObjects.Placed> placed, List<int> roots)
        {
            var objects = new List<(int Node, string Name, Vector3 Position)>();
            foreach (int root in roots)
            {
                if (root < 0 || root >= _nodes.Count) continue;
                int mesh = GetInt(_nodes[root], "mesh", -1);
                if (mesh < 0 || mesh >= _meshes.Count) continue;
                string name = GetString(_meshes[mesh], "name") ?? GetString(_nodes[root], "name") ?? "";
                objects.Add((root, DoubledObjects.ModelName(name), LocalMatrix(_nodes[root]).Translation));
            }
            return DoubledObjects.Extras(placed, objects);
        }

        private void TraverseNode(int nodeIndex, Matrix4x4 parentWorld, HashSet<int> visited, GltfContent output, int depth)
        {
            if (nodeIndex < 0 || nodeIndex >= _nodes.Count || depth > 256) return;
            if (!visited.Add(nodeIndex)) return;
            JsonElement node = _nodes[nodeIndex];
            Matrix4x4 local = LocalMatrix(node);
            Matrix4x4 world = local * parentWorld;
            bool hasSkin = node.TryGetProperty("skin", out var skin) && skin.ValueKind == JsonValueKind.Number;
            if (node.TryGetProperty("mesh", out var meshProp) && meshProp.ValueKind == JsonValueKind.Number)
            {
                int meshIndex = meshProp.GetInt32();
                // Per glTF, a skinned mesh's node/ancestor transform is ignored; skinning matrices position it.
                var into = _extras.Contains(nodeIndex) ? output.Doubled : output.Primitives;
                int before = into.Count;
                ReadMesh(meshIndex, hasSkin ? Matrix4x4.Identity : world, output, into);
                string? model = meshIndex >= 0 && meshIndex < _meshes.Count ? DoubledObjects.ModelName(GetString(_meshes[meshIndex], "name") ?? GetString(node, "name") ?? "") : null;
                for (int i = before; i < into.Count; i++) (into[i].Node, into[i].Model, into[i].Place) = (nodeIndex, model, world.Translation);
                if (into == output.Doubled) output.LeftOut.Add((model ?? "", world.Translation));
            }
            if (node.TryGetProperty("children", out var children) && children.ValueKind == JsonValueKind.Array)
            {
                foreach (var c in children.EnumerateArray())
                    if (c.ValueKind == JsonValueKind.Number) TraverseNode(c.GetInt32(), world, visited, output, depth + 1);
            }
        }

        private void ReadMesh(int meshIndex, Matrix4x4 world, GltfContent output, List<RawPrimitive> into)
        {
            if (meshIndex < 0 || meshIndex >= _meshes.Count) return;
            JsonElement mesh = _meshes[meshIndex];
            if (!mesh.TryGetProperty("primitives", out var prims) || prims.ValueKind != JsonValueKind.Array) return;

            float det = world.GetDeterminant();
            bool mirrored = det < 0f;
            Matrix4x4.Invert(world, out Matrix4x4 inverse);
            Matrix4x4 normalMatrix = Matrix4x4.Transpose(inverse);

            foreach (var prim in prims.EnumerateArray())
            {
                int mode = GetInt(prim, "mode", 4);
                if (mode != 4 && mode != 5 && mode != 6)
                {
                    _warnings.Add($"Skipped glTF primitive mode {mode}.");
                    continue;
                }
                if (!prim.TryGetProperty("attributes", out var attrs) || attrs.ValueKind != JsonValueKind.Object) continue;
                if (!attrs.TryGetProperty("POSITION", out var posProp) || posProp.ValueKind != JsonValueKind.Number)
                {
                    if (!_warnedNoPosition) { _warnings.Add("glTF primitive has no readable POSITION; skipped."); _warnedNoPosition = true; }
                    continue;
                }

                float[]? positions = ReadAccessorFloats(posProp.GetInt32(), 3);
                if (positions == null) continue;
                int vertexCount = positions.Length / 3;
                float[]? normals = attrs.TryGetProperty("NORMAL", out var nProp) && nProp.ValueKind == JsonValueKind.Number
                    ? ReadAccessorFloats(nProp.GetInt32(), 3) : null;
                if (normals != null && normals.Length != positions.Length) normals = null;
                float[]? uvs = attrs.TryGetProperty("TEXCOORD_0", out var uvProp) && uvProp.ValueKind == JsonValueKind.Number
                    ? ReadAccessorFloats(uvProp.GetInt32(), 2) : null;
                if (uvs != null && uvs.Length != vertexCount * 2) uvs = null;
                if (uvs == null && !_warnedNoUv)
                {
                    _warnings.Add("glTF primitive has no TEXCOORD_0; all its texture coordinates are 0,0.");
                    _warnedNoUv = true;
                }

                for (int i = 0; i < vertexCount; i++)
                {
                    Vector3 p = new(positions[i * 3], positions[i * 3 + 1], positions[i * 3 + 2]);
                    p = Vector3.Transform(p, world);
                    positions[i * 3] = p.X;
                    positions[i * 3 + 1] = p.Y;
                    positions[i * 3 + 2] = p.Z;
                    if (normals != null)
                    {
                        Vector3 n = new(normals[i * 3], normals[i * 3 + 1], normals[i * 3 + 2]);
                        n = Vector3.TransformNormal(n, normalMatrix);
                        if (n.LengthSquared() > 1e-20f) n = Vector3.Normalize(n);
                        else n = Vector3.UnitY;
                        normals[i * 3] = n.X;
                        normals[i * 3 + 1] = n.Y;
                        normals[i * 3 + 2] = n.Z;
                    }
                }

                int[]? indices = null;
                if (prim.TryGetProperty("indices", out var idxProp) && idxProp.ValueKind == JsonValueKind.Number)
                    indices = ReadAccessorInts(idxProp.GetInt32());
                if (mode == 5) indices = ToTriangleStrip(indices, vertexCount);
                else if (mode == 6) indices = ToTriangleFan(indices, vertexCount);
                if (indices == null)
                {
                    indices = new int[vertexCount];
                    for (int i = 0; i < vertexCount; i++) indices[i] = i;
                }
                else
                {
                    for (int i = 0; i < indices.Length; i++)
                        if (indices[i] < 0 || indices[i] >= vertexCount) indices[i] = 0;
                }
                if (mirrored)
                {
                    for (int i = 0; i + 2 < indices.Length; i += 3)
                        (indices[i + 1], indices[i + 2]) = (indices[i + 2], indices[i + 1]);
                }

                int materialIndex = GetInt(prim, "material", -1);
                if (materialIndex < 0 || materialIndex >= _materials.Count)
                {
                    if (!_warnedNoMaterial)
                    {
                        _warnings.Add("glTF primitive has no material; using the default untextured material.");
                        _warnedNoMaterial = true;
                    }
                    materialIndex = EnsureDefaultMaterial();
                }

                var raw = new RawPrimitive
                {
                    MaterialIndex = materialIndex,
                    Positions = positions,
                    Normals = normals ?? Array.Empty<float>(),
                    Uvs = uvs ?? Array.Empty<float>(),
                    Indices = indices,
                };
                into.Add(raw);
                GltfBounds bounds = output.Bounds;
                for (int i = 0; i < vertexCount; i++)
                {
                    float x = positions[i * 3], y = positions[i * 3 + 1], z = positions[i * 3 + 2];
                    if (x < bounds.MinX) bounds.MinX = x;
                    if (y < bounds.MinY) bounds.MinY = y;
                    if (z < bounds.MinZ) bounds.MinZ = z;
                    if (x > bounds.MaxX) bounds.MaxX = x;
                    if (y > bounds.MaxY) bounds.MaxY = y;
                    if (z > bounds.MaxZ) bounds.MaxZ = z;
                    bounds.HasGeometry = true;
                }
            }
        }

        private Matrix4x4 LocalMatrix(JsonElement node)
        {
            if (node.TryGetProperty("matrix", out var m) && m.ValueKind == JsonValueKind.Array && m.GetArrayLength() == 16)
            {
                float[] a = new float[16];
                for (int i = 0; i < 16; i++) a[i] = m[i].GetSingle();
                // glTF stores column-major; System.Numerics uses row-vector matrices. The raw element order maps directly.
                return new Matrix4x4(a[0], a[1], a[2], a[3], a[4], a[5], a[6], a[7], a[8], a[9], a[10], a[11], a[12], a[13], a[14], a[15]);
            }
            Vector3 t = Vector3.Zero, s = Vector3.One;
            Quaternion r = Quaternion.Identity;
            if (node.TryGetProperty("translation", out var tr) && tr.ValueKind == JsonValueKind.Array && tr.GetArrayLength() >= 3)
                t = new Vector3(tr[0].GetSingle(), tr[1].GetSingle(), tr[2].GetSingle());
            if (node.TryGetProperty("rotation", out var rot) && rot.ValueKind == JsonValueKind.Array && rot.GetArrayLength() >= 4)
                r = new Quaternion(rot[0].GetSingle(), rot[1].GetSingle(), rot[2].GetSingle(), rot[3].GetSingle());
            if (node.TryGetProperty("scale", out var sc) && sc.ValueKind == JsonValueKind.Array && sc.GetArrayLength() >= 3)
                s = new Vector3(sc[0].GetSingle(), sc[1].GetSingle(), sc[2].GetSingle());
            return Matrix4x4.CreateScale(s) * Matrix4x4.CreateFromQuaternion(r) * Matrix4x4.CreateTranslation(t);
        }

        private static int[]? ToTriangleStrip(int[]? src, int vertexCount)
        {
            int[] seq = src ?? Enumerable.Range(0, vertexCount).ToArray();
            if (seq.Length < 3) return Array.Empty<int>();
            var result = new List<int>((seq.Length - 2) * 3);
            for (int i = 0; i + 2 < seq.Length; i++)
            {
                if ((i & 1) == 0) { result.Add(seq[i]); result.Add(seq[i + 1]); result.Add(seq[i + 2]); }
                else { result.Add(seq[i + 1]); result.Add(seq[i]); result.Add(seq[i + 2]); }
            }
            return result.ToArray();
        }

        private static int[]? ToTriangleFan(int[]? src, int vertexCount)
        {
            int[] seq = src ?? Enumerable.Range(0, vertexCount).ToArray();
            if (seq.Length < 3) return Array.Empty<int>();
            var result = new List<int>((seq.Length - 2) * 3);
            for (int i = 1; i + 1 < seq.Length; i++)
            {
                result.Add(seq[0]); result.Add(seq[i]); result.Add(seq[i + 1]);
            }
            return result.ToArray();
        }

        private byte[]? ReadBufferViewBytes(int viewIndex)
        {
            if (viewIndex < 0 || viewIndex >= _bufferViews.Count) return null;
            JsonElement view = _bufferViews[viewIndex];
            int bufferIndex = GetInt(view, "buffer", -1);
            if (bufferIndex < 0 || bufferIndex >= _buffers.Count) return null;
            int offset = GetInt(view, "byteOffset", 0);
            int length = GetInt(view, "byteLength", 0);
            byte[] buffer = _buffers[bufferIndex];
            if (offset < 0 || length < 0 || offset + length > buffer.Length) return null;
            return buffer.AsSpan(offset, length).ToArray();
        }

        private float[]? ReadAccessorFloats(int accessorIndex, int expectedComponents)
        {
            if (!TryGetAccessor(accessorIndex, expectedComponents, out JsonElement accessor, out int count, out int components,
                    out int componentType, out bool normalized, out int stride, out int baseOffset)) return null;
            byte[] buffer = _buffers[GetInt(_bufferViews[GetInt(accessor, "bufferView", -1)], "buffer", 0)];
            var result = new float[count * components];
            for (int i = 0; i < count; i++)
            {
                int elementOffset = baseOffset + i * stride;
                for (int c = 0; c < components; c++)
                    result[i * components + c] = ReadComponent(buffer, elementOffset + c * ComponentSize(componentType), componentType, normalized);
            }
            return result;
        }

        private int[]? ReadAccessorInts(int accessorIndex)
        {
            if (!TryGetAccessor(accessorIndex, 1, out JsonElement accessor, out int count, out _, out int componentType,
                    out bool normalized, out int stride, out int baseOffset)) return null;
            _ = accessor;
            byte[] buffer = _buffers[GetInt(_bufferViews[GetInt(accessor, "bufferView", -1)], "buffer", 0)];
            var result = new int[count];
            for (int i = 0; i < count; i++)
            {
                int offset = baseOffset + i * stride;
                result[i] = componentType switch
                {
                    5121 => buffer[offset],
                    5123 => BinaryPrimitives.ReadUInt16LittleEndian(buffer.AsSpan(offset, 2)),
                    5125 => checked((int)BinaryPrimitives.ReadUInt32LittleEndian(buffer.AsSpan(offset, 4))),
                    5120 => unchecked((sbyte)buffer[offset]),
                    5122 => BinaryPrimitives.ReadInt16LittleEndian(buffer.AsSpan(offset, 2)),
                    _ => (int)ReadComponent(buffer, offset, componentType, normalized),
                };
            }
            return result;
        }

        private bool TryGetAccessor(int accessorIndex, int expectedComponents, out JsonElement accessor, out int count,
            out int components, out int componentType, out bool normalized, out int stride, out int baseOffset)
        {
            accessor = default;
            count = components = componentType = stride = baseOffset = 0;
            normalized = false;
            if (accessorIndex < 0 || accessorIndex >= _accessors.Count) return false;
            accessor = _accessors[accessorIndex];
            if (accessor.TryGetProperty("sparse", out _)) throw new NotSupportedException("Sparse glTF accessors are not supported by the Phase 0 converter.");
            int viewIndex = GetInt(accessor, "bufferView", -1);
            if (viewIndex < 0 || viewIndex >= _bufferViews.Count) return false;
            count = GetInt(accessor, "count", 0);
            componentType = GetInt(accessor, "componentType", 0);
            normalized = accessor.TryGetProperty("normalized", out var norm) && norm.ValueKind == JsonValueKind.True;
            components = GetString(accessor, "type") switch { "SCALAR" => 1, "VEC2" => 2, "VEC3" => 3, "VEC4" => 4, "MAT2" => 4, "MAT3" => 9, "MAT4" => 16, _ => 0 };
            if (components != expectedComponents || count <= 0) return false;
            if (componentType != 5126 && expectedComponents != 0 && accessorIndex >= 0)
            {
                // Positions/normals/UVs are expected to be float; quantized accessors fall through to the same decoder.
            }
            JsonElement view = _bufferViews[viewIndex];
            int bufferIndex = GetInt(view, "buffer", -1);
            if (bufferIndex < 0 || bufferIndex >= _buffers.Count) return false;
            int viewOffset = GetInt(view, "byteOffset", 0);
            int accOffset = GetInt(accessor, "byteOffset", 0);
            int elementSize = ComponentSize(componentType) * components;
            int viewStride = GetInt(view, "byteStride", 0);
            stride = viewStride > 0 ? viewStride : elementSize;
            baseOffset = viewOffset + accOffset;
            int byteLength = GetInt(view, "byteLength", 0);
            long needed = (long)baseOffset + (long)Math.Max(0, count - 1) * stride + elementSize;
            if (baseOffset < 0 || stride < elementSize || needed > viewOffset + byteLength || viewOffset + byteLength > _buffers[bufferIndex].Length)
                throw new InvalidDataException($"glTF accessor {accessorIndex} runs past its buffer view.");
            return true;
        }

        private static int ComponentSize(int componentType) => componentType switch
        {
            5120 or 5121 => 1,
            5122 or 5123 => 2,
            5125 or 5126 => 4,
            _ => throw new InvalidDataException($"Unsupported glTF component type {componentType}."),
        };

        private static float ReadComponent(byte[] buffer, int offset, int componentType, bool normalized)
        {
            switch (componentType)
            {
                case 5126:
                    return BinaryPrimitives.ReadSingleLittleEndian(buffer.AsSpan(offset, 4));
                case 5121:
                    return normalized ? buffer[offset] / 255f : buffer[offset];
                case 5120:
                {
                    sbyte v = unchecked((sbyte)buffer[offset]);
                    return normalized ? MathF.Max(v / 127f, -1f) : v;
                }
                case 5123:
                {
                    ushort v = BinaryPrimitives.ReadUInt16LittleEndian(buffer.AsSpan(offset, 2));
                    return normalized ? v / 65535f : v;
                }
                case 5122:
                {
                    short v = BinaryPrimitives.ReadInt16LittleEndian(buffer.AsSpan(offset, 2));
                    return normalized ? MathF.Max(v / 32767f, -1f) : v;
                }
                case 5125:
                {
                    uint v = BinaryPrimitives.ReadUInt32LittleEndian(buffer.AsSpan(offset, 4));
                    return v;
                }
                default:
                    throw new InvalidDataException($"Unsupported glTF component type {componentType}.");
            }
        }

        private static int GetInt(JsonElement obj, string name, int defaultValue)
        {
            return obj.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out int v)
                ? v : defaultValue;
        }

        private static string? GetString(JsonElement obj, string name)
        {
            return obj.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;
        }
    }
}
