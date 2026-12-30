using CampCheck.Game.Characters;
using CampCheck.Net;
using CampCheck.UI;
using CampCheck.World;

namespace CampCheck;

// Guilds. The server keeps them, says who is in which, and checks everything asked of it. docs/reference/online.md.
public partial class GameplaySession
{
    internal InvitePrompt GuildPrompt { get; } = new(.5f);
    internal GuildWindow GuildPanel { get; private set; } = null!;
    internal string GuildName { get; private set; } = "";
    /// <summary>The place of the player's rank: 0 leads, and a higher number is lower.</summary>
    internal int GuildRank { get; private set; }
    internal string GuildRankName { get; private set; } = "";
    internal GuildMay GuildMay { get; private set; }
    /// <summary>The next list of members goes to the chat, because the player typed for it.</summary>
    private bool _listGuild;

    private void MakeGuildWindow() => GuildPanel = new GuildWindow
    {
        Me = () => Character.Name,
        Sure = () => _sure,
        IsOnline = () => HasGuilds,
        Ask = AskGuild,
        Whisper = name => { Chat.Begin($"/tell {name} "); UpdateInputState(); },
        Nearby = name => _persons.Values.Any(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase)),
        InviteToGroup = name => ChatInput("/invite " + name),
        About = id => Game.Items.ItemDatabase.Get(id) is { } item ? ItemCards.For(Character, item) : [],
        OpenAwards = deed => Awards.Open(deed),
    };

    private void ShareGuilds(OnlineClient net)
    {
        ShareGuilds();
        net.Guilded += HearGuild;
        WentOffline += () => net.Guilded -= HearGuild;
    }

    /// <summary>On a server and in a private world alike.</summary>
    private void ShareGuilds()
    {
        AddChild(GuildPrompt);
        GuildPrompt.Answered += AnswerGuild;
        ShareDkp();
    }

    private void AnswerGuild(bool joins)
    {
        GuildPrompt.Hide();
        if (Online != null) Online.Tell(Msg.GuildAnswer, w => w.Write(joins));
        else _hall?.Hear(Msg.GuildAnswer, w => w.Write(joins));
    }

    private void HearGuild(Msg kind, BinaryReader r)
    {
        if (!IsInstanceValid(GuildPrompt)) return;
        switch (kind)
        {
            case Msg.Guild:
                (GuildName, GuildRank, GuildRankName, GuildMay) = (r.ReadString(), r.ReadByte(), r.ReadString(), (GuildMay)r.ReadUInt32());
                GuildPanel.Belong(GuildName, GuildRank, GuildMay);
                break;
            case Msg.GuildOffer:
                (string from, string guild) = (r.ReadString(), r.ReadString());
                if (from == "") GuildPrompt.Hide();
                else if (Social.Ignores(from)) AnswerGuild(false);
                else GuildPrompt.Ask($"{from} invites you to join a guild", $"<{guild}>", "Join Guild", "Deny Invite");
                break;
            case Msg.GuildList:
                var view = GuildView.Read(r);
                GuildPanel.Set(view);
                if (_listGuild) ListGuild(view);
                _listGuild = false;
                break;
            case Msg.GuildSoon:
                (string title, string place) = (r.ReadString(), r.ReadString());
                Say(ChatKind.Guild, $"Guild event: {title}, {GuildWindow.When(r.ReadInt64())}{(place == "" ? "" : ", " + place)}.");
                break;
            case Msg.GuildWord:
                string word = r.ReadString();
                Say(ChatKind.System, word);
                GuildPanel.Notice(word);
                Awards.Notice(word);
                break;
            case Msg.DkpPage: if (r.ReadAs<DkpView>() is { } points) GuildPanel.SetDkp(points); break;
            case Msg.DkpPeople: if (r.ReadAs<DkpSheet>() is { } sheet) Awards.Set(sheet); break;
            case Msg.DkpKill: Awards.Pop(r.ReadInt32()); break;
            case Msg.DkpLoot: if (r.ReadAs<List<DkpLots>>() is { } lots) HearLots(lots); break;
        }
    }

    private void ListGuild(GuildView guild)
    {
        Say(ChatKind.Guild, $"<{guild.Name}> · {guild.Members.Count} {(guild.Members.Count == 1 ? "member" : "members")}, {guild.Members.Count(m => m.Online)} online");
        if (guild.Motto != "") Say(ChatKind.Guild, guild.Motto);
        foreach (var m in guild.Members.OrderBy(m => !m.Online).ThenBy(m => m.Rank).ThenBy(m => m.Name))
            Say(ChatKind.Guild, $"{m.Name} · {guild.Ranks[m.Rank].Name} · {m.Level} {GuildWindow.ClassOf(m)} · {(m.Online ? ZoneNames.Of(m.Zone) : "offline")}");
    }

    private void GuildCommand(string cmd, string arg)
    {
        if (cmd == "/guild") { GuildPanel.Toggle(); return; }
        if (cmd == "/dkp") { DkpCommand(arg); return; }
        if (cmd == "/guildevents") { GuildPanel.Open(GuildTab.Events); return; }
        if (cmd == "/testguild") { FillGuild(arg); return; }
        if (!HasGuilds) return;
        if (cmd is "/guildwar" or "/guildpeace" && Online == null) { Say(ChatKind.System, "There is nobody to be at war with. You are playing on your own."); return; }
        if (cmd == "/guildrank") { GiveGuildRank(arg); return; }
        if (cmd is "/guildwar" or "/guildpeace") { GuildWarCommand(cmd == "/guildwar", arg); return; }
        var act = cmd switch
        {
            "/guildcreate" => GuildAct.Create, "/guildinvite" => GuildAct.Invite, "/guildremove" or "/guildleave" => GuildAct.Remove,
            "/guildpromote" => GuildAct.Promote, "/guilddemote" => GuildAct.Demote, "/guildleader" => GuildAct.Lead,
            "/guildmotd" => GuildAct.Motto, "/guilddelete" => GuildAct.Delete, "/guildstatus" => GuildAct.Status, _ => GuildAct.List,
        };
        string name = arg;
        if (cmd == "/guildleave") name = "";
        else if (act is GuildAct.Invite or GuildAct.Remove or GuildAct.Promote or GuildAct.Demote or GuildAct.Lead or GuildAct.Status)
        {
            // The target if no name is given, as in EverQuest.
            if (name == "") name = PersonAt(Target)?.Name ?? (TargetingSelf ? Character.Name : "");
            if (name == "") { Say(ChatKind.System, $"Target a player, or use {cmd} name."); return; }
        }
        else if (act == GuildAct.Create && name == "") { Say(ChatKind.System, "Usage: /guildcreate name of the guild"); return; }
        _listGuild = act == GuildAct.List;
        AskGuild(act, name);
    }

    /// <summary>The days may come before the name or after it.</summary>
    private void GuildWarCommand(bool war, string arg)
    {
        if (!war || arg == "") { AskGuild(war ? GuildAct.War : GuildAct.Peace, arg, w => { if (war) w.Write((byte)0); }); return; }
        var words = arg.Split(' ', StringSplitOptions.RemoveEmptyEntries).ToList();
        int at = int.TryParse(words[0], out int days) ? 0 : int.TryParse(words[^1], out days) ? words.Count - 1 : -1;
        if (at < 0 || words.Count < 2) { Say(ChatKind.System, "Usage: /guildwar days name of the guild, with 1 to 14 days. /guildwar alone lists the wars."); return; }
        words.RemoveAt(at);
        AskGuild(GuildAct.War, string.Join(' ', words), w => w.Write((byte)Math.Clamp(days, 0, 255)));
    }

    /// <summary>The ranks have names of the guild's own, so it takes a look at the guild to find the one that is meant.</summary>
    private void GiveGuildRank(string arg)
    {
        string[] parts = arg.Split(' ', 2, StringSplitOptions.TrimEntries);
        if (parts.Length < 2 || parts[1] == "") { Say(ChatKind.System, "Usage: /guildrank name rank"); return; }
        GuildPanel.WithView(view =>
        {
            if (view.Ranks.FirstOrDefault(k => k.Name.Equals(parts[1], StringComparison.OrdinalIgnoreCase)) is { } rank)
                AskGuild(GuildAct.SetRank, parts[0], w => w.Write(rank.Id));
            else Say(ChatKind.System, $"Your guild has these ranks: {string.Join(", ", view.Ranks.Select(k => k.Name))}.");
        });
    }

    private void AskGuild(GuildAct act, string text, Action<BinaryWriter>? more = null)
    {
        void Body(BinaryWriter w) { w.Write((byte)act); w.Write(text.Length > Wire.MaxChat ? text[..Wire.MaxChat] : text); more?.Invoke(w); }
        if (Online is { } net) net.Tell(Msg.GuildAsk, Body);
        else _hall?.Hear(Msg.GuildAsk, Body);
    }

    /// <summary>What the menu of another player offers about guilds: only what the player's rank may do.</summary>
    private IEnumerable<(string, Action)> GuildActions(Peer peer)
    {
        if (Online == null || GuildName == "") yield break;
        string name = peer.Look.Name;
        if (peer.Look.Guild == "" && GuildMay.HasFlag(GuildMay.Invite)) yield return ("Invite to guild", () => AskGuild(GuildAct.Invite, name));
        if (peer.Look.Guild != GuildName || peer.Look.Rank <= GuildRank) yield break;
        if (GuildMay.HasFlag(GuildMay.Promote) && peer.Look.Rank > GuildRank + 1) yield return ("Promote in guild", () => AskGuild(GuildAct.Promote, name));
        if (GuildMay.HasFlag(GuildMay.Remove)) yield return ("Remove from guild", () => GuildPanel.AskRemove(name));
    }
}
