using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.UI;
using CampCheck.World;
using Godot;
using Book = CampCheck.Game.Content.Bestiary;

namespace CampCheck.Diagnostics;

/// <summary>
/// The bestiary: whether its numbers match what the game does, whether every creature can be opened, and its search, filters and map.
/// CAMP_CHECK_BESTIARY_ONLY=1 runs in Greater Faydark, a zone code runs it there. CAMP_CHECK_ONLINE_ONLY=bestiary runs the window on a server.
/// </summary>
internal static class BestiaryChecks
{
    /// <summary>The numbers and the pages of every creature, without a window.</summary>
    internal static void Data(Action<bool, string> check)
    {
        var clock = System.Diagnostics.Stopwatch.StartNew();
        Book.Read();
        var all = MobCatalog.Catalog.Mobs;
        GD.Print($"BESTIARY {all.Count} creatures, read in {clock.ElapsedMilliseconds} ms");
        clock.Restart();
        var bad = new System.Collections.Concurrent.ConcurrentBag<string>();
        int placed = 0, dropping = 0, held = 0, scripted = 0, exact = 0;
        Parallel.ForEach(all, mob =>
        {
            try
            {
                var page = Book.Open(mob);
                if (page.Places > 0) Interlocked.Increment(ref placed);
                if (page.Sets.Count == 0) Interlocked.Increment(ref held);
                if (page.Sets.Any(s => s.Scripted)) Interlocked.Increment(ref scripted);
                if (page.Sets.Any(s => s.Scripted && s.Spots.Count > 0)) Interlocked.Increment(ref exact);
                if (page.Sets.Count == 0 && page.Unplaced == "") bad.Add(mob.Key + ": no reason why it has no place");
                if (page.Sets.Any(s => s.Spots.Count == 0 && s.Rules.Count == 0)) bad.Add(mob.Key + ": no place and no reason");
                if (page.Drops.Count > 0) Interlocked.Increment(ref dropping);
                if (page.Drops.Any(d => d.Chance is not (> 0 and <= 100.0001) || d.Count < 1)) bad.Add(mob.Key + ": odd chance");
                foreach (var set in page.Sets)
                {
                    if (set.Self == null) bad.Add(mob.Key + ": not among its own occupants");
                    if (set.Event == null && set.Occupants.All(o => o.Hours == "" && o.Opens == 0) && set.Occupants.Sum(o => o.High) is var sum && Math.Abs(sum - 100) > .01) bad.Add($"{mob.Key}: chances add up to {sum:0.##}");
                    if (set.Event == null && !set.Scripted && !(set.Soonest > 0 && set.Latest >= set.Soonest)) bad.Add($"{mob.Key}: respawn {set.Soonest} to {set.Latest}");
                }
            }
            catch (Exception ex) { bad.Add($"{mob.Key}: {ex.GetType().Name} {ex.Message}"); }
        });
        GD.Print($"BESTIARY opened all in {clock.ElapsedMilliseconds} ms: {placed} with places, {dropping} with loot, {scripted} that scripts bring, {exact} of them to exact places, {held} that nothing brings");
        check(bad.IsEmpty, "every creature has a page, " + (bad.IsEmpty ? "and its chances add up" : $"{bad.Count} problems: {string.Join("; ", bad.Order().Take(12))}"));

        var twins = all.GroupBy(m => (m.Zone, m.Type?.Id ?? m.ChoiceType)).Where(g => g.Key.Item2 > 0 && g.Select(m => m.Name.Replace('\'', '`')).Distinct().Count() < g.Count()).Select(g => g.First().Key).ToList();
        check(twins.Count == 0, "nobody is listed twice" + (twins.Count == 0 ? "" : ": " + string.Join(", ", twins.Take(12))));

        // Every placed creature of every zone stands in the book, at the same place.
        var missing = new List<string>();
        foreach (string zone in ZonePopulation.Codes)
        {
            if (MobCatalog.Catalog.Zone(zone) is not var (_, npcs)) continue;
            var known = all.Where(m => m.Zone == zone).SelectMany(m => Book.Open(m).Sets).SelectMany(s => s.Spots).Select(s => s.Def).ToHashSet();
            missing.AddRange(npcs.Where(n => n.HasEqCoords && !known.Contains(n) && (n.Point is not { } p || p.Event == null && p.Group.Entries.Any(e => e.Type != 0 && !(MobCatalog.Catalog.Zone(zone)!.Value.Data.Types[e.Type].Unseen)))).Select(n => $"{zone}/{n.Name}"));
        }
        check(missing.Count == 0, "every spawn place belongs to a page" + (missing.Count == 0 ? "" : $", but {missing.Count} do not: {string.Join(", ", missing.Take(10))}"));

        // The chances of the page against the dice of the game.
        const int kills = 20_000;
        var dice = new Random(7);
        var tried = all.Where(m => m.Kind == NpcKind.Mob && Book.Open(m).Drops.Count > 0).OrderBy(_ => dice.Next()).Take(60).ToList();
        var off = new System.Collections.Concurrent.ConcurrentBag<string>();
        Parallel.ForEach(tried, mob =>
        {
            var page = Book.Open(mob);
            var random = new Random(mob.Key.Length + page.Drops.Count);
            var seen = new Dictionary<string, int>();
            for (int i = 0; i < kills; i++)
            {
                var def = i % (page.High.Level - page.Low.Level + 1) is var up && up == 0 ? page.Low : Book.DefOf(mob, page.Low.Level + up);
                foreach (string item in LootTables.Roll(mob.Zone, def, random).Drops.Select(d => d.Id).Distinct()) seen[item] = seen.GetValueOrDefault(item) + 1;
            }
            foreach (var d in page.Drops)
            {
                string id = DroppedItems.IdOf(d.Item);
                double p = Math.Min(1, d.Chance / 100), real = seen.GetValueOrDefault(id) / (double)kills, slack = 5.5 * Math.Sqrt(Math.Max(p * (1 - p), 1e-5) / kills) + 2.0 / kills;
                if (Math.Abs(real - p) > slack) off.Add($"{mob.Key} item {d.Item}: {p:p2} in the book, {real:p2} in the game");
            }
            foreach (string item in seen.Keys.Except(page.Drops.Select(d => DroppedItems.IdOf(d.Item)))) off.Add($"{mob.Key} drops {item}, which the book does not know");
        });
        check(off.IsEmpty, $"the drop chances of {tried.Count} creatures match {kills:n0} kills each" + (off.IsEmpty ? "" : $", but {off.Count} do not: {string.Join("; ", off.Take(8))}"));
    }

