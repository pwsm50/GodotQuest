using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// New characters, practice, guild masters, scrolls and languages. CAMP_CHECK_TRAINING_ONLY=1 checks the rules without a
/// world, a zone code also plays them there with a new druid.
/// </summary>
internal static class TrainingChecks
{
    private static int _failures;

    private static void Check(bool ok, string text)
    {
        GD.Print($"TRAINING {(ok ? "ok  " : "FAIL")} {text}");
        if (!ok) _failures++;
    }

    private static CharacterDraft Draft(RaceId race, ClassId cls)
    {
        var draft = new CharacterDraft { Name = "Novice", Race = race, Class = cls, Deity = CharacterCreationRules.GetAvailableDeities(race, cls)[0] };
        draft.SetBonus(StatId.Stamina, CharacterCreationRules.BonusAttributePoints);
        return draft;
    }

    /// <summary>Every druid can learn in Greater Faydark.</summary>
    internal static CharacterDraft Novice() => Draft(RaceId.WoodElf, ClassId.Druid);

    private static CharacterState New(RaceId race, ClassId cls, int level = 1)
    {
        var who = new CharacterState(Draft(race, cls)) { LearnsByDoing = true };
        ProgressionHelper.LearnAutoAbilities(who);
        Training.Begin(who);
        who.SetLevel(level);
        ProgressionHelper.LearnAutoAbilities(who);
        Training.GrantPoints(who);
        return who;
    }

    internal static bool RunRules()
    {
        _failures = 0;
        Beginning();
        Practicing();
        Teaching();
        Keeping();
        Scribing();
        Speaking();
        GD.Print($"TRAINING rules: {_failures} failures");
        return _failures == 0;
    }

    private static int Spells(CharacterState who) => who.KnownAbilityIds.Count(id => AbilityDatabase.Get(id) is { Kind: AbilityKind.Spell or AbilityKind.Song });

    private static void Beginning()
    {
        CharacterState warrior = New(RaceId.Human, ClassId.Warrior), cleric = New(RaceId.Human, ClassId.Cleric);
        Check(warrior.KnowsSkill(SkillDatabase.Defense) && warrior.GetSkill(SkillDatabase.Defense) == 0, "a new warrior can practice Defense and has none yet");
        Check(!warrior.KnowsSkill(SkillDatabase.DoubleAttack), "Double Attack is still to be taught");
        Check(warrior.PracticePoints == Training.PointsPerLevel, $"five practice points at level 1 ({warrior.PracticePoints})");
        foreach (ClassId cls in Enum.GetValues<ClassId>())
        {
            RaceId race = Enum.GetValues<RaceId>().First(r => CharacterCreationRules.GetAvailableDeities(r, cls).Count > 0);
            int Known(int level) => Spells(New(race, cls, level));
            int Written(int level) => AbilityDatabase.GetVendorSpells(cls.ToString(), 0, level).Count;
            Check(Known(1) == Written(1) && Known(9) == Written(9) && Known(20) == Written(20) && Known(50) == Written(20),
                $"{cls} knows {Known(1)} spells and songs at level 1, {Known(9)} at 9, {Known(20)} at 20 and no more at 50 without scrolls");
        }
        Check(!StartingGear.Kit(Draft(RaceId.Human, ClassId.Cleric)).Keys.Any(id => ItemDatabase.Get(id) is { IsScroll: true }), "so nobody starts with scrolls");
        Check(New(RaceId.Halfling, ClassId.Rogue).GetSkill(SkillDatabase.Sneak) == 50, "halflings sneak from birth");
        Check(New(RaceId.Gnome, ClassId.Wizard).KnowsSkill(SkillDatabase.Tinkering) && !New(RaceId.Human, ClassId.Wizard).KnowsSkill(SkillDatabase.Tinkering), "only gnomes tinker");
    }

    private static void Practicing()
    {
        CharacterState who = New(RaceId.Human, ClassId.Warrior, 10);
        var dice = new Random(5);
        int tries = 0;
        for (; tries < 20000 && who.GetSkill(SkillDatabase.Defense) < SkillDatabase.GetCap(who, SkillDatabase.Defense); tries++) SkillDatabase.TrySkillUp(who, SkillDatabase.Defense, dice);
        int cap = SkillDatabase.GetCap(who, SkillDatabase.Defense);
        Check(who.GetSkill(SkillDatabase.Defense) == cap && tries is > 200 and < 5000, $"Defense reaches its cap of {cap} at level 10 after {tries} tries");
        for (int i = 0; i < 500; i++) SkillDatabase.TrySkillUp(who, SkillDatabase.Defense, dice);
        Check(who.GetSkill(SkillDatabase.Defense) == cap, "and stops there");
        CharacterState untaught = New(RaceId.Human, ClassId.Warrior, 20);
        for (int i = 0; i < 2000; i++) SkillDatabase.TrySkillUp(untaught, SkillDatabase.DoubleAttack, dice);
        Check(!untaught.KnowsSkill(SkillDatabase.DoubleAttack), "what was not taught cannot be practiced");
    }

