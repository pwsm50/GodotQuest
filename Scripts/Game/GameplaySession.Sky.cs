using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck;

// Travel in the Plane of Sky: trading for keys and stepping through the runed platforms.
public partial class GameplaySession
{
    private const float PlatformReachMeters = 8f;
    /// <summary>The runed platforms of this zone, or null where there are none.</summary>
    internal RunedPlatforms? Platforms { get; private set; }

    private static string ItemId(int eqItem) => DroppedItems.IdOf(eqItem);
    private bool Has(int eqItem) => Character.Inventory.AllIds().Contains(ItemId(eqItem));

    private void WireSkyTravel()
    {
        Content.CanTrade = trade => Has(trade.Takes) && !Has(trade.Gives);
        Content.Exchange = trade =>
        {
            Character.Inventory.Take(ItemId(trade.Takes));
            Character.Inventory.Grant(ItemId(trade.Gives));
            Say(ChatKind.Loot, $"You hand over {ItemDatabase.Get(ItemId(trade.Takes))!.Name} and receive {ItemDatabase.Get(ItemId(trade.Gives))!.Name}.");
            Sheet.UpdateBag();
            WorldChanged?.Invoke();
        };
        if (_world.ZoneCode != SkyPlatforms.Zone) return;
        if (EqZoneMapper.TryLoad(_world.AssetsRoot, _world.ZoneCode, _world.Meta.UnitScale) is not { } mapper)
        {
            GD.PushWarning("Camp Check: no regions map for the Plane of Sky, so its runed platforms cannot be placed.");
            return;
        }
        Platforms = new RunedPlatforms(mapper, (p, reach) => _world.ClosestFloor(p.X, p.Z, p.Y, reach, float.NaN));
        _world.WorldRoot.AddChild(Platforms);
    }

    /// <summary>Gives the item under the pointer to a creature that trades for it, as in EverQuest.</summary>
    internal bool HandOver(SpawnedNpc npc)
    {
        if (Sheet.CarriedId is not { } carried || !npc.IsAlive) return false;
        DialogOptionDef? trade = SkyPlatforms.Tokens.Where(t => ItemId(t) == carried).Select(t => Content.TradeFor(npc, t)).FirstOrDefault(t => t != null);
        if (trade == null) return HandCarried(npc, carried);
        SelectTarget(npc, announce: false);
        if (!InTalkRange(npc)) ShowMessage($"Move closer to {npc.Name} first.");
        else if (_combatMobs.TryGetValue(npc.Def.Id, out var mob) && mob.Aggroed) ShowMessage($"{npc.Name} is fighting.");
        else if (!Content.Trade(npc, trade)) ShowMessage($"You already have {ItemDatabase.Get(ItemId(trade.Gives))!.Name}.");
        return true;
    }

    private void ClickPlatform(Vector2 screen)
    {
        if (Platforms?.Pick(_world.CameraRig.Camera, screen) is { } platform) UsePlatform(platform);
    }

    internal bool UsePlatform(RunedPlatforms.Placed platform)
    {
        if (_world.Player is not { } player || !Character.IsAlive || _reviveTimer > 0f) return false;
        if (player.GlobalPosition.DistanceTo(platform.At) > PlatformReachMeters) { ShowMessage("You are too far away from the runed platform."); return false; }
        if (platform.Def.Key != 0 && !Has(platform.Def.Key)) { ShowMessage("It's locked and you're not holding the key."); return false; }

        // Nothing can follow across the void, so whatever was chasing goes home.
        foreach (var mob in _combatMobs.Values) mob.Aggroed = mob.AggroPet = false;
        if (Combat.IsAutoAttacking) Combat.StopAutoAttack();
        SelectTarget(null, announce: false);
        Content.EndDialog();
        _trail.Clear();
        player.TeleportTo(platform.Landing);
        player.SetFacingYaw(platform.LandingYaw);
        _world.CameraRig.AddYaw(platform.LandingYaw - Mathf.Pi - _world.CameraRig.Yaw);
        Combat.SetPlayerPosition(platform.Landing.X, platform.Landing.Y, platform.Landing.Z);
        ShowMessage($"The platform carries you to {platform.Def.To}.");
        WorldChanged?.Invoke();
        return true;
    }

    /// <summary>The keys do not leave the Plane of Sky.</summary>
    internal void DropSkyKeys()
    {
        if (_world.ZoneCode == SkyPlatforms.Zone) return;
        foreach (int key in SkyPlatforms.Keys)
            while (Character.Inventory.Take(ItemId(key))) { }
    }
}
