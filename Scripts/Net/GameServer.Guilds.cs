namespace CampCheck.Net;

// Guilds: who is in which is the server's to say, so a game cannot claim to be in one. docs/reference/online.md.
internal sealed partial class GameServer
{
    /// <summary>By character. Someone may change zones before they answer.</summary>
    private readonly Dictionary<string, (string Guild, string From, double Until)> _guildOffers = new();

    private Guest? GuestNamed(string name) => _guests.Values.FirstOrDefault(g => g.Playing && g.Look!.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
    private Guest? GuestPlaying(string character) => _guests.Values.FirstOrDefault(g => g.Playing && g.Character == character);
    private IEnumerable<Guest> Present(Guild guild) => guild.Members.Select(m => GuestPlaying(m.Character)).OfType<Guest>();

    /// <summary>The look that a game sent, with the guild that the server knows of.</summary>
    private PlayerLook Titled(string character, PlayerLook look)
    {
        var guild = _store.GuildOf(character);
        return look with { Guild = guild?.Name ?? "", Rank = (byte)(guild?.Members.Find(m => m.Character == character)?.Rank ?? 0) };
    }

    /// <summary>Someone comes into a zone.</summary>
    private void JoinGuild(Guest guest, bool arrives)
    {
        if (_store.GuildOf(guest.Character) is { } guild)
        {
            NoteMember(guest);
            if (arrives && guild.Motto != "") Tell([guest], $"Guild message of the day: {guild.Motto}");
        }
        TellGuild(guest);
        OfferGuild(guest);
    }

    /// <summary>Keeps what the list of members shows of them up to date.</summary>
    private void NoteMember(Guest guest)
    {
        if (guest.Look is not { } look || _store.GuildOf(guest.Character)?.Members.Find(m => m.Character == guest.Character) is not { } member) return;
        if (member.Name == look.Name && member.Level == look.Level && member.Class == look.Class) return;
        (member.Name, member.Level, member.Class) = (look.Name, look.Level, look.Class);
        _store.SaveGuilds();
    }

    /// <summary>Tells their game which guild they are in.</summary>
    private void TellGuild(Guest guest) => Send(guest, Msg.Guild, w => { w.Write(guest.Look!.Guild); w.Write(guest.Look.Rank); });

    /// <summary>Shows a guild or rank that has changed to everybody who sees them.</summary>
    private void Retitle(IEnumerable<string> characters)
    {
        foreach (string character in characters.ToList())
        {
            if (GuestPlaying(character) is not { } guest) continue;
            guest.Look = Titled(character, guest.Look!);
            TellGuild(guest);
            foreach (var other in Near(guest)) Show(other, guest);
        }
    }

    private void HandleGuild(Guest guest, Msg kind, BinaryReader r)
    {
        if (guest.Look is not { } look) return;
        if (kind == Msg.GuildAnswer) { AnswerGuild(guest, r.ReadBoolean()); return; }
        if (kind != Msg.GuildAsk) throw new InvalidDataException("That is nothing a guild can do.");
        var act = (GuildAct)r.ReadByte();
        string text = Plainly(r.ReadShort(Wire.MaxChat)).Trim();
        void Answer(string line) => Tell([guest], line);
        var guild = _store.GuildOf(guest.Character);
        var me = guild?.Members.Find(m => m.Character == guest.Character);

        if (act == GuildAct.Status)
        {
            if (GuestNamed(text) is not { } asked) Answer($"{text} is not online.");
            else Answer(asked.Look!.Guild == "" ? $"{asked.Look.Name} is not in a guild." : $"{asked.Look.Name} is {RankName(asked.Look.Rank)} of {asked.Look.Guild}.");
            return;
        }
        if (act == GuildAct.Create)
        {
            string? problem = guild != null ? $"You are already in {guild.Name}." : _store.Found(text, Member(guest));
            if (problem != null) { Answer(problem); return; }
            _guildOffers.Remove(guest.Character);
            Log($"{look.Name} founds the guild {text}.");
            Answer($"You have founded the guild {text}. /guildinvite asks others to join.");
            Retitle([guest.Character]);
            return;
        }
        if (guild == null || me == null) { Answer("You are not in a guild."); return; }
        void All(string line) => Tell(Present(guild), line);
        bool leads = me.Rank == GuildRank.Leader;
        if (act == GuildAct.List)
        {
            Send(guest, Msg.GuildList, w =>
            {
                w.Write(guild.Name); w.Write(guild.Motto); w.Write((ushort)guild.Members.Count);
                foreach (var m in guild.Members)
                {
                    w.Write(m.Name); w.Write((byte)m.Rank); w.Write((byte)m.Level); w.Write((byte)m.Class); w.Write(GuestPlaying(m.Character)?.Zone ?? "");
                }
            });
            return;
        }
        if (act == GuildAct.Invite)
        {
            var other = GuestNamed(text);
            string? problem = me.Rank < GuildRank.Officer ? "Only officers and the leader can invite."
                : other == null ? $"{text} is not online."
                : other.Look!.Guild != "" ? other == guest ? "You cannot invite yourself." : $"{other.Look.Name} is already in {(other.Look.Guild == guild.Name ? "your guild" : "a guild")}."
                : guild.Members.Count >= Guild.MostMembers ? "Your guild is full."
                : _guildOffers.TryGetValue(other.Character, out var pending) && pending.Until > Now && pending.Guild != guild.Name ? $"{other.Look.Name} is thinking about another guild." : null;
            if (problem != null) { Answer(problem); return; }
            _guildOffers[other!.Character] = (guild.Name, look.Name, Now + OfferSeconds);
            Answer($"You invite {other.Look!.Name} to {guild.Name}.");
            OfferGuild(other);
            return;
        }
        if (act == GuildAct.Motto)
        {
            if (text == "") { Answer(guild.Motto == "" ? "Your guild has no message of the day." : $"Guild message of the day: {guild.Motto}"); return; }
            if (me.Rank < GuildRank.Officer) { Answer("Only officers and the leader can change the message of the day."); return; }
            guild.Motto = text.Length > Guild.MostMotto ? text[..Guild.MostMotto] : text;
            _store.SaveGuilds();
            All($"{look.Name} sets the guild message of the day: {guild.Motto}");
            return;
        }
        if (act == GuildAct.Delete)
        {
            if (!leads) { Answer("Only the leader can end the guild."); return; }
            // Its name has to be given, so that nobody does this by accident.
            if (!text.Equals(guild.Name, StringComparison.OrdinalIgnoreCase)) { Answer($"This ends the guild for all {guild.Members.Count} members. Type /guilddelete {guild.Name} to do it."); return; }
            All($"{look.Name} has ended the guild {guild.Name}.");
            _store.Disband(guild);
            Log($"{look.Name} ends the guild {guild.Name}.");
            foreach (string character in _guildOffers.Where(o => o.Value.Guild == guild.Name).Select(o => o.Key).ToList()) WithdrawGuild(character);
            Retitle(guild.Members.Select(m => m.Character));
            return;
        }

        // The rest is about one member, who need not be online.
        var member = text == "" ? me : guild.Named(text);
        if (member == null) { Answer($"{text} is not in your guild."); return; }
        switch (act)
        {
            case GuildAct.Remove:
                if (member == me ? leads && guild.Members.Count > 1 : member.Rank >= me.Rank)
                {
                    Answer(member == me ? "Hand the guild to somebody first with /guildleader, or end it with /guilddelete." : $"You cannot remove {member.Name}.");
                    return;
                }
                All(member == me ? $"{member.Name} has left the guild." : $"{look.Name} has removed {member.Name} from the guild.");
                _store.LeaveGuild(member.Character);
                break;
            case GuildAct.Promote or GuildAct.Demote:
                var rank = act == GuildAct.Promote ? GuildRank.Officer : GuildRank.Member;
                string? problem = !leads ? "Only the leader can change ranks." : member == me ? "You lead the guild." : member.Rank == rank ? $"{member.Name} is {RankName((byte)rank)} already." : null;
                if (problem != null) { Answer(problem); return; }
                member.Rank = rank;
                _store.SaveGuilds();
                All($"{member.Name} is now {RankName((byte)rank)} of the guild.");
                break;
            case GuildAct.Lead:
                if (!leads || member == me) { Answer(leads ? "You lead the guild already." : "Only the leader can hand the guild to somebody."); return; }
                (me.Rank, member.Rank) = (GuildRank.Officer, GuildRank.Leader);
                _store.SaveGuilds();
                All($"{member.Name} now leads the guild.");
                Retitle([guest.Character]);
                break;
            default: throw new InvalidDataException("That is nothing a guild can do.");
        }
        Retitle([member.Character]);
    }

    private static string RankName(byte rank) => (GuildRank)rank switch { GuildRank.Leader => "the leader", GuildRank.Officer => "an officer", _ => "a member" };
    private static GuildMember Member(Guest guest) => new() { Character = guest.Character, Name = guest.Look!.Name, Level = guest.Look.Level, Class = guest.Look.Class };

    private void OfferGuild(Guest to)
    {
        if (_guildOffers.TryGetValue(to.Character, out var offer) && offer.Until > Now) Send(to, Msg.GuildOffer, w => { w.Write(offer.From); w.Write(offer.Guild); });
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
        guild.Members.Add(Member(guest));
        _store.SaveGuilds();
        Tell(Present(guild), $"{guest.Look.Name} has joined {guild.Name}.");
        if (guild.Motto != "") Tell([guest], $"Guild message of the day: {guild.Motto}");
        Retitle([guest.Character]);
    }

    private void SweepGuildOffers()
    {
        foreach (string character in _guildOffers.Where(o => o.Value.Until < Now).Select(o => o.Key).ToList()) WithdrawGuild(character);
    }
}
