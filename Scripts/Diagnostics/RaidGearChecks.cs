using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Net;
using CampCheck.Player;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// The loot of Terrorantula. CAMP_CHECK_ITEMFX_ONLY=gear checks the rules alone (1 has them too), CAMP_CHECK_FEEL_ONLY=raidgear what
/// it does in the world, CAMP_CHECK_ONLINE_ONLY=raidgear the same on a server with a second player.
/// </summary>
internal static class RaidGearChecks
{
    private static string Id(int number) => DroppedItems.FindId(number)!;

    private static CombatEngine Hero(ClassId cls, params (EquipSlot Slot, int Item)[] wears)
    {
        var state = MobClassChecks.Player(cls, 50);
        Dress(state, wears);
        return MobClassChecks.Engine(state);
    }

    private static void Dress(CharacterState state, params (EquipSlot Slot, int Item)[] wears)
    {
        foreach (var (slot, item) in wears) state.Equip(Id(item), slot);
        foreach (var (slot, item) in wears) if (state.GetEquippedItem(slot)?.Id != Id(item)) throw new InvalidOperationException($"{state.Class} does not wear {Id(item)}");
    }

    /// <summary>For the fights of test raids: what the character can use of it, each piece in its place.</summary>
    internal static void Outfit(CharacterState state, string pieces)
    {
        bool Wanted(int item) => pieces == "all" || pieces.Split(',').Contains(item.ToString());
        int weapon = state.Class switch
        {
            ClassId.Rogue or ClassId.Ranger or ClassId.Bard or ClassId.Beastlord or ClassId.Warrior => RaidGear.Fang, ClassId.Monk or ClassId.Paladin or ClassId.ShadowKnight => RaidGear.Leg,
            ClassId.Cleric or ClassId.Druid or ClassId.Shaman => RaidGear.Distaff, _ => RaidGear.Rod,
        };
        // A shield goes with whoever has one already, and with the warriors who hold the boss.
        bool shield = Wanted(RaidGear.Carapace) && (state.Class == ClassId.Warrior || state.GetEquippedItem(EquipSlot.OffHand) is { ItemType: "Shield" });
        if (Wanted(weapon) && !(shield && weapon == RaidGear.Leg)) state.Equip(Id(weapon), EquipSlot.MainHand);
        if (shield) state.Equip(Id(RaidGear.Carapace), EquipSlot.OffHand);
        if (Wanted(RaidGear.Tunic)) state.Equip(Id(RaidGear.Tunic), EquipSlot.Chest);
    }

    private static ItemUse Give(CharacterState player, int item, int count = 1)
    {
        var pack = player.Inventory;
        if (pack.Store(Id(item), count) > 0) throw new InvalidOperationException("no room");
        return ItemUse.Carried(pack, pack.Root, Array.FindLastIndex(pack.Root.Slots, s => s?.Id == Id(item)))!;
    }

    private static CombatMob Foe(CombatEngine engine, float z, int level = 45, int health = 100_000)
    {
        var mob = MobClassChecks.Custom(engine, ClassId.Warrior, level);
        (mob.X, mob.Y, mob.Z, mob.MaxHp, mob.Hp) = (0, 0, z, health, health);
        return mob;
    }

    internal static bool Rules(Action<bool, string> check)
    {
        int wrong = 0;
        void Check(bool ok, string what) { if (!ok) wrong++; check(ok, what); }
        Loot(Check);
        Fang(Check);
        Leg(Check);
        Shield(Check);
        Healing(Check);
        Brood(Check);
        Skin(Check);
        Uses(Check);
        Friends(Check);
        Sac(Check);
        return wrong == 0;
    }

    private static void Loot(Action<bool, string> check)
    {
        var own = Enumerable.Range(90001, 14).Select(n => ItemDatabase.Get(DroppedItems.FindId(n) ?? "")).ToList();
        check(own.All(i => i is { InWorld: true, Special: not null }), "all 14 items exist and say what they do");
        var npc = new NpcDef { Id = "t", Name = "Terrorantula", SourceType = RaidMobs.Terrorantula, Level = 50 };
        var random = new Random(11);
        var gear = new Dictionary<string, int>();
        int kills = 3000, least = 99, most = 0, silkWrong = 0, legs = 0, hearts = 0, helpers = 0;
        for (int i = 0; i < kills; i++)
        {
            var drops = LootTables.Roll("desertofro", npc, random).Drops;
            int pieces = 0, silk = 0;
            foreach (var drop in drops)
            {
                int number = DroppedItems.NumberOf(drop.Id) ?? 0;
                if (number is >= 90001 and <= 90012) { pieces += drop.Count; gear[drop.Id] = gear.GetValueOrDefault(drop.Id) + 1; }
                if (number is 90013 or 90014) helpers++;
                if (number == 16499) silk += drop.Count;
                if (number == 10372) legs++;
                if (number == 10371) hearts++;
            }
            (least, most) = (Math.Min(least, pieces), Math.Max(most, pieces));
            if (silk != 20) silkWrong++;
        }
        check(silkWrong == 0, $"20 Terrorantula Silk on every kill ({silkWrong} of {kills} differ)");
        check(least == 1 && most == 3 && gear.Count == 12, $"{least} to {most} pieces of gear a kill, {gear.Values.Sum() / (float)kills:0.00} on average, each of 12 between {gear.Values.Min() * 100f / kills:0.0}% and {gear.Values.Max() * 100f / kills:0.0}%");
        check(helpers == kills && legs + hearts == kills && hearts > kills / 12 && hearts < kills / 6, $"one kind of consumable each time, a leg {legs * 100 / kills}% and a heart {hearts * 100 / kills}%");
        check(QuestSupply.Drops(RaidMobs.Terrorantula).Count() == 0, "and no further silk with a later expansion");
        foreach (string model in new[] { "it99001", "it99002", "it99003", "it99004", "it11099" })
        {
            var held = EqWeaponModels.TryLoad("", new WeaponVisualDef { EqModelCode = model }, null, out string code, out _, out string error);
            check(held != null && code == model, $"its model {model} loads without EverQuest's files {error}");
            held?.Free();
        }
    }