    /// <summary>The window as a player uses it.</summary>
    internal static async Task Window(GameplaySession game, WorldSession world, Action<bool, string> check, Func<string, Task> capture)
    {
        var book = game.Creatures;
        async Task Frames(int count = 3) { for (int i = 0; i < count; i++) await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame); }
        async Task Until(Func<bool> done, string what, double seconds = 40)
        {
            ulong end = Time.GetTicksMsec() + (ulong)(seconds * 1000);
            while (!done()) { if (Time.GetTicksMsec() > end) throw new TimeoutException("Waited in vain for " + what); await Frames(1); }
            await Frames();
        }
        async Task Click(Control c, Vector2? spot = null)
        {
            var at = c.GetGlobalTransformWithCanvas() * (spot ?? c.Size / 2);
            game.GetViewport().PushInput(new InputEventMouseMotion { Position = at, GlobalPosition = at }, true);
            foreach (bool down in new[] { true, false })
                game.GetViewport().PushInput(new InputEventMouseButton { Position = at, GlobalPosition = at, ButtonIndex = MouseButton.Left, Pressed = down }, true);
            await Frames();
        }
        async Task Press(Key key, char letter = '\0')
        {
            foreach (bool down in new[] { true, false })
                game.GetViewport().PushInput(new InputEventKey { Keycode = key, PhysicalKeycode = key, Unicode = down ? letter : 0, Pressed = down }, true);
            await Frames();
        }
        async Task Search(string text)
        {
            book.SearchForTest.Clear();
            await Click(book.SearchForTest);
            foreach (char c in text) await Press(Key.None, c);
        }
        var list = book.ListForTest;
        CatalogMob One(string name, string zone) => MobCatalog.Catalog.Mobs.First(m => m.Zone == zone && m.Name == name);
        string here = world.ZoneCode;

