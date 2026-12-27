using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Player;
using CampCheck.Shared;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Headless verification of everything that does not need a GPU: cache load, mesh/LOD node construction,
/// collision faces, map texture, mob split, animation playback, deterministic simulation, HUD/map toggles,
/// and the Phase 1 player controller (settle, move, jump, step-up, fall rescue, camera and map marker).
/// It never claims real FPS or load-time numbers.
/// </summary>
public static class SelfTestRunner
{
    internal static async Task<bool> CheckSlopes(Node host, WorldSession world)
    {
        var player = world.Player!;
        var ramp = new StaticBody3D();
        ramp.AddChild(new CollisionShape3D { Shape=new BoxShape3D { Size=new Vector3(60,1,60) } });
        host.AddChild(ramp);
        var center = world.PlayerSpawn + Vector3.Up*300;
        var tree = host.GetTree();
        bool passed = true;
        int falls = 0;
        foreach (int angle in new[] { 0, 45, 60, 70, 80 })
        {
            ramp.Rotation = Vector3.Back * Mathf.DegToRad(angle);
            var normal = ramp.Basis.Y;
            ramp.GlobalPosition = center - normal*.5f;
            player.SetTestInput(Vector2.Zero);
            player.TeleportTo(center + normal*(player.CapsuleRadiusMeters+.01f) - Vector3.Up*player.CapsuleRadiusMeters);
            for (int i=0;i<12;i++) await host.ToSignal(tree,SceneTree.SignalName.PhysicsFrame);
            foreach (var input in new[] { Vector2.Right, Vector2.Left, Vector2.One.Normalized(), Vector2.Down })
            {
                world.CameraRig.AddYaw(-world.CameraRig.Yaw);
                player.SetTestInput(input);
                var start = player.GlobalPosition;
                const int ticks = 12;
                for (int i=0;i<ticks;i++)
                {
                    await host.ToSignal(tree,SceneTree.SignalName.PhysicsFrame);
                    if (player.CurrentState == AvatarAnimState.Fall) falls++;
                }
                var move = player.GlobalPosition-start;
                // At camera yaw zero, right is +X and forward is -Z.
                var heading = new Vector2(move.X,-move.Z).Normalized();
                float ratio = new Vector2(move.X,move.Z).Length()*Engine.PhysicsTicksPerSecond/ticks/player.MoveSpeedMetersPerSecond;
                // Ground covered: full up to 65 degrees, on slopes as on stairs, and less on steeper ones.
                float expected = PlayerController.GroundVelocity(new Vector3(input.X,0,-input.Y),normal) is var v && angle>60 ? new Vector2(v.X,v.Z).Length() : 1f;
                if (!player.IsGrounded || heading.DistanceTo(input)>.02f || Math.Abs(ratio-expected)>.025f)
                {
                    GD.PrintErr($"Slope {angle} input={input} heading={heading} speed={ratio:F3} floor={player.IsGrounded}");
                    passed=false;
                }
            }
        }
        ramp.Rotation = Vector3.Zero;
        ramp.GlobalPosition = center - Vector3.Up*.5f;
        player.SetTestInput(Vector2.Zero);
        player.TeleportTo(center + Vector3.Up*60f);
        int rescues = player.FallRescueCount;
        for (int i=0;i<3*Engine.PhysicsTicksPerSecond;i++)
            await host.ToSignal(tree,SceneTree.SignalName.PhysicsFrame);
        bool landed = player.IsGrounded && player.FallRescueCount == rescues &&
            Math.Abs(player.GlobalPosition.Y-center.Y)<.1f;
        player.GlobalPosition = new Vector3(center.X,world.LowestCollisionY-5f,center.Z);
        for (int i=0;i<3;i++) await host.ToSignal(tree,SceneTree.SignalName.PhysicsFrame);
        bool rescued = player.FallRescueCount == rescues+1 && player.GlobalPosition.DistanceTo(center)<1f;
        GD.Print($"Slope checks passed: {passed}, long fall landed: {landed}, below-zone rescue: {rescued}");
        GD.Print($"Slope ticks with the falling animation: {falls}");
        passed &= landed && rescued && falls == 0;
        return passed;
    }

    internal static void CheckCombatPanels(Node host, List<string> errors)
    {
        var root = new Control { Size = new Vector2(1280,720) };
        host.AddChild(root);
        try
        {
            var target = Folio.At(root,new PlayerFrame("target"),450,300,456,112);
            FloatingPanel.AttachHud(target,"target",.88f);
            var buff = new ActiveEffect { Id="song:bard_selos_accelerando", Name="Speed", DurationSeconds=12, RemainingSeconds=9, RunSpeedPct=20 };
            var debuff = new ActiveEffect { Id="slow", Name="Slow", DurationSeconds=8, RemainingSeconds=7, IsDebuff=true, SlowPct=25 };
            var good = Folio.At(root,new EffectStrip(false),0,0,304,41);
            var bad = Folio.At(root,new EffectStrip(true),310,0,304,41);
            var enemies = Folio.At(root,new ExtendedTargets(),0,140,320,44);
            bool HasText(Node panel,string value) => panel.FindChildren("*","Label",true,false).OfType<Label>().Any(l=>l.Text==value);
            good.Sync([buff,debuff]);
            bad.Sync([buff,debuff]);
            if (!HasText(good,"9s") || HasText(good,"7s") || !HasText(bad,"7s") || HasText(bad,"9s"))
                errors.Add("Player effect panels did not separate buffs and debuffs.");
            if (good.Size.X >= 304 || bad.Size.X >= 304 || HasText(good,"BUFFS") || HasText(bad,"DEBUFFS"))
                errors.Add("Effect panels did not fit one effect.");
            good.Sync([]);
            if (good.Visible) errors.Add("Empty effect strip remained visible.");
            target.ShowUnit("First",7,10,effects:[buff,debuff]);
            if (!HasText(target,"9s") || !HasText(target,"7s") || HasText(target,"Speed"))
                errors.Add("Target effects should show only icons and timers.");
            buff.RemainingSeconds=4;
            target.ShowUnit("Second",8,10,effects:[buff]);
            if (target.DisplayName!="Second" || !HasText(target,"4s") || HasText(target,"7s"))
                errors.Add("Changing targets left stale effects.");
            var one=new CombatMob { Name="First", DefId="one", Aggroed=true };
            var two=new CombatMob { Name="Second", DefId="two", Aggroed=false };
            enemies.Sync([one,two],null);
            if (!HasText(enemies,"First") || HasText(enemies,"Second")) errors.Add("Extended target list included incorrect enemies.");
            one.Hp=0;
            two.Aggroed=true;
            enemies.Sync([one,two],two);
            if (HasText(enemies,"First") || !HasText(enemies,"Second")) errors.Add("Extended target list did not follow aggro changes.");
        }
        finally { root.Free(); }
    }

