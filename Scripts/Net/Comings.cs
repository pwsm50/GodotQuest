namespace CampCheck.Net;

/// <summary>What the server tells everybody about who comes and goes. Each game shows only what concerns its player.</summary>
internal static class Comings
{
    private const string Come = " has come online.", Gone = " has gone offline.", Cut = " has lost the connection.", Back = " is back.";

    internal static string Comes(string name) => name + Come;
    internal static string Goes(string name) => name + Gone;
    internal static string Breaks(string name) => name + Cut;
    internal static string Returns(string name) => name + Back;

    /// <summary>Who it is about, or null for any other text.</summary>
    /// <returns>Stays: they still have their place in the group.</returns>
    internal static (string Name, bool Stays)? Read(string text)
    {
        foreach (var (end, stays) in new[] { (Come, false), (Gone, false), (Cut, true), (Back, true) })
            if (text.EndsWith(end, StringComparison.Ordinal) && text[..^end.Length] is { Length: > 0 } name && name.All(char.IsLetter)) return (name, stays);
        return null;
    }
}