        await Press(Key.Y);
        check(book.Visible, "Y opens the window");
        await Until(() => !book.IsBusy && list.Rows.Count > 0, "the book");
        check(list.Rows.All(m => CampCheck.Shared.JoinedZones.Holds(here, m.Zone)) && list.Rows.Count == MobCatalog.Catalog.Mobs.Count(m => CampCheck.Shared.JoinedZones.Holds(here, m.Zone)), $"it starts with all {list.Rows.Count} creatures of this zone");
        check(book.ZonesForTest.ToHashSet().SetEquals(MobCatalog.Catalog.Mobs.Select(m => m.Zone).Append("").Append(CampCheck.Shared.JoinedZones.Find(here) != null ? here : "")), "every zone can be chosen, closed ones too");
        await Click(list, new Vector2(60, CreatureList.RowHigh * 2.5f));
        check(book.OpenForTest?.Mob == list.Rows[2], $"a click opens a creature ({book.OpenForTest?.Mob.Name} for {list.Rows[2].Name})");
        await Until(() => !book.IsBusy, "the model");
        check(book.ViewForTest.Shown != null || book.ViewForTest.Failure != "", $"the model stands there, or the window says why not ({book.ViewForTest.Failure})");
        await capture("bestiary-1-zone");

        // ----- search and filters
        await Search("orc pawn");
        check(list.Rows.Count > 0 && list.Rows.All(m => m.Name.Contains("orc pawn", StringComparison.OrdinalIgnoreCase) && CampCheck.Shared.JoinedZones.Holds(here, m.Zone)), "the search narrows the zone");
        book.FilterForTest(zone: "");
        await Search("nagafen");
        check(list.Rows.Any(m => m.Zone == "soldungb"), "all zones together find Lord Nagafen");
        await Search("");
        book.FilterForTest(zone: "", sort: Book.Sort.Raid);
        check(list.Rows.Count > 20 && list.Rows.All(m => Book.Of(m).IsRaid), $"raid bosses alone: {list.Rows.Count}");
        foreach (var sort in Enum.GetValues<Book.Sort>())
        {
            book.FilterForTest(zone: "", sort: sort);
            check(list.Rows.Count > 0 && list.Rows.All(m => Book.Fits(m, sort)), $"{sort}: {list.Rows.Count}");
        }
        book.FilterForTest(zone: "", sort: Book.Sort.Everything, from: 20, to: 25, cls: ClassId.Necromancer);
        check(list.Rows.Count > 0 && list.Rows.All(m => m.MaxLevel >= 20 && m.Level <= 25 && Book.Of(m).Class == ClassId.Necromancer), $"class and levels together: {list.Rows.Count}");
        book.FilterForTest(from: 1, to: 99, era: 1);
        check(list.Rows.Count > 0 && list.Rows.All(m => ZoneExits.Era(m.Zone) == 1), $"one expansion alone: {list.Rows.Count}");
        book.FilterForTest(era: -1);
        book.Find("");
        await Click(book.LootForTest);
        await Search("short sword of the ykesha");
        check(list.Rows.Any(m => m.Zone == "gukbottom") && list.Rows.All(m => Book.Of(m).Loot.Contains("Ykesha")), "an item leads to those who drop it");
        await Click(book.NamesForTest);
        check(list.Rows.Count == 0, "and as a name nobody is called so");

