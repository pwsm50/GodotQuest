using System.Text.Json;
using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.UI;
using Godot;
using static CampCheck.Diagnostics.MobClassChecks;

namespace CampCheck.Diagnostics;

/// <summary>Alternate advancement without a world: earning, buying, what the abilities add, and every one that is used. CAMP_CHECK_ALTERNATE_ONLY=1.
/// With "pictures" it also saves pictures of the window.</summary>
internal static class AlternateChecks
{
    internal static async Task<bool> RunAsync(Node app, Func<string, double, Task> capture)
    {
        int failures = 0;
        void Check(bool ok, string text)
        {
            GD.Print($"ALTERNATE {(ok ? "ok  " : "FAIL")} {text}");
            if (!ok) failures++;
        }
        int before = Expansions.Open;
        try
        {
            Expansions.Set(Expansions.PlanesOfPower);
            Earning(Check);
            Buying(Check);
            Adding(Check);
            Using(Check);
            await WindowAsync(app, capture, Check);
        }
        finally { Expansions.Set(before); }
        GD.Print($"ALTERNATE {failures} failures");
        return failures == 0;
    }

    private static AaDef Of(string name) => AlternateAbilities.Named(name) ?? throw new InvalidOperationException("no ability " + name);
    private static string Hotbar(string name) => AlternateAbilities.Prefix + Of(name).Id;

    private static CharacterState Fresh(ClassId cls, int level)
    {
        // Not every class is open to humans.
        RaceId race = Enum.GetValues<RaceId>().OrderBy(r => r != RaceId.Human).First(r => CharacterCreationRules.GetAvailableDeities(r, cls).Count > 0);
        var draft = new CharacterDraft { Name = "Tester", Race = race, Class = cls, Deity = CharacterCreationRules.GetAvailableDeities(race, cls)[0] };
        draft.SetBonus(StatId.Stamina, CharacterCreationRules.BonusAttributePoints);
        var state = new CharacterState(draft);
        state.SetLevel(level);
        SkillDatabase.SetAllSkillsToCap(state);
        state.RestoreAll();
        return state;
    }

    private static CharacterState Rich(ClassId cls, int level = 65)
    {
        CharacterState who = Fresh(cls, level);
        who.Alternate.BuyAll();
        who.RestoreAll();
        return who;
    }

    private static void Earning(Action<bool, string> check)
    {
        CharacterState young = Fresh(ClassId.Warrior, 50);
        young.Alternate.SetPercent(100);
        young.AddExperience(1000);
        check(young.Alternate.Xp == 0, "nothing goes to points before level 51");
        CharacterState who = Fresh(ClassId.Warrior, 65);
        long start = who.Experience;
        who.Alternate.SetPercent(100);
        long counted = who.AddExperience(AlternateAdvancement.XpPerPoint + 5);
        check(who.Alternate is { Unspent: 1, Xp: 5 } && who.Experience == start && counted == AlternateAdvancement.XpPerPoint + 5, $"at 100% a point costs {AlternateAdvancement.XpPerPoint} experience, also at the last level");
        CharacterState split = Fresh(ClassId.Warrior, 55);
        start = split.Experience;
        split.Alternate.SetPercent(30);
        split.AddExperience(1000);
        check(split.Alternate.Xp == 300 && split.Experience == start + 700, "at 30% three tenths go to points and the rest to the level");
        who.Alternate.Grant(AlternateAdvancement.MostUnspent);
        who.AddExperience(1000);
        check(who.Alternate.Xp == 5, "with 30 points unspent nothing more is earned");
        Expansions.Set(Expansions.Velious);
        split.AddExperience(1000);
        check(split.Alternate.Xp == 300 && !split.Alternate.CanEarn, "without Luclin there are no points");
        Expansions.Set(Expansions.PlanesOfPower);
    }

