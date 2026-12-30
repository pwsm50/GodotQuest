using Godot;

namespace CampCheck.Net;

// Coming back after a lost connection, and asking a server who is there without logging in.
internal sealed partial class OnlineClient
{
    /// <summary>From the login. The server knows this game by it, until the account logs in anew.</summary>
    private string _key = "";
    /// <summary>How many were playing when the server was greeted, and how many can.</summary>
    internal int Players { get; private set; }
    /// <summary>New players need the server's password.</summary>
    internal bool Locked { get; private set; }
    /// <summary>The connection broke off, and nobody ended it on purpose.</summary>
    internal bool CanResume => _closed && _key.Length > 0;

    /// <summary>Connects again under the same number. Whoever listens to this object goes on doing so. Failure is an exception, final when it is no use to try again.</summary>
    internal async Task ResumeAsync()
    {
        _host = new ENetConnection();
        (_peer, _closed) = (null, false);
        _waiting.Clear();
        // Saves that were on their way are lost. The newest is sent again after coming back into the world.
        _toSave.Clear();
        _savedUpTo = _lastSave;
        _holdSaves = true;
        try
        {
            await GreetAsync(trusted: true);
            var answer = Await(Msg.LoggedIn);
            Send(Msg.Resume, w => w.Write(_key));
            ReadLogin(await answer);
            Unlocked?.Invoke(Expansion);
            RecoveryChanged?.Invoke(Recovery);
        }
        catch
        {
            if (!_closed)
            {
                _closed = true;
                _host.Destroy();
            }
            throw;
        }
    }

    /// <summary>Who plays on a server that this computer knows: the count. Throws when it does not answer.</summary>
    internal static async Task<int> AskAsync(Node parent, KnownServer server) => (await LookAsync(parent, server)).Players;

    /// <summary>The same with the server's certificate. One that this computer has never logged in to has none yet and is believed, because nothing is sent to it.</summary>
    internal static async Task<(int Players, string Certificate)> LookAsync(Node parent, KnownServer server)
    {
        var copy = new KnownServer { Address = server.Address, Port = server.Port, Certificate = server.Certificate };
        var client = new OnlineClient(copy);
        parent.AddChild(client);
        try
        {
            string sent = await client.GreetAsync(trusted: copy.Certificate != "");
            return (client.Players, copy.Certificate != "" ? copy.Certificate : sent);
        }
        finally { if (IsInstanceValid(client)) client.Close(); }
    }

    /// <summary>The server takes saves only of characters who are in the world.</summary>
    private bool _holdSaves;

    /// <summary>The character as this game sent it last.</summary>
    internal string TextForTest() { lock (_keeping) return _characters[^1].Text; }

    internal void Forget() => _key = "";

    /// <summary>As when a cable is pulled: the server hears nothing.</summary>
    internal void CutForTest()
    {
        ProcessMode = ProcessModeEnum.Inherit;
        End(_trouble);
    }

    /// <summary>What the game has said still gets to the server, but the answers get lost on the way.</summary>
    internal async Task CutAnswersForTest()
    {
        SendSaves();
        ProcessMode = ProcessModeEnum.Disabled;
        for (int i = 0; i < 60; i++)
        {
            while ((ENetConnection.EventType)(int)_host.Service()[0] == ENetConnection.EventType.Receive) _peer!.GetPacket();
            // The server's own process works meanwhile.
            await Task.Delay(10);
        }
        CutForTest();
    }
}