        // ----- pages
        book.Find("ghoul arch magi");
        await Until(() => !book.IsBusy, "the model");
        var magus = book.OpenForTest!;
        check(magus.Mob.Name.Contains("arch magi", StringComparison.OrdinalIgnoreCase) && magus.Sets.Any(s => s.Placeholders.Any(o => o.Mob != null)), "a rare one shows who takes its place");
        await capture("bestiary-2-placeholders");
        await Click(Row(book, "occupant"));
        check(book.OpenForTest!.Mob != magus.Mob && book.BackForTest.Visible, "a click on a placeholder leads to it");
        await Click(book.BackForTest);
        check(book.OpenForTest!.Mob == magus.Mob, "Back leads back");
        foreach (var page in new[] { BestiaryWindow.Page.Loot, BestiaryWindow.Page.Abilities, BestiaryWindow.Page.People })
        {
            await Click(book.TabForTest(page));
            check(book.TextForTest.Length > 60, $"{page} has text");
            if (page == BestiaryWindow.Page.Loot) check(book.ItemRowsForTest.Count() == Math.Min(200, magus.Drops.Count(d => DroppedItems.FindId(d.Item) != null)), "all its loot is listed");
            await capture("bestiary-3-" + page.ToString().ToLowerInvariant());
        }
        book.Find("Lord Nagafen");
        await Click(book.TabForTest(BestiaryWindow.Page.Abilities));
        check(book.TextForTest.Contains("Summons whoever fights it"), $"Lord Nagafen summons ({book.TextForTest.Replace('\n', '|')})");
        await capture("bestiary-4-raid");
        var merchant = MobCatalog.Catalog.Mobs.First(m => CampCheck.Shared.JoinedZones.Holds(here, m.Zone) && Book.Of(m).IsMerchant && Book.Open(m).Sells.Count > 3);
        book.Open(merchant);
        await Frames();
        await Click(book.TabForTest(BestiaryWindow.Page.Goods));
        check(book.ItemRowsForTest.Any(), "a merchant shows the goods");
        await capture("bestiary-5-goods");
        book.Open(magus.Mob);
        check(!book.TabForTest(BestiaryWindow.Page.Goods).Visible && book.TabForTest(BestiaryWindow.Page.Spawns).Visible, "others have no goods");
        await Click(book.TabForTest(BestiaryWindow.Page.Spawns));

        // ----- the map of the zone where the player is, against the creatures that stand there
        string from = CampCheck.Shared.JoinedZones.Find(here)?.Parts[^1].Code ?? here;
        var home = MobCatalog.Catalog.Mobs.Where(m => m.Zone == from).Select(Book.Open).Where(p => p.Places is > 4 and < 60 && p.Sets[0].Spots.Count > 1 && p.Sets.Any(s => s.Placeholders.Any())).MaxBy(p => p.Places)
            ?? MobCatalog.Catalog.Mobs.Where(m => m.Zone == from).Select(Book.Open).MaxBy(p => p.Places)!;
        book.Open(home.Mob);
        await Until(() => !book.IsBusy && book.MapForTest.Spots.Count == home.Places, "the map");
        check(book.MapForTest.HasTerrain, "the map shows the terrain of this zone");
        check(book.GridsForTest.Sum(g => g.Count) == home.Places, $"all {home.Places} places of {home.Mob.Name} are listed");
        await capture("bestiary-6-map");
        var grid = book.GridsForTest[0];
        await Click(grid, grid.SpotOf(1));
        check(book.MapForTest.Chosen == 1 && book.GuideForTest.Visible, "a click on a place shows it on the map");
        check(book.MapForTest.Trails.Count <= 1, "and only its own way");
        await capture("bestiary-7-place");
        await Click(book.GuideForTest);
        check(game.Waypoint is { Place: { } goal } && new Vector2(goal.At.X, goal.At.Z).DistanceTo(Own(game, home.Sets[0].Spots[1].Def)) < 1.5f, $"the waypoint leads to that place ({game.Waypoint.Place?.At}, {Own(game, home.Sets[0].Spots[1].Def)}, {home.Mob.Name})");
        game.SetWaypoint(null);

        // ----- a zone without its map
        book.Find("Lord Nagafen");
        await Until(() => !book.IsBusy && book.MapForTest.Spots.Count > 0, "the plain map");
        check(!book.MapForTest.HasTerrain && !book.GuideForTest.Visible && book.MapForTest.OthersForTest > 100, "a zone that is not converted shows its places on a plain sheet");
        await capture("bestiary-8-plain");

