using CampCheck.Game;
using CampCheck.Game.Items;
using CampCheck.Net;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// The loot window by item, the corpses beside an item, a right-click on a corpse, and rules that apply at once.
/// CAMP_CHECK_FEEL_ONLY=loot, and CAMP_CHECK_ONLINE_ONLY=loot on a server with a second player.
/// </summary>
internal static class LootWindowChecks
{
    private const string Bone = "bone_chip", Silk = "silk_thread", Pouch = "field_pouch";

    internal static async Task Run(GameplaySession game, WorldSession world, Action<bool, string> Check, Func<string, Task> picture)
    {
        var (ledger, window, view, rig, player) = (game.Loot, game.LootPanel, game.GetViewport(), world.CameraRig, world.Player!);
        var inventory = game.Character.Inventory;
        async Task Wait(double seconds) => await game.ToSignal(game.GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);
        Vector2 mouse = default;
        void Motion(Vector2 to)
        {
            view.PushInput(new InputEventMouseMotion { Position = to, GlobalPosition = to, Relative = to - mouse }, true);
            mouse = to;
        }
        void Click()
        {
            foreach (bool down in new[] { true, false })
                view.PushInput(new InputEventMouseButton { Position = mouse, GlobalPosition = mouse, ButtonIndex = MouseButton.Left, Pressed = down, ButtonMask = down ? MouseButtonMask.Left : 0 }, true);
        }
        static Vector2 Middle(Control c) => c.GetGlobalRect().GetCenter();
        int Have(string id) => inventory.Root.Contents().Where(i => i.Id == id).Sum(i => i.Count);

        player.TeleportTo(DeathChecks.StandOnGround(world));
        await Wait(.5);
        bool input = player.InputEnabled;
        player.InputEnabled = true;
        var here = player.GlobalPosition;
        string model = game.Content.Npcs.First(n => n.Def.IsAttackable).Def.ModelCode;
        Remains Body(string name, float x, float z, params (string Id, int Count)[] drops) => new()
        {
            Name = name, Model = model, Height = 6, X = here.X + x, Y = here.Y, Z = here.Z + z,
            Drops = drops.Select(d => new InventoryItem { Id = d.Id, Count = d.Count }).ToList()
        };
        var first = Body("a decaying skeleton", 4, 0, (Bone, 3), (Silk, 2));
        var second = Body("a decaying skeleton", 0, 9, (Bone, 1), (Bone, 1));
        var third = Body("a large rat", -12, 0, (Pouch, 1), (Bone, 2));
        var rules = ledger.Rules;
        Array.Clear(inventory.Root.Slots);
        ledger.Restore([first, second, third], new());
        window.Close();
        await Wait(.3);

        // A right-click on a corpse.
        Vector2? Aim(string id, Vector3 at)
        {
            for (int turn = 0; turn < 32; turn++)
            {
                rig.AddYaw(Mathf.Tau / 32);
                for (int i = 0; i < 20; i++) rig._Process(.1);
                if (rig.Camera.IsPositionBehind(at)) continue;
                var point = rig.Camera.UnprojectPosition(at);
                for (int dy = -40; dy <= 40; dy += 8)
                    for (int dx = -40; dx <= 40; dx += 8)
                    {
                        var spot = point + new Vector2(dx, dy);
                        if (view.GetVisibleRect().HasPoint(spot) && game.Actors.PickVisible(rig.Camera, spot) == null && game.Actors.PickCorpse(rig.Camera, spot) == id) return spot;
                    }
            }
            return null;
        }
        void Right(Vector2 at, float travel)
        {
            rig._UnhandledInput(new InputEventMouseButton { ButtonIndex = MouseButton.Right, Pressed = true, Position = at });
            if (travel > 0) rig._UnhandledInput(new InputEventMouseMotion { Relative = new Vector2(travel, 0) });
            rig._UnhandledInput(new InputEventMouseButton { ButtonIndex = MouseButton.Right, Position = at });
        }
        var aim = Aim(first.Id, new Vector3(first.X, first.Y + .3f, first.Z));
        Check(aim != null, "the corpse can be pointed at");
        if (aim is { } body)
        {
            Right(body, 60);
            Check(!window.Visible, "turning the camera over a corpse opens nothing");
            rig.AddYaw(60 * CameraRig.MouseSensitivity);
            Right(body, 1);
            Check(window.Visible, "a right-click on a corpse opens the loot window");
            window.Close();
        }
        window.Open();
        await Wait(.3);

        // One row for each item.
        var piles = ledger.Piles();
        Check(piles.Count == 3 && piles.Single(p => p.Id == Bone) is { Count: 7, Held: 0, Bodies.Count: 3 }, "seven bone chips of three corpses are one entry");
        var row = window.RowForTest(Bone);
        Check(row != null && row.FindChildren("*", "Label", true, false).OfType<UI.StackBadge>().Any(l => l.Text == "7"), "the number on its picture is 7");

        // The corpses beside it, and the way to them.
        var list = window.SourcesForTest;
        Check(!list.Visible, "no list without the mouse on an item");
        Motion(Middle(row!.GetChild<Control>(0)));
        await Wait(.3);
        var names = window.SourceButtonsForTest;
        Check(list.Visible && names.Select(b => b.TooltipText).SequenceEqual(["a decaying skeleton", "a decaying skeleton", "a large rat"]), "the mouse on it lists who dropped it, the nearest first");
        Check(view.GetVisibleRect().Encloses(list.GetGlobalRect()), "the list is on the screen");
        Check(UI.HoverCard.CardsForTest(game) is [var card, ..] && card.TextForTest.StartsWith(ItemDatabase.Get(Bone)!.Name) && !card.GetGlobalRect().Intersects(list.GetGlobalRect()) && card.GetGlobalRect().Grow(40).HasPoint(mouse), "the item has its description, which leaves the list free");
        await picture("loot-list");
        // Straight to the last name, which may cross other rows.
        var goal = Middle(names[2]);
        for (int i = 1; i <= 5; i++) { Motion(mouse.Lerp(goal, i / 5f)); await Wait(.02); }
        await Wait(.6);
        Check(list.Visible && window.SourceButtonsForTest.Count == 3, "the list stays while the mouse is on it");
        Click();
        await Wait(.1);
        Check(game.Actors.MarkedCorpse == third.Id && game.Actors.BeaconForTest is { Shining: true }, "a click on a name lights up that corpse");
        await picture("loot-rat");
        Motion(Middle(names[0]));
        Click();
        await Wait(.1);
        Check(game.Actors.MarkedCorpse == first.Id, "another name lights up that one instead");
        rig.AddYaw(0);
        await picture("loot-lit");
        Click();
        await Wait(.1);
        Check(game.Actors.MarkedCorpse == null && game.Actors.BeaconForTest is { Shining: false }, "a second click ends it");
        Motion(Vector2.One);
        await Wait(.6);
        Check(!list.Visible, "the list goes when the mouse leaves");

        // Some, then all.
        ledger.Take(Bone, 2);
        Check(Have(Bone) == 2 && ledger.Piles().Single(p => p.Id == Bone).Count == 5, "a part of them can be taken");
        Motion(Middle(window.RowForTest(Bone)!.GetChild<Control>(0)));
        Click();
        await Wait(.1);
        Check(Have(Bone) == 7 && !ledger.Piles().Any(p => p.Id == Bone) && !ledger.Pending.Contains(second) && window.RowForTest(Bone) == null, "a click takes them from every corpse");
        Check(ledger.Pending.Count == 2 && window.Visible, "corpses with something else stay");

        // Default actions, chosen in the window.
        Button Action(string id, LootRule rule) => window.RowForTest(id)!.GetChild<Button>((int)rule);
        void Choose(string id, LootRule rule) { Motion(Middle(Action(id, rule))); Click(); }
        ledger.Restore([Body("a rat", 3, 3, (Silk, 2)), Body("a bat", 3, -3, (Silk, 3), (Bone, 4)), Body("a wolf", -3, 3, (Pouch, 1))], new());
        window.RefreshList();
        await Wait(.1);
        int purse = game.Combat.CoinsCopper;
        var silk = ItemDatabase.Get(Silk)!;
        long price = LootLedger.AutoPrice(silk, 2) + LootLedger.AutoPrice(silk, 3);
        await picture("loot-actions");
        Choose(Silk, LootRule.Sell);
        Click();
        await Wait(.1);
        Check(price > 0 && game.Combat.CoinsCopper == purse + price && ledger.Piles().All(p => p.Id != Silk) && ledger.Rules[Silk] == LootRule.Sell, "auto-sell sells all that waits, at once");
        Check(ledger.Rules.Count == 1, "a double-click leaves the item that moved up alone");

        // Marked as not for sale at a merchant.
        purse = game.Combat.CoinsCopper;
        ledger.Owner.SetNotForSale(Silk, true);
        ledger.SetRule(Silk, LootRule.Manual);
        var roll = ledger.Roll;
        ledger.Roll = _ => new(0, [new() { Id = Silk, Count = 2 }]);
        ledger.SetRule(Silk, LootRule.Sell);
        ledger.Kill(game.Content.Npcs[0]);
        ledger.Roll = roll;
        window.RefreshList();
        await Wait(.1);
        Check(game.Combat.CoinsCopper == purse && ledger.Piles().Single(p => p.Id == Silk).Count == 2, "auto-sell leaves what is marked as not for sale");
        ledger.SetRule(Silk, LootRule.Manual);
        await Wait(.1);
        Check(Action(Silk, LootRule.Sell).Disabled && !Action(Silk, LootRule.Loot).Disabled, "and cannot be chosen for it");
        ledger.Owner.SetNotForSale(Silk, false);
        await Wait(.1);
        Check(!Action(Silk, LootRule.Sell).Disabled, "until the mark is gone");
        ledger.SetRule(Silk, LootRule.Sell);
        Check(game.Combat.CoinsCopper == purse + LootLedger.AutoPrice(silk, 2) && ledger.Piles().All(p => p.Id != Silk), "then it is sold");
        await Wait(.25);
        int chips = Have(Bone);
        Choose(Bone, LootRule.Destroy);
        await Wait(.1);
        Check(ledger.Piles().All(p => p.Id != Bone) && Have(Bone) == chips, "auto-destroy destroys what waits and nothing that is carried");
        await Wait(.25);
        Choose(Pouch, LootRule.Loot);
        await Wait(.1);
        Check(Have(Pouch) == 1 && ledger.Pending.Count == 0, "auto-loot loots all that waits");

        // Without room everything that does not fit stays.
        var full = inventory.Root;
        inventory.Root = new() { Slots = [new() { Id = Pouch }] };
        ledger.Restore([Body("a rat", 3, 3, (Silk, 2))], new());
        ledger.SetRule(Silk, LootRule.Loot);
        Check(ledger.Pending.Count == 1 && ledger.Piles().Single().Count == 2, "with full bags auto-loot leaves it there");
        inventory.Root = full;
        window.RefreshList();
        await Wait(.1);
        await Wait(.25);
        Choose(Silk, LootRule.Loot);
        await Wait(.3);
        Check(!ledger.Rules.ContainsKey(Silk) && ledger.Pending.Count == 1, "a click on the chosen action turns it off");
        Choose(Silk, LootRule.Loot);
        await Wait(.3);
        Check(Have(Silk) == 2 && ledger.Pending.Count == 0, "and another click tries again");

        // The page of the rules keeps its place.
        window.Open(true);
        await Wait(.1);
        window.ListForTest.ScrollVertical = 700;
        await Wait(.1);
        var middle = window.ListForTest.GetGlobalRect();
        var action = window.ListForTest.FindChildren("*", "Button", true, false).OfType<Button>().First(b => b.Text == "Auto-loot" && middle.Encloses(b.GetGlobalRect()));
        int had = ledger.Rules.Count;
        Motion(Middle(action));
        Click();
        await Wait(.1);
        Check(ledger.Rules.Count == had + 1 && window.ListForTest.ScrollVertical == 700, "choosing an action keeps the place in the item rules");
        await picture("loot-rules");

        // The player's own corpse still gives everything back.
        window.Close();
        var grave = new PlayerCorpse { Zone = world.ZoneCode, Owner = "Myself", Model = model, Height = 6, X = here.X + 2, Y = here.Y, Z = here.Z, Copper = 77 };
        game.Graves.Add(grave);
        await Wait(1.5);
        purse = game.Combat.CoinsCopper;
        aim = Aim(grave.Id, new Vector3(grave.X, grave.Y + .3f, grave.Z));
        Check(aim != null, "the player's own corpse can be pointed at");
        if (aim is { } mine) Right(mine, 0);
        Check(game.Combat.CoinsCopper == purse + 77 && !game.Graves.All.Contains(grave) && !window.Visible, "a right-click on it takes everything back");
        if (game.Graves.All.Contains(grave)) game.Graves.Remove(grave);
        ledger.Restore([], rules);
        player.InputEnabled = input;
    }

