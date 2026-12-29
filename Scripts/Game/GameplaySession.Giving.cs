using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Game.Quests;
using CampCheck.UI;

namespace CampCheck;

// Giving things to a creature: a window with four places and coins. The creature keeps what one of its quests needs, also from
// several players, and everything else comes straight back. docs/reference/quests.md.
public partial class GameplaySession
{
    internal GiveWindow Giving { get; private set; } = null!;
    private SpawnedNpc? _receiver;
    /// <summary>What the creature kept of the last trade, because its set is not complete.</summary>
    private readonly List<int> _kept = [];

    private void AddGiving()
    {
        Giving = new GiveWindow(Sheet, Character, () => Character.Inventory.Handing, () => Combat.CoinsCopper);
        AddChild(Giving);
        Giving.Given += Give;
        Sheet.CoinsGiven += (copper, offer) =>
        {
            if (!offer) Giving.AddCoins(copper);
            else if (Character.Inventory.Sealed) ShowMessage("You have accepted this trade. Take that back first.");
            else Trading.AddCoins(copper);
        };
        Giving.Cancelled += CancelGiving;
    }

    private static bool IsReceiver(SpawnedNpc? npc) => npc is { IsAlive: true, IsPlayer: false };

    private string? WhyNotGive(SpawnedNpc npc)
        => PetAt(npc) != null ? $"{npc.Name} takes things only from its master."
            : !InTalkRange(npc) ? $"Move closer to {npc.Name} first."
            : Aggressive(npc) ? $"{npc.Name} is fighting." : null;

    /// <summary>Opens the window for a creature. What is on the pointer goes into it.</summary>
    internal bool OpenGive(SpawnedNpc npc)
    {
        if (!IsReceiver(npc) || !Character.IsAlive) return false;
        SelectTarget(npc);
        if (WhyNotGive(npc) is { } why) { ShowMessage(why); return true; }
        if (Content.InDialog) Content.EndDialog();
        var pack = Character.Inventory;
        if (_receiver != npc || pack.Handing == null)
        {
            pack.ReturnHanding();
            pack.Handing = new InventoryItem { Slots = new InventoryItem?[GiveWindow.Places] };
            _receiver = npc;
            Giving.Open(npc.Name);
        }
        Giving.ShowHolding(npc.Holding);
        if (Sheet.IsCarrying) Sheet.DropCarried(pack.Handing);
        else if (!Sheet.IsOpen) Sheet.Open();
        return true;
    }

    /// <summary>Everything in the window goes back to the player.</summary>
    internal void CancelGiving()
    {
        if (_receiver == null) return;
        _receiver = null;
        Giving.Hide();
        if (Character.Inventory.ReturnHanding()) WorldChanged?.Invoke();
        Sheet.Refresh();
        ActionBar.Refresh();
    }

    private void TickGiving()
    {
        if (_receiver is not { } npc) return;
        if (!Character.IsAlive || Character.Inventory.Handing == null || !StaysWith(npc) || Aggressive(npc)) CancelGiving();
        else Giving.ShowHolding(npc.Holding);
    }

