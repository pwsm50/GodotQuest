using System;
using System.Collections.Generic;
using System.Text.Json;
using CampCheck.Shared;
using Godot;

namespace CampCheck.Game.Content;

/// <summary>
/// Converts EQ zone coordinates (x, y, z in EQ game/server order, as used by spawn2/start_zones) to
/// world meters through the extractor's region map: world = toScene * eq * unitScale.
/// The regions file lives at &lt;assets&gt;/world/&lt;zone&gt;/Zone/&lt;zone&gt;_regions.json and stores
/// toScene as 16 floats in column-major order.
/// </summary>
public sealed class EqZoneMapper
{
    private readonly float[] _m;
    public float UnitScale { get; }
    public string SourcePath { get; }

    private EqZoneMapper(float[] m, float unitScale, string sourcePath)
    {
        _m = m;
        UnitScale = unitScale;
        SourcePath = sourcePath;
    }

    public static EqZoneMapper? TryLoad(string assetsRoot, string zoneCode, float unitScale)
    {
        if (string.IsNullOrWhiteSpace(assetsRoot) || string.IsNullOrWhiteSpace(zoneCode)) return null;
        string code = EqAssetsIndex.CleanKey(zoneCode);
        var candidates = new List<string>
        {
            Path.Combine(assetsRoot, "world", code, "Zone", code + "_regions.json"),
        };
        try
        {
            EqAssetsIndex index = EqAssetsIndex.Load(assetsRoot);
            EqZoneRef? zone = null;
            if (!index.Zones.TryGetValue(code, out zone))
            {
                foreach (EqZoneRef z in index.Zones.Values)
                {
                    if (!string.Equals(EqAssetsIndex.CleanKey(z.Code), code, StringComparison.OrdinalIgnoreCase)) continue;
                    zone = z;
                    break;
                }
            }
            if (zone != null && !string.IsNullOrWhiteSpace(zone.RegionsFull))
                candidates.Insert(0, zone.RegionsFull!);
        }
        catch
        {
            // no manifest: still try the standard zone path
        }

        foreach (string path in candidates)
        {
            if (!File.Exists(path)) continue;
            try
            {
                using JsonDocument doc = JsonDocument.Parse(File.ReadAllText(path));
                if (doc.RootElement.ValueKind != JsonValueKind.Object) continue;
                if (!doc.RootElement.TryGetProperty("toScene", out JsonElement toScene) || toScene.ValueKind != JsonValueKind.Array) continue;
                if (toScene.GetArrayLength() < 16) continue;
                var m = new float[16];
                for (int i = 0; i < 16; i++) m[i] = toScene[i].GetSingle();
                return new EqZoneMapper(m, unitScale > 1e-4f ? unitScale : 3.048f, path);
            }
            catch
            {
                // try the next candidate
            }
        }
        return null;
    }

    /// <summary>EQ (x, y, z) to world meters in the converted zone's coordinate space.</summary>
    public Vector3 ToWorld(float eqX, float eqY, float eqZ)
    {
        // Exported WLD axes are reversed relative to server spawn records, in every zone checked by
        // docs/research/zone-populations.
        (eqX,eqY) = (eqY,eqX);
        float sx = _m[0] * eqX + _m[4] * eqY + _m[8] * eqZ + _m[12];
        float sy = _m[1] * eqX + _m[5] * eqY + _m[9] * eqZ + _m[13];
        float sz = _m[2] * eqX + _m[6] * eqY + _m[10] * eqZ + _m[14];
        return new Vector3(sx * UnitScale, sy * UnitScale, sz * UnitScale);
    }

    /// <summary>World meters back to EQ (x, y, z).</summary>
    public Vector3 ToEq(Vector3 world)
    {
        var turn = new Basis(new Vector3(_m[0], _m[1], _m[2]), new Vector3(_m[4], _m[5], _m[6]), new Vector3(_m[8], _m[9], _m[10]));
        Vector3 eq = turn.Inverse() * (world / UnitScale - new Vector3(_m[12], _m[13], _m[14]));
        return new Vector3(eq.Y, eq.X, eq.Z);
    }
}

