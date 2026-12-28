using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.UI;

namespace CampCheck;

// Skills, practice points and guild masters. They belong to the character, so on a server the player's own game decides
// about them, like about its bags. docs/reference/skill-training.md.
public partial class GameplaySession
{
    internal SkillsWindow Skills { get; private set; } = null!;
    private SpawnedNpc? _teacher;
    private bool _isNew;

    private void WireTraining()
    {
        AddChild(Skills = new SkillsWindow(Character, () => Combat.CoinsCopper));
        Skills.SkillAsked += LearnSkill;
        Skills.LanguageAsked += LearnLanguage;
        Skills.Closed += () => _teacher = null;
        Content.TrainingRequested += OpenTraining;
        Sheet.OpenSkills += Skills.Toggle;
        Combat.PlayerDied += Skills.Close;
    }

    /// <summary>A new character: a little skill, five lessons, and the first scrolls of its class in the bags.</summary>
    private void BeginLearning()
    {
        Training.Begin(Character);
        Training.GrantPoints(Character);
        foreach (int scroll in Training.StartingScrolls(Character.Class))
            if (DroppedItems.FindId(scroll) is { } id) Character.Inventory.Grant(id);
    }

    /// <summary>Writes the spell of a scroll in the bags into the spell book.</summary>
    internal bool Scribe(ItemUse scroll)
    {
        string? why = !Character.IsAlive ? "You cannot do that while you are dead." : Combat.IsCasting ? "You are busy casting." : scroll.Left() == 0 ? "It is no longer there."
            : Scrolls.WhyNot(Character, scroll.Item);
        if (why != null) { ShowMessage(why); return false; }
        AbilityDef lesson = Scrolls.LessonFor(Character, scroll.Item)!;
        if (!Character.LearnAbility(lesson.Id, "scroll")) return false;
        scroll.Spend();
        ShowMessage($"You have scribed {lesson.Name} into your spell book ({KeyBindings.Name(GameAction.SpellBook)}).");
        ActionBar.Place(lesson.Id);
        ActionBar.Refresh();
        Sheet.UpdateBag();
        if (Vendor.IsOpen) Vendor.Refresh();
        WorldChanged?.Invoke();
        return true;
    }

    private double Tuition(SpawnedNpc teacher) => MerchantStock.Markup(Character.GetStat(StatId.Charisma), 0, Factions.Con(teacher));

    internal void OpenTraining(SpawnedNpc npc)
    {
        if (!Character.IsAlive || Training.ClassTaughtBy(npc.Def) is not { } taught) return;
        if (taught != AbilityDatabase.NormalizeClass(Character.Class.ToString()))
        {
            ShowMessage($"{npc.Name} trains only {ClassicZoneContentDatabase.ClassDisplayName(taught)}s.");
            return;
        }
        if (Factions.IsFighting(npc) || Factions.Con(npc) >= FactionCon.Apprehensive) { ShowMessage($"{npc.Name} will not train someone like you."); return; }
        if (Character.IsInvisible) { ShowMessage($"{npc.Name} cannot see you."); return; }
        _teacher = npc;
        Content.EndDialog();
        Skills.Teach(npc.Name, Tuition(npc));
    }

    private void TickTraining()
    {
        if (_teacher is { } teacher && (!teacher.IsAlive || !InTalkRange(teacher))) Skills.Close();
    }

    internal void LearnSkill(string skill)
    {
        if (_teacher is not { } teacher) return;
        bool isNew = !Character.KnowsSkill(skill);
        if (!Training.Teach(Character, skill, Tuition(teacher), Combat.CoinsCopper, Combat.TrySpendCoins)) return;
        string name = SkillDatabase.Get(skill)!.Name;
        Say(ChatKind.System, isNew ? $"You have learned {name}! ({Character.GetSkill(skill)})" : $"You have become better at {name}! ({Character.GetSkill(skill)})");
        AfterLesson();
    }

    internal void LearnLanguage(int language)
    {
        if (_teacher is not { } teacher || !Training.TeachWords(Character, language, Tuition(teacher), Combat.CoinsCopper, Combat.TrySpendCoins)) return;
        Say(ChatKind.System, $"You have become better at {Languages.Name(language)}! ({Character.Speaks(language)})");
        AfterLesson();
    }

    private void AfterLesson()
    {
        Character.NotifyChanged();
        ActionBar.Refresh();
        WorldChanged?.Invoke();
    }

    private void GrantPractice()
    {
        if (!Character.LearnsByDoing || Training.GrantPoints(Character) == 0) return;
        string cls = Character.Class.ToString();
        var fresh = SkillDatabase.All.Where(s => !Character.KnowsSkill(s.Id) && SkillDatabase.GetCap(cls, Character.Level, s.Id) > 0
            && SkillDatabase.GetCap(cls, Character.Level - 1, s.Id) == 0 && SkillDatabase.GetCap(Character, s.Id) > 0).Select(s => s.Name).ToArray();
        Say(ChatKind.System, $"You have {Character.PracticePoints} practice points for your guild master."
            + (fresh.Length > 0 ? $" You can now be taught {string.Join(", ", fresh)}." : ""));
    }
}
