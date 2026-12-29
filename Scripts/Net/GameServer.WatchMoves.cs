using CampCheck.Game.Characters;
using CampCheck.World;
using Godot;

namespace CampCheck.Net;

// Whether players get around as the game lets them. docs/reference/anti-cheat.md.
internal sealed partial class GameServer
{
    /// <summary>A jump shorter than this is a stumble of the connection. A longer one has to be explained.</summary>
    private const float JumpMeters = 12f;
    /// <summary>How long the word of the game may take that explains a jump. It goes another way than the positions and can be behind them.</summary>
    private const double GraceSeconds = 6;
    private const double WindowSeconds = 3, ClockWindow = 10, ClockGain = .5;
    private const int ClockWindows = 6, FastWindows = 3;
    /// <summary>Nothing runs faster, whatever carries it or is cast on it.</summary>
    internal const float TopSpeed = CharacterState.BaseRunSpeedMetersPerSecond * 3f;
    private const int MostLongJumps = 15;
    private const double LongJumpsSeconds = 600;

    /// <summary>What the server remembers of the way of one player. Starts anew in every zone.</summary>
    private sealed class Track
    {
        internal PlayerMove? Last;
        internal double WindowTime;
        internal float WindowPath;
        internal Vector3 WindowFrom;
        /// <summary>The fast stretch that they are on: how many windows, the slowest of them, and where it began.</summary>
        internal int Fast;
        internal float FastSpeed;
        internal Vector3 FastFrom;
        /// <summary>A stretch that no save has explained yet, and how many saves have come since.</summary>
        internal (float Speed, int Windows, Vector3 From, Vector3 To, int Saves)? Doubt;
        internal (Vector3 From, Vector3 To, double At, double Seconds)? Jump;
        internal double Announced = double.MinValue;
        internal (Vector3 To, double Until, double Again)? Back;
        internal double ClockAt, ClockLeast = double.MaxValue, ClockBefore = double.MaxValue, ClockFirst;
        internal int ClockFalls;
    }

    private static Vector3 At(PlayerMove m) => new(m.X, m.Y, m.Z);
    private static float Flat(Vector3 a, Vector3 b) => new Vector2(a.X - b.X, a.Z - b.Z).Length();

    /// <summary>Whether the server takes this position for true. It does not while a player whom it has put back is still somewhere else.</summary>
    private bool Believes(Guest guest, PlayerMove move)
    {
        if (!Watches(guest)) { guest.Track.Last = null; return true; }
        var track = guest.Track;
        WatchClock(guest, track, move);
        if (track.Back is { } back)
        {
            // Whoever dies or lands somewhere by the rules of the game is let go.
            if (move.Boat == 0 && move.State != (byte)AvatarAnimState.Death && Flat(At(move), back.To) > JumpMeters && Now < back.Until)
            {
                if (Now >= back.Again) { track.Back = back with { Again = Now + 2 }; SendBack(guest, back.To); }
                return false;
            }
            Forget(track);
        }
        if (track.Last is { } last && move.Time > last.Time && last.Boat == 0 && move.Boat == 0 && move.State != (byte)AvatarAnimState.Death && last.State != (byte)AvatarAnimState.Death)
        {
            double seconds = (move.Time - last.Time) / 1000.0;
            float way = Flat(At(last), At(move));
            if (way > JumpMeters + seconds * TopSpeed * 1.25)
            {
                if (track.Jump == null && Now - track.Announced > GraceSeconds) track.Jump = (At(last), At(move), Now, seconds);
                StartWindow(track, At(move));
            }
            else
            {
                track.WindowTime += seconds;
                track.WindowPath += way;
                if (track.WindowTime >= WindowSeconds) CloseWindow(guest, track, At(move));
            }
        }
        else if (track.Last is { } before && move.Time <= before.Time) return true; // It was overtaken on the way.
        else StartWindow(track, At(move));
        track.Last = move;
        return true;
    }

