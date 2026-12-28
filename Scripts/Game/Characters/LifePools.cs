namespace CampCheck.Game.Characters;

/// <summary>EverQuest's health and mana from level and attributes, before equipment and spells. Sources: docs/reference/balance.md.</summary>
internal static class LifePools
{
    /// <summary>What a class gets from each level, before stamina.</summary>
    private static int HealthPerLevel(ClassId cls, int level) => cls switch
    {
        ClassId.Warrior => level switch { < 20 => 22, < 30 => 23, < 40 => 25, < 53 => 27, < 57 => 28, < 60 => 29, _ => 30 },
        ClassId.Paladin or ClassId.ShadowKnight => level switch { < 35 => 21, < 45 => 22, < 51 => 23, < 56 => 24, < 60 => 25, _ => 26 },
        ClassId.Ranger => level < 58 ? 20 : 21,
        ClassId.Monk or ClassId.Rogue or ClassId.Bard or ClassId.Beastlord => level switch { < 51 => 18, < 58 => 19, _ => 20 },
        ClassId.Cleric or ClassId.Druid or ClassId.Shaman => 15,
        _ => 12,
    };

    /// <summary>Stamina above 255 counts by half.</summary>
    internal static int Health(ClassId cls, int level, int stamina)
    {
        int body = level * HealthPerLevel(cls, level);
        if (stamina > 255) stamina = 255 + (stamina - 255) / 2;
        return 5 + body + body * Math.Max(0, stamina) / 300;
    }

    /// <summary>For the wisdom or intelligence that the class casts with. Above 200 it counts by half. Hybrids have none before level 9.</summary>
    internal static int Mana(int level, int attribute, bool hybrid)
        => hybrid && level < 9 ? 0 : 80 * level * Math.Clamp(attribute, 0, 200) / 425 + 40 * level * Math.Max(0, attribute - 200) / 425;
}
