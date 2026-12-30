using CampCheck.Game.Items;
using CampCheck.UI;

namespace CampCheck;

public partial class GameplaySession
{
    /// <summary>Debug: puts new items in the inventory, as many as fit.</summary>
    internal void GiveItem(ItemDef item, int count)
    {
        if (!Escape.DebugEnabled || count < 1) return;
        if (Online != null && Relic.Is(item.Id)) { DebugTools?.Report($"There is only one {item.Name} on a server."); return; }
        bool owned = Character.Inventory.Refuses(item.Id);
        int given = count - Character.Inventory.Gain(item.Id, count);
        string message = owned ? item.AlreadyOwned : given == 0 ? $"Your inventory has no room for {item.Name}."
            : $"You receive {item.Name}{(given > 1 ? $" ×{given}" : "")}." + (given < count && !item.IsLore ? $" There was no room for {count - given} more." : "");
        Say(ChatKind.System, message);
        DebugTools?.Report(message);
        if (given == 0) return;
        Sheet.UpdateBag();
        WorldChanged?.Invoke();
    }

    private void GiveCommand(string text)
    {
        if (!Escape.DebugEnabled) Say(ChatKind.System, "Enable Debug Mode in the Escape menu to use /give.");
        else if (text.Length == 0) Say(ChatKind.System, "Usage: /give item name [count]");
        else if (ItemSearch.Catalog.Resolve(text) is var (entry, count)) GiveItem(entry.Item, count);
        else
        {
            ItemSearch.Catalog.Find(text, 1, out int total);
            Say(ChatKind.System, total == 0 ? $"No item is called “{text}”." : $"{total} items match “{text}”. Type more of the name, or pick one from the list.");
        }
    }
}
