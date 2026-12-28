using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Content;
using CampCheck.Game.Quests;
using CampCheck.Net;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Creatures that quest scripts change, and zones that an event in another zone changes. CAMP_CHECK_SHAPES_ONLY takes a zone code:
/// airplane, potorment, poeartha or potimeb for looks, thurgadina or thurgadinb for the lost ring war. Everything runs in a world
/// of one's own and on a server, with a game beside it that hears the server.
/// </summary>
internal static class ShapeChecks
{
    private const float Step = .1f;
    private static string _folder = "";

    private static (int Living, int Dead) War(string zone) => zone == "thurgadina" ? (1, 2) : (4, 5);
    private static void Lose(string folder, string zone)
    {
        var (living, dead) = War(zone);
        ZoneOrders.Add(folder, zone, living, 0);
        ZoneOrders.Add(folder, zone, living, 1);
        ZoneOrders.Add(folder, zone, dead, 1);
    }

    /// <summary>The war is lost before the player comes to town.</summary>
    internal static void Prepare(string zone)
    {
        _folder = Directory.CreateTempSubdirectory("eq-shapes-").FullName;
        CharacterSave.TestFolder = _folder;
        if (zone.StartsWith("thurgadin")) Lose(WorldSave.DirectoryPath, zone);
    }

    internal static async Task<bool> RunAsync(Node host, CmdLineOptions opts, string cache, string assets, GameplaySession game, WorldSession world)
    {
        var errors = new List<string>();
        string zone = world.ZoneCode;
        game.Quests!.Complained += errors.Add;
        game.Character.DebugUnkillable = true;
        void Alone(float seconds)
        {
            for (float t = 0; t < seconds; t += Step)
            {
                game.TickForTest(Step, 1);
                if (!world.Player!.IsDead) world.Player.TeleportTo(new Vector3(0, 3000, 0));
            }
        }
        Alone(3);
        if (zone.StartsWith("thurgadin")) CheckFallen(game, "alone", errors, Alone);
        else CheckLooks(game, "alone", errors, Alone, null);

        string folder = Path.Combine(_folder, "server");
        var told = new List<byte[]>();
        async Task<SharedZone> Open()
        {
            var opened = await SharedZone.OpenAsync(host, opts, cache, assets, zone, folder, (to, data, _) => { if (to == 1) told.Add(data); });
            await host.ToSignal(host.GetTree(), SceneTree.SignalName.PhysicsFrame);
            opened.Game.Quests!.Complained += errors.Add;
            foreach (ushort id in new ushort[] { 1, 2 })
                opened.Join(id, new PlayerLook("Player" + (id == 1 ? "a" : "b"), (byte)RaceId.Human, (byte)ClassId.Warrior, (byte)GenderId.Male, 0, 60), new PlayerMove(0, 0, 3000, 0, 0, 0, 100));
            return opened;
        }
        void Hear()
        {
            foreach (byte[] data in told.ToList()) { var r = Wire.Open(data); game.HearZone((Msg)r.ReadByte(), r); }
            told.Clear();
        }
        told.Add(Wire.Pack(Msg.Zone, w => w.Write(true)));
        var shared = await Open();
        void Served(float seconds)
        {
            for (float t = 0; t < seconds; t += Step) shared.Tick(Step);
            Hear();
        }
        if (!zone.StartsWith("thurgadin"))
        {
            Served(3);
            CheckLooks(shared.Game, "on a server", errors, Served, game);
        }
        else
        {
            Served(3);
            CheckTown(shared.Game, "on a server before the war", errors, lost: false, game);
            var (living, dead) = War(zone);
            // Somebody is in town while the war is lost, as the server passes it on.
            Lose(folder, zone);
            shared.Obey(living, 0);
            shared.Obey(living, 1);
            shared.Obey(dead, 1);
            Served(4);
            CheckFallen(shared.Game, "on a server, awake", errors, Served, game, keep: true);
            shared.Close();
            shared = await Open();
            Served(4);
            CheckFallen(shared.Game, "on a server, asleep since", errors, Served, game, keep: true);
            shared.Close();
            // Nobody comes back until long after.
            string orders = Path.Combine(folder, "orders.json");
            File.WriteAllText(orders, System.Text.RegularExpressions.Regex.Replace(File.ReadAllText(orders), "\"AtMs\":\\d+", "\"AtMs\":1000"));
            shared = await Open();
            Served(4);
            CheckTown(shared.Game, "on a server, two hours later", errors, lost: false, game);
        }
        shared.Drop();
        try { Directory.Delete(_folder, true); } catch (IOException) { }
        return QuestChecks.Report(zone, errors) == 0;
    }

