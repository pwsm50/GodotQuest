using System.Text.RegularExpressions;

namespace CampCheck.Game.Social;

/// <summary>What may be done with a channel besides talking. Everything but Invite is for its owner.</summary>
internal enum RoomRule : byte { Invite, Password, Kick, Owner }

/// <summary>Chat channels that players name themselves. A character keeps its own as "name" or "name:password". docs/reference/social.md.</summary>
internal static partial class ChatRooms
{
    internal const int Most = 10;
    internal const string NameRule = "A channel has a name of 3 to 20 letters and digits, and at most 20 for a password.";

    internal static bool IsName(string text) => Shape().IsMatch(text);
    internal static bool IsPassword(string text) => text == "" || Secret().IsMatch(text);
    internal static string NameOf(string room) => room.Split(':')[0];
    internal static string PasswordOf(string room) => room.Split(':', 2).ElementAtOrDefault(1) ?? "";
    internal static string Pack(string name, string password) => password == "" ? name : name + ":" + password;

    // A name of digits alone would be taken for the number of a channel.
    [GeneratedRegex(@"^(?!\d+\z)[A-Za-z0-9]{3,20}\z")]
    private static partial Regex Shape();
    [GeneratedRegex(@"^[A-Za-z0-9]{1,20}\z")]
    private static partial Regex Secret();
}
