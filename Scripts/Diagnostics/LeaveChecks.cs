using CampCheck.Game;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>The windows of a merchant, banker or speaker close once the player is 15 m away. Runs alone in <see cref="SurvivalChecks"/> and on a server in <see cref="ShopChecks"/>.</summary>
internal static class LeaveChecks
{
    internal static async Task Run(GameplaySession game, Action<bool, string> check)
    {
        async Task Frames(int count)
        {
            for (int i = 0; i < count; i++) await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
        }
        var home = game.SpotForTest;
        var root = game.Character.Inventory.Root;
        var kept = root.Slots;
        root.Slots = new InventoryItem?[kept.Length];
        root.Slots[0] = new() { Id = "bone_chip", Count = 7 };
        var seller = game.Content.Npcs.First(n => n.IsAlive && n.Name == "Innkeep Larya");
        void Stand(float away, float up = 0f) => game.SpotForTest = new Vector3(seller.WorldX + away, seller.WorldY + .1f + up, seller.WorldZ);
        // Falling between the frames must not count, so the height is set anew before each one.
        async Task Stay(float away, float up = 0f)
        {
            for (int i = 0; i < 4; i++) { Stand(away, up); await Frames(1); }
        }
        async Task Leaves(string what, Action open, Func<bool> shows)
        {
            Stand(2f);
            open();
            await Stay(2f);
            bool opened = shows();
            await Stay(14.5f);
            check(opened && shows(), $"{what} stays open within 15 m");
            await Stay(15.5f);
            check(!shows(), $"{what} closes at 15 m");
            Stand(2f);
            open();
            await Stay(2f);
            opened = shows();
            await Stay(0f, 16f);
            check(opened && !shows(), $"{what} closes 15 m above too");
        }

        await Leaves("a shop", () => game.OpenShopForTest(seller), () => game.Vendor.IsOpen);
        await Leaves("a conversation", () => game.Content.ShowScripted(seller, new DialogNodeDef { Id = "check", NpcText = "Stay a while.", Heard = true }), () => game.Dialog.IsShowing);

        Stand(2f);
        game.OpenShopForTest(seller);
        game.Sheet.Open();
        await Stay(2f);
        var cell = game.Sheet.CellForTest(0);
        var at = cell.GetGlobalRect().GetCenter();
        foreach (bool pressed in new[] { true, false })
            game.GetViewport().PushInput(new InputEventMouseButton { ButtonIndex = MouseButton.Left, Pressed = pressed, Position = at, GlobalPosition = at }, true);
        bool carried = game.Sheet.IsCarrying;
        await Stay(16f);
        check(carried && !game.Sheet.IsCarrying && root.Slots[0] is { Id: "bone_chip", Count: 7 }, $"what was on the pointer is back in its place (carried {carried})");
        game.Sheet.Close();
        root.Slots = kept;
        game.Sheet.UpdateBag();
        game.SpotForTest = home;
    }
}
