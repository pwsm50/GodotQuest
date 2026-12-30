using CampCheck.Game;
using CampCheck.Game.Items;
using Godot;

namespace CampCheck.Net;

// The one breastplate of this server, see Relic. A game only asks for it. Here it is decided who has it, written down before anything is given,
// and told to everybody, whose games then take away what still lies on corpses. docs/reference/sleepers-tomb.md.
internal sealed partial class GameServer
{
    private Relic.Book _relic = new();
    internal Relic.Book RelicForTest => _relic;

    /// <summary>Reads who has it, and makes up for a server that stopped in between or whose folder comes from a backup.</summary>
    private void OpenRelic()
    {
        _relic = Relic.Open(_store.Folder, (UserFolder.File("once"), _store.Settings.World), out bool lost);
        if (!_relic.Taken || !lost && _relic.Given) return;
        if (_store.HasRelic()) { _relic.NoteGiven(); return; }
        // Only the second note knows of it, and here that character has never been.
        if (!_store.Knows(_relic.Winner)) { (_relic.TakenMs, _relic.Winner, _relic.Called, _relic.Given) = (0, "", "", false); _relic.Keep(); return; }
        _store.Owe(_relic.Winner, RelicDeed());
        _relic.NoteGiven();
        Log($"The one {RelicName} goes to {_relic.Called} once more, because nobody here has it.");
    }

    private static string RelicName => Relic.Id is { } id ? ItemDatabase.Get(id)?.Name ?? id : "relic";
    private static byte[] RelicDeed() => Wire.Pack(Msg.Deed, w => { w.Write((byte)Deed.Give); w.Write(Relic.Number); w.Write(1); w.Write(0); });

    /// <summary>One lies on a corpse that this player may loot. False when there is none to be had any more.</summary>
    private bool OfferRelic(ushort id) => Relic.Id != null && GuestOf(id) is { Character: not "" } guest && _relic.Offer(guest.Character);
    private bool IsOfferedRelic(ushort id) => !_relic.Taken && GuestOf(id) is { } guest && _relic.Offered.Contains(guest.Character);

    /// <summary>A player takes it off a corpse.</summary>
    private void ClaimRelic(Guest guest)
    {
        if (guest.Look == null || IsApart(guest)) return;
        if (!_relic.Taken && _relic.Offered.Contains(guest.Character) && _relic.Take(guest.Character, guest.Look.Name))
        {
            Owe(guest, RelicDeed());
            RelicTaken(guest.Look.Name);
        }
        else TellRelic(guest);
    }

    /// <summary>It is on its way to somebody. Everybody hears of it, and no other is left anywhere.</summary>
    private void RelicTaken(string name)
    {
        _relic.NoteGiven();
        foreach (var zone in _zones.Values) zone.StripRelic();
        Log($"{name} has the one {RelicName} of this server.");
        var all = _guests.Values.Where(g => g.Playing).ToList();
        foreach (var other in all) TellRelic(other);
        Tell(all, $"{name} has taken the {RelicName}. There will never be another in this world.");
    }

    /// <summary>Only the breastplate makes anybody prismatic, so whoever says that they are must have it by their last save.</summary>
    private bool MayShine(Guest guest, string character, PlayerLook look) => (guest.Shines = look.Prismatic) && _store.RelicIsWith(character);

    /// <summary>A save tells that they have it now, or no longer.</summary>
    private void Reshine(Guest guest)
    {
        if (guest.Look is not { } look || !guest.Shines && !look.Prismatic) return;
        bool now = guest.Shines && _store.RelicIsWith(guest.Character);
        if (now == look.Prismatic) return;
        guest.Look = look with { Prismatic = now };
        foreach (var other in Near(guest)) Show(other, guest);
    }

    private void TellRelic(Guest guest) => Send(guest, Msg.Relic, w => { w.Write(_relic.TakenMs); w.Write(_relic.Called); });

    /// <summary>An older state of a character is about to come back. If it still has what they have given away since, that stays with the others.</summary>
    private string BeforeRestore(string character, string text)
    {
        if (!_relic.Taken || !Relic.IsIn(text) || _store.RelicIsWith(character)) return text;
        return Relic.Without(text);
    }

    /// <summary>The older state is from before they took it, and nobody else has it.</summary>
    private void AfterRestore(string character, bool had)
    {
        if (had && _relic.Taken && !_store.HasRelic() && !_zones.Values.Any(z => z.HasRelic)) _store.Owe(character, RelicDeed());
    }
}

internal sealed partial class ServerStore
{
    internal bool Knows(string character) => _characters.ContainsKey(character);

    /// <summary>Whether that character has it, by the last save.</summary>
    internal bool RelicIsWith(string character) => Holds(Path.Combine(CharacterFolder, character + ".json")) || IsOwedRelic(Path.Combine(LedgerFolder, character + ".json"));

    /// <summary>Whether anybody here has it, it lies on the ground, a merchant has it or it is on its way to somebody.</summary>
    internal bool HasRelic()
    {
        static IEnumerable<string> All(string folder) => Directory.Exists(folder) ? Directory.EnumerateFiles(folder, "*.json", SearchOption.AllDirectories) : [];
        return All(CharacterFolder).Any(Holds) || All(Path.Combine(Folder, "zones")).Any(Holds) || All(LedgerFolder).Any(IsOwedRelic);
    }

    private static bool Holds(string path)
    {
        try { return File.Exists(path) && Relic.IsIn(File.ReadAllText(path)); }
        // Rather none than two.
        catch (IOException ex) { GD.PushError($"{path} cannot be read: {ex.Message}"); return true; }
    }

    private static bool IsOwedRelic(string path)
    {
        if (!File.Exists(path)) return false;
        try { return System.Text.Json.JsonSerializer.Deserialize<Ledger>(File.ReadAllText(path))?.Dues.Any(d => Brings(d.Data)) == true; }
        catch (Exception ex) when (ex is IOException or System.Text.Json.JsonException) { GD.PushError($"{path} cannot be read: {ex.Message}"); return true; }
        // A thing goes by its number or by its name.
        static bool Brings(byte[] data) => data.AsSpan().IndexOf(BitConverter.GetBytes(Relic.Number)) >= 0 || Relic.Id is { } id && data.AsSpan().IndexOf(System.Text.Encoding.UTF8.GetBytes(id)) >= 0;
    }
}