    private static void Fang(Action<bool, string> check)
    {
        var engine = Hero(ClassId.Rogue, (EquipSlot.MainHand, RaidGear.Fang));
        engine.Player.DebugUnkillable = true;
        var mob = Foe(engine, 1.5f);
        var hatched = new List<float>();
        float clock = 0;
        int most = 0;
        engine.Message += text => { if (text.Contains("hatch")) hatched.Add(clock); };
        int before = 0;
        engine.DamageDealt += (_, amount) => before += amount;
        engine.SetTarget(mob);
        engine.StartAutoAttack();
        for (; clock < 600; clock += .1f) { engine.Tick(.1f); most = Math.Max(most, mob.Effects.Find(e => e.Id == CombatEngine.EggsEffect)?.Count ?? 0); }
        float extra = hatched.Count * CombatEngine.EggDamage;
        check(most == CombatEngine.EggsToHatch - 1 && hatched.Count >= 3, $"eggs gather up to {most}, then hatch: {hatched.Count} times in ten minutes");
        check(hatched.Zip(hatched.Skip(1)).All(p => p.Second - p.First >= CombatEngine.EggsAgainSeconds), $"never sooner than {CombatEngine.EggsAgainSeconds:0} s apart");
        check(extra / before < .15f, $"the eggs are {extra * 100 / before:0.0}% of a rogue's {before / 600f:0.0} damage a second, {extra / 600f:0.0} a second");
    }

    private static void Leg(Action<bool, string> check)
    {
        var engine = Hero(ClassId.Warrior, (EquipSlot.MainHand, RaidGear.Leg));
        engine.Player.DebugUnkillable = true;
        var (one, two, asleep) = (Foe(engine, 1.5f), Foe(engine, 5f), Foe(engine, 3f));
        one.DefId = "one"; two.DefId = "two"; asleep.DefId = "asleep";
        (two.Aggroed, asleep.Aggroed) = (true, true);
        asleep.Effects.Add(new ActiveEffect { Id = "mez", Name = "Mez", IsMez = true, DurationSeconds = 9999, RemainingSeconds = 9999 });
        engine.SetTarget(one);
        engine.StartAutoAttack();
        for (int i = 0; i < 6000 && !one.Effects.Any(e => e.Id == CombatEngine.LinkEffect); i++) engine.Tick(.1f);
        check(one.Effects.Any(e => e.TiedTo == "two") && two.Effects.Any(e => e.TiedTo == "one"), "the Leg ties its target to the nearest enemy that is awake");
        engine.StopAutoAttack();
        int first = one.Hp, second = two.Hp;
        engine.DamageMob(one, 400, "test");
        check(first - one.Hp == 400 && second - two.Hp == 100, "a quarter of the damage goes on, and none comes back");
        engine.DamageMob(two, 400, "test");
        check(first - one.Hp == 500, "in both directions");
        engine.DamageMob(one, 9000, "test");
        check(second - two.Hp is > 800 and <= CombatEngine.LinkMost + 400 && asleep.Hp == asleep.MaxHp && asleep.IsMezzed, $"one web passes on {CombatEngine.LinkMost} at most, and nobody asleep is touched ({second - two.Hp}, {asleep.MaxHp - asleep.Hp}, {asleep.IsMezzed})");
    }

