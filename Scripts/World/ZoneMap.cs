using System.Globalization;
using System.Text.RegularExpressions;
using CampCheck.Game.Content;
using CampCheck.Shared;
using Godot;

namespace CampCheck.World;

internal enum Ground : byte { None, Earth, Grass, Path, Rock, Sand, Snow, Water, Lava, Slime, Floor, Cliff, Wall, MaybeRock, MaybeEarth, MaybeGrass }

/// <summary>
/// The terrain of a zone seen from above, with up to four floors on top of each other in every pixel. It is drawn from the zone's own
/// ground, so every zone has one. The map windows show it, and the guide path finds its way over it.
/// </summary>
internal sealed partial class ZoneMap
{
    internal const int Floors = 4;
    private const int MostPixels = 2_600_000;
    /// <summary>Surfaces closer than this are one floor: rugs, kerbs and the ground under a plank.</summary>
    private const float SameFloor = 1.6f;
    private const float Missing = -30000f;

    /// <param name="Era">The expansion that has to be open for it to be there.</param>
    internal readonly record struct Exit(string To, Vector3 At, int Era = 0);

    internal int Width { get; private init; }
    internal int Height { get; private init; }
    internal float MinX { get; private init; }
    internal float MinZ { get; private init; }
    internal float PerPixel { get; private init; }
    /// <summary>Heights are stored from here, so that half precision is enough.</summary>
    internal float Base { get; private init; }
    /// <summary>A dungeon or an underground city: most of it has a ceiling.</summary>
    internal bool Indoors { get; private set; }
    /// <summary>The ways to other zones that are there now: zone lines, portals, books and other objects that take one away.</summary>
    internal IReadOnlyList<Exit> Exits
    {
        get
        {
            int era = Expansions.Open;
            if (_exits.Era != era) _exits = (era, _allExits.Where(e => e.Era <= era).ToArray());
            return _exits.Now;
        }
    }
    private (int Era, Exit[] Now) _exits = (-1, []);
    private List<Exit> _allExits = [];
    internal ImageTexture HeightTexture { get; private set; } = null!;
    internal ImageTexture GroundTexture { get; private set; } = null!;
    internal ImageTexture TreeTexture { get; private set; } = null!;
    /// <summary>How much of the zone has a ceiling, from 0 to 1.</summary>
    internal float Covered { get; private set; }
    internal double BuildMs { get; private set; }
    internal int TreeCount { get; private set; }
    /// <summary>The part that has ground, in metres, as the maps show it.</summary>
    internal Rect2 Land { get; private set; }

    private Half[] _heights = [];
    /// <summary>What the floor is made of in the high half, how the light falls on it in the low half.</summary>
    private byte[] _ground = [];
    private float[] _top = [];
    private bool[] _roofed = [];
    /// <summary>The highest solid thing over each pixel, ceilings included. Trees, water and what cannot be seen do not count.</summary>
    private Half[] _cover = [];

    /// <summary>A place as the maps show it: east to the right and south down. In the world, north is towards -X and east towards -Z.</summary>
    internal static Vector2 Flat(float x, float z) => new(-z, x);
    internal (int X, int Z) Pixel(float x, float z) => ((int)MathF.Floor((x - MinX) / PerPixel), (int)MathF.Floor((z - MinZ) / PerPixel));
    internal Vector2 Center(int px, int pz) => new(MinX + (px + .5f) * PerPixel, MinZ + (pz + .5f) * PerPixel);

    /// <summary>The height of a floor, or NaN when the pixel has no such floor.</summary>
    internal float HeightOf(int pixel, int floor) => (float)_heights[pixel * Floors + floor] is var h && h > Missing + 1 ? h + Base : float.NaN;
    internal Ground GroundOf(int pixel, int floor) => (Ground)(_ground[pixel * Floors + floor] >> 4);

    /// <summary>How high the highest roof or ground over a spot is.</summary>
    internal float CoverAt(float x, float z)
    {
        var (px, pz) = Pixel(x, z);
        return px < 0 || pz < 0 || px >= Width || pz >= Height ? float.MinValue : (float)_cover[pz * Width + px] + Base;
    }

