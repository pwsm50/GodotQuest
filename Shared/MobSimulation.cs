using System.Numerics;

namespace CampCheck.Shared;

public struct SimulationMob
{
    public int Id;
    public Vector3 Position;
    public float Yaw;
    /// <summary>Radians of orbit progress since spawn; drives far-mob shader motion.</summary>
    public float Phase;
    public float Health;
    public float MaxHealth;
    public float AnchorX;
    public float AnchorY;
    public float AnchorZ;
    public float OrbitRadius;
    public float AngularSpeed;
    public float StartAngle;
}

/// <summary>
/// Deterministic mob movement for the Phase 0 slice. Simulation is separate from rendering so it can be
/// ticked headlessly. Each mob circles a small anchor placed in a fixed camp field around the zone focus.
/// </summary>
public sealed class MobSimulation
{
    public const int DefaultSeed = 1337;
    public const float FieldRadiusMeters = 42f;
    private const float GoldenAngle = 2.39996323f;

    private readonly MapFileData _map;
    private readonly float _fallbackGround;

    public int Count { get; }
    public int Seed { get; }
    public Vector3 Focus { get; }
    public float FieldRadius { get; }
    public double ElapsedSeconds { get; private set; }
    public SimulationMob[] Mobs { get; }

    public MobSimulation(int count, Vector3 focus, float focusY, MapFileData map, float fieldRadius = FieldRadiusMeters, int seed = DefaultSeed)
    {
        if (count < 0) throw new ArgumentOutOfRangeException(nameof(count));
        if (fieldRadius <= 0f) throw new ArgumentOutOfRangeException(nameof(fieldRadius));

        Count = count;
        Seed = seed;
        Focus = new Vector3(focus.X, focusY, focus.Z);
        _fallbackGround = focusY;
        _map = map;
        FieldRadius = fieldRadius;
        Mobs = new SimulationMob[count];

        var rng = new Random(seed);
        for (int i = 0; i < count; i++)
        {
            // Even spiral coverage, with a small seeded jitter so the camp does not look like a machine grid.
            float radial = count > 0 ? MathF.Sqrt((i + 0.5f) / count) * fieldRadius : 0f;
            float angle = i * GoldenAngle;
            float jitter = (float)(rng.NextDouble() - 0.5) * 0.45f;
            float jx = (float)(rng.NextDouble() - 0.5) * 1.8f;
            float jz = (float)(rng.NextDouble() - 0.5) * 1.8f;
            float ax = focus.X + MathF.Cos(angle) * radial + jx;
            float az = focus.Z + MathF.Sin(angle) * radial + jz;
            float ay = map.SampleHeight(ax, az, focusY);

            Mobs[i] = new SimulationMob
            {
                Id = i,
                AnchorX = ax,
                AnchorY = ay,
                AnchorZ = az,
                OrbitRadius = 0.45f + (float)rng.NextDouble() * 1.35f,
                AngularSpeed = (0.22f + (float)rng.NextDouble() * 0.45f) * (rng.Next(2) == 0 ? -1f : 1f),
                StartAngle = angle + jitter,
                MaxHealth = 80f + rng.Next(0, 41),
                Health = 80f + rng.Next(0, 41),
            };
        }
        Tick(0f);
    }

    public void Tick(float dt)
    {
        if (dt < 0f || float.IsNaN(dt)) throw new ArgumentOutOfRangeException(nameof(dt));
        ElapsedSeconds += dt;
        for (int i = 0; i < Mobs.Length; i++)
        {
            ref SimulationMob m = ref Mobs[i];
            float angle = m.StartAngle + m.AngularSpeed * (float)ElapsedSeconds;
            float cos = MathF.Cos(angle);
            float sin = MathF.Sin(angle);
            float x = m.AnchorX + cos * m.OrbitRadius;
            float z = m.AnchorZ + sin * m.OrbitRadius;
            float y = _map.SampleHeight(x, z, m.AnchorY);

            float vx = -sin * m.AngularSpeed;
            float vz = cos * m.AngularSpeed;
            m.Position = new Vector3(x, y, z);
            m.Yaw = MathF.Atan2(vx, vz);
            m.Phase = angle;
        }
    }
}
