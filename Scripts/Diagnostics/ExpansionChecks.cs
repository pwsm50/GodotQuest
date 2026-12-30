using System.Net;
using System.Text;
using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Items;
using CampCheck.Game.Tradeskills;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Net;
using CampCheck.Shared;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// What each expansion opens, which zones can be reached then, and the pages with the checkboxes. CAMP_CHECK_EXPANSIONS_ONLY=1, needs no zone.
/// With "pictures" instead of 1 it also saves pictures.
/// </summary>
internal static class ExpansionChecks
{
    internal static async Task<bool> RunAsync(Node app, Func<string, double, Task> capture)
    {
        int failures = 0;
        void Check(bool ok, string text)
        {
            GD.Print($"EXPANSIONS {(ok ? "ok  " : "FAIL")} {text}");
            if (!ok) failures++;
        }
        var folder = Directory.CreateTempSubdirectory("eq-expansions-");
        string? before = CharacterSave.TestFolder;
        CharacterSave.TestFolder = folder.FullName;
        try
        {
            Check(Expansions.Private == Expansions.Classic, "a private world begins with the classic game");
            Expansions.Private = Expansions.Luclin;
            Check(Expansions.Private == Expansions.Luclin, "and remembers what the player opened");

            RecoveryChecks.Rules(app, Check);
            await CheckWindowAsync(app, capture, Check);

            int goods = 0, recipes = 0;
            for (int open = 0; open < Expansions.Names.Length; open++)
            {
                Expansions.Set(open);
                CheckTravel(Check, open);
                CheckPeople(Check, open);
                CheckLearning(Check, open);
                int nowGoods = MerchantStock.Source.Stock.Keys.Sum(s => MerchantStock.Shelves(s).Count()), nowRecipes = Workshop.Shared.Value.Count;
                Check(nowGoods > goods && nowRecipes >= recipes - 2 && nowRecipes > 5000, $"merchants have {nowGoods} goods on their shelves, and {nowRecipes} recipes can be made");
                (goods, recipes) = (nowGoods, nowRecipes);
            }
            await CheckCreationAsync(app, capture, Check);
            await CheckBodiesAsync(app, capture, Check);
            await CheckPageAsync(Check);
        }
        finally
        {
            Expansions.Set(Expansions.Classic);
            CharacterSave.TestFolder = before;
            folder.Delete(true);
        }
        GD.Print($"EXPANSIONS {failures} failures");
        return failures == 0;
    }

    private static async Task CheckWindowAsync(Node app, Func<string, double, Task> capture, Action<bool, string> check)
    {
        bool pictures = OS.GetEnvironment("CAMP_CHECK_EXPANSIONS_ONLY") == "pictures";
        var draft = new CharacterDraft { Name = "Somebody" };
        var menu = new MainMenuScreen(null, [new CharacterSave { Id = Guid.NewGuid().ToString("N"), Draft = draft }]);
        app.AddChild(menu);
        foreach (string? server in new[] { null, "Family" })
        {
            Expansions.Set(Expansions.Classic);
            var page = new ExpansionsPage(server);
            menu.AddChild(page);
            var rows = Enumerable.Range(0, Expansions.Names.Length).Select(i => (Button)page.FindChild($"Expansion{i}", true, false)).ToArray();
            int Ticked() => rows.Count(r => ((Label)r.FindChild("Tick", true, false)).Visible);
            if (server == null)
            {
                rows[2].EmitSignal(BaseButton.SignalName.Pressed);
                check(Expansions.Open == Expansions.Velious && Expansions.Private == Expansions.Velious && Ticked() == 3, "checking Velious opens Kunark too, and the private world keeps it");
                rows[1].EmitSignal(BaseButton.SignalName.Pressed);
                check(Expansions.Open == Expansions.Classic && Ticked() == 1, "unchecking Kunark closes Velious too");
                rows[2].EmitSignal(BaseButton.SignalName.Pressed);
            }
            else
            {
                check(rows.All(r => r.Disabled), "on a server only the host can change them");
                Expansions.Set(Expansions.Luclin);
                check(Ticked() == 4, "and the window follows the host");
            }
            if (pictures) await capture("expansions-" + (server == null ? "private" : "server"), .5);
            page.Free();
        }
        if (pictures) await capture("expansions-select", .5);
        menu.QueueFree();
    }

