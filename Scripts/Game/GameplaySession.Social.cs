using CampCheck.Game.Characters;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Game.Social;
using CampCheck.Net;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck;

// Following, sharing coin, looking at somebody's gear, gestures, friends and ignored players. docs/reference/social.md.
public partial class GameplaySession
{
    private const float FollowGap = 3f, FollowAgain = 4.5f, FollowMost = 90f, FollowStart = 60f, FollowStuck = 6f;
    private const double FriendSeconds = 3;

    internal SocialLists Social { get; } = new();
    internal FriendWindow FriendPanel { get; private set; } = null!;
    internal InspectWindow InspectPanel { get; private set; } = null!;
    internal HelpWindow HelpPanel { get; private set; } = null!;
    internal BookWindow Reading { get; private set; } = null!;
    internal ItemWindows ItemPanels { get; private set; } = null!;
    /// <summary>What to do with the next lists of players, in the order they were asked for. Null writes the list to the chat.</summary>
    private readonly Queue<Action<IReadOnlyList<(PlayerLook Look, string Zone)>>?> _whoFor = new();
    /// <summary>Whoever sent the last tell. The connection remembers it, because every zone has a session of its own.</summary>
    private string ToldBy => Online?.ToldBy ?? "";
    private double _friendsIn;

    private void MakeSocial()
    {
        FriendPanel = new FriendWindow(Social)
        {
            Whisper = name => { Chat.Begin($"/tell {name} "); UpdateInputState(); },
            InviteToGroup = name => ChatInput("/invite " + name),
            Changed = () => WorldChanged?.Invoke(),
        };
        InspectPanel = new InspectWindow(Sheet);
        Reading = new BookWindow();
        ItemPanels = new ItemWindows(Sheet.Use);
        HelpPanel = new HelpWindow();
        MakeBestiary();
        MakePetitions();
        Lockouts = new LockoutWindow(() => RaidWaits);
        Standings = new FactionWindow(Factions, () => Target, () => Content.Npcs);
    }

    private void AddSocial()
    {
        AddWindow(FriendPanel);
        AddWindow(InspectPanel);
        AddWindow(Reading);
        AddChild(ItemPanels);
        AddWindow(HelpPanel);
        AddWindow(Creatures);
        AddLockouts();
        AddWindow(Petitions);
        AddWindow(Sharing);
        AddStandings();
        Escape.HelpRequested += () => HelpPanel.Open(HelpWindow.Page.Steps);
    }

    private void ShareSocial(OnlineClient net)
    {
        net.Socialized += HearSocial;
        WentOffline += () => net.Socialized -= HearSocial;
    }

    private void HearSocial(Msg kind, BinaryReader r)
    {
        if (!IsInstanceValid(Chat)) return;
        switch (kind)
        {
            case Msg.Split:
                string from = r.ReadString();
                int copper = Math.Clamp(r.ReadInt32(), 0, int.MaxValue - Combat.CoinsCopper);
                if (copper > 0)
                {
                    Combat.AddCoins(copper);
                    WorldChanged?.Invoke();
                }
                if (from != "") Say(ChatKind.Loot, $"You receive {Currency.Format(copper)} as your share from {from}.");
                else if (copper > 0) Say(ChatKind.System, $"{Currency.Format(copper)} came back to you, because somebody has left.");
                break;
            case Msg.Inspect:
                ushort curious = r.ReadUInt16(), of = r.ReadUInt16();
                var bot = BotOf(of);
                bool allowed = _peers.TryGetValue(curious, out var who) && (bot != null || !Persona.Has(PlayerMarks.Unseen) && !Social.Ignores(who.Look.Name));
                if (allowed && bot == null) Say(ChatKind.System, $"{_peers[curious].Look.Name} looks at your equipment.");
                string gear = allowed ? InspectWindow.Pack(bot?.State ?? Character) : "";
                Online?.Tell(Msg.Inspected, w => { w.Write(curious); w.Write(of); w.Write(allowed); w.Write(gear); });
                break;
            case Msg.Inspected:
                ushort id = r.ReadUInt16();
                bool shows = r.ReadBoolean();
                string worn = r.ReadString();
                if (!_peers.TryGetValue(id, out var peer)) break;
                if (shows) InspectPanel.Open(peer.Look.Name, Describe(peer.Look), worn);
                else Say(ChatKind.System, $"{peer.Look.Name} does not want to be inspected.");
                break;
        }
    }

    private static string Describe(PlayerLook look)
        => $"Level {look.Level} {ClassicCharacterData.GetRace((RaceId)look.Race).Name} {ClassicCharacterData.GetClass((ClassId)look.Class).Name}{(look.Guild == "" ? "" : $"   ·   <{look.Guild}>")}";

