using System.Text.Json;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using Godot;

namespace CampCheck.Net;

// The shelves of the zone's merchants, which everybody here shares. The players' games pay and get paid by themselves.
// docs/reference/merchants.md
internal sealed partial class SharedZone
{
    private const float ShopMeters = 30f;
    /// <summary>Who looks at the goods of which merchant.</summary>
    private readonly Dictionary<ushort, SpawnedNpc> _shoppers = new();

    private void HandleShop(ushort id, SpawnedNpc npc, Vector3 at, Msg kind, BinaryReader r)
    {
        if (kind == Msg.ShopClose) { _shoppers.Remove(id); return; }
        bool serves = _game.Content.FindNpc(npc.Id) == npc && npc.IsAlive && at.DistanceTo(new Vector3(npc.WorldX, npc.WorldY, npc.WorldZ)) <= ShopMeters;
        if (kind == Msg.ShopOpen)
        {
            if (!serves) return;
            _shoppers[id] = npc;
            Send(id, Msg.ShopShelf, w => WriteShelf(w, npc));
            return;
        }
        string item = r.ReadShort(100);
        int count = Math.Clamp(r.ReadInt32(), 0, Shops.MostOfOne), used = Math.Max(0, r.ReadInt32());
        if (kind == Msg.ShopTake)
        {
            int got = serves ? _game.Shops.Take(npc.Id, _game.DataZone(npc.Def), npc.Def, item, count, used) : 0;
            Send(id, Msg.ShopTaken, w => { w.Write(npc.Number); w.Write(item); w.Write(got); w.Write(used); });
            if (got == 0) return;
            Bought(id, item, got);
        }
        else if (!serves || !_game.Shops.Give(npc.Id, _game.DataZone(npc.Def), npc.Def, item, count, used)) return;
        if (_shelfIn <= 0) _shelfIn = ShelfSeconds;
        foreach (var (who, shop) in _shoppers) if (shop == npc) Send(who, Msg.ShopShelf, w => WriteShelf(w, npc));
    }

    private void WriteShelf(BinaryWriter w, SpawnedNpc npc)
    {
        w.Write(npc.Number);
        w.WriteText(JsonSerializer.Serialize(_game.Shops.Of(npc.Id), EffectFormat));
    }
}
