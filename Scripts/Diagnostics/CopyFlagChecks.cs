using System.Text.Json;
using CampCheck.Game;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Quests;
using CampCheck.Net;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// The flags of the Planes of Power in private copies: the event that leads to the boss, whoever gives the flag for it, and the way into the next
/// plane, at level 50, where only the flag opens it. CopyChecks runs it for the planes in CAMP_CHECK_COPIES when CAMP_CHECK_COPIES_FLAGS=1, alone
/// or with a second player who is there but in no group or raid.
/// </summary>
internal sealed class CopyFlagChecks(CampCheckApp app, Action<bool, string> check, Func<Func<bool>, string, double, Task> until, Func<double, Task> wait)
{
    internal static readonly string[] Planes = [.. RaidGates.Planes, "terris", "marr", "fire", "air", "water", "earth", "ragrax", "time"];
    internal OnlineClient? Friend { get; init; }
    internal string FriendId { get; init; } = "";
    internal PlayerLook? FriendLook { get; init; }
    /// <summary>Asks the server for the friend which copy of this entrance is theirs.</summary>
    internal Func<RaidGate, Task<(string Place, string Why)>>? FriendAsks { get; init; }

    /// <summary>The server's folder, where a copy is written down at once when somebody waits in it.</summary>
    internal string Files { get; init; } = "";

    private QuestMemory _theirs = new();
    /// <summary>What the second player was given, by EverQuest's numbers.</summary>
    private readonly HashSet<int> _given = [];
    private GameplaySession Game() => app.World!.Gameplay!;
    private QuestMemory Mine => Game().QuestRecord.Memory;
    private static Vector3 At(SpawnedNpc npc) => new(npc.WorldX, npc.WorldY, npc.WorldZ);
    private static string Mark(QuestMemory memory, string name) => memory.For(0, 0, 0).Where(m => m.Name == name).Select(m => m.Value).FirstOrDefault() ?? "";
    private SpawnedNpc? Of(int type) => Game().Content.Npcs.LastOrDefault(n => n.IsAlive && n.Def.NpcTypeId == type);

    private void Hear(Msg kind, BinaryReader r)
    {
        if (kind != Msg.Deed) return;
        var deed = (Deed)r.ReadByte();
        if (deed == Deed.Memory) _theirs = JsonSerializer.Deserialize<QuestMemory>(r.ReadString())!;
        else if (deed == Deed.Give) _given.Add(r.ReadInt32());
    }

    private void Tell(Msg kind, Action<BinaryWriter> what) => Friend?.Tell(kind, w =>
    {
        what(w);
        new QuestVisitor { Level = 50, Hp = 100, MaxHp = 100, Companions = _companions, Memory = _theirs }.Write(w);
    });

    private void Place(Vector3 at)
    {
        app.World!.Player!.TeleportTo(at, "check");
        Friend?.Move(new((uint)Time.GetTicksMsec(), at.X + 1, at.Y, at.Z, 0, (byte)AvatarAnimState.Idle, 80));
    }

    private async Task<SpawnedNpc> Meet(int type, double seconds = 20)
    {
        await until(() => Of(type) != null, "creature " + type, seconds);
        var npc = Of(type)!;
        Place(At(npc) + new Vector3(4, 1, 0));
        await wait(.4);
        return npc;
    }

    private async Task Kill(params int[] types)
    {
        foreach (int type in types)
            do
            {
                var npc = await Meet(type, 60);
                await until(() => Game().MobOf(npc) != null, npc.Name, 10);
                // Some are untouchable until those beside them are dead.
                await until(() =>
                {
                    if (npc.IsAlive && Game().MobOf(npc) is { } mob) Game().Combat.DebugKill(mob);
                    return !npc.IsAlive;
                }, "the end of " + npc.Name, 15);
                await wait(.3);
            }
            while (type == 212046 && Of(type) != null);
    }

