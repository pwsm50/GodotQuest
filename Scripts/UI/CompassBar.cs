using CampCheck.Game.Tracking;
using CampCheck.World;
using Godot;

namespace CampCheck.UI;

/// <summary>
/// The compass at the top of the screen. The directions slide past the mark in the middle as the player turns, and a dot shows
/// where the followed creature is, or else the waypoint. It is drawn again only when something on it has moved.
/// </summary>
internal sealed partial class CompassBar : Control
{
    internal const int Wide = 1000, High = 84;
    /// <summary>Degrees from one end to the other.</summary>
    private const float Span = 180, PerDegree = Wide / Span;
    private static readonly string[] Names = ["N", "NE", "E", "SE", "S", "SW", "W", "NW"];
    private static readonly Color Shadow = new("05070ad8"), Ink = new("e9e2d2"), Gold = new(Folio.Gold), Dim = new("b9ab8d");
    private Tracker? _tracker;
    private Waypoint? _waypoint;
    private Color _tone;
    private string? _id;
    private Vector2 _mob;
    private ulong _last;
    private float _drawnHeading = -1, _drawnDot = float.NaN;

    /// <summary>Where the player looks, in degrees clockwise from north.</summary>
    internal float Heading { get; private set; }
    /// <summary>Degrees from the middle to the followed creature or the waypoint, negative to the left, or null without either.</summary>
    internal float? Lead { get; private set; }

    internal CompassBar()
    {
        Name = "Compass";
        Size = CustomMinimumSize = new Vector2(Wide, High);
    }

    internal void SetTracker(Tracker tracker) => _tracker = tracker;

    internal void SetWaypoint(Waypoint waypoint) => _waypoint = waypoint;

    internal static float HeadingOf(float yaw) => Mathf.PosMod(270 - Mathf.RadToDeg(yaw), 360);
    /// <summary>The shortest turn from one heading to another, right is positive.</summary>
    internal static float Turn(float from, float to) => Mathf.PosMod(to - from + 180, 360) - 180;

    internal void Follow(Vector3 feet, float yaw)
    {
        Heading = HeadingOf(yaw);
        ulong now = Time.GetTicksMsec();
        float step = MathF.Min(.1f, (now - _last) / 1000f);
        _last = now;
        Lead = null;
        if (_tracker?.Followed is { } mob)
        {
            // The tracker looks four times a second. Between looks the dot glides.
            var at = ZoneMap.Flat(mob.X, mob.Z);
            _mob = _id == mob.Id ? _mob.Lerp(at, 1 - MathF.Exp(-8 * step)) : at;
            _id = mob.Id;
            Point(ZoneMapView.ToneOf(mob.Kind));
        }
        else
        {
            _id = null;
            if (_waypoint?.Place is { } place)
            {
                _mob = ZoneMap.Flat(place.At.X, place.At.Z);
                Point(ZoneMapView.Wisp);
            }
        }
        void Point(Color tone)
        {
            var way = _mob - ZoneMap.Flat(feet.X, feet.Z);
            Lead = Turn(Heading, Mathf.RadToDeg(MathF.Atan2(way.X, -way.Y)));
            if (_tone != tone) (_tone, _drawnDot) = (tone, float.NaN);
        }
        float dot = Lead ?? float.NaN;
        if (MathF.Abs(Turn(_drawnHeading, Heading)) < .05f && (float.IsNaN(dot) ? float.IsNaN(_drawnDot) : MathF.Abs(dot - _drawnDot) < .05f)) return;
        (_drawnHeading, _drawnDot) = (Heading, dot);
        QueueRedraw();
    }

    public override void _Draw()
    {
        const float middle = Wide / 2f, line = 50;
        // A soft band that fades out at both ends, so that it reads against sky and snow.
        Color dark = new("080a0fa8"), none = new("080a0f00");
        Band(0, 210, none, dark);
        Band(210, Wide - 210, dark, dark);
        Band(Wide - 210, Wide, dark, none);
        var serif = Folio.Typeface(true, true, 0);
        var plain = Folio.Typeface(false, true, 0);
        for (int mark = (int)MathF.Ceiling((Heading - Span / 2) / 5) * 5; mark <= Heading + Span / 2; mark += 5)
        {
            float x = middle + (mark - Heading) * PerDegree;
            float seen = Fade(x);
            if (seen <= .01f) continue;
            int at = Mathf.PosMod(mark, 360);
            bool named = at % 45 == 0, main = at % 90 == 0, long_ = at % 15 == 0;
            float tall = named ? 15 : long_ ? 11 : 6;
            DrawRect(new Rect2(x - 1.5f, line + 1, 4, tall + 1), Seen(Shadow, seen * .7f));
            DrawRect(new Rect2(x - 1, line, 2, tall), Seen(named ? Gold : Dim, seen));
            if (named) Write(serif, Names[at / 45], x, 41, main ? 33 : 24, Seen(main ? Gold : Ink, seen), seen);
            else if (long_) Write(plain, at.ToString(), x, 39, 16, Seen(Dim, seen), seen);
        }
        // The mark in the middle: where the player looks.
        DrawColoredPolygon([new(middle - 10, 1), new(middle + 10, 1), new(middle, 14)], Shadow);
        DrawColoredPolygon([new(middle - 7, 2), new(middle + 7, 2), new(middle, 11)], Gold);
        if (Lead is not { } lead) return;
        float edge = middle - 34;
        float dot = Math.Clamp(lead * PerDegree, -edge, edge);
        var spot = new Vector2(middle + dot, line + 14);
        const float side = 46;
        DrawTextureRect(ZoneMapView.Dot, new Rect2(spot - Vector2.One * side / 2, Vector2.One * side), false, _tone);
        DrawArc(spot, 13.5f, 0, MathF.Tau, 28, new Color("fff3cf"), 2, true);
        if (MathF.Abs(lead * PerDegree) <= edge) return;
        // Behind the player: an arrow for the shorter way around.
        float way = MathF.Sign(dot), tip = spot.X + way * 30;
        DrawColoredPolygon([new(tip, spot.Y), new(tip - way * 11, spot.Y - 8), new(tip - way * 11, spot.Y + 8)], new Color("fff3cf"));
    }

    private void Band(float from, float to, Color a, Color b) =>
        DrawPolygon([new(from, 4), new(to, 4), new(to, High - 4), new(from, High - 4)], [a, b, b, a]);

    private static float Fade(float x) => Mathf.SmoothStep(0, 150, Wide / 2f - MathF.Abs(x - Wide / 2f));
    private static Color Seen(Color color, float seen) => new(color, color.A * seen);

    private void Write(Font font, string text, float x, float y, int size, Color color, float seen)
    {
        var at = new Vector2(x - font.GetStringSize(text, fontSize: size).X / 2, y);
        DrawStringOutline(font, at, text, HorizontalAlignment.Left, -1, size, 6, Seen(Shadow, seen));
        DrawString(font, at, text, HorizontalAlignment.Left, -1, size, color);
    }
}
