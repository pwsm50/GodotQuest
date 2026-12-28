using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

/// <summary>
/// Tells of a new level near the top of the screen: how the stats grew and what the character can learn or do from now on.
/// Only text on a dark gradient, no window. It fades out after five seconds, stays while the pointer is on it and goes at once with a click.
/// </summary>
internal partial class LevelUpOverlay : Control
{
    internal const int Wide = 780;
    internal const double HoldSeconds = 5, FadeSeconds = .8, AppearSeconds = .25;
    /// <summary>More than this in one list, after a jump of many levels, is only counted.</summary>
    private const int MostListed = 12;
    private const int Room = 90, IconSide = 26;

    private static Texture2D? _shade;
    private readonly Control _content;
    private readonly TextureRect _back;
    private CharacterState? _who;
    private Func<bool>? _editing;
    private LevelGain? _gain;
    private bool _sample;
    private double _left;

    internal string TextForTest => string.Join("\n", _content.FindChildren("*", nameof(Label), true, false).OfType<Label>().Select(l => l.Text));
    internal Control? EntryForTest(string name) => _content.FindChildren("*", nameof(Label), true, false).OfType<Label>().FirstOrDefault(l => l.Text == name)?.GetParent<Control>();

    internal LevelUpOverlay()
    {
        Name = "LevelUpOverlay";
        // Before the interface editor, which hides what the player switched off.
        ProcessPriority = -1;
        Size = new(Wide, 100);
        _back = At(this, new TextureRect { Texture = _shade ??= Shadow(), ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, MouseFilter = MouseFilterEnum.Ignore }, 0, 0, Wide, 100);
        _content = At(this, new Control { MouseFilter = MouseFilterEnum.Ignore }, 0, 0, Wide, 100);
        Hide();
    }

    /// <summary>Lets the player move and scale it, and puts it where they left it. A click without a drag closes it.</summary>
    internal void EnableHandles() => FloatingPanel.AttachHud(this, "levelup", 1f, clicked: _ => Dismiss(), growsDown: true);

    internal void Bind(CharacterState who, Func<bool> editing) => (_who, _editing) = (who, editing);

    /// <summary>Another level while the last one is still on screen adds to it.</summary>
    internal void Tell(LevelGain gain)
    {
        bool open = _gain != null && !_sample;
        _gain = open && _gain!.Now.Level == gain.From ? _gain.Then(gain) : gain;
        _sample = false;
        _left = HoldSeconds + FadeSeconds;
        if (!open) Modulate = Modulate with { A = 0 };
        Fill();
        Show();
    }

    internal void Dismiss()
    {
        if (_sample) return;
        _gain = null;
        Hide();
    }

    private bool Hovered
    {
        get
        {
            // While the mouse turns the camera there is no pointer.
            if (!IsVisibleInTree() || Input.MouseMode == Input.MouseModeEnum.Captured) return false;
            return FloatingPanel.Of(this)?.Held == true || GetViewport().GuiGetHoveredControl() is { } over && (over == this || IsAncestorOf(over));
        }
    }

    public override void _Process(double delta)
    {
        if (_who == null) return;
        bool editing = _editing?.Invoke() == true;
        if (_gain == null && editing)
        {
            var now = LevelStats.Of(_who);
            (_gain, _sample) = (LevelGain.Between(now with { Level = Math.Max(0, now.Level - 1) }, now), true);
            Fill();
        }
        else if (_sample && !editing) (_gain, _sample) = (null, false);
        if (_gain == null)
        {
            if (Visible) Hide();
            return;
        }
        // A level taken away again, with the debug buttons.
        if (_who.Level < _gain.Now.Level) { _gain = null; Hide(); return; }

        if (editing || Hovered) _left = HoldSeconds + FadeSeconds;
        else _left -= delta;
        if (_left <= 0) { Dismiss(); return; }
        float goal = (float)Math.Min(1, _left / FadeSeconds);
        Modulate = Modulate with { A = Math.Min(goal, Modulate.A + (float)(delta / AppearSeconds)) };
        if (!Visible) Show();
    }

    private void Fill()
    {
        foreach (Node old in _content.GetChildren()) { _content.RemoveChild(old); old.QueueFree(); }
        var (who, gain) = (_who!, _gain!);
        int y = 22;
        Line($"Level {gain.Now.Level}", ref y, 58, 46, Gold, serif: true);
        y += 8;
        Stats(gain, ref y);
        List("New abilities", gain.Abilities(who).Select(a => (a.Name, a.Ability)).ToList(), ref y);
        List("New skills to train", gain.ToTrain(who).Select(s => (s, (AbilityDef?)null)).ToList(), ref y);
        var spells = gain.Spells(who);
        List("New spells", spells.Where(s => !s.IsSong).Select(s => (s.Name, (AbilityDef?)s)).ToList(), ref y);
        List("New songs", spells.Where(s => s.IsSong).Select(s => (s.Name, (AbilityDef?)s)).ToList(), ref y);
        y += 24;
        _content.Size = _back.Size = Size = new(Wide, y);
        FloatingPanel.Of(this)?.Layout();
    }