    /// <summary>Whoever gives the flag, or leads on to the next boss, is still there an hour later, and after the copy has slept.</summary>
    /// <param name="locked">A boss has fallen, so that a server keeps the copy.</param>
    private async Task Stays(int type, bool locked = true)
    {
        // The cauldrons have no body, and on a server the scripts are out of reach here.
        SpawnedNpc? There() => Friend != null ? Of(type) : Game().Quests!.OfType(type).FirstOrDefault();
        bool unseen = type is >= 212410 and <= 212414;
        if (Friend != null && (unseen || !locked)) return;
        await until(() => There() != null, "creature " + type, 20);
        await wait(.3);
        if (Friend == null)
        {
            Game().Quests!.Hurry("depop");
            await wait(.5);
            check(There() != null, $"{There()?.Name ?? type.ToString()} waits for everybody, however long that takes");
        }
        else
        {
            string file = Directory.GetFiles(Files, app.World!.Place + ".json", SearchOption.AllDirectories).FirstOrDefault() ?? "";
            string text = "";
            for (int i = 0; i < 30 && !text.Contains($"\"Type\":{type}"); i++) { await wait(.1); try { text = File.ReadAllText(file); } catch (Exception ex) when (ex is IOException or ArgumentException) { } }
            check(text.Contains($"\"Type\":{type}"), "a server that crashes now has it on its disk");
        }
        await Sleep();
        await until(() => There() != null, "creature " + type + " after the copy slept", 20);
        await wait(.6);
        check(Friend != null ? Game().Content.Npcs.Count(n => n.IsAlive && n.Def.NpcTypeId == type) == 1 : Game().Quests!.OfType(type).Count() == 1, $"{There()?.Name} is still there after everybody has left and the copy has slept");
    }

    /// <summary>Everybody leaves, the copy goes to sleep, and they come back.</summary>
    private async Task Sleep()
    {
        string place = app.World!.Place;
        var gate = app.World.Gate!;
        Game().UseCrystal(gate);
        await Arrive(w => w.Place == gate.Out.Zone, "the way out");
        if (Friend != null)
        {
            await Friend.EnterAsync(FriendId, gate.Out.Zone, FriendLook!, Game().MoveNow());
            await wait(15);
        }
        Game().AskForCopy(gate);
        await Arrive(w => w.Place == place, "the way back into the copy");
        if (Friend != null) check(await Friend.EnterAsync(FriendId, place, FriendLook!, Game().MoveNow()) == null, "the second player is back too");
    }

    /// <summary>Kills whoever of these can be fought, again and again, until the event is where it should be.</summary>
    /// <param name="hurt">These must not die. Their script waits until they are nearly dead.</param>
    private async Task Clear(int[] types, Func<bool> done, string what, double seconds, params int[] hurt)
    {
        ulong end = Time.GetTicksMsec() + (ulong)(seconds * 1000);
        while (!done())
        {
            if (Time.GetTicksMsec() > end) throw new TimeoutException($"waited in vain for {what}; {string.Join(" | ", Game().Chat.Texts.TakeLast(8))}; left are {string.Join(", ", Game().Content.Npcs.Where(n => n.IsAlive && (types.Contains(n.Def.NpcTypeId) || hurt.Contains(n.Def.NpcTypeId))).GroupBy(n => n.Name).Select(g => $"{g.Count()} {g.Key}"))}");
            var all = Game().Content.Npcs.Where(n => n.IsAlive && (types.Contains(n.Def.NpcTypeId) || hurt.Contains(n.Def.NpcTypeId))).ToList();
            var ready = all.Where(n => Game().MobOf(n) is { IsAlive: true, IsShielded: false, DebugUnkillable: false }).ToList();
            foreach (var npc in ready)
                if (done()) break;
                // The council's scripts tell each other of each death, which takes a moment.
                else if (app.World!.ZoneCode == "poearthb" && !npc.Equals(ready[0])) break;
                else if (Game().MobOf(npc) is not { } mob) continue;
                else if (!hurt.Contains(npc.Def.NpcTypeId)) Game().Combat.DebugKill(mob);
                // The last of the five lives of the Sludge Lurker is an ordinary one.
                else if (npc.Def.NpcTypeId == 218357 && mob.Hp < mob.MaxHp * .21f) Game().Combat.DebugKill(mob);
                else if (mob.Hp > mob.MaxHp * .19f) Game().Combat.DamageMob(mob, mob.Hp - (int)(mob.MaxHp * .15f), "a check");
            if (ready.Count == 0 && all.Count > 0) Place(At(all[0]) + new Vector3(4, 1, 0));
            await wait(.3);
        }
        check(true, what);
    }