    /// <summary>What the menu of somebody else offers.</summary>
    private IEnumerable<(string, Action)> SocialActions(CharacterState member)
    {
        yield return ("Inspect", () => InspectCommand("/inspect", ""));
        yield return (IsFollowing(Target) ? "Stop following" : "Follow", FollowCommand);
        if (PeerOf(member) is not { Look.Keeper: "" }) yield break;
        string name = member.Name;
        yield return (SocialLists.Has(Social.Friends, name) ? "Remove friend" : "Add friend", () => FriendCommand(name));
        yield return (Social.Ignores(name) ? "Stop ignoring" : "Ignore", () => IgnoreCommand(name));
    }

    // ------------------------------------------------------------------------------------------------ gestures

    /// <summary>Does the gesture of this name. False when there is none.</summary>
    private bool Emote(string name)
    {
        if (Emotes.Find(name) is not { } emote) return false;
        if (!Character.IsAlive) { ShowMessage("You are dead."); return true; }
        string? target = Target?.Name;
        Say(ChatKind.Emote, "You " + Emotes.Line(emote, target, own: true));
        Online?.Say(ChatKind.Emote, "", Emotes.Line(emote, target, own: false));
        if (emote.Motion is { } motion && _world.Player is { IsSitting: false, IsSwimming: false, IsLying: false, IsCrouching: false } player && !Combat.IsCasting) player.PlayOneShot(motion);
        return true;
    }

    // ------------------------------------------------------------------------------------------------ friends and ignored players

    private void FriendCommand(string name)
    {
        if (name == "" && PersonAt(Target) is { } person) name = person.Name;
        if (name == "") { FriendPanel.Open(); return; }
        Say(ChatKind.System, Social.Toggle(Social.Friends, name) switch
        {
            true => $"{Named(Social.Friends, name)} is now your friend.",
            false => $"{name} is no longer on your list of friends.",
            _ => "Usage: /friend name",
        });
        WorldChanged?.Invoke();
    }

    private void IgnoreCommand(string name)
    {
        if (name == "") { FriendPanel.Open(ignored: true); return; }
        if (name.Equals(Character.Name, StringComparison.OrdinalIgnoreCase)) { Say(ChatKind.System, "You cannot ignore yourself."); return; }
        Say(ChatKind.System, Social.Toggle(Social.Ignored, name) switch
        {
            true => $"You ignore {Named(Social.Ignored, name)}. You will not see what they say, nor their challenges, trades and invitations.",
            false => $"You no longer ignore {name}.",
            _ => "Usage: /ignore name",
        });
        WorldChanged?.Invoke();
    }

    private static string Named(List<string> list, string name) => list.Find(n => n.Equals(name, StringComparison.OrdinalIgnoreCase)) ?? name;

    private void AskWho(Action<IReadOnlyList<(PlayerLook Look, string Zone)>>? then)
    {
        if (Online is not { } net) return;
        _whoFor.Enqueue(then);
        net.Who();
    }

    /// <summary>Everybody, or those who fit, see <see cref="IsAskedFor"/>.</summary>
    private void WhoCommand(string arg)
    {
        string[] words = arg.Split(' ', StringSplitOptions.RemoveEmptyEntries).Where(w => !w.Equals("all", StringComparison.OrdinalIgnoreCase)).ToArray();
        if (words.Length == 0) { AskWho(null); return; }
        AskWho(all =>
        {
            var found = all.Where(p => IsAskedFor(p.Look, p.Zone, words)).ToList();
            if (found.Count == 0) Say(ChatKind.System, "Nobody like that is online.");
            else ListPlayers(found);
        });
    }

    private void TickSocial(float dt)
    {
        if (!FriendPanel.Visible || (_friendsIn -= dt) > 0) return;
        _friendsIn = FriendSeconds;
        if (Online == null) FriendPanel.Know(null);
        else AskWho(FriendPanel.Know);
    }

    // ------------------------------------------------------------------------------------------------ gear and coin

    private void InspectCommand(string cmd, string arg)
    {
        if (arg is "on" or "off" || cmd == "/toggleinspect")
        {
            Mark(PlayerMarks.Unseen, "Others can no longer look at your equipment.", "Others may look at your equipment.", arg == "" ? null : arg == "off");
            return;
        }
        if (_bots.FirstOrDefault(b => b.Actor == Target) is { } bot)
        {
            InspectPanel.Open(bot.State.Name, $"Level {bot.State.Level} {bot.State.RaceName} {bot.State.ClassName}", InspectWindow.Pack(bot.State));
            return;
        }
        if (_peers.FirstOrDefault(p => p.Value.Actor == Target) is not { Value: not null, Key: var id }) { Say(ChatKind.System, "Target another player to look at their equipment."); return; }
        Online?.Tell(Msg.Inspect, w => w.Write(id));
    }

