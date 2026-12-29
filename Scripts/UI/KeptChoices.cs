using System.Globalization;
using Godot;

namespace CampCheck.UI;

/// <summary>
/// How the player has set up a window: tabs, filters, order. It belongs to the character like the window places, and is the same in every
/// zone and after logging in again. A window names each choice once, calls <see cref="Keep"/> whenever it has drawn itself and
/// <see cref="Read"/> in <see cref="ILook.ReadLook"/>. SettingsKeepChecks finds all of them by itself. docs/reference/settings.md.
/// </summary>
internal sealed class KeptChoices(string window, Action shown)
{
    private const string Section = "choices";
    private static readonly Lock Files = new();

    /// <param name="Others">Values to try in a check.</param>
    internal sealed record Choice(string Key, Func<string> Get, Action<string> Set, Func<IEnumerable<string>> Others)
    {
        internal string Usual { get; } = Get();
        internal string Kept { get; set; } = Get();
    }

    private readonly List<Choice> _all = [];
    private bool _reading;
    /// <summary>What the window shows for the moment only, see <see cref="Meanwhile"/>.</summary>
    private List<string>? _moment;
    internal string Window => window;
    internal IReadOnlyList<Choice> All => _all;

    internal KeptChoices Flag(string key, Func<bool> get, Action<bool> set)
        => Add(key, () => get() ? "yes" : "no", v => set(v == "yes"), () => ["yes", "no"]);

    /// <param name="last">The largest value.</param>
    internal KeptChoices Number(string key, Func<double> get, Action<double> set, double first, double last)
        => Add(key, () => get().ToString(CultureInfo.InvariantCulture),
            v => { if (double.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out double number)) set(Math.Clamp(number, first, last)); },
            () => [first.ToString(CultureInfo.InvariantCulture), last.ToString(CultureInfo.InvariantCulture)]);

    internal KeptChoices Option<T>(string key, Func<T> get, Action<T> set) where T : struct, Enum
        => Add(key, () => get().ToString(), v => { if (Enum.TryParse(v, out T one) && Enum.IsDefined(one)) set(one); }, () => Enum.GetNames<T>());

    internal KeptChoices Box(string key, SpinBox box) => Number(key, () => box.Value, v => box.Value = v, box.MinValue, box.MaxValue);

    /// <summary>A list that always has the same lines. It is kept by its words, so that a new line in between changes nothing.</summary>
    internal KeptChoices List(string key, OptionButton list)
    {
        IEnumerable<string> Lines() => Enumerable.Range(0, list.ItemCount).Where(i => !list.IsItemSeparator(i)).Select(list.GetItemText);
        return Add(key, () => list.Selected < 0 ? "" : list.GetItemText(list.Selected),
            v => { for (int i = 0; i < list.ItemCount; i++) if (!list.IsItemSeparator(i) && list.GetItemText(i) == v) { list.Select(i); return; } }, Lines);
    }

    internal KeptChoices Add(string key, Func<string> get, Action<string> set, Func<IEnumerable<string>> others)
    {
        _all.Add(new(key, get, set, others));
        return this;
    }

    private string Name(Choice choice) => window + "." + choice.Key;

    /// <summary>Saves what the player has changed since the last time.</summary>
    internal void Keep()
    {
        if (_reading) return;
        if (_moment != null)
        {
            if (_all.Select(c => c.Get()).SequenceEqual(_moment)) return;
            _moment = null;
        }
        var changed = _all.Where(c => c.Get() != c.Kept).ToList();
        if (changed.Count == 0) return;
        foreach (var one in changed) one.Kept = one.Get();
        if (FloatingPanel.InTest) return;
        lock (Files)
        {
            using var file = new ConfigFile();
            file.Load(FloatingPanel.FileName);
            foreach (var one in changed) file.SetValue(Section, Name(one), one.Kept);
            if (file.SaveSafely(FloatingPanel.FileName) != Error.Ok) GD.PushWarning($"Could not save the choices of {window}.");
        }
    }

    /// <summary>The game opens the window at something, and clears the filters for it. That is not the player's choice, so nothing is saved.</summary>
    internal void Meanwhile(Action show)
    {
        _reading = true;
        try { show(); }
        finally { _reading = false; }
        _moment = _all.Select(c => c.Get()).ToList();
    }

    /// <summary>The player opens the window by hand, and finds it as they left it.</summary>
    internal void Back()
    {
        if (_moment == null) return;
        _moment = null;
        Put();
    }

    /// <summary>Puts everything back to what this character has chosen, or to how it is at first.</summary>
    internal void Read()
    {
        if (FloatingPanel.InTest) return;
        using var file = new ConfigFile();
        lock (Files) file.Load(FloatingPanel.FileName);
        _moment = null;
        foreach (var one in _all) one.Kept = file.GetValue(Section, Name(one), one.Usual).AsString();
        Put();
    }

    private void Put()
    {
        _reading = true;
        try
        {
            foreach (var one in _all) if (one.Get() != one.Kept) one.Set(one.Kept);
            shown();
        }
        finally { _reading = false; }
    }
}
