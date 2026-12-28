using System.Text.Json;
using CampCheck.Game;

namespace CampCheck.Net;

/// <summary>
/// What passes between a character and the server, so that everything arrives once, whoever pulls a cable, kills a game or stops the server.
/// docs/reference/duplication.md
/// </summary>
internal sealed class Ledger
{
    /// <param name="Number">Rises with each. The character's save says up to which one it has them.</param>
    /// <param name="Data">The message as it would go out by itself.</param>
    public sealed record Due(int Number, byte[] Data);

    /// <summary>What the character is to get and has not yet been saved with.</summary>
    public List<Due> Dues { get; set; } = [];
    public int Last { get; set; }
    /// <summary>The number of the last thing that the character has given away and the server has dealt with.</summary>
    public int Heard { get; set; }
}

/// <summary>How far the player's game has got with what the server owes it. Goes into the save together with everything it brought.</summary>
internal sealed class Till
{
    internal int Settled;
}

internal sealed partial class ServerStore
{
    private readonly Dictionary<string, Ledger> _ledgers = new();
    private string LedgerFolder => Path.Combine(Folder, "ledgers");

    internal Ledger LedgerOf(string character)
    {
        if (_ledgers.TryGetValue(character, out var ledger)) return ledger;
        foreach (string path in new[] { Path.Combine(LedgerFolder, character + ".json"), Path.Combine(LedgerFolder, character + ".json.bak") })
            try { if (File.Exists(path) && JsonSerializer.Deserialize<Ledger>(File.ReadAllText(path)) is { Dues: not null } read) return _ledgers[character] = read; }
            catch (Exception ex) when (ex is JsonException or IOException) { Godot.GD.PushError($"{path} is damaged: {ex.Message}"); }
        return _ledgers[character] = new Ledger();
    }

    /// <summary>On the disk before anybody hears of it.</summary>
    internal void PutLedger(string character)
    {
        try { WorldSave.Store(LedgerFolder, character, JsonSerializer.Serialize(LedgerOf(character))); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { Godot.GD.PushError("The server could not write down what it owes a player: " + ex.Message); }
    }

    /// <summary>Notes something for a character. Returns its number.</summary>
    internal int Owe(string character, byte[] data)
    {
        var ledger = LedgerOf(character);
        // A character from a backup can be ahead of its ledger.
        ledger.Last = Math.Max(ledger.Last, _characters.GetValueOrDefault(character)?.Settled ?? 0) + 1;
        ledger.Dues.Add(new(ledger.Last, data));
        PutLedger(character);
        return ledger.Last;
    }

    /// <summary>The character is on the disk with everything up to this number.</summary>
    private void Settle(string character, int settled)
    {
        if (LedgerOf(character).Dues.RemoveAll(d => d.Number <= settled) > 0) PutLedger(character);
    }

    private void DropLedger(string character)
    {
        _ledgers.Remove(character);
        if (Directory.Exists(LedgerFolder)) CharacterSave.Delete(LedgerFolder, character);
    }
}
