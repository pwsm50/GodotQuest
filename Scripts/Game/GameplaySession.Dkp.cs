using CampCheck.Net;
using CampCheck.UI;

namespace CampCheck;

// The guild's points for raids. The server keeps them and decides, this game shows them and asks. docs/reference/dkp.md.
public partial class GameplaySession
{
    internal DkpWindow Awards { get; private set; } = null!;

    private void MakeAwards() => Awards = new DkpWindow { Ask = AskDkp };

    private void ShareDkp()
    {
        LootPanel.AskDkp = AskDkp;
        LootPanel.OpenAwards = () => Awards.Open(null);
        _partyUi.Awards = () => GuildMay.HasFlag(GuildMay.Dkp) ? () => Awards.Open(null) : null;
    }

    private void AskDkp(DkpAct act, string text, Action<BinaryWriter> more)
    {
        if (Online is { } net) AskGuild(net, GuildAct.Dkp, text, w => { w.Write((byte)act); more(w); });
    }

    private void HearLots(List<DkpLots> lots)
    {
        if (Online is not { } net) return;
        bool fresh = false;
        foreach (var lot in lots.SelectMany(g => g.All)) if (net.LotsSeen.Add(lot.Id)) fresh |= lot.Raided;
        LootPanel.SetLots(lots, fresh);
    }

    private void DkpCommand(string arg)
    {
        if (Online == null) Say(ChatKind.System, "DKP needs a guild on a server. You are playing on your own.");
        else if (!arg.Equals("award", StringComparison.OrdinalIgnoreCase)) GuildPanel.Open(GuildTab.Dkp);
        else if (GuildMay.HasFlag(GuildMay.Dkp)) Awards.Open(null);
        else Say(ChatKind.System, "You may not keep the guild's DKP.");
    }
}
