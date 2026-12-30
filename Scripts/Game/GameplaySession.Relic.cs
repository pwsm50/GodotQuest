using CampCheck.Game;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Net;
using CampCheck.UI;

namespace CampCheck;

// The one breastplate of a world, see Relic. In a private world this game decides who has it, which is whoever takes it first. On a server the
// server does: it says who may reach for it, and the game only asks. docs/reference/sleepers-tomb.md.
public partial class GameplaySession
{
    private Relic.Book? _relic;
    private bool _claimed;
    private float _relicCheck;
    /// <summary>The id of the saved character.</summary>
    internal Func<string> CharacterId = () => "";
    /// <summary>Saves the character and the zone at once. False when that is impossible right now.</summary>
    internal Func<bool>? KeepNow;
    internal Relic.Book? RelicForTest => _relic;

    /// <summary>Whether this creature leaves it behind: he, awake, however and wherever he was woken.</summary>
    internal bool HoldsRelic(SpawnedNpc npc) => Awakening.IsAwake(npc) && IsScripted(npc) && Relic.Id != null;
    private bool RelicIsGone => Online?.RelicGone ?? _relic?.Taken == true;

    private void BeginRelic()
    {
        Loot.Claims += () => _claimed = true;
        Character.FirstLooted = id => !Relic.Is(id) ? null
            : Online is { RelicGone: true } net ? (net.RelicWinner, net.RelicTaken)
            : Online == null && _relic is { Taken: true } book ? (book.Called, book.TakenMs) : null;
        if (Online != null || IsServer || _opts.SelfTest && CharacterSave.TestFolder == null) return;
        _relic = Relic.Open(WorldSave.DirectoryPath, null, out _);
        var roll = Loot.Roll;
        Loot.Roll = npc =>
        {
            var loot = roll(npc);
            if (HoldsRelic(npc) && !_relic.Taken) loot.Drops.Add(new InventoryItem { Id = Relic.Id! });
            return loot;
        };
    }

    private void TickRelic(float dt)
    {
        if (IsServer || (_relicCheck += dt) < .25f) return;
        _relicCheck = 0f;
        if (_claimed)
        {
            _claimed = false;
            if (Online != null) Online.Tell(Msg.Relic, _ => { });
            else if (_relic != null && !RelicIsGone && _relic.Take(CharacterId(), Character.Name)) Say(ChatKind.System, $"There is only one {ItemDatabase.Get(Relic.Id!)?.Name} in this world, and now it is yours.");
        }
        // Written down before it is given, so a game that stops in between gives it the next time.
        if (_relic is { Taken: true, Given: false } && _relic.Winner == CharacterId() && Relic.Id != null)
        {
            string id = Relic.Id!;
            if (!Character.Inventory.AllIds().Concat(Character.EquippedItemIds.Values).Concat(Character.Vault.Own.Contents().Select(i => i.Id)).Contains(id))
            {
                Character.Inventory.Grant(id);
                Sheet.UpdateBag();
            }
            if (KeepNow?.Invoke() != false) _relic.NoteGiven();
        }
        if (RelicIsGone && Loot.Pending.Concat(Loot.Free).Any(c => c.Drops.Any(d => Relic.Is(d.Id)))) Loot.StripRelic();
    }
}
