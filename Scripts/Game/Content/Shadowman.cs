namespace CampCheck.Game.Content;

/// <summary>
/// The shadowed men. EverQuest gives them the invisible man, a full body with a see-through skin, so only what they hold showed.
/// docs/reference/shadowmen.md
/// </summary>
internal static class Shadowman
{
    internal const string Model = "ivm";

    /// <summary>
    /// Whether this creature is drawn as a faint outline. The same model without a name is a trigger nobody should see, and the
    /// evil eyes of the Gorge of King Xorbb only have it because their own model is missing.
    /// </summary>
    internal static bool Is(NpcDef npc) => npc.ModelCode.Trim().Equals(Model, StringComparison.OrdinalIgnoreCase)
        && npc.Name.Any(char.IsLetter) && !npc.Name.Equals("an evil eye", StringComparison.OrdinalIgnoreCase);
}
