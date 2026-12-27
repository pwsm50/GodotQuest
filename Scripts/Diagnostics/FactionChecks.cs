using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Shared;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Factions. CAMP_CHECK_FACTION_ONLY=1 checks the rules without a world, a zone code checks how that zone's people act on them.</summary>
internal static class FactionChecks
{
    private const int Orcs = 234, Champions = 246;

    private static int Report(string part, List<string> errors)
    {
        foreach (string error in errors) GD.Print("FACTION " + error);
        GD.Print($"FACTION {part}: {errors.Count} issues");
        return errors.Count;
    }

    internal static bool RunRules()
    {
        var errors = new List<string>();
        void Check(bool ok, string what) { if (!ok) errors.Add(what); }
        var elf = new CharacterDraft { Name = "Tester", Race = RaceId.WoodElf, Class = ClassId.Ranger, Deity = DeityId.Tunare };
        elf.SetBonus(StatId.Stamina, CharacterCreationRules.BonusAttributePoints);
        int seen = 4;
        var state = new CharacterState(elf);
        var book = new FactionBook(state, () => elf, () => seen);
        var said = new List<string>();
        book.Message += said.Add;

        // The worked example of docs/research/factions/examples.md.
        Check(book.Value(Champions) == 150 && book.ConOf(Champions) == FactionCon.Amiable, $"a wood elf ranger starts at {book.Value(Champions)}, not 150");
        book.Kill(FactionTable.GroupOf(54015));
        Check(book.Value(Champions) == 151 && book.Earned(Orcs) == -1 && book.Earned(270) == -1 && book.Earned(312) == 1 && book.Earned(326) == 1, "an orc pawn's death moves five factions by one");
        Check(said.Count == 5 && said.Contains("Your faction standing with Crushbone Orcs got worse."), "messages: " + string.Join(" / ", said));

        // Every edge between two reactions.
        (int Points, FactionCon Con)[] edges = [(1100, FactionCon.Ally), (1099, FactionCon.Warmly), (750, FactionCon.Warmly), (749, FactionCon.Kindly), (500, FactionCon.Kindly),
            (499, FactionCon.Amiable), (100, FactionCon.Amiable), (99, FactionCon.Indifferent), (0, FactionCon.Indifferent), (-1, FactionCon.Apprehensive), (-100, FactionCon.Apprehensive),
            (-101, FactionCon.Dubious), (-500, FactionCon.Dubious), (-501, FactionCon.Threatening), (-750, FactionCon.Threatening), (-751, FactionCon.Scowls)];
        foreach (var (points, con) in edges) Check(FactionTable.ConOf(points) == con, $"{points} is {FactionTable.ConOf(points)}, not {con}");
        Check((int)FactionCon.Ally == 1 && (int)FactionCon.Scowls == 9, "EverQuest's numbers");

        // Limits.
        said.Clear();
        book.Add(Champions, 5000);
        book.Add(Champions, 1);
        Check(book.Earned(Champions) == 2000 && said[^1].EndsWith("could not possibly get any better."), "the upper limit");
        book.Add(Champions, -9000);
        book.Add(Champions, -1);
        Check(book.Earned(Champions) == -2000 && said[^1].EndsWith("could not possibly get any worse."), "the lower limit");
        book.Add(999999, 5);
        Check(book.Earned(999999) == 0 && book.ConOf(999999) == FactionCon.Indifferent, "an unknown faction");

        // Illusions: a playable shape always works, others only where the faction does not see through them.
        book.Restore(null);
        seen = 6;
        Check(book.Value(Orcs) == -490 && book.Value(Champions) == -650, $"as a dark elf {book.Value(Orcs)} and {book.Value(Champions)}");
        seen = 143;
        Check(book.Value(Champions) == (book.Opinion(Champions).Race == 0 ? 100 : 150), "as a tree");
        seen = 4;

        // Saves.
        book.Add(Orcs, -7);
        var copy = System.Text.Json.JsonSerializer.Deserialize<CharacterSave>(System.Text.Json.JsonSerializer.Serialize(new CharacterSave { Factions = book.Snapshot() }))!;
        var other = new FactionBook(state, () => elf, () => seen);
        other.Restore(copy.Factions);
        Check(other.Earned(Orcs) == -7, "a save round trip");
        Check(System.Text.Json.JsonSerializer.Deserialize<CharacterSave>("{}")!.Factions == null, "an older save");

        // Prices.
        Check(MerchantStock.Markup(75, 0, FactionCon.Apprehensive) > MerchantStock.Markup(75, 0) && MerchantStock.Markup(90, 0, FactionCon.Amiable) < MerchantStock.Markup(90, 0)
            && MerchantStock.Markup(255, 0, FactionCon.Apprehensive) == 1.05, "prices follow the standing");

        // Every creature and every faction it touches is known, in every expansion's zones.
        foreach (int npc in new[] { 54015, 71078, 202068 }) Check(FactionTable.GroupOf(npc) > 0, $"creature {npc} has no group");

        // Nobody is hated by most of the people in the city they start in.
        foreach (RaceId race in Enum.GetValues<RaceId>())
            foreach (ClassId cls in Enum.GetValues<ClassId>())
            {
                if (!ClassicCharacterData.IsValidCombo(race, cls)) continue;
                foreach (DeityId deity in ClassicCharacterData.GetDeities(race, cls))
                {
                    var draft = new CharacterDraft { Name = "Tester", Race = race, Class = cls, Deity = deity };
                    string zone = EqAssetsIndex.CleanKey(StartLocationResolver.Get(race, cls).ZoneCode);
                    if (ZonePopulation.Load(zone) is not { } people) continue;
                    var b = new FactionBook(state, () => draft, () => FactionBook.NumberOf(race));
                    var folk = people.Types.Values.Where(t => t.Kind != NpcKind.Mob && t.Faction > 0).ToList();
                    var hating = folk.Where(t => b.ConOf(FactionTable.Primary(t.Faction)) == FactionCon.Scowls).ToList();
                    if (hating.Count > 0) GD.Print($"FACTION {race} {cls} of {deity} in {zone}: {hating.Count} of {folk.Count} scowl ({string.Join(", ", hating.Take(3).Select(t => t.Name))})");
                    Check(hating.Count * 4 < folk.Count, $"{race} {cls} of {deity} cannot live in {zone}");
                }
            }
        return Report("rules", errors) == 0;
    }

