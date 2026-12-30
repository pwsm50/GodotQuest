using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Items;
using CampCheck.UI;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>The descriptions beside the pointer. Part of <see cref="InventoryChecks"/>, and CAMP_CHECK_ONLINE_ONLY=hover on a server.</summary>
internal static class HoverChecks
{
    internal static async Task Run(GameplaySession game, Action<bool, string> Check, Func<string, Task> capture)
    {
        var (sheet, who, view) = (game.Sheet, game.Character, game.GetViewport());
        var root = who.Inventory.Root;
        var bar = game.ActionBar;
        var bars = bar.Snapshot();
        var whole = root.Slots.ToArray();
        var gear = who.EquippedItemIds.ToDictionary(e => e.Key, e => (e.Value, who.EquippedCount(e.Key), who.EquippedUsed(e.Key)));
        async Task Frames() { for (int i = 0; i < 3; i++) await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame); }
        void Move(Vector2 to) => view.PushInput(new InputEventMouseMotion { Position = to, GlobalPosition = to }, true);
        IReadOnlyList<Card> Over(Control what)
        {
            Move(Vector2.One);
            Move(what.GetGlobalRect().GetCenter());
            return HoverCard.CardsForTest(game);
        }
        string Text(Control what) => string.Join("\n~\n", Over(what).Select(c => c.TextForTest));
        ItemDef Item(string name) => ItemDatabase.All.First(i => i.Name == name);
        void Wear(EquipSlot slot, ItemDef? item) { who.Unequip(slot); if (item != null) Check(who.Equip(item.Id, slot), $"{item.Name} is on"); }
        
        void Hold(params ItemDef[] items)
        {
            Array.Clear(root.Slots);
            for (int i = 0; i < items.Length; i++) root.Slots[i] = new() { Id = items[i].Id, Slots = new InventoryItem?[items[i].BagSlots] };
            sheet.UpdateBag();
        }

        await Every(game, Check, 40);

        foreach (var slot in who.EquippedItemIds.Keys.ToList()) who.Unequip(slot);
        bool Fine(ItemDef i) => i.EqNumber != 0 && Enum.GetValues<EquipSlot>().Any(s => who.CannotEquip(i, s) == null) && i.RecommendedLevel == 0;
        var usable = ItemDatabase.All.Where(Fine).ToList();
        ItemDef scythe = Item("Rusty Scythe"), sword = Item("Rusty Long Sword"), shield = usable.First(i => i.Kind == ItemKind.Shield && i.Ac > 5 && i.Stats.Count > 1);
        sheet.Open();
        Hold(scythe);
        await Frames();
        string text = Text(sheet.CellForTest(0));
        Check(Over(sheet.CellForTest(0)).Count == 1 && text.Contains("Two-Handed  ·  2H Slash") && !text.Contains("Off Hand") && !text.Contains("Description", StringComparison.OrdinalIgnoreCase), "with empty hands there is nothing to compare, and a scythe is two-handed");
        var size = HoverCard.BoundsForTest(game)!.Value.Size;
        Check(size.Y < 240, $"the scythe takes {size.X:0} by {size.Y:0}, where it was 399 by 557");
        await capture("hover-scythe");

        Wear(EquipSlot.MainHand, sword);
        Wear(EquipSlot.OffHand, shield);
        var cards = Over(sheet.CellForTest(0));
        text = cards.Count > 1 ? cards[1].TextForTest : "";
        Check(cards.Count == 2 && text.Contains($"{sword.Name} + {shield.Name}") && text.Contains($"{shield.Ac} AC") && text.Contains($"{sword.WeaponDamage} → {scythe.WeaponDamage}"), "a two-handed weapon is compared with both hands");
        Label Line(string end) => cards[1].GetChildren().OfType<Label>().First(l => l.Text.EndsWith(end));
        Color Of(string end) => Dresser.OwnInk(Line(end));
        string Sign(string end) => cards[1].GetChildren().OfType<Label>().First(l => l.Text is "+" or "−" && Math.Abs(l.Position.Y - Line(end).Position.Y) < 3).Text;
        Color good = new(Folio.Green), bad = new(Card.Bad);
        Check(Sign(" AC") == "−" && Of(" AC") == bad && Sign(" Damage") == "+" && Of(" Damage") == good, "more damage is green with a plus, less armor red with a minus");
        Check(Sign(" Delay") == "+" && Of(" Delay") == bad && Sign(" Weight") == (scythe.Weight > sword.Weight + shield.Weight ? "+" : "−"), "a longer delay is worse although it is more");
        await capture("hover-two-hands");
        Check(Over(sheet.EquipmentButton(EquipSlot.MainHand)).Count == 1, "worn gear is not compared with itself");

