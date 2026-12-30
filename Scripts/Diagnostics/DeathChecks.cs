using System.Text.Json;
using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Items;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Experience, debt, corpses, binding and resurrection. CAMP_CHECK_DEATH_ONLY=1 checks the rules, a zone code also dies in that zone.</summary>
internal static class DeathChecks
{
    private static void Check(bool ok, string what) { if (!ok) throw new InvalidOperationException(what); }

    internal static CharacterDraft Cleric()
    {
        var draft = new CharacterDraft { Name = "Checker", Race = RaceId.Human, Class = ClassId.Cleric, Deity = ClassicCharacterData.GetDeities(RaceId.Human, ClassId.Cleric)[0] };
        draft.SetBonus(StatId.Stamina, CharacterCreationRules.BonusAttributePoints);
        return draft;
    }

    /// <summary>The stand-in zone of the cloud checks has its ground far below the guild hall.</summary>
    internal static Vector3 StandOnGround(WorldSession world)
    {
        Vector3 at = world.PlayerSpawn;
        at.Y = world.ClosestFloor(at.X, at.Z, at.Y, 1e5f, at.Y) + .05f;
        world.Player!.TeleportTo(at);
        return at;
    }

    /// <summary>Between life and death: down at 0, dead below -10.</summary>
    private static void Fainting()
    {
        var me = new CharacterState(Cleric());
        me.SetLevel(20);
        me.RestoreAll();
        var engine = new CombatEngine(me, 5);
        var said = new List<string>();
        engine.Message += said.Add;
        int died = 0;
        engine.PlayerDied += () => died++;
        Check(!me.TakeDamage(me.Hp + 10) && me is { IsAlive: true, IsUnconscious: true, Hp: 0, TrueHp: -10 }, "down with -10");
        engine.Tick(.1f);
        Check(engine.IsLying && me.IsHelpless && said.Contains("You have been knocked unconscious!"), "lies there: " + string.Join(" | ", said));
        Check(!engine.TryUseAbility("cleric_minor_healing") && !engine.IsCasting, "and casts nothing");
        for (int i = 0; i < 62; i++) engine.Tick(1);
        Check(me.IsAlive && me.TrueHp is >= -1 and <= 0, $"recovers slowly, {me.TrueHp} after a minute");
        for (int i = 0; i < 20; i++) engine.Tick(1);
        Check(!me.IsUnconscious && !engine.IsLying && said.Contains("You regain consciousness.") && died == 0, "and comes to by themselves");
        me.TakeDamage(me.Hp + 5);
        engine.Tick(.1f);
        engine.HealedBy(new CombatEngine(new CharacterState(Cleric()), engine), AbilityDatabase.Get("cleric_minor_healing")!, 50);
        engine.Tick(.1f);
        Check(!me.IsUnconscious && me.Hp is >= 44 and <= 46, $"a heal of 50 at -5 leaves {me.Hp}");
        Check(me.TakeDamage(me.Hp + 11) && !me.IsAlive && !me.IsUnconscious && me.Hp == 0, "one point more kills");
        me.Heal(100);
        Check(!me.IsAlive, "and no healing helps the dead");
        engine.Tick(.1f);
        Check(died == 1 && !engine.IsLying, "one death");
        me.RestoreAll();
        engine.NotifyPlayerRevived();
        // Auto-attack stays the way it was.
        var foe = new CombatMob { Id = 1, DefId = "foe", Name = "Foe", Level = 20, Hp = 90000, MaxHp = 90000, AttackDelaySeconds = 1e6f, X = 2f };
        engine.SetPlayerPosition(0, 0, 0);
        engine.AddMob(foe);
        engine.SetTarget(foe);
        foreach (bool on in new[] { true, false })
        {
            me.RestoreAll();
            engine.Tick(.1f);
            if (on) Check(engine.StartAutoAttack(), "attacks");
            else engine.StopAutoAttack();
            for (int i = 0; i < 100; i++) engine.Tick(.1f);
            foe.Aggroed = true;
            me.TakeDamage(me.Hp + 5);
            engine.Tick(.1f);
            int left = foe.Hp;
            for (int i = 0; i < 100; i++) engine.Tick(.1f);
            Check(me.IsUnconscious && engine.IsAutoAttacking == on && foe.Hp == left && (left < foe.MaxHp), $"unconscious, auto-attack is still {on} and nobody is struck ({left}, {foe.Hp})");
            me.Heal(50);
            for (int i = 0; i < 200; i++) engine.Tick(.1f);
            Check(!me.IsUnconscious && engine.IsAutoAttacking == on && (foe.Hp < left) == on, $"awake again, it goes on as before ({on}: {left}, {foe.Hp})");
        }
        engine.RemoveMob(foe.Id);
        me.RestoreAll();
        // Poison goes on below zero.
        me.TakeDamage(me.Hp - 3);
        me.AddEffect(new ActiveEffect { Id = "test_poison", Name = "Poison", IsDebuff = true, HpPerTick = -8, DurationSeconds = 60, RemainingSeconds = 60 });
        for (int i = 0; i < 7; i++) engine.Tick(1);
        Check(me.IsUnconscious, $"poison knocks out, {me.TrueHp}");
        for (int i = 0; i < 12 && me.IsAlive; i++) engine.Tick(1);
        Check(!me.IsAlive && died == 2, "and then kills");
        me.RestoreAll();
        engine.NotifyPlayerRevived();
        engine.GiveLife();
        Check(!me.IsAlive && died == 3, "whoever gives their life is dead at once");
    }