    private async Task Holds(int item, string how)
    {
        for (int i = 0; i < 20 && !(Game().CarriesForTest(item) && (Friend == null || _given.Contains(item))); i++) await wait(.1);
        check(Game().CarriesForTest(item), how);
        if (Friend != null) check(_given.Contains(item), "the second player has one too");
    }

    /// <summary>The raid gives up. Their timers stand still during a fight.</summary>
    private async Task Away(params int[] types)
    {
        app.World!.Player!.TeleportTo(app.World.Landing(app.World.Gate!.In)!.Value.At + Vector3.Up * 200, "check");
        await until(() => !types.Any(Game().FightsHere), "the end of the fight", 60);
        await wait(1);
    }

    private async Task Strike(int type, float share)
    {
        var npc = await Meet(type, 60);
        await until(() => Game().MobOf(npc) != null, npc.Name, 10);
        Game().Combat.DamageMob(Game().MobOf(npc)!, Math.Max(1, (int)(Game().MobOf(npc)!.MaxHp * share)), "a check");
        await wait(1);
    }

    private async Task Say(int type, params string[] words)
    {
        var npc = await Meet(type);
        foreach (string said in words)
        {
            Game().Converse(npc, said);
            Tell(Msg.QuestSay, w => { w.Write(npc.Number); w.Write(said); });
            await wait(.6);
        }
    }

    private async Task Is(string name, string value, string how)
    {
        for (int i = 0; i < 20 && !(Mark(Mine, name) == value && (Friend == null || Mark(_theirs, name) == value)); i++) await wait(.1);
        check(Mark(Mine, name) == value, $"{how} ({name} {Mark(Mine, name)})");
        if (Friend != null) check(Mark(_theirs, name) == value, $"the second player, who is in {(_companions > 0 ? "the" : "no")} group, has it too ({name} {Mark(_theirs, name)})");
    }

    private async Task Click(int door)
    {
        // Where EverQuest's files are missing, the door has no model. What a click on it does is the same.
        var there = Game().Doors?.Find(door);
        if (there == null)
        {
            var def = ZoneDoorData.Load(app.World!.ZoneCode).First(d => d.Id == door);
            there = new ZoneDoors.Placed { Def = def, Model = null!, Body = null!, Rest = new Transform3D(Basis.Identity, app.World.Places!.ToWorld(def.X, def.Y, def.Z)), Seconds = 1 };
        }
        Place(there.Rest.Origin + new Vector3(0, .5f, 0));
        await wait(.3);
        Game().UseDoor(there, app.World!.Player!.GlobalPosition);
        Tell(Msg.QuestDoor, w => w.Write(door));
        await wait(.8);
    }

    private async Task Arrive(Func<WorldSession, bool> there, string what)
    {
        await until(() => app.World is { Gameplay: not null } w && there(w) && !app.Entering, what, 90);
        if (Friend != null) await until(() => Game().IsShared && Game().HasCreatures, "the server's creatures", 60);
        Game().Character.DebugUnkillable = true;
        app.World!.Player!.SetDebugMovement(true, true);
        await wait(.5);
    }

    private async Task Go(string zone, SpellDestination place)
    {
        await app.TravelAsync(app.World!, zone, place);
        await Arrive(w => w.Place == zone, zone);
        if (Friend != null) check(await Friend.EnterAsync(FriendId, zone, FriendLook!, Game().MoveNow()) == null, "both stand in " + zone);
    }

    private const string Tranquility = "potranquility";
    private Task GoTranquility() => Go(Tranquility, new SpellDestination(Tranquility, -4, -191, -628, 149));

    /// <summary>Through the way to a plane that is a private copy of its own, or not.</summary>
    /// <param name="open">Whether the flag should be enough.</param>
    private async Task Next(string plane, Func<Task> go, bool open)
    {
        Game().Gate.Hide();
        await go();
        await wait(.5);
        bool asked = app.Entering || app.World is not { Gameplay: { } there } || there.Gate.Visible || app.World.ZoneCode == plane;
        if (asked) await until(() => app.World is { Gameplay: not null } && !app.Entering, plane, 90);
        check(asked == open && PlaneAccess.WhyNot(plane, 50, Mine) == null == open, open ? $"the way to {plane} is open" : $"the way to {plane} is still shut");
        if (Friend != null) check(PlaneAccess.WhyNot(plane, 50, _theirs) == null == open, "for the second player as well");
        if (!open) return;
        if (RaidGates.All.FirstOrDefault(g => g.Whole && g.Zone == plane) is not { } gate || !Game().Gate.Visible) { await Arrive(w => w.ZoneCode == plane, plane); return; }
        await Private(gate);
    }