    private static float Width(string text, int size, bool bold) => Typeface(false, bold, 0).GetStringSize(text, fontSize: size).X;

    private static Label Clear(Label label)
    {
        label.ClipText = false;
        label.AddThemeColorOverride("font_outline_color", new Color("000000b0"));
        label.AddThemeConstantOverride("outline_size", 4);
        return label;
    }

    private void Line(string text, ref int y, int high, int size, string color, bool serif = false, int space = 0)
    {
        Clear(Txt(_content, text, 0, y, Wide, high, size, color, serif, HorizontalAlignment.Center, bold: true, space: space));
        y += high;
    }

    private void Stats(LevelGain gain, ref int y)
    {
        int each = Math.Min(140, (Wide - 2 * Room + 40) / gain.Stats.Count), x = (Wide - each * gain.Stats.Count) / 2;
        foreach (var (name, now, by) in gain.Stats)
        {
            Clear(Txt(_content, name, x, y, each, 20, 14, "d0c6b4", align: HorizontalAlignment.Center));
            string grown = by == 0 ? "" : $"{by:+0;−0}";
            float wide = Width($"{now}", 20, true), more = grown == "" ? 0 : Width(grown, 16, true) + 6;
            int at = x + (int)((each - wide - more) / 2);
            Clear(Txt(_content, $"{now}", at, y + 20, (int)wide + 2, 28, 20, White, bold: true));
            if (grown != "") Clear(Txt(_content, grown, at + (int)wide + 6, y + 21, (int)more, 28, 16, by > 0 ? Green : Card.Bad, bold: true));
            x += each;
        }
        y += 50;
    }

    private void List(string title, List<(string Name, AbilityDef? Ability)> all, ref int y)
    {
        if (all.Count == 0) return;
        y += 12;
        Line(title, ref y, 24, 15, "d3ac5c", space: 1);
        y += 2;
        var shown = all.Take(all.Count > MostListed + 1 ? MostListed : all.Count).ToList();
        if (shown.Count < all.Count) shown.Add(($"and {all.Count - shown.Count} more", null));
        const int size = 18, high = 32, gap = 22, most = Wide - 2 * Room;
        int Side(AbilityDef? a) => a == null ? 0 : IconSide + 7;
        for (int i = 0; i < shown.Count;)
        {
            // As many as fit on one line, in the middle.
            int first = i;
            float wide = -gap;
            for (; i < shown.Count; i++)
            {
                float next = gap + Side(shown[i].Ability) + Width(shown[i].Name, size, false);
                if (i > first && wide + next > most) break;
                wide += next;
            }
            float x = (Wide - wide) / 2;
            foreach (var (name, ability) in shown.GetRange(first, i - first))
            {
                float label = Width(name, size, false) + 2;
                var entry = At(_content, new Control { MouseFilter = ability == null ? MouseFilterEnum.Ignore : MouseFilterEnum.Pass }, (int)x, y, (int)(Side(ability) + label), high);
                if (ability != null)
                {
                    var (icon, tone) = SpellBookUI.Symbol(ability);
                    Icon(entry, icon, 0, (high - IconSide) / 2, IconSide, tone);
                    HoverCard.Attach(entry, () => AbilityCards.For(_who!, ability));
                }
                Clear(Txt(entry, name, Side(ability), 0, (int)label, high, size));
                x += Side(ability) + label - 2 + gap;
            }
            y += high;
        }
    }

    /// <summary>Darkest in the middle and gone at every edge.</summary>
    private static ImageTexture Shadow()
    {
        const int wide = 256, high = 128;
        var image = Image.CreateEmpty(wide, high, false, Image.Format.Rgba8);
        for (int y = 0; y < high; y++)
            for (int x = 0; x < wide; x++)
            {
                float across = Math.Min(x + .5f, wide - x - .5f) / wide, down = Math.Min(y + .5f, high - y - .5f) / high;
                float dark = .8f * Mathf.SmoothStep(0, .22f, across) * Mathf.SmoothStep(0, .2f, down);
                image.SetPixel(x, y, new Color(.02f, .025f, .04f, dark));
            }
        return ImageTexture.CreateFromImage(image);
    }
}
