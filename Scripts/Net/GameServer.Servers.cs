namespace CampCheck.Net;

// Which servers this one tells the games about. docs/reference/online.md.
internal sealed partial class GameServer
{
    /// <summary>The host's command "servers".</summary>
    private void SetServers(string arg)
    {
        var all = _store.Settings.Servers;
        string[] words = arg.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        string where = words.ElementAtOrDefault(1) ?? "";
        switch (words.FirstOrDefault()?.ToLowerInvariant())
        {
            case null: break;
            case "add" when !ServerList.Fits(where): Print("That is no address. Use: servers add <address>, or <address>:<port>"); return;
            case "add" when all.Count >= ServerList.Most: Print($"The list holds at most {ServerList.Most} servers."); return;
            case "add":
                if (!all.Contains(where, StringComparer.OrdinalIgnoreCase)) all.Add(where);
                _store.SaveSettings();
                break;
            case "remove":
                if (all.RemoveAll(s => s.Equals(where, StringComparison.OrdinalIgnoreCase)) == 0) { Print($"{where} is not in the list."); return; }
                _store.SaveSettings();
                break;
            case "off":
                all.Clear();
                _store.SaveSettings();
                break;
            default: Print("Use: servers, servers add <address>, servers remove <address> or servers off"); return;
        }
        Print(all.Count == 0 ? "Games keep the list of servers that they came with." : "Games that come here offer these servers, and no others: " + string.Join(", ", all) + ". The list has to include this server's own address.");
    }
}