    private void SplitCommand(string arg)
    {
        int[] worth = [1000, 100, 10, 1];
        string[] parts = arg.Split([' ', ','], StringSplitOptions.RemoveEmptyEntries);
        long sum = 0;
        bool right = parts.Length is > 0 and <= 4;
        for (int i = 0; right && i < parts.Length; i++)
        {
            right = int.TryParse(parts[i], out int n) && n >= 0;
            if (right) sum += (long)n * worth[i];
        }
        if (!right || sum == 0) { Say(ChatKind.System, "Usage: /split platinum gold silver copper"); return; }
        if (sum > Combat.CoinsCopper) { Say(ChatKind.System, "You do not have that much."); return; }
        int others = Parties.Own?.Members.Count(m => m != Character && PeerOf(m) is { Look.Keeper: "" }) ?? 0;
        if (Online == null || others == 0) { Say(ChatKind.System, "Nobody of your group is here to share with. Test players take no share."); return; }
        // What cannot be divided stays with whoever shares.
        int share = (int)(sum / (others + 1));
        if (share == 0) { Say(ChatKind.System, "That is too little to share."); return; }
        if (!Combat.TrySpendCoins(share * others)) return;
        if (SaveFirst?.Invoke() != true) { Combat.AddCoins(share * others); return; }
        Online.Tell(Msg.Split, w => { w.Write(share); w.Write((byte)others); });
        Say(ChatKind.Loot, $"You share {Currency.Format((int)sum)} with your group. Everybody gets {Currency.Format(share)}.");
        WorldChanged?.Invoke();
        Sheet.Refresh();
    }

    // ------------------------------------------------------------------------------------------------ following

    private string? _followed;
    /// <summary>The way that the one in front has taken, so that nobody cuts a corner over a ledge.</summary>
    private readonly Queue<Vector3> _footsteps = new();
    private Vector3 _lastFootstep, _stuckAt;
    private float _stuckFor;
    private bool _closeEnough;

    internal bool IsFollowing(SpawnedNpc? actor) => actor != null && _followed == actor.Id;

    private SpawnedNpc? Leader() => _peers.Values.FirstOrDefault(p => p.Actor.Id == _followed)?.Actor ?? _bots.FirstOrDefault(b => b.Actor.Id == _followed)?.Actor;

    private void FollowCommand()
    {
        if (_world.Player is not { } player || !Character.IsAlive) return;
        if (_followed != null && (Target == null || IsFollowing(Target))) { StopFollowing(); return; }
        if (Target is not { } to || !_peers.Values.Any(p => p.Actor == to) && !_bots.Any(b => b.Actor == to)) { Say(ChatKind.System, "Target another player to follow them."); return; }
        if (player.GlobalPosition.DistanceTo(At(to)) > FollowStart) { Say(ChatKind.System, $"{to.Name} is too far away to follow."); return; }
        StopFollowing(quietly: true);
        player.Autorun = false;
        if (player.IsSitting) player.SetSitting(false);
        _followed = to.Id;
        _footsteps.Clear();
        _footsteps.Enqueue(_lastFootstep = At(to));
        (_stuckFor, _stuckAt, _closeEnough) = (0f, player.GlobalPosition, false);
        player.TookOver -= TakeOver;
        player.TookOver += TakeOver;
        player.Following = new(Vector3.Zero, 0);
        Say(ChatKind.System, $"You follow {to.Name}. Move or type /follow to stop.");
    }

    private void TakeOver() => StopFollowing();

    private void StopFollowing(bool quietly = false)
    {
        if (_followed == null) return;
        _followed = null;
        _footsteps.Clear();
        if (_world.Player is { } player) player.Following = null;
        if (!quietly) Say(ChatKind.System, "You no longer follow anybody.");
    }

    private void TickFollowing(float dt)
    {
        if (_followed == null || _world.Player is not { } player) return;
        if (Leader() is not { IsAlive: true } leader || !Character.IsAlive || player.IsSitting || player.IsLying) { StopFollowing(); return; }
        Vector3 here = player.GlobalPosition, there = At(leader);
        float apart = here.DistanceTo(there);
        if (apart > FollowMost || leader.Unseen) { StopFollowing(quietly: true); Say(ChatKind.System, $"You have lost {leader.Name}."); return; }
        if (there.DistanceTo(_lastFootstep) > 1f) _footsteps.Enqueue(_lastFootstep = there);
        _closeEnough = apart < (_closeEnough ? FollowAgain : FollowGap);
        if (_closeEnough)
        {
            // The steps up to here are done.
            _footsteps.Clear();
            _footsteps.Enqueue(_lastFootstep = there);
            player.Following = new(Vector3.Zero, 0);
            (_stuckFor, _stuckAt) = (0f, here);
            return;
        }
        while (_footsteps.Count > 1 && Level(_footsteps.Peek() - here).Length() < .8f) _footsteps.Dequeue();
        Vector3 next = _footsteps.Peek(), way = Level(next - here);
        int rise = next.Y - here.Y is > .8f ? 1 : next.Y - here.Y < -.8f ? -1 : 0;
        player.Following = new(way.Length() > .1f ? way.Normalized() : Vector3.Zero, rise);
        if (here.DistanceTo(_stuckAt) > 1f || !player.GoesOn) (_stuckFor, _stuckAt) = (0f, here);
        else if ((_stuckFor += dt) > FollowStuck) { StopFollowing(quietly: true); Say(ChatKind.System, $"You cannot get to {leader.Name}."); }
    }

    private static Vector3 Level(Vector3 v) => new(v.X, 0f, v.Z);
}