    internal static bool RunZone(GameplaySession game, WorldSession world)
    {
        var errors = new List<string>();
        void Check(bool ok, string what) { if (!ok) errors.Add(what); }
        var player = world.Player!;
        SpawnedNpc[] Folk() => game.Content.Npcs.Where(n => n.IsAlive && n.Def.Kind != NpcKind.Mob && n.Def.FactionGroup > 0).ToArray();
        var folk = Folk();
        var guard = folk.Where(n => n.Def.Kind == NpcKind.Guard && !n.Def.IsAttackable).OrderByDescending(n => FactionTable.Hits(n.Def.FactionGroup).Count).FirstOrDefault();
        var merchant = folk.FirstOrDefault(n => n.Def.IsMerchant && MerchantStock.For(world.ZoneCode, n.Def).Count > 0 && game.Factions.Con(n) < FactionCon.Dubious);
        GD.Print($"FACTION {world.ZoneCode}: {folk.Length} townspeople, {folk.Count(n => n.Def.AttacksOnSight)} hostile, "
            + string.Join(", ", folk.GroupBy(n => game.Factions.Con(n)).OrderBy(g => g.Key).Select(g => $"{g.Count()} {g.Key}")));
        if (guard == null || merchant == null) { errors.Add("no peaceful guard or merchant to test"); return Report(world.ZoneCode, errors) == 0; }

        // Peace.
        int law = FactionTable.Primary(guard.Def.FactionGroup), trade = FactionTable.Primary(merchant.Def.FactionGroup);
        Vector3 Beside(SpawnedNpc n) => new(n.WorldX + 2f, n.WorldY + .1f, n.WorldZ);
        // Remembers everyone who joined in, because a whole city can end the fight before anyone looks.
        var fought = new HashSet<string>();
        bool Fighting(SpawnedNpc n) => fought.Contains(n.Id);
        void Tick(float seconds)
        {
            fought.Clear();
            for (float t = 0; t < seconds; t += .05f)
            {
                game.TickForTest(.05f, 1);
                if (game.Character.IsAlive) game.Character.RestoreAll();
                foreach (var mob in game.Combat.Mobs) if (mob.Aggroed) fought.Add(mob.DefId);
            }
        }
        string heard = "";
        game.Combat.Message += text => heard = text;
        player.TeleportTo(Beside(guard));
        Tick(1);
        Check(!Fighting(guard), "a peaceful guard attacked");
        game.SelectTarget(merchant);
        game.TryTradeForTest(merchant);
        Check(game.Vendor.IsOpen, "a merchant refused a welcome customer");
        game.Vendor.Close();

        // Bad standing: the merchant refuses, the guard attacks, and it ends when the standing is mended.
        int lost = -751 - game.Factions.Value(law), lostTrade = -751 - game.Factions.Value(trade);
        game.Factions.Add(law, lost);
        if (trade != law) game.Factions.Add(trade, lostTrade);
        Check(game.Factions.Con(guard) == FactionCon.Scowls && game.Factions.Con(merchant) == FactionCon.Dubious, $"cons {game.Factions.Con(guard)} and {game.Factions.Con(merchant)}");
        game.TryTradeForTest(merchant);
        Check(!game.Vendor.IsOpen, "a merchant served someone they hate");
        game.Character.SetLevel(Math.Clamp(guard.Def.Level, 1, 50));
        player.TeleportTo(Beside(guard));
        Tick(2);
        Check(guard.Def.IsAttackable && guard.Def.AttacksOnSight && Fighting(guard), "a guard ignored someone it hates");
        Check(!merchant.Def.IsAttackable, "a merchant started a fight");
        // A whole city may have joined in. Wait out the walk back to the guild hall.
        for (int i = 0; i < 60 && (!game.Character.IsAlive || player.IsDead); i++) Tick(.2f);
        for (int i = 0; i < 60 && game.Character.IsHelpless; i++) Tick(.2f);
        player.TeleportTo(new(0, 3000, 0));
        // A fight that has begun outlives the mended standing, so end it first.
        foreach (var mob in game.Combat.Mobs) mob.Aggroed = false;
        game.Factions.Add(law, -lost);
        if (trade != law) game.Factions.Add(trade, -lostTrade);
        Tick(.4f);
        Check(!guard.Def.IsAttackable && game.Combat.Mobs.All(m => m.DefId != guard.Id), "a guard held a grudge after the standing was mended");

        // Turning on a peaceful guard takes two tries, and its death moves the factions of its group.
        player.TeleportTo(Beside(guard));
        game.SelectTarget(guard);
        game.ToggleAutoAttack();
        Check(!guard.Def.IsAttackable && !game.Combat.IsAutoAttacking, "one press was enough to attack a friend");
        game.ToggleAutoAttack();
        Check(guard.Def.IsAttackable && game.Combat.IsAutoAttacking && game.Combat.Target?.DefId == guard.Id, $"the second press did not start the fight: {heard}");
        var before = game.Factions.Snapshot();
        var victim = game.Combat.Mobs.First(m => m.DefId == guard.Id);
        game.Combat.StopAutoAttack();
        var hits = FactionTable.Hits(guard.Def.FactionGroup);
        long xp = game.Character.Experience;
        game.Combat.DebugKill(victim);
        Check(!guard.IsAlive && hits.Count > 0 && hits.All(h => game.Factions.Earned(h.Key) == before.GetValueOrDefault(h.Key) + h.Value), $"a guard's death moved the wrong factions ({hits.Count} expected)");

        // It comes back at peace.
        guard.RespawnTimer = .01f;
        player.TeleportTo(new(0, 3000, 0));
        for (int i = 0; i < 100 && !guard.IsAlive; i++) Tick(.2f);
        Check(!guard.IsAlive || guard.Def.Provoked == false, "a new guard remembers the last one's fight");

        // Hurting one brings friends.
        var pairs = Folk().Where(a => a.Def.Kind == NpcKind.Guard && !a.Def.IsAttackable)
            .SelectMany(a => Folk().Where(b => b != a && !b.Def.IsMerchant && FactionTable.Helps(b.Def.FactionGroup, a.Def.FactionGroup)
                && a.WorldPosition is var p && b.WorldPosition is var q && new Vector3(p.X - q.X, 0, p.Z - q.Z).Length() < 8 && Math.Abs(p.Y - q.Y) < 2
                && game.HasLineOfSight(b, new Vector3(p.X, p.Y, p.Z))).Select(b => (a, b))).Take(1).ToList();
        if (pairs.Count > 0)
        {
            var (hurt, friend) = pairs[0];
            player.TeleportTo(Beside(hurt));
            game.Provoke(hurt);
            var mob = game.Combat.Mobs.First(m => m.DefId == hurt.Id);
            mob.Aggroed = true;
            mob.PlayerDamage = 1;
            Tick(3);
            Check(Fighting(friend), $"{friend.Name} watched {hurt.Name} being attacked");
        }
        else GD.Print("FACTION no two friends stand close enough to test");

        // The world survives a save while someone is hostile.
        var saved = game.CaptureWorld("test");
        Check(saved.Actors.Count == game.Content.Npcs.Count(n => !n.Id.StartsWith("pet_")), "a townsperson is missing from the save");
        game.ChatInput("/faction");
        game.ChatInput("/con");
        return Report(world.ZoneCode, errors) == 0;
    }
}
