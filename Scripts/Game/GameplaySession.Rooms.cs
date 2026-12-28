using CampCheck.Game.Items;
using CampCheck.Game.Social;
using CampCheck.Net;
using CampCheck.UI;

namespace CampCheck;

// The chat channels the player has joined, links to items in chat, the sound of a tell, and hidden corpses. docs/reference/social.md.
public partial class GameplaySession
{
    private const float CorpseLookSeconds = .25f;
    private float _corpseLookIn;
    private TellChime _chime = null!;

    private void ShareRooms(OnlineClient net)
    {
        net.Roomed += HearRoom;
        TreeExiting += () => net.Roomed -= HearRoom;
    }

    /// <summary>As soon as the player is in the world. The server may have started again, or forgotten somebody who was away for long.</summary>
    internal void ReturnToRooms()
    {
        foreach (string room in Persona.Rooms) AskToJoin(room, back: true);
    }

    private void InitializeRooms()
    {
        AddChild(_chime = new TellChime());
        Chat.Rooms = () => Persona.Rooms.Select(ChatRooms.NameOf).ToArray();
        Chat.CardsOf = id => ItemDatabase.Get(id) is { } item ? ItemCards.For(Character, item) : [];
        Action<string> link = Chat.Insert;
        HoverCard.Linked = link;
        Action<ItemSight> open = sight => ItemPanels.Open(sight);
        HoverCard.Opened = open;
        TreeExiting += () =>
        {
            if (HoverCard.Linked == link) HoverCard.Linked = null;
            if (HoverCard.Opened == open) HoverCard.Opened = null;
        };
    }

    private void AskToJoin(string room, bool back) => Online?.Tell(Msg.RoomJoin, w => { w.Write(ChatRooms.NameOf(room)); w.Write(ChatRooms.PasswordOf(room)); w.Write(back); });

    private int RoomAt(string name) => Array.FindIndex(Persona.Rooms, r => ChatRooms.NameOf(r).Equals(name, StringComparison.OrdinalIgnoreCase));

    /// <summary>A channel by its number or name, or null after telling the player.</summary>
    private string? RoomBy(string word)
    {
        int at = int.TryParse(word, out int number) ? number - 1 : RoomAt(word);
        if (at >= 0 && at < Persona.Rooms.Length) return ChatRooms.NameOf(Persona.Rooms[at]);
        Say(ChatKind.System, word == "" ? "Which channel? /list shows yours." : $"You are not in a channel {word}. /list shows yours.");
        return null;
    }

    private void Forget(string name)
    {
        if (RoomAt(name) is >= 0 and var at) Persona.Rooms = [.. Persona.Rooms.Where((_, i) => i != at)];
        WorldChanged?.Invoke();
    }

    private void HearRoom(Msg kind, BinaryReader r)
    {
        if (!IsInstanceValid(Chat)) return;
        string name = r.ReadString();
        int at = RoomAt(name);
        switch (kind)
        {
            case Msg.RoomJoin:
                string problem = r.ReadString(), password = r.ReadString();
                bool back = r.ReadBoolean();
                if (problem != "")
                {
                    if (back) Forget(name);
                    Say(ChatKind.System, problem);
                    return;
                }
                string room = ChatRooms.Pack(name, password);
                Persona.Rooms = at < 0 ? [.. Persona.Rooms, room] : [.. Persona.Rooms.Select((old, i) => i == at ? room : old)];
                if (!back) Say(ChatKind.Channel, $"You are in {name}, channel {RoomAt(name) + 1}. Talk there with /{RoomAt(name) + 1} and your message.");
                WorldChanged?.Invoke();
                break;
            case Msg.RoomLeave: Forget(name); break;
            case Msg.RoomSay:
                string speaker = r.ReadString(), text = r.ReadString();
                if (at >= 0 && !Social.Ignores(speaker)) Say(ChatKind.Channel, $"{speaker} tells {name}:{at + 1}, “{text}”");
                break;
            case Msg.RoomInvite:
                string by = r.ReadString();
                if (!Social.Ignores(by) && at < 0) Say(ChatKind.Channel, $"{by} invites you to the channel {name}. Type /join {ChatRooms.Pack(name, r.ReadString())} to go there.");
                break;
        }
    }