    private static void CheckPeople(Action<bool, string> check, int open)
    {
        var races = CharacterCreationRules.GetAvailableRaces();
        check(races.Contains(RaceId.Iksar) == open >= Expansions.Kunark && races.Contains(RaceId.VahShir) == open >= Expansions.Luclin, $"{Expansions.Describe(open)}: {races.Count} races");
        check(races.Any(r => CharacterCreationRules.GetAvailableClasses(r).Contains(ClassId.Beastlord)) == open >= Expansions.Luclin
            && CharacterCreationRules.GetAvailableClasses(RaceId.Gnome).Contains(ClassId.Paladin) == open >= Expansions.Luclin, "beastlords and gnome paladins from Luclin");
        check(races.All(r => CharacterCreationRules.GetAvailableClasses(r).Contains(CharacterCreationRules.GetDefaultClass(r))), "every race has its usual class");
        var homes = races.SelectMany(r => CharacterCreationRules.GetAvailableClasses(r).Select(c => StartLocationResolver.Get(r, c))).ToList();
        check(homes.All(h => ZoneExits.Knows(h.ZoneCode) && ZoneExits.Era(h.ZoneCode) <= open && h.IsClassicStart), $"{homes.Count} homes in open zones");
        check(ClassicLeveling.MaxLevel == (open >= Expansions.PlanesOfPower ? 65 : open >= Expansions.Kunark ? 60 : 50), $"level {ClassicLeveling.MaxLevel} is the highest");
        // Characters stay when their expansion is closed again.
        var draft = new CharacterDraft { Name = "Somebody", Race = RaceId.Iksar, Class = ClassId.Beastlord, Deity = DeityId.CazicThule, DeityHome = true };
        draft.SetBonus(StatId.Stamina, CharacterCreationRules.BonusAttributePoints);
        var iksar = new CharacterState(draft);
        iksar.SetLevel(65);
        long before = iksar.Experience;
        check(iksar.Level == 65 && iksar.AddExperience(1000) == 0 && iksar.Experience == before, "a character above the highest level keeps it and learns nothing more");
        check(CharacterCreationRules.WhyClosed(RaceId.Iksar, ClassId.Beastlord) is null == open >= Expansions.Luclin, "an Iksar beastlord can begin only from Luclin");
        iksar.SetLevel(ClassicLeveling.MaxLevel - 1);
        iksar.AddExperience(long.MaxValue / 4);
        check(iksar.Level == ClassicLeveling.MaxLevel, "learning ends at the highest level");
    }

    /// <summary>Skills and spells up to the highest level.</summary>
    private static void CheckLearning(Action<bool, string> check, int open)
    {
        string[] casters = Enum.GetValues<ClassId>().Where(c => ClassicCharacterData.Era(c) <= open).Select(c => c.ToString().ToUpperInvariant())
            .Where(c => c is not ("WARRIOR" or "MONK" or "ROGUE")).ToArray();
        int top = ClassicLeveling.MaxLevel;
        var last = casters.ToDictionary(c => c, c => AbilityDatabase.ForClass(c).Where(a => a.IsSpell || a.IsSong).Max(a => a.Level));
        check(last.Values.All(l => l <= top && l >= top - 5), $"{casters.Length} classes learn {casters.Sum(c => AbilityDatabase.ForClass(c).Count(a => a.IsSpell || a.IsSong))} spells and songs, the last at " + string.Join(", ", last.Select(l => l.Key[..3] + " " + l.Value)));
        check(casters.All(c => AbilityDatabase.GetAutoLearned(c, top).Count >= 4 && AbilityDatabase.GetVendorSpells(c, 20, top).Count > 10), "each has spells of its own at the start and scrolls to buy later");
        check(Enum.GetNames<ClassId>().All(c => SkillDatabase.All.All(s => SkillDatabase.GetCap(c, top, s.Id) >= SkillDatabase.GetCap(c, 50, s.Id)))
            && SkillDatabase.GetCap("WARRIOR", 60, SkillDatabase.OneHandSlash) > SkillDatabase.GetCap("WARRIOR", 50, SkillDatabase.OneHandSlash), "skills grow on above level 50");
        if (open < Expansions.Luclin) return;
        foreach (var (race, model) in new[] { (RaceId.VahShir, "tig"), (RaceId.Iksar, "wolf"), (RaceId.Barbarian, "wolf"), (RaceId.Troll, "all"), (RaceId.Ogre, "bea") })
        {
            var draft = new CharacterDraft { Name = "Somebody", Race = race, Class = ClassId.Beastlord, Deity = CharacterCreationRules.GetAvailableDeities(race, ClassId.Beastlord)[0], DeityHome = true };
            draft.SetBonus(StatId.Stamina, CharacterCreationRules.BonusAttributePoints);
            var state = new CharacterState(draft);
            state.SetLevel(9);
            state.SetAllAbilities(true);
            SkillDatabase.SetAllSkillsToCap(state);
            state.RestoreAll();
            var engine = MobClassChecks.Engine(state);
            for (int tries = 0; tries < 20 && engine.Pet == null; tries++)
            {
                engine.TryUseAbility("beastlord_spirit_of_sharik", null);
                for (int i = 0; i < 300 && (engine.IsCasting || i < 60); i++) engine.Tick(.1f);
                state.RestoreAll();
            }
            check(engine.Pet is { Level: 9 } pet && pet.ModelCode == model, $"a {race} beastlord calls a companion at level 9: {engine.Pet?.Name} {engine.Pet?.ModelCode}");
        }
    }