    // ---- a lost war

    private static void CheckFallen(GameplaySession game, string where, List<string> errors, Action<float> pass, GameplaySession? seen = null, bool keep = false)
    {
        CheckTown(game, where, errors, lost: true, seen);
        // Longer than anybody there usually needs to come back.
        pass(300);
        CheckTown(game, where + ", later", errors, lost: true, seen);
        if (keep) return;
        game.StartOver();
        pass(3);
        CheckTown(game, where + ", started over", errors, lost: false, seen);
    }

    private static void CheckTown(GameplaySession game, string where, List<string> errors, bool lost, GameplaySession? seen)
    {
        var (living, dead) = War(game.Content.Zone.ZoneCode);
        var people = game.Content.Populated.Where(n => n.Def.Point!.Condition == living && !n.Lost).ToList();
        var bodies = game.Content.Populated.Where(n => n.Def.Point!.Condition == dead && !n.Lost).ToList();
        // Whoever is still on the way home goes as soon as they arrive.
        int up = people.Count(n => n.IsAlive && !(n.Cleared && n.Busy)), down = bodies.Count(n => n.IsAlive), lying = bodies.Count(n => n is { IsAlive: true, Rest: CreatureLooks.Lying });
        GD.Print($"SHAPES {where}: {up} of {people.Count} townspeople, {down} of {bodies.Count} dead, {lying} of them lie");
        if (people.Count < 50 || bodies.Count < 30) errors.Add($"{where}: the town is missing");
        if (lost ? up > 0 : up < people.Count * .8) errors.Add($"{where}: {up} of {people.Count} townspeople live");
        if (lost ? down < bodies.Count || lying < down : down > 0) errors.Add($"{where}: {down} of {bodies.Count} bodies, {lying} lie");
        if (seen == null) return;
        int differ = people.Concat(bodies).Count(n => seen.Content.FindNpc(n.Id) is not { } same || same.IsAlive != n.IsAlive || same.IsAlive && same.Rest != n.Rest);
        if (differ > 0) errors.Add($"{where}: a player sees {differ} of them otherwise");
        foreach (var body in bodies.Where(n => n.IsAlive).Take(3)) Shown(seen, body, AvatarAnimState.Death, where, errors);
    }

    private static void Shown(GameplaySession game, SpawnedNpc npc, AvatarAnimState? state, string where, List<string> errors)
    {
        game.Actors.Sync(.1f, new Vector3(npc.WorldX, npc.WorldY, npc.WorldZ));
        game.Actors.Sync(.1f, new Vector3(npc.WorldX, npc.WorldY, npc.WorldZ));
        if (state != null && game.Actors.ActOf(npc.Id) != state) errors.Add($"{where}: {npc.Name} should be seen as {state}, not {game.Actors.ActOf(npc.Id)?.ToString() ?? "nothing"}");
    }

    // ---- looks

