using System.Diagnostics;
using System.Globalization;
using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Net;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// A second player whom somebody steers with lines in a file, for company on a real server. It plays by the rules of every other
/// game: it logs in through the common login, walks every step, and has no debug tools. docs/reference/online.md, A visitor.
/// CAMP_CHECK_VISITOR is "account;character;class", CAMP_CHECK_VISITOR_PASSWORD the password. The folder is CAMPCHECK_USER_FOLDER.
/// </summary>
internal static class Visitor
{
    /// <summary>Kelethin has no railings. A fall from here on hurts.</summary>
    private const float DeepestStep = 2.5f;

    internal static async Task<int> RunAsync(CampCheckApp app, Func<Task> select)
    {
        string[] told = OS.GetEnvironment("CAMP_CHECK_VISITOR").Split(';');
        var (account, name, profession, folder) = (told[0], told[1], Enum.Parse<ClassId>(told[2], true), UserFolder.Root);
        string orders = Path.Combine(folder, "orders.txt"), state = Path.Combine(folder, "state.txt");
        // A new character starts as a player's does, not with everything of its level.
        Training.FullKits = false;
        Engine.MaxFps = 30;
        void Note(string text) => GD.Print($"VISITOR {DateTime.Now:HH:mm:ss} {text}");
        async Task Frame() => await app.ToSignal(app.GetTree(), SceneTree.SignalName.ProcessFrame);
        async Task Until(Func<bool> done, string what, double seconds)
        {
            for (var clock = Stopwatch.StartNew(); !done(); await Frame())
                if (clock.Elapsed.TotalSeconds > seconds) throw new TimeoutException($"no {what}. {app.LoginPage?.Status}");
        }
        bool InWorld() => app.World?.Gameplay is { } g && GodotObject.IsInstanceValid(g) && g.Online is { Connected: true } && !app.Entering && app.Reconnecting == null && app.World.Player != null;
        static Vector3 At(SpawnedNpc npc) => new(npc.WorldX, npc.WorldY, npc.WorldZ);
        static string F(float v) => v.ToString("0.0", CultureInfo.InvariantCulture);

        async Task Enter()
        {
            await Until(() => app.AtFront && app.LoginPage != null, "login page", 60);
            string made = Path.Combine(folder, "account-made");
            app.LoginPage!.Use("*", account, OS.GetEnvironment("CAMP_CHECK_VISITOR_PASSWORD"), "");
            app.LoginPage.Submit(!File.Exists(made));
            await Until(() => LoginSession.Current != null || app.LoginPage is { Status: not ("Connecting…" or "") }, "answer from the login", 30);
            if (LoginSession.Current is not { } session) throw new InvalidOperationException("The login said: " + app.LoginPage?.Status);
            File.WriteAllText(made, "");
            Note($"logged in as {session.Account}, servers: {string.Join(", ", session.Servers.Select(s => s.Name))}");
            await app.ToSignal(app.GetTree().CreateTimer(2), SceneTreeTimer.SignalName.Timeout);
            app.LoginPage!.Submit(false);
            await Until(() => app.Online != null || app.LoginPage is { Status: not ("Connecting…" or "") }, "answer from the server", 40);
            if (app.Online == null) throw new InvalidOperationException("The server said: " + app.LoginPage?.Status);
            await Until(() => app.Menu != null && !app.AtFront && (app.Online!.Characters().Count == 0 ? app.Menu is { Select: null } : app.SelectReady && app.Menu is { Select: not null }), "characters on the server", 90);
            if (app.Online.Characters().Count == 0)
            {
                app.Menu!.ShowCreation();
                var draft = new CharacterDraft { Name = name, Race = RaceId.WoodElf, Class = profession, Gender = GenderId.Female, Deity = CharacterCreationRules.GetAvailableDeities(RaceId.WoodElf, profession)[0] };
                draft.SetBonus(StatId.Stamina, CharacterCreationRules.BonusAttributePoints);
                app.Menu.SetDraft(draft);
                await Until(() => app.SelectReady, "set of the new character", 60);
                if (!app.Menu.ConfirmDraftForTest()) throw new InvalidOperationException("The character was not accepted.");
            }
            else app.Menu!.FindChild("EnterWorld", true, false).EmitSignal(BaseButton.SignalName.Pressed);
            await Until(() => InWorld() || app.Online == null, "world", 180);
            if (app.Online == null) throw new InvalidOperationException("The connection ended on the way into the world.");
            Note($"{name} is on {app.Online.Server.Name} in {app.World!.ZoneCode}");
        }

        void Halt() { if (app.World?.Player is { } p) p.Following = null; }

        // A new order ends the one before.
        int order = 0;
        async Task<bool> Walk(Func<Vector3?> goal, float gap, int mine)
        {
            float stuck = 0f;
            Vector3 stuckAt = Vector3.Zero;
            for (var clock = Stopwatch.StartNew(); mine == order && InWorld() && clock.Elapsed.TotalSeconds < 240;)
            {
                var player = app.World!.Player!;
                if (goal() is not { } to) { Halt(); Note("nobody there"); return false; }
                if (player.GlobalPosition.DistanceTo(to) <= gap) { Halt(); return true; }
                if (app.World.Paths is not { } paths) { Note("this zone has no ways"); return false; }
                var way = paths.Chase(player.GlobalPosition, to, false);
                await Until(() => way.IsKnown || !InWorld(), "way", 60);
                if (!InWorld() || mine != order) return false;
                int deep = Enumerable.Range(1, Math.Max(0, way.Steps.Length - 1)).FirstOrDefault(i => way.Steps[i - 1].Y - way.Steps[i].Y > DeepestStep);
                if (deep > 0) { Halt(); Note($"the way jumps {F(way.Steps[deep - 1].Y - way.Steps[deep].Y)} m down at {F(way.Steps[deep].X)} {F(way.Steps[deep].Y)} {F(way.Steps[deep].Z)}, not taken"); return false; }
                if (way.Steps.Length < 2) { Halt(); Note("no way: " + way.Why); return false; }
                foreach (var step in way.Steps)
                {
                    for (; mine == order && InWorld(); await Frame())
                    {
                        Vector3 here = player.GlobalPosition, level = new(step.X - here.X, 0, step.Z - here.Z);
                        if (level.Length() < .5f) break;
                        player.Following = new(level.Normalized(), 0);
                        if (here.DistanceTo(stuckAt) > .7f) (stuck, stuckAt) = (0f, here);
                        else if ((stuck += (float)app.GetProcessDeltaTime()) > 4f) { Halt(); Note($"stuck at {F(here.X)} {F(here.Y)} {F(here.Z)}"); return false; }
                    }
                    if (mine != order || !InWorld()) { return false; }
                    // The goal has moved: a new way.
                    if (goal() is not { } now || now.DistanceTo(way.Goal) > 3f || player.GlobalPosition.DistanceTo(now) <= gap) break;
                }
                if (goal() is { } still && still.DistanceTo(way.Goal) <= 3f && player.GlobalPosition.DistanceTo(still) > gap) { Halt(); Note(way.Arrives ? "at the end of the way" : "as close as the way leads: " + way.Why); return way.Arrives; }
            }
            if (mine == order) Halt();
            return false;
        }
        SpawnedNpc? Find(string who) => app.World!.Gameplay!.OtherPlayers.Concat(app.World.Gameplay.Content.Npcs.Where(n => n.IsAlive))
            .Where(n => n.Name.Contains(who, StringComparison.OrdinalIgnoreCase)).OrderBy(n => At(n).DistanceTo(app.World.Player!.GlobalPosition)).FirstOrDefault();
        async Task Do(string line, int mine)
        {
            var (game, player) = (app.World!.Gameplay!, app.World.Player!);
            if (line.StartsWith('/')) { game.ChatInput(line); return; }
            string[] words = line.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
            string rest = words.Length > 1 ? words[1].Trim() : "";
            switch (words[0])
            {
                case "stop": Halt(); return;
                case "accept" or "deny":
                    if (!game.Invitation.Visible) { Note("no invitation is open"); return; }
                    (words[0] == "accept" ? game.Invitation.JoinForTest : game.Invitation.DenyForTest).EmitSignal(BaseButton.SignalName.Pressed);
                    return;
                case "target": game.SelectTarget(Find(rest)); return;
                case "face": if (Find(rest) is { } seen) player.FaceDirection(At(seen) - player.GlobalPosition); return;
                case "jump":
                    player.SetTestInput(Vector2.Zero, true);
                    await app.ToSignal(app.GetTree().CreateTimer(.2), SceneTreeTimer.SignalName.Timeout);
                    if (GodotObject.IsInstanceValid(player)) player.ClearTestInput();
                    return;
                case "go":
                    var at = rest.Split(' ').Select(w => float.Parse(w, CultureInfo.InvariantCulture)).ToArray();
                    Note(await Walk(() => new Vector3(at[0], at[1], at[2]), 1f, mine) ? "arrived" : "did not arrive");
                    return;
                case "to":
                    if (Find(rest) is not { } friend) { Note("nobody called " + rest); return; }
                    Note(await Walk(() => friend.IsAlive ? At(friend) : null, 3f, mine) ? "with " + friend.Name : "did not get to " + friend.Name);
                    if (mine == order && InWorld()) app.World!.Player!.FaceDirection(At(friend) - app.World.Player.GlobalPosition);
                    return;
                case "fight":
                    if (Find(rest) is not { } foe || foe.Def.Kind != NpcKind.Mob) { Note("no creature called " + rest); return; }
                    game.SelectTarget(foe);
                    while (mine == order && InWorld() && foe.IsAlive && game.Character.IsAlive)
                    {
                        if (!await Walk(() => foe.IsAlive ? At(foe) : null, 2f, mine)) break;
                        if (!InWorld()) return;
                        player.FaceDirection(At(foe) - player.GlobalPosition);
                        if (!game.Combat.IsAutoAttacking) game.ToggleAutoAttack();
                        await app.ToSignal(app.GetTree().CreateTimer(.3), SceneTreeTimer.SignalName.Timeout);
                    }
                    if (InWorld() && game.Combat.IsAutoAttacking) game.ToggleAutoAttack();
                    Note($"the fight with {foe.Name} is over: {(foe.IsAlive ? "it lives" : "it is dead")}, own health {game.Character.Hp}");
                    return;
                default: Note("unknown order " + line); return;
            }
        }

        _ = select();
        try { await Enter(); }
        catch (Exception ex) { Note("could not enter. " + ex.Message); return 1; }
        int read = File.Exists(orders) ? File.ReadAllLines(orders).Length : 0;
        for (double next = 0; ; await Frame())
        {
            if (Time.GetTicksMsec() < next) continue;
            next = Time.GetTicksMsec() + 500;
            if (app.Online == null) { Note("the connection has ended"); return 1; }
            if (!InWorld()) continue;
            try
            {
                var (game, player) = (app.World!.Gameplay!, app.World.Player!);
                Vector3 here = player.GlobalPosition;
                string Line(SpawnedNpc n) => $"  {n.Name} [{n.Def.Level}] {F(At(n).X)} {F(At(n).Y)} {F(At(n).Z)}, {F(At(n).DistanceTo(here))} m";
                string text = $"{DateTime.Now:HH:mm:ss} {name}, level {game.Character.Level}, health {game.Character.Hp} of {game.Character.MaxHp}, {app.World.ZoneCode} {F(here.X)} {F(here.Y)} {F(here.Z)}\n{(game.Invitation.Visible ? game.Invitation.TitleForTest + ": accept or deny\n" : "")}{(game.Parties.Own is { } own ? "group: " + string.Join(", ", own.Members.Select(m => m.Name)) + "\n" : "")}players:\n"
                    + string.Join("\n", game.OtherPlayers.OrderBy(n => At(n).DistanceTo(here)).Select(Line)) + "\nnear:\n"
                    + string.Join("\n", game.Content.Npcs.Where(n => n.IsAlive).OrderBy(n => At(n).DistanceTo(here)).Take(15).Select(n => Line(n) + (n.Def.Kind == NpcKind.Mob ? ", creature" : ""))) + "\n";
                File.WriteAllText(state, text);
                if (!File.Exists(orders)) continue;
                using var reader = new StreamReader(new FileStream(orders, FileMode.Open, System.IO.FileAccess.Read, FileShare.ReadWrite));
                string[] lines = (await reader.ReadToEndAsync()).Split('\n');
                // The last piece has no end yet.
                for (; read < lines.Length - 1; read++)
                {
                    string line = lines[read].Trim().TrimStart('\uFEFF');
                    if (line == "") continue;
                    Note("> " + line);
                    if (line == "quit") { Halt(); app.SaveForTest(); app.Online.Flush(3); Note("leaves"); return 0; }
                    // Words and gestures go on beside a walk.
                    bool aside = line.StartsWith('/') || line.StartsWith("target") || line is "jump" or "accept" or "deny";
                    if (!aside) { order++; Halt(); }
                    _ = Obey(line, order);
                }
            }
            catch (IOException) { }
        }

        async Task Obey(string line, int mine)
        {
            try { await Do(line, mine); }
            catch (Exception ex) { Halt(); Note($"{line}: {ex.Message}"); }
        }
    }
}