    private static void Buying(Action<bool, string> check)
    {
        check(AlternateAbilities.All.Count == 210, $"{AlternateAbilities.All.Count} abilities");
        foreach (ClassId cls in Enum.GetValues<ClassId>())
        {
            var own = AlternateAbilities.All.Where(a => a.FitsClass(cls)).ToArray();
            check(own.Any(a => a.Tab == AaTab.Class) && own.Any(a => a.Tab == AaTab.PowerAbility), $"{cls}: {own.Length} abilities for {own.Sum(a => a.CostUpTo(a.Ranks))} points");
        }
        CharacterState who = Fresh(ClassId.Cleric, 65);
        AlternateAdvancement alternate = who.Alternate;
        check(!alternate.Buy(Of("Innate Strength").Id), "nothing is free");
        alternate.Grant(100);
        check(alternate.WhyNot(Of("Healing Adept"))!.Contains("General"), "Archetype asks for six points in General first");
        int strength = who.GetStat(StatId.Strength);
        for (int i = 0; i < 5; i++) alternate.Buy(Of("Innate Strength").Id);
        check(who.GetStat(StatId.Strength) == strength + 10 && !alternate.Buy(Of("Innate Strength").Id), "five ranks of Innate Strength give 10, and there is no sixth");
        alternate.Buy(Of("Innate Wisdom").Id);
        for (int i = 0; i < 3; i++) { alternate.Buy(Of("Healing Adept").Id); alternate.Buy(Of("Healing Gift").Id); }
        check(alternate.Unspent == 100 - 6 - 24, $"the ranks cost 2, 4 and 6 points: {alternate.Unspent} of 100 left");
        check(alternate.Buy(Of("Celestial Regeneration").Id) && who.HasLearned(Hotbar("Celestial Regeneration")), "a class ability opens after 12 points in Archetype, and goes to the ability book");
        check(AbilityDatabase.For(who).Any(a => a.Id == Hotbar("Celestial Regeneration")), "the ability book lists it");
        check(alternate.WhyNot(Of("Flurry"))!.Contains("class"), "a cleric cannot flurry");
        string text = JsonSerializer.Serialize(alternate.Snapshot());
        CharacterState again = Fresh(ClassId.Cleric, 65);
        again.Alternate.Restore(JsonSerializer.Deserialize<AlternateSave>(text));
        check(again.Alternate.Spent == alternate.Spent && again.Alternate.Unspent == alternate.Unspent && again.GetStat(StatId.Strength) == strength + 10 && again.HasLearned(Hotbar("Celestial Regeneration")), "a save keeps all of it");
        Expansions.Set(Expansions.Velious);
        who.AlternateChanged();
        check(who.GetStat(StatId.Strength) == strength && !new CombatEngine(who, 1).TryUseAbility(Hotbar("Celestial Regeneration")), "what was bought rests while Luclin is closed");
        Expansions.Set(Expansions.PlanesOfPower);
        who.AlternateChanged();
        alternate.Reset();
        check(alternate is { Spent: 0, Unspent: 100 } && !who.HasLearned(Hotbar("Celestial Regeneration")), "the debug button returns every point");
    }

    private static void Adding(Action<bool, string> check)
    {
        CharacterState plain = Fresh(ClassId.Warrior, 65), rich = Rich(ClassId.Warrior);
        check(rich.MaxHp > plain.MaxHp * 1.16f, $"a warrior goes from {plain.MaxHp} to {rich.MaxHp} health");
        check(rich.GetResist("SV_FIRE") == plain.GetResist("SV_FIRE") + 30, "30 more resistance");
        check(rich.Alternate.StatLimit(StatId.Strength) == 280 && plain.Alternate.StatLimit(StatId.Strength) == 255, "attributes stop at 255, or 280 with Planar Power");
        check(rich.RunSpeedPercent >= 21f, "21% faster on foot");
        check(!rich.AddEffect(new ActiveEffect { Id = "fright", IsFear = true, IsDebuff = true, DurationSeconds = 5 }) || rich.Alternate.Most(AaEffect.FearResist) < 100, "fear resistance");
        CharacterState cleric = Fresh(ClassId.Cleric, 65), adept = Rich(ClassId.Cleric);
        int Heal(CharacterState who, out float mana)
        {
            SkillDatabase.SetAllSkillsToCap(who);
            who.LearnAbility("cleric_superior_healing");
            int total = 0, spent = 0;
            for (int i = 0; i < 60; i++)
            {
                var engine = new CombatEngine(who, i);
                who.SetHp(1);
                who.RestoreMana(100000);
                int left = who.Mana;
                if (!engine.TryUseAbility("cleric_superior_healing")) continue;
                spent += left - who.Mana;
                engine.Tick(5.5f);
                total += who.Hp;
            }
            mana = spent;
            return total;
        }
        int little = Heal(cleric, out float dear), much = Heal(adept, out float cheap);
        check(much > little * 1.15f && cheap < dear * .95f, $"healing: {little} for {dear} mana before, {much} for {cheap} after");
    }

