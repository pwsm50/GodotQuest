using System.Globalization;
using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Items;

namespace CampCheck.UI;

/// <summary>What the hover description says about items, and how one compares with worn gear.</summary>
internal static class ItemCards
{
    private const int BesideWide = 296;
    /// <summary>One number of an item. For a delay or a weight, less is better.</summary>
    private readonly record struct Number(string Name, double Value, Func<double, string> Write, bool LessIsBetter = false);
    private static readonly string[] Order = ["AC", "STR", "STA", "AGI", "DEX", "WIS", "INT", "CHA", "HP", "MANA", "END", "ATK", "SV_MAGIC", "SV_FIRE", "SV_COLD", "SV_DISEASE", "SV_POISON"];

    /// <summary>The item, and beside it one card for each worn piece that it would replace.</summary>
    /// <param name="stack">What lies there, for its number, charges and contents. Null for the kind of item alone.</param>
    /// <param name="compare">False for gear that the player is wearing.</param>
    /// <param name="notes">Lines of the window that shows it, such as a price.</param>
    internal static Card[] For(CharacterState who, ItemDef item, InventoryItem? stack = null, bool compare = true, string key = "", params string?[] notes)
    {
        var main = Describe(who, item, stack, key);
        if (item.IsMythical) main.AddChild(new MythicalBorder());
        main.Sight = new(who, item, stack, notes);
        foreach (string? note in notes) main.Text(note, Folio.Gold);
        return compare ? [main, .. Rivals(who, item).Select(r => Compare(who, item, r))] : [main];
    }

    /// <summary>The same cards for a window of the item, with room for its close button in the corner of the last.</summary>
    internal static Card[] InWindow(ItemSight sight, InventoryItem? stack, bool compare, int room)
    {
        var rivals = compare ? Rivals(sight.Who, sight.Item).ToList() : [];
        var main = Describe(sight.Who, sight.Item, stack, "", rivals.Count == 0 ? room : 0);
        foreach (string? note in sight.Notes) main.Text(note, Folio.Gold);
        return [main, .. rivals.Select((r, i) => Compare(sight.Who, sight.Item, r, i == rivals.Count - 1 ? room : 0))];
    }

    /// <summary>Whether the player wears something that would have to go for the item.</summary>
    internal static bool Replaces(CharacterState who, ItemDef item) => Rivals(who, item).Any();

    /// <summary>What using the item is called.</summary>
    internal static string Verb(ItemDef item)
        => item.IsScroll ? "Scribe" : item.IsReadable ? "Read" : item.Click != null || !item.IsEdible ? "Use" : item.IsFood ? "Eat" : "Drink";

    // ------------------------------------------------------------------------------------------------ the item

    /// <summary>Who first looted it, in this computer's time. Empty where nobody has.</summary>
    internal static string Looted(CharacterState who, ItemDef item)
        => item.IsMythical && who.FirstLooted?.Invoke(item.Id) is var (name, ms)
            ? $"First looted by {name} on {DateTimeOffset.FromUnixTimeMilliseconds(ms).LocalDateTime.ToString("MMMM d, yyyy 'at' h:mm tt", CultureInfo.InvariantCulture)}" : "";

