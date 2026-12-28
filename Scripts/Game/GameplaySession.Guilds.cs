using CampCheck.Game.Characters;
using CampCheck.Net;
using CampCheck.UI;
using CampCheck.World;

namespace CampCheck;

// Guilds. The server keeps them and says who is in which. docs/reference/online.md.
public partial class GameplaySession
{
    internal InvitePrompt GuildPrompt { get; } = new(.5f);
    internal string GuildName { get; private set; } = "";
    internal GuildRank GuildRank { get; private set; }

    private void ShareGuilds(OnlineClient net)
    {
        AddChild(GuildPrompt);
        GuildPrompt.Answered += AnswerGuild;
        net.Guilded += HearGuild;
        TreeExiting += () => net.Guilded -= HearGuild;
    }

    private void AnswerGuild(bool joins)
    {
        GuildPrompt.Hide();
        Online?.Tell(Msg.GuildAnswer, w => w.Write(joins));
    }

    private void HearGuild(Msg kind, BinaryReader r)
    {
        if (!IsInstanceValid(GuildPrompt)) return;
        switch (kind)
        {
            case Msg.Guild: (GuildName, GuildRank) = (r.ReadString(), (GuildRank)r.ReadByte()); break;
            case Msg.GuildOffer:
                (string from, string guild) = (r.ReadString(), r.ReadString());
                if (from == "") GuildPrompt.Hide();
                else GuildPrompt.Ask($"{from} invites you to join a guild", $"<{guild}>", "Join Guild", "Deny Invite");
                break;
            case Msg.GuildList: ListGuild(r); break;
        }
    }

    private void ListGuild(BinaryReader r)
    {
        (string name, string motto) = (r.ReadString(), r.ReadString());
        var all = new List<(string Name, GuildRank Rank, int Level, ClassId Class, string Zone)>();
        for (int n = r.ReadUInt16(); n > 0; n--) all.Add((r.ReadString(), (GuildRank)r.ReadByte(), r.ReadByte(), (ClassId)r.ReadByte(), r.ReadString()));
        Say(ChatKind.Guild, $"<{name}> · {all.Count} {(all.Count == 1 ? "member" : "members")}, {all.Count(m => m.Zone != "")} online");
        if (motto != "") Say(ChatKind.Guild, motto);
        foreach (var m in all.OrderBy(m => m.Zone == "").ThenByDescending(m => m.Rank).ThenBy(m => m.Name))
            Say(ChatKind.Guild, $"{m.Name} · {(m.Rank == GuildRank.Member ? "" : m.Rank + " · ")}{m.Level} {(Enum.IsDefined(m.Class) ? ClassicCharacterData.GetClass(m.Class).Name : "")} · {(m.Zone == "" ? "offline" : ZoneNames.Of(m.Zone))}");
    }

    private void GuildCommand(string cmd, string arg)
    {
        if (Online is not { } net) { Say(ChatKind.System, "Guilds need a server. You are playing on your own."); return; }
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
        AskGuild(net, act, name);
    }

    private static void AskGuild(OnlineClient net, GuildAct act, string text)
        => net.Tell(Msg.GuildAsk, w => { w.Write((byte)act); w.Write(text.Length > Wire.MaxChat ? text[..Wire.MaxChat] : text); });

    /// <summary>What the menu of another player offers about guilds.</summary>
    private IEnumerable<(string, Action)> GuildActions(Peer peer)
    {
        if (Online is not { } net || GuildName == "" || GuildRank < GuildRank.Officer) yield break;
        if (peer.Look.Guild == "") yield return ("Invite to guild", () => AskGuild(net, GuildAct.Invite, peer.Look.Name));
        else if (peer.Look.Guild == GuildName && peer.Look.Rank < (byte)GuildRank) yield return ("Remove from guild", () => AskGuild(net, GuildAct.Remove, peer.Look.Name));
    }
}