    private static void Teaching()
    {
        CharacterState who = New(RaceId.Human, ClassId.Warrior, 20);
        int paid = 0;
        bool Pay(int copper) { paid += copper; return true; }
        Check(who.PracticePoints == 100, $"twenty levels are a hundred points ({who.PracticePoints})");
        Check(Training.Teach(who, SkillDatabase.DoubleAttack, 1, 0, Pay) && who.KnowsSkill(SkillDatabase.DoubleAttack) && who.PracticePoints == 99, $"a lesson in Double Attack, now {who.GetSkill(SkillDatabase.DoubleAttack)}");
        while (Training.Teach(who, SkillDatabase.Offense, 1, 1000000, Pay)) { }
        Check(paid > 0 && who.GetSkill(SkillDatabase.Offense) <= SkillDatabase.GetCap(who, SkillDatabase.Offense) && Training.WhyNoLesson(who, SkillDatabase.Offense, 1000000, 1) != null,
            $"Offense was taught to {who.GetSkill(SkillDatabase.Offense)} for {paid} copper: {Training.WhyNoLesson(who, SkillDatabase.Offense, 1000000, 1)}");
        who.PracticePoints = 0;
        Check(!Training.Teach(who, SkillDatabase.Defense, 1, 1000000, Pay), "no lesson without practice points");
        CharacterState wizard = New(RaceId.Human, ClassId.Wizard, 40);
        wizard.SetSkill(SkillDatabase.SpecializeEvocation, 60);
        string other = SkillDatabase.SpecializeAbjure;
        Check(SkillDatabase.GetCap(wizard, SkillDatabase.SpecializeEvocation) > 50 && SkillDatabase.GetCap(wizard, other) == 50, "one specialization goes past 50, the others stop there");
        int masters = Populations(out int teaching);
        Check(teaching == masters && masters > 350, $"{teaching} of {masters} standing guild masters train");
    }

    private static int Populations(out int teaching)
    {
        var masters = ZonePopulation.Codes.SelectMany(z => ZonePopulation.Census(z).Npcs).Where(n => n.Kind == NpcKind.Trainer).ToList();
        teaching = masters.Count(n => Training.ClassTaughtBy(n) != null);
        return masters.Count;
    }

    /// <summary>A character that was saved before there was training.</summary>
    private static void Keeping()
    {
        CharacterState old = MobClassChecks.Player(ClassId.Druid, 30);
        ProgressionHelper.LearnAutoAbilities(old);
        AbilityDef bought = AbilityDatabase.GetVendorSpells("DRUID", 28, 29)[0];
        old.LearnAbility(bought.Id, "merchant");
        old.SetSkill(SkillDatabase.Defense, 77);
        CharacterSave save = new CharacterSave();
        save.CaptureLearned(old);
        (save.PracticePoints, save.PracticedLevel, save.Languages) = (null, null, null);
        var again = new CharacterState(Draft(RaceId.Human, ClassId.Druid)) { LearnsByDoing = true };
        again.RestoreSave(save);
        Check(old.KnownAbilityIds.All(again.HasLearned) && again.HasLearned(bought.Id), $"an old character keeps its {old.KnownAbilityIds.Count} spells and abilities");
        Check(old.Skills.All(s => again.GetSkill(s.Key) == s.Value), $"and its {old.Skills.Count} skills");
        Check(SkillDatabase.All.Where(s => SkillDatabase.GetCap(again, s.Id) > 0).All(s => again.KnowsSkill(s.Id)), "with every skill of its class known");
        Check(again.Speaks(Languages.Common) == Languages.Fluent, "and it speaks Common");

        CharacterState novice = New(RaceId.Human, ClassId.Warrior, 20);
        novice.PracticePoints = 3;
        CharacterSave second = new CharacterSave();
        second.CaptureLearned(novice);
        var back = new CharacterState(Draft(RaceId.Human, ClassId.Warrior)) { LearnsByDoing = true };
        back.RestoreSave(second);
        Check(back.PracticePoints == 3 && !back.KnowsSkill(SkillDatabase.DoubleAttack) && back.GetSkill(SkillDatabase.Defense) == 0 && Training.GrantPoints(back) == 0, "a new character comes back as it was, untaught skills included");

        // Saved while every spell had to be scribed: it gets what it lacks, and keeps what it bought.
        CharacterState poor = New(RaceId.Human, ClassId.Cleric, 30);
        AbilityDef own = AbilityDatabase.GetVendorSpells("CLERIC", 20, 30)[0];
        poor.LearnAbility(own.Id, "scroll");
        foreach (AbilityDef a in AbilityDatabase.GetVendorSpells("CLERIC", 0, 20)) poor.RemoveAbility(a.Id);
        CharacterSave third = new CharacterSave { Level = 30 };
        third.CaptureLearned(poor);
        var rich = new CharacterState(Draft(RaceId.Human, ClassId.Cleric)) { LearnsByDoing = true };
        rich.RestoreSave(third);
        int due = AbilityDatabase.GetVendorSpells("CLERIC", 0, 20).Count;
        Check(Spells(poor) == 1 && Spells(rich) == due + 1 && rich.HasLearned(own.Id), $"a level 30 cleric without the {due} spells up to level 20 gets them when it is loaded, and no later ones");
    }