    private static void Shield(Action<bool, string> check)
    {
        (int Hits, int Blows) Fight(bool wears, bool boss)
        {
            var state = MobClassChecks.Player(ClassId.Warrior, 50);
            if (wears) Dress(state, (EquipSlot.OffHand, RaidGear.Carapace));
            var engine = MobClassChecks.Engine(state, 5);
            engine.PlayerSitting = false;
            state.DebugUnkillable = false;
            var mob = Foe(engine, 1.5f, 55);
            mob.IsBoss = boss;
            mob.DamageMin = mob.DamageMax = 1;
            mob.AttackDelaySeconds = .6f;
            int hits = 0, blows = 0;
            engine.DamageReceived += (_, _) => { hits++; blows++; };
            engine.CombatText += (who, kind, _) => { if (who == null && kind == "Miss") blows++; };
            engine.Anger(mob, 100);
            for (int i = 0; i < 40_000; i++)
            {
                // Hurt below half again and again, so that every wait is followed by a burst.
                state.SetHp(i % 2 == 0 ? state.MaxHp / 2 + 3 : state.Hp);
                engine.Tick(.05f);
            }
            return (hits, blows);
        }
        var bare = Hero(ClassId.Warrior, (EquipSlot.OffHand, RaidGear.Carapace));
        var (near, far, boss) = (Foe(bare, 2f), Foe(bare, 12f), Foe(bare, -2f));
        boss.IsBoss = true;
        bare.Player.SetHp(bare.Player.MaxHp / 2 + 5);
        near.DamageMin = near.DamageMax = 60;
        bare.PlayerSitting = false;
        bare.Anger(near, 10);
        for (int i = 0; i < 400 && !near.Effects.Any(e => e.MissPct > 0); i++) bare.Tick(.1f);
        check(near.Effects.Any(e => e.MissPct == 20) && boss.Effects.Any(e => e.MissPct == 10) && far.Effects.Count == 0, "falling below half health blinds those within 6 m, a raid boss half as much");
        near.Effects.Clear();
        bare.Player.SetHp(bare.Player.MaxHp / 2 + 5);
        for (int i = 0; i < 100; i++) bare.Tick(.1f);
        check(!near.Effects.Any(e => e.MissPct > 0), "but not again within a minute");
        var plain = Fight(false, true);
        var worn = Fight(true, true);
        float saved = 1f - worn.Hits / (float)Math.Max(1, worn.Blows) / (plain.Hits / (float)Math.Max(1, plain.Blows));
        check(saved < .06f, $"against a raid boss it spares a tank {saved * 100:0.0}% of the blows that would land ({plain.Hits} of {plain.Blows} without, {worn.Hits} of {worn.Blows} with)");
    }

    private static void Healing(Action<bool, string> check)
    {
        var engine = Hero(ClassId.Cleric, (EquipSlot.MainHand, RaidGear.Distaff));
        var heal = AbilityDatabase.All.First(a => a.Name == "Healing");
        var me = engine.Player;
        me.SetHp(me.MaxHp - 100);
        engine.HealFriend(engine, heal, 280);
        check(me.Hp == me.MaxHp && me.GetEffect(CombatEngine.SilkEffect)?.Count == 90, $"half of the 180 healed too much becomes silk ({me.GetEffect(CombatEngine.SilkEffect)?.Count})");
        engine.HealFriend(engine, heal, 5000);
        check(me.GetEffect(CombatEngine.SilkEffect)?.Count == CombatEngine.SilkMost, $"never more than {CombatEngine.SilkMost}");
        var mob = Foe(engine, 1.5f);
        mob.DamageMin = mob.DamageMax = 40;
        engine.Anger(mob, 10);
        for (int i = 0; i < 100 && me.GetEffect(CombatEngine.SilkEffect)?.Count == CombatEngine.SilkMost; i++) engine.Tick(.1f);
        check(me.Hp == me.MaxHp && me.GetEffect(CombatEngine.SilkEffect)?.Count < CombatEngine.SilkMost, "it takes the blows before the health does");
        me.RemoveEffect(CombatEngine.SilkEffect);
        me.AddEffect(new ActiveEffect { Id = "rune", Name = "Rune", Rune = 200, DurationSeconds = 600 });
        engine.HealFriend(engine, heal, 5000);
        check(!me.HasEffect(CombatEngine.SilkEffect), "not on top of a rune");
    }

    private static void Brood(Action<bool, string> check)
    {
        var engine = Hero(ClassId.Necromancer, (EquipSlot.MainHand, RaidGear.Rod));
        engine.Player.SetAllAbilities(true);
        var dot = AbilityDatabase.All.First(a => a.Name == "Boil Blood");
        int Kill(int level, bool cursed)
        {
            var mob = Foe(engine, 5f, level);
            if (cursed) for (int i = 0; i < 40 && !mob.Effects.Any(e => e.HpPerTick < 0); i++) engine.LandForTest(dot, mob);
            engine.DamageMob(mob, mob.Hp, "test");
            return engine.Servants.Count();
        }
        check(Kill(45, false) == 0, "without a spell nothing hatches");
        check(Kill(45, true) == 1 && Kill(48, true) == 2 && Kill(48, true) == 3 && Kill(48, true) == 3, "a creature that dies with one leaves a terrorantuling, three at most");
        var prey = Foe(engine, 3f);
        engine.Anger(prey, 1);
        int before = prey.Hp;
        engine.Player.DebugUnkillable = true;
        for (int i = 0; i < 300; i++) engine.Tick(.1f);
        check(prey.Hp < before, $"three of them do {(before - prey.Hp) / 30f:0.0} damage a second together");
        for (int i = 0; i < 160; i++) engine.Tick(.1f);
        check(!engine.Servants.Any(), "and leave after 45 seconds");
        prey.Hp = 0;
        check(Kill(8, true) == 0, "none from creatures that teach nothing");
    }

