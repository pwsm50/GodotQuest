namespace CampCheck.Net;

// Guild wars: both leaders have to want one, and both to end it early. While it lasts, the members may attack each other wherever
// they meet. docs/reference/player-killing.md.
internal sealed partial class GameServer
{
    private const int MostWarDays = 14, MostWars = 10;
    private const double WarOfferSeconds = 24 * 3600;

    /// <summary>What a leader has offered the leader of another guild. No days: peace.</summary>
    private readonly Dictionary<(string From, string To), (int Days, double Until)> _warOffers = new();
    /// <summary>Both ways round, so that asking whether two players are at war is quick.</summary>
    private readonly HashSet<(string, string)> _wars = [];

    private bool AtWar(Guest a, Guest b) => _wars.Count > 0 && Killing != PlayerKilling.Off && _wars.Contains((a.Look!.Guild, b.Look!.Guild));
    private bool IsAtWar(Guest guest) => _wars.Count > 0 && Killing != PlayerKilling.Off && guest.Look!.Guild != "" && _wars.Any(w => w.Item1 == guest.Look.Guild);
    private Guild? GuildCalled(string name) => _store.Guilds.FirstOrDefault(g => g.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

    /// <summary>Ends the wars whose time is over or whose other side is gone.</summary>
    private void SweepWars()
    {
        foreach (var late in _warOffers.Where(o => o.Value.Until < Now || GuildCalled(o.Key.From) == null || GuildCalled(o.Key.To) == null).Select(o => o.Key).ToList()) _warOffers.Remove(late);
        foreach (var guild in _store.Guilds.Where(g => g.Wars.Count > 0).ToList())
            foreach (var war in guild.Wars.ToList())
                if (GuildCalled(war.With) is not { } other) EndWar(guild, war.With, $"The war with {war.With} is over, because that guild is no more.");
                else if (war.Until <= Today || !other.Wars.Exists(w => w.With == guild.Name)) EndWar(guild, war.With, $"The war with {war.With} is over.");
        CountWars();
    }

    private void CountWars()
    {
        _wars.Clear();
        foreach (var guild in _store.Guilds) foreach (var war in guild.Wars) _wars.Add((guild.Name, war.With));
    }

    private void EndWar(Guild guild, string with, string line)
    {
        guild.Wars.RemoveAll(w => w.With == with);
        guild.Note(line);
        Tell(Present(guild), line);
        GuildChanged(guild);
    }

    /// <summary>The leader wants war or peace with another guild. It comes about once the other leader wants the same.</summary>
    /// <param name="days">How long the war lasts, or 0 for peace.</param>
    private string? ChangeWar(Guild guild, GuildMember me, string name, int days)
    {
        if (me.Rank != 0) return "Only the leader decides on war and peace.";
        bool war = days != 0;
        if (war && days is < 1 or > MostWarDays) return $"A guild war lasts 1 to {MostWarDays} days.";
        // With a single war there is no question which one is meant.
        if (!war && name == "" && guild.Wars.Count == 1) name = guild.Wars[0].With;
        if (name == "") return guild.Wars.Count == 0 ? "Your guild is at war with nobody." : "Name the guild: /guildpeace name of the guild";
        if (GuildCalled(name) is not { } other) return $"There is no guild called {name}.";
        if (other == guild) return "That is your own guild.";
        bool fighting = guild.Wars.Exists(w => w.With == other.Name);
        if (war && Killing == PlayerKilling.Off) return "On this server players fight each other in duels only, so there are no guild wars.";
        if (war && fighting) return $"You are at war with {other.Name} already.";
        if (!war && !fighting && !_warOffers.ContainsKey((guild.Name, other.Name)) && !_warOffers.ContainsKey((other.Name, guild.Name))) return $"You are not at war with {other.Name}.";
        if (war && guild.Wars.Count >= MostWars) return $"Your guild has {MostWars} wars already.";
        if (war && other.Wars.Count >= MostWars) return $"{other.Name} has {MostWars} wars already.";

        if (!war && !fighting)
        {
            // Nothing has begun yet: this takes a challenge back, or turns one down.
            bool own = _warOffers.Remove((guild.Name, other.Name));
            _warOffers.Remove((other.Name, guild.Name));
            Tell(Leaders(other), own ? $"{guild.Name} no longer wants a war." : $"{guild.Name} does not want a war.");
            return own ? $"You no longer challenge {other.Name}." : $"You turn down the war with {other.Name}.";
        }
        if (_warOffers.TryGetValue((other.Name, guild.Name), out var theirs) && theirs.Until > Now && theirs.Days == days)
        {
            ForgetOffers(guild.Name, other.Name);
            if (war)
            {
                long until = Today + days * 86400L;
                foreach (var (one, with) in new[] { (guild, other), (other, guild) })
                {
                    one.Wars.Add(new GuildWar { With = with.Name, Until = until });
                    string line = $"Your guild is at war with {with.Name} for {Lasting(until)}.";
                    one.Note($"War with {with.Name} for {Lasting(until)}.");
                    Tell(Present(one), $"{line} Its members can attack you, and you them.");
                    GuildChanged(one);
                }
            }
            else
            {
                EndWar(guild, other.Name, $"Your guild and {other.Name} have made peace.");
                EndWar(other, guild.Name, $"Your guild and {guild.Name} have made peace.");
            }
            CountWars();
            SweepRivals();
            Log($"The guilds {guild.Name} and {other.Name} {(war ? $"are at war for {Lasting(Today + days * 86400L)}" : "have made peace")}.");
            return null;
        }
        _warOffers[(guild.Name, other.Name)] = (days, Now + WarOfferSeconds);
        foreach (var leader in Leaders(other)) TellOffer(leader, guild.Name, days);
        string waits = Leaders(other).Any() ? "" : " Their leader is not online and will hear of it.";
        return war ? $"You challenge {other.Name} to a war of {Lasting(Today + days * 86400L)}. It begins when their leader does the same.{waits}"
            : $"You offer peace to {other.Name}. The war ends when their leader does the same.{waits}";
    }

    private IEnumerable<Guest> Leaders(Guild guild) => guild.Members.Where(m => m.Rank == 0).Select(m => GuestPlaying(m.Character)).OfType<Guest>();

    private void TellOffer(Guest leader, string from, int days)
        => Tell([leader], days == 0 ? $"{from} offers your guild peace. Type /guildpeace {from} to agree."
            : $"{from} challenges your guild to a war of {Lasting(Today + days * 86400L)}. Type /guildwar {days} {from} to accept, or /guildpeace {from} to turn it down.");

    private void ForgetOffers(string one, string other)
    {
        _warOffers.Remove((one, other));
        _warOffers.Remove((other, one));
    }

    /// <summary>For a member who arrives.</summary>
    private void TellWars(Guest guest, Guild guild)
    {
        foreach (var war in guild.Wars) Tell([guest], $"Your guild is at war with {war.With} for {Lasting(war.Until)}.");
        if (guest.Look!.Rank != 0) return;
        foreach (var (key, offer) in _warOffers.Where(o => o.Key.To == guild.Name && o.Value.Until > Now).ToList()) TellOffer(guest, key.From, offer.Days);
    }

    private static string WarsOf(Guild guild) => string.Join(", ", guild.Wars.Select(w => $"{w.With} for {Lasting(w.Until)}"));

    private static string Lasting(long until)
    {
        static string Count(long n, string what) => $"{n} {what}{(n == 1 ? "" : "s")}";
        long minutes = Math.Max(1, (until - Today + 59) / 60);
        long days = minutes / 1440, hours = minutes % 1440 / 60;
        return days > 0 ? Count(days, "day") + (hours > 0 ? $" and {Count(hours, "hour")}" : "") : hours > 0 ? Count(hours, "hour") : Count(minutes, "minute");
    }
}
