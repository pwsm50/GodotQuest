using CampCheck.Game;
using CampCheck.UI;
using CampCheck.World;
using Godot;
using Skin = CampCheck.UI.Skin;

namespace CampCheck.Diagnostics;

/// <summary>
/// The themes of the interface: the setting, every window in every theme, and that the game's own look comes back exactly as it was.
/// CAMP_CHECK_THEMES_ONLY=1 with --self-test, or the name of one theme, such as Kaladim, or own for only pictures of the own look.
/// CAMP_CHECK_THEME_WINDOWS=sheet,book for only those windows. With a display it saves a picture of each.
/// </summary>
internal static class ThemeChecks
{
    internal static async Task<bool> Run(WorldSession world, string assets, Func<string, Task> capture, string only)
    {
        int wrong = 0;
        void Check(bool ok, string name) { GD.Print($"THEMES {(ok ? "ok" : "ISSUE")} {name}"); if (!ok) wrong++; }
        var game = world.Gameplay!;
        var root = game.GetTree().Root;
        Task Frames(int n = 4) => ThemeGallery.Frames(game, n);
        game.GetViewport().Disable3D = true; // Only the interface matters here.
        if (only == "own") { await ThemeGallery.Photograph(world, assets, "own", capture); return true; }

        // The setting.
        game.Escape.OpenOptions();
        game.Escape.SelectTab("themes");
        await Frames(20);
        var samples = game.Escape.ThemesForTest;
        Check(samples.Count == Enum.GetValues<UiTheme>().Length && samples.All(s => s.Loaded), $"{samples.Count} themes to choose from");
        Check(new GameSettings(false).Theme == UiTheme.EverQuest && Skin.Current == null && samples.Single(s => s.IsChosen).Shown == UiTheme.EverQuest, "the first one is the game's own look");
        Check(Dresser.CountForTest == 0, "which nothing touches");
        await capture("themes-setting");
        // With the mouse, as a player does it.
        async Task Choose(UiTheme theme)
        {
            var sample = samples.Single(s => s.Shown == theme);
            for (Node at = sample; at != null; at = at.GetParent()) if (at is ScrollContainer list) list.EnsureControlVisible(sample);
            await Frames(3);
            var spot = sample.GetGlobalTransformWithCanvas() * (sample.Size / 2);
            root.PushInput(new InputEventMouseMotion { Position = spot, GlobalPosition = spot }, true);
            await Frames(2);
            var over = root.GuiGetHoveredControl();
            if (over != sample) GD.Print($"THEMES      the mouse is over {over?.GetPath()} at {spot}");
            foreach (bool down in new[] { true, false })
            {
                root.PushInput(new InputEventMouseButton { Position = spot, GlobalPosition = spot, ButtonIndex = MouseButton.Left, Pressed = down }, true);
                await Frames(1);
            }
        }

        var cut = new Dictionary<string, HashSet<string>>();
        game.Escape.Close();
        await ThemeGallery.Photograph(world, assets, "EverQuest", _ => Task.CompletedTask, name => cut[name] = [.. CutOff(root)]);
        foreach (var theme in Enum.GetValues<UiTheme>().Where(t => t != UiTheme.EverQuest && (only == "1" || only.Split(',').Contains(t.ToString()))))
        {
            game.Escape.OpenOptions();
            game.Escape.SelectTab("themes");
            await Frames(2);
            ulong start = Time.GetTicksUsec();
            await Choose(theme);
            float took = (Time.GetTicksUsec() - start) / 1000f;
            Check(Skin.Current?.Id == theme && new GameSettings().Theme == theme && samples.Single(s => s.IsChosen).Shown == theme, $"a click chooses {theme} and saves it, {took:0} ms for {Dresser.CountForTest} parts");
            await Frames(3);
            await capture($"themes-{theme}-setting");
            game.Escape.Close();
            await ThemeGallery.Photograph(world, assets, "themes-" + theme, capture, name =>
            {
                var more = CutOff(root).Where(t => !cut[name].Contains(t)).ToArray();
                if (more.Length > 0) Check(false, $"{theme} {name}: cut off {string.Join(" | ", more.Take(12))}");
                foreach (string pale in Unreadable(root).Take(8)) Check(false, $"{theme} {name}: {pale}");
            });
        }

        game.Escape.OpenOptions();
        game.Escape.SelectTab("themes");
        await Choose(UiTheme.EverQuest);
        await Frames();
        Check(Skin.Current == null && Dresser.CountForTest == 0, "back to the game's own look");
        // At one moment, so that nothing but the theme can change anything.
        var before = Clothes(root);
        foreach (var theme in Enum.GetValues<UiTheme>()) { Skin.Use(theme); Skin.Use(theme == UiTheme.Clean ? UiTheme.EverQuest : theme + 1); }
        Skin.Use(UiTheme.EverQuest);
        var after = Clothes(root);
        var changed = before.Where(p => !after.TryGetValue(p.Key, out var now) || now != p.Value).ToArray();
        foreach (var (id, was) in changed.Take(5)) GD.Print($"THEMES      {(GodotObject.InstanceFromId(id) as Node)?.GetPath()}\n       {was}\n       {after.GetValueOrDefault(id)}");
        Check(changed.Length == 0, $"after every theme each part has its own look again, {before.Count} compared");
        Check(after.Values.All(t => !t.Contains("SkinBox")), "and no part of a theme is left anywhere");
        game.Escape.Close();
        GD.Print($"THEMES finished, {wrong} issues");
        return wrong == 0;
    }

