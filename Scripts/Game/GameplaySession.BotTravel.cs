using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Shared;
using CampCheck.World;
using Godot;

namespace CampCheck;

/// <summary>A test player on the way to another zone. Nothing in it belongs to the zone they leave.</summary>
internal sealed record Fellow(CharacterDraft Draft, GearTier Gear, int Level, int Hp, int Mana, int Endurance, IReadOnlyList<ActiveEffect> Effects);

/// <param name="Group">The names of the player's group in order, its leader first. Empty on a server, which knows by itself.</param>
internal sealed record Fellows(IReadOnlyList<Fellow> All, IReadOnlyList<string> Group, bool Hold)
{
    /// <summary>In a private world: the names in each group of the player's raid, or null outside of one.</summary>
    internal IReadOnlyList<IReadOnlyList<string>>? Raid { get; init; }
    internal RaidLoot Mode { get; init; }
}

// Group travel spells take the player's test players along. Every zone has a GameplaySession of its own, so the old one writes
// down who comes, and the app hands that to the new one. See docs/reference/test-players.md.
public partial class GameplaySession
{
    /// <summary>A spell reaches everyone in the same moment, but over a network that moment has a length.</summary>
    private const double SameSpellSeconds = 5;
    /// <summary>Whoever could not be brought by then has lost the way.</summary>
    private const float FellowSeconds = 60f;

    private readonly List<(Fellow Who, SpellDestination Place, double At)> _boundAway = new();
    private double _leftAt = double.NegativeInfinity;
    private (Fellows Who, float Left, bool Asked)? _following;

    private static double RealSeconds => Time.GetTicksMsec() / 1000.0;

    /// <summary>A travel spell has reached one of the player's test players.</summary>
    /// <param name="elsewhere">Into a private copy or out of one, so to another place although the zone is the same.</param>
    private void SendAway(TestPlayer bot, SpellDestination place, bool elsewhere = false)
    {
        if (!bot.Up) return;
        if (!elsewhere && StaysHere(place.Zone))
        {
            if (LandingHere(place) is { } spot) Bring(bot, spot.At, spot.Yaw);
            return;
        }
        var state = bot.State;
        if (TooLowFor(place.Zone, state.Level) != null) { Say(UI.ChatKind.System, $"{state.Name} is too low for {ZoneExits.NameOf(EqAssetsIndex.CleanKey(ZoneCopy.CodeOf(place.Zone)))} and stays behind."); return; }
        // What their gear and their class give comes back by itself.
        var effects = state.ActiveEffects.Where(e => SpellStacking.TakesPlace(e) && !CharacterState.StaysBehind(e)).Select(e => e.Clone()).ToList();
        _boundAway.RemoveAll(b => b.Who.Draft.Name == state.Name);
        _boundAway.Add((new Fellow(state.Draft.Clone(), bot.Gear, state.Level, state.Hp, state.Mana, state.Endurance, effects), place, RealSeconds));
    }

    /// <summary>The test players whom the spell that took the player to this place took as well, or null.</summary>
    internal Fellows? FellowsTo(SpellDestination? place)
    {
        var all = _boundAway.Where(b => b.Place == place && Math.Abs(b.At - _leftAt) < SameSpellSeconds).Select(b => b.Who).ToList();
        if (all.Count == 0) return null;
        return new(all, Online != null || Parties.InRaid(Character) ? [] : Parties.Own?.Members.Select(m => m.Name).ToList() ?? [], _botsHold)
        {
            Raid = Online == null && Parties.RaidLeader == Character ? Parties.Groups.Select(g => g.Members.Select(m => m.Name).ToList()).ToList() : null, Mode = Parties.Mode,
        };
    }

    /// <summary>They arrive as soon as the player stands here and the zone is ready.</summary>
    internal void Expect(Fellows? fellows)
    {
        if (fellows != null) _following = (fellows, FellowSeconds, false);
    }

    private void TickFellows(float dt)
    {
        if (_following is not { } on || Entering) return;
        if ((on.Left -= dt) <= 0f) { _following = null; return; }
        _following = on;
        if (on.Asked || Online != null && (!_zoneKnown || IsShared && !HasCreatures) || BotHome() is not { } home || !float.IsFinite(home.Y)) return;
        // Whoever finds no room in a private copy has stayed behind.
        if (BotRoom < on.Who.All.Count)
        {
            Say(UI.ChatKind.System, $"{RaidCopies.NoRoom(_world.Gate!)} {on.Who.All.Count - BotRoom} of your test players stay behind.");
            if (BotRoom == 0) { _following = null; return; }
            on = on with { Who = on.Who with { All = on.Who.All.Take(BotRoom).ToList() } };
        }
        if (Online == null) { BringFellows(on.Who, null); return; }
        if (_botsAsked != null) return;
        _following = on with { Asked = true };
        AskForBots(on.Who.All.Count, granted => BringFellows(on.Who, granted), on.Who.All.Select(f => f.Draft.Name).ToList());
    }

    private void BringFellows(Fellows fellows, IReadOnlyList<(ushort Id, string Name)>? granted)
    {
        _following = null;
        if (BotHome() is not { } home) return;
        for (int i = 0; i < fellows.All.Count; i++)
        {
            var fellow = fellows.All[i];
            // Somebody else may have the name by now.
            if (granted != null) fellow.Draft.Name = granted[i].Name;
            var state = SpawnBot(home, fellow.Draft, fellow.Gear, fellow.Level, granted?[i].Id ?? 0);
            foreach (var effect in fellow.Effects) state.AddEffect(effect);
            state.SetHp(fellow.Hp);
            state.RestoreMana(fellow.Mana - state.Mana);
            state.RestoreEndurance(fellow.Endurance - state.Endurance);
        }
        if (granted != null) AnnounceBots(granted.Count);
        _botsHold = fellows.Hold;
        _bandsChanged = true;
        // A server puts them back into the group itself.
        if (Online == null && fellows.Raid != null) RegroupRaid(fellows.Raid, fellows.Mode);
        else if (Online == null) Regroup(fellows.Group);
        Say(UI.ChatKind.System, $"{string.Join(", ", fellows.All.Select(f => f.Draft.Name))} came along.");
    }

    /// <summary>The player leads a raid of test players, which is the same in the next zone.</summary>
    private void RegroupRaid(IReadOnlyList<IReadOnlyList<string>> groups, RaidLoot mode)
    {
        if (Parties.Own != null || Parties.RaidLeader != null) return;
        List<CharacterState> People(IReadOnlyList<string> names) => names.Select(n => n == Character.Name ? Character : _bots.Find(b => b.State.Name == n)?.State).OfType<CharacterState>().ToList();
        var made = Enumerable.Range(0, PartyRoster.RaidGroups).Select(i => i < groups.Count ? People(groups[i]) : []).ToList();
        if (made.All(g => !g.Contains(Character)) || made.Sum(g => g.Count) < 2) return;
        Parties.Mirror([], [], made, [], Character, mode, 100);
    }

    private void Regroup(IReadOnlyList<string> names)
    {
        var members = names.Select(n => n == Character.Name ? Character : _bots.Find(b => b.State.Name == n)?.State).OfType<CharacterState>().ToList();
        if (members.Count < 2 || Parties.Own != null) return;
        Parties.Quiet = true;
        foreach (var member in members.Skip(1)) Parties.Invite(members[0], member);
        Parties.Quiet = false;
    }
}
