using System.Text.RegularExpressions;

namespace CampCheck.Game.Social;

/// <summary>What players say about themselves. Others see it on their name and in /who.</summary>
[Flags]
public enum PlayerMarks : byte { None = 0, Away = 1, Seeking = 2, Anonymous = 4, Roleplaying = 8, /* Nobody may look at their equipment. */ Unseen = 16 }

/// <summary>The last name, marks and hours of a character. Saved with them. docs/reference/social.md.</summary>
public sealed partial record Persona
{
    internal const int SurnameLevel = 20, SurnameLetters = 20;
    internal const string UsualAwayText = "Sorry, I am A.F.K. (Away From Keyboard) right now.";
    /// <summary>What an answer by itself begins with, so that nobody answers it by itself again.</summary>
    internal const string AwayPrefix = "AFK Message: ";
    private const PlayerMarks Passing = PlayerMarks.Away | PlayerMarks.Seeking;

    public string Surname { get; set; } = "";
    public PlayerMarks Marks { get; set; }
    public string AwayText { get; set; } = "";
    /// <summary>The chat channels they are in, by number. See <see cref="ChatRooms"/>.</summary>
    public string[] Rooms { get; set; } = [];
    /// <summary>Seconds in the world: altogether, and since the character was last chosen.</summary>
    public double Played { get; set; }
    public double Session { get; set; }
    /// <summary>When the counting began, in seconds since 1970.</summary>
    public long Since { get; set; } = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

    internal bool Has(PlayerMarks mark) => (Marks & mark) != 0;

    /// <summary>Whoever comes into the world anew is neither away nor looking for a group.</summary>
    internal void Arrive() => (Marks, Session) = (Marks & ~Passing, 0);

    internal static bool IsSurname(string text) => SurnameShape().IsMatch(text);

    [GeneratedRegex(@"^[A-Z][A-Za-z]{2,19}\z")]
    private static partial Regex SurnameShape();

    /// <summary>Such as "3 days, 4 hours and 5 minutes".</summary>
    internal static string Span(double seconds)
    {
        long minutes = Math.Max(0, (long)(seconds / 60));
        string[] parts = new[] { (minutes / 1440, "day"), (minutes / 60 % 24, "hour"), (minutes % 60, "minute") }
            .Where(p => p.Item1 > 0).Select(p => $"{p.Item1} {p.Item2}{(p.Item1 == 1 ? "" : "s")}").ToArray();
        return parts.Length switch { 0 => "less than a minute", 1 => parts[0], _ => string.Join(", ", parts[..^1]) + " and " + parts[^1] };
    }
}
