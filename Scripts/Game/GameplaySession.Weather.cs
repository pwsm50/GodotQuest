using System.Globalization;
using System.Text.RegularExpressions;
using CampCheck.Game;
using CampCheck.UI;
using CampCheck.Game.Content;

namespace CampCheck;

public partial class GameplaySession
{
    [GeneratedRegex(@"^(\d{1,2})(?::(\d\d))?\s*(am|pm)?$", RegexOptions.IgnoreCase)]
    private static partial Regex HourText();

    /// <summary>Reads "9 pm", "21:30" or "6" as hours of the day.</summary>
    internal static double? ParseHour(string text)
    {
        var m = HourText().Match(text.Trim());
        if (!m.Success) return null;
        int hour = int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture), minute = m.Groups[2].Success ? int.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture) : 0;
        if (m.Groups[3].Success)
        {
            if (hour is < 1 or > 12) return null;
            hour = hour % 12 + (m.Groups[3].Value.Equals("pm", StringComparison.OrdinalIgnoreCase) ? 12 : 0);
        }
        return hour < 24 && minute < 60 ? hour + minute / 60d : null;
    }

    private void TimeCommand(string text)
    {
        if (text.Length > 0)
        {
            if (Online != null) { Say(ChatKind.System, "The server keeps the time."); return; }
            if (!Escape.DebugEnabled) { Say(ChatKind.System, "Enable Debug Mode in the Escape menu to set the hour."); return; }
            if (ParseHour(text) is not { } hour) { Say(ChatKind.System, "Usage: /time 9 pm"); return; }
            GameClock.SkipTo(hour);
        }
        Say(ChatKind.System, $"It is {GameClock.Describe()} in Norrath · Local time {DateTime.Now:t}");
        if (_world.Sky.Mood.Hour != null) Say(ChatKind.System, $"The light in {_world.Meta.ZoneName} never changes.");
    }

    private void WeatherCommand(string text)
    {
        string zone = _world.ZoneCode;
        if (text.Length > 0)
        {
            if (Online != null) { Say(ChatKind.System, "The weather is the same for everyone on a server."); return; }
            if (!Escape.DebugEnabled) { Say(ChatKind.System, "Enable Debug Mode in the Escape menu to change the weather."); return; }
            string[] words = text.ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            int force = words.Length > 1 && int.TryParse(words[1], out int f) ? f : 2;
            switch (words[0])
            {
                case "rain": Weather.Force(zone, Falling.Rain, force); break;
                case "storm" when _world.Sky.Mood.Storm != StormKind.None: Weather.Force(zone, _world.Sky.Mood.Storm); break;
                case "storm": case "thunderstorm": case "thunder": Weather.Force(zone, StormKind.Thunder); break;
                case "blizzard": Weather.Force(zone, StormKind.Blizzard); break;
                case "dust": case "duststorm": Weather.Force(zone, StormKind.Dust); break;
                case "snow": Weather.Force(zone, Falling.Snow, force); break;
                case "clear": case "dry": Weather.Force(zone, Falling.Dry, 1); break;
                case "auto": Weather.Release(zone); break;
                default: Say(ChatKind.System, "Usage: /weather rain or snow [1-3], storm, blizzard, thunderstorm, dust, clear or auto"); return;
            }
        }
        if (_world.Sky.Mood.Indoors) { Say(ChatKind.System, "There is no weather in here."); return; }
        var now = Weather.At(_world.Sky.WeatherArea);
        string much = now.Force switch { < 1.5f => "light ", > 2.5f => "heavy ", _ => "" };
        string what = now.Rage > 0f ? now.Kind switch { Falling.Snow => "a blizzard", Falling.Dust => "a dust storm", _ => "a thunderstorm" } : now.Kind == Falling.Dry ? "dry" : much + now.Kind.ToString().ToLowerInvariant();
        Say(ChatKind.System, $"Weather: {what}{(Weather.IsForced(zone) ? ", set by hand (/weather auto undoes it)" : "")}");
    }
}