    /// <summary>The floor nearest to a height, or -1 where there is none.</summary>
    internal int FloorAt(int px, int pz, float y)
    {
        if (px < 0 || pz < 0 || px >= Width || pz >= Height) return -1;
        int best = -1;
        float least = float.MaxValue;
        for (int i = 0; i < Floors; i++)
            if (HeightOf(pz * Width + px, i) is var h && !float.IsNaN(h) && MathF.Abs(h - y) < least)
                (best, least) = (i, MathF.Abs(h - y));
        return best;
    }

    /// <summary>The heights of all floors at the place nearest to a spot that has any, and that place, or null within the reach.</summary>
    internal (Vector2 At, float[] Floors)? GroundNear(float x, float z, float reach)
    {
        var (cx, cz) = Pixel(x, z);
        int most = Math.Clamp((int)MathF.Ceiling(reach / PerPixel), 0, 200), best = -1, least = most * most + 1;
        for (int pz = Math.Max(0, cz - most); pz <= Math.Min(Height - 1, cz + most); pz++)
            for (int px = Math.Max(0, cx - most); px <= Math.Min(Width - 1, cx + most); px++)
                if ((px - cx) * (px - cx) + (pz - cz) * (pz - cz) is var away && away < least && !float.IsNaN(HeightOf(pz * Width + px, 0))) (least, best) = (away, pz * Width + px);
        if (best < 0) return null;
        return (least == 0 ? new Vector2(x, z) : Center(best % Width, best / Width), Enumerable.Range(0, Floors).Select(f => HeightOf(best, f)).Where(h => !float.IsNaN(h)).ToArray());
    }

    internal static ZoneMap Build(byte[][] cells, ZoneCacheMeta meta, string zoneDir, string assetsRoot, ZoneRegions? regions)
    {
        var clock = System.Diagnostics.Stopwatch.StartNew();
        float wide = MathF.Max(1, meta.Map.MaxX - meta.Map.MinX), deep = MathF.Max(1, meta.Map.MaxZ - meta.Map.MinZ);
        float per = MathF.Max(.25f, MathF.Sqrt(wide * deep / MostPixels));
        // A little empty room around the zone keeps its outline whole.
        var map = new ZoneMap
        {
            PerPixel = per, MinX = meta.Map.MinX - per * 3, MinZ = meta.Map.MinZ - per * 3,
            Width = (int)MathF.Ceiling(wide / per) + 6, Height = (int)MathF.Ceiling(deep / per) + 6,
            Base = meta.Focus.Y,
        };
        map.Draw(cells, meta, zoneDir, assetsRoot);
        map._allExits = map.FindExits(regions, meta, assetsRoot);
        map.HeightTexture = ImageTexture.CreateFromImage(Image.CreateFromData(map.Width, map.Height, false, Image.Format.Rgbah,
            System.Runtime.InteropServices.MemoryMarshal.AsBytes(map._heights.AsSpan()).ToArray()));
        map.GroundTexture = ImageTexture.CreateFromImage(Image.CreateFromData(map.Width, map.Height, false, Image.Format.Rgba8, map._ground));
        map.BuildMs = clock.Elapsed.TotalMilliseconds;
        return map;
    }

    private readonly record struct WallPiece(float X0, float Z0, float X1, float Z1, float Low, float High, Ground As);