    private static void Skin(Action<bool, string> check)
    {
        var engine = Hero(ClassId.Monk, (EquipSlot.Chest, RaidGear.Tunic));
        var me = engine.Player;
        var (mob, boss) = (Foe(engine, 1.5f), Foe(engine, -1.5f));
        boss.IsBoss = true;
        boss.Aggroed = true;
        boss.DamageMin = boss.DamageMax = 1;
        mob.DamageMin = mob.DamageMax = 40_000;
        int shed = 0;
        engine.SkinShed += () => shed++;
        engine.Anger(mob, 10);
        for (int i = 0; i < 300 && shed == 0; i++) engine.Tick(.1f);
        check(shed == 1 && me.IsAlive && me.Hp <= me.MaxHp / 10 + 1, $"a deadly blow hits an empty skin, {me.Hp} of {me.MaxHp} health are left");
        check(mob.IsBusy && mob.IsControlled && !boss.IsBusy, "the creature is busy with it, a raid boss is not");
        for (int i = 0; i < 38; i++) engine.Tick(.1f);
        check(me.IsAlive, "for almost four seconds");
        me.RestoreAll();
        for (int i = 0; i < 300 && me.IsAlive; i++) engine.Tick(.1f);
        check(!me.IsAlive && shed == 1, "the next one kills");
    }

    private static void Uses(Action<bool, string> check)
    {
        var engine = Hero(ClassId.Warrior, (EquipSlot.Hands, RaidGear.Gauntlets), (EquipSlot.Range, RaidGear.Spinneret), (EquipSlot.Feet, RaidGear.Boots));
        var me = engine.Player;
        var said = new List<string>();
        engine.Message += said.Add;
        int trails = 0, drags = 0;
        engine.TrailBegun += () => trails++;
        engine.MobDragged += (_, _) => drags++;
        var spinneret = ItemUse.Equipped(me, EquipSlot.Range)!;
        check(engine.TryUseItem(spinneret) && trails == 1, "the Spinneret lays its trail when worn");
        engine.Tick(1f);
        check(!engine.TryUseItem(spinneret) && said[^1].Contains("3 minutes") && engine.ItemWait(spinneret.Item).Seconds > 170f, $"and rests for three minutes ({said[^1]})");
        var saved = engine.SnapshotCooldowns();
        check(saved.Keys.Any(k => k.StartsWith("item:")), "the wait is saved with the character");
        var mob = Foe(engine, 0);
        mob.Z = 22f;
        var gloves = ItemUse.Equipped(me, EquipSlot.Hands)!;
        mob.IsBoss = true;
        engine.SetTarget(mob);
        check(!engine.TryUseItem(gloves) && said[^1].Contains("budge") && drags == 0, "a raid boss does not budge, and the Gauntlets keep their charge");
        mob.IsBoss = false;
        check(engine.TryUseItem(gloves) && drags == 1 && mob.Aggroed, "anybody else is dragged and angry");
        engine.Snag(mob);
        engine.Snag(mob);
        check(mob.Effects.Count(e => e.IsSnare) == 1 && mob.SnarePercent == 40f && mob.SlowPercent == 0f, "web holds back its feet by 40%, not its blows");
        mob.IsBoss = true;
        mob.Effects.Clear();
        engine.Snag(mob);
        check(mob.Effects.Count == 0, "but not those of a raid boss");
        mob.Hp = 0;
        mob.Aggroed = false;
        engine.StopAutoAttack();
        var guard = Foe(engine, 9f);
        guard.IsGuard = true;
        var prey = Foe(engine, 9f);
        engine.SetPlayerPosition(0, 0, 0);
        for (int i = 0; i < 125; i++) engine.Tick(.1f);
        check(engine.NoticeShare(prey) == .5f && engine.NoticeShare(guard) == 1f && said[^1].Contains("lie in wait"), "after ten seconds in one place the Boots halve what creatures notice, not guards");
        engine.SetPlayerPosition(1, 0, 0);
        engine.Tick(.1f);
        check(engine.NoticeShare(prey) == 1f, "until the next step");

        var mage = Hero(ClassId.Wizard);
        var idol = Give(mage.Player, RaidGear.Idol);
        check(mage.TryUseItem(idol) && mage.Player.IllusionRace == 38 && mage.Player.IsSpider && mage.Player.ActiveEffects.First(e => e.IsSpider).DurationSeconds == 1200f, "the Idol makes a spider for 20 minutes");
        var kin = Foe(mage, 5f);
        kin.IsSpider = true;
        check(mage.GoesUnnoticedBy(kin) && !mage.GoesUnnoticedBy(Foe(mage, 5f)), "other spiders leave them alone, nobody else does");
        check(!mage.Player.AddEffect(new ActiveEffect { Id = "w", Name = "Poisoned Web", IsSnare = true, IsDebuff = true, DurationSeconds = 9 }) && mage.Player.AddEffect(new ActiveEffect { Id = "s", Name = "Snare", IsSnare = true, IsDebuff = true, DurationSeconds = 9 }), "webs do not slow a spider, a snare does");
        mage.Player.SetAllAbilities(true);
        var words = new List<string>();
        mage.Message += words.Add;
        mage.SetTarget(kin);
        check(!mage.TryUseAbility(AbilityDatabase.All.First(a => a.Name == "Shock of Fire").Id) && words[^1].Contains("spider"), "and cannot cast");
        var young = MobClassChecks.Engine(MobClassChecks.Player(ClassId.Wizard, 44));
        check(!young.TryUseItem(Give(young.Player, RaidGear.Idol)), "nor can anybody below level 45 use it");
    }

