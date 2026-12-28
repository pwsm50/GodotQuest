using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using Godot;
using static CampCheck.Diagnostics.MobClassChecks;

namespace CampCheck.Diagnostics;

/// <summary>The class spells up to level 65. CAMP_CHECK_SPELLS_ONLY=1 checks them without a world.</summary>
internal static class ClassSpellChecks
{
    private static int _failures;

    private static void Check(bool ok, string text)
    {
        GD.Print($"SPELLS {(ok ? "ok  " : "FAIL")} {text}");
        if (!ok) _failures++;
    }

    private static AbilityDef Of(string id) => AbilityDatabase.Get(id) ?? throw new InvalidOperationException("no ability " + id);

    internal static bool RunRules()
    {
        _failures = 0;
        int before = Expansions.Open;
        Expansions.Set(Expansions.PlanesOfPower);
        Catalog();
        Scrolls();
        Expansions.Set(before);
        Healing();
        Harming();
        Stacking();
        Pets();
        Expansions.Set(Expansions.PlanesOfPower);
        Everything();
        Expansions.Set(before);
        GD.Print($"SPELLS rules: {_failures} failures");
        return _failures == 0;
    }

    private static void Catalog()
    {
        foreach (var group in AbilityDatabase.All.Where(a => a.Kind is AbilityKind.Spell or AbilityKind.Song).GroupBy(a => a.ClassName).OrderBy(g => g.Key))
            Check(group.Any(a => a.Level is >= 60 and <= 65), $"{group.Key}: {group.Count()} spells, {group.Count(a => a.Level > 20)} of them above level 20, the last at level {group.Max(a => a.Level)}");
        var lost = ClassSpells.All.SelectMany(r => r.Classes.Select(c => (r, c))).Where(p => !AbilityDatabase.ForClass(p.c.Key).Any(a => ClassSpells.Plain(a.Name) == ClassSpells.Plain(p.r.Spell.Name))).ToList();
        Check(lost.Count == 0, $"no spell of the file is missing: [{string.Join(", ", lost.Select(p => p.r.Spell.Name))}]");
        Check(AbilityDatabase.All.Select(a => a.Id).Distinct().Count() == AbilityDatabase.All.Count, "every ability has its own id");
        var mute = AbilityDatabase.All.Where(a => a.Spell != null && a.Description == "").Select(a => a.Id).ToList();
        Check(mute.Count == 0, $"every spell says what it does: [{string.Join(", ", mute)}]");
        AbilityDef complete = Of("cleric_complete_healing"), comet = Of("wizard_ice_comet");
        Check(complete is { Level: 39, ManaCost: 400f, CastTimeSeconds: 10f }, "Complete Healing: level 39, 400 mana, 10 seconds");
        Check(comet is { Level: 49, ManaCost: 400f } && comet.DamageAt(50) == 1120, $"Ice Comet: level 49, 400 mana, {comet.DamageAt(50)} damage");
    }

    private static void Scrolls()
    {
        var sold = Enum.GetNames<ClassId>().Sum(c => AbilityDatabase.GetVendorSpells(c, 20, 50).Count);
        CharacterState cleric = MobClassChecks.Player(ClassId.Cleric, 39);
        var listed = MerchantStock.AllScrolls().ToList();
        var known = AbilityDatabase.All.Select(a => MerchantStock.Plain(a.Name)).ToHashSet();
        var blank = listed.Where(n => !known.Contains(MerchantStock.Plain(n))).OrderBy(n => n).ToList();
        Check(blank.Count * 10 < listed.Count, $"merchants sell {listed.Count} different scrolls, and {listed.Count - blank.Count} have their spell. Not: {string.Join(", ", blank)}");
        int fromMerchants = AbilityDatabase.All.Count(a => a.Level is > 20 and <= 50 && MerchantStock.ScrollPrice(a) != null);
        GD.Print($"SPELLS info {fromMerchants} of the scrolls above level 20 are on a merchant's own list");
        Check(sold > 500, $"{sold} scrolls above level 20 for guild merchants");
        Check(MerchantSpellCatalog.TryBuyScroll(cleric, "cleric_complete_healing", out int price) && price > 0 && cleric.HasLearned("cleric_complete_healing"), $"Complete Healing can be bought at level 39 for {price} copper");
    }

