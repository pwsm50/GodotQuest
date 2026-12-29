using System.Text.RegularExpressions;
using CampCheck.Game.Characters;
using CampCheck.Game.Items;
using Godot;

namespace CampCheck.UI;

/// <summary>
/// Coin pictures in texts. The coins are the four characters of a small colored font that every font of the game falls back to,
/// so they work in labels, buttons, input fields, tooltips and chat. Only what goes on the screen has them:
/// saves, messages to the server and log files keep the plain "5g  2p". docs/reference/loot-and-inventory.md
/// </summary>
internal static partial class Coins
{
    private const string Letters = "csgp";
    private const int First = 0xF0C01; // tools/build-coins.py
    internal static readonly string Copper = Sign(0), Silver = Sign(1), Gold = Sign(2), Platinum = Sign(3);
    private static readonly Lazy<FontFile> Face = new(() =>
    {
        using var stream = typeof(Coins).Assembly.GetManifestResourceStream("coins.ttf")!;
        var bytes = new byte[stream.Length];
        stream.ReadExactly(bytes);
        return new FontFile { Data = bytes };
    });

    /// <summary>Lets a font draw the coins.</summary>
    internal static T Teach<T>(T font) where T : Font
    {
        if (!font.Fallbacks.Contains(Face.Value)) font.Fallbacks = [Face.Value, .. font.Fallbacks];
        return font;
    }

    /// <summary>An amount with its coins.</summary>
    internal static string Of(int copper, bool wallet = false) => In(Currency.Format(copper, wallet));

    /// <summary>The coin for "p", "g", "s" or "c".</summary>
    internal static string For(string unit) => Sign(Letters.IndexOf(unit[0]));

    /// <summary>A text with a coin before every amount of money in it.</summary>
    internal static string In(string text) => Amount().Replace(text, m => For(m.Groups["unit"].Value) + m.Value);

    /// <summary>What the coins that somebody carries weigh, in all and each kind.</summary>
    internal static Card[] Weights(int copper)
    {
        var card = new Card("", 0, "Coins", "Ten coins weigh a pound.", corner: CharacterSheetUI.Pounds(Load.OfCoins(copper)) + " pounds");
        if (copper > 0) card.Line();
        foreach (var (coin, name, worth, count) in new[] { (Platinum, "Platinum", 1000, copper / 1000), (Gold, "Gold", 100, copper / 100 % 10), (Silver, "Silver", 10, copper / 10 % 10), (Copper, "Copper", 1, copper % 10) })
            if (count > 0) card.Part($"{coin} {count:N0} {name}", CharacterSheetUI.Pounds(Load.OfCoins(count * worth)));
        return [card];
    }

    /// <summary>The text as it was before.</summary>
    internal static string Without(string text) => text.Replace(Copper, "").Replace(Silver, "").Replace(Gold, "").Replace(Platinum, "");

    private static string Sign(int unit) => char.ConvertFromUtf32(First + unit);

    // The \uDC01 to \uDC04 are the second halves of the coins: an amount that has one gets no other.
    // "5g", "1,200p", "75pp", "20 gold", "20 gold pieces" and "gold pieces", but no seconds such as "in 5s", "30s" or "2.5s",
    // and no things such as "2 gold rings".
    [GeneratedRegex("""
        (?<![\w.,\-−/\uDC01-\uDC04])(?:
          (?<!\b(?:in|every|after|lasts?)\ )\d(?<unit>s)(?!\w|\ timer)
        | \d[\d.,\u00A0\u202F]*(?:(?<unit>[cgp])p?|(?<unit>s)p)(?!\w)
        | \d[\d.,\u00A0\u202F]*\ (?<unit>[csgp])(?:opper|ilver|old|latinum)(?=\ (?:pieces?|coins?|and|or|for|to|from|per|each)\b|\s*(?:[.,;:!?)"']|$))
        | (?<unit>[csgp])(?:opper|ilver|old|latinum)(?=\ (?:pieces?|coins?)\b)
        )
        """, RegexOptions.IgnorePatternWhitespace | RegexOptions.ExplicitCapture)]
    private static partial Regex Amount();
}
