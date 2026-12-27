namespace CampCheck.Game.Content;

/// <summary>
/// What researched creatures say, by TAKP type id. The lines are copied from the emulator's quest scripts, which are
/// later than March 2000. docs/research/raid-mobs/sky.md says what a source from 2000 supports.
/// </summary>
internal static class CreatureTalk
{
    /// <summary>The Sirran who appears when Bazzt Zzzt dies. Every island has its own.</summary>
    internal const int SirranOfTheBees = 71036;
    private const int Gorgalosk = 71021;

    internal static readonly DialogNodeDef[] Lines =
    [
        new()
        {
            Id = "sky_gorgalosk", Speaker = Gorgalosk,
            NpcText = "Greetings, %n. This is my domain and I hope you have a peaceful stay. That is, unless the [lunatic sent you].",
            Options = { Ask("The lunatic sent me.", "sky_gorgalosk_sent"), Leave() },
        },
        new()
        {
            Id = "sky_gorgalosk_sent", Speaker = Gorgalosk, Hears = ["lunatic sent me"],
            NpcText = "Oh, I see. I suppose you [want these cursed markers] that lunatic made me hold?",
            Options = { Ask("I want these cursed markers.", "sky_gorgalosk_markers"), Leave() },
        },
        new()
        {
            Id = "sky_gorgalosk_markers", Speaker = Gorgalosk, Hears = ["cursed markers"],
            NpcText = "I am afraid that I can not just give them away. The lunatic had them cursed. They make me do [strange things]",
            Options = { Ask("What strange things?", "sky_gorgalosk_strange"), Leave() },
        },
        new() { Id = "sky_gorgalosk_strange", Speaker = Gorgalosk, Hears = ["strange things"], NpcText = "Like ATTACK you!", Then = DialogAction.Fight },

        // The riddle has no choices to click: the player has to say the words. He ignores a plain hail.
        new()
        {
            Id = "sky_sirran_greeting", Speaker = SirranOfTheBees, Hears = ["citanul eht narris, liah", "citanul eht narris liah"],
            NpcText = "Lortap llaw taerg eht fo lahsram, Narris lahsram ma I. Flesym ecudortni ot em wolla. Sgniteerg",
            Options = { Leave() },
        },
        new()
        {
            // "I am one with the wall" backward. The middle one is the emulator's order, the last a player's of October 2000.
            Id = "sky_sirran_wall", Speaker = SirranOfTheBees, Hears = ["llaw eht htiw eno ma I", "llaw eht htiw eno I ma"],
            NpcText = "Kcul doog! Ouy rof ydaer si erips eht fo retsis eht won, sdik boj doog.",
            Options = { Leave() }, Then = DialogAction.Call,
        },
    ];

    /// <summary>The answer to a hail, or null for a creature that has none.</summary>
    internal static string? Greeting(int type) => type == Gorgalosk ? "sky_gorgalosk" : null;

    private static DialogOptionDef Ask(string text, string next) => new() { Text = text, NextNodeId = next };
    private static DialogOptionDef Leave() => new() { Text = "Farewell.", Action = DialogAction.End };
}
