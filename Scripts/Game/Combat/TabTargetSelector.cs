using System;
using System.Collections.Generic;
using System.Linq;

namespace CampCheck.Game.Combat;

/// <summary>Lightweight world-space candidate for targeting; the lead adapts mobs/NPCs to this each frame.</summary>
public sealed class TargetCandidate
{
    public int Id { get; init; }
    public string Name { get; init; } = "";
    public float X { get; init; }
    public float Y { get; init; }
    public float Z { get; init; }
    public bool IsAlive { get; init; } = true;
    public bool IsAttackable { get; init; } = true;
    public bool IsNpc { get; init; }
    public bool InCombat { get; init; }
}

/// <summary>
/// Smart tab targeting and screen-ray click selection.
/// Research summary: EverQuest and the Camp Check mod cycle the nearest living hostile first; modern ports refine
/// this with a frontal camera cone so pressing Tab does not grab something behind you, while falling back to
/// nearest-in-range when nothing is in front. Pressing Tab again cycles outward from the current target without
/// jumping back to the closest mob. Living attackable mobs always outrank friendly NPCs; NPCs are considered only
/// when no mobs are in range (so H-dialog targeting still works in town).
/// </summary>
public static class TabTargetSelector
{
    public const float DefaultMaxRangeMeters = 70f;
    /// <summary>How far the Tab key reaches for creatures.</summary>
    public const float TabRangeMeters = 140f;
    /// <summary>Only a fight this close goes before nearer creatures at rest. Further away it is mostly someone else's.</summary>
    private const float FightFirstMeters = 70f;
    /// <summary>Total frontal cone: 120 degrees (60 degrees either side of camera forward).</summary>
    public const float DefaultFrontConeDegrees = 120f;
    public const float DefaultScreenHitRadiusNdc = 0.16f;

    public static float HorizontalDistance(TargetCandidate candidate, float x, float z)
    {
        float dx = candidate.X - x;
        float dz = candidate.Z - z;
        return MathF.Sqrt(dx * dx + dz * dz);
    }

    /// <summary>
    /// Picks the next tab target. Returns null when nothing valid is in range.
    /// currentId = -1 (or any id not in the winning tier) starts at the nearest valid candidate.
    /// </summary>
    public static TargetCandidate? PickNext(
        IReadOnlyList<TargetCandidate> candidates,
        int currentId,
        float cameraX,
        float cameraZ,
        float cameraForwardX,
        float cameraForwardZ,
        float maxRangeMeters = DefaultMaxRangeMeters,
        float frontConeDegrees = DefaultFrontConeDegrees,
        bool includeNpcsWhenNoMobs = true)
    {
        if (candidates == null || candidates.Count == 0) return null;
        maxRangeMeters = MathF.Max(1f, maxRangeMeters);

        float forwardLength = MathF.Sqrt(cameraForwardX * cameraForwardX + cameraForwardZ * cameraForwardZ);
        float fx = 0f, fz = 0f;
        bool hasForward = forwardLength > 1e-4f;
        if (hasForward) { fx = cameraForwardX / forwardLength; fz = cameraForwardZ / forwardLength; }
        float coneDot = MathF.Cos(MathF.PI * Math.Clamp(frontConeDegrees, 10f, 360f) / 360f);

        var living = new List<(TargetCandidate Candidate, float Distance, bool InFront, bool InCombat)>();
        foreach (TargetCandidate c in candidates)
        {
            if (c == null || !c.IsAlive) continue;
            float distance = HorizontalDistance(c, cameraX, cameraZ);
            if (distance > maxRangeMeters) continue;
            bool inFront = true;
            if (hasForward && distance > 1e-4f)
            {
                float dot = ((c.X - cameraX) * fx + (c.Z - cameraZ) * fz) / distance;
                inFront = dot >= coneDot;
            }
            living.Add((c, distance, inFront, c.InCombat && distance <= FightFirstMeters));
        }
        if (living.Count == 0) return null;

        List<TargetCandidate> mobs = living.Where(e => e.Candidate.IsAttackable && !e.Candidate.IsNpc)
            .Select(e => e.Candidate).ToList();
        List<TargetCandidate> pool = mobs;
        if (pool.Count == 0 && includeNpcsWhenNoMobs)
            pool = living.Where(e => e.Candidate.IsNpc).Select(e => e.Candidate).ToList();
        if (pool.Count == 0) return null;

        var poolLookup = new HashSet<TargetCandidate>(pool);
        List<(TargetCandidate Candidate, float Distance, bool InFront, bool InCombat)> entries =
            living.Where(e => poolLookup.Contains(e.Candidate)).ToList();

        var currentEntry = entries.FirstOrDefault(e => e.Candidate.Id == currentId);
        bool hasCurrent = currentEntry.Candidate != null;

        // Tier 1: in-combat mobs in front; 2: mobs in front; 3: in-combat mobs anywhere; 4: anyone in pool.
        List<(TargetCandidate Candidate, float Distance, bool InFront, bool InCombat)>? tier = null;
        foreach (var predicate in new Func<(TargetCandidate Candidate, float Distance, bool InFront, bool InCombat), bool>[]
                 {
                     e => e.InFront && e.InCombat,
                     e => e.InFront,
                     e => e.InCombat,
                     e => true,
                 })
        {
            var filtered = entries.Where(predicate).ToList();
            if (filtered.Count > 0) { tier = filtered; break; }
        }
        if (tier == null) return null;

        tier.Sort(static (a, b) =>
        {
            int cmp = a.Distance.CompareTo(b.Distance);
            return cmp != 0 ? cmp : a.Candidate.Id.CompareTo(b.Candidate.Id);
        });

        if (hasCurrent)
        {
            int currentIndex = tier.FindIndex(e => e.Candidate.Id == currentId);
            if (currentIndex >= 0)
                return tier[(currentIndex + 1) % tier.Count].Candidate;
        }
        return tier[0].Candidate;
    }

