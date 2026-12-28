using CampCheck.World;

namespace CampCheck.Game.Social;

/// <summary>
/// The social commands such as /wave. The names are EverQuest's. The lines follow its pattern, one for a target and one
/// without, but not every word has been compared with it. docs/reference/social.md.
/// </summary>
internal static class Emotes
{
    /// <param name="Alone">In {} is what differs between "you" and somebody else. %t is the target.</param>
    internal sealed record Emote(string Name, string Alone, string At, AvatarAnimState? Motion);

    private static readonly Emote[] All =
    [
        new("agree", "{nod|nods} in agreement.", "{agree|agrees} with %t.", AvatarAnimState.Nod),
        new("amaze", "{gasp|gasps} in amazement.", "{gasp|gasps} at %t in amazement.", AvatarAnimState.Amaze),
        new("apologize", "{apologize|apologizes} to everyone around.", "{apologize|apologizes} to %t whole-heartedly.", AvatarAnimState.Bow),
        new("applaud", "{applaud|applauds}. Bravo!", "{give|gives} %t a round of applause.", AvatarAnimState.Clap),
        new("bird", "{make|makes} a rude gesture.", "{make|makes} a rude gesture at %t.", AvatarAnimState.Rude),
        new("bite", "{look|looks} around for someone to bite.", "{bite|bites} %t on the leg!", null),
        new("bleed", "{bleed|bleeds} quietly.", "{bleed|bleeds} all over %t.", AvatarAnimState.Distress),
        new("blink", "{blink|blinks} in disbelief.", "{blink|blinks} at %t in disbelief.", AvatarAnimState.Blink),
        new("blush", "{blush|blushes} profusely.", "{blush|blushes} at %t.", AvatarAnimState.Blush),
        new("boggle", "{boggle|boggles}, shaking {your|their} head and looking confused.", "{boggle|boggles} at %t, shaking {your|their} head and looking confused.", AvatarAnimState.LookAround),
        new("bonk", "{look|looks} around for someone to bonk.", "{bonk|bonks} %t on the head!", null),
        new("bored", "{inform|informs} everyone that {you are|they are} bored.", "{inform|informs} %t that {you are|they are} bored.", AvatarAnimState.Yawn),
        new("bounce", "{bounce|bounces} with excitement.", "{bounce|bounces} around %t.", null),
        new("bow", "{bow|bows}.", "{bow|bows} before %t.", AvatarAnimState.Bow),
        new("brb", "{let|lets} everyone know that {you|they} will be right back.", "{let|lets} %t know that {you|they} will be right back.", AvatarAnimState.Wave),
        new("burp", "{burp|burps} loudly.", "{burp|burps} loudly at %t.", AvatarAnimState.Cough),
        new("bye", "{wave|waves} goodbye to everyone.", "{wave|waves} goodbye to %t.", AvatarAnimState.Wave),
        new("cackle", "{cackle|cackles} gleefully.", "{cackle|cackles} gleefully at %t.", AvatarAnimState.Laugh),
        new("calm", "{look|looks} peaceful and calm.", "{try|tries} to calm down %t.", null),
        new("cheer", "{cheer|cheers}.", "{cheer|cheers} at %t.", AvatarAnimState.Cheer),
        new("chuckle", "{chuckle|chuckles}.", "{chuckle|chuckles} at %t.", AvatarAnimState.Chuckle),
        new("clap", "{clap|claps} {your|their} hands together. Hurray!", "{clap|claps} happily for %t. Hurray!", AvatarAnimState.Clap),
        new("comfort", "{need|needs} to be comforted.", "{comfort|comforts} %t.", null),
        new("congratulate", "{congratulate|congratulates} everyone on a job well done.", "{congratulate|congratulates} %t on a job well done.", AvatarAnimState.Clap),
        new("cough", "{cough|coughs}.", "{cough|coughs} at %t.", AvatarAnimState.Cough),
        new("cringe", "{cringe|cringes}.", "{cringe|cringes} away from %t.", AvatarAnimState.Distress),
        new("cry", "{cry|cries}.", "{cry|cries} over %t.", AvatarAnimState.Cry),
        new("curious", "{look|looks} around curiously.", "{look|looks} at %t curiously.", AvatarAnimState.LookAround),
        new("dance", "{stand|stands} on {your|their} tip-toes and {do|does} a dance of joy!", "{grab|grabs} hold of %t and {begin|begins} to dance.", AvatarAnimState.Dance),
        new("drool", "{drool|drools}. Something must have {you|them} all fired up!", "{drool|drools} all over %t.", AvatarAnimState.Drool),
        new("eye", "{raise|raises} an eyebrow inquisitively.", "{raise|raises} an eyebrow at %t.", AvatarAnimState.Glare),
        new("fidget", "{fidget|fidgets}.", "{fidget|fidgets} nervously while waiting for %t.", AvatarAnimState.TapFoot),
        new("finger", "{make|makes} a rude gesture.", "{make|makes} a rude gesture at %t.", AvatarAnimState.Rude),
        new("flex", "{flex|flexes} {your|their} muscles proudly.", "{flex|flexes} at %t.", null),
        new("flipoff", "{make|makes} a rude gesture.", "{make|makes} a rude gesture at %t.", AvatarAnimState.Rude),
        new("frown", "{frown|frowns}.", "{frown|frowns} at %t.", AvatarAnimState.Glare),
        new("gasp", "{gasp|gasps} in astonishment.", "{gasp|gasps} at %t in astonishment.", AvatarAnimState.Amaze),
        new("gesture", "{gesture|gestures} wildly.", "{gesture|gestures} at %t.", AvatarAnimState.Point),
        new("giggle", "{giggle|giggles}.", "{giggle|giggles} at %t.", AvatarAnimState.Chuckle),
        new("glare", "{glare|glares} at nothing in particular.", "{turn|turns} an icy glare upon %t.", AvatarAnimState.Glare),
        new("grin", "{grin|grins} evilly.", "{grin|grins} evilly at %t.", null),
        new("groan", "{groan|groans}.", "{groan|groans} at the sight of %t.", AvatarAnimState.Distress),
        new("grovel", "{grovel|grovels} pitifully.", "{grovel|grovels} before %t pitifully.", AvatarAnimState.KneelDown),
        new("happy", "{smile|smiles} happily. Such joy!", "{tell|tells} %t how happy {you are|they are}.", AvatarAnimState.Cheer),
        new("hug", "{hug|hugs} {yourself|themselves}.", "{hug|hugs} %t.", null),
        new("hungry", "{let|lets} everyone know that {you are|they are} hungry.", "{let|lets} %t know that {you are|they are} hungry.", AvatarAnimState.Distress),
        new("introduce", "{introduce|introduces} {yourself|themselves}. Hi there!", "{introduce|introduces} {yourself|themselves} to %t.", AvatarAnimState.Bow),
        new("jk", "{let|lets} everyone know that {you were|they were} just kidding.", "{let|lets} %t know that {you were|they were} just kidding.", null),
        new("kiss", "{blow|blows} a kiss into the air.", "{kiss|kisses} %t on the cheek.", null),
        new("kneel", "{kneel|kneels} down.", "{kneel|kneels} before %t in humility and reverence.", AvatarAnimState.KneelDown),
        new("laugh", "{laugh|laughs}.", "{laugh|laughs} at %t.", AvatarAnimState.Laugh),
        new("lost", "{announce|announces} that {you are|they are} completely lost.", "{inform|informs} %t that {you are|they are} completely lost.", null),
        new("massage", "{look|looks} around for someone to massage.", "{massage|massages} %t's shoulders.", null),
        new("moan", "{start|starts} to moan.", "{moan|moans} at %t.", null),
        new("mourn", "{lower|lowers} {your|their} head and {mourn|mourns} the loss of the dead.", "{lower|lowers} {your|their} head and {mourn|mourns} the loss of %t.", AvatarAnimState.Cry),
        new("nod", "{nod|nods}.", "{nod|nods} at %t.", AvatarAnimState.Nod),
        new("nudge", "{look|looks} around for someone to nudge.", "{nudge|nudges} %t.", null),
        new("panic", "{panic|panics} and {scream|screams}.", "{panic|panics} at the sight of %t.", null),
        new("pat", "{pat|pats} {yourself|themselves} on the back.", "{pat|pats} %t on the back.", null),
        new("peer", "{peer|peers} around intently.", "{peer|peers} at %t, looking them up and down.", AvatarAnimState.LookAround),
        new("plead", "{plead|pleads} to everyone around.", "{plead|pleads} with %t desperately.", AvatarAnimState.Plead),
        new("point", "{point|points} straight ahead.", "{point|points} at %t.", AvatarAnimState.Point),
        new("poke", "{poke|pokes} {yourself|themselves}.", "{poke|pokes} %t.", null),
        new("ponder", "{ponder|ponders} the matters at hand.", "{ponder|ponders} %t. What is going on with them?", AvatarAnimState.Ponder),
        new("purr", "{purr|purrs}.", "{purr|purrs} at %t.", null),
        new("puzzle", "{look|looks} puzzled.", "{look|looks} at %t, completely puzzled.", AvatarAnimState.LookAround),
        new("raise", "{raise|raises} {your|their} hand.", "{look|looks} at %t and {raise|raises} {your|their} hand.", AvatarAnimState.RaiseHand),
        new("ready", "{let|lets} everyone know that {you are|they are} ready!", "{ask|asks} %t if they are ready.", AvatarAnimState.Cheer),
        new("roar", "{roar|roars} with rage!", "{roar|roars} at %t in a terrible rage!", AvatarAnimState.Cheer),
        new("rofl", "{roll|rolls} on the floor laughing.", "{roll|rolls} on the floor laughing at %t.", null),
        new("rude", "{make|makes} a rude gesture.", "{make|makes} a rude gesture at %t.", AvatarAnimState.Rude),
        new("salute", "{salute|salutes} the gods in pure admiration.", "{snap|snaps} to attention and {salute|salutes} %t crisply.", AvatarAnimState.Salute),
        new("shiver", "{shiver|shivers}. Brrrrrr.", "{shiver|shivers} at the thought of messing with %t.", AvatarAnimState.Shiver),
        new("shrug", "{shrug|shrugs} unknowingly.", "{shrug|shrugs} at %t.", AvatarAnimState.Ponder),
        new("sigh", "{sigh|sighs}, clearly disappointed.", "{sigh|sighs} at %t.", AvatarAnimState.Distress),
        new("smack", "{smack|smacks} {yourself|themselves} on the forehead.", "{smack|smacks} %t on the back of the head.", null),
        new("smile", "{beam|beams} a smile.", "{beam|beams} a smile at %t.", null),
        new("smirk", "{smirk|smirks} mischievously.", "{smirk|smirks} mischievously at %t.", null),
        new("snarl", "{bare|bares} {your|their} teeth in a terrible snarl.", "{snarl|snarls} meanly at %t.", AvatarAnimState.Glare),
        new("snicker", "{snicker|snickers} softly.", "{snicker|snickers} softly at %t.", AvatarAnimState.Chuckle),
        new("stare", "{stare|stares} at the ground.", "{stare|stares} dreamily at %t, completely lost in their eyes.", AvatarAnimState.Glare),
        new("tap", "{tap|taps} {your|their} foot impatiently.", "{tap|taps} {your|their} foot while looking at %t impatiently.", AvatarAnimState.TapFoot),
        new("tease", "{look|looks} about for someone to tease.", "{tease|teases} %t mercilessly.", null),
        new("thank", "{thank|thanks} everyone.", "{thank|thanks} %t heartily.", AvatarAnimState.Bow),
        new("thirsty", "{let|lets} everyone know that {you are|they are} thirsty.", "{let|lets} %t know that {you are|they are} thirsty.", null),
        new("veto", "{veto|vetoes} the idea.", "{veto|vetoes} %t's idea!", AvatarAnimState.Rude),
        new("wave", "{wave|waves}.", "{wave|waves} at %t.", AvatarAnimState.Wave),
        new("welcome", "{welcome|welcomes} everyone.", "{welcome|welcomes} %t warmly.", AvatarAnimState.Bow),
        new("whine", "{whine|whines} pitifully.", "{whine|whines} pitifully at %t.", null),
        new("whistle", "{whistle|whistles} appreciatively.", "{whistle|whistles} at %t appreciatively.", AvatarAnimState.Clap),
        new("yawn", "{open|opens} {your|their} mouth wide and {yawn|yawns}.", "{yawn|yawns} rudely in %t's face.", AvatarAnimState.Yawn),
    ];

    private static readonly Dictionary<string, Emote> ByName = All.ToDictionary(e => e.Name, StringComparer.OrdinalIgnoreCase);
    internal static IEnumerable<string> Names => ByName.Keys;

    internal static Emote? Find(string name) => ByName.GetValueOrDefault(name);

    /// <summary>The line without who does it: for the player's own eyes, or for everybody else.</summary>
    internal static string Line(Emote emote, string? target, bool own)
    {
        string text = target == null ? emote.Alone : emote.At;
        for (int open; (open = text.IndexOf('{')) >= 0;)
        {
            int middle = text.IndexOf('|', open), close = text.IndexOf('}', middle);
            text = text[..open] + (own ? text[(open + 1)..middle] : text[(middle + 1)..close]) + text[(close + 1)..];
        }
        return text.Replace("%t", target, StringComparison.Ordinal);
    }
}
