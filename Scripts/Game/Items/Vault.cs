using System.Text.Json;

namespace CampCheck.Game.Items;

/// <summary>
/// What a character has in the bank, the same at every banker, and the places that all characters of one player in one
/// world share. Each character's save has a copy of the shared places, and the newest one counts. docs/reference/bank.md.
/// </summary>
public sealed class Vault
{
    internal const int OwnPlaces = 8, SharedPlaces = 2;

    public InventoryItem Own { get; set; } = new() { Slots = new InventoryItem?[OwnPlaces] };
    public int Copper { get; set; }
    public InventoryItem Shared { get; set; } = new() { Slots = new InventoryItem?[SharedPlaces] };
    /// <summary>Goes up with every change of the shared places.</summary>
    public long SharedStamp { get; set; }
    private string? _seen;

    internal bool HasShared => Shared.Slots.Any(s => s != null);
    internal bool IsEmpty => Copper == 0 && Own.Slots.All(s => s == null);

    /// <summary>Before saving: notes whether the shared places changed since the last time.</summary>
    internal Vault Stamped()
    {
        string now = JsonSerializer.Serialize(Shared.Slots);
        if (_seen != null && now != _seen) SharedStamp++;
        _seen = now;
        return this;
    }

    /// <summary>Takes over the shared places from whichever character had them last.</summary>
    internal void Share(IEnumerable<Vault?> others)
    {
        if (others.OfType<Vault>().MaxBy(v => v.SharedStamp) is { } newest && newest.SharedStamp > SharedStamp)
            (Shared, SharedStamp) = (newest.Shared, newest.SharedStamp);
        Settle();
    }

    /// <summary>
    /// Before a character is deleted: whichever of the player's others now has to keep the shared places, or null when none has to change.
    /// </summary>
    internal static CharacterSave? HandOver(CharacterSave gone, IEnumerable<CharacterSave> others)
    {
        var rest = others.Where(o => o.Id != gone.Id && o.World == gone.World).ToList();
        if (gone.Bank is not { } bank || rest.Count == 0 || rest.Max(o => o.Bank?.SharedStamp ?? 0) >= bank.SharedStamp) return null;
        var heir = rest.MaxBy(o => o.Bank?.SharedStamp ?? 0)!;
        (heir.Bank ??= new Vault()).Share([bank]);
        return heir;
    }

    /// <summary>Makes sure that every place is there.</summary>
    internal Vault Settle()
    {
        static InventoryItem Sized(InventoryItem? box, int places)
        {
            box ??= new();
            box.Slots ??= [];
            if (box.Slots.Length < places) box.Slots = [.. box.Slots, .. new InventoryItem?[places - box.Slots.Length]];
            return box;
        }
        (Own, Shared, Copper) = (Sized(Own, OwnPlaces), Sized(Shared, SharedPlaces), Math.Max(0, Copper));
        _seen = JsonSerializer.Serialize(Shared.Slots);
        return this;
    }
}