    /// <summary>Every LOD tier of neighboring cells must keep the same vertices along their shared edge.</summary>
    private static bool CellBordersStitched(WorldSession session, ZoneCacheMeta meta, out int edges, out int mismatches)
    {
        edges = 0;
        mismatches = 0;
        byte[][] bytes = ZoneCacheReader.ReadCellFiles(ZoneCacheReader.ZoneDir(session.CacheRoot, session.ZoneCode), meta);
        var cells = new Dictionary<(int X, int Z), CellFileData>();
        var cellMetas = new Dictionary<(int X, int Z), CellMeta>();
        for (int i = 0; i < meta.Cells.Count; i++)
        {
            CellMeta cellMeta = meta.Cells[i];
            cellMetas[(cellMeta.X, cellMeta.Z)] = cellMeta;
            cells[(cellMeta.X, cellMeta.Z)] = ZoneBinary.ReadCell(bytes[i]);
        }
        foreach (var pair in cells)
        {
            CellMeta cell = cellMetas[pair.Key];
            foreach ((int dx, int dz) in new[] { (1, 0), (0, 1) })
            {
                if (!cells.TryGetValue((cell.X + dx, cell.Z + dz), out CellFileData? neighbor)) continue;
                edges++;
                bool verticalEdge = dx == 1;
                float edge = verticalEdge ? (cell.X + 1) * meta.CellSize : (cell.Z + 1) * meta.CellSize;
                var a = BorderVertices(pair.Value, edge, verticalEdge);
                var b = BorderVertices(neighbor, edge, verticalEdge);
                foreach (var tierA in a)
                foreach (var tierB in b)
                    if (!SameBorder(tierA.Value, tierB.Value)) mismatches++;
            }
        }
        return edges > 0 && mismatches == 0;
    }

    private static Dictionary<int, List<(int Mat, float A, float B)>> BorderVertices(CellFileData cell, float edge, bool verticalEdge)
    {
        const float tolerance = 0.02f;
        var result = new Dictionary<int, List<(int, float, float)>>();
        foreach (MeshLodData lod in cell.Lods)
        {
            var list = new List<(int, float, float)>();
            foreach (MeshSurfaceData s in lod.Surfaces)
            {
                for (int v = 0; v < s.VertexCount; v++)
                {
                    float x = s.Positions[v * 3];
                    float y = s.Positions[v * 3 + 1];
                    float z = s.Positions[v * 3 + 2];
                    float a, b;
                    if (verticalEdge)
                    {
                        if (MathF.Abs(x - edge) > tolerance) continue;
                        a = y; b = z;
                    }
                    else
                    {
                        if (MathF.Abs(z - edge) > tolerance) continue;
                        a = x; b = y;
                    }
                    // Clipped triangles repeat shared vertices per triangle. Only the unique border
                    // points matter for the seam.
                    if (!list.Any(q => q.Item1 == s.MaterialId && MathF.Abs(q.Item2 - a) <= 1e-3f && MathF.Abs(q.Item3 - b) <= 1e-3f))
                        list.Add((s.MaterialId, a, b));
                }
            }
            result[lod.Tier] = list;
        }
        return result;
    }

    private static bool SameBorder(List<(int Mat, float A, float B)> a, List<(int Mat, float A, float B)> b)
    {
        if (a.Count != b.Count) return false;
        const float tolerance = 0.01f;
        var used = new bool[b.Count];
        foreach (var p in a)
        {
            bool found = false;
            for (int i = 0; i < b.Count; i++)
            {
                if (used[i]) continue;
                var q = b[i];
                if (q.Mat != p.Mat || MathF.Abs(q.A - p.A) > tolerance || MathF.Abs(q.B - p.B) > tolerance) continue;
                used[i] = true;
                found = true;
                break;
            }
            if (!found) return false;
        }
        return true;
    }

    private static (long X, long Y, long Z) PointKey(float x, float y, float z)
        => ((long)MathF.Round(x * 1000f), (long)MathF.Round(y * 1000f), (long)MathF.Round(z * 1000f));

    private static bool KeyLess((long X, long Y, long Z) a, (long X, long Y, long Z) b)
        => a.X != b.X ? a.X < b.X : a.Y != b.Y ? a.Y < b.Y : a.Z < b.Z;

    /// <summary>Vertices on edges used by one tier-0 triangle (zone rim, outside wall, cutouts).</summary>
    private static HashSet<(long X, long Y, long Z)> OpenBoundaryPoints(List<MeshSurfaceData> surfaces)
    {
        var edges = new Dictionary<((long X, long Y, long Z) A, (long X, long Y, long Z) B), int>();
        void AddEdge((long X, long Y, long Z) a, (long X, long Y, long Z) b)
        {
            if (a == b) return;
            var key = KeyLess(a, b) ? (a, b) : (b, a);
            edges.TryGetValue(key, out int count);
            edges[key] = count + 1;
        }
        foreach (MeshSurfaceData s in surfaces)
        {
            for (int i = 0; i + 2 < s.Indices.Length; i += 3)
            {
                int ia = s.Indices[i], ib = s.Indices[i + 1], ic = s.Indices[i + 2];
                if (ia < 0 || ib < 0 || ic < 0 || ia >= s.VertexCount || ib >= s.VertexCount || ic >= s.VertexCount) continue;
                var pa = new System.Numerics.Vector3(s.Positions[ia * 3], s.Positions[ia * 3 + 1], s.Positions[ia * 3 + 2]);
                var pb = new System.Numerics.Vector3(s.Positions[ib * 3], s.Positions[ib * 3 + 1], s.Positions[ib * 3 + 2]);
                var pc = new System.Numerics.Vector3(s.Positions[ic * 3], s.Positions[ic * 3 + 1], s.Positions[ic * 3 + 2]);
                if (System.Numerics.Vector3.Cross(pb - pa, pc - pa).LengthSquared() < 1e-14f) continue;
                var ka = PointKey(pa.X, pa.Y, pa.Z);
                var kb = PointKey(pb.X, pb.Y, pb.Z);
                var kc = PointKey(pc.X, pc.Y, pc.Z);
                AddEdge(ka, kb);
                AddEdge(kb, kc);
                AddEdge(kc, ka);
            }
        }
        var result = new HashSet<(long X, long Y, long Z)>();
        foreach (var pair in edges)
        {
            if (pair.Value != 1) continue;
            result.Add(pair.Key.A);
            result.Add(pair.Key.B);
        }
        return result;
    }