    private void Draw(byte[][] cells, ZoneCacheMeta meta, string zoneDir, string assetsRoot)
    {
        int pixels = Width * Height;
        _heights = new Half[pixels * Floors];
        Array.Fill(_heights, (Half)Missing);
        _ground = new byte[pixels * Floors];
        _top = new float[pixels];
        Array.Fill(_top, float.MinValue);
        _roofed = new bool[pixels];
        _cover = new Half[pixels];
        Array.Fill(_cover, (Half)Missing);
        var crowns = meta.Materials.Where(IsTree).Select(m => m.Id).ToHashSet();
        var materials = new Dictionary<int, (Ground Ground, bool Leaf, bool Skip)>();
        var paths = new Dictionary<int, bool[]>();
        foreach (var m in meta.Materials)
        {
            materials[m.Id] = Classify(m, meta.ZoneCode, zoneDir);
            if (materials[m.Id].Ground == Ground.Path && PathTile(m, zoneDir) is { } tile) paths[m.Id] = tile;
        }
        double grain = 0, spread = 0;
        var walls = new List<WallPiece>();
        var leaves = new List<Vector3>();
        foreach (byte[] bytes in cells)
        {
            var lods = ZoneBinary.ReadCell(bytes).Lods;
            var finest = lods.MinBy(l => l.Tier);
            if (finest == null) continue;
            foreach (var s in finest.Surfaces)
            {
                var (ground, leaf, skip) = materials.GetValueOrDefault(s.MaterialId, (Ground.Earth, false, false));
                if (leaf)
                    for (int i = 0; i + 2 < s.Positions.Length; i += 3) leaves.Add(new(s.Positions[i], s.Positions[i + 1], s.Positions[i + 2]));
                if (skip || leaf) continue;
                var tile = paths.GetValueOrDefault(s.MaterialId);
                bool tree = crowns.Contains(s.MaterialId);
                bool natural = ground >= Ground.MaybeRock || ground is Ground.Earth or Ground.Grass or Ground.Rock or Ground.Sand or Ground.Snow or Ground.Path;
                bool liquid = ground is Ground.Water or Ground.Lava or Ground.Slime;
                for (int i = 0; i + 2 < s.Indices.Length; i += 3)
                {
                    Vector3 P(int k) => new(s.Positions[k * 3], s.Positions[k * 3 + 1], s.Positions[k * 3 + 2]);
                    int ia = s.Indices[i], ib = s.Indices[i + 1], ic = s.Indices[i + 2];
                    Vector3 a = P(ia), b = P(ib), c = P(ic);
                    // The stored normals do not say which way is up in every zone. The order of the corners does.
                    var face = (b - a).Cross(c - a);
                    float area = face.Length();
                    if (area < 1e-5f) continue;
                    float up = face.Y / area;
                    if (MathF.Abs(up) < .25f)
                    {
                        if (!liquid) walls.Add(Piece(a, b, c, natural ? Ground.Cliff : Ground.Wall));
                        continue;
                    }
                    if ((natural || ground >= Ground.MaybeRock) && up > 0) { grain += Math.Sqrt(area) * area; spread += area; }
                    float light = Math.Clamp((face.X * -.53f + face.Y * .66f + face.Z * .53f) / area, 0, 1);
                    Fill(a, b, c, light, up < 0 ? Ground.None : up < .5f && natural ? Ground.Cliff : ground, !tree && !liquid, tile,
                        tile == null ? default : new(s.Uvs[ia * 2], s.Uvs[ia * 2 + 1]), tile == null ? default : new(s.Uvs[ib * 2], s.Uvs[ib * 2 + 1]), tile == null ? default : new(s.Uvs[ic * 2], s.Uvs[ic * 2 + 1]));
                }
            }
        }
        int land = 0, covered = 0;
        int x0 = Width, z0 = Height, x1 = 0, z1 = 0;
        for (int i = 0; i < pixels; i++)
        {
            if (_ground[i * Floors] == 0) continue;
            land++;
            if (_roofed[i]) covered++;
            x0 = Math.Min(x0, i % Width); x1 = Math.Max(x1, i % Width);
            z0 = Math.Min(z0, i / Width); z1 = Math.Max(z1, i / Width);
        }
        Indoors = covered > land * .5f;
        if (land == 0) (x0, z0, x1, z1) = (0, 0, Width - 1, Height - 1);
        // Flat turns the picture, so its right side is the first row.
        Land = new Rect2(Flat(MinX + x0 * PerPixel, MinZ + (z1 + 1) * PerPixel), new Vector2(z1 - z0 + 1, x1 - x0 + 1) * PerPixel);
        Covered = land == 0 ? 0 : covered / (float)land;
        (_top, _roofed) = ([], []);
        foreach (var w in walls) Trace(Indoors ? w with { As = Ground.Wall } : w);
        Settle(Game.Content.ZoneMood.Of(meta.ZoneCode).Kind != Game.Content.ZoneMood.Place.Outdoors);
        if (!Indoors) Soften(spread > 0 ? (float)(grain / spread) : 10, Game.Content.ZoneMood.Of(meta.ZoneCode).Kind != Game.Content.ZoneMood.Place.Outdoors);
        PlantTrees(leaves, meta, assetsRoot);
    }

