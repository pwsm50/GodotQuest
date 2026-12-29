namespace CampCheck.Game.Content;

/// <summary>Everyone who keeps a bank, by the number of the creature. docs/reference/bank.md tells where the list comes from.</summary>
internal static class Bankers
{
    private static readonly HashSet<int> Types =
    [
        1107, 1108, // Qeynos
        6059, // High Keep
        8092, 8093, // North Freeport
        11144, // Runnyeye
        19069, // Rivervale
        23062, 23063, 23064, // Erudin
        26004, // Sunset Home
        29066, // Halas
        41039, // Neriak
        45054, // Qeynos Aqueducts
        49065, // Oggok
        52057, // Grobb
        54066, // Greater Faydark
        55220, // Ak'Anon
        61061, 61062, // Felwithe
        67085, // Kaladim
        75099, 75100, // Paineel
        84127, 84128, // Firiona Vie
        93127, 93128, // The Overthere
        106056, 106057, // Cabilis
        113116, 113171, // Kael Drakkel
        114435, // Skyshrine
        115136, 115137, // Thurgadin
        121036, // Crystal Caverns
        150144, 150145, 150237, // Shadow Haven
        151244, 151245, 151246, 151247, 151248, 151249, 151250, // The Bazaar
        155196, 155197, // Shar Vahl
        159333, 159334, // Sanctus Seru
        160177, 160178, // Katta Castellum
        165155, // Shadeweaver's Thicket
        167205, // Grimling Forest
        181072, 181099, // Jaggedpine Forest
        202145, 202146, // The Plane of Knowledge
    ];

    internal static bool Has(int type) => Types.Contains(type);
    internal static IEnumerable<int> All => Types;
}
