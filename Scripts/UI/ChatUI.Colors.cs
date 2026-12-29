using Godot;

namespace CampCheck.UI;

/// <summary>The color of each kind of line. The player may choose others in the settings, and they are saved with the windows.</summary>
internal partial class ChatUI
{
    private const string Links="Item links";
    // In the order of ChatKind. A new kind needs its color here.
    private static readonly string[] ColorsByKind = ["eee8da","e3b9ee","ff9382","99d7fc","fdc16c","85e3da","95db86","eda5ff","e7ad98","ffe098","b1d995","b9c6db","ffe398","caa3ff","a8e0c8","ff6f5e","c8b6e6","5fe06a"];
    /// <summary>Everything that has a color of its own.</summary>
    internal static readonly string[] ColorNames = [..Enum.GetNames<ChatKind>(),Links];
    private static readonly Dictionary<string,Color> DefaultColors = ColorNames.Zip([..ColorsByKind,"ff9df5"],(name,hex)=>(name,hex)).ToDictionary(c=>c.name,c=>new Color(c.hex));
    /// <summary>Only what the player has chosen, so that the rest follows when a default changes.</summary>
    private Dictionary<string,string> _colors = [];
    private bool _colorsChanged;

    internal Color ColorOf(string name) => _colors.TryGetValue(name,out string? own) ? new Color(own) : DefaultColors[name];
    private Color ColorOf(ChatKind kind) => ColorOf(kind.ToString());
    internal bool HasOwnColor(string name) => _colors.ContainsKey(name);

    /// <summary>Nothing brings back the default. The windows follow with ApplyColors.</summary>
    internal void SetColor(string name,Color? color)
    {
        if (color is { } own && own.ToHtml(false)!=DefaultColors[name].ToHtml(false)) _colors[name]=own.ToHtml(false);
        else if (!_colors.Remove(name)) return;
        _colorsChanged=true;
    }

    /// <returns>Whether a color was changed since the last time.</returns>
    internal bool ApplyColors()
    {
        if (!_colorsChanged) return false;
        _colorsChanged=false;
        foreach (var p in _panes) { Replay(p); Strip(p); }
        Save();
        return true;
    }

    private static Dictionary<string,string> Valid(Dictionary<string,string>? colors)
        => (colors ?? []).Where(c=>c.Value!=null && Color.HtmlIsValid(c.Value)).ToDictionary();
}