    private static async Task CheckCreationAsync(Node app, Func<string, double, Task> capture, Action<bool, string> check)
    {
        bool pictures = OS.GetEnvironment("CAMP_CHECK_EXPANSIONS_ONLY") == "pictures";
        Expansions.Set(Expansions.Classic);
        var menu = new MainMenuScreen(null, []);
        app.AddChild(menu);
        menu.ShowCreation();
        var page = menu.Creation;
        Button Row(RaceId race) => (Button)page.FindChild("Race" + race, true, false);
        page.Pick(RaceId.Iksar);
        check(page.Draft.Race != RaceId.Iksar && Row(RaceId.Iksar).Disabled, "Iksar cannot be picked in the classic game");
        if (pictures) await capture("expansions-create-classic", 1.5);
        Expansions.Set(Expansions.Luclin);
        page.Pick(RaceId.VahShir);
        page.Pick(ClassId.Beastlord);
        check(page.Draft is { Race: RaceId.VahShir, Class: ClassId.Beastlord, Deity: DeityId.Agnostic } && !Row(RaceId.VahShir).Disabled, "a Vah Shir beastlord can be made with Luclin");
        if (pictures) await capture("expansions-create-luclin", 1.5);
        Expansions.Set(Expansions.Kunark);
        check(page.Draft.Race == RaceId.WoodElf, "closing Luclin takes the Vah Shir away from the page");
        menu.QueueFree();
    }

    /// <summary>With the EverQuest files at hand: the bodies of the new races can do whatever a human can.</summary>
    private static async Task CheckBodiesAsync(Node app, Func<string, double, Task> capture, Action<bool, string> check)
    {
        string root = GameIcons.AssetsRoot;
        if (EqRaceModels.Resolve(root, "kem") == null || EqRaceModels.Resolve(root, "hum") is not { } human) { GD.Print("EXPANSIONS skipped: no models of the new races here"); return; }
        var man = NearMobTemplate.LoadRace(human, "Human", 2.16f, root, 0, _ => { });
        var woman = EqRaceModels.Resolve(root, "huf") is { } female ? NearMobTemplate.LoadRace(female, "Human", 2.16f, root, 0, _ => { }) : man;
        var bodies = new List<(NearMobTemplate Look, float Scale)> { (man, EqModelSizes.Scale("hum", 6)) };
        foreach (RaceId race in new[] { RaceId.Iksar, RaceId.VahShir })
            foreach (GenderId gender in CharacterCreationRules.GetGenders())
            {
                var def = ClassicCharacterData.GetRace(race);
                string code = def.ModelCode(gender);
                if (EqRaceModels.Resolve(root, code) is not { } body) { check(false, $"there is a model {code}"); continue; }
                var look = NearMobTemplate.LoadRace(body, code, 2.16f, root, race == RaceId.VahShir ? 3 : 0, _ => { });
                var wanted = (gender == GenderId.Male ? man : woman).Animations;
                // The Vah Shir have no blows of monks and no stroke with the arms under water; each has others that stand in.
                var missing = wanted.Except(look.Animations).Except(race == RaceId.VahShir ? ["c10", "c11", "t07", "t08", "t09"] : []).ToList();
                check(missing.Count == 0, $"{code} has the movements of a human{(missing.Count > 0 ? ", not " + string.Join(" ", missing) : "")}");
                bodies.Add((look, EqModelSizes.Scale(code, def.HeightFeet)));
            }
        if (OS.GetEnvironment("CAMP_CHECK_EXPANSIONS_ONLY") != "pictures") return;
        var stage = new Node3D();
        app.AddChild(stage);
        stage.AddChild(new WorldEnvironment { Environment = new Godot.Environment { BackgroundMode = Godot.Environment.BGMode.Color, BackgroundColor = new Color("33405a"), AmbientLightSource = Godot.Environment.AmbientSource.Color, AmbientLightColor = Colors.White, AmbientLightEnergy = 1f } });
        var camera = new Camera3D { Fov = 40f, Current = true };
        stage.AddChild(camera);
        camera.LookAtFromPosition(new Vector3(9f, 1.6f, 0f), new Vector3(0f, 1.1f, 0f), Vector3.Up);
        var actors = bodies.Select((b, i) =>
        {
            var actor = (Node3D)b.Look.Copy();
            stage.AddChild(actor);
            actor.Scale = Vector3.One * b.Scale;
            actor.Position = new Vector3(0f, 3.12f * b.Scale, (i - 2) * 1.8f);
            return actor;
        }).ToList();
        foreach (string clip in new[] { "p01", "l02", "c05", "t04" })
        {
            foreach (var player in actors.SelectMany(a => NearMobTemplate.FindAll<AnimationPlayer>(a)))
                if (player.HasAnimation(clip)) { player.Play(clip); player.Seek(.2, true); }
            await capture("expansions-bodies-" + clip, .15);
        }
        stage.QueueFree();
    }