    private static WallPiece Piece(Vector3 a, Vector3 b, Vector3 c, Ground kind)
    {
        // Seen from above a wall is a line between the two of its corners that are farthest apart.
        float Flat(Vector3 p, Vector3 q) => (p.X - q.X) * (p.X - q.X) + (p.Z - q.Z) * (p.Z - q.Z);
        float ab = Flat(a, b), bc = Flat(b, c), ca = Flat(c, a);
        var (p, q) = ab >= bc && ab >= ca ? (a, b) : bc >= ca ? (b, c) : (c, a);
        return new(p.X, p.Z, q.X, q.Z, MathF.Min(a.Y, MathF.Min(b.Y, c.Y)), MathF.Max(a.Y, MathF.Max(b.Y, c.Y)), kind);
    }

    private void Fill(Vector3 a, Vector3 b, Vector3 c, float light, Ground ground, bool covers, bool[]? tile, Vector2 ta, Vector2 tb, Vector2 tc)
    {
        float ax = (a.X - MinX) / PerPixel - .5f, az = (a.Z - MinZ) / PerPixel - .5f, bx = (b.X - MinX) / PerPixel - .5f, bz = (b.Z - MinZ) / PerPixel - .5f,
            cx = (c.X - MinX) / PerPixel - .5f, cz = (c.Z - MinZ) / PerPixel - .5f;
        float whole = (bx - ax) * (cz - az) - (bz - az) * (cx - ax);
        if (MathF.Abs(whole) < 1e-6f) return;
        int left = Math.Max(0, (int)MathF.Ceiling(MathF.Min(ax, MathF.Min(bx, cx)))), right = Math.Min(Width - 1, (int)MathF.Floor(MathF.Max(ax, MathF.Max(bx, cx))));
        int top = Math.Max(0, (int)MathF.Ceiling(MathF.Min(az, MathF.Min(bz, cz)))), bottom = Math.Min(Height - 1, (int)MathF.Floor(MathF.Max(az, MathF.Max(bz, cz))));
        for (int z = top; z <= bottom; z++)
            for (int x = left; x <= right; x++)
            {
                float u = ((bx - x) * (cz - z) - (bz - z) * (cx - x)) / whole, v = ((cx - x) * (az - z) - (cz - z) * (ax - x)) / whole, w = 1 - u - v;
                if (u < -1e-4f || v < -1e-4f || w < -1e-4f) continue;
                float y = a.Y * u + b.Y * v + c.Y * w;
                int i = z * Width + x;
                if (y > _top[i]) { _top[i] = y; _roofed[i] = ground == Ground.None; }
                if (covers && y - Base > (float)_cover[i]) _cover[i] = (Half)(y - Base);
                if (ground == Ground.None) continue;
                var kind = ground;
                if (tile != null && kind == Ground.Path && (ta * u + tb * v + tc * w) is var t && !tile[Mathf.PosMod((int)MathF.Floor(t.Y * TileSide), TileSide) * TileSide + Mathf.PosMod((int)MathF.Floor(t.X * TileSide), TileSide)])
                    kind = Ground.Grass;
                Lay(i, y - Base, kind, (int)(light * 15 + .5f));
            }
    }

    /// <summary>Adds a surface to a pixel, keeping its floors in order from low to high.</summary>
    private void Lay(int pixel, float y, Ground ground, int light)
    {
        int first = pixel * Floors, count = 0;
        byte paint = (byte)((int)ground << 4 | light);
        while (count < Floors && _ground[first + count] != 0) count++;
        for (int i = 0; i < count; i++)
        {
            float h = (float)_heights[first + i];
            if (MathF.Abs(h - y) >= SameFloor) continue;
            // A path painted on the ground lies at the same height as the ground.
            if (y > h + .05f || y > h - .05f && ground == Ground.Path) { _heights[first + i] = (Half)y; _ground[first + i] = paint; }
            return;
        }
        // The highest floor is the one seen from above, so it is never the one left out.
        if (count == Floors && y < (float)_heights[first + --count]) return;
        int at = count;
        for (; at > 0 && (float)_heights[first + at - 1] > y; at--)
        {
            _heights[first + at] = _heights[first + at - 1];
            _ground[first + at] = _ground[first + at - 1];
        }
        _heights[first + at] = (Half)y;
        _ground[first + at] = paint;
    }

