using System.Text.Json;
using CampCheck.Game;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Net;
using CampCheck.UI;

namespace CampCheck;

// Merchants whose shelves change. In a private world this game keeps them. On a server the zone does, and this game asks
// before it pays for something that somebody else may want too. docs/reference/merchants.md.
public partial class GameplaySession
{
    /// <summary>The shelves of this zone's merchants, also on the server.</summary>
    internal Shops Shops { get; } = new();
    private SpawnedNpc? _shop;
    private ShopShelf _farShelf = new();
    private readonly Queue<(ushort Npc, Offer Offer, Action<int> Then)> _wanted = new();

    internal void OpenShopForTest(SpawnedNpc npc) => OnVendorRequested(npc);

    private void WireShops()
    {
        Vendor.Reserve = TakeFromShelf;
        Vendor.Stocked += PutOnShelf;
        Vendor.Closed += LeaveShop;
    }

    private void ShareShops(OnlineClient net)
    {
        net.Shopped += HearShop;
        WentOffline += () => net.Shopped -= HearShop;
    }

    private void EnterShop(SpawnedNpc npc)
    {
        _shop = npc;
        _farShelf = new();
        if (npc.IsRemote) Online?.Tell(Msg.ShopOpen, w => w.Write(npc.Number));
    }

    private void LeaveShop()
    {
        if (_shop is { IsRemote: true } npc) Online?.Tell(Msg.ShopClose, w => w.Write(npc.Number));
        _shop = null;
    }

    /// <summary>What the merchant shows this customer.</summary>
    private List<Offer> GoodsOf(SpawnedNpc npc)
    {
        var stock = MerchantStock.For(DataZone(npc.Def), npc.Def, npc.IsRemote ? _farShelf : Shops.Of(npc.Id));
        // Some goods are only for those who earned their welcome. An Alliance spell or a worn item does not count.
        if (npc.Def.Creature != null && FactionTable.KeptBack(npc.Def.NpcTypeId) is { } kept && Factions.OwnValue(FactionTable.Primary(npc.Def.FactionGroup)) < FactionTable.Mark)
        {
            var held = kept.Select(DroppedItems.FindId).ToHashSet(StringComparer.OrdinalIgnoreCase);
            if (stock.RemoveAll(o => !o.IsSecondHand && held.Contains(o.Item.Id)) > 0 && stock.Count == 0) ShowMessage($"{npc.Name} has nothing to sell to you.");
        }
        return stock;
    }

    /// <summary>Gets something that there are only so many of. The answer says how many, and may take a moment on a server.</summary>
    private void TakeFromShelf(Offer offer, int count, Action<int> then)
    {
        // Without a number, the server has not told of its creatures yet.
        if (_shop is not { } npc || npc is { IsRemote: true, Number: 0 }) { then(0); return; }
        if (npc.IsRemote)
        {
            _wanted.Enqueue((npc.Number, offer, then));
            Online?.Tell(Msg.ShopTake, w => { w.Write(npc.Number); w.Write(offer.Item.Id); w.Write(count); w.Write(offer.Used); });
            return;
        }
        int got = Shops.Take(npc.Id, DataZone(npc.Def), npc.Def, offer.Item.Id, count, offer.Used);
        Restock();
        then(got);
    }

    private void PutOnShelf(string item, int count, int used)
    {
        if (_shop is not { } npc) return;
        if (npc.IsRemote) _shelved.Add((npc.Number, item, count, used));
        // The character is on the server and this shelf on this computer.
        else if (Online != null) return;
        else if (Shops.Give(npc.Id, DataZone(npc.Def), npc.Def, item, count, used)) Restock();
    }

    /// <summary>Sold in this frame. The server first gets the character without it.</summary>
    private readonly List<(ushort Npc, string Item, int Count, int Used)> _shelved = [];

    private void TellShelved()
    {
        if (_shelved.Count == 0) return;
        if (SaveFirst?.Invoke() == true)
            foreach (var (npc, item, count, used) in _shelved) Online?.Tell(Msg.ShopGive, w => { w.Write(npc); w.Write(item); w.Write(count); w.Write(used); });
        _shelved.Clear();
    }

    private void Restock()
    {
        if (_shop is { } npc) Vendor.Restock(GoodsOf(npc));
    }

    private void HearShop(Msg kind, BinaryReader r)
    {
        ushort number = r.ReadUInt16();
        if (kind == Msg.ShopShelf)
        {
            if (_shop?.Number != number || !_shop.IsRemote) return;
            _farShelf = Shops.Mend(JsonSerializer.Deserialize<ShopShelf>(r.ReadText()) ?? new());
            Restock();
            return;
        }
        string item = r.ReadShort(100);
        int count = r.ReadInt32(), used = r.ReadInt32();
        // The answers come in the order of the questions.
        if (_wanted.TryDequeue(out var wish) && wish.Npc == number && wish.Offer.Item.Id == item && wish.Offer.Used == used) wish.Then(count);
    }
}
