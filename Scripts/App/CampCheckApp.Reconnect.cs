using System.Diagnostics;
using CampCheck.Net;
using CampCheck.UI;
using Godot;

namespace CampCheck;

// A lost connection while the player is in the world. The world stands still behind a window until the server answers again, and is then
// loaded anew, because everything in it may have changed.
public abstract partial class CampCheckApp
{
    private const double ReconnectSeconds = 180, BetweenTries = 3;
    private ReconnectPage? _reconnect;
    internal ReconnectPage? Reconnecting => _reconnect;

    private async Task ReconnectAsync(OnlineClient net, string why)
    {
        GD.Print("EverQuest: connection lost, trying again. " + why);
        var page = _reconnect = new ReconnectPage(net.Server.Name);
        AddChild(page);
        var world = _session!;
        world.WorldRoot.ProcessMode = ProcessModeEnum.Disabled;
        string? end = null;
        bool back = false;
        for (var clock = Stopwatch.StartNew(); end == null && !back;)
        {
            try
            {
                await net.ResumeAsync();
                back = true;
            }
            catch (OnlineException ex)
            {
                if (ex.Final) end = ex.Message;
                else if (clock.Elapsed.TotalSeconds > ReconnectSeconds) end = why;
            }
            catch (Exception ex)
            {
                GD.PushError("Reconnecting failed: " + ex);
                end = why;
            }
            if (page.GivenUp) end = "";
            if (_ending || _online != net || _session != world) { page.QueueFree(); _reconnect = null; return; }
            for (var wait = Stopwatch.StartNew(); end == null && !back && wait.Elapsed.TotalSeconds < BetweenTries && !page.GivenUp;) await Frame();
        }
        page.QueueFree();
        if (back && end == null)
        {
            _lost = net.Connected ? null : why;
            _reconnect = null;
            GD.Print("EverQuest: connected again.");
            var waypoint = world.Gameplay?.Waypoint.Place;
            await ChangeZoneAsync(world.ZoneCode, world.Meta.ZoneName, again: true);
            if (_session is { } now && now != world && now.ZoneCode == world.ZoneCode) now.Gameplay?.Waypoint.Set(waypoint);
            return;
        }
        // Without a key there is no second try.
        net.Forget();
        _lost = end;
        _reconnect = null;
    }
}
