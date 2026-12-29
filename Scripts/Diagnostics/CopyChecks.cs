using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Content;
using CampCheck.Net;
using CampCheck.Shared;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Private copies of raids. CAMP_CHECK_FEEL_ONLY=copies with --self-test in a private world, CAMP_CHECK_ONLINE_ONLY=copies for two players on a
/// server. They need the real zones of the raids with their regions files, and run for every raid of RaidGates whose zone is prepared.
/// CAMP_CHECK_COPIES=nagafen,vox names the ones to look at.
/// </summary>
internal static class CopyChecks
{
    private static IEnumerable<RaidGate> Prepared(WorldSession world)
    {
        string[] only = OS.GetEnvironment("CAMP_CHECK_COPIES").Split(',', StringSplitOptions.RemoveEmptyEntries);
        return RaidGates.All.Where(g => (only.Length == 0 || only.Contains(g.Key)) && CacheLayout.IsCacheCurrent(world.CacheRoot, g.Zone) && CacheLayout.IsCacheCurrent(world.CacheRoot, g.Out.Zone));
    }

    private static IEnumerable<SpawnedNpc> Bosses(GameplaySession game, RaidGate gate) => game.Content.Npcs.Where(n => gate.Bosses.Contains(n.Def.NpcTypeId));
    private static Vector3 At(SpawnedNpc npc) => new(npc.WorldX, npc.WorldY, npc.WorldZ);

