using CampCheck.Game.Characters;
using CampCheck.Game.Social;
using CampCheck.Net;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck;

// What players show of themselves: being away, looking for a group, hiding, a last name. Also /played and /yell. docs/reference/social.md.
public partial class GameplaySession
{
    private const double AwayAnswerSeconds = 10;

    private Persona Persona => Character.Persona;
    private readonly Dictionary<string, double> _awayAnswered = new(StringComparer.OrdinalIgnoreCase);

    private void TickPersona(float dt)
    {
        Persona.Played += dt;
        Persona.Session += dt;
    }

    /// <summary>Turns a mark on or off, and tells the player which.</summary>
    private void Mark(PlayerMarks mark, string on, string off, bool? to = null)
    {
        bool set = to ?? !Persona.Has(mark);
        // Whoever hides everything does not show the guild, so only one of the two can be on.
        if (set && mark is PlayerMarks.Anonymous or PlayerMarks.Roleplaying) Persona.Marks &= ~(PlayerMarks.Anonymous | PlayerMarks.Roleplaying);
        Persona.Marks = set ? Persona.Marks | mark : Persona.Marks & ~mark;
        Say(ChatKind.System, set ? on : off);
        WorldChanged?.Invoke();
    }

    private void MarkCommand(string cmd, string arg)
    {
        bool? to = arg.ToLowerInvariant() switch { "on" => true, "off" => false, _ => null };
        switch (cmd)
        {
            case "/afk":
                // With words it is always on.
                if (arg != "" && to == null) to = true;
                Persona.AwayText = arg == "" || arg.Equals("on", StringComparison.OrdinalIgnoreCase) || to == false ? Persona.UsualAwayText : arg;
                _awayAnswered.Clear();
                Mark(PlayerMarks.Away, $"You are now away from the keyboard. Whoever sends you a tell reads: {Persona.AwayText}", "You are no longer away from the keyboard.", to);
                break;
            case "/lfg": Mark(PlayerMarks.Seeking, "You are now looking for a group. /who lfg lists everybody who is.", "You are no longer looking for a group.", to); break;
            case "/roleplay": case "/role": Mark(PlayerMarks.Roleplaying, "You are now roleplaying. /who shows others only your name and guild.", "You are no longer roleplaying.", to); break;
            default: Mark(PlayerMarks.Anonymous, "You are now anonymous. /who shows others only your name.", "You are no longer anonymous.", to); break;
        }
    }

    /// <summary>Whoever is away answers by themselves, but not to somebody who does the same.</summary>
    private void AnswerWhileAway(string from, string text)
    {
        if (!Persona.Has(PlayerMarks.Away) || text.StartsWith(Persona.AwayPrefix, StringComparison.Ordinal) || Online is not { } net) return;
        double now = Clock / 1000.0;
        if (_awayAnswered.TryGetValue(from, out double last) && now - last < AwayAnswerSeconds) return;
        _awayAnswered[from] = now;
        net.Say(ChatKind.Tell, from, Persona.AwayPrefix + Persona.AwayText);
    }

    private void SurnameCommand(string arg)
    {
        if (Persona.Surname != "") { Say(ChatKind.System, $"You are {FullName}. A last name is chosen only once."); return; }
        if (Character.Level < Persona.SurnameLevel) { Say(ChatKind.System, $"You can choose a last name at level {Persona.SurnameLevel}."); return; }
        string name = arg.Length > 0 ? char.ToUpperInvariant(arg[0]) + arg[1..] : "";
        if (!Persona.IsSurname(name)) { Say(ChatKind.System, $"Usage: /surname name. It has 3 to {Persona.SurnameLetters} letters, and you cannot change it later."); return; }
        Persona.Surname = name;
        Say(ChatKind.System, $"You are now known as {FullName}.");
        WorldChanged?.Invoke();
    }

    private string FullName => Persona.Surname == "" ? Character.Name : $"{Character.Name} {Persona.Surname}";

    private void PlayedCommand()
    {
        Say(ChatKind.System, $"Time played: {Persona.Span(Persona.Played)}, counted since {DateTimeOffset.FromUnixTimeSeconds(Persona.Since).LocalDateTime:MMMM d, yyyy}.");
        Say(ChatKind.System, $"This time: {Persona.Span(Persona.Session)}.");
    }

    private void Yell()
    {
        Say(ChatKind.Yell, "You yell for help.");
        Online?.Say(ChatKind.Yell, "", "help");
    }

    private void HearYell(string from)
    {
        string where = _peers.Values.FirstOrDefault(p => p.Look.Name == from) is { } peer ? Direction(At(peer.Actor)) : "";
        Say(ChatKind.Yell, $"{from} yells for help{(where == "" ? "" : $" from the {where}")}!");
    }

    /// <summary>Where something lies from the player, such as "northeast", or nothing in a zone without a map.</summary>
    private string Direction(Vector3 at)
    {
        string[] points = ["north", "northeast", "east", "southeast", "south", "southwest", "west", "northwest"];
        if (_mapper is not { } mapper || _world.Player is not { } player) return "";
        // The server's x grows to the west and its y to the north.
        Vector3 to = mapper.ToEq(at) - mapper.ToEq(player.GlobalPosition);
        return points[Mathf.PosMod(Mathf.RoundToInt(MathF.Atan2(-to.X, to.Y) / (MathF.Tau / 8f)), 8)];
    }

    /// <summary>One line of /who. Someone who hides comes without a level, as the server leaves it out.</summary>
    private static string WhoLine(PlayerLook look, string zone)
    {
        string name = (look.Marks.HasFlag(PlayerMarks.Away) ? "AFK " : "") + look.Name + (look.Surname == "" ? "" : " " + look.Surname);
        string about = look.Level == 0 ? look.Marks.HasFlag(PlayerMarks.Roleplaying) ? "roleplaying" : "anonymous"
            : $"{look.Level} {ClassicCharacterData.GetRace((RaceId)look.Race).Name} {ClassicCharacterData.GetClass((ClassId)look.Class).Name}";
        return $"{Net.Staff.Tag(look.Staff)}{name} · {about}{(zone == "" ? "" : $" · {ZoneNames.Of(zone)}")}{(look.Guild == "" ? "" : $" · <{look.Guild}>")}{(look.Marks.HasFlag(PlayerMarks.Seeking) ? " · LFG" : "")}";
    }

    /// <summary>Whether somebody fits what was asked: words that all have to be in their line, a level, or two for a range.</summary>
    private bool IsAskedFor(PlayerLook look, string zone, string[] words)
    {
        int[] levels = words.Select(w => int.TryParse(w, out int n) ? n : -1).Where(n => n >= 0).ToArray();
        if (levels.Length > 0 && (look.Level == 0 || look.Level < levels.Min() || look.Level > levels.Max())) return false;
        string line = WhoLine(look, zone);
        return words.All(w => int.TryParse(w, out _) || w.ToLowerInvariant() switch
        {
            "friend" or "friends" => SocialLists.Has(Social.Friends, look.Name),
            "gm" => look.Staff != 0,
            "lfg" => look.Marks.HasFlag(PlayerMarks.Seeking),
            "afk" => look.Marks.HasFlag(PlayerMarks.Away),
            _ => line.Contains(w, StringComparison.OrdinalIgnoreCase),
        });
    }
}
