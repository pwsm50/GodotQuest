namespace CampCheck.Game.Content;

/// <summary>
/// What researched creatures say, by TAKP type id. The lines are copied from the emulator's quest scripts, which are
/// later than March 2000. docs/research/raid-mobs/sky.md says what a source from 2000 supports.
/// </summary>
internal static class CreatureTalk
{
    /// <summary>Every island has its own Sirran, who appears when its boss dies and trades for the key to the next.</summary>
    internal const int SirranOfTheFairies = 71058, SirranOfTheAzaracks = 71023, SirranOfTheGorgalosk = 71025, SirranOfTheKeeper = 71026,
        SirranOfTheSpirocs = 71029, SirranOfTheBees = 71036, SirranOfTheSister = 71078;
    private const int KeyMaster = 71056, Princess = 71032;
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

        new()
        {
            Id = "sky_princess", Speaker = Princess,
            NpcText = "Greetings, travelers, welcome to the Plane of Sky! We are thunder spirits - this first island is our home. You are welcome to stay here as long as you like. If you wish to go to other islands you may purchase keys from the Key Master.",
            Options = { Leave() },
        },
        new()
        {
            Id = "sky_key_master", Speaker = KeyMaster,
            NpcText = "Hello there, brave traveller. I sell keys that take you to other islands in this here Plane of Sky. My prices are the best around. Heh, heh.",
            Options = { Shop(), Ask("What about the keys?", "sky_key_master_keys"), Leave() },
        },
        new()
        {
            Id = "sky_key_master_keys", Speaker = KeyMaster, Hears = ["what about the key", "what key", "what are the key"],
            NpcText = "The keys? Heh, heh... Well, let's just say between you and me, them there faeries ain't much of the fightin' type. At least they ain't as strong as lotsa other stuff that's up on these here islands that we be standin' on now.",
            Options = { Shop(), Leave() },
        },