    internal static async Task<bool> Alone(CampCheckApp app)
    {
        bool passed = true;
        void Check(bool ok, string message)
        {
            GD.Print($"COPIES {(ok ? "ok" : "FAIL")}: {message}");
            passed &= ok;
        }
        async Task Wait(double seconds) => await app.ToSignal(app.GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);
        async Task Until(Func<bool> done, string what, double seconds)
        {
            ulong end = Time.GetTicksMsec() + (ulong)(seconds * 1000);
            while (!done())
            {
                if (Time.GetTicksMsec() > end) throw new TimeoutException("waited in vain for " + what + "; " + string.Join(" | ", app.World?.Gameplay?.Chat.Texts.TakeLast(6) ?? []));
                await app.ToSignal(app.GetTree(), SceneTree.SignalName.ProcessFrame);
            }
        }
        Rules(Check);
        foreach (var gate in Prepared(app.World!).ToList())
        {
            GD.Print($"COPIES -- {gate.Name}");
            GameplaySession Game() => app.World!.Gameplay!;
            async Task Arrive(string place) => await Until(() => app.World is { Gameplay: not null } w && w.Place == place && !app.Entering, "the way to " + place, 90);
            async Task Outside()
            {
                await app.TravelAsync(app.World!, gate.Out.Zone, gate.Out);
                await Arrive(gate.Out.Zone);
                Game().Character.DebugUnkillable = true;
                if (Game().Character.Level < 50) Game().Character.SetLevel(50);
                Game().Character.RestoreAll();
                await Wait(1);
            }
            async Task<string> Enter()
            {
                Game().AskForCopy(gate);
                await Until(() => app.World is { Gameplay: not null, Copy: not null } && !app.Entering, "the way into the copy", 90);
                await Wait(.5);
                return app.World!.Place;
            }
            await Outside();
            var feet = app.World!.Player!.GlobalPosition;
            Check(app.World.Landing(gate.Out) is var (spot, _) && feet.DistanceTo(spot) < 2.5f, $"there is ground in front of the entrance ({feet})");
            bool open = false;
            Check(Game().ComeToGate(gate, () => open = true) && Game().Gate.Visible && Game().Gate.TitleForTest == gate.Name, "the entrance asks where to: " + Game().Gate.DetailForTest);
            Game().Gate.OpenForTest.EmitSignal(BaseButton.SignalName.Pressed);
            Check(open && !Game().Gate.Visible, "the open world is as it always was");
            if (gate.Door != 0 && Game().Doors?.Find(gate.Door) is { } door)
            {
                Check(Game().UseDoor(door, feet) && Game().Gate.Visible, "a click on the real entrance asks as well");
                Game().Gate.Hide();
            }
            if (gate.Crystal != null) Check(Game().CrystalsForTest.Any(c => c.DistanceTo(feet) < 8f), "the crystal is in reach");
            if (!gate.Whole && gate.Door != 0)
            {
                app.World.Player.TeleportTo(app.World.Landing(gate.In)!.Value.At);
                Check(!Game().ComeToGate(gate, () => { }), "from behind it is only a way out");
                app.World.Player.TeleportTo(feet);
            }
            Game().ComeToGate(gate, null);
            app.World.Player.TeleportTo(feet + new Vector3(20, 0, 0));
            await Wait(.3);
            Check(!Game().Gate.Visible, "the question goes when the player does");
            app.World.Player.TeleportTo(feet);

            // With a group of test players.
            Game().ChatInput("/bot 3");
            await Until(() => Game().TestPlayers.Count() == 3, "test players", 20);
            Game().ComeToGate(gate, null);
            int before = Game().Content.Npcs.Count;
            Game().Gate.PrivateForTest.EmitSignal(BaseButton.SignalName.Pressed);
            await Until(() => app.World is { Gameplay: not null, Copy: not null } && !app.Entering, "the way into the copy", 90);
            string place = app.World!.Place;
            await Wait(1);
            Check(ZoneCopy.GateOf(place) == gate && app.World.ZoneCode == gate.Zone && app.World.Gate == gate, "a private copy is another place in the same zone: " + place);
            Check(gate.Whole || Game().Content.Npcs.All(n => gate.Bosses.Contains(n.Def.NpcTypeId)), $"only its bosses are there ({string.Join(", ", Game().Content.Npcs.Select(n => n.Name).Take(6))}, outside {before})");
            Check(gate.Bosses.All(b => Game().IsAliveHere(b)), "all of them live");
            Check(Game().TestPlayers.Count() == 3, "the test players came along");
            Game().ChatInput("/bot clear");
            var stands = app.World.Player!.GlobalPosition;
            Check(app.World.Landing(gate.In) is var (inside, _) && stands.DistanceTo(inside) < 2.5f, $"the player stands inside ({stands})");
            var near = Bosses(Game(), gate).MinBy(n => At(n).DistanceTo(stands))!;
            await Wait(5);
            Check(!gate.Bosses.Any(Game().FightsHere), $"nobody attacks, {near.Name} is {At(near).DistanceTo(stands):0} m away");
            if (gate.WakeUnits > 0)
            {
                // On its own ground and in its sight, whichever way that is.
                Vector3 On(float meters)
                {
                    for (int i = 0; i < 72; i++)
                    {
                        var at = At(near) + new Vector3(MathF.Cos(i * MathF.Tau / 72), 0, MathF.Sin(i * MathF.Tau / 72)) * meters;
                        at.Y = app.World!.ClosestFloor(at.X, at.Z, At(near).Y + 1f, 6f, float.NaN) + .1f;
                        if (float.IsFinite(at.Y) && Game().HasLineOfSight(near, at)) return at;
                    }
                    GD.Print($"COPIES      no ground in its sight at {meters:0} m");
                    return stands;
                }
                float line = gate.WakeUnits * .3048f;
                app.World.Player.TeleportTo(On(line + 3f));
                await Wait(3);
                Check(!gate.Bosses.Any(Game().FightsHere), $"nor {line + 3f:0} m from it");
                app.World.Player.TeleportTo(On(line - 4f));
                await Until(() => gate.Bosses.Any(Game().FightsHere), $"{near.Name} at {line - 4f:0} m, player at {app.World.Player.GlobalPosition}", 10);
                Check(true, $"but closer than {line:0} m it does");
            }

            // Death: outside again, and back into the same copy.
            Game().Character.DebugUnkillable = false;
            Game().Character.TakeDamage(1_000_000);
            await Until(() => app.World is { Gameplay: { } g, Copy: null } && g.Character.IsAlive && !app.Entering, "the bind point", 60);
            Check(Game().Graves.All.Any(c => c.Zone == place), "the corpse lies in the copy");
            Check(Game().Graves.All.All(c => !Game().IsHere(c)), "and not outside");
            await Outside();
            Check(await Enter() == place, "the entrance leads back into the same copy");
            Check(Game().Graves.All.Any(Game().IsHere), "where the corpse is");
            Check(gate.Bosses.All(Game().IsAliveHere) && !gate.Bosses.Any(Game().FightsHere) && Bosses(Game(), gate).All(n => Game().MobOf(n) is not { } m || m.Hp == m.MaxHp), "the bosses have calmed down");
            Game().Character.DebugUnkillable = true;

            // Victory.
            foreach (int boss in gate.Bosses)
            {
                var npc = Bosses(Game(), gate).First(n => n.IsAlive && n.Def.NpcTypeId == boss);
                app.World.Player!.TeleportTo(At(npc) + new Vector3(12, 1, 0));
                await Until(() => Game().MobOf(npc) != null, npc.Name, 10);
                Game().Combat.DebugKill(Game().MobOf(npc)!);
                await Until(() => !npc.IsAlive, "its end", 10);
            }
            Check(gate.Bosses.All(Game().RaidWaits.ContainsKey), "the character has to wait for the next time");
            Check(Game().Loot.Pending.Count > 0, "the loot is there");
            await Wait(1);
            Check(!gate.Bosses.Any(Game().IsAliveHere), "no boss comes back");
            var saved = CharacterSave.Read(CharacterSave.DirectoryPath).First(s => s.Draft.Name == Game().Character.Name);
            Check(saved.Zone == gate.Out.Zone || !ZoneCopy.Is(saved.Zone), "whoever logs out in there comes back outside");
            Check(Game().ComeToGate(gate, null), "the same entrance leads out");
            await Arrive(gate.Out.Zone);
            await Wait(1);
            Check(app.World!.Landing(gate.Out) is var (again, _) && app.World.Player!.GlobalPosition.DistanceTo(again) < 2.5f, $"back in front of it ({app.World.Player!.GlobalPosition})");
            Check(gate.Whole || Game().Content.Npcs.Count == before, "the open world is unchanged");
            Check(Game().Loot.Pending.Count == 0, "the loot of the copy is not here");
            Check(await Enter() == place && Game().Loot.Pending.Count > 0 && !gate.Bosses.Any(Game().IsAliveHere), "whoever forgot the loot can go back for it");
            Game().ComeToGate(gate, null);
            await Arrive(gate.Out.Zone);

            // Half an hour later.
            foreach (string file in Directory.GetFiles(WorldSave.DirectoryPath, place + ".json*")) File.SetLastWriteTimeUtc(file, DateTime.UtcNow.AddMinutes(-31));
            await app.TravelAsync(app.World!, gate.Zone == "soldungb" ? "permafrost" : "soldungb", null);
            await Wait(1);
            Check(!File.Exists(Path.Combine(WorldSave.DirectoryPath, place + ".json")), "a copy that nobody has been in for half an hour is gone");
            Check(Game().Graves.All.Any() && Game().Graves.All.All(c => !ZoneCopy.Is(c.Zone)), "its corpses are outside");
            await Outside();
            Check(Game().Graves.All.Where(Game().IsHere).Any(c => new Vector3(c.X, c.Y, c.Z).DistanceTo(app.World!.Player!.GlobalPosition) < 6f), "in front of the entrance");
            foreach (var c in Game().Graves.All.ToList()) Game().Graves.Remove(c);
            Game().AskForCopy(gate);
            await Wait(1);
            Check(app.World!.Copy == null && Game().Chat.Texts.TakeLast(4).Any(t => t.Contains("3 days") || t.Contains("2 days")), "and nobody fights it twice in three days: " + Game().Chat.Texts.Last());
            foreach (int boss in gate.Bosses) Game().RaidWaits.Remove(boss);
            Check(await Enter() != place && gate.Bosses.All(Game().IsAliveHere), "after the wait there is a new one");
        }
        return passed;
    }