    private static void StartWindow(Track track, Vector3 at) => (track.WindowTime, track.WindowPath, track.WindowFrom) = (0, 0, at);

    private static void Forget(Track track)
    {
        (track.Last, track.Jump, track.Back, track.Fast) = (null, null, null, 0);
        StartWindow(track, default);
    }

    private void CloseWindow(Guest guest, Track track, Vector3 at)
    {
        float speed = (float)(track.WindowPath / track.WindowTime);
        bool fast = speed > MostSpeed(guest) * 1.25f + .5f;
        if (!fast)
        {
            EndStretch(track, at);
            StartWindow(track, at);
            return;
        }
        if (track.Fast == 0) (track.FastFrom, track.FastSpeed) = (track.WindowFrom, speed);
        track.Fast++;
        track.FastSpeed = Math.Min(track.FastSpeed, speed);
        StartWindow(track, at);
        // No save has to explain what is beyond everything there is.
        if (track.Fast < FastWindows || track.FastSpeed <= TopSpeed * 1.25f) return;
        var from = track.FastFrom;
        string text = $"Ran at {track.FastSpeed:0.0} m/s or more for {track.Fast * WindowSeconds:0} seconds, from {Spot(from)} to {Spot(at)}. Nobody can run faster than {TopSpeed:0.0} m/s.";
        track.Fast = 0;
        Suspect(guest, CheatKind.Speed, CheatGrade.Certain, text, Prevents);
        if (Prevents) PutBack(guest, from);
    }

    private static void EndStretch(Track track, Vector3 at)
    {
        if (track.Fast >= FastWindows && (track.Doubt == null || track.Doubt.Value.Windows < track.Fast)) track.Doubt = (track.FastSpeed, track.Fast, track.FastFrom, at, 0);
        track.Fast = 0;
    }

    /// <summary>What the last saves let them run at. Somebody near may have a song or a spell for them that no save has seen, so a bard, or whoever has all songs from the debug tools, counts for all around.</summary>
    private float MostSpeed(Guest guest)
    {
        var record = RecordOf(guest);
        if (record.Speeds.Count == 0 || guest.Look!.Class == (byte)ClassId.Bard || IsGifted(guest) || InZone(guest).Concat(_bots.Values.Where(b => b.Playing && b.Zone == guest.Zone)).Any(g => g.Look!.Class == (byte)ClassId.Bard || IsGifted(g))) return TopSpeed;
        return record.Speeds.Max();
    }

    /// <summary>A save has come. If two of them do not explain the speed either, the host hears of it.</summary>
    private void JudgeSpeed(Guest guest)
    {
        var track = guest.Track;
        if (track.Doubt is not { } doubt) return;
        float most = MostSpeed(guest);
        if (doubt.Speed <= most * 1.25f + .5f) { track.Doubt = null; return; }
        if (doubt.Saves < 1) { track.Doubt = doubt with { Saves = doubt.Saves + 1 }; return; }
        track.Doubt = null;
        // Half a minute is longer than any song that a save could have missed.
        Suspect(guest, CheatKind.Speed, doubt.Windows * WindowSeconds >= 30 ? CheatGrade.Likely : CheatGrade.Unclear,
            $"Ran at {doubt.Speed:0.0} m/s or more for {doubt.Windows * WindowSeconds:0} seconds, from {Spot(doubt.From)} to {Spot(doubt.To)}. The gear, spells and abilities in the saves around it allow {most:0.0} m/s.", false);
    }