/// <summary>Applies EQ coordinates from the classic zone tables to spawn offsets once the zone is loaded.</summary>
public static class ZoneEqPlacement
{
    public static bool ResolveHallOffset(GuildHallDef? hall, EqZoneMapper? mapper, Vector3 focus, out float ox, out float oz, out float? groundY)
    {
        if (hall == null)
        {
            ox = 0f; oz = 0f; groundY = null;
            return false;
        }
        if (hall.HasEqCoords && mapper != null)
        {
            Vector3 world = mapper.ToWorld(hall.EqX, hall.EqY, hall.EqZ);
            ox = world.X - focus.X;
            oz = world.Z - focus.Z;
            groundY = world.Y;
            return true;
        }
        ox = hall.OffsetX;
        oz = hall.OffsetZ;
        groundY = hall.GroundHintY;
        return hall.HasEqCoords && mapper != null;
    }

    /// <summary>
    /// Rewrites offsets of every spawn, guild hall, roam path and zone line that carries EQ coordinates.
    /// Entries without EQ coordinates keep their existing focus-relative offsets (fallback when the zone
    /// has no regions file). Returns the number of entries converted.
    /// </summary>
    public static int Apply(ZoneContentDef def, EqZoneMapper mapper, Vector3 focus, out int unresolved)
    {
        int resolved = 0;
        unresolved = 0;

        foreach (GuildHallDef hall in def.GuildHalls)
        {
            if (!hall.HasEqCoords) continue;
            Vector3 world = mapper.ToWorld(hall.EqX, hall.EqY, hall.EqZ);
            hall.OffsetX = world.X - focus.X;
            hall.OffsetZ = world.Z - focus.Z;
            hall.GroundHintY = world.Y;
            resolved++;
        }

        var pathHint = new Dictionary<string, float>(StringComparer.OrdinalIgnoreCase);
        foreach (RoamPathDef path in def.RoamPaths)
        {
            if (path.Points.Count > 0 && path.Points[0].EqWaypoint != null)
            {
                foreach (var point in path.Points)
                {
                    var p = point.EqWaypoint!;
                    var world = mapper.ToWorld(p[0],p[1],p[2]);
                    point.OffsetX = world.X - focus.X;
                    point.OffsetZ = world.Z - focus.Z;
                    point.FloorHint = world.Y - ZonePopulation.StandingUnits * .3048f;
                }
                resolved++;
                continue;
            }
            if (!path.HasEqCoords)
            {
                unresolved++;
                continue;
            }
            Vector3 anchor = mapper.ToWorld(path.EqX, path.EqY, path.EqZ);
            float ox = anchor.X - focus.X;
            float oz = anchor.Z - focus.Z;
            foreach (PathPointDef point in path.Points)
            {
                point.OffsetX += ox;
                point.OffsetZ += oz;
            }
            pathHint[path.Id] = anchor.Y;
            resolved++;
        }

        foreach (NpcDef npc in def.Npcs)
        {
            if (!string.IsNullOrEmpty(npc.RoamPathId) && pathHint.TryGetValue(npc.RoamPathId, out float roamHint))
            {
                RoamPathDef? path = def.FindRoamPath(npc.RoamPathId);
                if (path != null && path.Points.Count > 0)
                {
                    npc.OffsetX = path.Points[0].OffsetX;
                    npc.OffsetZ = path.Points[0].OffsetZ;
                }
                npc.GroundHintY = roamHint;
                continue;
            }
            if (!npc.HasEqCoords)
            {
                unresolved++;
                continue;
            }
            Vector3 world = mapper.ToWorld(npc.EqX, npc.EqY, npc.EqZ);
            npc.OffsetX = world.X - focus.X;
            npc.OffsetZ = world.Z - focus.Z;
            npc.GroundHintY = world.Y - .94f;
            if (npc.Point is { } point && point.Group.Box is { } box)
            {
                Vector3 a = mapper.ToWorld(box[0], box[2], npc.EqZ), b = mapper.ToWorld(box[1], box[3], npc.EqZ);
                point.Box = (MathF.Min(a.X, b.X) - focus.X, MathF.Max(a.X, b.X) - focus.X, MathF.Min(a.Z, b.Z) - focus.Z, MathF.Max(a.Z, b.Z) - focus.Z);
            }
            resolved++;
        }

        foreach (ZoneLineDef line in def.ZoneLines)
        {
            if (!line.HasEqCoords) continue;
            Vector3 world = mapper.ToWorld(line.EqX, line.EqY, line.EqZ);
            line.OffsetX = world.X - focus.X;
            line.OffsetZ = world.Z - focus.Z;
            resolved++;
        }
        return resolved;
    }
}