    /// <summary>
    /// Every vertex on an open tier-0 mesh edge (zone rim, outside wall, cutouts) must stay in every
    /// LOD tier of its cell, so far tiers keep the same outline and cannot open holes along the edge.
    /// </summary>
    private static bool OpenBoundariesPreserved(WorldSession session, ZoneCacheMeta meta, out int tierPoints, out int missing)
    {
        tierPoints = 0;
        missing = 0;
        byte[][] bytes = ZoneCacheReader.ReadCellFiles(ZoneCacheReader.ZoneDir(session.CacheRoot, session.ZoneCode), meta);
        for (int i = 0; i < bytes.Length; i++)
        {
            CellFileData file = ZoneBinary.ReadCell(bytes[i]);
            MeshLodData? tier0 = file.Lods.FirstOrDefault(l => l.Tier == 0);
            if (tier0 == null) continue;
            HashSet<(long X, long Y, long Z)> boundary = OpenBoundaryPoints(tier0.Surfaces);
            if (boundary.Count == 0) continue;
            foreach (MeshLodData lod in file.Lods)
            {
                if (lod.Tier == 0) continue;
                var present = new HashSet<(long X, long Y, long Z)>();
                foreach (MeshSurfaceData s in lod.Surfaces)
                {
                    for (int k = 0; k < s.Indices.Length; k++)
                    {
                        int v = s.Indices[k];
                        if (v < 0 || v >= s.VertexCount) continue;
                        present.Add(PointKey(s.Positions[v * 3], s.Positions[v * 3 + 1], s.Positions[v * 3 + 2]));
                    }
                }
                foreach (var p in boundary)
                {
                    tierPoints++;
                    if (!present.Contains(p)) missing++;
                }
            }
        }
        return tierPoints > 0 && missing == 0;
    }

