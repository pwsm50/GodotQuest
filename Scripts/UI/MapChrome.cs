using Godot;

namespace CampCheck.UI;

/// <summary>The small dark badges and buttons that lie on the maps.</summary>
internal static class MapChrome
{
    internal static readonly float[] Zooms = [1, 1.5f, 2, 3, 4, 6, 8];
    /// <summary>The mini map goes further out: 1x is 300 m across, 0.25x is 1200 m.</summary>
    internal static readonly float[] MiniZooms = [.25f, .5f, .75f, .. Zooms];

    internal static StyleBoxFlat Pill(string edge, int radius) => Folio.Style("0e1118e6", edge, radius);

    internal static Label ZoomBadge(Control parent, int x, int y, int w, int h, float size)
    {
        var box = Folio.At(parent, new Panel { MouseFilter = Control.MouseFilterEnum.Ignore }, x, y, w, h);
        box.AddThemeStyleboxOverride("panel", Pill("6d5a38", h / 2));
        Folio.Txt(box, "ZOOM", (int)(22 * size), 0, (int)(90 * size), h, (int)(19 * size), "d9b56a", bold: true, space: 2);
        return Folio.Txt(box, "1x", (int)(100 * size), 0, w - (int)(122 * size), h, (int)(26 * size), Folio.Gold, true, Folio.Right);
    }

    internal static Button Button(Control parent, string text, int x, int y, int side, Action click)
    {
        var button = Folio.Btn(parent, text, x, y, side, side, click, size: side / 2);
        button.AddThemeStyleboxOverride("normal", Pill("6d5a38", side / 4));
        button.AddThemeStyleboxOverride("disabled", Pill("37322a", side / 4));
        button.AddThemeColorOverride("font_color", new Color(Folio.Gold));
        return button;
    }

    private static readonly System.Collections.Concurrent.ConcurrentDictionary<bool, Texture2D> Tracks = new();

    /// <summary>The button that turns tracking on and off, a pair of footprints.</summary>
    internal static Button TrackButton(Control parent, int x, int y, int side, Action click)
    {
        var button = Button(parent, "", x, y, side, click);
        button.IconAlignment = HorizontalAlignment.Center;
        button.ExpandIcon = true;
        ShowTracking(button, true);
        return button;
    }

    internal static void ShowTracking(Button button, bool on)
    {
        button.Icon = Tracks.GetOrAdd(on, lit => CourtTheme.Vector(64, 64, $"""
            <g fill="{(lit ? "#f6d68b" : "#7d7466")}"><path d="M20 12C29 12 30 24 28 33L16 34C11 25 12 12 20 12ZM16 38L28 37Q29 48 22 48Q16 48 16 38Z"/>
            <path d="M44 18C53 18 54 31 49 40L37 38C35 29 36 18 44 18ZM37 42L48 44Q48 55 41 54Q35 53 37 42Z"/></g>
            {(lit ? "" : "<path d=\"M10 54L54 10\" stroke=\"#e07b62\" stroke-width=\"5\" stroke-linecap=\"round\"/>")}
            """));
        button.AddThemeStyleboxOverride("normal", Pill(on ? "b08c4a" : "4a4236", (int)button.Size.X / 4));
        button.TooltipText = on ? "Turn tracking off" : "Turn tracking on";
    }

    /// <summary>What the player chose for the maps, kept beside the places of the windows.</summary>
    internal static bool Chosen(string key)
    {
        var config = new ConfigFile();
        return !FloatingPanel.InTest && config.Load(FloatingPanel.FileName) == Error.Ok && config.GetValue("tracking", key, false).AsBool();
    }

    internal static void Choose(string key, bool value)
    {
        if (FloatingPanel.InTest) return;
        var config = new ConfigFile();
        config.Load(FloatingPanel.FileName);
        config.SetValue("tracking", key, value);
        if (config.SaveSafely(FloatingPanel.FileName) != Error.Ok) GD.PushWarning("Could not save the choice for the maps.");
    }

    internal static string Text(float zoom) => zoom.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture) + "x";

    /// <summary>The next step in or out from a zoom.</summary>
    internal static float Step(float[] zooms, float zoom, int way)
    {
        int at = Array.FindIndex(zooms, z => z >= zoom - .01f);
        return zooms[Math.Clamp((at < 0 ? zooms.Length - 1 : at) + way, 0, zooms.Length - 1)];
    }

    private static readonly string[] Points = ["W", "SW", "S", "SE", "E", "NE", "N", "NW"];
    internal static string Facing(float yaw) => Points[(int)MathF.Round(Mathf.PosMod(yaw, MathF.Tau) / (MathF.Tau / 8)) % 8];
    /// <summary>North, then west, as /loc gives them.</summary>
    internal static string Position(Vector3 server) => $"{server.Y:0}, {server.X:0}";
}