    /// <summary>Free corpses, which the server gives to whoever asks first, and those of others.</summary>
    internal static async Task Online(GameplaySession game, WorldSession world, OnlineClient friend, Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until)
    {
        var ledger = game.Loot;
        var here = world.Player!.GlobalPosition;
        string model = game.Content.Npcs.First(n => n.Def.IsAttackable).Def.ModelCode;
        SharedBody Left(string name, float x, bool free, params string[] drops) => new()
        {
            Free = free,
            What = new() { Name = name, Model = model, Height = 6, X = here.X + x, Y = here.Y, Z = here.Z, Drops = drops.Select(d => new InventoryItem { Id = d, Count = 2 }).ToList() }
        };
        ledger.Restore([], new());
        foreach (var body in new[] { Left("a rat", 3, true, Silk), Left("a bat", 5, true, Silk, Bone), Left("a wolf", 7, false, Silk) }) friend.Tell(Msg.Body, body.Write);
        await Until(() => ledger.Free.Count == 2 && game.Bodies.Count == 3, "the corpses of the friend", 5);
        Check(ledger.Piles().Single(p => p.Id == Silk) is { Count: 4, Bodies.Count: 2 }, "free corpses count, and what still belongs to the friend does not");
        int purse = game.Combat.CoinsCopper;
        long price = 2 * LootLedger.AutoPrice(ItemDatabase.Get(Silk)!, 2);
        ledger.SetRule(Silk, LootRule.Sell);
        await Until(() => game.Combat.CoinsCopper != purse && ledger.Free.Count == 0, "the server to hand them over", 5);
        await Until(() => game.Combat.CoinsCopper == purse + price, "both to be sold", 5);
        Check(game.Bodies.Count == 1 && ledger.Pending is [{ Name: "a bat", Drops: [{ Id: Bone, Count: 2 }] }], "a new rule sells from free corpses too, and the rest of them waits");
        ledger.Take(Bone);
        Check(ledger.Pending.Count == 0, "until it is taken");
        Check(game.Bodies.Single().What.Name == "a wolf", "the friend's own kill is untouched");
        ledger.Restore([], new());
    }
}
