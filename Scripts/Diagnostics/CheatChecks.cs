using System.Text.Json;
using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Net;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Cheats in every way that the server or the game should notice, and lets the host decide. docs/reference/anti-cheat.md</summary>
internal static class CheatChecks
{
    /// <summary>Without a world: the guarded values, the names of tools and the limits.</summary>
    internal static void Rules(Action<bool, string> Check)
    {
        while (Tampering.Take(out _)) { }
        var value = Guarded.Of(5.6f);
        value.WriteOver(BitConverter.SingleToInt32Bits(50f));
        Check(value.GetFloat("speed for the check") == 5.6f && Tampering.Take(out var sign) && sign is { Kind: "memory" }, "a number that somebody writes over in memory becomes what it was");
        Check(!Tampering.Take(out _), "and is told once");
        Check(OwnProcess.IsTool("speedhack-x86_64.dll") && OwnProcess.IsTool("0Harmony") && !new[] { "GameOverlayRenderer64.dll", "graphics-hook64.dll", "nvngx.dll", "System.Private.CoreLib", "RTSSHooks64.dll", "DiscordHook64.dll" }.Any(OwnProcess.IsTool), "cheating tools are known, overlays and recorders are none");
        var wall = DateTime.UtcNow;
        for (int i = 0; i <= 12; i++) OwnProcess.WatchClock(1000 + 10 * i, wall.AddSeconds(10 * i));
        Check(!Tampering.Take(out _), "a clock that runs well is no cheat");
        for (int i = 0; i <= 5; i++) OwnProcess.WatchClock(2000 + 10 * i, wall.AddSeconds(5000 + 5 * i));
        Check(Tampering.Take(out sign) && sign.Kind == "clock", "one that runs twice as fast is");
        foreach (int level in new[] { 1, 5, 10, 20, 30, 40, 50, 55, 60, 65 })
            GD.Print($"        level {level}: a blow up to {FightLimits.Blow(level)}, {FightLimits.PerSecond(level)} a second, a tick up to {FightLimits.Tick(level)}");
        Check(FightLimits.Blow(1) < 1000 && FightLimits.Blow(50) < 6000 && Enumerable.Range(1, 64).All(l => FightLimits.Blow(l) <= FightLimits.Blow(l + 1)), "the limits grow with the level and stay sensible");
        Likenesses(Check);
        GD.Print($"        {SaveAudit.Common.Value.Count} of {ItemDatabase.All.Count()} items can be had without the server");
    }

    /// <summary>What a game on a computer of its own would tell. Two of them are of the same make.</summary>
    internal static List<(string Kind, string Value)> Machine(string id) =>
    [
        (Traits.Computer, "computer " + id), (Traits.Installation, "installation " + id), (Traits.Screens, "2560x1440, 1920x1080"), (Traits.Graphics, "Check Graphics 9"), (Traits.Processor, "Check Processor (8)"),
        (Traits.Memory, "17 GB"), (Traits.System, "Check 11"), (Traits.Clock, "Check/Zone"), (Traits.Language, "xx_XX"),
    ];