    internal static bool RunRules()
    {
        Fainting();
        Check(Experience.Con(10, 14) == ConColor.Red && Experience.Con(10, 13) == ConColor.Yellow && Experience.Con(10, 11) == ConColor.Yellow && Experience.Con(10, 10) == ConColor.White, "above and even");
        Check(Experience.Con(10, 5) == ConColor.Blue && Experience.Con(10, 4) == ConColor.Gray, "below at level 10");
        Check(Experience.Con(20, 15) == ConColor.Blue && Experience.Con(20, 14) == ConColor.Green && Experience.Con(20, 12) == ConColor.Gray, "below at level 20");
        Check(Experience.Con(50, 45) == ConColor.Blue && Experience.Con(50, 44) == ConColor.LightBlue && Experience.Con(50, 37) == ConColor.LightBlue
            && Experience.Con(50, 36) == ConColor.Green && Experience.Con(50, 33) == ConColor.Green && Experience.Con(50, 32) == ConColor.Gray, "below at level 50");
        Check(Experience.Con(65, 48) == ConColor.LightBlue && Experience.Con(65, 47) == ConColor.Green && Experience.Con(65, 42) == ConColor.Gray, "below at level 65");
        bool Ignores(int mob, int player, bool undead = false) => new Game.Content.NpcDef { Id = "x", Name = undead ? "a skeleton" : "a wolf", Kind = Game.Content.NpcKind.Mob, Level = mob }.LeavesAlone(player);
        Check(Ignores(17, 60) && Ignores(12, 20) && Ignores(4, 10), "low creatures leave those alone they are gray to");
        Check(!Ignores(18, 60) && !Ignores(30, 60) && !Ignores(13, 20) && !Ignores(5, 10) && !Ignores(17, 60, true), "creatures from level 18, green ones and the undead do not");
        for (int level = 2; level <= CharacterState.MaxLevel; level++)
            Check(Enumerable.Range(1, level + 3).Select(m => Experience.Con(level, m)).Zip(Enumerable.Range(2, level + 2).Select(m => Experience.Con(level, m))).All(p => p.First <= p.Second),
                $"consider colors go up with the level at {level}");
        Check(Experience.ZoneModifier("gfaydark") == 75 && Experience.ZoneModifier("crushbone") == 160 && Experience.ZoneModifier("freportn") == 100, "zone modifiers");

        var hero = new CharacterState(Cleric());
        foreach (var (level, kills) in new[] { (1, 7), (10, 19), (11, 28), (20, 29), (21, 39), (30, 79), (40, 101), (49, 55) })
        {
            hero.SetLevel(level);
            int each = Experience.ForKill(hero, level, 75, 1);
            Check((hero.ExperienceSpanForLevel + each - 1) / each == kills, $"{(hero.ExperienceSpanForLevel + each - 1) / each} kills for level {level}, expected {kills}");
        }
        hero.SetLevel(10);
        Check(Experience.ForKill(hero, 10, 75, 1) == 15000 && Experience.ForKill(hero, 5, 75, 1) == 3750 && Experience.ForKill(hero, 4, 75, 1) == 0, "full and nothing");
        Check(Experience.ForKill(hero, 10, 75, 6) == 2750, "a group of six");
        Check(Experience.ForKill(hero, 40, 75, 1) == hero.ExperienceSpanForLevel * 22 / 100, "no more than 22% of a level up to level 10");
        hero.SetLevel(50);
        Check(Experience.ForKill(hero, 37, 75, 1) == 37 * 37 * 75 && Experience.ForKill(hero, 36, 75, 1) == 18 * 36 * 75 && Experience.ForKill(hero, 32, 75, 1) == 0, "light blue full, green half, gray nothing");
        hero.SetLevel(21);
        Check(Experience.ForKill(hero, 60, 75, 1) == hero.ExperienceSpanForLevel * 11 / 100, "no more than 11% of a level from 21 on");
        Check(Experience.Paced(10, 300) == 600 && Experience.Paced(11, 300) == 400 && Experience.Paced(20, 300) == 400 && Experience.Paced(21, 300) == 300, "rewards of quests follow the pace");
        // The server expects just as much from a quest as the player's game gives, and does not take the faster start for cheating.
        foreach (var (level, worth) in new[] { (10, 600), (20, 400), (21, 300) })
        {
            hero.SetLevel(level);
            var earned = new Net.Earnings();
            earned.Hear(0, Net.Wire.Pack(Net.Msg.Deed, w => { w.Write((byte)Net.Deed.Experience); w.Write(300); }), hero);
            Check(earned.UseXp(worth) == 0 && earned.UseXp(1) == 1, $"the server counts {worth} for a quest at level {level}");
        }
        // Kill after kill, the way there takes half as long to level 11, and a quarter less to 21.
        foreach (var (from, to, part) in new[] { (1, 11, .5), (11, 21, .75), (21, 26, 1.0) })
        {
            double now = 0, usual = 0;
            for (int level = from; level < to; level++)
            {
                hero.SetLevel(level);
                double span = hero.ExperienceSpanForLevel;
                now += span / Experience.ForKill(hero, level, 75, 1);
                usual += span / Math.Min(level * level * 75, span * .11);
            }
            Check(Math.Abs(now / usual - part) < .005, $"from {from} to {to} in {now / usual:F3} of the usual kills, expected {part}");
        }
        hero.SetLevel(10);

        // Debt: the next tenth of a level at half the rate, and never a lost level.
        long before = hero.Experience, tenth = hero.ExperienceSpanForLevel / 10;
        Check(hero.OweForDeath() == tenth && hero.Experience == before && hero.Level == 10, "a death only adds debt");
        Check(hero.AddExperience(tenth) == tenth / 2 && hero.ExperienceDebt == tenth - tenth / 2, "half the rate");
        Check(hero.AddExperience(tenth * 2) == (tenth - tenth / 2) + tenth * 2 - (tenth - tenth / 2) * 2 && hero.ExperienceDebt == 0, "the full rate after the debt");
        for (int i = 0; i < 14; i++) hero.OweForDeath();
        Check(hero.ExperienceDebt == tenth * 10, "at most a level of debt");
        hero.SetLevel(50);
        hero.ForgiveDebt(long.MaxValue);
        Check(hero.OweForDeath() == 0, "nothing to owe at the highest level");

        // Belongings, with a bag in a bag and more than fits.
        hero.SetLevel(20);
        hero.SetEquipmentSet(GearTier.Starter);
        hero.LeaveBelongings(new PlayerCorpse());
        hero.SetEquipmentSet(GearTier.Starter);
        hero.Inventory.Grant("field_pouch");
        hero.Inventory.Grant("bone_chip");
        InventoryItem pouch = hero.Inventory.Root.Slots[0]!;
        Check(hero.Inventory.Move(hero.Inventory.Root, 1, pouch, 0), "a chip in a pouch");
        var worn = hero.EquippedItemIds.OrderBy(g => g.Key).ToArray();
        string carried = JsonSerializer.Serialize(hero.Inventory);
        var corpse = new PlayerCorpse { Owner = hero.Name };
        hero.LeaveBelongings(corpse);
        Check(worn.Length > 0 && hero.EquippedItemIds.Count == 0 && !hero.Inventory.AllIds().Any() && !corpse.IsEmpty, "everything stays on the corpse");
        corpse = JsonSerializer.Deserialize<PlayerCorpse>(JsonSerializer.Serialize(corpse))!;
        hero.TakeBelongings(corpse);
        Check(corpse.IsEmpty && hero.EquippedItemIds.OrderBy(g => g.Key).SequenceEqual(worn) && JsonSerializer.Serialize(hero.Inventory) == carried, "everything comes back where it was");
        string[] all = hero.EquippedItemIds.Values.Concat(hero.Inventory.AllIds()).Order().ToArray();
        corpse = new PlayerCorpse { Owner = hero.Name };
        hero.LeaveBelongings(corpse);
        hero.SetEquipmentSet(GearTier.Starter);
        for (int i = 0; i < 12; i++) hero.Inventory.Root.Slots[i] = new InventoryItem { Id = "silk_thread", Count = ItemDatabase.Get("silk_thread")!.StackLimit };
        hero.TakeBelongings(corpse);
        Check(!corpse.IsEmpty && corpse.Gear.Values.Select(g => g.Id).Concat(corpse.Pack.AllIds()).Order().SequenceEqual(all), "what does not fit stays, and nothing is doubled or lost");

        var yard = new Graveyard();
        yard.Restore([corpse, new PlayerCorpse { Owner = "Bare" }]);
        yard.Tick(PlayerCorpse.RaisableSeconds + 1f);
        Check(yard.All.Single() == corpse && !corpse.CanRaise, "an empty corpse goes first");
        yard.Tick(PlayerCorpse.DecaySeconds);
        Check(yard.All.Count == 0, "a full one goes after a week of play");
        Check(JsonSerializer.Deserialize<CharacterSave>("{}") is { Corpses: null, XpDebt: null }, "older saves load");
        foreach (string id in new[] { "cleric_bind_affinity", "wizard_bind_affinity", "cleric_revive", "cleric_resuscitate", "cleric_resurrection" })
            Check(AbilityDatabase.Get(id) != null, id);
        GD.Print("DEATH rules OK");
        return true;
    }