    private static IEnumerable<T> All<T>(Node from) where T : Node
        => from.GetChildren().SelectMany(child => (child is T one ? new[] { one } : []).Concat(All<T>(child)));

    /// <summary>Everything a theme may change on every part.</summary>
    private static Dictionary<ulong, string> Clothes(Node root) => All<Control>(root).ToDictionary(c => c.GetInstanceId(), c =>
    {
        var text = new System.Text.StringBuilder(c.SelfModulate.ToHtml());
        foreach (string box in new[] { "panel", "normal", "hover", "pressed", "disabled", "focus", "hover_pressed", "read_only" })
            if (c.HasThemeStyleboxOverride(box)) { var style = c.GetThemeStylebox(box); text.Append($" {box}={style.GetClass()}{(style is SkinBox ? "SkinBox" : "")}{(style as StyleBoxFlat)?.BgColor.ToHtml()}{(style as StyleBoxFlat)?.BorderColor.ToHtml()}"); }
        foreach (string ink in new[] { "font_color", "font_hover_color", "font_pressed_color", "font_disabled_color", "font_focus_color", "font_hover_pressed_color", "font_placeholder_color", "font_uneditable_color", "default_color", "font_shadow_color", "font_outline_color" })
            if (c.HasThemeColorOverride(ink)) text.Append($" {ink}={c.GetThemeColor(ink).ToHtml()}");
        foreach (string face in new[] { "font", "normal_font", "bold_font" })
            if (c.HasThemeFontOverride(face)) text.Append($" {face}={c.GetThemeFont(face).GetInstanceId()}");
        if (c is ColorRect rect) text.Append(" rect=" + rect.Color.ToHtml());
        if (c is TextureRect { Texture: { } texture }) text.Append(" picture=" + texture.GetInstanceId());
        return text.ToString();
    });

    /// <summary>Texts that are wider than their place.</summary>
    private static IEnumerable<string> CutOff(Node root)
    {
        foreach (var label in All<Label>(root).Where(l => l.IsVisibleInTree() && l.Text != "" && l.AutowrapMode == TextServer.AutowrapMode.Off && l.Size.X > 4))
            if (label.GetThemeFont("font").GetMultilineStringSize(label.Text, fontSize: label.GetThemeFontSize("font_size")).X > label.Size.X + 1.5f) yield return label.Text;
        foreach (var button in All<Button>(root).Where(b => b.IsVisibleInTree() && b.Text != "" && b.ClipText))
            if (button.GetThemeFont("font").GetStringSize(button.Text, fontSize: button.GetThemeFontSize("font_size")).X > button.Size.X + 1.5f) yield return button.Text;
    }

    /// <summary>Texts in a frame of the theme that are hardly lighter or darker than it.</summary>
    private static IEnumerable<string> Unreadable(Node root)
    {
        var skin = Skin.Current!;
        foreach (var label in All<Label>(root).Where(l => l.IsVisibleInTree() && l.Text.Trim() != ""))
        {
            Color ink = label.GetThemeColor("font_color"), ground = default;
            if (ink.A < .3f || label.HasThemeStyleboxOverride("normal")) continue;
            for (Node? at = label.GetParent(); at is Control part; at = at.GetParent())
            {
                string name = part is Button ? "normal" : "panel";
                if (part is not (Button or Panel or PanelContainer) || !part.HasThemeStyleboxOverride(name) || part.GetThemeStylebox(name) is not SkinBox box || box.Own.BgColor.A < .45f) continue;
                ground = part is Button ? new Color(Skin.IsChosen(box.Own.BgColor) ? skin.Chosen : skin.Button) : new Color(skin.Solid);
                if (ground.A < .5f) ground = new Color(skin.Solid);
                break;
            }
            if (ground.A == 0) continue;
            float a = ink.Luminance, b = ground.Luminance, contrast = (Math.Max(a, b) + .05f) / (Math.Min(a, b) + .05f);
            if (contrast < 1.9f && !label.HasMeta("skin")) yield return $"\"{label.Text}\" {ink.ToHtml()} on {ground.ToHtml()} ({contrast:0.0})";
        }
    }
}
