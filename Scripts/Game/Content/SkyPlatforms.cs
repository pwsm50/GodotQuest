namespace CampCheck.Game.Content;

/// <summary>
/// One runed platform. Places are EverQuest server X, Y and Z, and headings run to 512. Key is the EverQuest item
/// number that opens it, or 0 when it needs none.
/// </summary>
internal sealed record RunedPlatform(string From, string To, int Key, float X, float Y, float Z, float ToX, float ToY, float ToZ, float ToHeading);

/// <summary>
/// The way through the Plane of Sky. Places, keys and landing spots are the emulator's (TAKP doors 9 to 21).
/// docs/research/raid-mobs/sky.md#travel says what players of early 2000 confirm.
/// </summary>
internal static class SkyPlatforms
{
    internal const string Zone = "airplane";
    internal const int KeyOfSwords = 20911, KeyOfTheMisplaced = 20912, KeyOfMisfortune = 20913, KeyOfBeasts = 20914, AvianKey = 20915,
        KeyOfTheSwarm = 20916, KeyOfScale = 20917, VeeshansKey = 20918, EfreetisKey = 20919;

    /// <summary>They work nowhere else, so leaving the plane takes them away.</summary>
    internal static readonly int[] Keys = [KeyOfSwords, KeyOfTheMisplaced, KeyOfMisfortune, KeyOfBeasts, AvianKey, KeyOfTheSwarm, KeyOfScale, VeeshansKey, EfreetisKey];

    /// <summary>What Sirran takes for a key, from the miniature sword to the replica of the Wyrm Queen.</summary>
    internal static readonly int[] Tokens = [20920, 20921, 20922, 20923, 20924, 20925, 20926, 20927];

    internal static readonly RunedPlatform[] All =
    [
        new("the fairies' island", "Noble Dojorn's island", KeyOfSwords, 840.8f, 1418.6f, -686.9f, 1108, 516, -8, 231),
        new("the fairies' island", "the azaracks' island", KeyOfTheMisplaced, 371.1f, 1359.7f, -685.7f, -434, -103, -359, 231),
        new("the fairies' island", "the quest room", EfreetisKey, 532.8f, 1614.1f, -686.7f, 574, 1463, -765, 250),
        new("Noble Dojorn's island", "the azaracks' island", KeyOfTheMisplaced, 1174, 456.1f, -6.5f, -434, -103, -359, 231),
        new("the azaracks' island", "Gorgalosk's island", KeyOfMisfortune, -578.4f, -463.5f, -362.9f, 320, 564, -55, 0),
        new("Gorgalosk's island", "the Keeper of Souls' island", KeyOfBeasts, 233.6f, 185.4f, -118.1f, -781, 1185, 130, 231),
        new("the Keeper of Souls' island", "the spirocs' island", AvianKey, -343.8f, 492.9f, 124.4f, 1089, -884, 412, 231),
        new("the spirocs' island", "the bees' island", KeyOfTheSwarm, 724.9f, -189.5f, 406.2f, 306, -750, 772, 231),
        new("the bees' island", "the Sister of the Spire's island", KeyOfScale, 410.8f, -1184.4f, 766.1f, -471, -984, 1013, 231),
        new("the Sister of the Spire's island", "the Eye of Veeshan's island", VeeshansKey, -1340.4f, -716.5f, 1006.7f, -1294, -262, 1221, 231),
        // The two ways back were zone lines to walk into. Their places come from later map labels, and the landing
        // spot is where players enter the plane.
        new("the quest room", "the fairies' island", 0, 646.1f, 1471, -770.8f, 614, 1415, -650, 0),
        new("the Eye of Veeshan's island", "the fairies' island", 0, -1727.3f, -348.6f, 1217, 614, 1415, -650, 0),
    ];
}
