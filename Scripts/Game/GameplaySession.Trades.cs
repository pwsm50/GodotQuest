using System.Text.Json;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Net;
using CampCheck.UI;

namespace CampCheck;

// Trading with another player. What the player offers lies in Inventory.Offer, away from everything else but saved with it.
// The server says when both have accepted. docs/reference/online.md.
public partial class GameplaySession
{
    private const float TradeRange = 10f;
    internal TradeWindow Trading { get; private set; } = null!;
    private int _trade, _tradeVersion;
    private uint _tradeSerial;
    private string _tradeTold = "";
    private bool _tradeCarried, _tradeEnding;

    private void ShareTrades(OnlineClient net)
    {
        Trading = new TradeWindow(Sheet, Character.Inventory, () => Combat.CoinsCopper);
        AddChild(Trading);
        Trading.Priced += OfferCoins;
        Trading.Accepted += AcceptTrade;
        Trading.Ended += LeaveTrade;
        Sheet.InventoryChanged += TellOffer;
        net.Traded += HearTrade;
        net.Banked += HearBank;
        WentOffline += () => { net.Traded -= HearTrade; net.Banked -= HearBank; };
    }

    private bool IsTrading => Character.Inventory.Offer != null;

    /// <summary>Asks the server to open a trade. An item on the pointer becomes the first thing offered.</summary>
    internal bool TradeWith(SpawnedNpc? actor)
    {
        if (Online == null || actor == null || _peers.FirstOrDefault(p => p.Value.Actor == actor) is not { Value: not null, Key: var id }) return false;
        if (IsTrading) { if (Trading.Partner == id) Sheet.DropCarried(Character.Inventory.Offer!); else ShowMessage("You are already trading."); return true; }
        var at = _world.Player!.GlobalPosition;
        if (at.DistanceTo(new Godot.Vector3(actor.WorldX, actor.WorldY, actor.WorldZ)) > TradeRange) { ShowMessage($"Move closer to {actor.Name} first."); return true; }
        _tradeCarried = Sheet.IsCarrying;
        Online.Tell(Msg.TradeAsk, w => w.Write(id));
        return true;
    }

    private void HearTrade(Msg kind, BinaryReader r)
    {
        if (Online == null || !IsInstanceValid(Trading)) return;
        var pack = Character.Inventory;
        int number = r.ReadInt32();
        if (kind == Msg.TradeState)
        {
            ushort who = r.ReadUInt16();
            string name = r.ReadString();
            _tradeVersion = r.ReadInt32();
            uint heard = r.ReadUInt32();
            bool mine = r.ReadBoolean(), theirs = r.ReadBoolean();
            int copper = r.ReadInt32();
            var goods = ReadGoods(r.ReadText());
            if (_trade != number && Social.Ignores(name)) { Online?.Tell(Msg.TradeEnd, w => w.Write(number)); return; }
            if (_trade != number)
            {
                ReturnOffer();
                (_trade, _tradeSerial, _tradeEnding) = (number, 0, false);
                pack.OpenOffer(TradeWindow.Places);
                _tradeTold = Goods(pack.Offer!, 0);
                Trading.Open(pack, who, name);
                if (_tradeCarried) Sheet.DropCarried(pack.Offer!);
                _tradeCarried = false;
            }
            // Until the server has worked through the player's last word, the offer stays as it is.
            if (heard == _tradeSerial) pack.Sealed = mine;
            Trading.Show(goods, copper, theirs);
            return;
        }
        string why = r.ReadString();
        int paid = Math.Clamp(r.ReadInt32(), 0, int.MaxValue - Combat.CoinsCopper);
        var got = ReadGoods(r.ReadText());
        if (why.Length > 0)
        {
            if (_trade != number || !IsTrading) return;
            ReturnOffer();
            Say(ChatKind.System, why);
        }
        else
        {
            // Before the reckoning it is the trade that the character was saved with.
            if (_trade == number || !_reckoned) pack.CloseOffer();
            string partner = Trading.PartnerName is { Length: > 0 } known ? known : "The other player";
            Sheet.PutBack();
            // Filled bags need a slot of the inventory itself. Then the large ones, while there is still room for them.
            foreach (var item in got.OrderByDescending(i => i.Contents().Any()).ThenByDescending(i => ItemDatabase.Get(i.Id)!.Size))
            {
                Say(ChatKind.Loot, $"{partner} gives you {(item.Count > 1 ? item.Count + " " : "")}{ItemDatabase.Get(item.Id)!.Name}.");
                pack.Receive(item);
            }
            if (paid > 0) { Combat.AddCoins(paid); Say(ChatKind.Loot, $"{partner} gives you {Currency.Format(paid)}."); }
            Say(ChatKind.System, "The trade is done.");
            Trading.Hide();
        }
        AfterTrade();
    }

