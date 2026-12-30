using System.Text.RegularExpressions;

namespace CampCheck.Panel;

/// <summary>A release's number, such as beta-v1.0.0. The full release starts over at v1.0.0, which is newer than every beta.</summary>
internal sealed partial record ReleaseNumber(bool Beta, int Major, int Minor, int Fix)
{
    internal static readonly ReleaseNumber First = new(true, 1, 0, 0);

    [GeneratedRegex(@"^(beta-)?v(0|[1-9]\d{0,3})\.(0|[1-9]\d{0,3})\.(0|[1-9]\d{0,3})$")] private static partial Regex Form();

    internal static ReleaseNumber? Read(string? text) => Form().Match(text ?? "") is { Success: true } m
        ? new(m.Groups[1].Success, int.Parse(m.Groups[2].Value), int.Parse(m.Groups[3].Value), int.Parse(m.Groups[4].Value)) : null;

    internal bool After(ReleaseNumber? other) => other == null || (!Beta, Major, Minor, Fix).CompareTo((!other.Beta, other.Major, other.Minor, other.Fix)) > 0;

    /// <summary>What may come next: small repairs, something new, and for a beta the full release.</summary>
    internal static string[] Next(ReleaseNumber? last) => last == null ? [First.ToString()]
        : [$"{last with { Fix = last.Fix + 1 }}", $"{last with { Minor = last.Minor + 1, Fix = 0 }}", .. last.Beta ? new[] { "v1.0.0" } : []];

    public override string ToString() => $"{(Beta ? "beta-" : "")}v{Major}.{Minor}.{Fix}";
}