    /// <summary>How sure the server is that somebody is a banned player.</summary>
    private static void Likenesses(Action<bool, string> Check)
    {
        static Trace Of(string id, string address, bool sameMake = true, bool sameInstallation = false)
        {
            var trace = new Trace();
            foreach (var (kind, value) in Machine(id)) trace.Add(kind, sameMake || kind is Traits.Clock or Traits.Language ? value : value + id);
            if (sameInstallation) trace.Add(Traits.Installation, "installation one");
            trace.Add(Likeness.Address, address);
            trace.Add(Likeness.Network, Likeness.NetworkOf(address));
            return trace;
        }
        var banned = Of("one", "203.0.113.7");
        Likeness.Match Like(Trace who, string name, params Trace[] others) => Likeness.Compare(who, [name], banned, ["Grimble"], others);
        void Is(Likeness.Match match, bool told, bool likely, string what) => Check(match.Points >= Likeness.Weak == told && match.Grade == CheatGrade.Likely == likely, $"{what}: {match.Points:0.0} points, {string.Join(", ", match.Alike)}");
        Is(Like(Of("one", "198.51.100.4"), "Other"), true, true, "the same computer at another address is likely the banned player");
        Is(Like(Of("two", "198.51.100.4", false, true), "Other"), true, false, "the installation copied to another computer is worth a look");
        Is(Like(Of("two", "203.0.113.7"), "Other"), true, false, "the same home with the same kind of computer is worth a look, never likely");
        Is(Like(Of("two", "203.0.113.7", false), "Other"), false, false, "the same home with another computer is nothing");
        Is(Like(Of("two", "198.51.100.4"), "Other"), false, false, "the same kind of computer elsewhere is nothing");
        Is(Like(Of("two", "198.51.100.4", false), "Grimble2"), false, false, "a like name alone is nothing");
        Is(Like(Of("two", "203.0.113.9"), "Gr1mble"), true, true, "a like name, a neighboring address and the same kind of computer together are likely");
        var crowd = Enumerable.Range(0, 20).Select(i => Of("c" + i, $"192.0.2.{i}")).ToArray();
        Check(Like(Of("two", "203.0.113.7"), "Other", crowd).Points < Like(Of("two", "203.0.113.7"), "Other").Points - 2, "what twenty other players have too counts for little");
        Check(Likeness.Near("Shadow", "Shadow77") > 0 && Likeness.Near("Shadow", "Shadov") > 0 && Likeness.Near("Shadow", "Meadow") == 0 && Likeness.Near("Ann", "Anna") == 0, "names are like each other when they nearly are the same");
        Check(Likeness.NetworkOf("192.168.1.5") == "" && Likeness.NetworkOf("::1") == "" && Likeness.NetworkOf("::ffff:203.0.113.7") == Likeness.NetworkOf("203.0.113.9") && Likeness.NetworkOf("2001:db8:1:2::1") == Likeness.NetworkOf("2001:db8:1:3::9"), "addresses at home say nothing, those of one provider and place are neighbors");
        string page = string.Join(" ", AntiCheatPage.Parts.SelectMany(p => p.Lines));
        Check(new[] { "names", "internet address", "region", "computer, its system and its display", "We do not publish every single detail" }.All(page.Contains) && !new[] { "graphics card", "processor", "time zone", "resolution", "language" }.Any(page.Contains), "the page at the login names the kinds of data and says that details are left out, without listing them");
        var own = Traits.Own("a world");
        Check(own.Count <= Traits.Most && own.All(t => Likeness.Knows(t.Kind)), "this computer tells: " + string.Join("; ", own.Select(t => $"{t.Kind} {t.Value}")));
        Check(own.Where(t => t.Kind is Traits.Computer or Traits.Installation).All(t => Traits.Own("another").Single(o => o.Kind == t.Kind).Value != t.Value) && own.SequenceEqual(Traits.Own("a world")), "the same every time, but other numbers on another server");
    }

