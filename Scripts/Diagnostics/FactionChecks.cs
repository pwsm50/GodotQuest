using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Shared;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Factions. CAMP_CHECK_FACTION_ONLY=1 checks the rules without a world, a zone code checks how that zone's people act on them.</summary>
internal static class FactionChecks
{
    /// <summary>Attack keys, a player's blow, a quest script and a scripted duel all leave a merchant alone. Everything that hurts needs a place in combat, which a merchant never gets.</summary>
    internal static void Untouchable(GameplaySession game, SpawnedNpc merchant, Action<bool, string> check)
    {
        game.Combat.StopAutoAttack();
        game.SelectTarget(merchant);
        for (int i = 0; i < 3; i++) game.ToggleAutoAttack();
        check(!game.Combat.IsAutoAttacking && game.Combat.Target == null, $"{merchant.Name} was attacked");
        game.Provoke(merchant);
        check(game.Challenge(merchant) == null && game.MobOf(merchant) == null, $"{merchant.Name} got a place in combat");
        // What an older version or a script may have left behind.
        (bool provoked, bool? hostile) = (merchant.Def.Provoked, merchant.Def.Hostile);
        (merchant.Def.Provoked, merchant.Def.Hostile) = (true, true);
        check(!merchant.Def.IsAttackable, $"{merchant.Name} can be attacked once provoked");
        (merchant.Def.Provoked, merchant.Def.Hostile) = (provoked, hostile);
        game.SelectTarget(null);
    }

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

        // An earth elemental, the only elemental a player can become, is family to the brownies.
        seen = 75;
        Check(book.Opinion(65).Race == 0, $"brownies give an earth elemental {book.Opinion(65).Race}");
        seen = 4;

        // Alliance and its kind: one faction at a time, the stronger one counts, 300 at most but for guides, and nothing of it is earned or saved.
        int plain = book.Value(Orcs);
        book.Befriend(Orcs, 100);
        Check(book.Value(Orcs) == plain + 100 && book.OwnValue(Orcs) == plain && book.Earned(Orcs) == 0, "Alliance adds 100");
        book.Befriend(Orcs, 510);
        Check(book.Value(Orcs) == plain + 300, "a high-level song stops at 300");
        book.Befriend(Orcs, 100);
        Check(book.Value(Orcs) == plain + 300, "a weaker spell replaced a stronger one");
        book.Befriend(Champions, 2200);
        Check(book.Value(Orcs) == plain && book.Value(Champions) == 150 + 2200, "a second faction ends the first");
        book.Befriend(Orcs, 0);
        Check(AbilityDatabase.Get("enchanter_alliance")!.GoodwillAt(50) == 100 && AbilityDatabase.Get("bard_cindas_carillon")!.GoodwillAt(11) == 120
            && AbilityDatabase.Get("bard_melody")!.GoodwillAt(50) == 0, "the points of the spells");