    private void Trace(WallPiece w)
    {
        float x0 = (w.X0 - MinX) / PerPixel, z0 = (w.Z0 - MinZ) / PerPixel, x1 = (w.X1 - MinX) / PerPixel, z1 = (w.Z1 - MinZ) / PerPixel;
        int steps = Math.Max(1, (int)MathF.Ceiling(MathF.Max(MathF.Abs(x1 - x0), MathF.Abs(z1 - z0))));
        float low = w.Low - Base, high = w.High - Base;
        for (int s = 0; s <= steps; s++)
        {
            int x = (int)(x0 + (x1 - x0) * s / steps), z = (int)(z0 + (z1 - z0) * s / steps);
            if (x < 0 || z < 0 || x >= Width || z >= Height) continue;
            int first = (z * Width + x) * Floors;
            for (int i = 0; i < Floors && _ground[first + i] != 0; i++)
            {
                float h = (float)_heights[first + i];
                // It bars the way on this floor when it starts near the ground and reaches past the waist.
                if (low <= h + .7f && high >= h + 1.3f) _ground[first + i] = (byte)((int)w.As << 4 | _ground[first + i] & 15);
            }
        }
    }

    /// <summary>
    /// The crown of every tree as a round spot. A tree is a placed object with leaves around it, and its leaves tell how wide it is.
    /// </summary>
    private void PlantTrees(List<Vector3> leaves, ZoneCacheMeta meta, string assetsRoot)
    {
        var picture = new byte[Width * Height * 2];
        var trunks = ReadObjects(Path.Combine(assetsRoot ?? "", "world", EqAssetsIndex.CleanKey(meta.ZoneCode), "Zone", "object_instances.txt"), meta.UnitScale * .1f);
        const float cell = 16;
        var grid = new Dictionary<(int, int), List<int>>();
        for (int i = 0; i < trunks.Count; i++)
        {
            var key = ((int)MathF.Floor(trunks[i].X / cell), (int)MathF.Floor(trunks[i].Z / cell));
            if (!grid.TryGetValue(key, out var list)) grid[key] = list = new();
            list.Add(i);
        }
        var reach = new List<float>[trunks.Count];
        foreach (var leaf in leaves)
        {
            int gx = (int)MathF.Floor(leaf.X / cell), gz = (int)MathF.Floor(leaf.Z / cell), nearest = -1;
            float least = 15 * 15;
            for (int z = gz - 1; z <= gz + 1; z++)
                for (int x = gx - 1; x <= gx + 1; x++)
                    if (grid.TryGetValue((x, z), out var list))
                        foreach (int i in list)
                        {
                            float dx = trunks[i].X - leaf.X, dz = trunks[i].Z - leaf.Z, d = dx * dx + dz * dz;
                            if (d < least && leaf.Y > trunks[i].Y - 2) (least, nearest) = (d, i);
                        }
            if (nearest >= 0) (reach[nearest] ??= new()).Add(MathF.Sqrt(least));
        }
        for (int i = 0; i < trunks.Count; i++)
        {
            if (reach[i] is not { Count: >= 6 } r) continue;
            r.Sort();
            float radius = Math.Clamp(r[(int)(r.Count * .8f)], 1.2f, 9f);
            TreeCount++;
            int hash = unchecked((int)(trunks[i].X * 73.1f) * 31 + (int)(trunks[i].Z * 91.7f)) & 255;
            Crown(picture, trunks[i].X, trunks[i].Z, radius, 70 + hash * 120 / 255);
        }
        TreeTexture = ImageTexture.CreateFromImage(Image.CreateFromData(Width, Height, false, Image.Format.Rg8, picture));
    }

    private void Crown(byte[] picture, float x, float z, float radius, int shade)
    {
        float cx = (x - MinX) / PerPixel - .5f, cz = (z - MinZ) / PerPixel - .5f, r = radius / PerPixel;
        for (int pz = Math.Max(0, (int)(cz - r - 1)); pz <= Math.Min(Height - 1, (int)(cz + r + 1)); pz++)
            for (int px = Math.Max(0, (int)(cx - r - 1)); px <= Math.Min(Width - 1, (int)(cx + r + 1)); px++)
            {
                float d = MathF.Sqrt((px - cx) * (px - cx) + (pz - cz) * (pz - cz));
                float cover = Math.Clamp(r + .5f - d, 0, 1);
                if (cover <= 0) continue;
                // A small lighter spot towards the light, as if the crown were round.
                float hx = px - cx + r * .3f, hz = pz - cz - r * .3f;
                float value = shade + (MathF.Sqrt(hx * hx + hz * hz) < r * .32f ? 34 : 0);
                int i = (pz * Width + px) * 2;
                picture[i] = (byte)(picture[i] * (1 - cover) + value * cover);
                picture[i + 1] = (byte)Math.Max(picture[i + 1], cover * 255);
            }
    }