        // ----- those that only a script brings
        var brought = MobCatalog.Catalog.Mobs.Where(m => m.Zone == "cazicthule").Select(Book.Open).First(p => p.Sets.All(s => s.Scripted) && p.Places > 0);
        book.Open(brought.Mob);
        await Until(() => !book.IsBusy && book.MapForTest.Spots.Count == brought.Places, "the places of a script");
        check(book.TextForTest.Contains(brought.Sets[0].Rules[^1]) && book.TextForTest.Contains("not always taken", StringComparison.OrdinalIgnoreCase), $"{brought.Mob.Name} says what brings it: {string.Join(" ", brought.Sets[0].Rules)}");
        await capture("bestiary-9-script");
        // Nothing else stands in the Plane of Time, so only these places say how large the plain sheet must be.
        var lone = MobCatalog.Catalog.Mobs.Where(m => m.Name == "an undead guardian").Select(Book.Open).First(p => p.Places == 3);
        book.Open(lone.Mob);
        await Until(() => !book.IsBusy && book.MapForTest.Spots.Count == lone.Places, "the places in the Plane of Time");
        check(book.MapForTest.ShowsAllSpots, "the map shows a script's places in a zone where nothing else stands");
        await capture("bestiary-10-alone");
        var dread = MobCatalog.Catalog.ByKey("fearplane/72000")!;
        book.Open(dread);
        await Frames();
        check(book.TextForTest.Contains("later version of this zone"), "and one without any place says why");
        var smith = MobCatalog.Catalog.Mobs.Single(m => m.Zone == "neriakb" && m.Name.StartsWith("Syrn L"));
        check(Book.Open(smith).Places == 1 && Book.Of(smith).IsMerchant, "Syrn L`Crit stands in the list once, as a merchant with a place");

        await Scrolling(game, check);

