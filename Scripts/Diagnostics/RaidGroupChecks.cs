using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Content;
using CampCheck.Net;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Whose private copy of a raid is whose, with a raid of 26 on a server: CAMP_CHECK_ONLINE_ONLY=raids with --zone gfaydark. One of them is a
/// real game, the others are only connections. It needs soldungb, permafrost and gfaydark. docs/reference/raid-copies.md.
/// </summary>
internal static class RaidGroupChecks
{
    /// <summary>The server's end of the test. Copies close after 12 seconds, and one who leaves has a minute.</summary>
    private const int Count = 26;

    private sealed class Raider
    {
        internal required OnlineClient Net;
        internal required string Id, Name;
        internal (string Place, string Why)? Answer;
        internal (string Why, List<CopyChoice> All)? List;
        internal Dictionary<int, long> Waits = [];
        internal readonly List<(string Place, string Why)> Gone = [];
        internal string Offer = "", GuildOffer = "", Zone = "";
        internal readonly List<string> GuildSaid = [], Heard = [];
        internal PlayerLook Look = null!;

        internal void Listen()
        {
            Net.Copied += (kind, r) =>
            {
                switch (kind)
                {
                    case Msg.CopyOpen: Answer = (r.ReadString(), r.ReadString()); break;
                    case Msg.CopyList:
                        r.ReadString();
                        string why = r.ReadString();
                        List = (why, Enumerable.Range(0, r.ReadByte()).Select(_ => new CopyChoice((CopyPick)r.ReadByte(), (CopyKind)r.ReadByte(), r.ReadBoolean(), r.ReadUInt16(), 24)).ToList());
                        break;
                    case Msg.CopyGone: Gone.Add((r.ReadString(), r.ReadString())); break;
                    case Msg.RaidWaits:
                        r.ReadInt64();
                        Waits = Enumerable.Range(0, r.ReadUInt16()).Select(_ => (r.ReadInt32(), r.ReadInt64())).ToDictionary(w => w.Item1, w => w.Item2);
                        break;
                }
            };
            Net.Partied += (kind, r) => { if (kind == Msg.PartyOffer) Offer = r.ReadString(); };
            Net.Guilded += (kind, r) => { if (kind == Msg.GuildOffer) { r.ReadString(); GuildOffer = r.ReadString(); } else if (kind == Msg.GuildWord) GuildSaid.Add(r.ReadString()); };
            Net.Heard += (_, _, text, _) => Heard.Add(text);
        }
    }