    /// <summary>A caster who knows everything of the class and never runs dry or fizzles.</summary>
    private static (CharacterState, CombatEngine) Caster(ClassId cls, int level = 50)
    {
        // The tester is human, and there are no human shamans.
        if (cls == ClassId.Shaman) cls = ClassId.Druid;
        CharacterState player = MobClassChecks.Player(cls, level);
        player.SetAllAbilities(true);
        return (player, Engine(player));
    }

    private static bool Cast(CombatEngine engine, string id, CombatMob? target = null)
    {
        bool began = engine.TryUseAbility(id, target);
        for (int i = 0; i < 600 && engine.IsCasting; i++) engine.Tick(.1f);
        engine.StopSong();
        return began;
    }

    private static void Healing()
    {
        var (cleric, engine) = Caster(ClassId.Cleric);
        cleric.SetHp(1);
        int start = cleric.Hp;
        Cast(engine, "cleric_complete_healing");
        Check(cleric.Hp == cleric.MaxHp, $"Complete Healing fills {start} to {cleric.Hp} of {cleric.MaxHp}");
        int before = cleric.MaxHp;
        Cast(engine, "cleric_symbol_of_naltron");
        Check(cleric.MaxHp > before && cleric.Hp == cleric.MaxHp, $"Symbol of Naltron raises health from {before} to {cleric.MaxHp} and fills it");
        var (shaman, dance) = Caster(ClassId.Shaman);
        shaman.SetHp(20);
        Check(!Cast(dance, "shaman_cannibalize") && shaman.Hp >= 20, "nobody dies of Cannibalize");
        var (enchanter, clear) = Caster(ClassId.Enchanter);
        Cast(clear, "enchanter_clarity");
        Check(enchanter.ActiveEffects.Any(e => e.Name == "Clarity" && e.ManaPerTick > 0 && e.DurationSeconds >= 1200), "Clarity brings back mana");
    }

    private static void Harming()
    {
        var (_, engine) = Caster(ClassId.Wizard);
        CombatMob mob = Custom(engine, ClassId.Warrior, 45);
        Cast(engine, "wizard_ice_comet", mob);
        Check(mob.MaxHp - mob.Hp == 1120, $"Ice Comet does {mob.MaxHp - mob.Hp}");
        mob.Hp = mob.MaxHp;
        Cast(engine, "wizard_lava_storm", mob);
        int first = mob.MaxHp - mob.Hp;
        engine.Tick(9f);
        Check(first == 128 && mob.MaxHp - mob.Hp == 384, $"Lava Storm falls in three waves: {first}, then {mob.MaxHp - mob.Hp} in all");
        var (_, dark) = Caster(ClassId.Necromancer);
        CombatMob beast = Custom(dark, ClassId.Warrior, 45);
        Check(!Cast(dark, "necromancer_expel_undead", beast), "Expel Undead only works on the undead");
        CharacterState necro = MobClassChecks.Player(ClassId.Necromancer, 50);
        necro.SetAllAbilities(true);
        CombatEngine drain = Engine(necro);
        CombatMob prey = Custom(drain, ClassId.Warrior, 45);
        prey.Z = 25f;
        necro.SetHp(100);
        Cast(drain, "necromancer_bond_of_death", prey);
        drain.Tick(9f);
        Check(prey.Hp < prey.MaxHp && necro.Hp >= 180, $"Bond of Death takes {prey.MaxHp - prey.Hp} and leaves its caster at {necro.Hp}: {string.Join(", ", necro.ActiveEffects.Select(e => $"{e.Name} {e.HpPerTick}"))}");
    }

    private static void Stacking()
    {
        var (enchanter, engine) = Caster(ClassId.Enchanter);
        Cast(engine, "enchanter_swift_like_the_wind");
        float fast = enchanter.HastePct;
        Cast(engine, "enchanter_alacrity");
        Check(enchanter.HastePct == fast && !enchanter.ActiveEffects.Any(e => e.Name == "Alacrity"), $"Alacrity does not take hold over {fast}% haste");
        enchanter.ClearEffects();
        Cast(engine, "enchanter_alacrity");
        float slow = enchanter.HastePct;
        Cast(engine, "enchanter_swift_like_the_wind");
        Check(slow > 0 && enchanter.HastePct == fast && enchanter.ActiveEffects.Count(e => e.HastePct > 0) == 1, $"and gives way to it, {slow}% to {enchanter.HastePct}%");
        var (_, shaman) = Caster(ClassId.Shaman);
        CombatMob mob = Custom(shaman, ClassId.Warrior, 45);
        Cast(shaman, "shaman_togors_insects", mob);
        float held = mob.SlowPercent;
        Cast(shaman, "shaman_tagars_insects", mob);
        Check(held > 20 && mob.SlowPercent == held && mob.SnarePercent == 0, $"slows do not add up ({held}%) and leave the feet alone");
    }

