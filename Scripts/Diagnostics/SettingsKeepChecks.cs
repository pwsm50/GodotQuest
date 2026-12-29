using System.Reflection;
using CampCheck.Game;
using CampCheck.Game.Content;
using CampCheck.Net;
using CampCheck.Shared;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// No setting changes unless the player changes it: not in another zone, however they get there, not by dying and not by logging out.
/// CAMP_CHECK_SELECT_ONLY=settings alone, CAMP_CHECK_ONLINE_ONLY=settings on a server. The character is in the world already.
/// Every property of <see cref="GameSettings"/> is found by itself, and so is everything in <see cref="KeptChoices"/>, so a new one is checked
/// without a line in here.
/// </summary>
internal static class SettingsKeepChecks
{
    internal static async Task Run(CampCheckApp app, Action<bool, string> check, Func<Func<bool>, string, Task> until, Func<double, Task> wait, Action enter)
    {
        GameplaySession Game() => app.World!.Gameplay!;
        async Task In(string zone)
        {
            await until(() => app.World is { Gameplay: not null } w && w.ZoneCode == zone && !app.Passing && !app.Entering && !app.ChangingForTest && app.LoadingForTest == null && w.Gameplay.Character.IsAlive, "the way to " + zone);
            await wait(.6);
        }
        string? places = FloatingPanel.TestFolder;
        FloatingPanel.TestFolder = Directory.CreateTempSubdirectory("camp-kept-").FullName;
        try { await Everywhere(); }
        finally
        {
            Directory.Delete(FloatingPanel.TestFolder, true);
            FloatingPanel.TestFolder = places;
        }

        async Task Everywhere()
        {
        string home = app.World!.ZoneCode, cache = app.World.CacheRoot;
        string away = new[] { "butcher", "gfaydark" }.First(z => z != home && CacheLayout.IsCacheCurrent(cache, z));

        var usual = State(new GameSettings(false));
        var stuck = Scramble(Game().Settings);
        check(stuck.Count == 0, $"every setting can be changed{(stuck.Count > 0 ? ", but not " + string.Join(", ", stuck) : "")}");
        Game().Settings.Save();
        Game().Settings.Apply();
        KeyBindings.Bind(GameAction.Journal, 1, new KeyChord(Key.F12));
        Game().Settings.Save();
        await wait(.2);
        var wanted = State(Game().Settings);
        var chosen = new SortedDictionary<string, string>();
        Choose(Game().Online == null ? 11 : 12);
        var same = wanted.Where(w => usual[w.Key] == w.Value).Select(w => w.Key).ToList();
        check(same.Count == 0, $"{wanted.Count} settings differ from their usual values{(same.Count > 0 ? ", but not " + string.Join(", ", same) : "")}");
        Same("at first");

        void Same(string how)
        {
            Compare("in the game", State(Game().Settings));
            Compare("in the file", State(new GameSettings()));
            check(KeyBindings.Get(GameAction.Journal, 1).Key == Key.F12, $"{how}: the keys");
            var settings = Game().Settings;
            var player = app.World!.Player!;
            var rig = app.World.CameraRig;
            check(rig.DistanceBehind == settings.CameraDistance && rig.FirstPerson == settings.FirstPerson && rig.Camera.Far == settings.ViewDistanceMeters && rig.RecenterOnForward == settings.RecenterOnForward,
                $"{how}: the camera, {rig.DistanceBehind:0.0} m behind, first person {rig.FirstPerson}, sees {rig.Camera.Far:0} m");
            check(Game().Chat.TextSize == settings.ChatTextSize && Game().Actors.AnimationMeters == settings.AnimationDistanceMeters && UI.Skin.Current?.Id == settings.Theme && Gauge.Look == settings.BarLook, $"{how}: chat, creatures and windows look as chosen");
            check(player.TurnRadius == int.Parse(wanted["TurnRadius"]), $"{how}: the player turns with radius {player.TurnRadius}, set was {wanted["TurnRadius"]}");
            var kept = Choices(Game(), app.World!.Hud).SelectMany(k => k.All.Select(c => (Name: $"{k.Window}: {c.Key}", Value: c.Get()))).ToDictionary(c => c.Name, c => c.Value);
            var lost = chosen.Where(c => kept.GetValueOrDefault(c.Key) != c.Value).Select(c => $"{c.Key} {kept.GetValueOrDefault(c.Key, "missing")} instead of {c.Value}").ToList();
            check(lost.Count == 0, $"{how}: all {chosen.Count} tabs, filters and orders of windows{(lost.Count > 0 ? ": " + string.Join(", ", lost) : "")}");
            void Compare(string where, SortedDictionary<string, string> now)
            {
                var other = wanted.Where(w => now[w.Key] != w.Value).Select(w => $"{w.Key} {now[w.Key]} instead of {w.Value}").ToList();
                check(other.Count == 0, $"{how}: all {wanted.Count} settings {where}{(other.Count > 0 ? ": " + string.Join(", ", other) : "")}");
            }
        }

        // Picks something else in every window there is.
        void Choose(int least)
        {
            var all = Choices(Game(), app.World!.Hud);
            foreach (var window in all)
            {
                foreach (var choice in window.All)
                {
                    string before = choice.Get();
                    foreach (string other in choice.Others().Where(o => o != before))
                    {
                        choice.Set(other);
                        if (choice.Get() != before) break;
                    }
                    check(choice.Get() != before, $"{window.Window}: {choice.Key} can be changed, from '{before}' to '{choice.Get()}'");
                    chosen[$"{window.Window}: {choice.Key}"] = choice.Get();
                }
                window.Keep();
            }
            check(all.Count >= least, $"{all.Count} windows with choices: {string.Join(", ", all.Select(w => w.Window))}");
        }

        CampCheckApp.AheadInChecks = CampCheckApp.WormholeInChecks = true;
        async Task Near(string to)
        {
            app.World!.Player!.TeleportTo(AheadChecks.Off(app.World, to, 20));
            await until(() => app.AheadReady, to + " to be loaded ahead");
        }
        async Task Cross(string to)
        {
            var world = app.World!;
            var exit = world.Regions!.LineNear(world.Player!.GlobalPosition + Vector3.Up * .8f, 60, e => e.To == to)!.Value.Exit;
            var at = world.Regions.ToServer(world.Player.GlobalPosition);
            world.Gameplay!.Travel(exit.From(at.X, at.Y, at.Z, 0), onFoot: true);
            await In(to);
        }

        // A zone that was loaded and not entered, then over the line.
        await Near(away);
        app.World.Player!.TeleportTo(AheadChecks.Off(app.World, away, 180));
        await until(() => app.AheadForTest == null, "it to go");
        await wait(1.5);
        await Near(away);
        await Cross(away);
        Same("over a line after turning back once");
        await wait(1.5);
        await Near(home);
        await Cross(home);
        Same("back over the line");

        CampCheckApp.AheadInChecks = CampCheckApp.WormholeInChecks = false;
        await app.TravelAsync(app.World!, away, null);
        await In(away);
        Same("behind the loading screen");
        CampCheckApp.WormholeInChecks = true;
        app.TakePortForTest(new Port(home, null, 0f));
        await In(home);
        Same("by teleport");

        var was = app.World;
        Game().Character.TakeDamage(10_000_000);
        await until(() => !Game().Character.IsAlive || app.World != was, "death");
        await until(() => app.World is { Gameplay.Character.IsAlive: true } && !app.Passing && !app.Entering, "life after it");
        await wait(.6);
        Same("after dying");

        await Relog();
        Same("after logging out and in");
        if (Game().Online != null) return;

        // Debug mode, which there is not on a server.
        Game().Escape.SetDebugEnabled(true);
        Game().DebugTools!.SetProtection(true, true);
        Choose(12);
        await wait(.3);
        await Relog();
        Same("in debug mode, after logging out and in");
        check(Game() is { Character.DebugUnkillable: true, DebugTools.ProtectSpawns: true }, "in debug mode, after logging out and in: both protections");
        Game().Escape.SetDebugEnabled(false);

        async Task Relog()
        {
            Game().Escape.CampToRoster();
            await until(() => app.SelectReady && app.World == null, "character select");
            enter();
            await until(() => app.World?.Gameplay != null && !app.Entering, "the game again");
            await wait(.4);
        }
        }
    }

