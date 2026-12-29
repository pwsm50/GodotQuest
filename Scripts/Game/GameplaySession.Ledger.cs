using Godot;
using CampCheck.Game.Items;
using CampCheck.Net;

namespace CampCheck;

/// <summary>Something that has left the character for the server, which has not said yet that it got it.</summary>
public sealed class Handed
{
    public int Number { get; set; }
    public List<InventoryItem> Items { get; set; } = [];
    public int Copper { get; set; }
}

// The player's side of what passes between a character and the server. docs/reference/duplication.md
public partial class GameplaySession
{
    /// <summary>Goes into the save with everything that the server has sent up to it.</summary>
    internal readonly Till Till = new();
    internal List<Handed> Given { get; private set; } = [];
    internal int GivenNumber { get; private set; }
    /// <summary>Has the server take the character as it is now. Whatever is told next comes after that. False when it cannot be done now.</summary>
    internal Func<bool>? SaveFirst;
    /// <summary>The server has said what became of everything from before. Until then nothing that is set aside comes back.</summary>
    private bool _reckoned;
    internal bool Reckoned => _reckoned;

    internal void RestoreLedger(int settled, int number, List<Handed>? given) => (Till.Settled, GivenNumber, Given) = (settled, number, given ?? []);

    private void ShareLedger(OnlineClient net)
    {
        net.Till = Till;
        // Something from the satchels may have been sold while the player was away.
        Character.Inventory.OnSale = true;
        net.Reckoned += Reckon;
        net.GiftHeard += HearGiven;
        WentOffline += () => { net.Reckoned -= Reckon; net.GiftHeard -= HearGiven; };
    }

    /// <summary>Everything that the server still owed is here. What was set aside and has not changed hands goes back to the player.</summary>
    private void Reckon(int heard)
    {
        if (_reckoned) return;
        _reckoned = true;
        GivenNumber = Math.Max(GivenNumber, heard);
        foreach (var lost in Given.Where(g => g.Number > heard)) TakeBack(lost);
        Given.Clear();
        var pack = Character.Inventory;
        pack.OnSale = _stall;
        if (_trade == 0) Combat.AddCoins(pack.ReturnOffer());
        if (!_buying) Combat.AddCoins(pack.ReturnPledge());
        AfterTrade();
    }

    /// <summary>Gives something to the server. It has already been taken from the character. False when it cannot go now, and then it is still the player's.</summary>
    private bool GiveAway(Msg kind, Action<BinaryWriter> body, IEnumerable<InventoryItem> items, int copper = 0)
    {
        if (Online is not { } net || !_reckoned || SaveFirst == null) return false;
        var given = new Handed { Number = ++GivenNumber, Items = items.ToList(), Copper = copper };
        Given.Add(given);
        if (!SaveFirst()) { Given.Remove(given); return false; }
        net.Give(given.Number, Wire.Pack(kind, body));
        return true;
    }

    private void HearGiven(int number, bool taken)
    {
        if (Given.Find(g => g.Number == number) is not { } given) return;
        Given.Remove(given);
        if (!taken)
        {
            EndTalkUnheard();
            TakeBack(given);
            Say(UI.ChatKind.System, "The server could not take that. You still have it.");
            Sheet.Refresh();
            RefreshHudNow();
        }
        WorldChanged?.Invoke();
    }

    private void TakeBack(Handed given)
    {
        foreach (var item in given.Items) Character.Inventory.Receive(item);
        Combat.AddCoins(given.Copper);
    }
}
