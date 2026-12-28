using CampCheck.Game.Content;
using CampCheck.Game.Items;

namespace CampCheck.Net;

/// <summary>Goods of one kind on the stall of a player. A stack of arrows and ten single swords are both one row.</summary>
/// <param name="Used">Charges already spent of each.</param>
/// <param name="Price">For one, in copper.</param>
internal readonly record struct StallRow(string Id, int Used, int Count, int Price)
{
    /// <summary>EverQuest's trader window has 80 places.</summary>
    internal const int Most = 80;
    /// <summary>A million platinum.</summary>
    internal const int HighestPrice = 1_000_000_000;
    internal const string Zone = "bazaar";

    /// <summary>Whether a stall can have it at all, whatever a game says.</summary>
    internal bool IsSound => Count is > 0 and <= 100_000 && Used >= 0 && Price is > 0 and <= HighestPrice && ItemDatabase.Get(Id) is { IsNoDrop: false };

    internal static bool IsPlace(string zone) => zone == Zone && Expansions.Has(Expansions.Luclin);

    internal void Write(BinaryWriter w)
    {
        w.Write(Id); w.Write(Used); w.Write(Count); w.Write(Price);
    }

    internal static StallRow Read(BinaryReader r) => new(r.ReadShort(200), r.ReadInt32(), r.ReadInt32(), r.ReadInt32());

    internal static void WriteAll(BinaryWriter w, IReadOnlyList<StallRow> rows)
    {
        w.Write((byte)rows.Count);
        foreach (var row in rows) row.Write(w);
    }

    internal static List<StallRow> ReadAll(BinaryReader r)
    {
        int count = r.ReadByte();
        if (count > Most) throw new InvalidDataException("That is too much for one stall.");
        return Enumerable.Range(0, count).Select(_ => Read(r)).ToList();
    }
}