    /// <summary>Every window's choices, found by looking through all nodes of the game.</summary>
    private static List<KeptChoices> Choices(GameplaySession game, Node hud)
    {
        game.AddAllWaiting();
        if (game.ItemPanels.All.Count == 0) game.ItemPanels.Open(new(game.Character, Game.Items.ItemDatabase.All.First(i => i.InWorld), null, []));
        var all = new List<KeptChoices>();
        Look(game);
        Look(hud);
        return all.DistinctBy(k => k.Window).ToList();
        void Look(Node node)
        {
            for (var type = node.GetType(); type != null && type.Assembly == typeof(KeptChoices).Assembly; type = type.BaseType)
                foreach (var field in type.GetFields(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.DeclaredOnly).Where(f => f.FieldType == typeof(KeptChoices)))
                    if (field.GetValue(node) is KeptChoices kept) all.Add(kept);
            foreach (var child in node.GetChildren()) Look(child);
        }
    }

    // ------------------------------------------------------------------------------------------------ any setting there is

    private static IEnumerable<PropertyInfo> Of(Type type) => type.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).Where(p => p.GetIndexParameters().Length == 0 && !(type == typeof(GameSettings) && p.Name == nameof(GameSettings.Version)));

    private static string Text(object? value) => value switch
    {
        null => "none",
        WorldEffects or GameSettings.MarkerStyle => string.Join(" ", Of(value.GetType()).Where(p => p.CanWrite).Select(p => $"{p.Name}={Text(p.GetValue(value))}")
            .Concat(value.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public).Select(f => $"{f.Name}={Text(f.GetValue(value))}"))),
        Color c => c.ToHtml(),
        IFormattable f => f.ToString(null, System.Globalization.CultureInfo.InvariantCulture),
        _ => value.ToString() ?? "",
    };

    private static SortedDictionary<string, string> State(GameSettings settings)
    {
        var all = new SortedDictionary<string, string>();
        foreach (var p in Of(typeof(GameSettings))) all[p.Name] = Text(p.GetValue(settings));
        foreach (var kind in Enum.GetValues<Question>()) all["Ask " + kind] = Text(settings.Asks(kind));
        return all;
    }

    /// <summary>Gives every setting another value. Returns the ones that did not take it.</summary>
    private static List<string> Scramble(GameSettings settings)
    {
        var stuck = new List<string>();
        foreach (var kind in Enum.GetValues<Question>()) settings.SetAsks(kind, !settings.Asks(kind));
        // This one is a question too, see above.
        foreach (var p in Of(typeof(GameSettings)).Where(p => p.Name != nameof(GameSettings.ConfirmDrop)))
        {
            object? value = p.GetValue(settings);
            string before = Text(value);
            if (value is GameSettings.MarkerStyle style)
                foreach (var f in value.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public)) f.SetValue(style, Others(f.GetValue(style)!).First());
            else if (value is WorldEffects effects)
            {
                object other = effects;
                foreach (var e in Of(typeof(WorldEffects)).Where(e => e.CanWrite)) e.SetValue(other, Others(e.GetValue(other)!).First());
                p.SetValue(settings, other);
            }
            else
                foreach (object other in Others(value!))
                {
                    p.SetValue(settings, other);
                    if (Text(p.GetValue(settings)) != before) break;
                }
            if (Text(p.GetValue(settings)) == before) stuck.Add(p.Name);
        }
        return stuck;
    }

    private static object[] Others(object value) => value switch
    {
        bool b => [!b],
        int i => [i + 5, i - 5],
        float f => [f + 10f, f - 10f],
        Color => [new Color("3366cc")],
        Enum e => Enum.GetValues(e.GetType()).Cast<object>().Where(o => !o.Equals(e)).ToArray(),
        _ => throw new NotSupportedException($"A setting of the kind {value.GetType().Name} needs a line here."),
    };
}
