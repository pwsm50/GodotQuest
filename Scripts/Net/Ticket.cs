using System.Security.Cryptography;
using System.Text;

namespace CampCheck.Net;

/// <summary>
/// What the login server gives to a player who has logged in, for a single game server and two minutes. The game server only needs the public
/// key to know that it is real, so it never sees a password and does not have to reach the login server. docs/reference/login-server.md.
/// </summary>
internal static class Ticket
{
    internal const int MostLetters = 700;
    private const string Kind = "EQT1";
    private const int LivesSeconds = 120, ClocksDiffer = 60;

    /// <param name="audience">The <see cref="Fingerprint"/> of the server it is for. Any other one refuses it, so nobody who hosts a server can use the tickets that players bring there.</param>
    internal static string Write(ECDsa key, string name, string id, string audience)
    {
        byte[] text = Encoding.UTF8.GetBytes(string.Join('|', Kind, name, id, audience, DateTimeOffset.UtcNow.ToUnixTimeSeconds() + LivesSeconds, Convert.ToHexString(RandomNumberGenerator.GetBytes(16))));
        return Convert.ToBase64String(text) + "." + Convert.ToBase64String(key.SignData(text, HashAlgorithmName.SHA256));
    }

    /// <summary>Whose ticket it is, or why it does not count.</summary>
    /// <param name="used">Those that have been taken, until when they would have been good. Each counts once.</param>
    internal static (string Name, string Id, string? Problem) Read(string ticket, string publicKey, string audience, Dictionary<string, long> used)
    {
        const string bad = "Your login could not be confirmed. Log in again.";
        try
        {
            string[] halves = ticket.Split('.');
            if (halves.Length != 2) return ("", "", bad);
            byte[] text = Convert.FromBase64String(halves[0]);
            using var key = ECDsa.Create();
            key.ImportSubjectPublicKeyInfo(Convert.FromBase64String(publicKey), out _);
            if (!key.VerifyData(text, Convert.FromBase64String(halves[1]), HashAlgorithmName.SHA256)) return ("", "", bad);
            string[] parts = Encoding.UTF8.GetString(text).Split('|');
            if (parts.Length != 6 || parts[0] != Kind || parts[3] != audience) return ("", "", bad);
            long until = long.Parse(parts[4]) + ClocksDiffer, now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            if (now > until) return ("", "", "Your login has run out. Try again.");
            foreach (string old in used.Where(u => u.Value < now).Select(u => u.Key).ToList()) used.Remove(old);
            return used.TryAdd(parts[5], until) ? (parts[1], parts[2], null) : ("", "", bad);
        }
        catch (Exception ex) when (ex is FormatException or CryptographicException or OverflowException) { return ("", "", bad); }
    }

    /// <summary>Tells one server from all others: the SHA-256 of its certificate, as "openssl x509 -fingerprint -sha256" shows it, without the colons.</summary>
    internal static string Fingerprint(string certificate)
    {
        try { return Convert.ToHexString(SHA256.HashData(PemEncoding.TryFind(certificate, out var at) ? Convert.FromBase64String(certificate[at.Base64Data]) : Encoding.UTF8.GetBytes(certificate))); }
        catch (FormatException) { return ""; }
    }

    internal static bool IsFingerprint(string text) => text.Length == 64 && text.All(char.IsAsciiHexDigitUpper);

    /// <summary>Which login a game server believes, in a few letters. A game shows a ticket only where it can count.</summary>
    internal static string MarkOf(string publicKey) => publicKey == "" ? "" : Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(publicKey)))[..16];

    internal static bool IsKey(string publicKey)
    {
        try
        {
            using var key = ECDsa.Create();
            key.ImportSubjectPublicKeyInfo(Convert.FromBase64String(publicKey), out _);
            return true;
        }
        catch (Exception ex) when (ex is FormatException or CryptographicException) { return false; }
    }
}
