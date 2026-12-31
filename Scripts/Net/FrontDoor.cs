using System.Net;
using System.Net.Sockets;
using Godot;

namespace CampCheck.Net;

/// <summary>
/// Asks the router at home to let players in from the internet (UPnP), and finds out whether that can work at all.
/// Slow, so never on the main thread. docs/reference/online.md.
/// </summary>
internal static class FrontDoor
{
    private const string Reason = "CampCheck server";

    /// <summary>Opens the port. Returns what the host should read.</summary>
    internal static string Open(int port)
    {
        string byHand = $"Allow UDP port {port} on your router by hand, to this computer at {string.Join(" or ", Here())}. The guide shows how.";
        using var router = new Upnp();
        var found = (Upnp.UpnpResult)router.Discover(2500, 2, "InternetGatewayDevice");
        if (found != Upnp.UpnpResult.Success || router.GetDeviceCount() == 0 || router.GetGateway() is not { } gateway || !gateway.IsValidGateway())
            return "Your router does not take orders from programs (UPnP is off). " + byHand;
        string outside = router.QueryExternalAddress();
        if (IsShared(outside))
            return $"Your router's own address is {outside}, which is not one that the internet can reach. Either there is a second router in front of it, or your provider shares one address among customers. "
                + "Ask the provider for a public IPv4 address. Without one, players outside your home cannot reach this computer.";
        var done = (Upnp.UpnpResult)router.AddPortMapping(port, port, Reason, "UDP");
        if (done != Upnp.UpnpResult.Success) return $"Your router refused to open the port ({done}). {byHand}";
        return $"The internet can reach this server now, at {outside}. That address can change, so give players a name that follows it. The guide shows how.";
    }

    internal static void Close(int port)
    {
        using var router = new Upnp();
        if ((Upnp.UpnpResult)router.Discover(1500, 2, "InternetGatewayDevice") == Upnp.UpnpResult.Success && router.GetDeviceCount() > 0) router.DeletePortMapping(port, "UDP");
    }

    private static readonly System.Net.Http.HttpClient Web = new() { Timeout = TimeSpan.FromSeconds(20) };

    /// <summary>Points a free name of duckdns.org at the address that this home has now. Returns what went wrong, or null.</summary>
    internal static async Task<string?> Name(string name, string token)
    {
        try
        {
            string answer = await Web.GetStringAsync($"https://www.duckdns.org/update?domains={Uri.EscapeDataString(name)}&token={Uri.EscapeDataString(token)}&ip=");
            return answer.Trim().StartsWith("OK") ? null : "DuckDNS did not take that name and token. Copy both again from the top of duckdns.org.";
        }
        // The token is a password, so no message may repeat the address.
        catch (Exception ex) when (ex is System.Net.Http.HttpRequestException or TaskCanceledException) { return "DuckDNS did not answer."; }
    }

    /// <summary>Addresses for homes and for providers' own networks. Nobody outside can call them.</summary>
    internal static bool IsShared(string address)
    {
        if (!IPAddress.TryParse(address, out var ip)) return address != "";
        if (ip.IsIPv4MappedToIPv6) ip = ip.MapToIPv4();
        if (ip.AddressFamily != AddressFamily.InterNetwork) return IPAddress.IsLoopback(ip) || ip.IsIPv6LinkLocal || ip.IsIPv6UniqueLocal;
        byte[] b = ip.GetAddressBytes();
        return b[0] is 0 or 10 or 127 || b[0] == 172 && b[1] is >= 16 and < 32 || b[0] == 192 && b[1] == 168 || b[0] == 169 && b[1] == 254 || b[0] == 100 && b[1] is >= 64 and < 128;
    }

    /// <summary>The addresses of this computer in the home network.</summary>
    internal static IReadOnlyList<string> Here()
    {
        try
        {
            // Nothing is sent. The system only picks the network card that leads out.
            using var probe = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            probe.Connect("192.0.2.1", 9);
            return [((IPEndPoint)probe.LocalEndPoint!).Address.ToString()];
        }
        catch (SocketException) { return ["its home address"]; }
    }
}