    private async Task Private(RaidGate gate)
    {
        await until(() => Game().Gate.ChoicesForTest.Count > 0, "the private copies", 5);
        Game().Gate.PrivateForTest.EmitSignal(BaseButton.SignalName.Pressed);
        await Arrive(w => w.Copy != null && w.ZoneCode == gate.Zone, "a private copy of " + gate.Name);
        if (Friend == null) { check(true, "and into a private copy of " + gate.Name); return; }
        var answer = await FriendAsks!(gate);
        check(answer.Place == app.World!.Place && await Friend.EnterAsync(FriendId, answer.Place, FriendLook!, Game().MoveNow()) == null, $"both are in the same private copy of {gate.Name}");
        Tell(Msg.QuestEnter, _ => { });
    }

    private Task Door(int id) => Click(id);
    private Task Line(string zone)
    {
        var exit = ZoneExits.Of(app.World!.ZoneCode).Values.First(e => e.To == zone);
        Game().Leave(zone, exit.From(0, 0, 0, 0));
        Tell(Msg.QuestLeave, w => w.Write(PlaneAccess.Of(zone)!.Id));
        return wait(.8);
    }

    /// <summary>The open world, where the two become a group only after both have arrived.</summary>
    private async Task Outdoors()
    {
        Friend!.Tell(Msg.PartyAsk, w => { w.Write((byte)PartyAct.Leave); w.Write(""); w.Write(""); w.Write(0); });
        await wait(1);
        foreach (var memory in new[] { Mine, _theirs }) memory.Set("fuirstel", "1", 0, 0, 0);
        await Go("podisease", RaidGates.Of("grummus")!.In);
        Tell(Msg.QuestEnter, _ => { });
        await wait(1);
        Game().ChatInput("/invite " + FriendLook!.Name);
        await wait(1);
        Friend.Tell(Msg.PartyAnswer, w => w.Write(true));
        await until(() => Game().Parties.Own?.Members.Count == 2, "the group", 5);
        _companions = 1;
        await Kill(205091);
        await Say(205156, "Hail");
        await Is("fuirstel", "2", "Grummus falls in the open world, to a group that met there");
    }
    private int _companions;