    /// <summary>
    /// Click selection helper. screenX/screenY are normalized screen coordinates from 0..1 with (0,0) at the
    /// top-left of the viewport. Projects each candidate's torso center (Y + 1.0 m) with a pinhole camera using
    /// the camera position, normalized forward/right/up basis, vertical FOV and aspect ratio. Returns the
    /// nearest candidate inside the NDC hit radius, preferring smaller screen error then closer world distance.
    /// </summary>
    public static TargetCandidate? PickClosestToScreenRay(
        IReadOnlyList<TargetCandidate> candidates,
        float screenX,
        float screenY,
        float cameraX,
        float cameraY,
        float cameraZ,
        float forwardX,
        float forwardY,
        float forwardZ,
        float rightX,
        float rightY,
        float rightZ,
        float upX,
        float upY,
        float upZ,
        float verticalFovDegrees = 60f,
        float aspect = 1.777f,
        float maxDistanceMeters = DefaultMaxRangeMeters,
        float hitRadiusNdc = DefaultScreenHitRadiusNdc)
    {
        if (candidates == null || candidates.Count == 0) return null;
        if (screenX < 0f || screenX > 1f || screenY < 0f || screenY > 1f) return null;

        float fov = Math.Clamp(verticalFovDegrees, 10f, 150f) * MathF.PI / 180f;
        float tanHalf = MathF.Tan(fov * 0.5f);
        aspect = MathF.Max(0.1f, aspect);
        float clickNdcX = screenX * 2f - 1f;
        float clickNdcY = 1f - screenY * 2f;

        TargetCandidate? best = null;
        float bestScreenError = float.MaxValue;
        float bestWorldDistance = float.MaxValue;

        foreach (TargetCandidate c in candidates)
        {
            if (c == null || !c.IsAlive) continue;
            if (c.IsNpc && !c.IsAttackable && !c.InCombat)
            {
                // NPCs remain clickable for dialogue/merchants; no filter here.
            }
            float vx = c.X - cameraX;
            float vy = (c.Y + 1.0f) - cameraY;
            float vz = c.Z - cameraZ;
            float depth = vx * forwardX + vy * forwardY + vz * forwardZ;
            if (depth <= 0.15f || depth > maxDistanceMeters) continue;
            float x = vx * rightX + vy * rightY + vz * rightZ;
            float y = vx * upX + vy * upY + vz * upZ;
            float ndcX = x / (depth * tanHalf * aspect);
            float ndcY = y / (depth * tanHalf);
            if (ndcX < -1.2f || ndcX > 1.2f || ndcY < -1.2f || ndcY > 1.2f) continue;
            float errX = ndcX - clickNdcX;
            float errY = ndcY - clickNdcY;
            float error = MathF.Sqrt(errX * errX + errY * errY);
            if (error > hitRadiusNdc) continue;
            float worldDistance = MathF.Sqrt(vx * vx + vy * vy + vz * vz);
            if (error < bestScreenError - 1e-4f || (MathF.Abs(error - bestScreenError) <= 1e-4f && worldDistance < bestWorldDistance))
            {
                best = c;
                bestScreenError = error;
                bestWorldDistance = worldDistance;
            }
        }
        return best;
    }
}
