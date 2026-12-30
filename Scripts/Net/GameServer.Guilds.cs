namespace CampCheck.Net;

// Guilds: who is in which, and what each rank may do, is the server's to say. Whatever a game shows or sends, every wish is
// checked here against the permissions of who asks. docs/reference/online.md.
internal sealed partial class GameServer
{
    private const double GuildNewsSeconds = .4;
    private const int RemindSeconds = 15 * 60, KeepEventSeconds = 24 * 3600, EventSoonSeconds = 24 * 3600;

    /// <summary>By character. Someone may change zones before they answer.</summary>
    private readonly Dictionary<string, (string Guild, string From, double Until)> _guildOffers = new();
    /// <summary>Guilds that look different now to those who have their window open.</summary>
    private readonly HashSet<Guild> _guildNews = [];
    private double _nextGuildNews;

    private static long Today => DateTimeOffset.UtcNow.ToUnixTimeSeconds();
    private Guest? GuestNamed(string name) => _guests.Values.FirstOrDefault(g => g.Playing && g.Look!.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
    private Guest? GuestPlaying(string character) => _guests.Values.FirstOrDefault(g => g.Playing && g.Character == character);
    private IEnumerable<Guest> Present(Guild guild) => guild.Members.Select(m => GuestPlaying(m.Character)).OfType<Guest>();
    private static GuildMay MayOf(Guild guild, string character) => guild.Members.Find(m => m.Character == character) is { } m ? guild.MayOf(m.Rank) : GuildMay.None;

    /// <summary>The look that a game sent, with the guild that the server knows of, and only a last name that is one.</summary>
    private PlayerLook Titled(string character, PlayerLook look)
    {
        var guild = _store.GuildOf(character);
        return look with { Surname = Game.Social.Persona.IsSurname(look.Surname) ? look.Surname : "", Staff = StaffMark(character), Guild = guild?.Name ?? "", Rank = (byte)(guild?.Members.Find(m => m.Character == character)?.Rank ?? 0) };
    }

    /// <summary>Someone comes into a zone.</summary>
    private void JoinGuild(Guest guest, bool arrives)
    {
        if (_store.GuildOf(guest.Character) is { } guild)
        {
            NoteMember(guest);
            _guildNews.Add(guild);
            if (arrives) Greet(guest, guild);
        }
        TellGuild(guest);
        OfferGuild(guest);
        // A new zone has new windows, which know nothing yet.
        (guest.WatchesDkp, guest.WatchesAwards) = (null, false);
        TellLots(guest);
    }

    /// <summary>The message of the day and what is planned for the next day.</summary>
    private void Greet(Guest guest, Guild guild)
    {
        if (guild.Motto != "") Tell([guest], $"Guild message of the day: {guild.Motto}");
        foreach (var e in guild.Events.Where(e => e.End > Today && e.Start < Today + EventSoonSeconds).OrderBy(e => e.Start))
            Send(guest, Msg.GuildSoon, w => { w.Write(e.Title); w.Write(e.Place); w.Write(e.Start); });
        TellWars(guest, guild);
    }

    /// <summary>Someone has left the world.</summary>
    private void PartGuild(string character)
    {
        if (_store.GuildOf(character) is not { } guild) return;
        guild.Members.Find(m => m.Character == character)!.Seen = Today;
        GuildChanged(guild);
    }

    /// <summary>Keeps what the list of members shows of them up to date.</summary>
    private void NoteMember(Guest guest)
    {
        if (guest.Look is not { } look || _store.GuildOf(guest.Character) is not { } guild) return;
        var member = guild.Members.Find(m => m.Character == guest.Character)!;
        if (member.Name == look.Name && member.Level == look.Level && member.Class == look.Class) return;
        (member.Name, member.Level, member.Class) = (look.Name, look.Level, look.Class);
        GuildChanged(guild);
    }

    /// <summary>Saves it, and soon shows it to those who are looking.</summary>
    private void GuildChanged(Guild guild)
    {
        _store.SaveGuilds();
        _guildNews.Add(guild);
        _dkpNews.Add(guild);
    }

    private void SendGuildNews(double now)
    {
        if (now < _nextGuildNews) return;
        _nextGuildNews = now + GuildNewsSeconds;
        foreach (var guild in _guildNews)
            foreach (var guest in Present(guild).Where(g => g.WatchesGuild)) ShowGuild(guest, guild);
        _guildNews.Clear();
    }

    private void ShowGuild(Guest guest, Guild guild)
        => Send(guest, Msg.GuildList, w => GuildView.Write(w, guild, MayOf(guild, guest.Character).HasFlag(GuildMay.OfficerNotes), c => GuestPlaying(c) is { } member && Sees(guest, member) ? member.Zone : ""));

    /// <summary>Tells their game which guild they are in and what they may do there.</summary>
    private void TellGuild(Guest guest)
    {
        var guild = _store.GuildOf(guest.Character);
        Send(guest, Msg.Guild, w =>
        {
            w.Write(guest.Look!.Guild); w.Write(guest.Look.Rank);
            w.Write(guild?.Ranks[guest.Look.Rank].Name ?? ""); w.Write((uint)(guild == null ? GuildMay.None : guild.MayOf(guest.Look.Rank) | (KeepsDkp(guild, guest.Character) ? GuildMay.Dkp : GuildMay.None)));
        });
    }

    /// <summary>Shows a guild or rank that has changed to everybody who sees them.</summary>
    private void Retitle(IEnumerable<string> characters)
    {
        foreach (string character in characters.ToList())
        {
            if (GuestPlaying(character) is not { } guest) continue;
            var was = guest.Look!;
            guest.Look = Titled(character, was);
            TellGuild(guest);
            if (guest.Look != was) foreach (var other in Near(guest)) Show(other, guest);
        }
    }

    private static string Short(string text, int most)
    {
        text = Plainly(text).Trim();
        return text.Length > most ? text[..most].TrimEnd() : text;
    }

    private void HandleGuild(Guest guest, Msg kind, BinaryReader r)
    {
        if (guest.Look is not { } look) return;
        if (kind == Msg.GuildAnswer) { AnswerGuild(guest, r.ReadBoolean()); return; }
        if (kind != Msg.GuildAsk) throw new InvalidDataException("That is nothing a guild can do.");
        var act = (GuildAct)r.ReadByte();
        string text = Short(r.ReadShort(Wire.MaxChat), Wire.MaxChat);
        // Apart from other talk, so that the window can show it too.
        void Answer(string line) => Send(guest, Msg.GuildWord, w => w.Write(line));
        var guild = _store.GuildOf(guest.Character);
        var me = guild?.Members.Find(m => m.Character == guest.Character);

        switch (act)
        {
            case GuildAct.Watch:
                guest.WatchesGuild = text != "";
                if (guest.WatchesGuild && guild != null) ShowGuild(guest, guild);
                return;
            case GuildAct.Status:
                if (GuestNamed(text) is not { } asked || !Sees(guest, asked)) Answer($"{text} is not online.");
                else Answer(asked.Look!.Guild == "" ? $"{asked.Look.Name} is not in a guild." : $"{asked.Look.Name} is in {asked.Look.Guild}, with the rank {_store.GuildOf(asked.Character)!.Ranks[asked.Look.Rank].Name}.");
                if (GuestNamed(text) is { } member && Sees(guest, member) && _store.GuildOf(member.Character) is { Wars.Count: > 0 } fights) Answer($"{fights.Name} is at war with {WarsOf(fights)}.");
                return;
            case GuildAct.Create:
                string? wrong = guild != null ? $"You are already in {guild.Name}." : !_store.Knows(guest.Character) ? "Your character has not been saved yet. Try again in a moment." : _store.Found(text, Member(guest));
                if (wrong != null) { Answer(wrong); return; }
                _guildOffers.Remove(guest.Character);
                Log($"{look.Name} founds the guild {text}.");
                Answer($"You have founded the guild {text}. Invite others in the guild window or with /guildinvite.");
                _guildNews.Add(_store.GuildOf(guest.Character)!);
                Retitle([guest.Character]);
                return;
        }
        if (guild == null || me == null) { Answer("You are not in a guild."); return; }
        if (act == GuildAct.List) { ShowGuild(guest, guild); return; }
        if (ActInGuild(guest, guild, me, act, text, r) is { } problem) Answer(problem);
    }

    /// <summary>Does what a member wants, or says why not.</summary>
    private string? ActInGuild(Guest guest, Guild guild, GuildMember me, GuildAct act, string text, BinaryReader r)
    {
        void All(string line) => Tell(Present(guild), line);
        void Did(string line) { guild.Note(line); GuildChanged(guild); }
        bool May(GuildMay what) => guild.MayOf(me.Rank).HasFlag(what);
        bool leads = me.Rank == 0;
        switch (act)
        {
            case GuildAct.Dkp: return ActOnDkp(guest, guild, me, text, r);
            case GuildAct.Invite:
                if (!May(GuildMay.Invite)) return "Your rank may not invite.";
                if (GuestNamed(text) is not { } other || !Sees(guest, other)) return $"{text} is not online.";
                if (other == guest) return "You cannot invite yourself.";
                if (other.Look!.Guild != "") return $"{other.Look.Name} is already in {(other.Look.Guild == guild.Name ? "your guild" : "a guild")}.";
                if (guild.Members.Count >= Guild.MostMembers) return "Your guild is full.";
                if (_guildOffers.TryGetValue(other.Character, out var pending) && pending.Until > Now && pending.Guild != guild.Name) return $"{other.Look.Name} is thinking about another guild.";
                _guildOffers[other.Character] = (guild.Name, me.Name, Now + OfferSeconds);
                OfferGuild(other);
                return $"You invite {other.Look.Name} to {guild.Name}.";
            case GuildAct.Motto:
                if (text == "") return guild.Motto == "" ? "Your guild has no message of the day." : $"Guild message of the day: {guild.Motto}";
                if (!May(GuildMay.Motto)) return "Your rank may not change the message of the day.";
                if (MuteText(guest) is { } muted) return muted;
                // A dash takes it away.
                guild.Motto = text == "-" ? "" : Short(text, Guild.MostMotto);
                All(guild.Motto == "" ? $"{me.Name} clears the guild message of the day." : $"{me.Name} sets the guild message of the day: {guild.Motto}");
                Did($"{me.Name} changed the message of the day.");
                return null;
            case GuildAct.Delete:
                if (!leads) return "Only the leader can end the guild.";
                // Its name has to be given, so that nobody does this by accident.
                if (!text.Equals(guild.Name, StringComparison.OrdinalIgnoreCase)) return $"This ends the guild for all {guild.Members.Count} members. Type /guilddelete {guild.Name} to do it.";
                All($"{me.Name} has ended the guild {guild.Name}.");
                _store.Disband(guild);
                FreeGuildCopies(guild);
                Log($"{me.Name} ends the guild {guild.Name}.");
                foreach (string character in _guildOffers.Where(o => o.Value.Guild == guild.Name).Select(o => o.Key).ToList()) WithdrawGuild(character);
                Retitle(guild.Members.Select(m => m.Character));
                return null;
            case GuildAct.War or GuildAct.Peace:
                int days = act == GuildAct.War ? r.ReadByte() : 0;
                if (act == GuildAct.War && text == "") return guild.Wars.Count == 0 ? "Your guild is at war with nobody." : $"Your guild is at war with {WarsOf(guild)}.";
                // No days at all would mean peace.
                return ChangeWar(guild, me, text, act == GuildAct.War && days == 0 ? 255 : days);
            case GuildAct.EditRank or GuildAct.AddRank or GuildAct.DropRank: return ChangeRanks(guild, me, act, text, r);
            case GuildAct.Event or GuildAct.DropEvent or GuildAct.Reply: return ChangeEvents(guild, me, act, text, r);
        }

        // The rest is about one member, who need not be online.
        var member = text == "" ? me : guild.Named(text);
        if (member == null) return $"{text} is not in your guild.";
        bool below = member.Rank > me.Rank;
        switch (act)
        {
            case GuildAct.Remove:
                if (member == me && leads && guild.Members.Count > 1) return "Hand the guild to somebody first, or end it.";
                if (member != me && !May(GuildMay.Remove)) return "Your rank may not remove members.";
                if (member != me && !below) return $"You cannot remove {member.Name}. Their rank is not below yours.";
                All(member == me ? $"{member.Name} has left the guild." : $"{me.Name} has removed {member.Name} from the guild.");
                _store.LeaveGuild(member.Character);
                LeaveGuildCopies(guild, member.Character, kicked: member != me);
                Did(member == me ? $"{member.Name} left." : $"{me.Name} removed {member.Name}.");
                Retitle(guild.Members.Select(m => m.Character).Append(member.Character));
                return null;
            case GuildAct.Promote or GuildAct.Demote or GuildAct.SetRank:
                int id = act == GuildAct.SetRank ? r.ReadInt32() : 0;
                int rank = act switch { GuildAct.Promote => member.Rank - 1, GuildAct.Demote => member.Rank + 1, _ => guild.Ranks.FindIndex(k => k.Id == id) };
                if (!May(GuildMay.Promote)) return "Your rank may not change the ranks of others.";
                if (member == me) return "You cannot change your own rank.";
                if (!below) return $"You cannot change the rank of {member.Name}. It is not below yours.";
                if (rank > guild.Lowest) return $"{member.Name} has the lowest rank already.";
                if (rank <= me.Rank) return rank < 0 ? "That rank does not exist any more." : $"You can only give ranks below your own.{(leads ? " To hand over the guild, make them the leader." : "")}";
                if (rank == member.Rank) return $"{member.Name} is {guild.Ranks[rank].Name} already.";
                member.Rank = rank;
                All($"{member.Name} is now {guild.Ranks[rank].Name} of the guild.");
                Did($"{me.Name} made {member.Name} {guild.Ranks[rank].Name}.");
                break;
            case GuildAct.Lead:
                if (!leads) return "Only the leader can hand the guild to somebody.";
                if (member == me) return "You lead the guild already.";
                (me.Rank, member.Rank) = (1, 0);
                All($"{member.Name} now leads the guild.");
                Did($"{me.Name} handed the guild to {member.Name}.");
                Retitle([me.Character]);
                break;
            case GuildAct.Note:
                bool officer = r.ReadBoolean();
                string note = Short(r.ReadShort(Wire.MaxChat), Guild.MostNote);
                if (officer ? !May(GuildMay.OfficerNotes) : member != me && !May(GuildMay.Notes)) return officer ? "Your rank may not write officer notes." : "Your rank may only write its own note.";
                if (officer) member.OfficerNote = note; else member.Note = note;
                GuildChanged(guild);
                return null;
            default: throw new InvalidDataException("That is nothing a guild can do.");
        }
        Retitle([member.Character]);
        return null;
    }

    /// <summary>Nobody can touch their own rank or a higher one, or hand out what they may not do themselves.</summary>
    private string? ChangeRanks(Guild guild, GuildMember me, GuildAct act, string name, BinaryReader r)
    {
        int at = r.ReadInt32() is var id ? guild.Ranks.FindIndex(k => k.Id == id) : -1;
        var may = act == GuildAct.EditRank ? (GuildMay)r.ReadUInt32() & GuildMay.All : GuildMay.None;
        var mine = guild.MayOf(me.Rank);
        if (!mine.HasFlag(GuildMay.Ranks)) return "Your rank may not change ranks.";
        if (at < 0) return "That rank does not exist any more.";
        bool top = at == 0 && me.Rank == 0;
        if (act == GuildAct.AddRank ? at < me.Rank : at <= me.Rank && !(top && act == GuildAct.EditRank)) return "You can only change ranks below your own.";
        var rank = guild.Ranks[at];
        if (act != GuildAct.DropRank)
        {
            if (Guild.WhyNotRank(name) is { } wrong) return wrong;
            if (guild.Ranks.Exists(k => (act == GuildAct.AddRank || k != rank) && k.Name.Equals(name, StringComparison.OrdinalIgnoreCase))) return "There is a rank of that name already.";
        }
        string done;
        switch (act)
        {
            case GuildAct.EditRank:
                // The leader's own rank only has a name to change.
                if (top) may = rank.May;
                if (((may ^ rank.May) & ~mine) != 0) return "You cannot give or take a permission that you do not have.";
                if (may == rank.May && name == rank.Name) return null;
                done = name == rank.Name ? $"{me.Name} changed the permissions of {name}." : $"{me.Name} changed the rank {rank.Name}{(may == rank.May ? "" : " and its permissions")}. It is now {name}.";
                (rank.Name, rank.May) = (name, may);
                break;
            case GuildAct.AddRank:
                if (guild.Ranks.Count >= Guild.MostRanks) return $"A guild has {Guild.MostRanks} ranks at most.";
                foreach (var m in guild.Members.Where(m => m.Rank > at)) m.Rank++;
                guild.Ranks.Insert(at + 1, new GuildRank { Id = ++guild.LastId, Name = name, May = (GuildMay.Speak | GuildMay.Hear) & mine });
                done = $"{me.Name} added the rank {name}.";
                break;
            default:
                if (guild.Ranks.Count <= 2) return "A guild has at least two ranks.";
                bool last = at == guild.Lowest, held = guild.Members.Exists(m => m.Rank == at);
                if (held && !mine.HasFlag(GuildMay.Promote)) return "That rank has members, and your rank may not change the ranks of others.";
                // They go to the next rank down, or up from the lowest.
                if (held && last && at - 1 <= me.Rank) return "Its members would get your own rank. Add a rank between them first.";
                foreach (var m in guild.Members.Where(m => m.Rank > at || m.Rank == at && last)) m.Rank--;
                guild.Ranks.RemoveAt(at);
                done = $"{me.Name} removed the rank {rank.Name}.";
                break;
        }
        guild.Note(done);
        GuildChanged(guild);
        Retitle(guild.Members.Select(m => m.Character));
        return null;
    }

    private string? ChangeEvents(Guild guild, GuildMember me, GuildAct act, string title, BinaryReader r)
    {
        int id = r.ReadInt32();
        var found = guild.Events.Find(e => e.Id == id);
        if (found == null && (id != 0 || act != GuildAct.Event)) return "That event does not exist any more.";
        if (act == GuildAct.Reply)
        {
            var reply = (GuildReply)r.ReadByte();
            if (!Enum.IsDefined(reply)) throw new InvalidDataException("That is no answer to an event.");
            if (reply == GuildReply.None) found!.Replies.Remove(me.Character); else found!.Replies[me.Character] = reply;
            GuildChanged(guild);
            return null;
        }
        var mine = guild.MayOf(me.Rank);
        if (found == null ? (mine & (GuildMay.Events | GuildMay.AllEvents)) == 0 : !mine.HasFlag(GuildMay.AllEvents) && !(found.By == me.Character && mine.HasFlag(GuildMay.Events)))
            return found == null ? "Your rank may not add events." : "Your rank may not change the events of others.";
        if (act == GuildAct.DropEvent)
        {
            guild.Events.Remove(found!);
            Tell(Present(guild), $"{me.Name} has cancelled the guild event {found!.Title}.");
            guild.Note($"{me.Name} cancelled {found.Title}.");
            GuildChanged(guild);
            return null;
        }
        title = Short(title, Guild.MostTitle);
        string place = Short(r.ReadShort(Wire.MaxChat), Guild.MostTitle);
        string details = string.Join('\n', r.ReadShort(Wire.MaxChat).Split('\n').Select(Plainly)).Trim();
        long start = r.ReadInt64();
        int minutes = r.ReadUInt16();
        bool weekly = r.ReadBoolean();
        if (title == "") return "The event needs a name.";
        if (minutes is < 15 or > 24 * 60) return "An event lasts from 15 minutes to a day.";
        if ((found == null || found.Start != start) && start < Today - 300) return "That time has passed already.";
        if (start > Today + 366L * 24 * 3600) return "An event can be a year ahead at most.";
        if (found == null && guild.Events.Count >= Guild.MostEvents) return $"A guild has {Guild.MostEvents} events at most.";
        var e = found ?? new GuildEvent { Id = ++guild.LastId, By = me.Character, ByName = me.Name };
        if (found == null) { guild.Events.Add(e); e.Replies[me.Character] = GuildReply.Going; }
        else if (e.Start != start) e.Told = 0;
        (e.Title, e.Place, e.Details, e.Start, e.Minutes, e.Weekly) = (title, place, details, start, minutes, weekly);
        // Each game writes the time in its own time zone.
        foreach (var to in Present(guild)) Send(to, Msg.GuildSoon, w => { w.Write(e.Title); w.Write(e.Place); w.Write(e.Start); });
        guild.Note(found == null ? $"{me.Name} planned {title}." : $"{me.Name} changed {title}.");
        GuildChanged(guild);
        return null;
    }

    private static GuildMember Member(Guest guest) => new() { Character = guest.Character, Name = guest.Look!.Name, Level = guest.Look.Level, Class = guest.Look.Class, Joined = Today, Seen = Today };

    private void OfferGuild(Guest to)
    {
        if (!_guildOffers.TryGetValue(to.Character, out var offer) || offer.Until <= Now) return;
        // Test players always say yes.
        if (to.Gets != null) AnswerGuild(to, true);
        else Send(to, Msg.GuildOffer, w => { w.Write(offer.From); w.Write(offer.Guild); });
    }

    private void WithdrawGuild(string character)
    {
        if (_guildOffers.Remove(character) && GuestPlaying(character) is { } guest) Send(guest, Msg.GuildOffer, w => { w.Write(""); w.Write(""); });
    }

    private void AnswerGuild(Guest guest, bool joins)
    {
        bool open = _guildOffers.Remove(guest.Character, out var offer) && offer.Until > Now;
        var guild = open ? _store.Guilds.FirstOrDefault(g => g.Name == offer.Guild) : null;
        if (guild == null || guest.Look!.Guild != "" || guild.Members.Count >= Guild.MostMembers) { Tell([guest], "That invitation is no longer open."); return; }
        if (!joins)
        {
            Tell([guest], $"You declined {offer.From}'s invitation.");
            if (GuestNamed(offer.From) is { } asked) Tell([asked], $"{guest.Look.Name} declined your invitation.");
            return;
        }
        var member = Member(guest);
        member.Rank = guild.Lowest;
        guild.Members.Add(member);
        guild.Note($"{member.Name} joined. {offer.From} invited them.");
        GuildChanged(guild);
        Tell(Present(guild), $"{member.Name} has joined {guild.Name}.");
        Greet(guest, guild);
        Retitle([guest.Character]);
    }

    /// <summary>Once a second: invitations that ran out, reminders, and events that are over.</summary>
    private void SweepGuilds()
    {
        foreach (string character in _guildOffers.Where(o => o.Value.Until < Now).Select(o => o.Key).ToList()) WithdrawGuild(character);
        long now = Today;
        foreach (var guild in _store.Guilds)
            foreach (var e in guild.Events.ToList())
            {
                int told = now >= e.Start ? 2 : now >= e.Start - RemindSeconds ? 1 : 0;
                if (told > e.Told && now < e.End)
                {
                    long minutes = (e.Start - now + 59) / 60;
                    Tell(Present(guild).Where(g => e.Replies.GetValueOrDefault(g.Character) != GuildReply.No),
                        told == 2 ? $"The guild event {e.Title} begins now{(e.Place == "" ? "" : ": " + e.Place)}." : $"The guild event {e.Title} begins in {minutes} {(minutes == 1 ? "minute" : "minutes")}{(e.Place == "" ? "" : ": " + e.Place)}.");
                    e.Told = told;
                    GuildChanged(guild);
                }
                if (e.Weekly && now >= e.End)
                {
                    // By the clock of the server, so that it stays at the same hour when the clocks change.
                    var start = DateTimeOffset.FromUnixTimeSeconds(e.Start).LocalDateTime;
                    do start = start.AddDays(7); while (new DateTimeOffset(start).ToUnixTimeSeconds() + e.Minutes * 60L <= now);
                    e.Start = new DateTimeOffset(start).ToUnixTimeSeconds();
                    e.Told = 0;
                    e.Replies.Clear();
                    GuildChanged(guild);
                }
                else if (now >= e.End + KeepEventSeconds)
                {
                    guild.Events.Remove(e);
                    GuildChanged(guild);
                }
            }
    }
}
