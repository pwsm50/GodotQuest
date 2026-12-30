using Godot;

namespace CampCheck.Net;

// A server that belongs to a common login takes tickets instead of passwords. docs/reference/login-server.md.
internal sealed partial class GameServer
{
    private string _fingerprint = "";
    private readonly Dictionary<string, long> _usedTickets = new();
    private bool IsCommon => _store.Settings.LoginKey != "";

    private void TakeTicket(Guest guest, string ticket, string joinPassword)
    {
        if (guest.Checking || guest.Account != null) return;
        void Refuse(string why) => Send(guest, Msg.Refused, w => w.Write(why));
        if (!IsCommon) { Refuse("This server has accounts of its own."); return; }
        if (WhyWait(guest.Address, "") is { } wait) { Refuse(wait); return; }
        var (name, id, problem) = Ticket.Read(ticket, _store.Settings.LoginKey, _fingerprint, _usedTickets);
        if (problem != null) { Fail(guest, problem); return; }
        var account = _store.Find(name);
        if (account == null)
        {
            if (_store.IsBanned(guest.Address)) { Refuse("The host does not let new accounts in from your address."); return; }
            if (!_store.Admits(joinPassword))
            {
                if (joinPassword == "") Refuse("New players need the server password. Ask the host for it.");
                else Fail(guest, "The server password is not right.");
                return;
            }
            if (LacksRoom()) { Refuse("This server has no room for new accounts right now. Tell the host."); return; }
            _store.Add(account = new Account { Name = name, Central = id });
            Log($"New account {name}.");
        }
        else if (account.Central == "") _store.Tie(account, id);
        else if (account.Central != id) { Refuse("An account of that name belongs to somebody else on this server. Ask the host."); return; }
        if (account.Banned) Refuse(BanText(account));
        else if (SuspendText(account) is { } suspended) Refuse(suspended);
        else Accept(guest, account);
    }

    /// <summary>The host's command "loginkey".</summary>
    private void SetLoginKey(string arg)
    {
        if (arg != "")
        {
            string key = arg.Equals("off", StringComparison.OrdinalIgnoreCase) ? "" : arg;
            if (key != "" && !Ticket.IsKey(key)) { Print("That is no key. The login server shows it with: key"); return; }
            _store.Settings.LoginKey = key;
            _store.SaveSettings();
        }
        Print((IsCommon ? "Players come here through a common login." : "This server has accounts of its own.") + $"\nFingerprint of this server: {_fingerprint}");
    }
}