    private static List<Vector3> ReadObjects(string path, float unitScale)
    {
        var found = new List<Vector3>();
        if (!File.Exists(path)) return found;
        foreach (string line in File.ReadLines(path))
        {
            if (line.StartsWith('#')) continue;
            string[] p = line.Split(',');
            if (p.Length > 3 && Read(p[1], out float x) && Read(p[2], out float y) && Read(p[3], out float z)) found.Add(new Vector3(-x, y, z) * unitScale);
        }
        return found;

        static bool Read(string text, out float value) => float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
    }

    /// <summary>Ways to the same zone that are closer than this are one.</summary>
    private const float SameWay = 48;

    private List<Exit> FindExits(ZoneRegions? regions, ZoneCacheMeta meta, string assetsRoot)
    {
        string zone = EqAssetsIndex.CleanKey(meta.ZoneCode);
        var found = regions == null ? [] : FindLines(regions, zone, meta);
        if (EqZoneMapper.TryLoad(assetsRoot, zone, meta.UnitScale) is not { } mapper) return found;
        // Books, stones and other objects that take away whoever clicks or touches them, and the circles of the spires.
        foreach (var door in ZoneDoorData.Load(zone))
            if (door is { Kind: DoorKind.Teleporter, OutOfEra: false, Usable: true, To: { } to }) Add(to.Zone, mapper.ToWorld(door.X, door.Y, door.Z), door.From);
        foreach (var portal in ZoneExits.Portals.Where(p => p.Zone == zone))
            Add(portal.To.To, mapper.ToWorld(portal.At[0], portal.At[1], portal.At[2]), ZoneExits.Era(portal.To.To));
        return found;

        void Add(string to, Vector3 at, int era)
        {
            if (to != zone && !found.Any(e => e.To == to && e.Era <= era && Flat(e.At.X, e.At.Z).DistanceTo(Flat(at.X, at.Z)) < SameWay)) found.Add(new Exit(to, at, era));
        }
    }

    /// <summary>Where the zone lines are. Pieces of one line that lie far apart are ways of their own.</summary>
    private List<Exit> FindLines(ZoneRegions regions, string zone, ZoneCacheMeta meta)
    {
        const float cell = 24;
        var spots = new Dictionary<(string To, int X, int Z), List<Vector3>>();
        int step = Math.Max(1, (int)(2.5f / PerPixel));
        for (int z = 0; z < Height; z += step)
            for (int x = 0; x < Width; x += step)
                for (int f = 0; f < Floors; f++)
                {
                    float y = HeightOf(z * Width + x, f);
                    if (float.IsNaN(y)) break;
                    var at = new Vector3(MinX + (x + .5f) * PerPixel, y + 1.2f, MinZ + (z + .5f) * PerPixel);
                    if (regions.LineAt(at)?.Exit is not { } exit || string.IsNullOrEmpty(exit.To) || exit.To == zone) continue;
                    var key = (exit.To, (int)MathF.Floor(at.X / cell), (int)MathF.Floor(at.Z / cell));
                    if (!spots.TryGetValue(key, out var list)) spots[key] = list = new();
                    list.Add(at);
                }
        var middle = Land.GetCenter();
        var found = new List<Exit>();
        while (spots.Count > 0)
        {
            var piece = new List<Vector3>();
            var open = new Queue<(string To, int X, int Z)>([spots.Keys.First()]);
            string to = open.Peek().To;
            while (open.TryDequeue(out var key))
            {
                if (!spots.Remove(key, out var part)) continue;
                piece.AddRange(part);
                for (int dz = -2; dz <= 2; dz++)
                    for (int dx = -2; dx <= 2; dx++) open.Enqueue((key.To, key.X + dx, key.Z + dz));
            }
            // A line can cover a wide strip behind a border. Its near side is where people walk in.
            found.Add(new Exit(to, piece.MinBy(p => Flat(p.X, p.Z).DistanceSquaredTo(middle))));
        }

        // The floors miss a line that is thin or stands on a sill, like the portal to the Plane of Fear. Its volume shows it.
        var within = new Aabb(new Vector3(MinX, meta.Bounds.MinY - 5, MinZ), new Vector3(Width * PerPixel, meta.Bounds.MaxY - meta.Bounds.MinY + 35, Height * PerPixel));
        var missed = regions.LineVolumes(within).Where(v => !string.IsNullOrEmpty(v.Exit.To) && v.Exit.To != zone).Select(v => (v.Exit.To, v.Around)).ToList();
        while (missed.Count > 0)
        {
            var (to, around) = missed[^1];
            missed.RemoveAt(missed.Count - 1);
            for (int i = missed.Count - 1; i >= 0; i--)
                // Pieces that touch are one line.
                if (missed[i].To == to && around.Grow(1).Intersects(missed[i].Around))
                {
                    around = around.Merge(missed[i].Around);
                    missed.RemoveAt(i);
                    i = missed.Count;
                }
            if (found.Any(e => e.To == to && Apart(around, e.At) < SameWay)) continue;
            var center = around.GetCenter();
            // Of a wide one, the side towards the zone.
            var near = center;
            if (around.Size.X > SameWay) near.X = Math.Clamp(middle.Y, around.Position.X, around.End.X);
            if (around.Size.Z > SameWay) near.Z = Math.Clamp(-middle.X, around.Position.Z, around.End.Z);
            found.Add(new Exit(to, near));
        }
        return found;

        static float Apart(Aabb box, Vector3 at)
            => new Vector2(MathF.Max(0, MathF.Abs(box.GetCenter().X - at.X) - box.Size.X / 2), MathF.Max(0, MathF.Abs(box.GetCenter().Z - at.Z) - box.Size.Z / 2)).Length();
    }

