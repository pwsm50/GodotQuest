using CampCheck.Shared;
using CampCheck.UI;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Headless verification of everything in the Phase 0 runtime that does not need a GPU: cache load,
/// mesh/LOD node construction, collision faces, map texture, mob split, animation playback, deterministic
/// simulation and HUD/map toggles. It never claims real FPS or load-time numbers.
/// </summary>
public static class SelfTestRunner
{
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
            WorldSession session = await WorldSession.BuildAsync((CampCheckApp)host, opts, benchmarkMode: false, loading);
            ZoneCacheMeta meta = session.Meta;

            Check(meta.FormatVersion == CacheFormat.Version, $"zone.json format version is {meta.FormatVersion}");
            Check(!string.IsNullOrWhiteSpace(meta.ZoneCode) && session.ZoneCode == meta.ZoneCode, $"zone code '{session.ZoneCode}' matches metadata");
            Check(meta.Cells.Count > 0 && meta.CellSize > 0f, $"zone has {meta.Cells.Count} cells at {meta.CellSize:0} m");

            int expectedLodNodes = 0;
            bool tiersValid = meta.Cells.Count > 0;
            int tier0Triangles = 0;
            foreach (CellMeta cell in meta.Cells)
            {
                expectedLodNodes += cell.Lods.Count;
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
            Check(session.Zone.CellCount == meta.Cells.Count, $"ZoneRenderer created {session.Zone.CellCount} cell groups");
            Check(session.Zone.LodNodeCount == expectedLodNodes, $"ZoneRenderer created {session.Zone.LodNodeCount} LOD MeshInstance3D nodes (expected {expectedLodNodes})");
            Check(session.Zone.TierNodeCounts[0] == meta.Cells.Count,
                $"near tier nodes: {session.Zone.TierNodeCounts[0]}, mid tier nodes: {session.Zone.TierNodeCounts[1]}, far tier nodes: {session.Zone.TierNodeCounts[2]}");
            Check(session.Zone.TotalTier0Triangles == tier0Triangles && tier0Triangles > 0, $"tier0 triangles on GPU: {session.Zone.TotalTier0Triangles:N0}");
            Check(meta.Stats.Tier2Triangles < meta.Stats.Tier0Triangles, $"LOD reduces triangles: tier0={meta.Stats.Tier0Triangles:N0} → tier2={meta.Stats.Tier2Triangles:N0}");

            Check(session.CollisionShape != null, "collision ConcavePolygonShape3D exists");
            Check(session.CollisionFaceCount == meta.Collision.Triangles && session.CollisionFaceCount > 0,
                $"collision faces {session.CollisionFaceCount:N0} match zone.json ({meta.Collision.Triangles:N0})");

            Check(session.Map.Width == meta.Map.Width && session.Map.Height == meta.Map.Height && session.Map.Width >= 128,
                $"map grid is {session.Map.Width}×{session.Map.Height}");
            Check(session.Map.Rgba.Length == session.Map.Width * session.Map.Height * 4 && session.Map.Heights.Length == session.Map.Width * session.Map.Height,
                "map pixel and height buffers are complete");
            Check(session.MapTexture.GetWidth() == meta.Map.Width && session.MapTexture.GetHeight() == meta.Map.Height,
                $"map texture uploaded at {session.MapTexture.GetWidth()}×{session.MapTexture.GetHeight()}");
            Check(session.TextureCount > 0 && session.TextureFallbackCount == 0,
                $"zone/mob textures loaded from cache: {session.TextureCount}, fallbacks: {session.TextureFallbackCount}");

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

            Check(session.Hud.Minimap != null && session.Hud.WorldMapCanvas != null, "HUD minimap and world-map canvas exist");
            bool mapBefore = session.Hud.WorldMapVisible;
            session.Hud.ToggleWorldMap();
            bool mapOpen = session.Hud.WorldMapVisible;
            session.Hud.ToggleWorldMap();
            bool mapClosed = session.Hud.WorldMapVisible;
            Check(!mapBefore && mapOpen && !mapClosed, "world map overlay toggles open and closed");

            // Pump a few real process frames with the runtime's own per-frame code.
            for (int frame = 0; frame < 6; frame++)
            {
                session.Process(1.0 / 60.0);
                await host.ToSignal(host.GetTree(), SceneTree.SignalName.ProcessFrame);
            }
            Check(session.Simulation.ElapsedSeconds > 1.0, $"session.Process ticks simulation through frames ({session.Simulation.ElapsedSeconds:0.00} s)");

            double nearTriangles = meta.Mob.FarSourceTriangles * session.Mobs.NearCount;
            GD.Print($"SELF_TEST summary: zone={session.ZoneCode} cells={session.Zone.CellCount} lodNodes={session.Zone.LodNodeCount} " +
                     $"mobs={count} near={session.Mobs.NearCount} far={session.Mobs.FarCount} animations={session.Mobs.NearAnimationCount} " +
                     $"nearMobTris~{nearTriangles:N0} farMobTris={meta.Mob.FarTriangles * session.Mobs.FarCount:N0} " +
                     $"loadWork={session.LoadWorkSeconds:0.00}s textures={session.TextureCount} collisionFaces={session.CollisionFaceCount}");
        }
        catch (Exception ex)
        {
            failed++;
            GD.PrintErr("SELF_TEST FAIL: exception: " + ex);
            Console.Error.WriteLine("SELF_TEST_FAILED " + ex.Message);
            loading?.ShowError("Self-test could not build the runtime.", ex.Message);
            host.GetTree().Quit(1);
            return;
        }

        if (failed == 0)
        {
            GD.Print($"SELF_TEST_OK checks={passed}");
            Console.WriteLine($"SELF_TEST_OK checks={passed}");
            host.GetTree().Quit(0);
        }
        else
        {
            GD.PrintErr($"SELF_TEST_FAILED checks={passed} failed={failed}");
            Console.Error.WriteLine($"SELF_TEST_FAILED checks={passed} failed={failed}");
            host.GetTree().Quit(1);
        }
    }

}