        Wear(EquipSlot.OffHand, null);
        Wear(EquipSlot.MainHand, scythe);
        Hold(shield, sword);
        await Frames();
        cards = Over(sheet.CellForTest(0));
        Check(cards.Count == 2 && cards[1].TextForTest.Contains(scythe.Name), "a shield is compared with the two-handed weapon that it would replace");
        cards = Over(sheet.CellForTest(1));
        Check(cards.Count == 2 && cards[1].TextForTest.Contains(scythe.Name), "and a sword too");

        var rings = usable.Where(i => i.Slot == EquipSlot.Finger1 && i.Stats.Count >= 3 && !i.IsLore).Take(3).ToList();
        Wear(EquipSlot.Finger1, rings[0]);
        Wear(EquipSlot.Finger2, rings[1]);
        Hold(rings[2], rings[0]);
        await Frames();
        cards = Over(sheet.CellForTest(0));
        Check(cards.Count == 3 && cards[1].TextForTest.Contains(rings[0].Name) && cards[2].TextForTest.Contains(rings[1].Name), "a ring is compared with both rings");
        await capture("hover-rings");
        Check(Over(sheet.CellForTest(1)) is [_, var same, _] && same.TextForTest.Contains("No difference"), "the same ring makes no difference");

        // At the right edge everything moves to the other side of the pointer.
        var frame = view.GetVisibleRect();
        foreach (var at in new[] { new Vector2(frame.Size.X - 9, 300), new Vector2(frame.Size.X / 2, frame.Size.Y - 9), frame.Size - Vector2.One * 9, new Vector2(3, 3) })
        {
            var spot = new Control { Position = at, Size = Vector2.One * 6 };
            var layer = new CanvasLayer { Layer = 47 };
            layer.AddChild(spot);
            game.AddChild(layer);
            HoverCard.Attach(spot, () => ItemCards.For(who, rings[2]));
            await Frames();
            var shown = Over(spot);
            Check(shown.Count == 3 && shown.All(c => frame.Encloses(c.GetGlobalRect())) && Math.Abs(at.X - shown[0].GetGlobalRect().GetCenter().X) < 220, $"beside the pointer at {at} the cards stay on the screen");
            layer.QueueFree();
        }
        await Frames();
        Check(HoverCard.CardsForTest(game).Count == 0, "and go away with what they describe");

        var effect = usable.First(i => i.Proc != null && i.IsWeapon);
        var haste = usable.First(i => i.HastePct > 0 && i.Slot == EquipSlot.Hands || i.HastePct > 0);
        Hold(effect, haste);
        await Frames();
        Check(Text(sheet.CellForTest(0)).Contains("+\n") && Text(sheet.CellForTest(0)).Contains("Combat effect: "), $"{effect.Name} tells of its effect and what it adds");
        await capture("hover-effect");
        Check(Text(sheet.CellForTest(1)).Contains("Haste"), $"{haste.Name} tells of its haste");

        await Sheet(game, Check, capture);
        Check(sheet.DeleteForTest.GetGlobalRect() is var delete && delete.End.Y <= sheet.CellForTest(0).GetGlobalRect().Position.Y && delete.End.Y > sheet.CellForTest(0).GetGlobalRect().Position.Y - 40 && sheet.RowsForTest.All(r => !r.GetGlobalRect().Intersects(delete)), "Delete is directly above the slots");

