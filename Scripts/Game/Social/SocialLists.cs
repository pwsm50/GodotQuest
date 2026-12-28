namespace CampCheck.Game.Social;

/// <summary>Whom a character counts as friends and whom they do not want to hear. Saved with the character.</summary>
internal sealed class SocialLists
{
    internal const int Most = 100, LongestName = 64;

    internal List<string> Friends { get; } = [];
    internal List<string> Ignored { get; } = [];
    internal event Action? Changed;

    internal static bool Has(List<string> list, string name) => list.Contains(name, StringComparer.OrdinalIgnoreCase);
    internal bool Ignores(string name) => name != "" && Has(Ignored, name);

    /// <summary>Puts a name on a list, or takes it off if it is there. Returns whether it is on it now, or null when the list is full or it is no name.</summary>
    internal bool? Toggle(List<string> list, string name)
    {
        name = Clean(name);
        if (list.RemoveAll(n => n.Equals(name, StringComparison.OrdinalIgnoreCase)) == 0)
        {
            if (list.Count >= Most || name.Length is 0 or > LongestName || name.Contains(' ')) return null;
            list.Add(name);
            // Nobody is both.
            (list == Friends ? Ignored : Friends).RemoveAll(n => n.Equals(name, StringComparison.OrdinalIgnoreCase));
            Changed?.Invoke();
            return true;
        }
        Changed?.Invoke();
        return false;
    }

    /// <summary>As names are written: a capital first.</summary>
    private static string Clean(string name) => name.Trim() is { Length: > 0 } n ? char.ToUpperInvariant(n[0]) + n[1..] : "";

    internal void Restore(IEnumerable<string>? friends, IEnumerable<string>? ignored)
    {
        foreach (var (list, saved) in new[] { (Friends, friends), (Ignored, ignored) })
        {
            list.Clear();
            list.AddRange((saved ?? []).Where(n => !string.IsNullOrWhiteSpace(n)).Distinct(StringComparer.OrdinalIgnoreCase).Take(Most));
        }
        Changed?.Invoke();
    }
}
