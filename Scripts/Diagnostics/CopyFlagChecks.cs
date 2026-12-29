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
    internal OnlineClient? Friend { get; init; }
    internal string FriendId { get; init; } = "";
    internal PlayerLook? FriendLook { get; init; }
    /// <summary>Asks the server for the friend which copy of this entrance is theirs.</summary>
    internal Func<RaidGate, Task<(string Place, string Why)>>? FriendAsks { get; init; }

    private QuestMemory _theirs = new();
    private GameplaySession Game() => app.World!.Gameplay!;
    private QuestMemory Mine => Game().QuestRecord.Memory;
    private static Vector3 At(SpawnedNpc npc) => new(npc.WorldX, npc.WorldY, npc.WorldZ);
    private static string Mark(QuestMemory memory, string name) => memory.For(0, 0, 0).Where(m => m.Name == name).Select(m => m.Value).FirstOrDefault() ?? "";
    private SpawnedNpc? Of(int type) => Game().Content.Npcs.LastOrDefault(n => n.IsAlive && n.Def.NpcTypeId == type);

    private void Hear(Msg kind, BinaryReader r)
    {
        if (kind == Msg.Deed && (Deed)r.ReadByte() == Deed.Memory) _theirs = JsonSerializer.Deserialize<QuestMemory>(r.ReadString())!;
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

    /// <summary>Whoever gives the flag, or leads on to the next boss, is still there an hour later.</summary>
    private async Task Stays(int type)
    {
        // On a server the scripts are out of reach here. The cauldrons have no body.
        if (Friend != null) return;
        SpawnedNpc? There() => Game().Quests!.OfType(type).FirstOrDefault();
        await until(() => There() != null, "creature " + type, 20);
        await wait(.3);
        Game().Quests!.Hurry("depop");
        await wait(.5);
        check(There() != null, $"{There()?.Name ?? type.ToString()} waits for everybody, however long that takes");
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

    internal async Task Run(RaidGate gate)
    {
        GD.Print($"COPIES -- the flags of {gate.Name}{(Friend != null ? " for two" : "")}");
        if (Friend != null) Friend.Shared += Hear;
        await GoTranquility();
        foreach (var memory in new[] { Mine, _theirs })
        {
            PlaneAccess.SetAll(memory, false);
            foreach (string name in new[] { "fuirstel", "thelin", "zeks", "mavuin", "tylis", "saryrn", "karana", "pofire", "sol_room", "grummus", "aerindar", "bertox_key" }) memory.Forget(name, 0, 0);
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
                _ => Array.Empty<(string, string)>(),
            }) memory.Set(name, value, 0, 0, 0);
        }
        Game().Character.SetLevel(50);
        if (gate.Key == "behemoth") await Next("potactics", () => Door(24), open: false);
        if (gate.Key == "bertoxxulous") await Next("potorment", () => Door(93), open: false);
        Game().Travel(gate.In, onFoot: true);
        check(Game().Gate.Visible, "the way into " + gate.Name + " asks where to");
        await Private(gate);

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
                await Stays(200267);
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