        // Without a header the sheet still tells who this is, closes, opens the other windows and moves by any empty part.
        Check(sheet.IdentityForTest.Text.Contains($"Level {who.Level}") && sheet.IdentityForTest.Text.Contains(who.RaceName) && sheet.IdentityForTest.Text.Contains(who.ClassName) && sheet.IdentityForTest.Text.Contains(StartLocationResolver.Get(who.Draft).CityName), "the sheet tells level, race, class and city");
        foreach (var race in ClassicCharacterData.Races.Values)
            foreach (ClassId cls in race.PlayableClasses)
            {
                string longest = $"Level 60 {race.Name} {ClassicCharacterData.GetClass(cls).Name}";
                float width = sheet.IdentityForTest.GetThemeFont("font").GetStringSize(longest, fontSize: 22).X;
                if (width > sheet.IdentityForTest.Size.X) Check(false, $"{longest} fits below the name");
            }
        Check(sheet.WindowButtonsForTest.Select(b => b.Text).SequenceEqual(["Skills", "Loot", "Book", "Journal", "Lockouts", "Factions"]), "the buttons for the other windows have their names");
        var panel = (Control)sheet.CloseForTest.GetParent();
        var controls = sheet.WindowButtonsForTest.Append(sheet.CloseForTest).Append(sheet.DeleteForTest).Concat(Enumerable.Range(0, 12).Select(sheet.CellForTest)).ToList();
        Check(controls.All(a => panel.GetGlobalRect().Encloses(a.GetGlobalRect()) && controls.All(b => a == b || !a.GetGlobalRect().Intersects(b.GetGlobalRect()))) && sheet.RowsForTest.All(r => controls.All(b => !r.GetGlobalRect().Intersects(b.GetGlobalRect()))), "no button covers another or a number");
        foreach (var (spot, what) in new[] { (new Vector2(470, 70), "the name"), (new Vector2(1150, 20), "the upper edge"), (new Vector2(1100, 215), "a number") })
        {
            var from = panel.GlobalPosition;
            Vector2 press = panel.GetGlobalTransform() * spot, by = new(60, 40);
            Move(press);
            view.PushInput(new InputEventMouseButton { Position = press, GlobalPosition = press, ButtonIndex = MouseButton.Left, Pressed = true }, true);
            Move(press + by);
            view.PushInput(new InputEventMouseButton { Position = press + by, GlobalPosition = press + by, ButtonIndex = MouseButton.Left }, true);
            Check(panel.GlobalPosition.DistanceTo(from + by) < 12, $"the sheet moves by {what}");
            FloatingPanel.Of(panel)!.MoveTo(from - panel.GetParent<Control>().GlobalPosition);
        }
        sheet.CloseForTest.EmitSignal(BaseButton.SignalName.Pressed);
        Check(!sheet.IsOpen, "the X closes it");
        sheet.Open();
        await Frames();

        // Things that are not worn.
        var scroll = ItemDatabase.All.First(i => i.IsScroll && Scrolls.LessonFor(who, i) != null || i.IsScroll && Scrolls.Taught(i).Count > 1);
        var food = ItemDatabase.All.First(i => i.IsFood);
        var wand = ItemDatabase.All.First(i => i.Click is { Charges: > 3 } && i.StackLimit <= 1);
        Hold(scroll, food, wand, Item("Field Pouch"));
        root.Slots[2]!.Used = 2;
        root.Slots[3]!.Slots[0] = new() { Id = "bone_chip", Count = 4 };
        await Frames();
        Check(Text(sheet.CellForTest(0)).Contains("Weight") && Text(sheet.CellForTest(0)).Contains("Target"), "a scroll tells what its spell does");
        await capture("hover-scroll");
        Check(Text(sheet.CellForTest(1)).Contains("Lasts"), "food tells how long it lasts");
        Check(Text(sheet.CellForTest(2)).Contains($"{wand.Click!.Charges - 2} of {wand.Click.Charges}"), "a used wand tells its charges");
        Check(Text(sheet.CellForTest(3)).Contains("×4") && Text(sheet.CellForTest(3)).Contains("slots"), "a bag tells what it holds");
        Over(sheet.CellForTest(3));
        sheet.Close();
        await Frames();
        Check(HoverCard.CardsForTest(game).Count == 0, "closing the window takes the description away");

