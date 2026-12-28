using CampCheck.Game;
using Godot;

namespace CampCheck.Net;

// The game's own part against cheating. It vouches for itself and tells the server what it notices. A changed game can keep quiet about all of
// this, so the server also watches by itself. docs/reference/anti-cheat.md.
internal sealed partial class OnlineClient
{
    internal const int MostSign = 300;

    /// <summary>The server does not believe where the player is.</summary>
    internal event Action<Vector3>? PutBack;
    private bool _vouched;
    /// <summary>For the checks: as a changed game that says nothing about itself.</summary>
    internal static bool SilentForTest;
    private readonly bool _silent = SilentForTest;
    private readonly List<(string Kind, string Value)>? _made = Traits.ForTest;

    private void TickWatch()
    {
        if (_silent || Id == 0) return;
        if (!_vouched)
        {
            _vouched = true;
            Send(Msg.Vouch, w =>
            {
                w.Write(OwnProcess.Copy.Value);
                w.Write(OS.GetName());
                var own = _made ?? Traits.Own(World);
                w.Write((byte)own.Count);
                foreach (var (kind, value) in own) { w.Write(kind); w.Write(value); }
            });
        }
        OwnProcess.Watch();
        while (Tampering.Take(out var sign))
            Send(Msg.Tampered, w => { w.Write(sign.Kind); w.Write(Cut(sign.What, 60)); w.Write(Cut(sign.Detail, MostSign)); w.Write(sign.Times); });
    }

    private static string Cut(string text, int most) => text.Length > most ? text[..most] : text;

    internal void Jump(Vector3 to, string why) => Send(Msg.Jumped, w => { w.Write(to.X); w.Write(to.Y); w.Write(to.Z); w.Write(Cut(why, 60)); });
    internal void AskReports(string words) => Send(Msg.Reports, w => w.Write(Cut(words, 200)));
}