    [GeneratedRegex(@"^(d|tm|ta|tau|t\d+)_")] private static partial Regex Prefix();
    [GeneratedRegex(@"tree|leaf|leav|branch|br\d|pine|cedar|palm|fern|bush|shrub|vine|viflat|oak|maple|willow|plant|mulberry|maranta|trebr|nekbr")] private static partial Regex LeafName();
    [GeneratedRegex(@"path|^xp\d|road|trail|coble|cobble|kpath|street")] private static partial Regex PathName();
    [GeneratedRegex(@"grass|xgra|grs|moss|lawn|field")] private static partial Regex GrassName();
    [GeneratedRegex(@"sand|beach|dune|desert")] private static partial Regex SandName();
    [GeneratedRegex(@"snow|ice|frost")] private static partial Regex SnowName();
    [GeneratedRegex(@"rock|canwall|cliff|mount|mnt|crag|cave|boulder")] private static partial Regex RockName();
    [GeneratedRegex(@"(?<!city|res|head|tomb|grave)stone\d*$|stump|firewood")] private static partial Regex LooseName();
    [GeneratedRegex(@"wood|plank|floor|flr|roof|brick|tile|wall|stair|step|marb|carpet|rug|metal|shingle|thatch|board|deck|dock|rivet|bridge|ramp|ceil|door|window|trim|pillar|column|beam|stone|platform|log")] private static partial Regex BuiltName();

    /// <summary>Some trees have crowns without holes in them.</summary>
    private static bool IsTree(MaterialMeta m) => m.Name.ToLowerInvariant() is var name && LeafName().IsMatch(name) && !BuiltName().IsMatch(name);