        // The spell book and the hotbar say the same.
        game.SpellBook.Open();
        await Frames();
        int row = Enumerable.Range(0, game.SpellBook.FilteredCount).First(i => who.KnowsAbility(game.SpellBook.FilteredAbilities[i].Id));
        var ability = game.SpellBook.FilteredAbilities[row];
        string book = Text(game.SpellBook.EntryForTest(row));
        await capture("hover-book");
        bool every = who.AllAbilities;
        who.SetAllAbilities(true);
        foreach (var (typed, kind) in new[] { ("Charm", 22), ("Mes", 31) })
        {
            game.SpellBook.SetNameFilterForTest(typed);
            await Frames();
            var found = game.SpellBook.FilteredAbilities;
            Check(found.Count > 10 && found.All(a => a.Spell?.Has(kind) == true || a.Name.Contains(typed, StringComparison.OrdinalIgnoreCase)), $"\"{typed}\" in the book finds {found.Count} with that effect");
            await capture("book-search-" + typed.ToLowerInvariant());
        }
        game.SpellBook.SetNameFilterForTest("");
        who.SetAllAbilities(every);
        await Frames();
        game.SpellBook.Close();
        bar.Restore([new HotbarSave { Slots = [ability.Id, "item:" + wand.Id, "pet:" + PetWindow.Orders[0].Order, "", "", "", "", "", "", "", "", ""] }], []);
        await Frames();
        string slotText = Text(bar.SlotButtonForTest(0));
        Check(book != "" && book.Contains(AbilityCards.Does(who, ability)) && slotText == book && Over(bar.SlotButtonForTest(0))[0].FindChildren("*", "Label", true, false).OfType<Label>().Any(l => l.Text == KeyBindings.Name(GameAction.Slot1)), $"{ability.Name} reads the same on the hotbar and in the book: {slotText.Replace('\n', '|')}");
        await capture("hover-hotbar");
        Check(Text(bar.SlotButtonForTest(1)).Contains($"{wand.Click.Charges - 2} of {wand.Click.Charges}"), "an item on the hotbar tells its charges");
        Check(Text(bar.SlotButtonForTest(2)).Contains("Pet order"), "a pet order too");

        // A merchant's rows.
        Wear(EquipSlot.MainHand, sword);
        Hold(scythe);
        if (game.Content.Npcs.FirstOrDefault(n => n.IsAlive && n.Def.IsMerchant) is { } seller)
        {
            var home = game.SpotForTest;
            game.SpotForTest = new Vector3(seller.WorldX, seller.WorldY + .2f, seller.WorldZ + 2f);
            game.OpenShopForTest(seller);
            game.Vendor.ShowTab(true);
            await Frames();
            var line = game.Vendor.FindChildren("*", "PanelContainer", true, false).OfType<PanelContainer>().First(r => r.FindChildren("*", "Label", true, false).OfType<Label>().Any(l => l.Text == scythe.Name));
            Check(Over(line) is [_, var beside] && beside.TextForTest.Contains(sword.Name), "a merchant's row compares too");
            await capture("hover-shop");
            foreach (bool selling in new[] { false, true })
            {
                game.Vendor.ShowTab(selling);
                await Frames();
                var rows = game.Vendor.FindChildren("*", "PanelContainer", true, false).OfType<PanelContainer>().Where(r => r.FindChildren("*", "Button", true, false).Count > 0).ToList();
                var bare = rows.Where(r => { r.EmitSignal(Control.SignalName.MouseEntered); return HoverCard.BoundsForTest(r) == null; }).ToList();
                Check(rows.Count > 0 && bare.Count == 0 && rows.All(r => r.Size.Y <= 64), $"all {rows.Count} rows of the {(selling ? "Sell" : "Buy")} tab are one line high and describe what they are under the pointer");
                HoverCard.Hide(game.Vendor);
                if (!selling) await capture("shop-buy");
            }
            game.Vendor.Close();
            game.SpotForTest = home;
        }