    private static Card Describe(CharacterState who, ItemDef item, InventoryItem? stack, string key, int room = 0)
    {
        var (icon, tone) = CharacterSheetUI.ItemSymbol(item);
        string about = item.Kind == ItemKind.Other ? item.ItemType : $"{Places(item)}  ·  {Sort(item)}";
        if (item.BagSlots > 0) about += $"  ·  {item.BagSlots} slots";
        string flags = string.Join("  ·  ", new[] { item.IsMagic ? "Magic" : "", item.IsLore ? "Lore" : "", item.IsNoDrop ? "No Drop" : "", item.IsNoRent ? "No Rent" : "" }.Where(f => f != ""));
        if (flags != "") about = $"{about}  ·  {flags}" is var line && Card.FitsHeading(line) ? line : $"{about}\n{flags}";
        var card = new Card(icon, tone, item.Name, about, corner: key, room: room, mythical: item.IsMythical) { Link = ItemLinks.To(item) };

        bool gear = item.Kind != ItemKind.Other;
        var numbers = Numbers(item, v => v).Where(n => n.Value != 0 || n.Name == "AC" && item.Kind is ItemKind.Armor or ItemKind.Shield).ToList();
        // How a weapon strikes stands apart from what it adds.
        foreach (var block in numbers.GroupBy(n => IsBonus(n) && numbers[0].Name == "Damage"))
            card.Facts(block.Select(n => (n.Name, IsBonus(n) ? Signed(n) : n.Write(n.Value))).ToList());
        if (item.IsEdible && item.Stats.Count > 0) card.Text("While it is your next meal.", Card.Note);

        foreach (var (what, detail) in Effects(item)) card.Text(detail == "" ? what : $"{what}. {detail}", Folio.Green);
        if (item.IsScroll) Teaches(card, who, item);
        card.Text(Looted(who, item), MythicalBorder.Purple);
        // Everything that EverQuest's data says is on the card already.
        if (item.EqNumber == 0) card.Text(item.Description);

        var facts = new List<(string, string)>();
        if (item.IsUsable && !item.IsEdible && !item.IsScroll && item.ChargesLeft(stack?.Used ?? 0, stack?.Count ?? 1) is >= 0 and var left && item.Click is { Charges: > 0 } && item.StackLimit <= 1) facts.Add(("Charges", $"{left} of {item.ChargesLeft(0)}"));
        if (item.MealSeconds > 0) facts.Add(("Lasts", $"{item.MealSeconds / 60f:0} min"));
        if (item.EqNumber != 0) facts.Add(("Size", item.Size.ToString()));
        if (item.BagSlots > 0) facts.Add(("Holds", item.BagFits == ItemSize.Giant ? "Items of any size" : item.BagFits == ItemSize.Tiny ? "Tiny items" : $"Up to {item.BagFits.ToString().ToLowerInvariant()} items"));
        if (item.Lighter > 0) facts.Add(("Contents", $"{item.Lighter}% lighter"));
        card.Facts(facts);
        if (stack != null && stack.Slots.OfType<InventoryItem>().ToList() is { Count: > 0 } held)
            card.Text("Holds " + string.Join(", ", held.Select(s => (ItemDatabase.Get(s.Id)?.Name ?? s.Id) + (s.Count > 1 ? $" ×{s.Count}" : ""))));

        if (gear && item.AllowedClasses.Count > 0)
            card.Text(Few(item.AllowedClasses.Select(ClassName), Enum.GetValues<ClassId>().Select(c => ClassicCharacterData.GetClass(c).Name)), item.AllowsClass(who.Class.ToString()) ? Card.Note : Card.Bad);
        if (gear && item.Races is { } races)
            card.Text(races.Count == 0 ? "No race can wear it" : Few(races.Select(r => ClassicCharacterData.GetRace(r).Name), Enum.GetValues<RaceId>().Select(r => ClassicCharacterData.GetRace(r).Name)), races.Contains(who.Race) ? Card.Note : Card.Bad);
        if (gear && item.Deities != 0) card.Text($"Followers of {FactionTable.DeityNames(item.Deities)}", (item.Deities & FactionTable.DeityBit(who.Deity)) != 0 ? Card.Note : Card.Bad);
        if (item.LevelRequirement > 1) card.Text($"Requires level {item.LevelRequirement}", who.Level < item.LevelRequirement && item.EqNumber != 0 ? Card.Bad : Card.Note);
        if (item.RecommendedLevel > 1) card.Text($"Full strength from level {item.RecommendedLevel}" + (who.Level < item.RecommendedLevel ? $", {100 * who.Level / item.RecommendedLevel}% for you now" : ""), who.Level < item.RecommendedLevel ? Card.Bad : Card.Note);

        int weight = stack != null ? Load.Of(stack) : item.Weight;
        card.Line().Foot($"Weight {CharacterSheetUI.Pounds(weight)}", Coins.Of(item.ValueCopper));
        return card;
    }

    private static void Teaches(Card card, CharacterState who, ItemDef item)
    {
        card.Text(Scrolls.Readers(item), Scrolls.LessonFor(who, item) is { } own && who.Level >= own.Level ? Card.Note : Card.Bad);
        if ((Scrolls.LessonFor(who, item) ?? Scrolls.Taught(item).FirstOrDefault()) is { } spell) AbilityCards.Fill(card, who, spell);
    }

    private static bool IsTwoHanded(ItemDef item) => item.IsTwoHanded && item.Fits(EquipSlot.MainHand);

    private static string Places(ItemDef item) => IsTwoHanded(item) ? "Two-Handed" : string.Join(" / ", item.Slots.Select(ItemDatabase.SlotDisplayName).Distinct());

    private static string Sort(ItemDef item) => item.IsWeapon && item.WeaponSkill != "" ? item.WeaponSkill.Replace("1HSlash", "1H Slash") : item.ItemType;

