using CampCheck.Game;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Net;
using CampCheck.UI;

namespace CampCheck;

// Mythical items, of which a world has a single one each, see Relic. In a private world this game decides who has it, which is whoever takes it
// first. On a server the server does: it says who may loot it, and the game only asks. docs/reference/mythical-items.md.
public partial class GameplaySession
{
    private Relic.Book? _relic;
    private readonly HashSet<string> _claimed = [];
    private float _relicCheck;
    /// <summary>The id of the saved character.</summary>
    internal Func<string> CharacterId = () => "";
    /// <summary>Saves the character and the zone at once. False when that is impossible right now.</summary>
    internal Func<bool>? KeepNow;
    internal Relic.Book? RelicForTest => _relic;

    /// <summary>What mythical things this creature leaves behind, by number. New ones belong here, not into the loot tables.</summary>
    internal IReadOnlyList<int> MythicalOf(SpawnedNpc npc)
        // He, awake, however and wherever he was woken.
        => Awakening.IsAwake(npc) && IsScripted(npc) ? [Relic.Number] : [];

    /// <summary>Who first looted an item in this world, and when, in milliseconds since 1970. Null as long as nobody has.</summary>
    internal (string Name, long Ms)? FirstLooted(string item)
    {
        int number = Relic.Is(item) ? Relic.NumberOf(item) : 0;
        if (number == 0) return null;
        if (Online != null) return Online.Looted.TryGetValue(number, out var known) ? known : null;
        return _relic?.Of(number) is { } loot ? (loot.Called, loot.TakenMs) : null;
    }

    private bool IsGone(string item) => FirstLooted(item) != null;

    private void BeginRelic()
    {
        Loot.Claims += item => _claimed.Add(item);
                Character.FirstLooted = FirstLooted;
        if (Online != null || IsServer || _opts.SelfTest && CharacterSave.TestFolder == null) return;
        _relic = Relic.Open(WorldSave.DirectoryPath, null, out _);
        var roll = Loot.Roll;
        Loot.Roll = npc =>
        {
            var loot = roll(npc);
            foreach (int item in MythicalOf(npc))
                if (!_relic.Taken(item) && DroppedItems.FindId(item) is { } id) loot.Drops.Add(new InventoryItem { Id = id });
            return loot;
        };
    }

    private void TickRelic(float dt)
    {
        if (IsServer || (_relicCheck += dt) < .25f) return;
        _relicCheck = 0f;
        foreach (string item in _claimed)
        {
            int number = Relic.NumberOf(item);
            if (Online != null) Online.Tell(Msg.Relic, w => w.Write(number));
            else if (_relic?.Take(number, CharacterId(), Character.Name) != null) Say(ChatKind.System, $"There is only one {ItemDatabase.Get(item)?.Name} in this world, and now it is yours.");
        }
        _claimed.Clear();
        // Written down before it is given, so a game that stops in between gives it the next time.
        foreach (var loot in _relic?.Looted.Where(l => !l.Given && l.Winner == CharacterId()).ToList() ?? [])
        {
            if (DroppedItems.FindId(loot.Item) is not { } id) continue;
            if (!Character.Inventory.AllIds().Concat(Character.EquippedItemIds.Values).Concat(Character.Vault.Own.Contents().Select(i => i.Id)).Contains(id))
            {
                Character.Inventory.Grant(id);
                Sheet.UpdateBag();
            }
            if (KeepNow?.Invoke() != false) _relic!.NoteGiven(loot);
        }
        if (Loot.Pending.Concat(Loot.Free).Any(c => c.Drops.Any(d => Relic.Is(d.Id) && IsGone(d.Id)))) Loot.StripMythical(IsGone);
    }
}