        Move(Vector2.One);
        foreach (var slot in who.EquippedItemIds.Keys.ToList()) who.Unequip(slot);
        foreach (var (slot, (id, count, used)) in gear) who.Equip(id, slot, count, used);
        whole.CopyTo(root.Slots, 0);
        bar.Restore(bars, []);
        sheet.UpdateBag();
    }

    /// <summary>Every number on the character sheet tells what it is made of. Also on a server.</summary>
    internal static async Task Sheet(GameplaySession game, Action<bool, string> Check, Func<string, Task>? capture = null)
    {
        Sums(Check);
        var (sheet, who, view) = (game.Sheet, game.Character, game.GetViewport());
        bool open = sheet.IsOpen;
        sheet.Open();
        who.AddEffect(new ActiveEffect { Id = "hover_up", Name = "Strength of Stone", Source = "Test", DurationSeconds = 60, StatModifiers = new() { [StatId.Stamina] = 12 }, HastePct = 20, AcModifier = 9, ResistModifiers = new() { ["SV_FIRE"] = 10 } });
        who.AddEffect(new ActiveEffect { Id = "hover_down", Name = "Weakness", Source = "Test", DurationSeconds = 60, IsDebuff = true, StatModifiers = new() { [StatId.Stamina] = -30 }, SlowPct = 25, IsSnare = true });
        sheet.Refresh();
        for (int i = 0; i < 3; i++) await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
        IReadOnlyList<Card> Over(string key)
        {
            foreach (var to in new[] { Vector2.One, sheet.RowForTest(key).GetGlobalRect().GetCenter() }) view.PushInput(new InputEventMouseMotion { Position = to, GlobalPosition = to }, true);
            return HoverCard.CardsForTest(game);
        }
        var silent = sheet.RowKeysForTest.Where(k => Over(k).Count != 1 || sheet.RowForTest(k).TooltipText != "").ToList();
        Check(silent.Count == 0, $"every number on the sheet has a card and no plain tooltip{(silent.Count == 0 ? "" : ", but not " + string.Join(", ", silent))}");
        var line = who.GetAttributeLines().First(l => l.Key == "STA");
        var card = Over("STA")[0];
        Label Value(string text) => card.GetChildren().OfType<Label>().First(l => l.Text == text);
        Check(card.TextForTest.Contains(who.RaceName) && card.TextForTest.Contains("Strength of Stone") && card.FindChildren("*", "Label", true, false).OfType<Label>().Any(l => l.Text == line.Value)
            && Dresser.OwnInk(Value("+12")) == new Color(Folio.Green) && Dresser.OwnInk(Value("−30")) == new Color(Card.Bad), "stamina lists race, spells and total, green for more and red for less: " + card.TextForTest.Replace('\n', '|'));
        if (capture != null) await capture("hover-stamina");
        Over("RUN_SPEED");
        if (capture != null) await capture("hover-run-speed");
        Over("AC");
        if (capture != null) await capture("hover-armor");
        who.RemoveEffect("hover_up");
        who.RemoveEffect("hover_down");

        // A text with both, one color each.
        var mixed = new Card("", 0, "Test", "").Text("+5 to 10 strength, −3.5% run speed on foot. Heals 10-20.", Folio.Gold);
        sheet.AddChild(mixed);
        string colors = mixed.GetChildren().OfType<RichTextLabel>().Single().GetParsedText();
        Check(colors == "+5 to 10 strength, −3.5% run speed on foot. Heals 10-20.", "a text with colors keeps its words");
        Check(Card.GainsForTest(colors).SequenceEqual(["+5 to 10 strength", "−3.5% run speed on foot"]), "and colors only what has a sign: " + string.Join(" | ", Card.GainsForTest(colors)));
        mixed.Free();
        if (!open) sheet.Close();
    }

    /// <summary>The parts of every number add up to it, for every class, without anything left over that has no name.</summary>
    private static void Sums(Action<bool, string> Check)
    {
        var wrong = new List<string>();
        foreach (var race in ClassicCharacterData.Races.Values)
            foreach (ClassId cls in race.PlayableClasses)
            {
                var draft = CharacterCreationRules.CreateDefault();
                (draft.Race, draft.Class, draft.Deity) = (race.Id, cls, ClassicCharacterData.GetDeities(race.Id, cls)[0]);
                draft.SetBonus(StatId.Stamina, 8);
                draft.SetBonus(StatId.Strength, CharacterCreationRules.BonusAttributePoints - 8);
                foreach (int level in new[] { 1, 8, 30, 60 })
                {
                    var who = new CharacterState(draft);
                    who.SetLevel(level);
                    foreach (string id in ItemDatabase.GetGearSet(cls.ToString().ToUpperInvariant(), GearTier.Medium)) who.Equip(id);
                    who.AddEffect(new ActiveEffect { Id = "a", Name = "A", DurationSeconds = 60, HastePct = 30, RunSpeedPct = 40, AcModifier = 5, MaxHpModifier = 50, MaxManaModifier = 20, AttackModifier = 7, StatModifiers = new() { [StatId.Agility] = 10 } });
                    who.AddEffect(new ActiveEffect { Id = "b", Name = "B", DurationSeconds = 60, HastePct = 10, RunSpeedPct = 20, SlowPct = 15, ExtraHastePct = 5 });
                    who.AddEffect(new ActiveEffect { Id = "c", Name = "C", DurationSeconds = 60, HastePct = -20, IsDebuff = true });
                    who.SetCarriedWeight(level == 30 ? who.WeightLimit * 5 / 4 : who.WeightLimit / 2);
                    foreach (var line in who.GetAttributeLines())
                    {
                        double sum = line.Parts.Where(p => p.Counts).Sum(p => p.Amount);
                        if (Math.Abs(sum - line.Total) > .011 || line.Parts.Any(p => p.Source.StartsWith("The most") || p.Source.StartsWith("The least"))) wrong.Add($"{race.Name} {cls} {level} {line.Key}: {sum} of {line.Total}, {string.Join(", ", line.Parts.Select(p => $"{p.Source} {p.Amount}"))}");
                    }
                    if (who.GetAttributeLines().First(l => l.Key == "STA") is var sta && !sta.Parts.Any(p => p.Source == "Points spent at creation" && p.Amount == 8)) wrong.Add($"{race.Name} {cls}: the points spent on stamina are missing");
                }
            }
        Check(wrong.Count == 0, $"the parts of every number on the sheet add up to it{(wrong.Count == 0 ? "" : $", but not {wrong.Count}: " + string.Join(" | ", wrong.Take(6)))}");
    }

    /// <summary>Makes the descriptions of everything there is, or of a part of it. CAMP_CHECK_INVENTORY_ONLY=hoverall takes about two minutes for all.</summary>
    internal static async Task Every(GameplaySession game, Action<bool, string> Check, int step)
    {
        var who = game.Character;
        // Every description can be made, with nothing cut off and no word of the code in it.
        var all = ItemDatabase.All.Select(i => (i.Name, Cards: (Func<Card[]>)(() => ItemCards.For(who, i))))
            .Concat(AbilityDatabase.All.Select(a => (a.Name, Cards: (Func<Card[]>)(() => AbilityCards.For(who, a, "1"))))).ToList();
        var wrong = new List<string>();
        float tallest = 0;
        string tall = "";
        string[] inner = ["SingleEnemy", "SingleAlly", "PBAE", "SV_", "1HSlash", "ShadowKnight", "Shadowknight", "unknown"];
        for (int n = 0; n < all.Count; n += step)
        {
            if (n % 500 < step) await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
            foreach (var card in all[n].Cards())
            {
                game.Sheet.AddChild(card);
                Dresser.Show(card);
                if (card.Size.Y > tallest) (tallest, tall) = (card.Size.Y, all[n].Name);
                foreach (var label in card.GetChildren().OfType<Label>().Skip(1))
                {
                    float across = label.AutowrapMode == TextServer.AutowrapMode.Off ? label.GetThemeFont("font").GetStringSize(label.Text, fontSize: label.GetThemeFontSize("font_size")).X : 0;
                    if (inner.Any(label.Text.Contains) || across > label.Size.X + 1 || label.AutowrapMode != TextServer.AutowrapMode.Off && label.GetLineCount() * label.GetLineHeight() > label.Size.Y + 6 || label.Position.X + label.Size.X > card.Size.X) wrong.Add($"{all[n].Name}: {label.Text}");
                }
                foreach (var rich in card.GetChildren().OfType<RichTextLabel>())
                    if (rich.GetContentHeight() > rich.Size.Y + 6 || inner.Any(rich.GetParsedText().Contains)) wrong.Add($"{all[n].Name}: {rich.GetParsedText()}");
                card.Free();
            }
        }
        Check(wrong.Count == 0, $"{all.Count / step} descriptions of items, spells and abilities fit their cards{(wrong.Count == 0 ? "" : $", but not {wrong.Count}: " + string.Join(" | ", wrong.Take(12)))}. The tallest is {tall} with {tallest:0}");
    }

    /// <summary>What another player wears is compared with the player's own gear.</summary>
    internal static async Task Inspected(GameplaySession game, InspectWindow window, Action<bool, string> Check)
    {
        for (int i = 0; i < 3; i++) await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame);
        int compared = 0, shown = 0;
        foreach (var cell in window.CellsForTest.Where(c => c.Stack != null))
        {
            var at = cell.Button.GetGlobalRect().GetCenter();
            foreach (var to in new[] { Vector2.One, at }) game.GetViewport().PushInput(new InputEventMouseMotion { Position = to, GlobalPosition = to }, true);
            var cards = HoverCard.CardsForTest(game);
            if (cards.Count > 0 && cards[0].TextForTest.StartsWith(ItemDatabase.Get(cell.Stack!.Id)!.Name)) shown++;
            if (cards.Count > 1) compared++;
        }
        Check(shown > 0 && shown == window.WornForTest.Count() && compared > 0, $"all {shown} pieces that another player wears have a description, {compared} beside the player's own");
    }
}
