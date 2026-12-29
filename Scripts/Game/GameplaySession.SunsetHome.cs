using CampCheck.Game.Characters;
using CampCheck.Game.Items;
using CampCheck.Game.Content;
using CampCheck.Net;
using CampCheck.Shared;

namespace CampCheck;

// Sunset Home and the gear of the game masters. docs/reference/sunset-home.md.
public partial class GameplaySession
{
    private double _outOfHome;

    /// <summary>The player is the host of a private world. On a server its host says who is a game master.</summary>
    private void HeedStaff() => Character.IsStaff = Online is not { IsStaff: false };

    private string? WhyNotStaff(string zone)
        => EqAssetsIndex.CleanKey(ZoneCopy.CodeOf(zone)) == StaffShops.Zone && !IsThisZone(zone) && !Character.IsStaff ? StaffShops.Closed : null;

    /// <summary>Whoever is no game master any more, but is still in Sunset Home, goes home.</summary>
    private void SendOutOfSunsetHome()
    {
        if (Character.IsStaff || Entering || IsServer || !Character.IsAlive || _world.Player == null || TravelRequested == null || RealSeconds < _outOfHome) return;
        if (EqAssetsIndex.CleanKey(_world.ZoneCode) != StaffShops.Zone) return;
        if (_outOfHome == 0) ShowMessage(StaffShops.Closed, 6.0);
        // The app takes no journey while it is still busy with the last one, so this asks again.
        _outOfHome = RealSeconds + 2;
        var (zone, place) = Home;
        // Somebody may have bound themselves here.
        if (EqAssetsIndex.CleanKey(ZoneCopy.CodeOf(zone)) == StaffShops.Zone) (zone, place) = (_start.ZoneCode, null);
        TravelRequested(zone, place);
    }
}
