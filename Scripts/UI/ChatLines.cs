using System.Text.RegularExpressions;

namespace CampCheck.UI;

/// <summary>How much of what the game itself writes a chat window shows. What players and creatures say always comes through.</summary>
internal enum Amount { Normal, Everything, Quiet }

/// <summary>Which lines are routine, and which are of the same sort. docs/reference/chat-and-reports.md</summary>
internal static partial class ChatLines
{
    /// <summary>What somebody says, not what the game tells.</summary>
    internal static bool Spoken(ChatKind kind)=>kind<=ChatKind.Tell || kind is ChatKind.Raid or ChatKind.General or ChatKind.Yell or ChatKind.Channel;

    internal static bool Fits(Amount amount,ChatKind kind,string text)=>amount==Amount.Everything || kind switch
    {
        ChatKind.Combat=>!RoutineCombat().IsMatch(text) && (amount!=Amount.Quiet || !Blow().IsMatch(text) && !Refusal().IsMatch(text)),
        ChatKind.System=>!RoutineSystem().IsMatch(text) && (amount!=Amount.Quiet || !Refusal().IsMatch(text) && !Chatter().IsMatch(text)),
        _=>true
    };

    /// <summary>Whether there is an amount in it. The one in "1H Slash" is part of a name.</summary>
    internal static bool Counts(string text)=>Amounts().IsMatch(text);

    /// <summary>What a line has in common with others of its sort: no numbers, and a star for each name.</summary>
    internal static string Sort(string text,IEnumerable<string> names)
    {
        foreach (string name in names.Where(n=>n.Length>1 && text.Contains(n,StringComparison.OrdinalIgnoreCase)).Distinct().OrderByDescending(n=>n.Length))
            text=Regex.Replace(text,$@"(?<!\w){Regex.Escape(name)}(?!\w)","*",RegexOptions.IgnoreCase);
        // Which spell it was matters, unlike whom it hit.
        if (Deed().Match(text) is { Success: true } deed) return Amounts().Replace(deed.Groups[1].Value,"#")+"*";
        text=Number().Replace(Item().Replace(text,"*"),"#");
        return LaterName().Replace(Doer().Replace(FirstName().Replace(text,"*"),"*"),"*");
    }

    // Shown only with Everything.
    [GeneratedRegex(@"^.+ tries to hit .+, but misses!$|keeps concentration\.$|^You begin your melody\.$|^Your melody ends\.$|^Your focus spares ")]
    private static partial Regex RoutineCombat();
    [GeneratedRegex(@"^Attacking .+!$|^Auto-attack off\.$|^You (sit down and rest|stand up|crouch)\.$| loses interest and returns home\.$")]
    private static partial Regex RoutineSystem();

    // Left out with Quiet: every single blow and heal, what did not work, and what happens all the time.
    [GeneratedRegex(@" - \d+ (damage|healing) to |^\S.* missed .+\.$| cannot hurt .+\.$|^A rune protects |^You (dodge|parry|block|riposte)|(dodges|parries|blocks|ripostes) your attack!$|\(\d+\)$| for \d+( points of damage)?\.$|^You unleash a flurry| (casts|sings|uses) | lands on |fizzles!| misses a note\.$|has no effect on ")]
    private static partial Regex Blow();
    [GeneratedRegex(@"^(Your|The) target is |^Target is |^You (cannot act|cannot see your target|cannot use|must be|must stand|must wear|need |have no (valid )?target|have not learned|are already casting|are silenced|do not have (a pet|enough))|^Insufficient mana|^Your spell did not take hold|is not an attackable enemy|^No matching target|^No available assist|^Select a target")]
    private static partial Regex Refusal();
    [GeneratedRegex(@"^Your faction standing with |^.+ is dead\.$| raised to \d+\.$")]
    private static partial Regex Chatter();

    [GeneratedRegex(@"(?<!\w)\d+(?!\w)")] private static partial Regex Amounts();
    [GeneratedRegex(@"^(.+ - \d+ (?:damage|healing) to |.+ missed )\S.*$")] private static partial Regex Deed();
    [GeneratedRegex(@"\[[^\[\]]+\]")] private static partial Regex Item();
    [GeneratedRegex(@"\d+([.,:]\d+)*")] private static partial Regex Number();
    // One capital at the start only begins the sentence. Two of them are a name.
    [GeneratedRegex(@"^(?!(You|Your|The|An?|No|It|Its|This|Only)\b)\p{Lu}[\w'’`-]*( (of|the|and)(?= ))* \p{Lu}[\w'’`-]*(( (of|the|and))* \p{Lu}[\w'’`-]*)*")]
    private static partial Regex FirstName();
    // One does when it is about what somebody does, such as "Kessa has come online".
    [GeneratedRegex(@"^(?!(This|That|It|There|The|Your|Something|Somebody|Nothing|Nobody|Everybody|Only|What)\b)\p{Lu}[\w’`-]*(?='s |’s | (has|is|was|joined|left|\p{Ll}+s) )")]
    private static partial Regex Doer();
    [GeneratedRegex(@"(?<=[\w*,:·] )\p{Lu}[\w'’`-]*(( (of|the|and))* \p{Lu}[\w'’`-]*)*")]
    private static partial Regex LaterName();
}