    public static async Task RunAsync(Node host, CmdLineOptions opts, LoadingScreen? loading)
    {
        int passed = 0, failed = 0;
        void Check(bool condition, string message)
        {
            if (condition)
            {
                passed++;
                GD.Print("SELF_TEST ok: " + message);
            }
            else
            {
                failed++;
                GD.PrintErr("SELF_TEST FAIL: " + message);
            }
        }

        try
        {
            // The talk, quest and shop checks need Kelethin's people. Without a zone the first converted one would open.
            if (string.IsNullOrEmpty(opts.Zone) && CacheLayout.IsCacheCurrent(EqAssetsIndex.ResolveCacheRoot(opts.Cache), "gfaydark")) opts.Zone = "gfaydark";
            WorldSession session = await WorldSession.BuildAsync((CampCheckApp)host, opts, benchmarkMode: false, loading);
            ZoneCacheMeta meta = session.Meta;

            Check(meta.FormatVersion == CacheFormat.Version, $"zone.json format version is {meta.FormatVersion}");
            Check(!string.IsNullOrWhiteSpace(meta.ZoneCode) && session.ZoneCode == meta.ZoneCode, $"zone code '{session.ZoneCode}' matches metadata");
            Check(meta.Cells.Count > 0 && meta.CellSize > 0f, $"zone has {meta.Cells.Count} cells at {meta.CellSize:0} m");

            bool tiersValid = meta.Cells.Count > 0;
            int tier0Triangles = 0;
            foreach (CellMeta cell in meta.Cells)
            {
                bool hasTier0 = false;
                var seenTiers = new HashSet<int>();
                foreach (LodMeta lod in cell.Lods)
                {
                    if (lod.Tier < 0 || lod.Tier > 2) tiersValid = false;
                    seenTiers.Add(lod.Tier);
                    if (lod.Tier == 0) { tier0Triangles += lod.Triangles; hasTier0 = true; }
                }
                if (cell.Lods.Count == 0 || !hasTier0 || seenTiers.Count != cell.Lods.Count) tiersValid = false;
            }
            Check(tiersValid, "every cell has a tier 0 LOD and only known LOD tiers (0/1/2)");
            var drawn = session.Zone.GetChildren().OfType<MeshInstance3D>().ToList();
            Check(session.Zone.BlockCount > 0 && drawn.Count == session.Zone.BlockCount && session.Zone.DrawCount < meta.Cells.Sum(c => c.Lods.Sum(l => l.Surfaces)) / 3,
                $"the zone is drawn in {session.Zone.DrawCount} pieces instead of {meta.Cells.Sum(c => c.Lods.Sum(l => l.Surfaces))}");
            Check(drawn.All(d => d.VisibilityRangeEnd == 0f), "every block of the zone shows at any distance");
            var unseen = meta.Materials.Where(m => m.AlphaMode == MaterialAlphaModes.Blend && m.BaseColorFactor is [_, _, _, 0f]).Select(m => m.Id).ToHashSet();
            byte[][] baked = ZoneCacheReader.ReadCellFiles(ZoneCacheReader.ZoneDir(session.CacheRoot, session.ZoneCode), meta);
            int left = baked.Sum(b => ZoneBinary.ReadCell(b).Lods.First(l => l.Tier == 0).Surfaces.Where(s => unseen.Contains(s.MaterialId)).Sum(s => s.TriangleCount));
            Check(session.Zone.Triangles - session.Zone.Undersides + session.Fire.CardTriangles + left == tier0Triangles && tier0Triangles > 0,
                $"triangles on the graphics card: {session.Zone.Triangles:N0}, undersides added: {session.Zone.Undersides:N0}, fire cards replaced: {session.Fire.CardTriangles:N0}, invisible ones left out: {left:N0}");
            OpenFloorChecks.Rules(Check);
            Check(meta.Stats.Tier2Triangles < meta.Stats.Tier0Triangles, $"LOD reduces triangles: tier0={meta.Stats.Tier0Triangles:N0} → tier2={meta.Stats.Tier2Triangles:N0}");
            bool stitched = CellBordersStitched(session, meta, out int stitchedEdges, out int seamMismatches);
            Check(stitched, $"shared cell borders stitch across LOD tiers ({stitchedEdges} edges, {seamMismatches} mismatches)");
            bool rimPreserved = OpenBoundariesPreserved(session, meta, out int rimTierPoints, out int rimMissing);
            Check(rimPreserved, $"open mesh edges keep the tier-0 outline in every LOD tier ({rimTierPoints} tier points, {rimMissing} missing)");

            Check(session.CollisionShape != null, "collision ConcavePolygonShape3D exists");
            Check(session.CollisionFaceCount == meta.Collision.Triangles && session.CollisionFaceCount > 0,
                $"collision faces {session.CollisionFaceCount:N0} match zone.json ({meta.Collision.Triangles:N0})");

            Check(session.Map.Width == meta.Map.Width && session.Map.Height == meta.Map.Height && session.Map.Width >= 128,
                $"map grid is {session.Map.Width}×{session.Map.Height}");
            Check(session.Map.Rgba.Length == session.Map.Width * session.Map.Height * 4 && session.Map.Heights.Length == session.Map.Width * session.Map.Height,
                "map pixel and height buffers are complete");
            var drawnMap = await session.MapTask!;
            Check(drawnMap.HeightTexture.GetWidth() == drawnMap.Width && drawnMap.Land.HasArea() && drawnMap.Exits.Count > 0,
                $"zone map drawn at {drawnMap.Width}×{drawnMap.Height} with {drawnMap.Exits.Count} ways out and {drawnMap.TreeCount} trees in {drawnMap.BuildMs:0} ms");
            Check(session.TextureCount > 0 && session.TextureFallbackCount == 0,
                $"zone/mob textures loaded from cache: {session.TextureCount}, fallbacks: {session.TextureFallbackCount}");

            Check(session.CheckFloorIndex(), "indexed floor heights match full triangle scans at 40 locations");
            int count = session.Simulation.Count;
            Check(count == opts.Mobs && count >= 1 && count <= 500, $"mob count is {count} (Phase 0 gate range 300–500; --mobs 500 is default)");
            Check(session.Mobs.TotalMobs == count, $"MobManager owns {session.Mobs.TotalMobs} simulation mobs");
            Check(session.Mobs.HasMultiMesh && session.Mobs.FarInstanceCount == count, $"far MultiMesh has {session.Mobs.FarInstanceCount} preallocated instances");
            Check(session.Mobs.FarSurfaceCount >= 1 && session.Mobs.FarSurfaceCount <= meta.Mob.Materials.Count,
                $"far MultiMesh uses {session.Mobs.FarSurfaceCount} material surface(s) for {meta.Mob.FarTriangles:N0} triangles");
            Check(session.Mobs.NearCount + session.Mobs.FarCount == count, $"near/far split is complete: {session.Mobs.NearCount} + {session.Mobs.FarCount} = {count}");
            Check(session.Mobs.NearCount <= opts.NearLimit, $"near skinned mobs {session.Mobs.NearCount} ≤ --near {opts.NearLimit}");
            if (opts.NearLimit > 0 && opts.NearDistance >= 10f)
                Check(session.Mobs.NearCount > 0, $"near skinned mobs spawned around the camera: {session.Mobs.NearCount}");
            Check(session.Mobs.NearCount == 0 || session.Mobs.NearAnimationCount == session.Mobs.NearCount,
                $"near actors playing AnimationPlayer: {session.Mobs.NearAnimationCount} / {session.Mobs.NearCount}");
            Check(meta.Mob.FarTriangles > 0 && meta.Mob.FarTriangles <= meta.Mob.FarSourceTriangles,
                $"far LOD triangle count {meta.Mob.FarTriangles:N0} ≤ source {meta.Mob.FarSourceTriangles:N0}");

            // Deterministic simulation: two independent identical simulations must stay bit-identical.
            var a = new MobSimulation(count, session.Simulation.Focus, meta.Focus.Y, session.Map);
            var b = new MobSimulation(count, session.Simulation.Focus, meta.Focus.Y, session.Map);
            var startPos = new System.Numerics.Vector3[count];
            for (int i = 0; i < count; i++) startPos[i] = a.Mobs[i].Position;
            for (int step = 0; step < 180; step++)
            {
                a.Tick(1f / 60f);
                b.Tick(1f / 60f);
            }
            float maxDelta = 0f, maxMove = 0f;
            for (int i = 0; i < count; i++)
            {
                maxDelta = MathF.Max(maxDelta, System.Numerics.Vector3.Distance(a.Mobs[i].Position, b.Mobs[i].Position));
                maxMove = MathF.Max(maxMove, System.Numerics.Vector3.Distance(a.Mobs[i].Position, startPos[i]));
            }
            Check(maxDelta == 0f, $"{count}-mob simulation is deterministic over 180 ticks (max delta {maxDelta})");
            Check(maxMove > 0.05f, $"mobs move along orbit paths over 3 s (max displacement {maxMove:0.00} m)");

            // Advance the live session simulation and make sure rendered transforms stay in sync.
            double elapsedBefore = session.Simulation.ElapsedSeconds;
            var firstBefore = session.Simulation.Mobs[0].Position;
            for (int step = 0; step < 30; step++) session.Simulation.Tick(1f / 30f);
            session.Mobs.SyncNow();
            Check(session.Simulation.ElapsedSeconds > elapsedBefore + 0.9, $"live simulation advanced to {session.Simulation.ElapsedSeconds:0.00} s");
            Check(System.Numerics.Vector3.Distance(session.Simulation.Mobs[0].Position, firstBefore) > 0.001f, "mob 0 moved after live ticks");
            Check(session.Mobs.NearCount > 0 || opts.NearLimit == 0, "near actors remain after ticking");
            if (opts.NearLimit > 0 && opts.NearDistance >= 10f)
                Check(session.Mobs.NearAnimationCount == session.Mobs.NearCount, $"near AnimationPlayers still active after ticks: {session.Mobs.NearAnimationCount} / {session.Mobs.NearCount}");

            Check(session.Hud.Minimap != null && session.Hud.WorldMap != null, "HUD minimap and world-map canvas exist");
            bool mapBefore = session.Hud.WorldMapVisible;
            session.Hud.ToggleWorldMap();
            bool mapOpen = session.Hud.WorldMapVisible;
            session.Hud.ToggleWorldMap();
            bool mapClosed = session.Hud.WorldMapVisible;
            Check(!mapBefore && mapOpen && !mapClosed, "world map overlay toggles open and closed");

            // Phase 1: player controller on the zone's triangle collision.
            var player = session.Player;
            Check(player != null, "interactive session creates a player controller");
            if (player != null)
            {
                async Task WaitPhysics(int frames)
                {
                    for (int i = 0; i < frames; i++)
                        await host.ToSignal(host.GetTree(), SceneTree.SignalName.PhysicsFrame);
                }

                Check(player is CharacterBody3D && player.CollisionLayer == 2 && player.CollisionMask == (1 | ZoneDoors.SolidLayer),
                    "player is a CharacterBody3D on layer 2 colliding with the zone (layer 1)");
                Check(player.VisualHeightMeters > 1.5f && player.VisualHeightMeters < 2.2f,
                    $"player avatar height {player.VisualHeightMeters:0.00} m (model scale {player.ModelScale:0.0000})");
                Check(player.AnimationPlayerCount > 0,
                    $"player avatar has {player.AnimationPlayerCount} AnimationPlayer(s): idle '{player.IdleClip}', walk '{player.WalkClip}', run '{player.RunClip}'");
                Check(session.CameraRig.IsFollowingPlayer, "third-person camera follows the player");

                await WaitPhysics(24);
                Check(player.IsGrounded, $"player settles on zone collision at ({player.GlobalPosition.X:0.0}, {player.GlobalPosition.Y:0.0}, {player.GlobalPosition.Z:0.0})");
                Check(session.Map.Contains(player.GlobalPosition.X, player.GlobalPosition.Z), "player spawn is inside the zone map");
                float groundError = MathF.Abs(player.GlobalPosition.Y - session.Map.SampleHeight(player.GlobalPosition.X, player.GlobalPosition.Z, player.GlobalPosition.Y));
                Check(groundError < 1.5f, $"player spawn height matches the baked ground (error {groundError:0.00} m)");

                await host.ToSignal(host.GetTree(), SceneTree.SignalName.ProcessFrame);
                Vector3 camTarget = session.CameraRig.Target;
                float trackError = new Vector2(camTarget.X - player.GlobalPosition.X, camTarget.Z - player.GlobalPosition.Z).Length();
                float camDistance = session.CameraRig.Camera.GlobalPosition.DistanceTo(player.GlobalPosition + Vector3.Up * 1.55f);
                Check(trackError < 0.25f && camDistance > 2f && camDistance < 12f,
                    $"camera follows the player ({camDistance:0.0} m from pivot, track error {trackError:0.00} m)");

                session.Process(1.0 / 60.0);
                session.Hud.ToggleWorldMap();
                session.Process(1.0 / 60.0);
                session.Hud.ToggleWorldMap();
                Check(session.Hud.Minimap!.View is { HasPlayer: true, HasMap: true } && session.Hud.WorldMap.View is { HasPlayer: true, HasMap: true }, "minimap and world map show the zone and the player");

                Check(PlayerController.ResolveLateral(-1, false, true) == (-1f, 0f)
                    && PlayerController.ResolveLateral(1, false, true) == (1f, 0f)
                    && PlayerController.ResolveLateral(1, true, false) == (1f, 0f)
                    && PlayerController.ResolveLateral(1, false, false) == (0f, -1f),
                    "RMB or Ctrl strafes and unmodified A/D turns");
                var rig = session.CameraRig;
                float startYaw = rig.Yaw;
                foreach (bool enabled in new[] { false, true })
                {
                    rig.RecenterOnForward = enabled;
                    using var press = new InputEventMouseButton { ButtonIndex = MouseButton.Left, Pressed = true };
                    using var drag = new InputEventMouseMotion { Relative = new Vector2(120,0) };
                    rig._UnhandledInput(press);
                    rig._UnhandledInput(drag);
                    float orbit = rig.Yaw;
                    rig.OnForwardMovement();
                    bool stayed = rig.Yaw == orbit && Math.Abs(orbit - startYaw) > .1f;
                    press.Pressed = false;
                    rig._UnhandledInput(press);
                    rig.OnForwardMovement();
                    Check(stayed && Mathf.IsEqualApprox(rig.Yaw, enabled ? startYaw : orbit),
                        $"camera preserves active drag and respects recenter={enabled} after release");
                }
                rig.RecenterOnForward = false;
                foreach (var first in new[]{MouseButton.Left,MouseButton.Right})
                {
                    using var firstPress=new InputEventMouseButton {ButtonIndex=first,Pressed=true};
                    using var secondPress=new InputEventMouseButton {ButtonIndex=first==MouseButton.Left?MouseButton.Right:MouseButton.Left,Pressed=true};
                    using var motion=new InputEventMouseMotion {Relative=new Vector2(72,0)};
                    rig._UnhandledInput(firstPress);
                    rig._UnhandledInput(motion);
                    rig._UnhandledInput(secondPress);
                    rig._UnhandledInput(motion);
                    var origin=player.GlobalPosition;
                    var heading=new Vector3(-MathF.Sin(rig.Yaw),0,-MathF.Cos(rig.Yaw));
                    await WaitPhysics(12);
                    bool aligned=rig.MouseRun && (player.GlobalPosition-origin).Dot(heading)>.2f &&
                        MathF.Cos(player.FacingYaw-rig.Yaw-MathF.PI)>.999f;
                    firstPress.Pressed=false;
                    rig._UnhandledInput(firstPress);
                    secondPress.Pressed=false;
                    rig._UnhandledInput(secondPress);
                    Check(aligned && !rig.MouseRun,$"Both mouse buttons run along camera heading ({first} first), release stops");
                    player.TeleportTo(origin);
                    rig.AddYaw(startYaw-rig.Yaw);
                    player.SetFacingYaw(startYaw+MathF.PI);
                    await WaitPhysics(4);
                }
                // Run forward (camera-relative) for 0.5 s.
                Vector3 beforeMove = player.GlobalPosition;
                player.SetTestInput(new Vector2(0f, 1f), jumpHeld: false, walk: false);
                await WaitPhysics(30);
                player.ClearTestInput();
                float moved = new Vector2(player.GlobalPosition.X - beforeMove.X, player.GlobalPosition.Z - beforeMove.Z).Length();
                Check(moved > 1.0f, $"player runs forward with input ({moved:0.00} m in 0.5 s)");
                Check(player.GlobalPosition.Y > session.Map.MinHeight - 5f, "player stays on the zone floor after moving");
                await WaitPhysics(8);
                await host.ToSignal(host.GetTree(), SceneTree.SignalName.ProcessFrame);
                float movedTargetError = new Vector2(session.CameraRig.Target.X - player.GlobalPosition.X, session.CameraRig.Target.Z - player.GlobalPosition.Z).Length();
                Check(movedTargetError < 0.25f, $"camera target follows the player after moving ({movedTargetError:0.00} m error)");

                // Jump.
                float jumpStartY = player.GlobalPosition.Y;
                float maxJumpY = jumpStartY;
                player.SetTestInput(Vector2.Zero, jumpHeld: true, walk: false);
                for (int i = 0; i < 4; i++)
                {
                    await host.ToSignal(host.GetTree(), SceneTree.SignalName.PhysicsFrame);
                    maxJumpY = MathF.Max(maxJumpY, player.GlobalPosition.Y);
                }
                player.SetTestInput(Vector2.Zero, jumpHeld: false, walk: false);
                for (int i = 0; i < 60; i++)
                {
                    await host.ToSignal(host.GetTree(), SceneTree.SignalName.PhysicsFrame);
                    maxJumpY = MathF.Max(maxJumpY, player.GlobalPosition.Y);
                }
                player.ClearTestInput();
                Check(maxJumpY - jumpStartY > 0.6f, $"player jumps ({maxJumpY - jumpStartY:0.00} m rise)");
                Check(player.IsGrounded, "player lands after jumping");
                await WaitPhysics(8);

                // Step-up: put a temporary 0.30 m box lip ahead of the player (along camera forward).
                Vector3 stepStart = player.GlobalPosition;
                Vector3 forward = new(-MathF.Sin(session.CameraRig.Yaw), 0f, -MathF.Cos(session.CameraRig.Yaw));
                const float stepRise = 0.30f;
                const float boxHeight = 0.50f;
                var stepBody = new StaticBody3D { Name = "SelfTestStep", CollisionLayer = 1, CollisionMask = 1 };
                const float boxLength = 2.4f;
                stepBody.AddChild(new CollisionShape3D { Shape = new BoxShape3D { Size = new Vector3(3.0f, boxHeight, boxLength) } });
                // Align the box with the run direction so the capsule hits a flat face, not a corner.
                // Near face is 0.75 m ahead; the box is long enough to stay on top for the whole run window.
                stepBody.Rotation = new Vector3(0f, session.CameraRig.Yaw, 0f);
                stepBody.Position = stepStart + forward * (0.75f + boxLength * 0.5f) + Vector3.Up * (stepRise - boxHeight * 0.5f);
                session.WorldRoot.AddChild(stepBody);
                await WaitPhysics(2);
                Vector3 beforeStep = player.GlobalPosition;
                player.SetTestInput(new Vector2(0f, 1f), jumpHeld: false, walk: false);
                await WaitPhysics(20);
                player.ClearTestInput();
                float stepAdvance = new Vector2(player.GlobalPosition.X - beforeStep.X, player.GlobalPosition.Z - beforeStep.Z).Length();
                float stepGain = player.GlobalPosition.Y - beforeStep.Y;
                Check(stepGain > 0.15f && stepGain < 0.6f && stepAdvance > 0.7f,
                    $"player steps up a 0.30 m lip (+{stepGain:0.00} m, {stepAdvance:0.00} m forward)");
                stepBody.QueueFree();
                await WaitPhysics(45);

                // Fall rescue.
                int rescuesBefore = player.FallRescueCount;
                Vector3 safePos = player.LastSafePosition;
                player.GlobalPosition = new Vector3(safePos.X, session.LowestCollisionY - player.CapsuleHeightMeters - 1f, safePos.Z);
                await WaitPhysics(3);
                Check(player.FallRescueCount == rescuesBefore + 1, $"fall rescue triggers below the zone (count {player.FallRescueCount})");
                Check(player.GlobalPosition.DistanceTo(safePos) < 3f, "fall rescue returns the player to the last safe ground");
                await WaitPhysics(10);

                // Shift walk is slower than running.
                Vector3 walkStart = player.GlobalPosition;
                player.SetTestInput(new Vector2(0f, 1f), jumpHeld: false, walk: true);
                await WaitPhysics(30);
                player.ClearTestInput();
                float walked = new Vector2(player.GlobalPosition.X - walkStart.X, player.GlobalPosition.Z - walkStart.Z).Length();
                Check(walked > 0.5f && walked < moved * 0.65f, $"Shift walks slower than running ({walked:0.00} m vs {moved:0.00} m in 0.5 s)");
                await WaitPhysics(5);
            }

            // Pump a few real process frames with the runtime's own per-frame code.
            for (int frame = 0; frame < 6; frame++)
            {
                session.Process(1.0 / 60.0);
                await host.ToSignal(host.GetTree(), SceneTree.SignalName.ProcessFrame);
            }
            Check(session.Simulation.ElapsedSeconds > 1.0, $"session.Process ticks simulation through frames ({session.Simulation.ElapsedSeconds:0.00} s)");

            // ----- Canonical zone scale and character facing.
            Check(MathF.Abs(meta.UnitScale - 3.048f) < 0.02f, $"canonical zone unit scale is 3.048 m per raw unit ({meta.UnitScale:0.0000})");
            if (session.Player != null)
            {
                async Task WaitFaceFrames(int frames)
                {
                    for (int i = 0; i < frames; i++) await host.ToSignal(host.GetTree(), SceneTree.SignalName.PhysicsFrame);
                }
                PlayerController fp = session.Player;
                Vector3 faceStart = fp.GlobalPosition;
                fp.SetTestInput(new Vector2(0f, 1f), jumpHeld: false, walk: false);
                await WaitFaceFrames(20);
                fp.ClearTestInput();
                Vector3 faceMove = fp.GlobalPosition - faceStart; faceMove.Y = 0f;
                Vector3 faceFwd = fp.VisualForward; faceFwd.Y = 0f;
                float faceDot = faceMove.Length() > 0.3f && faceFwd.Length() > 0.1f ? faceFwd.Normalized().Dot(faceMove.Normalized()) : -1f;
                Check(faceDot > 0.95f, $"player model faces the run direction (dot {faceDot:0.000}, moved {faceMove.Length():0.00} m)");
                await WaitFaceFrames(4);
            }

            // ----- Researched modules (characters, items, combat, world content).
            (bool charOk, string charSummary) = CharacterState.SelfCheck();
            Check(charOk, $"character rules/XP/modifiers self-check ({charSummary})");
            List<string> combatErrors = CombatEngine.CombatSelfCheck();
            Check(combatErrors.Count == 0, "combat/class abilities/bard/pet/skill/scroll self-check" + (combatErrors.Count > 0 ? ": " + string.Join(" | ", combatErrors.Take(3)) : ""));
            List<string> contentErrors = ContentSelfCheck.Run(out string contentSummary);
            Check(contentErrors.Count == 0, $"world content self-check ({contentSummary})" + (contentErrors.Count > 0 ? ": " + string.Join(" | ", contentErrors.Take(3)) : ""));
            int gearSetsOk = 0;
            foreach (string cls in ItemDatabase.ClassNames)
                foreach (GearTier tier in new[] { GearTier.Starter, GearTier.Medium, GearTier.BestInSlot })
                    if (ItemDatabase.GetGearSet(cls, tier).Count == 16) gearSetsOk++;
            Check(ItemDatabase.All.Count >= 300 && ItemDatabase.ClassNames.Count == 14 && gearSetsOk == 42,
                $"classic item database: {ItemDatabase.All.Count} items, {gearSetsOk}/42 full 16-slot gear sets");
            Check(UiEditController.SnapValue(13.2f) == 15f && UiEditController.SnapValue(-7.4f) == -5f && UiEditController.SnapValue(2.4f) == 0f,
                "UI edit mode snaps positions and sizes to 5 unit intervals");

            // ----- Main menu / classic character creation screen.
            var menu = new MainMenuScreen(session.AssetsRoot);
            host.AddChild(menu);
            Check(!menu.IsCreating, "main menu opens on the title screen");
            menu.ShowCreation();
            menu.SelectRaceForTest(RaceId.Human);
            menu.SelectClassForTest(ClassId.Paladin);
            Check(menu.IsCreating && menu.CurrentDraft.Race == RaceId.Human && menu.CurrentDraft.Class == ClassId.Paladin && CharacterCreationRules.BonusAttributePoints == 20 && menu.CurrentDraft.TotalBonusPoints == 0,
                "character creation keeps race/class choices and offers 20 unspent bonus attribute points");
            menu.Free();
            await host.ToSignal(host.GetTree(), SceneTree.SignalName.ProcessFrame);

            // ----- Full integrated gameplay session (Human Cleric -> fallback starter camp in the fixture zone).
            IReadOnlyList<DeityId> clericDeities = CharacterCreationRules.GetAvailableDeities(RaceId.Human, ClassId.Cleric);
            var draft = new CharacterDraft
            {
                Name = "Testhealer", Race = RaceId.Human, Class = ClassId.Cleric, Gender = GenderId.Female, FaceIndex = 1,
                Deity = clericDeities.Count > 0 ? clericDeities[0] : DeityId.Agnostic,
            };
            draft.SetBonus(StatId.Wisdom, CharacterCreationRules.BonusAttributePoints);
            WorldSession.MissingForTest = "freportn";
            WorldSession game = await WorldSession.BuildAsync((CampCheckApp)host, opts, benchmarkMode: false, loading: null, draft: draft);
            WorldSession.MissingForTest = null;
            GameplaySession? gs = game.Gameplay;
            Check(gs != null, "gameplay session is created when a character draft is confirmed");
            if (gs != null)
            {
                Check(gs.Character.Level == 1 && gs.Character.KnownAbilityIds.Count >= 2 && gs.Character.EquippedItemIds.Count == 16,
                    $"level 1 character starts with {gs.Character.KnownAbilityIds.Count} auto abilities and a full 16-slot starter set");
                Check(gs.Actors.ActorCount == gs.Content.Npcs.Count && gs.Actors.ActorCount >= 4,
                    $"content world renderer spawned {gs.Actors.ActorCount} zone actors");
                Check(!gs.Escape.IsOpen && !gs.Sheet.IsOpen && !gs.Journal.IsOpen && !gs.Dialog.IsShowing && !gs.Vendor.IsOpen && !gs.UiEdit.IsEditing,
                    "all gameplay overlays start closed");
                IReadOnlyList<string> ids = gs.UiEdit.RegisteredIds;
                Check(gs.UiEdit.RegisteredCount >= 8 && ids.Contains("actionbar") && ids.Contains("sheet") && ids.Contains("journal") && ids.Contains("dialog") && ids.Contains("escape"),
                    $"UI edit mode registers {gs.UiEdit.RegisteredCount} editable panels: {string.Join(",", ids)}");

                // Spawn inside the class guild hall.
                StartLocationDef start = game.StartLocation!;
                // Guild masters keep their own spots, so walk to one of Kelethin's instead of expecting one here.
                SpawnedNpc? gm = gs.Content.FindNpc("npc_gfaydark_ranger_gm");
                PlayerController pc = game.Player!;
                Vector3 pp = pc.GlobalPosition;
                float spawnDx = pp.X - (meta.Focus.X + start.GuildHallOffsetX);
                float spawnDz = pp.Z - (meta.Focus.Z + start.GuildHallOffsetZ);
                Check(MathF.Sqrt(spawnDx * spawnDx + spawnDz * spawnDz) < 1.0f, $"new character spawns at the {start.GuildHallName} hall offset");
                Check(gm != null && gs.Content.Npcs.Where(n => n.Def.IsGuildMaster || n.Def.IsMerchant).All(n => n.Def.HasEqCoords),
                    "every guild master and merchant stands on a known spot");
                Check(game.StartZoneFallback && !string.IsNullOrEmpty(game.ZoneNotice), "unconverted start zone falls back with a HUD notice");

                // Targeting + target ring.
                bool cycled = gs.CycleTarget();
                Check(cycled && gs.Target != null && gs.Target.Def.IsAttackable && (gs.Actors.TargetRingVisible || gs.Actors.TargetOutlineVisible),
                    $"Tab targeting picks an attackable mob ({gs.Target?.Name}) and shows the target ring");

                // Dialog overlay + quest accept / kill progress / completion rewards + journal.
                if (gm != null) pc.TeleportTo(new Vector3(gm.WorldX + 2f, gm.WorldY + .1f, gm.WorldZ));
                gs.SelectTargetForTest("npc_gfaydark_ranger_gm");
                bool talked = gs.TryTalkForTest();
                Check(talked && gs.Dialog.IsShowing && gs.Dialog.OptionCount >= 2 && gs.Dialog.OptionsAreBelowText,
                    $"H opens NPC dialog ({gs.Dialog.NpcName}) with {gs.Dialog.OptionCount} options below the NPC text");
                gs.Dialog.ChooseOption(Math.Max(0, gs.Content.DialogOptions.ToList().FindIndex(o => o.Action == DialogAction.AcceptQuest)));
                Check(gs.Content.Quests.ActiveCount == 1 && gs.Journal.ActiveCount == 1, "dialog option accepts a quest into the journal");
                gs.Dialog.CloseDialog();
                long xpBefore = gs.Character.Experience;
                int coinsBefore = gs.Combat.CoinsCopper;
                gs.Content.Quests.NotifyKill("mob_gfay_orc_pawn", 5);
                gs.SelectTargetForTest("npc_gfaydark_ranger_gm");
                bool turnedInTalk = gs.TryTalkForTest();
                int turnInIndex = -1;
                if (turnedInTalk)
                {
                    for (int oi = 0; oi < gs.Dialog.OptionTexts.Count; oi++)
                        if (gs.Dialog.OptionTexts[oi].Contains("finished", StringComparison.OrdinalIgnoreCase)) turnInIndex = oi;
                    if (turnInIndex >= 0) gs.Dialog.ChooseOption(turnInIndex);
                    if (gs.Dialog.IsShowing) gs.Dialog.CloseDialog();
                }
                Check(turnInIndex >= 0 && gs.Content.Quests.ActiveCount == 0 && gs.Character.Experience >= xpBefore + 120 && gs.Combat.CoinsCopper >= coinsBefore + 25,
                    $"turning in the quest grants +{gs.Character.Experience - xpBefore} XP and +{gs.Combat.CoinsCopper - coinsBefore} copper");
                gs.Journal.Open();
                bool journalOk = gs.Journal.IsOpen && gs.Journal.GetJournalText().Contains("Orc Pawn Patrol");
                gs.Journal.Close();
                Check(journalOk, "J quest journal opens and lists the quest");

                // Character sheet with 3D equipment doll and attributes.
                gs.Sheet.Open();
                bool sheetOk = gs.Sheet.IsOpen && gs.Sheet.EquipmentSlotCount == 21 && gs.Sheet.DisplayedAttributeCount >= 15 && gs.Sheet.Doll != null;
                string sheetTip = gs.Sheet.GetAttributeTooltipText("Strength");
                gs.Sheet.Close();
                Check(sheetOk && !string.IsNullOrEmpty(sheetTip), $"character sheet shows {gs.Sheet.DisplayedAttributeCount} attribute lines, {gs.Sheet.EquipmentSlotCount} equipment slots and modifier tooltips");

                // Escape menu, options tab and debug tools.
                gs.Escape.Open();
                gs.Escape.OpenOptions();
                gs.Escape.SelectTab("graphics");
                bool optionsOk = gs.Escape.IsOpen && gs.Escape.IsOptionsOpen && gs.Escape.ActiveTab == "graphics" && gs.Escape.Settings != null;
                gs.Escape.CloseOptions();
                gs.Escape.SetDebugEnabled(true);
                gs.Escape.RefreshDebugLabels();
                Check(optionsOk && gs.Escape.DebugEnabled && gs.Escape.DebugButtonsEnabled && gs.Escape.DebugButtonCount >= 4,
                    $"Escape menu has options tabs and {gs.Escape.DebugButtonCount} enabled debug buttons");
                int knownBeforeDebug = gs.Character.KnownAbilityIds.Count;
                gs.Escape.ApplyDebugLevelStep(1, true);
                gs.Escape.ApplyDebugLevelStep(5, true);
                bool stepOk = gs.Character.Level == 7;
                gs.Escape.ApplyDebugMaxLevel();
                Check(stepOk && gs.Character.Level == 50 && gs.Character.KnownAbilityIds.Count > knownBeforeDebug,
                    $"debug level buttons step +1/+5/max (level {gs.Character.Level}) and auto-grant abilities ({gs.Character.KnownAbilityIds.Count})");
                IReadOnlyList<string> mediumIds = ItemDatabase.GetGearSet("CLERIC", GearTier.Medium);
                gs.Escape.ApplyDebugGearSet(GearTier.Medium);
                bool mediumOk = mediumIds.Count == 16 && gs.Character.EquippedItemIds.Values.All(v => mediumIds.Contains(v));
                gs.Escape.ApplyDebugGearSet(GearTier.BestInSlot);
                IReadOnlyList<string> bisIds = ItemDatabase.GetGearSet("CLERIC", GearTier.BestInSlot);
                bool bisOk = bisIds.Count == 16 && gs.Character.EquippedItemIds.Values.All(v => bisIds.Contains(v));
                Check(mediumOk && bisOk && gs.Equipment.HasWeaponMesh, "debug gear buttons equip full Medium and Best-in-Slot sets and rebuild the weapon mesh");
                var looks = EquipmentLookChecks.Items(session.AssetsRoot);
                Check(looks.Count == 0 && gs.Equipment.MissingArmorTextures == 0, "held items have EverQuest models and worn items a known material" + (looks.Count == 0 ? "" : ": " + string.Join("; ", looks.Take(5))));
                gs.Escape.Close();

                // Action bar and guild-hall scroll vendor (level 50 Cleric, scrolls 21-50).
                gs.ActionBar.Refresh();
                Check(gs.ActionBar.TotalKnownCount >= 6 && gs.ActionBar.SlotCount >= 1, $"action bar lists {gs.ActionBar.TotalKnownCount} known abilities across {gs.ActionBar.PageCount} page(s)");
                gs.Combat.AddCoins(2_000_000);
                SpawnedNpc? merchant = gs.Content.FindNpc("npc_gfaydark_druid_scrolls");
                bool vendorOpened = false, scrollBought = false;
                if (merchant != null)
                {
                    pc.TeleportTo(new Vector3(merchant.WorldX + 2f, merchant.WorldY + .1f, merchant.WorldZ));
                    gs.SelectTargetForTest("npc_gfaydark_druid_scrolls");
                    // A follower of Bertoxxulous is turned away here until the shopkeepers have reason to like them.
                    gs.Factions.Add(FactionTable.Primary(merchant.Def.FactionGroup), 500);
                    gs.TryTalkForTest();
                    gs.Dialog.ChooseOption(0);
                    vendorOpened = gs.Vendor.IsOpen && gs.Vendor.Items.Count > 0;
                    if (vendorOpened)
                    {
                        // Kelethin sells no cleric scrolls, so stock the window for the cleric who is buying.
                        gs.Vendor.Open("CLERIC", merchant.Name);
                        int coinsNow = gs.Combat.CoinsCopper;
                        AbilityDef first = gs.Vendor.Items[0];
                        scrollBought = gs.Vendor.Buy(0);
                        Check(scrollBought && gs.Character.KnowsAbility(first.Id) && gs.Combat.CoinsCopper == coinsNow - gs.Vendor.LastPurchasePriceCopper,
                            $"vendor scroll purchase ({first.Name}, {gs.Vendor.LastPurchasePriceCopper}c) teaches the ability and spends coin");
                        gs.Vendor.Close();
                        if (gs.Dialog.IsShowing) gs.Dialog.CloseDialog();
                    }
                }
                Check(vendorOpened, $"guild spell merchant opens the vendor window with {gs.Vendor.Items.Count} level-appropriate scrolls");
                if (scrollBought) Check(gs.ActionBar.TotalKnownCount >= 7, "purchased scroll appears on the action bar");

                game.DisposeWorld();
                await host.ToSignal(host.GetTree(), SceneTree.SignalName.ProcessFrame);
                await host.ToSignal(host.GetTree(), SceneTree.SignalName.ProcessFrame);
            }

            double nearTriangles = meta.Mob.FarSourceTriangles * session.Mobs.NearCount;
            GD.Print($"SELF_TEST summary: zone={session.ZoneCode} cells={meta.Cells.Count} pieces={session.Zone.DrawCount} " +
                     $"mobs={count} near={session.Mobs.NearCount} far={session.Mobs.FarCount} animations={session.Mobs.NearAnimationCount} " +
                     $"nearMobTris~{nearTriangles:N0} farMobTris={meta.Mob.FarTriangles * session.Mobs.FarCount:N0} " +
                     $"loadWork={session.LoadWorkSeconds:0.00}s textures={session.TextureCount} collisionFaces={session.CollisionFaceCount}");
            session.DisposeWorld();
            for (int f = 0; f < 3; f++) await host.ToSignal(host.GetTree(), SceneTree.SignalName.ProcessFrame);
        }
        catch (Exception ex)
        {
            failed++;
            GD.PrintErr("SELF_TEST FAIL: exception: " + ex);
            Console.Error.WriteLine("SELF_TEST_FAILED " + ex.Message);
            loading?.ShowError("Self-test could not build the runtime.", ex.Message);
            ((CampCheckApp)host).Leave(1);
            return;
        }

        if (failed == 0)
        {
            GD.Print($"SELF_TEST_OK checks={passed}");
            Console.WriteLine($"SELF_TEST_OK checks={passed}");
            ((CampCheckApp)host).Leave(0);
        }
        else
        {
            GD.PrintErr($"SELF_TEST_FAILED checks={passed} failed={failed}");
            Console.Error.WriteLine($"SELF_TEST_FAILED checks={passed} failed={failed}");
            ((CampCheckApp)host).Leave(1);
        }
    }

    private static float Horizontal(Vector3 a, SpawnedNpc? b)
    {
        if (b == null) return -1f;
        float dx = a.X - b.WorldX;
        float dz = a.Z - b.WorldZ;
        return MathF.Sqrt(dx * dx + dz * dz);
    }

}
