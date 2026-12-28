using CampCheck.Game.Combat;

namespace CampCheck.Game.Characters;

/// <summary>What grows with the level, at one moment.</summary>
internal readonly record struct LevelStats(int Level, int Health, int Mana, int Endurance, int Armor, int Attack, int Practice, bool Advances)
{
    internal static LevelStats Of(CharacterState who)
        => new(who.Level, who.MaxHp, who.MaxMana, who.MaxEndurance, who.ArmorClass, who.AttackPower, who.PracticePoints, who.Alternate.CanEarn);
}

/// <summary>One step up: from which level to which, what each value is now and by how much it grew.</summary>
internal sealed record LevelGain(int From, LevelStats Now, IReadOnlyList<(string Name, int Now, int By)> Stats, bool StartsAdvancing)
{
    internal static LevelGain Between(LevelStats old, LevelStats now)
    {
        var stats = new List<(string, int, int)> { ("Health", now.Health, now.Health - old.Health) };
        if (now.Mana > 0) stats.Add(("Mana", now.Mana, now.Mana - old.Mana));
        stats.Add(("Endurance", now.Endurance, now.Endurance - old.Endurance));
        stats.Add(("Armor class", now.Armor, now.Armor - old.Armor));
        stats.Add(("Attack", now.Attack, now.Attack - old.Attack));
        if (now.Practice > old.Practice) stats.Add(("Practice points", now.Practice, now.Practice - old.Practice));
        return new(old.Level, now, stats, now.Advances && !old.Advances);
    }

    /// <summary>Two steps in a row as one. The growth adds up, so gear changed in between does not count as gained.</summary>
    internal LevelGain Then(LevelGain next)
    {
        int Before(string name) => Stats.Where(s => s.Name == name).Sum(s => s.By);
        var stats = next.Stats.Select(s => (s.Name, s.Now, s.By + Before(s.Name))).ToList();
        foreach (var lone in Stats.Where(s => next.Stats.All(n => n.Name != s.Name))) stats.Add(lone);
        return new(From, next.Now, stats, StartsAdvancing || next.StartsAdvancing);
    }

    private bool IsNew(int level) => level > From && level <= Now.Level;

    /// <summary>Spells and songs that are new: known at once up to level 20, from scrolls after that.</summary>
    internal IReadOnlyList<AbilityDef> Spells(CharacterState who) => AbilityDatabase.GetVendorSpells(who.Class.ToString(), From, Now.Level);

    /// <summary>Skills of the class that a guild master teaches from now on, without those that the character knows already.</summary>
    internal IReadOnlyList<string> ToTrain(CharacterState who) => FreshSkills(who).Where(s => who.LearnsByDoing && !who.KnowsSkill(s.Id)).Select(s => s.Name).ToList();

    /// <summary>What the character can do at once. An ability whose skill must be trained first is in ToTrain instead.</summary>
    internal IReadOnlyList<(string Name, AbilityDef? Ability)> Abilities(CharacterState who)
    {
        var untrained = ToTrain(who);
        var found = AbilityDatabase.Natural(who).Where(a => a.Kind == AbilityKind.Ability && !a.HasVendorScroll && IsNew(a.Level) && !untrained.Contains(a.Name))
            .OrderBy(a => a.Level).Select(a => (a.Name, (AbilityDef?)a)).ToList();
        foreach (var skill in FreshSkills(who))
            if (!untrained.Contains(skill.Name) && found.All(f => f.Name != skill.Name)) found.Add((skill.Name, null));
        if (StartsAdvancing) found.Add(("Alternate Advancement", null));
        return found;
    }

    private IEnumerable<SkillDef> FreshSkills(CharacterState who)
    {
        string cls = who.Class.ToString();
        return SkillDatabase.All.Where(s => SkillDatabase.GetCap(cls, Now.Level, s.Id) > 0 && SkillDatabase.GetCap(cls, From, s.Id) == 0
            && SkillDatabase.GetCap(who, s.Id) > 0 && Training.Inborn(who.Race, s.Id) == 0);
    }
}