    private static (Ground, bool Leaf, bool Skip) Classify(MaterialMeta m, string zone, string zoneDir)
    {
        string name = Prefix().Replace(m.Name.Trim().ToLowerInvariant(), "");
        if (name.StartsWith(zone + "_", StringComparison.Ordinal)) name = name[(zone.Length + 1)..];
        if (name.Contains("invis")) return (Ground.None, false, true);
        if (WaterSurface.IsSlime(m.Name)) return (Ground.Slime, false, false);
        if (WaterSurface.Classify(m.Name, zone) != WaterSurface.Kind.None) return (Ground.Water, false, false);
        if (LavaSurface.Classify(m.Name) is LavaSurface.Kind.Pool or LavaSurface.Kind.Fall) return (Ground.Lava, false, false);
        if (SludgeSurface.Classify(m.Name)) return (Ground.Slime, false, false);
        if (name.Contains("sludge") || name.Contains("slime") || name.Contains("oily")) return (Ground.Slime, false, name.Contains("under"));
        if (m.AlphaMode != 0) return (Ground.None, LeafName().IsMatch(name), true);
        if (PathName().IsMatch(name)) return (Ground.Path, false, false);
        if (GrassName().IsMatch(name)) return (Ground.Grass, false, false);
        if (SandName().IsMatch(name)) return (Ground.Sand, false, false);
        if (SnowName().IsMatch(name)) return (Ground.Snow, false, false);
        if (RockName().IsMatch(name)) return (Ground.Rock, false, false);
        // Stones and stumps that lie about.
        if (m.Name.Contains("_obj_", StringComparison.OrdinalIgnoreCase) && LooseName().IsMatch(name)) return (Ground.Rock, false, false);
        // Without "obj" it belongs to the zone itself, and may as well be a hill. Settle finds out.
        if (BuiltName().IsMatch(name))
            return (name.StartsWith("obj") || m.Name.Contains("_obj_", StringComparison.OrdinalIgnoreCase) ? Ground.Floor : ByColour(m, zoneDir) switch { Ground.Grass => Ground.MaybeGrass, Ground.Earth or Ground.Sand => Ground.MaybeEarth, _ => Ground.MaybeRock }, false, false);
        if (name.Contains("dirt") || name.Contains("mud")) return (Ground.Earth, false, false);
        return (ByColour(m, zoneDir), false, false);
    }

    private const int TileSide = 32;
    /// <summary>
    /// Many paths are squares of ground with the path painted across. This tells which parts of the picture are path and not grass.
    /// Null when all of it is.
    /// </summary>
    private static bool[]? PathTile(MaterialMeta m, string zoneDir)
    {
        if (string.IsNullOrWhiteSpace(m.TextureFile) || m.TexWidth < TileSide || m.TexHeight < TileSide) return null;
        string file = Path.Combine(zoneDir, m.TextureFile.Replace('/', Path.DirectorySeparatorChar));
        if (!File.Exists(file) || File.ReadAllBytes(file) is var bytes && bytes.Length < m.TexWidth * m.TexHeight * 4) return null;
        var brown = new float[TileSide * TileSide];
        int wide = m.TexWidth / TileSide, high = m.TexHeight / TileSide;
        for (int i = 0; i < brown.Length; i++)
        {
            int sum = 0;
            for (int y = 0; y < high; y++)
                for (int x = 0; x < wide; x++)
                {
                    int at = ((i / TileSide * high + y) * m.TexWidth + i % TileSide * wide + x) * 4;
                    sum += bytes[at] - bytes[at + 1];
                }
            brown[i] = sum / (float)(wide * high);
        }
        // Neighbours are weighed in, or every tuft of grass would make a hole.
        var soft = new float[brown.Length];
        for (int i = 0; i < brown.Length; i++)
        {
            float sum = 0;
            for (int k = 0; k < 9; k++) sum += brown[Mathf.PosMod(i / TileSide + k / 3 - 1, TileSide) * TileSide + Mathf.PosMod(i % TileSide + k % 3 - 1, TileSide)];
            soft[i] = sum / 9;
        }
        float least = soft.Min(), most = soft.Max();
        if (most - least < 9) return null;
        return soft.Select(v => v > (least + most) / 2).ToArray();
    }

    /// <summary>Tells the ground from the average colour of its picture when the name says nothing.</summary>
    private static Ground ByColour(MaterialMeta m, string zoneDir)
    {
        if (string.IsNullOrWhiteSpace(m.TextureFile)) return Ground.Earth;
        string file = Path.Combine(zoneDir, m.TextureFile.Replace('/', Path.DirectorySeparatorChar));
        if (!File.Exists(file)) return Ground.Earth;
        byte[] bytes = File.ReadAllBytes(file);
        long r = 0, g = 0, b = 0, n = 0;
        for (int i = 0; i + 3 < bytes.Length; i += 4 * 37) { r += bytes[i]; g += bytes[i + 1]; b += bytes[i + 2]; n++; }
        if (n == 0) return Ground.Earth;
        (r, g, b) = (r / n, g / n, b / n);
        return g > r * 1.08f && g > b * 1.08f ? Ground.Grass : r > 165 && g > 165 && b > 165 ? Ground.Snow : r > 140 && r > b * 1.25f ? Ground.Sand : Ground.Earth;
    }
}