    private void HearJump(Guest guest, Vector3 to, string why)
    {
        if (guest.Look == null) return;
        var track = guest.Track;
        track.Announced = Now;
        // It explains only a jump that ends there. Whoever jumps to a place without ground is soon rescued by the game, and that says nothing about the jump.
        if (track.Jump is { } jump && Flat(jump.To, to) <= JumpMeters * 2) track.Jump = null;
        if (!Watches(guest)) return;
        Remember(guest, $"moved to {Spot(to)} by {why}");
        // The answer to the server's own order says nothing new.
        if (track.Back is { } back) { if (Flat(to, back.To) > JumpMeters && why != "Rescue") track.Back = null; return; }
        if (track.Last is not { } last || Flat(At(last), to) < 60) return;
        var record = RecordOf(guest);
        record.LongJumps.RemoveAll(at => Now - at > LongJumpsSeconds);
        record.LongJumps.Add(Now);
        if (record.LongJumps.Count <= MostLongJumps) return;
        record.LongJumps.Clear();
        Suspect(guest, CheatKind.Teleport, CheatGrade.Unclear, $"The game said {MostLongJumps + 1} times within {LongJumpsSeconds / 60:0} minutes that something had moved the player far away, last to {Spot(to)} by {why}.", false);
    }

    /// <summary>Once a second: jumps that nothing has explained in time.</summary>
    private void SweepMoves()
    {
        foreach (var guest in _guests.Values.Where(g => g is { Playing: true, Body: null } && g.Track.Jump is { } j && Now - j.At > GraceSeconds).ToList())
        {
            var jump = guest.Track.Jump!.Value;
            guest.Track.Jump = null;
            if (!Watches(guest)) continue;
            Suspect(guest, CheatKind.Teleport, CheatGrade.Likely, $"Was suddenly {Flat(jump.From, jump.To):0} m away, {jump.Seconds:0.0} seconds after the position before: from {Spot(jump.From)} to {Spot(jump.To)}. The game did not say what had moved the player.", Prevents);
            if (Prevents) PutBack(guest, jump.From);
        }
    }

    private void PutBack(Guest guest, Vector3 to)
    {
        guest.Track.Back = (to, Now + 60, Now + 2);
        if (guest.Move is { } move)
        {
            guest.Move = move with { X = to.X, Y = to.Y, Z = to.Z };
            guest.Moved = true;
            if (_zones.TryGetValue(guest.Zone, out var zone)) zone.Move(guest.Id, guest.Move.Value);
        }
        SendBack(guest, to);
    }

    private void SendBack(Guest guest, Vector3 to) => Send(guest, Msg.PutBack, w => { w.Write(to.X); w.Write(to.Y); w.Write(to.Z); });

    /// <summary>
    /// Every position carries the time of the game that sent it. A slow connection makes it come late, so the shortest delay of a while is looked at. When that
    /// gets shorter again and again, the game's time runs ahead.
    /// </summary>
    private void WatchClock(Guest guest, Track track, PlayerMove move)
    {
        double delay = Now - move.Time / 1000.0;
        if (track.ClockAt == 0) track.ClockAt = Now;
        track.ClockLeast = Math.Min(track.ClockLeast, delay);
        if (Now - track.ClockAt < ClockWindow) return;
        bool falls = track.ClockBefore != double.MaxValue && track.ClockBefore - track.ClockLeast >= ClockGain * (Now - track.ClockAt) / ClockWindow;
        if (!falls) (track.ClockFalls, track.ClockFirst) = (0, track.ClockLeast);
        else if (++track.ClockFalls >= ClockWindows)
        {
            double gained = track.ClockFirst - track.ClockLeast, passed = track.ClockFalls * ClockWindow;
            Suspect(guest, CheatKind.Clock, CheatGrade.Certain, $"The game's clock gained {gained:0.0} seconds on the server's in about {passed:0} seconds, so the game runs {1 + gained / passed:0.00} times as fast as it should.", false);
            (track.ClockFalls, track.ClockFirst) = (0, track.ClockLeast);
        }
        (track.ClockBefore, track.ClockLeast, track.ClockAt) = (track.ClockLeast, double.MaxValue, Now);
    }

    private static string Spot(Vector3 at) => $"{at.X:0}, {at.Y:0}, {at.Z:0}";
}