    internal static async Task RunAsync(CampCheckApp app, LoginForm form, string files, Func<Task> restart, Action<string> tell, Func<string, bool> said, Action<bool, string> check, Func<Func<bool>, string, double, Task> until, Func<double, Task> wait, Func<string, double, Task> picture)
    {
        GameplaySession Game() => app.World!.Gameplay!;
        RaidGate vox = RaidGates.Of("vox")!, naggy = RaidGates.Of("nagafen")!;
        var all = new List<Raider>();
        PlayerMove Stand() => new((uint)Time.GetTicksMsec(), 0, 0, 0, 0, (byte)AvatarAnimState.Idle, 80);

        async Task<OnlineClient> LogIn(int i, bool create) => await OnlineClient.LogInAsync(app, form with { Account = $"raider{i}", Create = create });
        // The server lets only a few strangers of one address knock at once.
        async Task LogInAll(bool create)
        {
            for (int from = 0; from < Count; from += 3)
            {
                var some = await Task.WhenAll(Enumerable.Range(from, Math.Min(3, Count - from)).Select(i => LogIn(i, create)));
                for (int k = 0; k < some.Length; k++)
                {
                    int i = from + k;
                    if (create) all.Add(new Raider { Net = some[k], Id = Guid.NewGuid().ToString("N"), Name = "Raider" + (char)('a' + i), Look = new PlayerLook("Raider" + (char)('a' + i), (byte)RaceId.Human, (byte)ClassId.Warrior, (byte)GenderId.Male, 0, 50) });
                    else all[i].Net = some[k];
                    all[i].Listen();
                }
            }
        }
        async Task<string?> Enter(Raider who, string zone)
        {
            string? no = await who.Net.EnterAsync(who.Id, zone, who.Look, Stand());
            if (no == null) who.Zone = zone;
            return no;
        }
        async Task EnterAll(IEnumerable<Raider> some, string zone)
        {
            var no = await Task.WhenAll(some.Select(r => Enter(r, zone)));
            if (no.OfType<string>().FirstOrDefault() is { } why) check(false, $"somebody does not get into {zone}: {why}");
        }
        async Task<(string Place, string Why)> Ask(Raider who, RaidGate gate, CopyPick pick = CopyPick.Any)
        {
            who.Answer = null;
            who.Net.Tell(Msg.CopyAsk, w => { w.Write(gate.Key); w.Write(true); w.Write((byte)pick); });
            await until(() => who.Answer != null, "an answer to " + who.Name, 10);
            return who.Answer!.Value;
        }
        async Task<(string Why, List<CopyChoice> All)> Look(Raider who, RaidGate gate)
        {
            who.List = null;
            who.Net.Tell(Msg.CopyAsk, w => { w.Write(gate.Key); w.Write(true); w.Write((byte)CopyPick.Look); });
            await until(() => who.List != null, "the choices of " + who.Name, 10);
            return who.List!.Value;
        }
        string Texts((string Why, List<CopyChoice> All) list) => list.Why + string.Join(", ", list.All.Select(c => c.Text));
        void Party(Raider who, PartyAct act, string name = "") => who.Net.Tell(Msg.PartyAsk, w => { w.Write((byte)act); w.Write(name); w.Write(""); w.Write(0); });
        async Task Invite(Raider leader, Raider other, bool raid)
        {
            other.Offer = "";
            Party(leader, raid ? PartyAct.RaidInvite : PartyAct.Invite, other.Name);
            await until(() => other.Offer == leader.Name, $"the invitation of {other.Name}", 5);
            other.Net.Tell(Msg.PartyAnswer, w => w.Write(true));
            await wait(.05);
        }
        void Guild(Raider who, GuildAct act, string text, Action<BinaryWriter>? more = null) => who.Net.Tell(Msg.GuildAsk, w => { w.Write((byte)act); w.Write(text); more?.Invoke(w); });
        async Task GuildInvite(Raider leader, Raider other)
        {
            other.GuildOffer = "";
            Guild(leader, GuildAct.Invite, other.Name);
            await until(() => other.GuildOffer != "", $"the guild's invitation of {other.Name}", 5);
            other.Net.Tell(Msg.GuildAnswer, w => w.Write(true));
            await wait(.2);
        }
        async Task Kill(Raider who, RaidGate gate)
        {
            who.Waits = [];
            // In a lair the boss is the only creature.
            await until(() =>
            {
                who.Net.Tell(Msg.Hit, w => { w.Write((ushort)1); w.Write(1_000_000); w.Write(true); w.Write(false); w.Write(false); w.WriteSource("a check"); });
                return who.Waits.ContainsKey(gate.Bosses[0]);
            }, "the end of " + gate.Name, 30);
        }

        tell("copies off");
        await LogInAll(create: true);
        await EnterAll(all, vox.Out.Zone);
        check(all.Count == Count, $"{Count} players are on the server besides the game");

        // ---- a raid that comes at once
        var raid = all.Take(23).Where(r => r != all[12]).ToList();
        foreach (var r in raid.Skip(1)) await Invite(all[0], r, raid: true);
        await app.TravelAsync(app.World!, vox.Out.Zone, vox.Out);
        async Task Real(Func<WorldSession, bool> there, string what)
        {
            await until(() => app.World is { Gameplay: not null } w && there(w) && !app.Entering, what, 90);
            Game().Character.DebugUnkillable = true;
            await until(() => Game().IsShared && Game().HasCreatures, "the server's creatures", 60);
        }
        await Real(w => w.Place == vox.Out.Zone, "the entrance");
        Game().Character.SetLevel(50);
        Party(all[0], PartyAct.RaidInvite, Game().Character.Name);
        await wait(.5);
        app.Online!.Tell(Msg.PartyAnswer, w => w.Write(true));
        await until(() => Game().Parties.Raiders.Count() == 23, "the raid", 10);
        Game().Invitation.Hide();
        var places = await Task.WhenAll(raid.Select(r => Ask(r, vox)));
        string place = places[0].Place;
        check(place != "" && places.All(p => p.Place == place && p.Why == ""), "22 of a raid click in the same moment and come to one copy: " + place);
        await EnterAll(raid, place);
        Game().ComeToGate(vox, null);
        await until(() => Game().Gate.ChoicesForTest.Count > 0, "the choices", 5);
        check(Game().Gate.PrivateForTest.Text == "Join your raid (22 of 24 inside)" && Game().Gate.ChoicesForTest.Count == 1, "the real game is offered: " + Game().Gate.PrivateForTest.Text);
        await picture("raids-join", .5);
        Game().Gate.Offer("", [new(CopyPick.Guild, CopyKind.Guild, true, 14, 24), new(CopyPick.Party, CopyKind.Raid, true, 9, 24), new(CopyPick.NewGuild, CopyKind.Guild, false, 0, 24)]);
        await picture("raids-choice", .1);
        Game().Gate.Offer($"You are locked to this copy until {RaidCopies.When(RaidCopies.Until(72))}.", [new(CopyPick.Own, CopyKind.Alone, true, 0, 24)]);
        await picture("raids-locked", .1);
        await EnterAll([all[1]], vox.Out.Zone);
        await until(() => Game().Gate.PrivateForTest.Text == "Join your raid (21 of 24 inside)", "the new number", 6);
        check(true, "the number follows while the window is open");
        await EnterAll([all[1]], place);
        Game().Gate.PrivateForTest.EmitSignal(BaseButton.SignalName.Pressed);
        await Real(w => w.Place == place, "the raid's copy");
        await until(() => Game().OtherPlayers.Count() == 22, "all the others", 20);
        check(true, "the raid stands in one copy, and the real game sees 22 others");

        // ---- later ones
        check(Texts(await Look(all[23], vox)) == "Private", "somebody without a raid is offered a copy of their own");
        await Invite(all[0], all[23], raid: true);
        check(Texts(await Look(all[23], vox)) == "Join your raid (23 of 24 inside)" && (await Ask(all[23], vox)).Place == place && await Enter(all[23], place) == null, "somebody invited later comes to the same copy");
        var alone = await Ask(all[24], vox);
        check(alone.Place != "" && alone.Place != place && await Enter(all[24], alone.Place) == null, "somebody who clicks before the invitation has a copy of their own");
        all[0].Heard.Clear();
        Party(all[0], PartyAct.RaidInvite, all[24].Name);
        await until(() => all[0].Heard.Contains("The raid is full."), "the answer that the raid is full", 5);
        check(all[24].Offer == "", "nobody can be invited into a raid of 24");
        Party(all[11], PartyAct.Leave);
        await EnterAll([all[11]], vox.Out.Zone);
        await Invite(all[0], all[24], raid: true);
        await EnterAll([all[24]], vox.Out.Zone);
        check((await Ask(all[24], vox)).Place == place && await Enter(all[24], place) == null, "and with the raid from then on, once they come out");
        check(await Enter(all[25], place) == RaidCopies.Parted, "a stranger who knows the name does not get in");
        await EnterAll([all[25]], vox.Out.Zone);

        // ---- removed, gone by themselves, logged out, cut off
        Party(all[0], PartyAct.RaidKick, all[24].Name);
        await until(() => all[24].Gone.Contains((place, RaidCopies.Parted)), "the removed player to be sent out", 5);
        check(true, "whoever is removed from the raid is sent out");
        await EnterAll([all[24]], vox.Out.Zone);
        check(await Enter(all[24], place) == RaidCopies.Parted, "and cannot go back");
        await EnterAll([all[24]], vox.Out.Zone);
        check((await Ask(all[24], vox)) is { Why: "" } other && other.Place != place, "but may open a copy of their own");
        Party(all[23], PartyAct.Leave);
        Party(all[22], PartyAct.Leave);
        await until(() => all[23].Heard.Any(t => t.Contains("60 seconds")) && all[22].Heard.Any(t => t.Contains("60 seconds")), "the warning", 5);
        double left = Time.GetTicksMsec() / 1000.0;
        await Invite(all[0], all[23], raid: true);
        all[21].Net.Leave();
        await wait(.5);
        await EnterAll([all[21]], vox.Out.Zone);
        check(Texts(await Look(all[21], vox)).StartsWith("Return to your copy (") && (await Ask(all[21], vox)).Place == place && await Enter(all[21], place) == null, "whoever logs out finds the same copy, even before the raid has invited them again");
        await Invite(all[0], all[21], raid: true);
        all[20].Net.CutForTest();
        await wait(1);
        await all[20].Net.ResumeAsync();
        check(await Enter(all[20], place) == null, "whoever loses the connection comes back right into it");
        await wait(.3);
        await EnterAll([all[20]], vox.Out.Zone);
        var still = await Look(all[20], vox);
        check(Texts(still).StartsWith("Join your raid"), "and is still in the raid: " + Texts(still));
        await EnterAll([all[20]], place);
        await until(() => all[22].Gone.Any(g => g.Place == place), "the one who left to be sent out", 70);
        check(Time.GetTicksMsec() / 1000.0 - left > 55 && all[23].Gone.All(g => g.Place != place), "whoever leaves the raid has a minute, and stays if they join it again");
        await EnterAll([all[22]], vox.Out.Zone);

        // ---- the lockout
        await Kill(all[1], vox);
        var there = all.Where(r => r.Zone == place).ToList();
        await until(() => there.All(r => r.Waits.ContainsKey(vox.Bosses[0])) && Game().RaidWaits.Count == 1, "word of the lockout to all", 10);
        check(there.Count == 21 && !all[22].Waits.ContainsKey(vox.Bosses[0]), $"{there.Count + 1} players are locked, those outside are not");
        check(Texts(await Look(all[22], vox)) == "Private", "somebody who has left is free for another copy");
        await Invite(all[0], all[22], raid: true);
        check(Texts(await Look(all[22], vox)).StartsWith("Join your raid ("), "somebody who joins a raid that is locked is offered its copy");
        Party(all[0], PartyAct.RaidKick, all[19].Name);
        await until(() => all[19].Gone.Any(g => g.Place == place), "the removed player to be sent out", 5);
        await EnterAll([all[19]], vox.Out.Zone);
        check(await Ask(all[19], vox) is { Place: "" } refused && refused.Why.Contains(RaidCopies.Parted) && refused.Why.Contains("until"), "whoever is locked and removed waits outside: " + all[19].Answer!.Value.Why);
        Party(all[18], PartyAct.Leave);
        await EnterAll([all[18]], vox.Out.Zone);
        await Invite(all[24], all[25], raid: false);
        await Invite(all[24], all[18], raid: false);
        var fresh = await Ask(all[24], vox);
        check(fresh.Place != "" && fresh.Place != place && (await Ask(all[25], vox)).Place == fresh.Place, "one locked guest does not lead a new group into the old copy");
        check(Texts(await Look(all[18], vox)).StartsWith("Return to your copy (") && (await Ask(all[18], vox)).Place == place && await Enter(all[18], fresh.Place) != null, "and that guest comes only into the copy that they are locked to");
        await EnterAll([all[18]], place);
        await EnterAll([all[24], all[25]], vox.Out.Zone);

        // ---- two groups become one raid
        await EnterAll(all.Take(12), naggy.Out.Zone);
        Party(all[0], PartyAct.Disband);
        await wait(.5);
        for (int i = 0; i < 12; i++) Party(all[i], PartyAct.Leave);
        await wait(.5);
        for (int i = 0; i < 12; i++) if (i % 6 != 0) await Invite(all[i / 6 * 6], all[i], raid: false);
        var (one, two) = (await Ask(all[0], naggy), await Ask(all[6], naggy));
        check(one.Place != "" && two.Place != "" && one.Place != two.Place, "two groups open two copies");
        foreach (var r in all.Take(12)) await Ask(r, naggy);
        await EnterAll(all.Take(6), one.Place);
        await EnterAll(all.Skip(6).Take(6), two.Place);
        await Invite(all[0], all[6], raid: true);
        await wait(.5);
        await EnterAll([all[7]], naggy.Out.Zone);
        check((await Ask(all[7], naggy)).Place == one.Place, "once they are one raid, whoever comes out is led to the others");
        await EnterAll([all[7]], one.Place);
        await EnterAll(all.Skip(6).Take(6).Where(r => r != all[7]), naggy.Out.Zone);
        check((await Task.WhenAll(all.Take(12).Where(r => r.Zone == naggy.Out.Zone).Select(r => Ask(r, naggy)))).All(a => a.Place == one.Place), "and so are all the rest");

        // ---- a raid that is too big for a small boss
        var phinigel = RaidGates.Of("phinigel")!;
        await EnterAll(all.Take(13), phinigel.Out.Zone);
        await Invite(all[0], all[12], raid: true);
        await wait(.5);
        var fit = await Task.WhenAll(all.Take(13).Select(r => Ask(r, phinigel)));
        int late = Array.FindIndex(fit, a => a.Place == "");
        check(phinigel.Most == 12 && vox.Most == 24 && fit.Count(a => a.Place != "") == 12 && fit[late].Why == RaidCopies.NoRoom(phinigel), "12 of a raid of 13 get a place at Phinigel's entrance: " + fit[Math.Max(0, late)].Why);
        await EnterAll(all.Take(13).Where((_, i) => i != late), fit.First(a => a.Place != "").Place);
        check((await Ask(all[late], phinigel)).Place == "", "it is still full once they are inside");
        var cut = all.Take(12).First(r => r != all[late] && r != all[0]);
        cut.Net.CutForTest();
        await wait(1);
        check((await Ask(all[late], phinigel)).Place == "", "the place of somebody who has lost the connection is not given away");
        await cut.Net.ResumeAsync();
        check(await Enter(cut, fit.First(a => a.Place != "").Place) == null, "and they come back to it");
        await EnterAll([cut], phinigel.Out.Zone);
        check((await Ask(all[late], phinigel)).Place != "" && (await Ask(cut, phinigel)).Place == "", "once somebody leaves, the last one gets in");

        // ---- guilds
        await EnterAll(all.Take(12), naggy.Out.Zone);
        Party(all[0], PartyAct.Disband);
        await wait(.5);
        for (int i = 0; i < 12; i++) Party(all[i], PartyAct.Leave);
        await until(() => said($"{naggy.Name} (private) has closed"), "the end of the empty copies", 40);
        Guild(all[0], GuildAct.Create, "Night Watch");
        await wait(.5);
        for (int i = 1; i < 4; i++) await GuildInvite(all[0], all[i]);
        check(Texts(await Look(all[0], naggy)) == "Private, Open for your guild" && Texts(await Look(all[1], naggy)) == "Private", "the leader may open a copy for the guild, a recruit may not");
        check((await Ask(all[1], naggy, CopyPick.Guild)).Place == "", "nor past the game's own window");
        // Recruits are rank 5.
        Guild(all[0], GuildAct.EditRank, "Recruit", w => { w.Write(5); w.Write((uint)(GuildMay.Speak | GuildMay.Hear | GuildMay.Raids)); });
        await wait(.5);
        check(Texts(await Look(all[1], naggy)) == "Private, Open for your guild", "a rank with the permission may");
        var guilds = await Ask(all[1], naggy, CopyPick.Guild);
        check(guilds.Place != "" && await Enter(all[1], guilds.Place) == null && all[2].Heard.Any(t => t.Contains("has opened Nagafen's Lair for the guild")), "it is opened, and the guild hears of it");
        check(Texts(await Look(all[2], naggy)) == "Join your guild (1 of 24 inside)" && (await Ask(all[2], naggy)).Place == guilds.Place && await Enter(all[2], guilds.Place) == null, "a member alone comes there with any click");
        check(Texts(await Look(all[4], naggy)) == "Private", "nobody else is offered it");
        await Invite(all[4], all[3], raid: false);
        var party = await Ask(all[4], naggy);
        check(party.Place != guilds.Place && await Enter(all[4], party.Place) == null, "their friend from outside the guild opens one for the group");
        check(Texts(await Look(all[3], naggy)) == "Join your guild (2 of 24 inside), Join your group (1 of 24 inside)", "who belongs to both chooses, the guild first: " + Texts(all[3].List!.Value));
        check((await Ask(all[3], naggy, CopyPick.Party)).Place == party.Place && (await Ask(all[3], naggy, CopyPick.Guild)).Place == guilds.Place, "and each button leads to its own");
        await Enter(all[3], guilds.Place);
        Guild(all[0], GuildAct.Remove, all[3].Name);
        await until(() => all[3].Gone.Any(g => g.Place == guilds.Place), "the removed member to be sent out", 5);
        check(true, "whoever is removed from the guild is sent out");
        await EnterAll([all[3]], naggy.Out.Zone);
        await Kill(all[1], naggy);
        await until(() => all[2].Waits.ContainsKey(naggy.Bosses[0]), "word of the lockout", 5);
        await EnterAll([all[2]], naggy.Out.Zone);
        check(Texts(await Look(all[2], naggy)) == "Join your guild (1 of 24 inside)" && Texts(await Look(all[0], naggy)) == "Private, Open for your guild", "the winners go back to it, and the others may open the next one");
        string stray = (await Ask(all[8], naggy)).Place;

        // ---- the server stops and starts again
        // Whoever leaves the server on purpose keeps their place in the copy.
        await restart();
        foreach (var r in all) { r.Net.Close(); r.Waits = []; r.Gone.Clear(); r.Zone = ""; }
        await LogInAll(create: false);
        await EnterAll(all.Take(12), naggy.Out.Zone);
        await EnterAll(all.Skip(12), vox.Out.Zone);
        await until(() => all[1].Waits.ContainsKey(naggy.Bosses[0]) && all[13].Waits.ContainsKey(vox.Bosses[0]), "the lockouts after the restart", 10);
        check(Texts(await Look(all[13], vox)) == "Return to your copy" && (await Ask(all[13], vox)).Place == place && await Enter(all[13], place) == null, "after a restart the lockout leads to the same copy, without a raid too");
        check((await Ask(all[19], vox)).Place == "", "whoever was removed still waits outside");
        check(Texts(await Look(all[1], naggy)) == "Join your guild (0 of 24 inside)" && (await Ask(all[1], naggy)).Place == guilds.Place, "the guild's copy is still there");
        check(await Enter(all[8], stray) == RaidCopies.Gone && !File.Exists(Path.Combine(files, "zones", stray + ".json")), "a copy without a victory ended with the server");
        await EnterAll([all[8]], naggy.Out.Zone);
        for (int i = 14; i < 18; i++) await Invite(all[13], all[i], raid: false);
        await Invite(all[13], all[24], raid: false);
        check(Texts(await Look(all[24], vox)) == "Join your group (1 of 24 inside)", "a new member of a group that is mostly locked goes with it");
        await app.TravelAsync(app.World!, vox.Out.Zone, vox.Out);
        await Real(w => w.Place == vox.Out.Zone, "the entrance");
        Game().AskForCopy(vox);
        await Real(w => w.Place == place, "the copy after the restart");
        await wait(1);
        check(!Game().IsAliveHere(vox.Bosses[0]) && Game().OtherPlayers.Count() == 1, "the real game is back in it, and the boss is still dead");
        int files_ = Directory.GetFiles(Path.Combine(files, "zones"), "*~*.json").Length;
        long size = Directory.GetFiles(Path.Combine(files, "zones"), "*~*.json").Sum(f => new FileInfo(f).Length);
        check(files_ == 2, $"{files_} copies are on the server's disk, {size / 1024} KB");

        // ---- the end of the lockout
        await EnterAll([all[13]], vox.Out.Zone);
        Game().ComeToGate(vox, null);
        await Real(w => w.Place == vox.Out.Zone, "the way out");
        tell("raidwait clear");
        await until(() => Directory.GetFiles(Path.Combine(files, "zones"), "*~*.json*").Length == 0, "the end of all copies", 40);
        check((await Ask(all[13], vox)) is { Why: "" } next && next.Place != place, "after the lockout the copies are gone from the disk, and a new one opens");
        foreach (var r in all) r.Net.Close();
    }
}
