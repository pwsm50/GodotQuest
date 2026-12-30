namespace CampCheck.Game.Combat;

// Between 0 and -10 health a character lies on the ground and can do nothing, but is alive: a friend can heal or bandage
// them, or their health comes back by itself. See docs/reference/experience-and-death.md for the sources.
public sealed partial class CombatEngine
{
    private bool _out;
    /// <summary>Notices when the character falls unconscious, and when they come to.</summary>
    private void WatchConsciousness()
    {
        bool now = _player.IsUnconscious;
        if (now == _out) return;
        _out = now;
        if (!now)
        {
            if (_player.IsAlive) Message?.Invoke("You regain consciousness.");
            return;
        }
        Message?.Invoke("You have been knocked unconscious!");
        Dismount();
        StandUp();
        // Auto-attack stays as the player had it, and waits until they get up.
        HoldSwings();
        if (_casting != null) InterruptCast("Your spell is interrupted.");
        StopSong();
        EndShield();
    }
}