    private static void Scribing()
    {
        var all = AbilityDatabase.All.Where(a => a.HasVendorScroll && a.Kind is AbilityKind.Spell or AbilityKind.Song).ToList();
        Check(all.All(a => Scrolls.Taught(Scrolls.For(a)).Any(t => t.Id == a.Id)), $"each of the {all.Count} class spells has a scroll that teaches it");
        var made = all.Select(Scrolls.For).Where(i => i.Id.StartsWith("scroll:")).DistinctBy(i => i.Id).ToList();
        Check(made.Count < 100 && made.All(i => ItemDatabase.Get(i.Id) == i), $"{made.Count} of them had to be made up, and saves find them again");
        CharacterState cleric = New(RaceId.Human, ClassId.Cleric, 24);
        AbilityDef light = all.First(a => a.ClassName == "CLERIC" && a.IsOpen && a.Level == 24), late = all.First(a => a.ClassName == "CLERIC" && a.IsOpen && a.Level == 29), foreign = all.First(a => a.ClassName == "WIZARD" && !all.Any(o => o.ClassName == "CLERIC" && o.Name == a.Name));
        Check(Scrolls.WhyNot(cleric, Scrolls.For(light)) == null, $"a cleric can scribe {light.Name}");
        Check(Scrolls.WhyNot(cleric, Scrolls.For(late)) is { } early && early.Contains("29"), $"not yet {late.Name}");
        Check(Scrolls.WhyNot(cleric, Scrolls.For(foreign)) != null, $"and never {foreign.Name}: {Scrolls.WhyNot(cleric, Scrolls.For(foreign))}");
        cleric.LearnAbility(light.Id, "scroll");
        Check(Scrolls.WhyNot(cleric, Scrolls.For(light)) != null, "a known spell does not use up a second scroll");
        var stock = MerchantSpellCatalog.GetScrollsForSale("CLERIC", 5);
        Check(stock.Any(a => a.Level == 1) && stock.All(a => a.Level <= 5), $"the guild sells {stock.Count} scrolls up to level 5");
    }

    private static void Speaking()
    {
        CharacterState elf = New(RaceId.HighElf, ClassId.Enchanter);
        Check(elf.Speaks(Languages.Elvish) == Languages.Fluent && elf.Speaks(Languages.Common) == Languages.Fluent, "a high elf speaks Elvish and Common");
        Check(elf.Speaks(Languages.Troll) == 0, "but not Troll");
        const string words = "Meet me at the druid ring";
        Check(Languages.Heard(words, 100, 100) == words && Languages.Heard(words, 100, 0, new Random(3)) is var noise && noise != words && noise.Length == words.Length && noise[4] == ' ',
            $"what sounds like \"{Languages.Heard(words, 100, 0, new Random(3))}\" to one is clear to another");
        Check(Languages.Heard(words, 100, 70, new Random(3)).Zip(words).Count(p => p.First == p.Second) > words.Length / 2, $"with a skill of 70: \"{Languages.Heard(words, 100, 70, new Random(3))}\"");
        elf.Tongue = Languages.Elvish;
        var save = new CharacterSave();
        save.CaptureLearned(elf);
        var again = new CharacterState(Draft(RaceId.HighElf, ClassId.Enchanter)) { LearnsByDoing = true };
        again.RestoreSave(save);
        Check(again.Tongue == Languages.Elvish, "the chosen language is saved");
        Check(Languages.LearnChance(0, 100) > Languages.LearnChance(90, 100) && Languages.LearnChance(50, 40) == 0, "hearing teaches less, the more is known, and nothing from someone who knows less");
    }