    /// <summary>The Quintessence opens the machine in Innovation, and a dial leads to a private copy that notes its own dead.</summary>
    private async Task PlaneOfTime(RaidGate gate)
    {
        Game().Character.SetLevel(64);
        await Go("poinnovation", RaidGates.Of("behemoth")!.In);
        await Door(145);
        check(!Game().QuestRecord.Memory.Zones.Contains(219) && app.World!.ZoneCode == "poinnovation", "the machine does nothing without the Quintessence");
        Mine.Set("zebuxoruk", "2", 0, 0, 0);
        Game().Character.Inventory.Grant(CampCheck.Game.Items.DroppedItems.FindId(29165)!);
        await Door(145);
        await Arrive(w => w.ZoneCode == "potimea", "the entrance to the Plane of Time");
        check(Mark(Mine, "time") == "1", "the Quintessence of Elements opens the way into the Plane of Time");
        Game().Character.SetLevel(65);
        await Door(8);
        check(!Game().Gate.Visible, "a dial does nothing for a single player");
        async Task<string> Dial()
        {
            Game().Escape.SetDebugEnabled(true);
            await wait(2.5);
            await Door(8);
            await until(() => Game().Gate.ChoicesForTest.Count > 0, "the private copies", 8);
            Game().Gate.PrivateForTest.EmitSignal(BaseButton.SignalName.Pressed);
            await Arrive(w => w.Copy != null && w.ZoneCode == gate.Zone, "a private copy of the Plane of Time");
            Game().Quests!.Complained += text => GD.Print("COPIES      script: " + text);
            return app.World!.Place;
        }
        string Dead(string copy) => Mine.Marks.FirstOrDefault(m => m.Key.StartsWith("time_kills_") && m.Key.Contains("@" + copy.Split('~')[^1])).Value?.Value ?? "";
        string place = await Dial();
        await until(() => Dead(place) != "", "the notes of this copy", 90);
        check(Dead(place).StartsWith("00000") && !Mine.Marks.Keys.Any(k => k.StartsWith("time_instance|")), "the copy keeps notes of its own, and nobody is dead yet");
        await until(() => Game().Content.Npcs.Any(n => n.IsAlive), "somebody in the trials", 90);
        await Clear([.. Game().Content.Npcs.Concat([]).Select(n => n.Def.NpcTypeId), .. Enumerable.Range(223000, 400)], () => Dead(place) is var now && now[..5].Contains('1'), "the first trial is won", 200);
        await wait(1);
        string dead = Dead(place);
        Game().UseCrystal(gate);
        await Arrive(w => w.ZoneCode == "potimea", "the way out");
        check(await Dial() == place, "a dial leads back into the same copy");
        await wait(6);
        check(Dead(place) == dead, $"whoever was dead is still noted ({dead})");
        Game().UseCrystal(gate);
        await Arrive(w => w.ZoneCode == "potimea", "the way out");
        Game().RaidWaits.Clear();
        Game().RaidPlaces.Clear();
        string next = await Dial();
        await until(() => Dead(next) != "", "the notes of the next copy", 90);
        check(next != place && Dead(next).StartsWith("00000"), "and the next copy begins with nobody dead");
        Game().RaidWaits.Clear();
    }