    private static void CheckLooks(GameplaySession game, string where, List<string> errors, Action<float> pass, GameplaySession? seen)
    {
        var world = game.Quests!.World;
        SpawnedNpc? Bring(int type)
        {
            if (game.Quests.OfType(type).FirstOrDefault() is { } there) return there;
            var made = world.Spawn(type, 0, new EqPlace(100, 100, 20, 0));
            if (made == null) errors.Add($"{where}: no creature {type}");
            pass(1);
            return made;
        }
        void Is(SpawnedNpc npc, string what, string model, float size, int skin, int head, int race)
        {
            foreach (var one in seen == null ? new[] { npc } : [npc, seen.Content.FindNpc(npc.Id) ?? npc])
            {
                var (s, h) = ActorModels.LookOf(game.Content.Zone.ZoneCode, one.Def);
                if (one.Def.ModelCode != model || MathF.Abs(one.Def.HeightFeet - size) > .1f || s != skin || h != head || one.Def.Kin.Race != race)
                    errors.Add($"{where}: {npc.Name} {what} is {one.Def.ModelCode} {one.Def.HeightFeet} feet, look {s}/{h}, race {one.Def.Kin.Race}{(one == npc ? "" : ", as a player sees it")}. Expected {model} {size} {skin}/{head} {race}");
            }
            if (seen != null && seen.Content.FindNpc(npc.Id) == null) errors.Add($"{where}: the player does not see {npc.Name}");
            Shown(seen ?? game, npc, null, where, errors);
            GD.Print($"SHAPES {where}: {npc.Name} {what}: {npc.Def.ModelCode} {npc.Def.HeightFeet} feet {skin}/{head}");
        }
        void Script(SpawnedNpc npc, string lua) { game.Quests.Run(npc, lua); pass(.5f); }

        switch (game.Content.Zone.ZoneCode)
        {
            case "airplane":
                if (Bring(614) is not { } wisp) return;
                Is(wisp, "comes up", "wil", 4, 1, 1, 69);
                Script(wisp, "e.self:SetAppearance(1)");
                Rests(wisp, CreatureLooks.Sitting, AvatarAnimState.Sit);
                Script(wisp, "e.self:SetAppearance(3)");
                Rests(wisp, CreatureLooks.Lying, AvatarAnimState.Death);
                Script(wisp, "e.self:SetAppearance(0)");
                Rests(wisp, CreatureLooks.Standing, AvatarAnimState.Idle);
                break;
            case "potorment":
                if (Bring(207004) is not { } maareq) return;
                pass(3);
                Script(maareq, "e.self:SetTexture(0); e.self:SetRace(281); e.self:SetGender(2); e.self:ChangeSize(12)");
                Is(maareq, "grows", "moi", 12, 0, 0, 281);
                Script(maareq, "e.self:SetTexture(16); e.self:SetRace(1); e.self:SetGender(0); e.self:ChangeSize(7)");
                Is(maareq, "calms down", "hum", 7, 16, 16, 1);
                Script(maareq, "e.self:SetRace(281)");
                // The next one is himself again.
                game.Content.Vanish(maareq, waits: false);
                pass(1);
                if (!maareq.IsAlive) game.Content.Refill(maareq);
                pass(1);
                Is(maareq, "comes up again", "hum", 7, 16, 0, 1);
                break;
            case "poeartha":
                if (Bring(218367) is not { } soil) return;
                Is(soil, "comes up", "eel", 12, 0, 0, 209);
                Script(soil, "if e.self:GetRace() == 209 then e.self:SetRace(233) end e.self:ChangeSize(12)");
                Is(soil, "as dust", "gsn", 12, 0, 0, 233);
                Script(soil, "if e.self:GetRace() == 233 then e.self:SetRace(209) end");
                Is(soil, "as earth", "eel", 12, 0, 0, 209);
                break;
            case "potimeb":
                if (Bring(223008) is not { } quarm) return;
                for (int head = 1; head <= 3; head++)
                {
                    Script(quarm, $"e.self:SendIllusionPacket({{race=304,gender=2,texture=254,helmtexture={head},size=70}})");
                    Is(quarm, $"without {head} heads", "tmt", 70, 0, head, 304);
                }
                Script(quarm, "e.self:SendIllusionPacket({race=304,gender=2,texture=254,helmtexture=0,size=70})");
                Is(quarm, "whole again", "tmt", 70, 0, 0, 304);
                break;
        }

        void Rests(SpawnedNpc npc, int rest, AvatarAnimState shown)
        {
            var one = seen?.Content.FindNpc(npc.Id) ?? npc;
            if (one.Rest != rest) errors.Add($"{where}: {npc.Name} rests as {one.Rest}, not {rest}");
            Shown(seen ?? game, one, shown, where, errors);
        }
    }
}
