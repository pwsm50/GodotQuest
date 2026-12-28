using System.Text.Json;
using System.Text.Json.Serialization;
using CampCheck.Game.Items;

namespace CampCheck.Net;

/// <summary>A corpse that everyone in a zone sees.</summary>
internal sealed class SharedBody
{
    /// <summary>What is on it is only told once anybody may take it.</summary>
    public Remains What { get; set; } = new();
    /// <summary>A player's corpse, which shows its name.</summary>
    public bool Named { get; set; }
    /// <summary>The creature that it was, so that its fall is not shown twice.</summary>
    public string Source { get; set; } = "";
    /// <summary>Anybody may take what is on it. The server keeps it then, and no game does.</summary>
    public bool Free { get; set; }

    private const int MostText = 60_000, MostDrops = 100;
    private static readonly JsonSerializerOptions Format = new() { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingDefault };

    internal void Write(BinaryWriter w) => w.Write(JsonSerializer.Serialize(this, Format));

    internal static SharedBody Read(BinaryReader r)
    {
        SharedBody? body;
        try { body = JsonSerializer.Deserialize<SharedBody>(r.ReadShort(MostText), Format); }
        catch (JsonException ex) { throw new InvalidDataException("A corpse makes no sense: " + ex.Message); }
        if (body?.What is not { Id.Length: > 0 and <= 64, Name.Length: <= 64, Model.Length: <= 64, Copper: >= 0, Drops: { Count: <= MostDrops } drops } what || body.Source is not { Length: <= 200 }
            || what.Held is { } held && (held.Length > 2 || held.Any(h => h is not { Length: <= 64 }))
            || what.Worn?.Length > Player.WornGear.MostLetters
            || !float.IsFinite(what.X + what.Y + what.Z + what.Yaw + what.Height) || drops.Any(d => d is not { Id.Length: > 0, Count: > 0 })) throw new InvalidDataException("A corpse makes no sense.");
        return body;
    }
}