    private static void Rules(Action<bool, string> check)
    {
        foreach (var gate in RaidGates.All)
        {
            string place = ZoneCopy.Make(gate);
            check(ZoneCopy.Is(place) && ZoneCopy.CodeOf(place) == gate.Zone && ZoneCopy.GateOf(place) == gate && ZoneCopy.Make(gate) != place && Math.Abs((DateTimeOffset.UtcNow - ZoneCopy.MadeAt(place)).TotalSeconds) < 5, $"{place} tells what it is");
            check(place.IndexOfAny(Path.GetInvalidFileNameChars()) < 0, "and can be a file");
            long now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            check(RaidCopies.WhyNotOpen(gate, gate.Bosses.ToDictionary(b => b, _ => now + 3_600_000)) != null && RaidCopies.WhyNotOpen(gate, gate.Bosses.ToDictionary(b => b, _ => now - 1)) == null
                && RaidCopies.WhyNotOpen(gate, null) == null && (gate.Bosses.Length < 2 || RaidCopies.WhyNotOpen(gate, new Dictionary<int, long> { [gate.Bosses[0]] = now + 3_600_000 }) == null), "whoever has to wait for everything in it cannot open it");
        }
        check(!ZoneCopy.Is("soldungb") && ZoneCopy.CodeOf("soldungb") == "soldungb" && ZoneCopy.GateOf("soldungb") == null, "a zone is no copy");
    }