        // ----- the chat, the target and Escape
        book.Close();
        var standing = game.Content.Npcs.First(n => n.IsAlive && n.Def.Name != home.Mob.Name && BestiaryWindow.Lookup(n.Def, here) != null);
        game.SelectTarget(standing);
        game.ChatInput("/bestiary");
        await Frames();
        check(book.Visible && book.OpenForTest!.Mob.Name == standing.Def.Name && CampCheck.Shared.JoinedZones.Holds(here, book.OpenForTest.Mob.Zone), $"/bestiary opens at the target, {standing.Def.Name}");
        game.ChatInput("/bestiary fippy darkpaw");
        await Frames();
        check(book.OpenForTest!.Mob.Name.Contains("Fippy", StringComparison.OrdinalIgnoreCase), "/bestiary with a name searches");
        var unknown = game.Content.Npcs.Where(n => !n.IsPlayer && BestiaryWindow.Lookup(n.Def, here) == null).Select(n => n.Def.Name).Distinct().ToList();
        check(unknown.Count == 0, "the book knows everybody who stands in the zone" + (unknown.Count == 0 ? "" : ", but not " + string.Join(", ", unknown.Take(6))));
        await Press(Key.Escape);
        check(!book.Visible, "Escape closes it");
    }

    /// <summary>Everything that is longer than its place scrolls, with the wheel over any part of it and with its bar.</summary>
    internal static async Task Scrolling(GameplaySession game, Action<bool, string> check)
    {
        var book = game.Creatures;
        var view = game.GetViewport();
        async Task Frames(int count = 3) { for (int i = 0; i < count; i++) await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame); }
        async Task Mouse(Vector2 at, MouseButton button = MouseButton.None, bool? down = null)
        {
            view.PushInput(down is { } pressed
                ? new InputEventMouseButton { Position = at, GlobalPosition = at, ButtonIndex = button, Pressed = pressed, Factor = 1 }
                : new InputEventMouseMotion { Position = at, GlobalPosition = at, ButtonMask = button == MouseButton.Left ? MouseButtonMask.Left : 0 }, true);
            await Frames(1);
        }
        async Task<bool> Scrolls(ScrollContainer area, string what)
        {
            var bar = area.GetVScrollBar();
            if (bar.MaxValue <= bar.Page + 1) { check(false, $"{what} is too short to try ({bar.MaxValue} in {bar.Page})"); return false; }
            var bad = new List<string>();
            var room = area.GetGlobalTransformWithCanvas();
            foreach (float across in new[] { .02f, .2f, .5f, .75f, .93f })
                foreach (float down in new[] { .1f, .4f, .8f })
                {
                    area.ScrollVertical = 0;
                    await Frames(1);
                    var at = room * (area.Size * new Vector2(across, down));
                    await Mouse(at);
                    // A description comes up in the meantime.
                    await Frames(2);
                    foreach (bool pressed in new[] { true, false }) await Mouse(at, MouseButton.WheelDown, pressed);
                    await Frames(1);
                    if (area.ScrollVertical <= 0) bad.Add($"wheel at {across}, {down} over {view.GuiGetHoveredControl()?.GetType().Name} {view.GuiGetHoveredControl()?.GetPath()}");
                }
            area.ScrollVertical = 0;
            await Frames(1);
            var grip = bar.GetGlobalTransformWithCanvas();
            Vector2 from = grip * new Vector2(bar.Size.X / 2, 8), to = grip * new Vector2(bar.Size.X / 2, bar.Size.Y * .8f);
            await Mouse(from);
            await Mouse(from, MouseButton.Left, true);
            await Mouse(to, MouseButton.Left);
            await Mouse(to, MouseButton.Left, false);
            if (area.ScrollVertical <= 0) bad.Add($"bar, over {view.GuiGetHoveredControl()?.GetType().Name}");
            area.ScrollVertical = 0;
            check(bad.Count == 0, $"{what} scrolls" + (bad.Count == 0 ? "" : $", but not with {bad.Count}: {string.Join("; ", bad.Take(4))}"));
            return bad.Count == 0;
        }
        var all = MobCatalog.Catalog.Mobs.Select(Book.Open).ToList();
        async Task On(BestiaryPage page, BestiaryWindow.Page tab)
        {
            book.Open(page.Mob);
            book.Turn(tab);
            while (book.IsBusy) await Frames(1);
            await Frames();
        }
        async Task Tab(BestiaryWindow.Page tab)
        {
            var button = book.TabForTest(tab);
            var at = button.GetGlobalTransformWithCanvas() * (button.Size / 2);
            await Mouse(at);
            foreach (bool down in new[] { true, false }) await Mouse(at, MouseButton.Left, down);
            await Frames();
        }
        // The area has to know how high its page is, after every way between two tabs.
        string Wrong()
        {
            var bar = book.BodyForTest.GetVScrollBar();
            float high = book.BodyForTest.GetChild<Control>(0).GetCombinedMinimumSize().Y;
            return Math.Abs(bar.MaxValue - Math.Max(high, book.BodyForTest.Size.Y)) > 2 && Math.Abs(bar.MaxValue - high) > 2 ? $"{bar.MaxValue} instead of {high}" : "";
        }
        BestiaryWindow.Page[] tabs = [BestiaryWindow.Page.Spawns, BestiaryWindow.Page.Loot, BestiaryWindow.Page.Abilities, BestiaryWindow.Page.People, BestiaryWindow.Page.Goods];
        var tried = new[] { all.First(p => p.Drops.Count is > 30 and < 100 && p.Sells.Count == 0), all.MaxBy(p => p.Drops.Count)!, all.MaxBy(p => p.Sells.Count)!, all.MaxBy(p => p.Places)!, all.First(p => p.Places == 0) };
        var lost = new List<string>();
        foreach (var page in tried)
        {
            var has = tabs.Where(t => t != BestiaryWindow.Page.Goods || page.Sells.Count > 0).ToArray();
            await On(page, BestiaryWindow.Page.Spawns);
            foreach (var from in has)
                foreach (var to in has)
                {
                    await Tab(from);
                    if (Wrong() is { Length: > 0 } first) lost.Add($"{page.Mob.Name} to {from}: {first}");
                    await Tab(to);
                    if (Wrong() is { Length: > 0 } then) lost.Add($"{page.Mob.Name} {from} to {to}: {then}");
                }
        }
        check(lost.Count == 0, "every way between two tabs leaves a page that scrolls" + (lost.Count == 0 ? "" : $", but not {lost.Count}: {string.Join("; ", lost.Take(8))}"));
        // The ways to open the window, which start on the tab that was open last.
        foreach (string way in new[] { "key", "target", "name" })
        {
            await On(tried[0], BestiaryWindow.Page.Loot);
            book.Close();
            if (way == "key") book.Toggle();
            else if (way == "name") game.ChatInput("/bestiary " + tried[0].Mob.Name);
            else { game.SelectTarget(game.Content.Npcs.First(n => n.IsAlive && BestiaryWindow.Lookup(n.Def, game.World.ZoneCode) != null)); game.ChatInput("/bestiary"); }
            await Frames();
            check(Wrong() == "", $"opened by {way}, the loot knows its height {Wrong()}");
            await Tab(BestiaryWindow.Page.Spawns);
            await Tab(BestiaryWindow.Page.Loot);
            check(Wrong() == "", $"and after another tab {Wrong()}");
        }
        await On(tried[0], BestiaryWindow.Page.Abilities);
        await Tab(BestiaryWindow.Page.Loot);
        await Scrolls(book.BodyForTest, $"the loot of {book.OpenForTest!.Mob.Name}, after another tab,");
        await On(tried[1], BestiaryWindow.Page.Loot);
        await Scrolls(book.BodyForTest, $"the long loot of {book.OpenForTest!.Mob.Name}");
        await On(tried[2], BestiaryWindow.Page.Goods);
        await Scrolls(book.BodyForTest, "the list of goods");
        await On(tried[3], BestiaryWindow.Page.Loot);
        await Tab(BestiaryWindow.Page.Spawns);
        await Scrolls(book.BodyForTest, "the list of places");
        await On(all.MaxBy(p => p.Sets.Sum(s => s.Occupants.Count))!, BestiaryWindow.Page.Spawns);
        await Scrolls(book.BodyForTest, "the list of placeholders");
        var map = book.MapForTest;
        float before = map.AcrossForTest;
        var middle = map.GetGlobalTransformWithCanvas() * (map.Size / 2);
        await Mouse(middle);
        await Mouse(middle, MouseButton.WheelUp, true);
        await Mouse(middle, MouseButton.WheelUp, false);
        check(map.AcrossForTest < before, "the wheel zooms the map");
        book.Find("");
        await Frames();
        await Scrolls(book.ListForTest.GetParent().GetParent<ScrollContainer>(), "the list of creatures");
        // The loot window changes the size of its list in the same way.
        book.Close();
        for (int i = 0; i < 3; i++)
        {
            game.LootPanel.Open();
            await Frames();
            game.LootPanel.Open(rules: true);
            await Frames();
            var bar = game.LootPanel.ListForTest.GetVScrollBar();
            if (bar.MaxValue <= bar.Page) check(false, $"the item rules in the loot window scroll ({bar.MaxValue} in {bar.Page})");
        }
        await Scrolls(game.LootPanel.ListForTest, "the item rules in the loot window");
        game.LootPanel.Close();
    }

    /// <summary>Pictures of real models, for those who have them: CAMP_CHECK_BESTIARY_PART=models.</summary>
    internal static async Task Models(GameplaySession game, Action<bool, string> check, Func<string, Task> capture)
    {
        async Task Wait(Func<bool> done) { for (int i = 0; i < 2000 && !done(); i++) await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame); }
        foreach (string name in new[] { "orc pawn", "Lord Nagafen" })
        {
            game.Creatures.Find(name);
            await Wait(() => !game.Creatures.IsBusy && game.Creatures.OpenForTest?.Mob.Name == name);
            var view = game.Creatures.ViewForTest;
            check(view.Failure == "" && view.Can.Count > 1, $"{name} stands there and can move: {string.Join(", ", view.Can.Select(c => c.Name))} {view.Failure}");
            await capture("bestiary-model-" + name.Replace(' ', '-').ToLowerInvariant());
        }
    }

    private static Control Row(Node of, string meta) => Rows(of).OfType<Button>().First(b => b.HasMeta(meta));
    private static IEnumerable<Node> Rows(Node of) => of.GetChildren().SelectMany(c => Rows(c).Prepend(c));

    /// <summary>Where the game itself puts this place.</summary>
    private static Vector2 Own(GameplaySession game, NpcDef def)
    {
        // A joined zone has the same places, moved.
        var part = CampCheck.Shared.JoinedZones.Find(game.World.ZoneCode)?.Parts[^1];
        var npc = game.Content.Npcs.First(n => MathF.Abs(n.Def.EqX - def.EqX - (part?.ShiftX ?? 0)) < .01f && MathF.Abs(n.Def.EqY - def.EqY - (part?.ShiftY ?? 0)) < .01f && n.Def.HasEqCoords);
        return new(npc.Def.OffsetX + game.Content.OriginX, npc.Def.OffsetZ + game.Content.OriginZ);
    }
}