    private static void Friends(Action<bool, string> check)
    {
        var world = Hero(ClassId.Cleric);
        // Names tell the ends of a thread apart.
        var draft = MobClassChecks.Player(ClassId.Warrior, 50).Draft;
        draft.Name = "Tank";
        var state = new CharacterState(draft);
        state.SetLevel(50);
        state.RestoreAll();
        var tank = new CombatEngine(state, world);
        world.Group = tank.Group = () => [world, tank];
        world.Everyone = () => [tank];
        tank.SetPlayerPosition(5, 0, 0);
        var cocoon = Give(world.Player, RaidGear.Cocoon, 5);
        check(!world.TryUseItem(cocoon) && cocoon.Left() != 0, "a cocoon needs a friend");
        world.AllyTarget = tank;
        tank.Player.SetHp(50);
        int have = world.Player.Inventory.CountOf(Id(RaidGear.Cocoon));
        check(world.TryUseItem(cocoon) && tank.Player.IsInvulnerable && tank.Player.IsHelpless && world.Player.Inventory.CountOf(Id(RaidGear.Cocoon)) == have - 1, "it wraps them, and one is used up");
        int wrapped = tank.Player.Hp;
        for (int i = 0; i < 65; i++) { world.Tick(.1f); tank.Tick(.1f); }
        check(!tank.Player.IsInvulnerable && tank.Player.Hp >= wrapped + tank.Player.MaxHp * 40 / 100, $"after six seconds 40% of their health is back ({wrapped} to {tank.Player.Hp} of {tank.Player.MaxHp})");
        check(!world.TryUseItem(cocoon), "and not again within ten minutes");
        tank.Player.RemoveEffect(CombatEngine.WrappedEffect);
        check(!world.TryUseItem(cocoon), "not even when the mark was taken off");

        var silk = Give(world.Player, RaidGear.SharedSilk, 5);
        world.Tick(.5f);
        check(world.TryUseItem(silk) && world.Player.HasEffect(CombatEngine.TieEffect) && tank.Player.HasEffect(CombatEngine.TieEffect), "the thread ties both");
        world.Tick(.5f);
        check(!world.TryUseItem(silk), "one thread each");
        tank.Player.RestoreAll();
        world.Player.RestoreAll();
        var mob = Foe(world, 4f);
        int own = tank.Player.Hp, other = world.Player.Hp;
        tank.HurtForTest(mob, 200);
        check(own - tank.Player.Hp == 160 && other - world.Player.Hp == 40, $"of 200 damage a fifth goes to the friend ({own - tank.Player.Hp} and {other - world.Player.Hp})");
        world.Player.SetHp(30);
        tank.HurtForTest(mob, 200);
        check(own - tank.Player.Hp == 360 && world.Player.Hp == 30 && !world.Player.HasEffect(CombatEngine.TieEffect) && !tank.Player.HasEffect(CombatEngine.TieEffect), "it snaps before it would kill");
        world.Player.RestoreAll();
        world.Tick(.5f);
        world.TryUseItem(silk);
        tank.SetPlayerPosition(40, 0, 0);
        for (int i = 0; i < 12; i++) { world.Tick(.1f); tank.Tick(.1f); }
        check(!world.Player.HasEffect(CombatEngine.TieEffect) && !tank.Player.HasEffect(CombatEngine.TieEffect), "and when they are 30 m apart");
    }

    private static void Sac(Action<bool, string> check)
    {
        var me = MobClassChecks.Player(ClassId.Monk, 50);
        Array.Clear(me.Inventory.Root.Slots);
        var root = me.Inventory.Root.Slots;
        me.Inventory.Store(Id(RaidGear.EggSac), 1);
        int at = Array.FindIndex(root, s => s?.Id == Id(RaidGear.EggSac));
        var sac = root[at]!;
        check(sac.Slots.Length == 10, "the Egg Sac has ten slots");
        sac.Slots[3] = new InventoryItem { Id = Id(16499), Count = 7 };
        int free = Array.IndexOf(root, null);
        root[free] = new InventoryItem { Id = Id(16499), Count = 4 };
        var corpse = new PlayerCorpse();
        me.LeaveBelongings(corpse);
        check(me.Inventory.Root.Slots[at] == sac && sac.Slots[3]?.Count == 7 && corpse.Pack.CountOf(Id(16499)) == 4 && corpse.Pack.CountOf(Id(RaidGear.EggSac)) == 0, "in death it stays with everything in it, the rest is on the corpse");
        me.TakeBelongings(corpse);
        check(me.Inventory.CountOf(Id(16499)) == 11 && me.Inventory.CountOf(Id(RaidGear.EggSac)) == 1, "and nothing is doubled when the corpse is emptied");
    }

    // ------------------------------------------------------------------------------------------------ in the world