    /// <summary>The server closes an empty copy after CAMPCHECK_COPY_SECONDS here.</summary>
    internal static async Task Online(CampCheckApp app, OnlineClient friend, string character, PlayerLook look, Action<string> tell, Func<string, bool> said, Action<bool, string> check, Func<Func<bool>, string, double, Task> until, Func<double, Task> wait)
    {
        var gate = Prepared(app.World!).First();
        GameplaySession Game() => app.World!.Gameplay!;
        (string Place, string Why)? answer = null;
        string gone = "", offer = "";
        Dictionary<int, long> waits = [];
        friend.Copied += (kind, r) =>
        {
            if (kind == Msg.CopyOpen) answer = (r.ReadString(), r.ReadString());
            else if (kind == Msg.CopyGone) gone = r.ReadString();
            else if (kind == Msg.RaidWaits) waits = Enumerable.Range(0, r.ReadUInt16()).Select(_ => (r.ReadInt32(), r.ReadInt64())).ToDictionary(w => w.Item1, w => w.Item2);
        };
        friend.Partied += (kind, r) => { if (kind == Msg.PartyOffer) offer = r.ReadString(); };
        async Task<(string Place, string Why)> Ask()
        {
            answer = null;
            friend.Tell(Msg.CopyAsk, w => w.Write(gate.Key));
            await until(() => answer != null, "the server's answer", 10);
            return answer!.Value;
        }
        async Task Arrive(Func<WorldSession, bool> there, string what)
        {
            await until(() => app.World is { Gameplay: not null } w && there(w) && !app.Entering, what, 90);
            await until(() => Game().IsShared && Game().HasCreatures, "the server's creatures", 60);
            Game().Character.DebugUnkillable = true;
        }
        async Task Outside()
        {
            await app.TravelAsync(app.World!, gate.Out.Zone, gate.Out);
            await Arrive(w => w.Place == gate.Out.Zone, "the zone outside");
        }

        check((await Ask()).Why.Contains("not at that entrance"), "nobody opens a raid from somewhere else");
        await Outside();
        Game().Character.SetLevel(50);
        Game().Character.RestoreAll();
        check(await friend.EnterAsync(character, gate.Out.Zone, look, Game().MoveNow()) == null, "the friend comes to the entrance");
        await until(() => Game().OtherPlayers.Any(), "the two to see each other", 10);
        Game().BindHere();
        int before = Game().Content.Npcs.Count(n => n.IsAlive);

        Game().ComeToGate(gate, null);
        check(Game().Gate.DetailForTest.Contains("you alone"), Game().Gate.DetailForTest);
        Game().Gate.PrivateForTest.EmitSignal(BaseButton.SignalName.Pressed);
        await Arrive(w => w.Copy != null, "the copy");
        string place = app.World!.Place;
        check(ZoneCopy.GateOf(place) == gate, "the server opens a copy: " + place);
        check(gate.Whole || Game().Content.Npcs.Where(n => n.IsAlive).All(n => gate.Bosses.Contains(n.Def.NpcTypeId)), $"only the bosses are in it, {before} creatures outside");
        check(gate.Bosses.All(Game().IsAliveHere), "alive");
        check(!Game().OtherPlayers.Any(), "the friend outside is not seen inside");
        check(await friend.EnterAsync(character, place, look, Game().MoveNow()) == RaidCopies.Gone, "a stranger who knows its name does not get in");
        check(await friend.EnterAsync(character, gate.Out.Zone, look, Game().MoveNow()) == null, "but goes on outside");
        var own = await Ask();
        check(own.Why == "" && own.Place != place, "without a group they get a copy of their own: " + own.Place);

        // As a group they come to the same one.
        Game().ChatInput("/invite " + look.Name);
        await until(() => offer != "", "the invitation", 5);
        friend.Tell(Msg.PartyAnswer, w => w.Write(true));
        await until(() => Game().Parties.Own?.Members.Count == 2, "the group", 5);
        check((await Ask()).Place == place, "a friend of the group is led into the same copy");
        // It loads for a moment.
        await wait(1);
        Vector3 inside = app.World.Player!.GlobalPosition;
        check(await friend.EnterAsync(character, place, look, Game().MoveNow()) == null, "and gets in");
        await until(() => Game().OtherPlayers.Any(), "the friend in the copy", 10);
        check(true, "the two see each other");
        await wait(4);
        check(!gate.Bosses.Any(Game().FightsHere), "nobody is attacked at the entrance");

        // The player dies in there. The friend stays, so that the copy does.
        var boss = Bosses(Game(), gate).First(n => n.IsAlive);
        Vector3 start = At(boss);
        Game().Character.DebugUnkillable = false;
        Game().Character.TakeDamage(1_000_000);
        await until(() => app.World is { Gameplay: { } g, Copy: null } && g.Character.IsAlive && !app.Entering, "the bind point", 60);
        await Outside();
        check(Game().Graves.All.Any(c => c.Zone == place), "the corpse stays in the copy");
        Game().AskForCopy(gate);
        await Arrive(w => w.Copy != null, "the copy again");
        check(app.World!.Place == place && Game().Graves.All.Any(Game().IsHere), "the entrance leads back to it");

        // Within the line, the boss attacks, and everybody who is there has to wait afterwards.
        boss = Bosses(Game(), gate).First(n => n.IsAlive && n.Def.NpcTypeId == boss.Def.NpcTypeId);
        app.World.Player!.TeleportTo(start + new Vector3(12, 1, 0));
        await until(() => Game().FightsHere(boss.Def.NpcTypeId), boss.Name + " to attack", 15);
        await wait(2);
        foreach (int type in gate.Bosses)
        {
            var npc = Bosses(Game(), gate).First(n => n.IsAlive && n.Def.NpcTypeId == type);
            await until(() => Game().MobOf(npc) != null, npc.Name, 10);
            Game().Combat.DebugKill(Game().MobOf(npc)!);
            await until(() => !npc.IsAlive, "its end", 10);
        }
        await until(() => gate.Bosses.All(b => Game().RaidWaits.ContainsKey(b) && waits.ContainsKey(b)), "word of the wait to both", 10);
        double hours = (waits[gate.Bosses[0]] - DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()) / 3_600_000.0;
        check(hours is > 71.9 and <= 72, $"both players wait {hours:0.0} hours");
        tell("zones");
        tell("load");
        tell("copies 1");
        await wait(1);
        check(said("(private)"), "the host sees the copies in the list of zones");

        // Out. The corpse is left behind.
        Game().ComeToGate(gate, null);
        await Arrive(w => w.Place == gate.Out.Zone, "the way out");
        check(Game().Content.Npcs.Count(n => n.IsAlive && gate.Bosses.Contains(n.Def.NpcTypeId)) > 0, "the bosses of the open world live");
        check(await friend.EnterAsync(character, gate.Out.Zone, look, Game().MoveNow()) == null, "the friend leaves too");
        await until(() => gone == place, "the end of the empty copy", 40);
        await until(() => Game().Graves.All.Any() && Game().Graves.All.All(Game().IsHere), "the corpse to come out", 10);
        var lies = Game().Graves.All.First();
        check(new Vector3(lies.X, lies.Y, lies.Z).DistanceTo(app.World!.Player!.GlobalPosition) < 6f, "the corpse lies in front of the entrance");
        check(await friend.EnterAsync(character, place, look, Game().MoveNow()) == RaidCopies.Gone, "nobody gets into a closed copy");
        check(await friend.EnterAsync(character, gate.Out.Zone, look, Game().MoveNow()) == null, "the friend is outside");
        var no = await Ask();
        check(no.Place == "" && no.Why.Contains("days"), "nor into a new one before the wait is over: " + no.Why);
        tell("raidwait clear");
        await until(() => waits.Count == 0 && Game().RaidWaits.Count == 0, "the host's mercy", 5);
        tell("raidwait 5");
        Game().AskForCopy(gate);
        await Arrive(w => w.Copy != null, "a new copy");
        check(app.World!.Place != place && gate.Bosses.All(Game().IsAliveHere), "then there is a new one");
        friend.Tell(Msg.PartyAsk, w => { w.Write((byte)PartyAct.Leave); w.Write(""); w.Write(""); w.Write(0); });
        await wait(1);
        check((await Ask()).Why.Contains("no more private raids"), "the host can set a limit");
        tell("copies off");
        await wait(.5);
        check((await Ask()).Why == "", "and take it away");
    }
}