        // Those who change sides by script end up where the research says.
        Check(FactionTable.Primary(79) == 5017 && book.ConOf(5017) == FactionCon.Scowls, "Captain Klunga's second side attacks everyone");
        Check(FactionTable.Primary(1006) == 5033, "Nitram Anizok's second side");
        Check(FactionTable.KeptBack(55144) is { Count: > 0 } && FactionTable.Mark == -100, "what merchants keep back");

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
        GuardChecks.Rules(Check);
        return Report("rules", errors) == 0;
    }

    internal static bool RunZone(GameplaySession game, WorldSession world)
    {
        var errors = new List<string>();
        void Check(bool ok, string what) { if (!ok) errors.Add(what); }
        var player = world.Player!;
        // Has no peaceful town to test, but many kinds of creatures that move a standing.
        if (world.ZoneCode == "feerrott")
        {
            KillLines(game, Check);
            return Report(world.ZoneCode, errors) == 0;
        }
        SpawnedNpc[] Folk() => game.Content.Npcs.Where(n => n.IsAlive && n.Def.Kind != NpcKind.Mob && n.Def.FactionGroup > 0).ToArray();
        var folk = Folk();
        var guard = folk.Where(n => n.Def.IsPeacefulGuard).OrderByDescending(n => FactionTable.Hits(n.Def.FactionGroup).Count).FirstOrDefault();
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
        // Ends every fight with the player and waits out a death, which would move them later.
        void Breathe()
        {
            for (int quiet = 0, i = 0; quiet < 20 && i < 200; i++)
            {
                player.TeleportTo(new(0, 3000, 0));
                foreach (var mob in game.Combat.Mobs) mob.Aggroed = false;
                Tick(.2f);
                quiet = game.Character.IsAlive && !player.IsDead && !game.Character.IsHelpless ? quiet + 1 : 0;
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
        Untouchable(game, merchant, Check);
        Tick(1);
        Check(!Fighting(merchant) && merchant.CurrentHp == merchant.MaxHp, "a merchant fought or was hurt");
        foreach (var other in game.Content.Npcs.Where(n => n.IsAlive && n.Def.IsMerchant))
            Check(!other.Def.IsAttackable && game.MobOf(other) == null, $"{other.Name} sells things and can be attacked");

        // Alliance lifts the target's regard, needs a target, and ends when another faction is won over.
        // Cast beside someone with no enemy of the player's in reach, who would interrupt it.
        var calm = folk.FirstOrDefault(n => n.IsAlive && FactionTable.Primary(n.Def.FactionGroup) > 0 && !game.Content.Npcs.Any(o => o.IsAlive && (o.Def.AttacksOnSight || o.Def.Wary)
            && (o.WorldPosition - n.WorldPosition).Length() < 40f));
        if (calm != null)
        {
            int liked = FactionTable.Primary(calm.Def.FactionGroup), regard = game.Factions.Value(liked);
            game.Character.SetAllAbilities(true);
            for (int i = 0; i < 5 && game.Factions.Value(liked) == regard; i++)
            {
                player.TeleportTo(Beside(calm));
                Tick(.1f);
                game.SelectTarget(calm);
                game.Combat.TryUseAbility("enchanter_alliance");
                Tick(5);
            }
            Check(game.Factions.Value(liked) == regard + 100, $"Alliance moved {calm.Name} from {regard} to {game.Factions.Value(liked)}: {heard}");
            game.SelectTarget(null);
            Check(!game.Combat.TryUseAbility("enchanter_alliance"), "Alliance needs a target");
            game.Factions.Befriend(0, 0);
            Check(game.Factions.Value(liked) == regard, "Alliance outlived its faction");
            game.Character.SetAllAbilities(false);
        }
        else GD.Print("FACTION nobody stands clear of the player's enemies, so Alliance is not tested here");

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
        Check(!guard.Def.IsPeacefulGuard && guard.Def.AttacksOnSight && Fighting(guard), "a guard ignored someone it hates");
        Check(!merchant.Def.IsAttackable, "a merchant started a fight");
        Untouchable(game, merchant, Check);
        // A whole city may have joined in. Wait out the walk back to the guild hall.
        Breathe();
        // A fight that has begun outlives the mended standing, so end it first.
        foreach (var mob in game.Combat.Mobs) mob.Aggroed = false;
        game.Factions.Add(law, -lost);
        if (trade != law) game.Factions.Add(trade, -lostTrade);
        Tick(.4f);
        Check(guard.Def.IsPeacefulGuard && !guard.Def.AttacksOnSight, "a guard held a grudge after the standing was mended");

        // Turning on a peaceful townsperson takes two tries.
        Breathe();
        if (Folk().FirstOrDefault(n => !n.Def.IsAttackable && !n.Def.IsMerchant && !n.Def.IsGuildMaster) is { } friendly)
        {
            player.TeleportTo(Beside(friendly));
            game.SelectTarget(friendly);
            game.ToggleAutoAttack();
            Check(!friendly.Def.IsAttackable && !game.Combat.IsAutoAttacking, "one press was enough to attack a friend");
            game.ToggleAutoAttack();
            Check(friendly.Def.IsAttackable && game.Combat.IsAutoAttacking && game.Combat.Target?.DefId == friendly.Id, $"the second press did not start the fight with {friendly.Name}: {heard}, alive {game.Character.IsAlive}, dead {player.IsDead}, attackable {friendly.Def.IsAttackable}, attacking {game.Combat.IsAutoAttacking}, target {game.Combat.Target?.Name}, {friendly.CurrentHp}");
            game.Combat.StopAutoAttack();
            Breathe();
        }

        // A guard takes one, and its death moves the factions of its group.
        GuardChecks.Fight(game, world, guard, Check, Tick, Breathe);
        var before = game.Factions.Snapshot();
        var victim = game.Combat.Mobs.First(m => m.DefId == guard.Id);
        game.Combat.StopAutoAttack();
        var hits = FactionTable.Hits(guard.Def.FactionGroup);
        game.Character.SetLevel(Math.Clamp(guard.Def.Level, 1, 50));
        long xp = game.Character.Experience;
        game.Combat.DebugKill(victim);
        Check(!guard.IsAlive && hits.Count > 0 && hits.All(h => game.Factions.Earned(h.Key) == before.GetValueOrDefault(h.Key) + h.Value), $"a guard's death moved the wrong factions ({hits.Count} expected)");
        Check(guard.KillCredited && guard.LootSeed != 0 && game.Character.Experience > xp, $"a guard gave no experience: {xp}, then {game.Character.Experience}");

        // It comes back at peace.
        guard.RespawnTimer = .01f;
        player.TeleportTo(new(0, 3000, 0));
        for (int i = 0; i < 100 && !guard.IsAlive; i++) Tick(.2f);
        Check(!guard.IsAlive || guard.Def.Provoked == false, "a new guard remembers the last one's fight");

        // Hurting one brings friends.
        var pairs = Folk().Where(a => a.Def.IsPeacefulGuard)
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

        // Two townspeople a script sets on each other fight until one is dead, without credit for the player. The dead one comes back at peace.
        game.Character.RestoreAll();
        var duel = Folk().Where(n => !n.Def.IsAttackable && !n.Def.IsMerchant && !n.Def.IsGuildMaster && !n.Busy).Take(2).ToArray();
        if (duel.Length == 2)
        {
            var (a, b) = (duel[0], duel[1]);
            game.PlaceForTest(b, new Vector3(a.WorldX + 1.5f, a.WorldY, a.WorldZ));
            var standings = game.Factions.Snapshot();
            b.CurrentHp = 5;
            game.StartQuarrel(a, b, toDeath: true);
            for (int i = 0; i < 300 && a.IsAlive && b.IsAlive; i++) Tick(.2f);
            Check(a.IsAlive != b.IsAlive, $"the duel of {a.Name} and {b.Name} did not end");
            Check(game.Factions.Snapshot().OrderBy(f => f.Key).SequenceEqual(standings.OrderBy(f => f.Key)), "a duel changed the player's standing");
            var fallen = a.IsAlive ? b : a;
            fallen.RespawnTimer = .01f;
            for (int i = 0; i < 100 && !fallen.IsAlive; i++) Tick(.2f);
            Check(!fallen.IsAlive || !fallen.Def.Provoked && !fallen.Def.IsAttackable, "the fallen duelist came back hostile");
        }

        // A script moves someone to a side that hates everyone, and back to none.
        var turncoat = Folk().FirstOrDefault(n => !n.Def.IsAttackable && !n.Def.IsMerchant && !n.Busy && n.Def.Creature != null);
        if (turncoat != null)
        {
            player.TeleportTo(new(0, 3000, 0));
            game.ChangeSides(turncoat, 79);
            Check(turncoat.Def.AttacksOnSight && turncoat.Def.IsAttackable && game.Factions.Con(turncoat) == FactionCon.Scowls, $"{turncoat.Name} changed sides and did nothing");
            game.ChangeSides(turncoat, 0);
            Check(!turncoat.Def.IsAttackable && turncoat.Def.FactionGroup == 0, $"{turncoat.Name} left its side and stayed hostile");
        }

        // Creatures whose factions hate each other fight, and what dies of it is no kill of the player's.
        var quarrel = game.Content.Npcs.Where(n => n.IsAlive && !n.Busy && n.Def.Quarrels && n.Def.Kind == NpcKind.Mob)
            .SelectMany(q => game.Content.Npcs.Where(o => o.IsAlive && !o.Busy && o.Def.Kind == NpcKind.Mob && o.Def.Level <= q.Def.Level + 5 && !o.Def.IsRaidBoss
                && FactionTable.Fights(q.Def.FactionGroup, o.Def.FactionGroup)).Take(1).Select(o => (q, o))).FirstOrDefault();
        if (quarrel.q != null)
        {
            var (bully, prey) = quarrel;
            Breathe();
            player.TeleportTo(new Vector3(bully.WorldX, bully.WorldY + 60f, bully.WorldZ));
            game.PlaceForTest(prey, new Vector3(bully.WorldX + 2f, bully.WorldY, bully.WorldZ));
            var standings = game.Factions.Snapshot();
            bool met = false;
            for (int i = 0; i < 100 && !met; i++) { Tick(.1f); met = game.FoeOf(bully.Id) != null; }
            Check(met, $"{bully.Name} ignored {prey.Name}");
            for (int i = 0; i < 600 && bully.IsAlive && prey.IsAlive && game.FoeOf(bully.Id) != null; i++) Tick(.2f);
            GD.Print($"FACTION {world.ZoneCode}: {bully.Name} fought {prey.Name}: {bully.CurrentHp}/{bully.MaxHp} against {prey.CurrentHp}/{prey.MaxHp}");
            Check(!bully.IsAlive || !prey.IsAlive, $"{bully.Name} and {prey.Name} did not finish");
            Check(game.Factions.Snapshot().OrderBy(f => f.Key).SequenceEqual(standings.OrderBy(f => f.Key)), "a fight among creatures changed the player's standing");
        }
        else GD.Print("FACTION no creatures here hate each other");

        // The world survives a save while someone is hostile.
        var saved = game.CaptureWorld("test");
        Check(saved.Actors.Count == game.Content.Npcs.Count(n => !n.Id.StartsWith("pet_")), "a townsperson is missing from the save");
        game.ChatInput("/faction");
        game.ChatInput("/con");
        return Report(world.ZoneCode, errors) == 0;
    }

    /// <summary>The chat tells a death first, then the standings, then the loot. Everything that moves a standing says so.</summary>
    private static void KillLines(GameplaySession game, Action<bool, string> check)
    {
        var moving = game.Content.Npcs.Where(n => n.IsAlive && (n.Def.Kind is NpcKind.Mob or NpcKind.Guard) && game.Combat.Mobs.Any(m => m.DefId == n.Id) && FactionTable.Hits(n.Def.FactionGroup).Count > 0).OrderBy(n => n.Name != "Bouncer Flerb").DistinctBy(n => n.Def.FactionGroup).Take(6).ToList();
        check(moving.Count > 0, "nobody here moves a standing");
        foreach (var npc in moving)
        {
            var before = game.Factions.Snapshot();
            var said = new List<string>();
            int seen = game.Chat.Texts.Count();
            game.Combat.DebugKill(game.Combat.Mobs.First(m => m.DefId == npc.Id));
            said.AddRange(game.Chat.Texts.Skip(seen));
            check(game.Chat.FeedForTest(0).Contains("[Faction] Your faction standing with "), "the chat window shows no line of the kind Faction");
            var hits = FactionTable.Hits(npc.Def.FactionGroup);
            foreach (var (faction, amount) in hits)
            {
                check(game.Factions.Earned(faction) - before.GetValueOrDefault(faction) == amount, $"{npc.Name}: {FactionTable.Name(faction)} should move by {amount}");
                check(said.Any(t => t.StartsWith($"Your faction standing with {FactionTable.Name(faction)} ")), $"{npc.Name}: no line about {FactionTable.Name(faction)}");
            }
            int death = said.FindIndex(t => t.StartsWith(npc.Name + " dies!")), last = said.FindLastIndex(t => t.StartsWith("Your faction standing"));
            int loot = said.FindIndex(t => t.StartsWith("You loot"));
            check(death >= 0 && death < said.FindIndex(t => t.StartsWith("Your faction standing")) && (loot < 0 || last < loot), $"{npc.Name}: the order of the lines is {string.Join(" / ", said)}");
            GD.Print($"FACTION {npc.Name}: {string.Join(" / ", said)}");
        }
    }
}