    internal static bool RunZone(GameplaySession game, WorldSession world)
    {
        CharacterState me = game.Character;
        var player = world.Player!;
        me.SetLevel(20);
        me.SetEquipmentSet(GearTier.Starter);
        me.Inventory.Grant("bone_chip");
        game.Combat.AddCoins(123);
        string[] belongings = me.EquippedItemIds.Values.Concat(me.Inventory.AllIds()).Order().ToArray();
        int coins = game.Combat.CoinsCopper, looks = game.Actors.CorpseCount;
        void Cast(string id)
        {
            me.SetLevel(49);
            me.LearnAbility(id, "check");
            // A spell may fizzle, so the check tries again. Waiting out the recast does not count as a try.
            bool done = false;
            string last = "";
            void Hear(string text) => last = text;
            game.Combat.Message += Hear;
            void Note(AbilityDef a) => done |= a.Id == id;
            game.Combat.AbilityCast += Note;
            for (int i = 0; i < 40 && !done; i++)
            {
                me.RestoreAll();
                game.TryCastForTest(id);
                game.TickForTest(7, 70);
            }
            game.Combat.AbilityCast -= Note;
            game.Combat.Message -= Hear;
            Check(done, $"{id} was cast ({last})");
        }
        void Die(float wait = 4f)
        {
            me.TakeDamage(me.MaxHp * 10);
            Check(!me.IsAlive, "the blow kills");
            game.TickForTest(wait, (int)(wait * 10));
        }

        Vector3 start = StandOnGround(world);
        game.TickForTest(1, 10);
        // Knocked out, not dead: no corpse, and up again.
        me.TakeDamage(me.Hp + 3);
        game.TickForTest(1, 10);
        var saved = new CharacterSave();
        saved.Capture(world);
        Check(player.IsLying && !player.IsDead && game.Graves.All.Count == 0 && game.MoveNow() is { State: (byte)AvatarAnimState.Death, Health: 1 } && saved.Hp == 1, "the unconscious lie on the ground and leave no corpse");
        me.RestoreAll();
        game.TickForTest(1, 10);
        Check(!player.IsLying && player.CurrentState != AvatarAnimState.Death, "and stand up when they come to");
        Vector3 fell = player.GlobalPosition;
        me.TakeDamage(me.MaxHp * 10);
        game.TickForTest(1, 10);
        PlayerCorpse corpse = game.Graves.All.Single();
        Check(!me.IsAlive && player.IsDead && !player.ModelRoot.Visible && game.Actors.CorpseOf(corpse.Id)?.Visible == true, "while dead, only the corpse is seen and not the body as well");
        game.TickForTest(3, 30);
        Check(me.IsAlive && !player.HasLeftBody && player.ModelRoot.Visible, "the body is back with life");
        Check(me.IsAlive && me.EquippedItemIds.Count == 0 && !me.Inventory.AllIds().Any() && game.Combat.CoinsCopper == 0, "alive again with nothing");
        Check(new Vector3(corpse.X, corpse.Y, corpse.Z).DistanceTo(fell) < 1.5f && game.Actors.CorpseCount == looks + 1, $"the corpse lies where the player fell ({corpse.X}, {corpse.Y}, {corpse.Z} for {fell}, {game.Actors.CorpseCount} shown, {looks} before)");
        Check(corpse.Debt == me.ExperienceDebt && corpse.Debt == me.ExperienceSpanForLevel / 10, "the debt of one death");

        // Saved, loaded and shown again.
        var save = new CharacterSave();
        save.Capture(world);
        var loaded = JsonSerializer.Deserialize<CharacterSave>(JsonSerializer.Serialize(save))!;
        Check(loaded.Corpses!.Single().Gear.Count == corpse.Gear.Count && loaded.XpDebt == me.ExperienceDebt, "saved with the character");
        game.Graves.Restore(loaded.Corpses);
        corpse = game.Graves.All.Single();
        Check(game.Actors.CorpseCount == looks + 1, "shown again after loading");

        player.TeleportTo(new Vector3(corpse.X + 12f, corpse.Y, corpse.Z));
        Check(!game.LootCorpse(corpse), "out of reach");
        game.ChatInput("/corpse");
        Check(new Vector3(corpse.X, corpse.Y, corpse.Z).DistanceTo(player.GlobalPosition) < 1f && game.Actors.CorpseCount == looks + 1, "dragged to the player");
        Check(game.LootCorpse(corpse) && game.Graves.All.Count == 0 && game.Actors.CorpseCount == looks, "looted");
        Check(me.EquippedItemIds.Values.Concat(me.Inventory.AllIds()).Order().SequenceEqual(belongings) && game.Combat.CoinsCopper == coins, "everything back");

        // Bound somewhere else in the zone.
        Vector3 home = start + new Vector3(4f, 0f, 3f);
        player.TeleportTo(home);
        Cast("cleric_bind_affinity");
        Check(game.QuestRecord.Bind != null, "bound");
        player.TeleportTo(start);
        Die();
        Check(new Vector2(player.GlobalPosition.X - home.X, player.GlobalPosition.Z - home.Z).Length() < 1.5f, "death leads to the bind point");
        long owed = me.ExperienceDebt;
        corpse = game.Graves.All.Single();
        Cast("cleric_resurrection");
        Check(me.ExperienceDebt == owed - corpse.Debt * 9 && corpse.Raised && me.Mana == 0, $"a resurrection takes back most of the debt ({owed} to {me.ExperienceDebt})");
        Check(me.ActiveEffects.SingleOrDefault(e => e.Id == Experience.ExhaustionEffect) is { RemainingSeconds: > 200 } tired && tired.StatModifiers[StatId.Wisdom] == -50 && me.HastePct < 0 && me.GetStat(StatId.Strength) >= 1,
            $"and leaves its owner exhausted: strength {me.GetStat(StatId.Strength)}");
        for (int second = 0; second < 250 && me.IsAlive; second++) me.TickEffects(1f);
        Check(me.ActiveEffects.All(e => e.Id != Experience.ExhaustionEffect), "for four minutes");
        me.RestoreAll();
        long left = me.ExperienceDebt;
        Cast("cleric_resurrection");
        Check(me.ExperienceDebt == left, "only once");
        Check(game.LootCorpse(corpse), "looted after the resurrection");

        // A cleric of the group does it too.
        game.ChatInput("/summongroup medium 50 warrior cleric cleric wizard bard");
        game.Parties.Invite(game.TestPlayers.First().State, me);
        game.ChatInput("/bot hold");
        game.TickForTest(1, 10);
        fell = player.GlobalPosition;
        owed = me.ExperienceDebt;
        // Fresh from their buffs, the clerics may need longer to rest than this check waits.
        foreach (var (_, state) in game.TestPlayers) state.RestoreAll();
        Die(30f);
        Check(me.IsAlive && player.GlobalPosition.DistanceTo(fell) < 3f && me.ExperienceDebt < owed + me.ExperienceSpanForLevel / 10, $"a cleric brings the player back (alive {me.IsAlive}, {player.GlobalPosition.DistanceTo(fell):F1} m off, debt {owed} to {me.ExperienceDebt}, in a group {game.Parties.Own != null})");
        Check(game.LootCorpse(game.Graves.All.Single()), "looted next to the group");
        me.TakeDamage(me.MaxHp * 10);
        game.TickForTest(3, 30);
        Check(!me.IsAlive, "waits for the cleric");
        game.ChatInput("/release");
        game.TickForTest(1, 10);
        Check(me.IsAlive && new Vector2(player.GlobalPosition.X - home.X, player.GlobalPosition.Z - home.Z).Length() < 1.5f, "or goes home at once");
        GD.Print("DEATH zone OK");
        return true;
    }
}