    private void RoomCommand(string cmd, string arg)
    {
        if (Online is not { } net) { Say(ChatKind.System, "Channels need a server."); return; }
        string[] words = arg.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        switch (cmd)
        {
            case "/join":
                string[] all = arg.Split([',', ' '], StringSplitOptions.RemoveEmptyEntries);
                if (all.Length == 0) Say(ChatKind.System, "Usage: /join name or /join name:password");
                foreach (string wanted in all.Take(ChatRooms.Most))
                    if (!ChatRooms.IsName(ChatRooms.NameOf(wanted)) || !ChatRooms.IsPassword(ChatRooms.PasswordOf(wanted))) Say(ChatKind.System, ChatRooms.NameRule);
                    else AskToJoin(wanted, back: false);
                break;
            case "/leavechannel":
                if (RoomBy(arg) is not { } left) break;
                net.Tell(Msg.RoomLeave, w => w.Write(left));
                Forget(left);
                Say(ChatKind.Channel, $"You have left {left}.");
                break;
            case "/list":
                if (arg != "") { if (RoomBy(arg) is { } listed) net.Tell(Msg.RoomList, w => w.Write(listed)); }
                else Say(ChatKind.System, Persona.Rooms.Length == 0 ? "You are in no channel. /join name opens or enters one."
                    : "Your channels: " + string.Join(", ", Persona.Rooms.Select((r, i) => $"{i + 1} {ChatRooms.NameOf(r)}")) + ". /list 1 tells who is there.");
                break;
            case "/chat":
                if (words.Length < 2 || !Enum.TryParse<RoomRule>(words[0], true, out var rule) || int.TryParse(words[0], out _) || words.Length < 3 && rule != RoomRule.Password)
                { Say(ChatKind.System, "Usage: /chat invite, kick or owner, then the channel and a name · /chat password channel [password]"); break; }
                if (RoomBy(words[1]) is { } ruled) net.Tell(Msg.RoomRule, w => { w.Write(ruled); w.Write((byte)rule); w.Write(words.ElementAtOrDefault(2) ?? ""); });
                break;
        }
    }

    private void TalkInRoom(int number, string text)
    {
        if (Online is not { } net) { Say(ChatKind.System, "Channels need a server."); return; }
        if (RoomBy(number.ToString()) is not { } name) return;
        net.Tell(Msg.RoomSay, w => { w.Write(name); w.Write(text.Length > Wire.MaxChat ? text[..Wire.MaxChat] : text); });
        Say(ChatKind.Channel, $"You tell {name}:{number}, “{text}”");
    }

    // ------------------------------------------------------------------------------------------------ the sound of a tell

    private void TellSoundCommand(string arg)
    {
        Settings.TellSound = arg.ToLowerInvariant() switch { "on" => true, "off" => false, _ => !Settings.TellSound };
        Settings.Save();
        Say(ChatKind.System, Settings.TellSound ? "A tell plays a sound." : "Tells are silent.");
        if (Settings.TellSound) _chime.Ring();
    }

    internal int ChimesForTest => _chime.Rung;

    // ------------------------------------------------------------------------------------------------ corpses out of sight

    private void HideCorpsesCommand(string arg)
    {
        CorpseView? wanted = arg.ToLowerInvariant() switch
        {
            "none" or "off" or "show" => CorpseView.None,
            "all" => CorpseView.All,
            "allbutgroup" or "group" => CorpseView.AllButGroup,
            "looted" => CorpseView.Looted,
            _ => null,
        };
        if (wanted is not { } now) { Say(ChatKind.System, "Usage: /hidecorpses all, allbutgroup, looted or none"); return; }
        Settings.HiddenCorpses = now;
        Settings.Save();
        _corpseLookIn = 0;
        Say(ChatKind.System, now switch
        {
            CorpseView.All => "You see no corpses but your own.",
            CorpseView.AllButGroup => "You see no corpses but your own and those of your group.",
            CorpseView.Looted => "Corpses vanish once you have taken something from them.",
            _ => "You see all corpses.",
        });
    }

    private void TickCorpseView(float dt)
    {
        if (Actors == null || (_corpseLookIn -= dt) > 0f) return;
        _corpseLookIn = CorpseLookSeconds;
        Actors.ShowCorpses(IsCorpseShown);
    }

    private bool IsCorpseShown(string id, string name) => Settings.HiddenCorpses switch
    {
        CorpseView.None => true,
        _ when Graves.All.Any(c => c.Id == id) => true,
        CorpseView.Looted => !Loot.Pending.Any(c => c.Id == id && c.Touched),
        CorpseView.AllButGroup => _bodies.TryGetValue(id, out var body) && body.Named && Parties.Of(Character)?.Members.Any(m => name == m.Name + "'s corpse") == true,
        _ => false,
    };
}