    private static string ClassName(string name) => Enum.TryParse<ClassId>(name.Replace(" ", ""), true, out var id) ? ClassicCharacterData.GetClass(id).Name : name;

    /// <summary>"Bard, Rogue", or "All but Monk" when that is shorter.</summary>
    private static string Few(IEnumerable<string> names, IEnumerable<string> all)
    {
        var some = names.Distinct().ToList();
        var others = all.Except(some).ToList();
        return others.Count == 0 ? "Everyone" : others.Count < some.Count ? "All but " + string.Join(", ", others) : string.Join(", ", some);
    }

    // ------------------------------------------------------------------------------------------------ its numbers and effects

    private static string Whole(double v) => v.ToString("0", CultureInfo.InvariantCulture);
    private static string Percent(double v) => Whole(v) + "%";
    private static bool IsBonus(Number n) => n.Name is not ("Damage" or "Delay" or "Ratio" or "Range" or "AC") && !n.Name.EndsWith(" songs", StringComparison.Ordinal);
    private static string Signed(Number n) => (n.Value > 0 ? "+" : "−") + n.Write(Math.Abs(n.Value));

    /// <param name="scaled">What is left of a number for the player's level.</param>
    private static IEnumerable<Number> Numbers(ItemDef item, Func<int, int> scaled)
    {
        int damage = item.IsWeapon || item.IsArrow ? scaled(item.WeaponDamage) : 0;
        if (damage > 0) yield return new("Damage", damage, Whole);
        if (damage > 0 && item.WeaponDelay > 0)
        {
            yield return new("Delay", item.WeaponDelay, Whole, true);
            yield return new("Ratio", Math.Round((double)item.WeaponDelay / damage, 2), v => "1 : " + v.ToString("0.##", CultureInfo.InvariantCulture), true);
        }
        if (damage > 0 && item.Range > 0) yield return new("Range", item.Range, Whole);
        foreach (string code in Order.Concat(item.Stats.Keys.Where(k => !Order.Contains(k, StringComparer.OrdinalIgnoreCase))))
            yield return new(Label(code), scaled(item.Stat(code)), Whole);
        yield return new("Haste", item.HastePct, Percent);
        yield return new("Run speed", item.RunSpeedPct, Percent);
        yield return new(item.Tune.Kind switch { 23 => "Wind songs", 24 => "String songs", 25 => "Brass songs", 26 => "Drum songs", 50 => "Sung songs", _ => "All songs" },
            item.Tune.Tenths / 10.0, v => "×" + v.ToString("0.#", CultureInfo.InvariantCulture));
    }

    private static string Label(string code) => code.ToUpperInvariant() switch
    {
        "MANA" => "Mana", "END" => "Endurance", "ATK" => "Attack",
        "SV_MAGIC" => "Magic", "SV_FIRE" => "Fire", "SV_COLD" => "Cold", "SV_DISEASE" => "Disease", "SV_POISON" => "Poison",
        var other => other,
    } is var name && code.StartsWith("SV_", StringComparison.OrdinalIgnoreCase) ? "SV " + name : name;