    /// <summary>Sunset Home belonged to EverQuest's own staff, and the Plane of War never opened.</summary>
    private static readonly HashSet<string> NoWay = ["cshome", "powar"];

    private static void CheckTravel(Action<bool, string> check, int open)
    {
        var ways = new Dictionary<string, HashSet<string>>();
        void Way(string from, string to) { if (ZoneExits.Knows(from) && ZoneExits.IsOpen(from, to)) (ways.TryGetValue(from, out var all) ? all : ways[from] = []).Add(to); }
        foreach (string zone in ZoneExits.Zones)
        {
            foreach (var exit in ZoneExits.Of(zone).Values) Way(zone, exit.To);
            foreach (var door in ZoneDoorData.Load(zone).Where(d => d.Present && d.Usable && d.To != null)) Way(zone, door.To!.Zone);
        }
        // Some lines have their target in the client's own files, which this check does not have.
        foreach (string[] row in Godot.FileAccess.GetFileAsString("res://docs/research/zone-lines/zone-lines.tsv").Split('\n').Select(l => l.Split('\t')))
            if (row.Length > 5 && row[2] == "own" && ZoneExits.Knows(row[5])) Way(CampCheck.Shared.JoinedZones.Now(row[1]), CampCheck.Shared.JoinedZones.Now(row[5]));
        foreach (var boat in Sailings.All)
            foreach (var leg in boat.Legs) if (Sailings.Sails(boat, leg.Zone)) Way(leg.Zone, boat.After(leg).Zone);
        foreach (var portal in ZoneExits.Portals) Way(portal.Zone, portal.To.To);
        foreach (var spell in ZoneExits.Spells.Where(s => s.At != null && Expansions.Has(s.Era))) Way("gfaydark", spell.At!.To);
        var reached = new HashSet<string> { "gfaydark" };
        var next = new Queue<string>(reached);
        while (next.TryDequeue(out string? zone))
            foreach (string to in ways.GetValueOrDefault(zone) ?? []) if (reached.Add(to)) next.Enqueue(to);
        var wanted = ZoneExits.Zones.Where(z => ZoneExits.Era(z) <= open).ToList();
        // A joined zone on trial stands beside its old zones, and nothing leads there on purpose.
        var missed = wanted.Where(z => !reached.Contains(z) && !NoWay.Contains(z) && JoinedZones.Find(z) is not { Trial: true }).ToList();
        check(missed.Count == 0, $"{Expansions.Describe(open)}: {reached.Count} of {wanted.Count} zones can be reached{(missed.Count > 0 ? ", not " + string.Join(", ", missed) : "")}");
        check(reached.All(z => ZoneExits.Era(z) <= open), "and none of a later expansion");
        check(AbilityDatabase.ForClass("WIZARD").Where(a => a.Destination != null).All(a => ZoneExits.Era(a.Destination!.Zone) <= open), "nor by a wizard's spells");
    }

