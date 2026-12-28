using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Net;
using CampCheck.UI;

namespace CampCheck;

// The language that the player talks in, and what they learn from others. The server passes words on as they were said,
// with their language. docs/reference/languages.md.
public partial class GameplaySession
{
    /// <summary>What goes out of character, and gestures, everybody understands.</summary>
    private Tongue Spoken(ChatKind kind)
        => kind is ChatKind.Say or ChatKind.Shout or ChatKind.Auction or ChatKind.Tell or ChatKind.Group or ChatKind.Guild or ChatKind.Raid
            ? new((byte)Character.Tongue, (byte)Character.Speaks(Character.Tongue)) : Tongue.Common;

    private string InTongue(int language)
        => language == Languages.Common ? "" : Character.Speaks(language) == 0 ? ", in an unknown tongue" : $", in {Languages.Name(language)}";

    private void ChooseLanguage(string wanted)
    {
        if (wanted == "")
        {
            Say(ChatKind.System, $"You are speaking {Languages.Name(Character.Tongue)}. You know "
                + string.Join(", ", Character.Tongues.Where(t => t.Value > 0).OrderBy(t => t.Key).Select(t => $"{Languages.Name(t.Key)} ({t.Value})")) + ". Change with /language and its name.");
            return;
        }
        if (Languages.Find(wanted) is not { } language) { Say(ChatKind.System, $"There is no language called {wanted}."); return; }
        if (Character.Speaks(language) == 0) { Say(ChatKind.System, $"You do not know any {Languages.Name(language)}."); return; }
        Character.Tongue = language;
        Say(ChatKind.System, $"You now speak {Languages.Name(language)}.");
        WorldChanged?.Invoke();
    }

    /// <summary>Someone in the group talks in a language that the player does not master yet.</summary>
    private void LearnByHearing(Tongue tongue)
    {
        if (!Character.IsAlive || Random.Shared.NextDouble() >= Languages.LearnChance(Character.Speaks(tongue.Language), tongue.Skill)) return;
        Character.SetLanguage(tongue.Language, Character.Speaks(tongue.Language) + 1);
        Say(ChatKind.System, $"You have become better at {Languages.Name(tongue.Language)}! ({Character.Speaks(tongue.Language)})");
        WorldChanged?.Invoke();
    }
}