    /// <summary>With a real server. The first player has the real game, the second sends whatever a changed game might.</summary>
    internal static async Task Online(CampCheckApp app, OnlineClient friend, CharacterSave guest, PlayerLook look, LoginForm form, string files, Action<string> server, Func<string, bool> Said, Func<string> page,
        Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until, Func<double, Task> Wait)
    {
        GameplaySession Game() => app.World!.Gameplay!;
        string reports = Path.Combine(files, "reports"), zone = app.World!.ZoneCode;
        await Until(() => Game().HasCreatures, "the server's zone", 60);
        CheatCase[] Cases()
        {
            for (int tries = 0; ; tries++)
                try { return Directory.Exists(reports) ? Directory.GetFiles(reports, "case.json", SearchOption.AllDirectories).Select(f => JsonSerializer.Deserialize<CheatCase>(File.ReadAllText(f))!).OrderBy(c => c.Number).ToArray() : []; }
                catch (Exception ex) when (ex is IOException or JsonException && tries < 40) { System.Threading.Thread.Sleep(25); }
        }
        CheatCase? Find(CheatKind kind, string account) => Cases().LastOrDefault(c => c.IsOpen && c.Kind == kind && c.Account == account);
        async Task<CheatCase?> Caught(CheatKind kind, string account, double seconds = 20)
        {
            for (double left = seconds; left > 0; left -= .25) { if (Find(kind, account) is { } found) return found; await Wait(.25); }
            return null;
        }
        const string me = "Paula", other = "friend";
        var player = app.World.Player!;
        var home = player.GlobalPosition;
        PlayerMove Stand(Vector3 p) => new((uint)Time.GetTicksMsec(), p.X, p.Y, p.Z, 0, (byte)AvatarAnimState.Idle, 80);
        var place = home + new Vector3(3, 0, 0);
        async Task Keep(Action<CharacterSave> change) { change(guest); friend.Writer(guest)(); await Wait(.6); }

        // ---- nobody cheats
        await Wait(3);
        friend.Move(Stand(place));
        for (int i = 0; i < 20; i++) { player.GlobalPosition += new Vector3(.4f, 0, 0); await Wait(.1); }
        player.TeleportTo(home + new Vector3(0, .1f, 0));
        await Wait(8);
        await Keep(g => g.Copper += 500);
        Check(Cases().Length == 0, "two players who do not cheat are in no report" + string.Concat(Cases().Select(c => $"; {c.Kind}: {c.Summary}")));

        // Somebody whose game keeps quiet about itself. Time passes meanwhile.
        OnlineClient.SilentForTest = true;
        var quiet = await OnlineClient.LogInAsync(app, form with { Account = "quiet", JoinPassword = "open sesame", Create = true });
        var third = new CharacterSave { Draft = guest.Draft.Clone(), Level = 1, Zone = zone, World = friend.World };
        third.Draft.Name = "Quiet";
        await quiet.EnterAsync(third.Id, zone, look with { Name = "Quiet", Level = 1 }, Stand(place));
        quiet.Writer(third)();
        await Wait(.5);
        OnlineClient.SilentForTest = false;
        double silentSince = Time.GetTicksMsec() / 1000.0;
        // It is also the one with the fast clock: a quarter faster than it should be.
        uint fastFrom = (uint)Time.GetTicksMsec();
        bool ticking = true;
        async Task Tick()
        {
            while (ticking) { quiet.Move(Stand(place) with { Time = fastFrom + (uint)((Time.GetTicksMsec() - fastFrom) * 1.25) }); await Wait(.2); }
        }
        var ticks = Tick();

        // ---- in the memory of the game
        int hp = Game().Character.Hp, copper = Game().Combat.CoinsCopper;
        Game().Character.WriteOverForTest(50, 30_000);
        Game().Combat.WriteOverCoinsForTest(9_000_000);
        await Wait(.5);
        Check(Game().Character.Level == 1 && Game().Character.Hp <= Math.Max(hp, Game().Character.MaxHp) && Game().Combat.CoinsCopper == copper, "level, health and coins that are written over in memory do not last");
        // In this check both players share one program, so either may tell it.
        var memory = await Caught(CheatKind.Memory, me, 10) ?? await Caught(CheatKind.Memory, other, 1);
        Check(memory is { Grade: CheatGrade.Certain, Prevented: true }, "and the host reads which: " + memory?.Summary);

        // ---- jumps and running
        var from = player.GlobalPosition;
        player.GlobalPosition += new Vector3(60, 0, 0);
        var jump = await Caught(CheatKind.Teleport, me);
        Check(jump is { Prevented: true, Times: 1 }, "coordinates that are written into the game are noticed: " + jump?.Summary);
        await Until(() => new Vector2(player.GlobalPosition.X - from.X, player.GlobalPosition.Z - from.Z).Length() < 12, "the player to be put back", 10);
        Check(true, "and the player is back where they were");
        await Wait(1);
        player.TeleportTo(home + new Vector3(0, .1f, 0));
        await Wait(8);
        Check(Find(CheatKind.Teleport, me)?.Times == 1, "a jump by the game's own rules stays allowed");
        // Off the edge of the map, where nothing holds them. The game brings back whoever falls out of the world, which explains only the way back.
        int rescues = player.FallRescueCount;
        from = player.GlobalPosition;
        player.GlobalPosition += new Vector3(9000, 60, 0);
        await Until(() => player.FallRescueCount > rescues, "the fall out of the world to end", 20);
        for (int i = 0; i < 48 && Find(CheatKind.Teleport, me)?.Times < 2; i++) await Wait(.25);
        Check(Find(CheatKind.Teleport, me)?.Times == 2, "coordinates over a place without ground are noticed too, although the game's own rescue follows");
        await Until(() => new Vector2(player.GlobalPosition.X - from.X, player.GlobalPosition.Z - from.Z).Length() < 12, "the player to be back again", 10);
        for (int i = 0; i < 130 && Find(CheatKind.Speed, other) == null; i++) { friend.Move(Stand(place + new Vector3(i * 4f, 0, 0))); await Wait(.1); }
        var speed = await Caught(CheatKind.Speed, other, 2);
        Check(speed is { Grade: CheatGrade.Certain, Prevented: true }, "somebody who runs far too fast is noticed: " + speed?.Summary);
        friend.Jump(place, "check");
        friend.Move(Stand(place));
        await Wait(1);

        // ---- fights
        var prey = Game().Content.Npcs.Where(n => n is { IsAlive: true, Number: not 0, Def.Kind: NpcKind.Mob }).MinBy(n => n.Def.Level)!;
        void Hit(int amount, bool melee = false) => friend.Tell(Msg.Hit, w => { w.Write(prey.Number); w.Write(amount); w.Write(melee); w.Write(false); w.Write(false); });
        Vector3 There() => new(prey.WorldX, prey.WorldY, prey.WorldZ);
        friend.Jump(There(), "check");
        friend.Move(Stand(There()));
        await Wait(.5);
        Hit(1_000_000);
        var damage = await Caught(CheatKind.Damage, other);
        Check(damage is { Grade: CheatGrade.Certain, Prevented: true } && prey.IsAlive, $"a blow that nobody can strike does nothing to {prey.Def.Name}: {damage?.Summary}");
        friend.Tell(Msg.Enchant, w => { w.Write(prey.Number); w.Write(false); SharedZone.WriteEffect(w, new ActiveEffect { Id = "cheat", Name = "Doom", IsDebuff = true, HpPerTick = -500_000, DurationSeconds = 60, RemainingSeconds = 60 }); });
        var effect = await Caught(CheatKind.Effect, other);
        Check(effect is { Prevented: true }, "nor does a spell that does not exist: " + effect?.Summary);
        friend.Jump(There() + new Vector3(400, 0, 0), "check");
        friend.Move(Stand(There() + new Vector3(400, 0, 0)));
        await Wait(.5);
        for (int i = 0; i < 6; i++) Hit(1);
        var reach = await Caught(CheatKind.Reach, other);
        Check(reach is { Prevented: true }, "nor blows from the other end of the zone: " + reach?.Summary);
        friend.Jump(place, "check");
        friend.Move(Stand(place));

        // ---- the character
        string Stored() => File.ReadAllText(Path.Combine(files, "characters", guest.Id + ".json"));
        var rare = ItemDatabase.All.First(i => i.InWorld && !SaveAudit.Common.Value.Contains(i.Id) && i.BagSlots == 0 && i.WeaponDamage > 0);
        await Keep(g => g.Gear[EquipSlot.MainHand] = rare.Id);
        var items = await Caught(CheatKind.Items, other);
        Check(items is { CanUndo: true } && items.Summary.Contains(rare.Name), "an item out of nowhere: " + items?.Summary);
        Check(File.Exists(Path.Combine(reports, items!.Number.ToString(), "character-before.json")) && File.ReadAllText(Path.Combine(reports, items.Number.ToString(), "character-after.json")).Contains(rare.Id), "the character before and after lies beside the report");
        await Keep(g => g.Copper += 3_000_000);
        Check(await Caught(CheatKind.Coins, other) is { } coins, "coins out of nowhere: " + Find(CheatKind.Coins, other)?.Summary);
        await Keep(g => g.Level = 20);
        Check(await Caught(CheatKind.Character, other) is { Grade: CheatGrade.Certain }, "a level without experience: " + Find(CheatKind.Character, other)?.Summary);
        await Keep(g => g.Xp = ClassicLeveling.XpAtStartOfLevel(g.Draft.Race, g.Draft.Class, 20) + 1);
        Check(await Caught(CheatKind.Experience, other) is not null, "experience out of nowhere: " + Find(CheatKind.Experience, other)?.Summary);
        var born = guest.Draft.Race;
        await Keep(g => g.Draft.Race = RaceId.Ogre);
        Check(!Stored().Contains("Ogre"), "another race is not kept");
        guest.Draft.Race = born;

        // ---- time has passed for the quiet one
        for (double left = 80 - (Time.GetTicksMsec() / 1000.0 - silentSince); left > 0 && (Find(CheatKind.Silent, "quiet") == null || Find(CheatKind.Clock, "quiet") == null); left -= .5) await Wait(.5);
        Check(Find(CheatKind.Silent, "quiet") != null, "a game that says nothing about itself is noticed");
        var clock = Find(CheatKind.Clock, "quiet") ?? await Caught(CheatKind.Clock, "quiet", 25);
        Check(clock is { Grade: CheatGrade.Certain }, "and one whose time runs too fast: " + clock?.Summary);
        ticking = false;
        await ticks;
        quiet.Close();
        Check(Cases().All(c => c.Kind is CheatKind.Memory or CheatKind.Teleport || c.Account != me), "nothing else is said about the first player: " + string.Join("; ", Cases().Where(c => c.Account == me).Select(c => $"{c.Kind}: {c.Summary}")));

        // ---- what the host can do
        server($"reports {items.Number}");
        await Until(() => Said("WHERE TO LOOK IN THE CODE"), "the report in the server's window", 5);
        GD.Print(File.ReadAllText(Path.Combine(reports, items.Number.ToString(), "report.txt")));
        using (var web = new System.Net.Http.HttpClient(new System.Net.Http.SocketsHttpHandler { UseProxy = false }) { Timeout = TimeSpan.FromSeconds(10) })
        {
            string address = page();
            string state = await web.GetStringAsync(address + "state");
            Check(state.Contains("Items out of nowhere"), "the settings page lists the reports");
            Check((await web.GetStringAsync(address + "report/" + items.Number)).Contains(rare.Name), "and shows one");
            Check(!(await web.GetAsync(address + "report/../../accounts")).IsSuccessStatusCode, "but no other file");
            async Task<bool> Post(string what, int number, string origin)
            {
                using var ask = new System.Net.Http.HttpRequestMessage(System.Net.Http.HttpMethod.Post, address + what) { Content = new System.Net.Http.StringContent(number.ToString()) };
                ask.Headers.Add("Origin", origin);
                return (await web.SendAsync(ask)).IsSuccessStatusCode;
            }
            Check(!await Post("ban", items.Number, "http://example.org") && await Post("dismiss", reach!.Number, address.TrimEnd('/')), "a choice only comes from the page itself");
            await Until(() => !Cases().Single(c => c.Number == reach.Number).IsOpen, "the closed report", 5);
        }
        Game().ChatInput("/reports");
        await Until(() => Game().Chat.Texts.Any(t => t.Contains("Only the host sees")), "a refusal", 5);
        server("alerts Paula");
        await Until(() => Said("now hears of reports"), "the new helper", 5);
        Game().ChatInput($"/reports {items.Number}");
        await Until(() => Game().Chat.Texts.Any(t => t.Contains(rare.Name)), "the report in the game", 5);
        Check(true, "only players whom the host names read reports in the game");
        string warned = "", gone = "";
        friend.Heard += (_, _, text, _) => { if (text.Contains("Warning")) warned = text; };
        friend.Ending += why => gone = why;
        server($"reports {damage!.Number} warn Do not do that again.");
        await Until(() => warned != "", "the warning", 5);
        Check(warned.Contains("Do not do that again"), "a warning reaches the player");
        server($"reports {items.Number} undo");
        await Until(() => gone != "" && !Stored().Contains(rare.Id), "the older character", 5);
        Check(CharacterSave.Parse(Stored(), guest.Id) is { Level: 1 }, "undo brings the character back as it was before: " + gone);
        await Wait(4);
        friend = await OnlineClient.LogInAsync(app, form with { Create = false });
        Check(friend.Characters().Single().Gear.GetValueOrDefault(EquipSlot.MainHand) != rare.Id, "and the player can go on with it");
        int before = Cases().Length;
        server($"reports {Find(CheatKind.Coins, other)!.Number} ban");
        await Wait(4);
        string refused = "";
        try { (await OnlineClient.LogInAsync(app, form with { Create = false })).Close(); }
        catch (OnlineException ex) { refused = ex.Message; }
        Check(refused.Contains("banned"), "a banned player stays out: " + refused);

        // ---- the banned player comes back with a new account, and somebody else has the same kind of computer
        async Task<OnlineClient> Newcomer(string account, string machine)
        {
            Traits.ForTest = Machine(machine);
            var client = await OnlineClient.LogInAsync(app, form with { Account = account, JoinPassword = account == "friend" ? "" : "open sesame", Create = true });
            Traits.ForTest = null;
            return client;
        }
        var brother = await Newcomer("brother", "two");
        var evader = await Newcomer("fresh", "one");
        var back = await Caught(CheatKind.Evasion, "fresh");
        Check(back is { Grade: CheatGrade.Likely, Other: "friend" }, "a banned player with a new account is noticed: " + back?.Summary);
        await Wait(1);
        Check(Find(CheatKind.Evasion, "brother") == null && Find(CheatKind.Evasion, me) == null, "somebody with the same kind of computer is not");
        string traces = File.ReadAllText(Path.Combine(files, "traces.json"));
        Check(traces.Contains("fresh") && !Machine("one").Any(t => traces.Contains(t.Value)), "the server's file about the computers holds nothing that can be read");
        server($"reports {back!.Number} dismiss");
        await Until(() => Find(CheatKind.Evasion, "fresh") == null, "the closed report", 5);
        evader.Close();
        await Wait(1);
        Traits.ForTest = Machine("one");
        evader = await OnlineClient.LogInAsync(app, form with { Account = "fresh", Create = false });
        Traits.ForTest = null;
        await Wait(3);
        Check(Find(CheatKind.Evasion, "fresh") == null, "whom the host has cleared is not reported again");
        evader.Close();
        brother.Close();
        before = Cases().Length;

        // ---- the switch, and somebody who may do everything
        server("cheating off");
        await Until(() => Said("Cheating: Off"), "the switch", 5);
        player.GlobalPosition += new Vector3(40, 0, 0);
        await Wait(8);
        Check(Cases().Length == before && player.GlobalPosition.DistanceTo(home) > 25, "a server that does not watch lets everything be");
        player.TeleportTo(home + new Vector3(0, .1f, 0));
        server("cheating prevent");
        server("debug Paula");
        await Until(() => app.Online!.MayDebug, "word of the debug tools", 5);
        player.GlobalPosition += new Vector3(40, 0, 0);
        await Wait(8);
        Check(Cases().Length == before && player.GlobalPosition.DistanceTo(home) > 25, "and whoever has the debug tools from the host is not watched");
    }
}