    /// <summary>What the item does besides its numbers, with the explanation of the spell behind it.</summary>
    private static IEnumerable<(string What, string Detail)> Effects(ItemDef item)
    {
        static string Name(int spell) => ItemSpells.Get(spell)?.Name ?? "unknown";
        static string About(int spell, int level) => ItemSpells.Get(spell) is { } known ? ClassSpells.Describe(known, Math.Max(1, level), Math.Max(1, level)) : "";
        if (item.Special is var (when, does)) { yield return ($"{when}: {does}", ""); yield break; }
        if (item.Proc is { } proc) yield return ($"{(item.IsPoison ? "Poison" : "Combat effect")}: {Name(proc.SpellId)}{(proc.Level > 1 && !item.IsPoison ? $" from level {proc.Level}" : "")}", About(proc.SpellId, proc.Level));
        if (item.Click is { } click)
        {
            string how = click.Rule switch { ItemClickRule.Worn => "worn, ", ItemClickRule.ByClass => "own classes, ", _ => "" };
            yield return ($"Effect: {Name(click.SpellId)} ({how}{(click.CastSeconds <= 0 ? "instant" : FormattableString.Invariant($"{click.CastSeconds:0.#} s"))})", About(click.SpellId, click.Level));
        }
        if (item.Worn is { } worn) yield return ($"Worn effect: {Name(worn.SpellId)}", About(worn.SpellId, worn.Level));
        if (item.FocusSpell != 0) yield return ($"Focus effect: {Name(item.FocusSpell)}", About(item.FocusSpell, 1));
        if (PetFocus.About(item.EqNumber) is { } pets) yield return pets;
        if (item.Element.Amount > 0) yield return ($"{item.Element.Type} damage {item.Element.Amount}", "");
        if (item.Bane.Amount > 0) yield return ($"Damage {item.Bane.Amount} against {DroppedItems.BaneTarget(item.Bane.Race, item.Bane.Body)}", "");
    }

    // ------------------------------------------------------------------------------------------------ the comparison

    /// <summary>What the player would take off for the item: one piece for each place it fits, or both hands for a two-handed weapon.</summary>
    private static IEnumerable<ItemDef[]> Rivals(CharacterState who, ItemDef item)
    {
        ItemDef? main = who.GetEquippedItem(EquipSlot.MainHand), off = who.GetEquippedItem(EquipSlot.OffHand);
        if (IsTwoHanded(item))
        {
            ItemDef[] both = [.. new[] { main, off }.OfType<ItemDef>()];
            if (both.Length > 0) yield return both;
            yield break;
        }
        foreach (EquipSlot slot in item.Slots)
        {
            if (slot == EquipSlot.OffHand && item.IsWeapon && !SkillDatabase.IsUsable(who, SkillDatabase.DualWield)) continue;
            if (who.GetEquippedItem(slot) is { } worn) yield return [worn];
            else if (slot == EquipSlot.OffHand && main != null && IsTwoHanded(main) && !item.Fits(EquipSlot.MainHand)) yield return [main];
        }
    }

    private static Card Compare(CharacterState who, ItemDef item, ItemDef[] worn, int room = 0)
    {
        var (icon, tone) = CharacterSheetUI.ItemSymbol(worn[0]);
        var card = new Card(icon, tone, string.Join(" + ", worn.Select(w => w.Name)), "You wear this. If you swap:", BesideWide, room: room);
        var next = Numbers(item, v => who.Scaled(item, v)).ToDictionary(n => n.Name);
        var old = new Dictionary<string, Number>();
        foreach (ItemDef piece in worn)
            foreach (Number n in Numbers(piece, v => who.Scaled(piece, v)))
            {
                // The weapon in the off hand strikes on its own, so its numbers do not add up with those of the other.
                if (piece != worn[0] && piece.IsWeapon && n.Name is "Damage" or "Delay" or "Ratio" or "Range" && piece != worn[0]) continue;
                old[n.Name] = old.TryGetValue(n.Name, out Number before) ? n with { Value = n.Name == "Haste" ? Math.Max(before.Value, n.Value) : before.Value + n.Value } : n;
            }
        int changes = 0;
        foreach (string name in next.Keys.Union(old.Keys))
        {
            bool has = next.TryGetValue(name, out Number now), had = old.TryGetValue(name, out Number was);
            Number any = has ? now : was;
            // Something that does not strike has no delay to compare with.
            if (any.LessIsBetter && !(has && had)) continue;
            Show(any, was.Value, now.Value);
        }
        foreach (ItemDef other in worn.Skip(1).Where(w => w.IsWeapon)) { card.Change(false, false, $"Off hand strikes: {other.WeaponDamage} damage, {other.WeaponDelay} delay"); changes++; }
        Show(new("Weight", 0, v => CharacterSheetUI.Pounds((int)v), true), worn.Sum(w => w.Weight), item.Weight);

        var gains = Extras(item).ToList();
        var losses = worn.SelectMany(Extras).ToList();
        foreach (string gain in gains.Except(losses)) { card.Change(true, true, gain); changes++; }
        foreach (string loss in losses.Except(gains)) { card.Change(false, false, loss); changes++; }
        if (changes == 0) card.Text("No difference", Card.Note);
        return card;

        void Show(Number n, double from, double to)
        {
            double by = Math.Round(to - from, 2);
            if (by == 0) return;
            string size = n.Name == "Ratio" ? Math.Abs(by).ToString("0.##", CultureInfo.InvariantCulture) : n.Write(Math.Abs(by));
            card.Change(by > 0, by > 0 != n.LessIsBetter, $"{size} {n.Name}", n.Name == "Ratio" ? "" : $"{n.Write(from)} → {n.Write(to)}");
            changes++;
        }
    }

    private static IEnumerable<string> Extras(ItemDef item)
    {
        foreach (var (what, _) in Effects(item)) yield return what;
        // Some creatures can only be hurt by magic.
        if (item.IsMagic && item.IsWeapon) yield return "Magic weapon";
    }
}
