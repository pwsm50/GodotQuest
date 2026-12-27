using Godot;

namespace CampCheck.World;

/// <summary>
/// Whether one player stands under the open sky. The maps then show everything from above, however high or low it is. Under a
/// roof they show the floor the player is on. Doorways, bridges and tree crowns do not make it flip back and forth.
/// </summary>
internal sealed class OpenSky
{
    private const float Around = 2.5f, Overhead = 2.5f, FadeSeconds = .35f;
    /// <summary>Long enough to walk under a bridge without a change. Coming out takes less.</summary>
    private const float InSeconds = 1.2f, OutSeconds = .5f, StaySeconds = 2.5f;
    private bool _known, _inside;
    private float _wait, _stayed = StaySeconds;

    /// <summary>1 under a roof, 0 under the sky, and between them for a moment after a change.</summary>
    internal float Roof { get; private set; }

    /// <param name="sky">Whether the zone has a sky at all.</param>
    internal void Tick(float seconds, ZoneMap map, bool sky, Vector3 feet)
    {
        bool inside = !sky || Inside(map, feet);
        if (!_known) (_known, _inside, Roof) = (true, inside, inside ? 1 : 0);
        _wait = inside == _inside ? 0 : _wait + seconds;
        _stayed += seconds;
        if (_wait > (inside ? InSeconds : OutSeconds) && _stayed >= StaySeconds) (_inside, _wait, _stayed) = (inside, 0, 0);
        Roof = Mathf.MoveToward(Roof, _inside ? 1 : 0, seconds / FadeSeconds);
    }

    // The middle and most of what is around it have to agree. In a doorway they do not, and it stays as it was.
    private bool Inside(ZoneMap map, Vector3 feet)
    {
        bool middle = map.CoverAt(feet.X, feet.Z) > feet.Y + Overhead;
        int covered = 0;
        for (int i = 0; i < 8; i++)
        {
            var (z, x) = MathF.SinCos(i * MathF.PI / 4);
            if (map.CoverAt(feet.X + x * Around, feet.Z + z * Around) > feet.Y + Overhead) covered++;
        }
        return middle && covered >= 5 || (middle || covered > 3) && (!_known || _inside);
    }
}