    private static void Pets()
    {
        var (_, engine) = Caster(ClassId.Magician);
        Cast(engine, "magician_greater_conjuration_earth");
        PetState pet = engine.Pet!;
        Check(pet is { Level: 41, MaxHp: 3075, ModelCode: "elemental_earth" }, $"Greater Conjuration: Earth calls a level {pet.Level} {pet.Name} with {pet.MaxHp} health");
        Cast(engine, "magician_burnout_iii");
        Check(pet.HastePct >= 50 && pet.Strength == 50, $"Burnout III: {pet.HastePct}% haste, {pet.Strength} strength");
        pet.Hp = 100;
        Cast(engine, "magician_renew_summoning");
        Check(pet.Hp > 200, $"Renew Summoning heals it to {pet.Hp}");
        Check(!engine.TryUseAbility("necromancer_renew_bones"), "Renew Bones only mends the undead");
        var (_, dark) = Caster(ClassId.Necromancer);
        Cast(dark, "necromancer_invoke_death");
        Check(dark.Pet is { Level: 41, IsUndead: true }, "Invoke Death calls a level 41 skeleton");
    }

    /// <summary>Every spell is cast once on something it works on and has to leave a mark.</summary>
    private static void Everything()
    {
        var idle = new List<string>();
        var caster = MobClassChecks.Player(ClassId.Cleric, 65);
        caster.SetAllAbilities(true);
        caster.DebugUnkillable = true;
        foreach (AbilityDef ability in AbilityDatabase.All.Where(a => a.Spell != null))
        {
            MobSpell spell = ability.Spell!;
            caster.ClearEffects();
            CombatEngine engine = Engine(caster);
            bool marked = false;
            CombatMob mob = Custom(engine, ClassId.Warrior, 20);
            mob.Hp = mob.MaxHp - 1;
            string kind = spell.TargetType switch { 9 => "an animal", 10 => "undead", 11 => "summoned", _ => "" };
            if (kind != "") mob.Profile = mob.Profile with { BodyType = spell.TargetType switch { 9 => 21, 10 => 3, _ => 28 } };
            if (ability.TargetType == AbilityTarget.Pet) { engine.TryUseAbility("necromancer_cavorting_bones"); engine.Tick(9f); if (engine.Pet is { } own) own.Hp = 1; }
            caster.SetHp(caster.MaxHp / 2);
            caster.SpendMana(caster.Mana / 2);
            engine.PlayerShadowStepped += () => marked = true;
            engine.ItemSummoned += _ => marked = true;
            engine.CombatText += (_, _, _) => marked = true;
            engine.Message += text => marked |= text.Contains("returns to where") || text.Contains("feigns") || text.Contains("forgets") || text.Contains("resisted") || text.Contains("answers your call");
            string said = "";
            engine.Message += text => said = text;
            int mana = caster.Mana, petHp = engine.Pet?.Hp ?? 0;
            bool began = engine.TryUseAbility(ability.Id, mob);
            for (int i = 0; i < 400 && engine.IsCasting; i++) engine.Tick(.1f);
            marked |= caster.ActiveEffects.Any() || mob.Effects.Count > 0 || caster.Mana > mana || engine.Pet?.Effects.Count > 0 || engine.Pet?.Hp > petHp;
            // Nothing here is poisoned, sick, blind, enchanted or tired.
            marked |= spell.Effects.All(e => e.Kind is 20 or 24 or 27 or 35 or 36 or 116 or 10);
            if (!began || !marked) idle.Add($"{ability.Id} ({said})");
        }
        Check(idle.Count == 0, $"each of {AbilityDatabase.All.Count(a => a.Spell != null)} spells does something: [{string.Join(", ", idle)}]");
    }
}