    internal static async Task<bool> World(GameplaySession game, WorldSession world)
    {
        int wrong = 0;
        void Check(bool ok, string what) { GD.Print($"RAIDGEAR {(ok ? "ok  " : "FAIL")} {what}"); if (!ok) wrong++; }
        async Task Wait(float seconds) => await game.ToSignal(game.GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);
        var me = game.Character;
        me.SetLevel(50);
        me.RestoreAll();
        me.DebugUnkillable = true;
        Dress(me, (EquipSlot.Hands, RaidGear.Gauntlets), (EquipSlot.Range, RaidGear.Spinneret), (EquipSlot.Head, RaidGear.Visor));
        await Wait(.3f);
        var npc = game.Content.Npcs.Where(n => n.IsAlive && game.MobOf(n) is { IsAttackable: true } && !n.Def.IsRaidBoss && n.Def.Kind == NpcKind.Mob && n.Def.Level < 30)
            .MinBy(n => new Vector3(n.WorldX, n.WorldY, n.WorldZ).DistanceSquaredTo(world.Player!.GlobalPosition))!;
        Vector3 At() => new(npc.WorldX, npc.WorldY, npc.WorldZ);
        var mob = game.MobOf(npc)!;
        mob.DebugUnkillable = true;
        var start = At() + new Vector3(18, 0, 0);
        world.Player!.TeleportTo(start with { Y = world.ClosestFloor(start.X, start.Z, npc.WorldY, 12f, npc.WorldY) + .1f });
        await Wait(.5f);
        game.Combat.SetPlayerFacing(MathF.Atan2(npc.WorldX - world.Player.GlobalPosition.X, npc.WorldZ - world.Player.GlobalPosition.Z));
        game.SelectTarget(npc);
        float far = At().DistanceTo(world.Player.GlobalPosition);
        bool used = game.Combat.TryUseItem(ItemUse.Equipped(me, EquipSlot.Hands)!);
        float near = At().DistanceTo(world.Player.GlobalPosition);
        Check(used && far > 10f && near < 4f && mob.Aggroed, $"the Gauntlets drag {npc.Name} from {far:0} m to {near:0.0} m");
        // It walks through the web behind the player.
        await Wait(.4f);
        Check(game.Combat.TryUseItem(ItemUse.Equipped(me, EquipSlot.Range)!), "the Spinneret begins");
        await Wait(.6f);
        Check(game.TrailForTest > 0 && game.SilkForTest.Webs > 0, $"web lies on the ground ({game.TrailForTest})");
        // It comes after a player who steps over the web to the other side.
        var past = world.Player.GlobalPosition * 2f - At();
        world.Player.TeleportTo(new Vector3(past.X, world.ClosestFloor(past.X, past.Z, past.Y, 6f, past.Y) + .1f, past.Z) + (world.Player.GlobalPosition - At()) with { Y = 0 });
        for (int i = 0; i < 30 && !mob.Effects.Any(e => e.Id == CombatEngine.TrailEffect); i++) await Wait(.1f);
        Check(mob.Effects.Any(e => e.Id == CombatEngine.TrailEffect), "and slows who runs through it");
        for (int i = 0; i < 12 && game.SilkForTest.Ripples == 0; i++) { npc.WorldX += .5f; await Wait(.15f); }
        Check(game.SilkForTest.Ripples > 0, "the Visor shows ripples under what moves");
        return wrong == 0;
    }

    /// <summary>The Tunic, which needs a class that wears it.</summary>
    internal static async Task<bool> Slip(GameplaySession game, WorldSession world)
    {
        int wrong = 0;
        void Check(bool ok, string what) { GD.Print($"RAIDGEAR {(ok ? "ok  " : "FAIL")} {what}"); if (!ok) wrong++; }
        var me = game.Character;
        var at = world.Player!.GlobalPosition;
        game.Combat.ShedForTest();
        float away = world.Player.GlobalPosition.DistanceTo(at);
        Check(game.HusksForTest == 1 && away is > 2f and < 6.5f, $"an empty skin stands there, the player {away:0.0} m away");
        await game.ToSignal(game.GetTree().CreateTimer(4.6f), SceneTreeTimer.SignalName.Timeout);
        Check(game.HusksForTest == 0, "and is gone after four seconds");
        game.Combat.TryUseItem(Give(me, RaidGear.Idol));
        await game.ToSignal(game.GetTree().CreateTimer(.4f), SceneTreeTimer.SignalName.Timeout);
        bool model = game.HasSpiderForTest;
        Check(!model || world.Player.Legs != null && MathF.Abs(world.Player.VisualHeightMeters - 1.3f) < .25f, model ? $"the Idol's spider walks on its own legs and is {world.Player.VisualHeightMeters:0.0} m tall" : "no spider model here, so its size was not checked");
        return wrong == 0;
    }

    // ------------------------------------------------------------------------------------------------ on a server

