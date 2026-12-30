using CampCheck.Game.Content;
using Godot;

namespace CampCheck.Net;

// How fast players get health and mana back. The host decides on the settings page or with a command. Each game does the reckoning for its
// own player, because that is where the player's health and mana are. docs/reference/combat-movement.md.
internal sealed partial class GameServer
{
    private void SetRecovery(string arg)
    {
        string[] words = arg.ToLowerInvariant().Replace("%", "").Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var now = RecoveryRates.Current;
        RecoveryRates? wanted = null;
        if (words.Length is 2 or 3 && words[0] is "health" or "mana" && int.TryParse(words[^1], out int percent) && RecoveryRates.IsRate(0, percent))
        {
            int which = words[0] == "mana" ? 1 : 0;
            wanted = words.Length == 2 ? now.With(which, percent).With(which + 2, percent) : words[1] switch { "rest" => now.With(which, percent), "combat" => now.With(which + 2, percent), _ => null };
        }
        else if (words is ["normal"]) wanted = new(Experience: now.Experience);
        if (wanted != null) ChangeRecovery(wanted);
        else Print($"Use: recovery mana 300, recovery mana combat 200 or recovery health rest 500, from {RecoveryRates.Least} to {RecoveryRates.Most} percent. Without rest or combat both change. recovery normal sets all to 100.");
        Print(RecoveryRates.Current.Describe());
    }

    private void SetExperience(string arg)
    {
        if (int.TryParse(arg.Replace("%", "").Trim(), out int percent) && RecoveryRates.IsRate(RecoveryRates.ExperienceIndex, percent)) ChangeRecovery(RecoveryRates.Current with { Experience = percent });
        else Print($"Use: experience 200, from {RecoveryRates.LeastExperience} to {RecoveryRates.Most} percent. 100 is the usual.");
        Print($"Kills and quests give {RecoveryRates.Current.Experience}% experience.");
    }

    private void ChangeRecovery(RecoveryRates rates)
    {
        rates = rates.Clean();
        if (rates == RecoveryRates.Current) return;
        var (settings, before) = (_store.Settings, RecoveryRates.Current);
        settings.Experience = rates.Experience;
        (settings.HealthRecovery, settings.ManaRecovery, settings.HealthRecoveryInCombat, settings.ManaRecoveryInCombat) = (rates.Health, rates.Mana, rates.HealthFighting, rates.ManaFighting);
        _store.SaveSettings();
        RecoveryRates.Set(rates);
        foreach (var guest in _guests.Values.Where(g => g.Account != null)) Send(guest, Msg.Recovery, rates.Write);
        if (rates.Experience != before.Experience)
        {
            Tell(_guests.Values.Where(g => g.Playing), $"The host changed the experience rate. Kills and quests now give {rates.Experience}% experience.");
            Log($"Experience: {rates.Experience}%");
        }
        if (rates with { Experience = before.Experience } == before) return;
        Tell(_guests.Values.Where(g => g.Playing), "The host changed regeneration rates. " + rates.Describe());
        Log("Regeneration: " + rates.Describe());
    }
}
