using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Items;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Opens the windows of the game one after the other, always with the same content, for <see cref="ThemeChecks"/>.</summary>
internal static class ThemeGallery
{
    internal static (string Name, Action Open, Action Close)[] Scenes(WorldSession world, string assets)
    {
        var game = world.Gameplay!;
        var who = game.Character;
        HoverCard.Hide(game);
        CanvasLayer? front = null;
        return
        [
            ("hud", () =>
            {
                game.SelectTarget(game.Content.Npcs.First(n => n.IsAlive && n.Def.IsAttackable));
                game.ChatInput("/bot 1");
            }, () => { }),
            ("sheet", game.Sheet.Open, game.Sheet.Close),
            ("book", game.SpellBook.Open, game.SpellBook.Close),
            ("journal", game.Journal.Open, game.Journal.Close),
            ("bestiary", game.Creatures.Open, game.Creatures.Close),
            ("map", world.Hud.ToggleWorldMap, world.Hud.ToggleWorldMap),
            ("skills", game.Skills.Toggle, game.Skills.Hide),
            ("factions", game.Standings.Toggle, game.Standings.Hide),
            ("help", () => game.HelpPanel.Open(HelpWindow.Page.Keys), game.HelpPanel.Hide),
            ("friends", () => game.FriendPanel.Open(), game.FriendPanel.Hide),
            ("alternate", game.Alternate.Toggle, game.Alternate.Hide),
            ("macros", game.MacroEditor.Toggle, game.MacroEditor.Hide),
            ("shop", () => game.Vendor.Open("CLERIC", "Merchant"), game.Vendor.Close),
            ("card", () => HoverCard.Show(game.Chat.PanelsForTest[0], ItemCards.For(who, ItemDatabase.All.First(i => i.ValueCopper > 1000 && i.IsWeapon))), () => HoverCard.Hide(game.Chat.PanelsForTest[0])),
            ("menu", game.Escape.Open, game.Escape.Close),
            ("graphics", () => { game.Escape.OpenOptions(); game.Escape.SelectTab("graphics"); }, game.Escape.Close),
            ("controls", () => { game.Escape.OpenOptions(); game.Escape.SelectTab("controls"); }, game.Escape.Close),
            ("creation", () =>
            {
                front = new CanvasLayer { Name = "Creation", Layer = 90 };
                game.AddChild(front);
                var page = new CharacterCreationPage([], assets);
                front.AddChild(page);
                page.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
            }, () => front!.QueueFree()),
        ];
    }

    internal static async Task Frames(Node near, int n = 4) { for (int i = 0; i < n; i++) await near.ToSignal(near.GetTree(), SceneTree.SignalName.ProcessFrame); }

    /// <summary>Pictures of every window as it is now.</summary>
    internal static async Task Photograph(WorldSession world, string assets, string prefix, Func<string, Task> capture, Action<string>? look = null)
    {
        var game = world.Gameplay!;
        string only = OS.GetEnvironment("CAMP_CHECK_THEME_WINDOWS");
        foreach (var (name, open, close) in Scenes(world, assets))
        {
            if (only != "" && !only.Split(',').Contains(name)) continue;
            open();
            await Frames(game, 6);
            look?.Invoke(name);
            await capture($"{prefix}-{name}");
            close();
            await Frames(game, 3);
        }
    }
}
