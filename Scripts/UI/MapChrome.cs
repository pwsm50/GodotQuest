using Godot;

namespace CampCheck.UI;

/// <summary>The small dark badges and buttons that lie on the maps.</summary>
internal static class MapChrome
{
    internal static readonly float[] Zooms = [1, 1.5f, 2, 3, 4, 6, 8];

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

    internal static string Text(float zoom) => zoom.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture) + "x";

    /// <summary>The next step in or out from a zoom.</summary>
    internal static float Step(float zoom, int way)
    {
        int at = Array.FindIndex(Zooms, z => z >= zoom - .01f);
        return Zooms[Math.Clamp((at < 0 ? Zooms.Length - 1 : at) + way, 0, Zooms.Length - 1)];
    }

    private static readonly string[] Points = ["W", "SW", "S", "SE", "E", "NE", "N", "NW"];
    internal static string Facing(float yaw) => Points[(int)MathF.Round(Mathf.PosMod(yaw, MathF.Tau) / (MathF.Tau / 8)) % 8];
    /// <summary>North, then west, as /loc gives them.</summary>
    internal static string Position(Vector3 server) => $"{server.Y:0}, {server.X:0}";
}