    private static async Task CheckPageAsync(Action<bool, string> check)
    {
        int chosen = -1, ruled = -1;
        string written = "";
        using var page = new HostPage(() => "{\"open\":" + chosen + "}", new()
        {
            ["/open"] = (n => n == Expansions.Clean(n), "No.", open => chosen = open),
            ["/killing"] = (n => n is >= 0 and <= 2, "No.", rule => ruled = rule),
        }, new() { ["/password"] = (ServerStore.WhyNotJoinPassword, text => written = text) }, null, () => "{\"players\":[]}", line => "Did " + line);
        if (!page.Start(38211)) { check(false, "the settings page opens"); return; }
        using var client = new System.Net.Http.HttpClient(new System.Net.Http.SocketsHttpHandler { UseProxy = false }) { Timeout = TimeSpan.FromSeconds(10) };
        string site = page.Address.TrimEnd('/');
        async Task<(HttpStatusCode Status, string Text)> Ask(System.Net.Http.HttpMethod method, string path, string? body = null, string? origin = null, string? host = null)
        {
            using var request = new System.Net.Http.HttpRequestMessage(method, site + path);
            if (body != null) request.Content = new System.Net.Http.StringContent(body, Encoding.UTF8);
            if (origin != null) request.Headers.Add("Origin", origin);
            if (host != null) request.Headers.Host = host;
            using var answer = await client.SendAsync(request);
            return (answer.StatusCode, await answer.Content.ReadAsStringAsync());
        }
        var get = System.Net.Http.HttpMethod.Get;
        var post = System.Net.Http.HttpMethod.Post;
        check((await Ask(get, "/")).Text.Contains("checkbox"), "the settings page opens");
        check((await Ask(get, "/state")).Text == "{\"open\":-1}", "and shows what is open");
        check((await Ask(post, "/open", "2", site)) is { Status: HttpStatusCode.OK, Text: "{\"open\":2}" } && chosen == 2, "a checkbox opens an expansion");
        check((await Ask(post, "/open", "3")).Status == HttpStatusCode.Forbidden && (await Ask(post, "/open", "3", "https://example.com")).Status == HttpStatusCode.Forbidden && chosen == 2, "another site cannot");
        check((await Ask(get, "/state", host: "example.com")).Status == HttpStatusCode.Forbidden, "nor under another name");
        check((await Ask(post, "/open", "9", site)).Status == HttpStatusCode.BadRequest && (await Ask(post, "/open", "x", site)).Status == HttpStatusCode.BadRequest && chosen == 2, "nonsense is refused");
        check((await Ask(post, "/killing", "2", site)).Status == HttpStatusCode.OK && ruled == 2 && chosen == 2 && (await Ask(post, "/killing", "3", site)).Status == HttpStatusCode.BadRequest && (await Ask(post, "/killing", "0")).Status == HttpStatusCode.Forbidden && ruled == 2, "the rule for player killing is set the same way");
        check((await Ask(post, "/password", "\" open sesame \"", site)).Status == HttpStatusCode.OK && written == "open sesame" && (await Ask(post, "/password", "\"abc\"", site)).Status == HttpStatusCode.BadRequest
            && (await Ask(post, "/password", "5", site)).Status == HttpStatusCode.BadRequest && (await Ask(post, "/password", "\"\"")).Status == HttpStatusCode.Forbidden && written == "open sesame", "the server's password is set there too");
        check((await Ask(get, "/panel")).Text == "{\"players\":[]}" && (await Ask(post, "/command", "\"who\"", site)) is { Status: HttpStatusCode.OK, Text: "Did who" }, "the control panel sees the players and gets the answer of a command");
        check((await Ask(post, "/command", "\"who\"")).Status == HttpStatusCode.Forbidden && (await Ask(post, "/command", "\"who\\nstop\"", site)).Status == HttpStatusCode.BadRequest, "another site cannot send one, and nobody can hide a second one in it");
        check(GameServer.Discreet("password Anna open sesame") == "password Anna ***" && GameServer.Discreet("/serverpassword blue") == "serverpassword ***" && GameServer.Discreet("kick Anna") == "kick Anna", "passwords stay out of the log");
        var newcomers = new Newcomers();
        const string outside = "203.0.113.5";
        check(Enumerable.Range(0, Newcomers.Each).All(_ => newcomers.Admit(outside, 0) == null) && newcomers.Admit(outside, 1) != null && newcomers.Admit("203.0.113.6", 1) == null, "one address makes only a few accounts a day");
        check(Enumerable.Range(0, Newcomers.All - Newcomers.Each - 1).All(_ => newcomers.Admit("192.168.1.20", 2) == null) && newcomers.Admit("192.168.1.20", 3) != null && newcomers.Admit(outside, 90_000) == null, "at home there may be more, up to the limit for all, and the next day it goes on");
        check((await Ask(get, "/server.json")).Status == HttpStatusCode.NotFound, "and nothing else is served");
    }
}