    private void Give()
    {
        if (_receiver is not { } npc || Character.Inventory.Handing is not { } table) return;
        if (WhyNotGive(npc) is { } why) { ShowMessage(why); return; }
        if (_talk != null || _afterDoor != null) { ShowMessage($"{npc.Name} has not answered yet."); return; }
        if (IsShared && !HasCreatures) { ShowMessage("The server is not listening. Try again in a moment."); return; }
        int copper = Giving.Copper;
        Sheet.PutBack();
        var things = table.Slots.OfType<InventoryItem>().ToList();
        if (things.Count == 0 && copper == 0) return;
        (Character.Inventory.Handing, _receiver) = (null, null);
        Giving.Hide();

        // Sirran and his like trade by the game's own rules.
        foreach (var thing in things.ToList())
        {
            if (SkyPlatforms.Tokens.Where(t => ItemId(t) == thing.Id).Select(t => Content.TradeFor(npc, t)).FirstOrDefault(t => t != null) is not { } trade) continue;
            things.Remove(thing);
            Character.Inventory.Receive(thing);
            if (!Content.Trade(npc, trade)) ShowMessage($"You already have {ItemDatabase.Get(ItemId(trade.Gives))!.Name}.");
        }

        bool listens = Quests?.Handles(npc, "trade") == true;
        var useful = things.Where(t => listens && DroppedItems.NumberOf(t.Id) != null && !t.Contents().Any()).ToList();
        var back = things.Except(useful).ToList();
        foreach (var thing in back) Character.Inventory.Receive(thing);
        if (back.Count > 0 || copper > 0 && !listens)
        {
            string names = string.Join(", ", back.Select(t => ItemDatabase.Get(t.Id)?.Name ?? t.Id).Append(copper > 0 && !listens ? Currency.Format(copper) : "").Where(n => n.Length > 0));
            string text = back.Any(t => t.Contents().Any()) ? $"{npc.Name} gives {names} back. Empty a bag before you give it away." : $"{npc.Name} has no use for {names} and gives it back.";
            ShowMessage(text, 5.0);
        }
        var items = useful.Select(t => DroppedItems.NumberOf(t.Id)!.Value).ToList();
        if (items.Count > 0 || copper > 0 && listens)
            SendItems(npc, useful.Select(t => (DroppedItems.NumberOf(t.Id)!.Value, t.Used)).ToList(), copper, MeantBy(npc, items, copper));
        else
        {
            Sheet.Refresh();
            ActionBar.Refresh();
            WorldChanged?.Invoke();
        }
    }

    /// <summary>These make a whole set by themselves, so what others left with the creature stays there for them.</summary>
    private bool IsWhole(SpawnedNpc npc, IReadOnlyList<int> items, int copper)
        => npc.Holding.Count > 0 && _questTrial.Exchanges(npc, _questStage).Any(e => e.Fits(items, copper, []));

    /// <summary>The trade that these things complete, alone or with what the creature holds.</summary>
    private Exchange? MeantBy(SpawnedNpc npc, IReadOnlyList<int> items, int copper)
    {
        var all = _questTrial.Exchanges(npc, _questStage);
        return all.Where(e => e.Fits(items, copper, [])).MaxBy(e => e.Wants.Length) ?? all.Where(e => e.Fits(items, copper, npc.Holding)).MaxBy(e => e.Wants.Length);
    }

    /// <summary>Tells the player what the creature waits for now, if that is clear, and puts it into the journal.</summary>
    private void TellKept(SpawnedNpc npc)
    {
        static string Names(IEnumerable<int> items) => string.Join(", ", items.GroupBy(QuestRecord.NameOf).Select(g => g.Count() > 1 ? $"{g.Count()} {g.Key}" : g.Key));
        string text = $"{npc.Name} keeps {Names(_kept)}";
        var open = _questTrial.Exchanges(npc, _questStage).Where(e => e.Pools && _kept.All(e.Wants.Contains)).DistinctBy(QuestRecord.List).ToList();
        if (open is [{ } only])
        {
            string rest = only.AnyOf ? $"{only.Short(npc.Holding)} more" : string.Join(", ", new[] { Names(only.Missing(npc.Holding)), only.Copper > 0 ? Currency.Format(only.Copper) : "" }.Where(s => s.Length > 0));
            text += $" and still needs {rest}";
            Learn(npc, [only], QuestRecord.NameOf(_kept[0]), hail: false);
        }
        ShowMessage(text + ".", 6.0);
    }

    /// <summary>The server has told what a creature holds.</summary>
    private void HearHolding(BinaryReader r)
    {
        var npc = _tracks.GetValueOrDefault(r.ReadUInt16())?.Npc;
        var items = new int[r.ReadByte()];
        for (int i = 0; i < items.Length; i++) items[i] = r.ReadInt32();
        if (npc is not { IsAlive: true }) return;
        npc.Holding.Clear();
        npc.Holding.AddRange(items);
    }
}