    internal static async Task<bool> RunZone(GameplaySession game, WorldSession world, Func<string, Task> capture)
    {
        _failures = 0;
        async Task Wait(double seconds) => await game.ToSignal(game.GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);
        CharacterState who = game.Character;
        who.DebugUnkillable = true;
        int first = AbilityDatabase.GetVendorSpells("DRUID", 0, 1).Count;
        Check(Spells(who) == first && first > 0 && who.PracticePoints == 5, $"a new druid has five practice points and its {first} first spells");
        ItemUse? Held(Func<ItemDef, bool> which) => Inventory.Containers(who.Inventory.Root, 0)
            .SelectMany(bag => bag.Slots.Select((s, i) => s != null && which(ItemDatabase.Get(s.Id)!) ? ItemUse.Carried(who.Inventory, bag, i) : null)).FirstOrDefault(u => u != null);
        Check(Held(i => i.IsScroll) == null, "and no scrolls in the bags");
        string cls = AbilityDatabase.NormalizeClass(who.Class.ToString());

        var master = game.Content.Npcs.FirstOrDefault(n => n.IsAlive && Training.ClassTaughtBy(n.Def) == cls);
        Check(master != null, $"a {cls} guild master stands here: {master?.Name}");
        if (master != null)
        {
            world.Player!.TeleportTo(new Vector3(master.WorldX + 1.5f, master.WorldY + .1f, master.WorldZ));
            game.OpenTraining(master);
            await Wait(.3);
            await capture("training_window");
            game.LearnSkill(SkillDatabase.Defense);
            Check(who.GetSkill(SkillDatabase.Defense) > 0 && who.PracticePoints == 4, $"a lesson takes Defense to {who.GetSkill(SkillDatabase.Defense)}");
            game.Skills.Turn(true);
            await Wait(.2);
            await capture("training_languages");
            game.LearnLanguage(Languages.Dwarvish);
            Check(who.Speaks(Languages.Dwarvish) > 0 && who.PracticePoints == 3, $"and one takes Dwarvish to {who.Speaks(Languages.Dwarvish)}");
            world.Player.TeleportTo(new Vector3(master.WorldX + 60f, master.WorldY + 5f, master.WorldZ));
            await Wait(.3);
            game.LearnSkill(SkillDatabase.Defense);
            Check(who.PracticePoints == 3, "walking away ends the lesson");
        }

        // The guild merchant, and a scroll as loot.
        game.Combat.AddCoins(1000000);
        game.Vendor.Open(cls, "Checker");
        AbilityDef soon = game.Vendor.Items.First(a => !who.HasLearned(a.Id));
        int purse = game.Combat.CoinsCopper;
        Check(!game.Vendor.Buy(game.Vendor.Items.ToList().IndexOf(soon)) && game.Combat.CoinsCopper == purse, $"nobody sells a level 1 druid {soon.Name}, which comes at level {soon.Level}");
        await Wait(.3);
        await capture("training_vendor_free");
        game.Vendor.Close();
        // The way up, by experience as in play.
        while (who.Level < 20)
        {
            int level = who.Level;
            who.AddExperience(who.ExperienceForNextLevel);
            if (who.Level == level) break;
            if (Spells(who) != AbilityDatabase.GetVendorSpells(cls, 0, who.Level).Count) Check(false, $"{Spells(who)} spells at level {who.Level}");
        }
        Check(who.Level == 20 && Spells(who) == AbilityDatabase.GetVendorSpells(cls, 0, 20).Count, $"a druid of level {who.Level} knows {Spells(who)} spells without a scroll");
        who.SetLevel(24);
        AbilityDef next = MerchantSpellCatalog.GetScrollsForSale(cls, 24).First(a => !who.HasLearned(a.Id));
        game.Vendor.Open(cls, "Checker");
        await Wait(.3);
        await capture("training_vendor");
        bool bought = game.Vendor.Buy(game.Vendor.Items.ToList().IndexOf(next));
        Check(bought && !who.HasLearned(next.Id) && Held(i => i.Id == Scrolls.For(next).Id) is { } held && game.Scribe(held) && who.HasLearned(next.Id), $"{next.Name} is bought, carried and scribed");
        game.Vendor.Close();
        AbilityDef high = AbilityDatabase.All.First(a => a.ClassName == cls && a.HasVendorScroll && a.IsOpen && a.Level == 29);
        who.Inventory.Grant(Scrolls.For(high).Id);
        Check(Held(i => i.IsScroll) is { } loot && !game.Scribe(loot) && loot.Left() == 1, $"{high.Name} stays a scroll until level 29");
        who.SetLevel(29);
        Check(Held(i => i.IsScroll) is { } ready && game.Scribe(ready) && who.HasLearned(high.Id), "and is scribed then");
        game.Skills.Toggle();
        await Wait(.3);
        await capture("training_skills");
        game.Skills.Close();
        GD.Print($"TRAINING zone: {_failures} failures");
        return _failures == 0;
    }
}