        new()
        {
            Id = "sky_sirran_1", Speaker = SirranOfTheFairies,
            NpcText = "Ehem! What? Oh, hello there! Sirran be my name. Yes? So, come to the Plane of Sky, have you? Killed all my fairies! Hah! So! Do you wish to know how to traverse this plane? Or should I just go away? I know much about this plane. You would do well to listen!",
            Options =
            {
                Give("Miniature Sword", 20920, SkyPlatforms.KeyOfSwords, "sky_sirran_1_key"), Give("Lost Rabbit's Foot", 20921, SkyPlatforms.KeyOfTheMisplaced, "sky_sirran_1_key"),
                Ask("How do I traverse this plane?", "sky_sirran_1_plane"), Ask("What do you know?", "sky_sirran_1_know"), Leave(),
            },
        },
        new()
        {
            Id = "sky_sirran_1_plane", Speaker = SirranOfTheFairies, Hears = ["plane"],
            NpcText = "Ahah! Wise you are and tell you I will. Hrm? Don't have wings, do you? Fairies have swords! Fairies stole my lucky feet! Hand me them, one by one, and be in for a treat! Haha!",
            Options =
            {
                Give("Miniature Sword", 20920, SkyPlatforms.KeyOfSwords, "sky_sirran_1_key"), Give("Lost Rabbit's Foot", 20921, SkyPlatforms.KeyOfTheMisplaced, "sky_sirran_1_key"), Leave(),
            },
        },
        new()
        {
            Id = "sky_sirran_1_know", Speaker = SirranOfTheFairies, Hears = ["what do you know"],
            NpcText = "I can tell you how to get from island to island, so, nyah!  I can also tell you about the Veil. Hold on to everything you find up here.  It may come in handy.",
            Options = { Ask("How do I traverse this plane?", "sky_sirran_1_plane"), Ask("What is the Veil?", "sky_sirran_1_veil"), Leave() },
        },
        new()
        {
            Id = "sky_sirran_1_veil", Speaker = SirranOfTheFairies, Hears = ["veil"],
            NpcText = "The veil is dissolving!  Centuries ago, when Veeshan brought me to this place, she sealed the plane with the Veil.  By you being here, it is evidence that the Veil is lifting.",
            Options = { Ask("How do I traverse this plane?", "sky_sirran_1_plane"), Leave() },
        },
        // Typed only: a click should not start a fight with him by accident.
        new()
        {
            Id = "sky_sirran_1_away", Speaker = SirranOfTheFairies, Hears = ["go away"], Then = DialogAction.Fight,
            NpcText = "Oh, so you want me gone, eh? So be it.  Your wish is my command.  Wait?  I'm not listening to you!  Go away!",
        },
        new()
        {
            Id = "sky_sirran_1_key", Speaker = SirranOfTheFairies,
            NpcText = "These are the keys! Use them well! Hold them in your hand and touch them to the runed platforms! Guide you thy will! Hah! The last to go, must tell me so, or be in for a [hassle]! If there's a hassle, I will go!",
            Options =
            {
                Give("Miniature Sword", 20920, SkyPlatforms.KeyOfSwords, "sky_sirran_1_key"), Give("Lost Rabbit's Foot", 20921, SkyPlatforms.KeyOfTheMisplaced, "sky_sirran_1_key"), Leave(),
            },
        },
        .. Sirran(SirranOfTheAzaracks, "Broken Mirror", 20922, SkyPlatforms.KeyOfMisfortune,
            "Ah! Come far you have! You are all crazy! I like it! Swords spin no more! Spin, spin. Unlucky they were! I thought them [vain]!",
            "You move fast, you crazy kids! Keep going! Prod you I will! Stuck here I have been! Oh! Let me know when you are [done] or this will be no fun! Haha!"),
        .. Sirran(SirranOfTheGorgalosk, "Animal Figurine", 20923, SkyPlatforms.KeyOfBeasts,
            "What! Die already! Come so far. Can't you see I am cold! Give me a cloak or something! Bah! You don't look the type to give anything! Be off with you, then!",
            "Always want something for nothing? Oh yes, you gave me something! Here you go! Take this! Used one you have. [Teleport] away you will! Let me know, or no kill! Haha!"),
        .. Sirran(SirranOfTheKeeper, "Bird Whistle", 20924, SkyPlatforms.AvianKey,
            "What is this? Bah! Take that! And this! What was I thinking? I was thinking you had best let me know when you use those teleporters. Just say, [Icky Bicky Barket]. Aye, that is what I was thinking.",
            "What is this? Bah! Take that! And this! What was I thinking? I was thinking you had best let me know when you use those teleporters. Just say, [Icky Bicky Barket]. Aye, that is what I was thinking."),
        .. Sirran(SirranOfTheSpirocs, "Noise Maker", 20925, SkyPlatforms.KeyOfTheSwarm,
            "Children, run to the wall and give the deputies some milk. Oh, I almost forgot. Give me your trinkets, or give me death!",
            "Phew! These are heavy. Well, not really. I'm sure I don't have to remind you to remind me when you are [leaving]."),
        // He says nothing to a hail, but he can still be handed the scale.
        .. Sirran(SirranOfTheBees, "Dull Dragon Scale", 20926, SkyPlatforms.KeyOfScale, "",
            "Dnib a ni era uoy ro esarhp eht yas dna yrruh!! Sruoy era syek eht dna romra em evig. Erom on gnits seixib eht ahahahahah!"),
        .. Sirran(SirranOfTheSister, "Replica of the Wyrm Queen", 20927, SkyPlatforms.VeeshansKey,
            "Nyah! The tears are welling up in my eyes! I am so proud. I think of you as if I were your father! Sniff. Sniff. Give me Veeshan, and I give you death.",
            "Not too much farther. I spit on thee knave! Ehem. Take these. Go on! Make your fortunes. No one cares about Narris. I mean Sirran. Hah! See if I care what you think! Oh, when did you say you were [leaving]?"),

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
    internal static string? Greeting(int type) => type switch
    {
        Gorgalosk => "sky_gorgalosk",
        KeyMaster => "sky_key_master",
        Princess => "sky_princess",
        SirranOfTheFairies => "sky_sirran_1",
        SirranOfTheAzaracks or SirranOfTheGorgalosk or SirranOfTheKeeper or SirranOfTheSpirocs or SirranOfTheBees or SirranOfTheSister => $"sky_sirran_{type}",
        _ => null,
    };

    /// <summary>A Sirran with one key to trade: his answer to a hail, and his words when he hands over the key.</summary>
    private static DialogNodeDef[] Sirran(int type, string wants, int takes, int gives, string hail, string thanks) =>
    [
        new() { Id = $"sky_sirran_{type}", Speaker = type, NpcText = hail, Options = { Give(wants, takes, gives, $"sky_sirran_{type}_key"), Leave() } },
        new() { Id = $"sky_sirran_{type}_key", Speaker = type, NpcText = thanks, Options = { Leave() } },
    ];

    private static DialogOptionDef Give(string item, int takes, int gives, string next)
        => new() { Text = $"Give him the {item}.", Action = DialogAction.Trade, Takes = takes, Gives = gives, NextNodeId = next };
    private static DialogOptionDef Shop() => new() { Text = "Show me your wares.", Action = DialogAction.OpenVendor };

    private static DialogOptionDef Ask(string text, string next) => new() { Text = text, NextNodeId = next };
    private static DialogOptionDef Leave() => new() { Text = "Farewell.", Action = DialogAction.End };
}