    private void AfterTrade()
    {
        Sheet.Refresh();
        ActionBar.Refresh();
        RefreshHudNow();
        // The other player's game saves at the same moment.
        WorldChanged?.Invoke();
    }

    /// <summary>Everything set aside goes back to the player.</summary>
    private void ReturnOffer()
    {
        if (!IsTrading) return;
        Sheet.PutBack();
        Combat.AddCoins(Character.Inventory.ReturnOffer());
        Trading.Hide();
        AfterTrade();
    }

    /// <summary>The items come back when the server confirms it, because both may just have accepted.</summary>
    private void LeaveTrade()
    {
        if (!IsTrading || _tradeEnding) return;
        _tradeEnding = true;
        if (Online == null) ReturnOffer();
        else Online.Tell(Msg.TradeEnd, w => w.Write(_trade));
    }

    private void TickTrade()
    {
        if (IsTrading && !Character.IsAlive) LeaveTrade();
    }

    private void OfferCoins(int copper)
    {
        var pack = Character.Inventory;
        if (!IsTrading || pack.Sealed) return;
        copper = Math.Clamp(copper, 0, pack.OfferCopper + Combat.CoinsCopper);
        if (copper > pack.OfferCopper) Combat.TrySpendCoins(copper - pack.OfferCopper);
        else Combat.AddCoins(pack.OfferCopper - copper);
        pack.OfferCopper = copper;
        Sheet.UpdateBag();
        TellOffer();
    }

    private void TellOffer()
    {
        var pack = Character.Inventory;
        if (pack.Offer is not { } offer || pack.Sealed) return;
        string goods = Goods(offer, pack.OfferCopper);
        if (goods == _tradeTold) return;
        _tradeTold = goods;
        uint serial = ++_tradeSerial;
        Online?.Tell(Msg.TradeOffer, w => { w.Write(_trade); w.Write(serial); w.Write(pack.OfferCopper); w.WriteText(goods[(goods.IndexOf('\n') + 1)..]); });
    }

    private void AcceptTrade(bool accept)
    {
        var pack = Character.Inventory;
        if (!IsTrading) return;
        if (accept)
        {
            Sheet.PutBack();
            if (Trading.Theirs.SelectMany(i => i.Contents().Prepend(i)).FirstOrDefault(i => pack.Refuses(i.Id)) is { } twin) { ShowMessage(ItemDatabase.Get(twin.Id)!.AlreadyOwned); return; }
            if (!pack.HasRoom(Trading.Theirs.ToList())) { ShowMessage("You have no room for what you would get."); return; }
            pack.Sealed = true;
            // The other one may accept in the same moment, so the server first gets the character with these things set aside.
            if (SaveFirst?.Invoke() != true) { pack.Sealed = false; return; }
        }
        uint serial = ++_tradeSerial;
        Online?.Tell(Msg.TradeAccept, w => { w.Write(_trade); w.Write(serial); w.Write(_tradeVersion); w.Write(accept); });
    }

    private static string Goods(InventoryItem offer, int copper) => copper + "\n" + JsonSerializer.Serialize(offer.Slots.OfType<InventoryItem>());

    /// <summary>What another game says it gives. Only things that exist, in amounts that exist.</summary>
    internal static List<InventoryItem> ReadGoods(string text)
    {
        InventoryItem?[] all;
        try { all = JsonSerializer.Deserialize<InventoryItem?[]>(text) ?? []; }
        catch (JsonException) { return []; }
        return all.Take(TradeWindow.Places).Select(i => Inventory.Sound(i)).OfType<InventoryItem>().ToList();
    }
}