    /// <summary>CAMP_CHECK_ONLINE_ONLY=raidgear. The second player is only a voice that says what their game would.</summary>
    internal static async Task Online(CampCheckApp app, OnlineClient friend, Action<Vector3> walk, Action<bool, string> check, Func<Func<bool>, string, double, Task> until)
    {
        var (world, game, me) = (app.World!, app.World!.Gameplay!, app.World!.Gameplay!.Character);
        ushort own = app.Online!.Id;
        async Task Wait(float seconds) => await game.ToSignal(game.GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);
        await until(() => game.HasCreatures, "the server's creatures", 30);
        me.SetLevel(50);
        me.RestoreAll();
        me.DebugUnkillable = true;

        string word = "";
        game.Combat.Message += text => word = text;

        // A group.
        string offer = "";
        var aid = new List<(AidKind Kind, int Amount)>();
        friend.Partied += (kind, r) =>
        {
            if (kind == Msg.PartyOffer) offer = r.ReadString();
            if (kind != Msg.Aid) return;
            r.BaseStream.Position = 5;
            var what = (AidKind)r.ReadByte();
            if (what >= AidKind.Cocoon) aid.Add((what, r.ReadInt32()));
        };
        var struck = new List<(ushort Npc, ushort By, int Amount, string Source)>();
        var sights = new List<GearSight>();
        friend.Shared += (kind, r) =>
        {
            r.BaseStream.Position = 1;
            if (kind == Msg.Struck) struck.Add((r.ReadUInt16(), r.ReadUInt16(), r.ReadInt32(), r.ReadSource()));
            if (kind == Msg.Gear) { r.ReadUInt16(); sights.Add((GearSight)r.ReadByte()); }
        };
        var here = world.Player!.GlobalPosition;
        for (int i = 0; i < 8; i++) { walk(here + new Vector3(3, 0, 0)); await Wait(.1f); }
        game.ChatInput("/invite second");
        await until(() => offer == "Firsty", "the invitation", 5);
        friend.Tell(Msg.PartyAnswer, w => w.Write(true));
        await until(() => game.Parties.Own?.Members.Count == 2, "the group", 5);
        var other = game.Parties.Own!.Members[1];
        friend.Tell(Msg.PartyVitals, w => { w.Write(900); w.Write(1000); w.Write(30); w.Write(60); w.Write(77); w.Write(99); w.Write((sbyte)0); });
        await until(() => other.Hp == 900, "the friend's health", 5);
        game.SelectTarget(game.OtherPlayers.Single());

        // What friends do to each other.
        void Help(AidKind kind, int amount = 0) => friend.Tell(Msg.Aid, w => { w.Write(own); w.Write((byte)kind); w.Write(amount); });
        me.SetHp(300);
        Help(AidKind.Cocoon);
        await until(() => me.IsInvulnerable, "the friend's cocoon", 5);
        await until(() => sights.Contains(GearSight.Cocoon), "the sight of it in the friend's game", 5);
        await until(() => !me.IsInvulnerable, "its end", 9);
        await Wait(.3f);
        check(me.Hp >= 300 + me.MaxHp * 39 / 100, $"a friend's cocoon gives back 40% of the health ({me.Hp} of {me.MaxHp})");
        bool used = game.Combat.TryUseItem(Give(me, RaidGear.Cocoon, 3));
        await until(() => aid.Any(a => a.Kind == AidKind.Cocoon), "the player's cocoon for the friend", 5);
        check(used, "and the player's reaches the friend");
        await Wait(.4f);
        check(game.Combat.TryUseItem(Give(me, RaidGear.SharedSilk, 3)) && me.HasEffect(CombatEngine.TieEffect), "a thread ties the two");
        await until(() => aid.Any(a => a.Kind == AidKind.Tie), "word of the thread", 5);
        me.DebugUnkillable = false;
        me.RestoreAll();
        int full = me.Hp;
        game.Combat.HurtForTest(new CombatMob { Id = -1, Name = "a test", Level = 40, Hp = 1, MaxHp = 1 }, 200);
        await until(() => aid.Contains((AidKind.SilkShare, 40)), "the friend's part of a blow", 5);
        int lost = full - me.Hp;
        Help(AidKind.SilkShare, 30);
        await until(() => me.Hp <= full - lost - 25, "the player's part of the friend's blow", 5);
        check(lost is >= 155 and <= 160, $"of 200 damage {lost} stay here, 40 go to the friend, and 30 of theirs come here");
        Help(AidKind.Untie);
        await until(() => !me.HasEffect(CombatEngine.TieEffect), "the end of the thread", 5);
        me.RestoreAll();
        me.DebugUnkillable = true;
        var heal = AbilityDatabase.Get("cleric_minor_healing")!;
        friend.Tell(Msg.Aid, w => { w.Write(own); w.Write((byte)AidKind.Heal); w.Write(heal.Id); w.Write(100); w.Write(true); });
        await until(() => me.GetEffect(CombatEngine.SilkEffect)?.Count >= 45, "silk from a friend with the Distaff", 5);

        // Sights.
        void See(GearSight sight, Vector3 at) => friend.Tell(Msg.Gear, w => { w.Write((byte)sight); w.Write(at.X); w.Write(at.Y); w.Write(at.Z); });
        See(GearSight.Husk, here);
        See(GearSight.Web, here);
        await until(() => game.HusksForTest == 1 && game.SilkForTest.Webs > 0, "the friend's empty skin and web", 5);
        Dress(me, (EquipSlot.Hands, RaidGear.Gauntlets), (EquipSlot.Range, RaidGear.Spinneret));
        var worn = ItemUse.Equipped(me, EquipSlot.Range)!;
        // Two items cannot be used in the same moment.
        await Wait(.4f);
        check(game.Combat.TryUseItem(worn), $"the player spins a trail ({word})");
        await until(() => sights.Contains(GearSight.Web), "the sight of it in the friend's game", 5);
        game.Combat.ShedForTest();
        await until(() => sights.Contains(GearSight.Husk), "the sight of the player's empty skin", 5);

        // Creatures, which are the server's.
        List<SpawnedNpc> Fit() => game.Content.Npcs.Where(n => n is { IsRemote: true, IsAlive: true } && n.Def.Kind == NpcKind.Mob && !n.Def.IsRaidBoss && game.MobOf(n) is { IsAttackable: true, MaxHp: > 300 } && n.Def.Level < 40).ToList();
        for (float t = 0; t < 20 && Fit().Count < 2; t += .5f) await Wait(.5f);
        if (Fit().Count < 2) throw new InvalidOperationException("no two creatures to try it on: " + string.Join(", ", game.Content.Npcs.Where(n => n.IsRemote).Select(n => $"{n.Name} {n.Def.Level} {game.MobOf(n)?.MaxHp} {n.IsAlive}")));
        var pick = Fit();
        var npc = pick.MinBy(n => pick.Where(o => o != n).Min(o => At(o).DistanceTo(At(n))))!;
        var second = pick.Where(n => n != npc).MinBy(n => At(n).DistanceTo(At(npc)))!;
        var (mob, twin) = (game.MobOf(npc)!, game.MobOf(second)!);
        Vector3 At(SpawnedNpc n) => new(n.WorldX, n.WorldY, n.WorldZ);
        void Stand(float away) { var at = At(npc) + new Vector3(away, 0, 0); at.Y = world.ClosestFloor(at.X, at.Z, npc.WorldY, 12f, npc.WorldY) + .1f; world.Player!.TeleportTo(at); }
        Stand(18);
        for (int i = 0; i < 5; i++) { walk(world.Player.GlobalPosition + new Vector3(2, 0, 0)); await Wait(.15f); }
        game.SelectTarget(npc);
        game.Combat.SetPlayerFacing(MathF.Atan2(npc.WorldX - world.Player.GlobalPosition.X, npc.WorldZ - world.Player.GlobalPosition.Z));
        float far = At(npc).DistanceTo(world.Player.GlobalPosition);
        used = game.Combat.TryUseItem(ItemUse.Equipped(me, EquipSlot.Hands)!);
        check(used, $"the Gauntlets take hold of {npc.Name} from {far:0} m {(used ? "" : game.Chat.Texts.Last())}");
        await until(() => At(npc).DistanceTo(world.Player.GlobalPosition) < 6f && mob.Aggroed, "the server's creature at the player's feet", 1.5);
        check(true, "the server drags it, for every game");
        if (used) game.Combat.Anger(twin, 5f);

        ActiveEffect Effect(string id, string name, int count, string? to = null) => new() { Id = id, Name = name, Source = "Gear", IsDebuff = true, Count = count, TiedTo = to, DurationSeconds = 60, RemainingSeconds = 60 };
        void Enchant(SpawnedNpc on, ActiveEffect effect) => friend.Tell(Msg.Enchant, w => { w.Write(on.Number); w.Write(false); SharedZone.WriteEffect(w, effect); });
        for (int i = 0; i < 4; i++) Enchant(npc, Effect(CombatEngine.EggsEffect, "egg", 1));
        for (int i = 0; i < 2; i++) ((IFarFights)game.Combat.Far!).Enchant(mob, Effect(CombatEngine.EggsEffect, "egg", 1), false);
        await until(() => mob.Effects.Any(e => e.Id == CombatEngine.EggsEffect && e.Count == 6), "six eggs of two players in one clutch", 5);
        int health = mob.Hp;
        for (int i = 0; i < 4; i++) Enchant(npc, Effect(CombatEngine.EggsEffect, "egg", 1));
        await until(() => struck.Any(s => s.Npc == npc.Number && s.Amount == CombatEngine.EggDamage) && mob.Effects.Any(e => e.Id == CombatEngine.EggsEffect && e.Count == 0), "the hatching, which the friend who laid the last egg hears of", 5);
        check(health - mob.Hp is >= 150 and <= 170, $"it does {health - mob.Hp} damage once");

        await until(() => twin.Aggroed, "the second creature in the fight", 5);
        Enchant(npc, Effect(CombatEngine.LinkEffect, "web", 500, twin.DefId));
        Enchant(second, Effect(CombatEngine.LinkEffect, "web", 500, mob.DefId));
        await until(() => mob.Effects.Any(e => e.TiedTo == twin.DefId) && twin.Effects.Any(e => e.TiedTo == mob.DefId), "the web in the player's game", 5);
        int before = twin.Hp;
        friend.Tell(Msg.Hit, w => { w.Write(npc.Number); w.Write(80); w.Write(false); w.Write(false); w.Write(false); w.WriteSource("test"); });
        await until(() => struck.Any(s => s.Npc == second.Number && s.Amount == 20), "a quarter of the friend's damage on the other creature, which the friend hears of", 5);
        await until(() => twin.Hp < before, "the same in the player's game", 5);
        Enchant(npc, new ActiveEffect { Id = CombatEngine.BusyEffect, Name = "busy", Source = "Gear", IsDebuff = true, IsBusy = true, DurationSeconds = 4, RemainingSeconds = 4 });
        await until(() => mob.IsBusy, "a creature busy with an empty skin", 5);
        await until(() => !mob.IsBusy, "its end", 7);
        check(true, "which passes");
    }
}