    internal async Task Run(RaidGate gate)
    {
        GD.Print($"COPIES -- the flags of {gate.Name}{(Friend != null ? " for two" : "")}");
        if (Friend != null) Friend.Shared += Hear;
        await GoTranquility();
        foreach (var memory in new[] { Mine, _theirs })
        {
            PlaneAccess.SetAll(memory, false);
            foreach (string name in new[] { "fuirstel", "thelin", "zeks", "mavuin", "tylis", "saryrn", "karana", "pofire", "sol_room", "grummus", "aerindar", "bertox_key", "hohtrials", "mmarr", "mmarr_book", "earthb_key" }) memory.Forget(name, 0, 0);
            memory.Zones.Add(PlaneAccess.Of(gate.Zone)!.Id);
            foreach (var (name, value) in gate.Key switch
            {
                "grummus" => [("fuirstel", "1")],
                "bertoxxulous" => [("fuirstel", "3"), ("thelin", "4")],
                "behemoth" => [("zeks", "1")],
                "aerindar" => [("mavuin", "3")],
                "torment" => [("tylis", "1")],
                "agnarr" => [("karana", "3")],
                "tactics" => [("zeks", "2")],
                "solusek" => [("pofire", "1"), ("zeks", "7")],
                "terris" => [("thelin", "2")],
                "marr" => [("hohtrials", "111")],
                _ => Array.Empty<(string, string)>(),
            }) memory.Set(name, value, 0, 0, 0);
        }
        Game().Character.SetLevel(50);
        if (gate.Key == "time") { await PlaneOfTime(gate); return; }
        if (gate.Key == "behemoth") await Next("potactics", () => Door(24), open: false);
        if (gate.Key == "bertoxxulous") await Next("potorment", () => Door(93), open: false);
        Game().Travel(gate.In, onFoot: true);
        check(Game().Gate.Visible, "the way into " + gate.Name + " asks where to");
        await Private(gate);
        if (Friend == null) Game().Quests!.Complained += text => GD.Print("COPIES      script: " + text);

        switch (gate.Key)
        {
            case "grummus":
                await Next("codecay", () => Line("codecay"), open: false);
                await Kill(205091);
                await Stays(205156);
                await Say(205156, "Hail");
                await Is("fuirstel", "2", "Grummus falls and his projection gives the ward");
                await Next("codecay", () => Line("codecay"), open: true);
                if (Friend != null) await Outdoors();
                break;
            case "bertoxxulous":
                await Strike(200007, .001f);
                await Kill(200229, 200230, 200222, 200232, 200225, 200228, 200261, 200258, 200245);
                await Stays(200267, locked: false);
                await Say(200267, "Hail");
                await Is("bertox_key", "1", "the long event in the chapel runs to its end, and Tarkil Adan opens the throne");
                await Click(7);
                var boss = Of(200226);
                check(boss != null && app.World!.Player!.GlobalPosition.DistanceTo(At(boss)) < 220, $"the throne leads down to Bertoxxulous ({app.World!.Player!.GlobalPosition.DistanceTo(At(boss!)):0} m)");
                await Kill(200226);
                await Stays(200269);
                await Say(200269, "Hail");
                await Is("fuirstel", "4", "Bertoxxulous falls");
                await GoTranquility();
                await Say(203375, "Hail");
                await Is("fuirstel", "5", "Milyk is well");
                await Next("potorment", () => Door(93), open: true);
                break;
            case "behemoth":
                await Kill(206046);
                await Stays(206203);
                await Say(206203, "Hail");
                await Is("zeks", "2", "the Behemoth falls and Giwin invites you to Drunder");
                await GoTranquility();
                await Next("potactics", () => Door(24), open: true);
                break;
            case "aerindar":
                await Next("hohonora", () => Door(3), open: false);
                await Kill(208074);
                await Stays(208207);
                await Say(208207, "Hail");
                await Is("aerindar", "1", "Aerin`Dar falls");
                await Next("hohonora", () => Door(3), open: true);
                break;
            case "torment":
                await Kill(207015);
                await Stays(207318);
                await Say(207318, "Hail");
                await Is("tylis", "2", "the Keeper of Sorrows falls and Tylis is free");
                await Kill(207001);
                await Stays(207317);
                await Say(207317, "Hail");
                await Is("saryrn", "1", "Saryrn gives half of the cipher");
                break;
            case "agnarr":
                await Kill(209054);
                await Stays(209156);
                await Say(209156, "Hail", "transport");
                check(Of(209053) is { } next && app.World!.Player!.GlobalPosition.DistanceTo(At(next)) < 150, "Evynd falls and Askr leads on to Emmerik");
                await Kill(209053);
                await Stays(209157);
                await Say(209157, "Hail", "what storm");
                await Say(209158, "Hail");
                check(Of(209026) is { } lord && app.World!.Player!.GlobalPosition.DistanceTo(At(lord)) < 150, "Emmerik falls and the vortex leads up to Agnarr");
                await Kill(209026);
                await Stays(209136);
                await Say(209136, "Hail", "follow the path of the Fallen");
                await Is("karana", "4", "Agnarr falls and Karana speaks");
                break;
            case "tactics":
                await Strike(214316, .55f);
                await Kill(214317);
                await Stays(214324);
                await Say(214324, "Hail");
                await Is("zeks", "3", "Vallon Zek falls");
                await Kill(214026);
                await Stays(214323);
                await Say(214323, "Hail");
                await Is("zeks", "5", "Tallon Zek falls");
                // As Maelin in the Plane of Knowledge does.
                foreach (var memory in new[] { Mine, _theirs }) memory.Set("zeks", "6", 0, 0, 0);
                await Kill(214056, 214057);
                if (Friend == null)
                {
                    // A raid that takes too long starts over: 20 minutes for the brothers, and as many for their father.
                    await until(() => Of(214313) != null && Of(214320) != null, "the brothers", 20);
                    await Away(214313, 214320);
                    Game().Quests!.Hurry("depop");
                    await until(() => Of(214056) != null && Of(214057) != null && Of(214313) == null, "the guards to come back", 40);
                    await Kill(214056, 214057, 214313, 214320);
                    await until(() => Of(214311) != null, "Rallos Zek", 20);
                    await Away(214311);
                    Game().Quests!.Hurry("depop");
                    await until(() => Of(214056) != null && Of(214057) != null && Of(214052) != null && Of(214311) == null, "the guards to come back again", 40);
                    check(true, "a raid that takes too long for the brothers or for Rallos Zek can start over");
                    await Kill(214056, 214057);
                }
                await Kill(214313, 214320);
                await Strike(214311, .55f);
                await Kill(214312);
                await Stays(214322);
                await Say(214322, "Hail");
                await Is("zeks", "7", "the guards, the brothers and Rallos Zek fall one after the other");
                break;
            case "terris":
                await Kill(221041);
                await Stays(221042);
                await Say(221042, "Hail");
                await Is("thelin", "3", "Terris Thule falls");
                await GoTranquility();
                await Say(203374, "Hail");
                await Is("thelin", "4", "Elder Poxbourne can sleep");
                break;
            case "marr":
                // Nobody can fight him before his three guards are dead.
                int marr = 220020;
                await Meet(marr);
                foreach (int guard in Game().Content.Npcs.Where(n => n.IsAlive && n.Name.Contains("of Marr")).Select(n => n.Def.NpcTypeId).Distinct().ToList()) await Kill(guard);
                await Kill(marr);
                await Stays(220025);
                await Say(220025, "Hail");
                await Is("mmarr", "1", "Lord Mithaniel Marr falls and gives his half of the cipher");
                await Is("mmarr_book", "1", "and the book");
                break;
            case "fire":
                int[] doomfire = [217417, 217418, 217419, 217420, 217421, 217422, 217425, 217426, 217427, 217453, 217428, 217429, 217432, 217433];
                await Kill(217050);
                await Clear([217417], () => Of(217425) != null || Of(217417) == null, "the first wave has begun", 60);
                if (Friend == null)
                {
                    await Sleep();
                    await until(() => Of(217050) != null && Of(217417) == null, "the Guardian of Doomfire, whose event was not over", 10);
                    check(true, "after a pause in the middle the Guardian of Doomfire stands there again, and nobody else");
                    await Kill(217050);
                }
                await Clear(doomfire, () => Of(217440) != null, "three waves lead to Fennin Ro", 200);
                await Kill(217440);
                await Stays(217454);
                await Say(217454, "Hail");
                await Holds(29147, "Fennin Ro falls and leaves the Globe of Dancing Flame");
                break;
            case "air":
                if (Friend == null)
                {
                    // Down to nobody on the island of the phoenixes, and the way to its avatar.
                    await Clear([215026, 215450, 215430, 215027, 215058, 215028, 215324, 215397, 215398, 215429], () => Of(215399) != null, "the island of the phoenixes leads to Melernil", 120);
                    await Kill(215399);
                    await Stays(215393);
                }
                await Kill(215056);
                await Stays(215432);
                await Say(215432, "Hail");
                await Holds(29164, "Xegony falls and leaves the Amorphous Cloud of Air");
                break;
            case "water":
                int[] minions = [216257, 216260, 216258], three = [216236, 216245, 216247];
                await Kill(216053);
                await until(() => Of(216257) != null, "the minions of vapor", 20);
                if (Friend == null)
                {
                    Game().Quests!.Hurry("fail");
                    await until(() => Of(216048) == null && Of(216257) == null, "Coirnav to send the raid away", 20);
                    var gone = Game().Content.Npcs.First(n => n.Def.Point?.Id == 365647);
                    check(gone.RespawnTimer > 0, $"after 15 minutes the raid has lost, and Coirnav comes back in {gone.RespawnTimer / 3600:0.0} hours");
                    gone.RespawnTimer = 1;
                    await until(() => Of(216048) != null && Of(216053) != null, "Coirnav and his guardian", 20);
                    await wait(1);
                    await Kill(216053);
                    await until(() => Of(216257) != null, "the minions of vapor", 20);
                    Game().Quests!.Hurry("phase1.2");
                    Game().Quests!.Hurry("phase1.3");
                    await until(() => Of(216260) != null && Of(216258) != null, "the minions of ice and water", 20);
                }
                await Clear([.. minions, .. three], () => Of(216048) is { } lord && Game().MobOf(lord) is { IsShielded: false, DebugUnkillable: false }, "75 minions fall and Coirnav can be fought", 420);
                await Clear(three, () => three.All(t => Of(t) == null) && Of(216256) != null, "Pwelon, Nrinda and Vamuil fall, and he calls his defenders", 60);
                await Kill(216048);
                await Stays(216266);
                await Say(216266, "Hail");
                await Holds(29163, "Coirnav falls and leaves the Sphere of Coalesced Water");
                break;
            case "earth":
                await Clear([218022, 218366, 218367, 218413, 218414, 218415, 218421], () => Of(218413) != null || Of(218415) != null, "the ring of dust leads to its warder", 120);
                await Kill(Of(218413) != null ? 218413 : 218415);
                await Clear([218019, 218362], () => Of(218363) != null || Of(218364) != null, "the ring of vines leads to Derugoak", 120);
                await Kill(Of(218363) != null ? 218363 : 218364);
                if (Friend == null)
                {
                    // Half of the third ring, and then a pause.
                    await Clear([218317], () => Game().Content.Npcs.Count(n => n.IsAlive && n.Def.NpcTypeId == 218317) <= 4, "most of the mud walkers are dead", 60);
                    await Sleep();
                    await wait(1);
                    check(Game().Content.Npcs.Count(n => n.IsAlive && n.Def.NpcTypeId == 218317) >= 16, "after a pause the ring of mud can begin again");
                    check(Game().Content.Npcs.Count(n => n.IsAlive && n.Def.NpcTypeId is 218019 or 218022) == 0, "the rings that are over stay over");
                }
                await Clear([218317, 218418, 218358, 218359, 218361], () => Of(218360) != null || Of(218365) != null, "the ring of mud leads to its monster", 300, 218357);
                await Kill(Of(218360) != null ? 218360 : 218365);
                await Clear([218030, 218031, 218032, 218033, 218369, 218371, 218372], () => Of(218374) is { } rock && Game().MobOf(rock) is { IsShielded: false, DebugUnkillable: false } || Of(218373) != null, "the ring of stone leads to Peregrin", 300, 218370);
                await Kill(Of(218374) != null ? 218374 : 218373);
                await Stays(218375);
                await Kill(218375);
                await Stays(218398);
                await Say(218398, "Hail");
                await Is("earthb_key", "1", "four rings, and the Arbitor falls");
                await Next("poearthb", () => Door(9), open: true);
                break;
            case "ragrax":
                int Council() => Game().Content.Npcs.Count(n => n.IsAlive && n.Def.NpcTypeId is 222003 or 222039);
                check(Council() == 12, "twelve councilmen");
                await Clear([222003, 222039], () => Council() <= 5, "seven of them fall", 60);
                if (Friend == null)
                {
                    int left = Council();
                    await Sleep();
                    await wait(1);
                    check(Council() == left && left > 0, $"after a pause {left} are left");
                    foreach (var npc in Game().Content.Npcs.Where(n => n.IsAlive && n.Def.NpcTypeId is 222003 or 222039).ToList()) npc.CurrentHp = npc.MaxHp;
                }
                await Clear([222003, 222039], () => Of(222040) != null, "the last of the council calls the Avatar of Earth", 60);
                await Stays(222040, locked: false);
                await Kill(222040);
                await Stays(222041);
                await Say(222041, "Hail");
                await Holds(29146, "the Avatar of Earth falls and leaves the Mound of Living Stone");
                break;
            case "solusek":
                foreach (var (room, types, door) in new (string, int[], int)[]
                {
                    ("Xuzl", [212055], 12), ("Arlyxir", [212023], 7), ("Dresolik", [212046, 212408], 10), ("Rizlona", [212026, 212407], 6), ("Jiva", [212014], 11),
                })
                {
                    await Kill(types);
                    await Stays(room switch { "Xuzl" => 212410, "Arlyxir" => 212411, "Dresolik" => 212414, "Rizlona" => 212413, _ => 212412 });
                    await Click(door);
                    GD.Print($"COPIES      {room}: {Mark(Mine, "sol_room")} {Mark(_theirs, "sol_room")}");
                }
                await Is("sol_room", "11111", "five rooms, five cauldrons");
                await Click(44);
                check(Of(212025) is { } ro && app.World!.Player!.GlobalPosition.DistanceTo(At(ro)) < 240, "the runes lead to Solusek Ro");
                await Next("pofire", () => Line("pofire"), open: false);
                await Kill(212025);
                await Stays(212420);
                await Say(212420, "Hail");
                await Is("pofire", "2", "Solusek Ro falls");
                await Next("pofire", () => Line("pofire"), open: true);
                break;
        }
        if (Friend != null) Friend.Shared -= Hear;
        Game().RaidWaits.Clear();
    }
}