    private static void Using(Action<bool, string> check)
    {
        int used = 0;
        var broken = new List<string>();
        foreach (AaDef a in AlternateAbilities.All.Where(a => a.IsUsed))
        {
            ClassId cls = Enum.GetValues<ClassId>().First(a.FitsClass);
            CharacterState who = Rich(cls), friend = Fresh(ClassId.Warrior, 60);
            var engine = new CombatEngine(who, 7);
            var other = new CombatEngine(friend, engine);
            engine.Group = () => [other];
            engine.Everyone = () => [other];
            var said = new List<string>();
            engine.Message += said.Add;
            CombatMob mob = Custom(engine, ClassId.Warrior, 45);
            CombatMob dead = Custom(engine, ClassId.Warrior, 10);
            engine.SetTarget(dead);
            engine.DebugKill(dead);
            engine.SetTarget(mob);
            int kind = a.Name switch { "Dire Charm" => 21, "Dead Mesmerization" or "Turn Undead" => 3, "Turn Summoned" => 24, _ => 1 };
            mob.Profile = mob.Profile with { BodyType = kind };
            // Bare characters have too little for the dearest abilities.
            who.Mirror(5000, 5000, 5000, 5000);
            if (a.Use!.Act == 10) engine.AllyTarget = other;
            if (a.Name is "Mend Companion" or "Frenzied Burnout" or "Hobble of Spirits" or "Suspended Minion")
                engine.RestoreCompanionAndCooldowns(new PetState { Name = "Pet", Hp = 100, MaxHp = 1000, Level = 50 }, new());
            if (a.Name == "Flesh to Bone") who.Inventory.Grant(ItemDatabase.All.First(i => DroppedItems.NumberOf(i.Id) is { } n && AlternateAbilities.IsFlesh(n)).Id);
            bool ok = engine.TryUseAbility(AlternateAbilities.Prefix + a.Id);
            for (int i = 0; i < 180 && engine.IsCasting; i++) engine.Tick(.1f);
            if (!ok || engine.GetCooldownRemaining(AlternateAbilities.Prefix + a.Id) <= 0f) broken.Add($"{a.Name} ({cls}): {string.Join(" / ", said)}");
            else used++;
        }
        check(broken.Count == 0, $"{used} abilities were used; not: [{string.Join("; ", broken)}]");

        CharacterState mage = Rich(ClassId.Wizard);
        var burner = new CombatEngine(mage, 3);
        CombatMob victim = Custom(burner, ClassId.Warrior, 60);
        victim.MaxHp = victim.Hp = 100000;
        burner.SetTarget(victim);
        int mana = mage.Mana;
        burner.TryUseAbility(Hotbar("Mana Burn"));
        burner.Tick(6.5f);
        int burnt = victim.MaxHp - victim.Hp;
        check(burnt >= mana * 3 / 2 && burnt <= Math.Min(9492, mana * 2) && mage.Mana < 20, $"Mana Burn: {mana} mana does {burnt} damage");
        check(burner.GetCooldownRemaining(Hotbar("Mana Burn")) > 8000f, "and rests for 144 minutes");
        burner = new CombatEngine(mage, 3);
        victim = Custom(burner, ClassId.Warrior, 60);
        burner.SetTarget(victim);
        burner.TryUseAbility(Hotbar("Call of Xuzl"));
        for (int i = 0; i < 100 && burner.IsCasting; i++) burner.Tick(.1f);
        int swords = burner.Servants.Count(), hp = victim.Hp;
        burner.Tick(9f);
        check(swords == 4 && victim.Hp < hp, $"Call of Xuzl: {swords} swords do {hp - victim.Hp} damage in nine seconds");
        for (int i = 0; i < 5; i++) burner.Tick(9f);
        check(!burner.Servants.Any(), "and are gone after 45 seconds");

        CharacterState healer = Rich(ClassId.Cleric), hurt = Fresh(ClassId.Warrior, 65);
        var arbiter = new CombatEngine(healer, 3);
        var wounded = new CombatEngine(hurt, arbiter);
        arbiter.Group = () => [wounded];
        hurt.SetHp(100);
        int total = healer.Hp + hurt.Hp;
        arbiter.TryUseAbility(Hotbar("Divine Arbitration"));
        arbiter.Tick(1f);
        check(Math.Abs(healer.MaxHp - healer.Hp - (hurt.MaxHp - hurt.Hp)) <= 2 && Math.Abs(healer.Hp + hurt.Hp - total) <= 2, $"Divine Arbitration: both miss {hurt.MaxHp - hurt.Hp} health");
        arbiter.TryUseAbility(Hotbar("Celestial Regeneration"));
        check(healer.ActiveEffects.Any(e => e.HpPerTick == 800), "Celestial Renewal makes Celestial Regeneration heal 800");

        CharacterState warrior = Rich(ClassId.Warrior);
        var brave = new CombatEngine(warrior, 3);
        brave.TryUseAbility(Hotbar("Warcry"));
        check(!warrior.AddEffect(new ActiveEffect { Id = "fright", IsFear = true, IsDebuff = true, DurationSeconds = 5 }), "nothing frightens after a Warcry");
    }

    private static async Task WindowAsync(Node app, Func<string, double, Task> capture, Action<bool, string> check)
    {
        CharacterState who = Fresh(ClassId.Cleric, 65);
        who.Alternate.Grant(100);
        who.Alternate.SetPercent(40);
        var window = new AlternateWindow(who, () => true);
        app.AddChild(window);
        window.Toggle();
        window.Choose(Of("Innate Strength").Id);
        for (int i = 0; i < 6; i++) window.BuyForTest.EmitSignal(BaseButton.SignalName.Pressed);
        window.Choose(Of("Innate Wisdom").Id);
        window.BuyForTest.EmitSignal(BaseButton.SignalName.Pressed);
        check(who.Alternate.Spent == 6, $"the Buy button bought {who.Alternate.Spent} points' worth");
        bool pictures = OS.GetEnvironment("CAMP_CHECK_ALTERNATE_ONLY") == "pictures";
        if (pictures) await capture("alternate-general", .5);
        window.Open(AaTab.Archetype);
        if (pictures) await capture("alternate-archetype", .5);
        window.Open(AaTab.PowerAbility);
        if (pictures) await capture("alternate-planar", .5);
        window.Free();
    }
}
