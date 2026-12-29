using CampCheck.Net;
using CampCheck.UI;
using Godot;

namespace CampCheck;

// Game masters, petitions and what the staff of a server does to the player. The server decides about all of it; this only asks, shows it and
// obeys. docs/reference/game-masters.md.
public partial class GameplaySession
{
    /// <summary>The player's own rank on this server, and what others see of it.</summary>
    internal StaffRank StaffRank { get; private set; }
    internal bool StaffHidden { get; private set; }
    /// <summary>The staff has them stand still.</summary>
    internal bool IsFrozen { get; private set; }
    internal PetitionWindow Petitions { get; private set; } = null!;
    internal ShareTellsWindow Sharing { get; private set; } = null!;

    private void MakePetitions()
    {
        Sharing = new ShareTellsWindow { Share = ShareTells };
        Petitions = NewPetitions();
    }

    /// <summary>Whose tells this computer remembers: those of this character on this server.</summary>
    private string TellOwner => $"{Online?.World} {Character.Name}";

    private void ShareTells(int number, IReadOnlyList<KeptTell> tells)
        => Online?.Tell(Msg.ShareTells, w =>
        {
            w.Write(number);
            w.Write((ushort)tells.Count);
            foreach (var t in tells) { w.Write(t.With); w.Write(t.Mine); w.Write(t.Text!); }
        });

    private PetitionWindow NewPetitions() => new()
    {
        ShareTells = number => Sharing.Open(number, TellMemory.Of(TellOwner)),
        TakeBack = number => ShareTells(number, []),
        Command = line => ChatInput(line),
        Watch = on => { if (Online != null) TellStaff("watch", on ? "on" : "off"); },
        Whisper = name => { Chat.Begin($"/tell {name} "); UpdateInputState(); },
    };

    private void ShareStaff(OnlineClient net)
    {
        net.Staffed += HearStaff;
        WentOffline += () => { net.Staffed -= HearStaff; ChatUI.Staff = StaffRank.None; };
    }

    private void TellStaff(string verb, string arg)
    {
        ushort creature = Target is { IsPlayer: false, Number: > 0 } npc ? npc.Number : (ushort)0;
        Online!.Tell(Msg.Staff, w => { w.Write(verb); w.Write(arg.Length > Staff.MostArg ? arg[..Staff.MostArg] : arg); w.Write(creature); });
    }

    /// <summary>Petitions and the commands of the staff. False when it is none of them.</summary>
    private bool StaffInput(string cmd, string arg)
    {
        if (cmd == "/sharetells")
        {
            if (Online == null) Say(ChatKind.System, "Only a server has game masters.");
            else if (arg.Equals("off", StringComparison.OrdinalIgnoreCase)) ShareTells(0, []);
            else Sharing.Open(0, TellMemory.Of(TellOwner));
            return true;
        }
        string? verb = cmd switch
        {
            "/petition" => "petition", "/report" => "report",
            // With the debug tools these two are as they always were.
            "/kill" when !Escape.DebugEnabled && StaffRank >= StaffRank.Senior => "slay",
            "/repop" when !Escape.DebugEnabled && StaffRank >= StaffRank.GameMaster => "repop",
            _ => Staff.Commands.GetValueOrDefault(cmd),
        };
        if (verb == null) return false;
        if (Online == null) { Say(ChatKind.System, "Only a server has game masters."); return true; }
        string? target = Target is { IsPlayer: true } other ? other.Name : null;
        if (target != null) arg = arg.Replace("%t", target, StringComparison.OrdinalIgnoreCase);
        if (arg == "" && target != null && verb is not ("petition" or "petitions" or "report" or "players" or "tag" or "hide" or "travel" or "announce" or "log" or "repop" or "slay")) arg = target;
        // The window has it all. Somebody of the staff finds only what others ask there, so their own petition is told in the chat.
        if (arg == "" && (verb == "petitions" && StaffRank != StaffRank.None || verb == "petition" && StaffRank == StaffRank.None)) { Petitions.Toggle(); return true; }
        TellStaff(verb, arg);
        return true;
    }

    private void HearStaff(Msg kind, BinaryReader r)
    {
        if (!IsInstanceValid(Petitions)) return;
        switch (kind)
        {
            case Msg.Staff:
                StaffRank = (StaffRank)r.ReadByte();
                r.ReadBoolean();
                (StaffHidden, IsFrozen) = (r.ReadBoolean(), r.ReadBoolean());
                ChatUI.Staff = StaffRank;
                if (Online != null) Online.Rank = StaffRank;
                HeedStaff();
                // Nothing can hurt somebody who cannot fight back.
                Character.Warded = StaffHidden || IsFrozen;
                if (Character.Warded && Combat.IsAutoAttacking) Combat.StopAutoAttack();
                if (IsFrozen) StopFollowing();
                UpdateInputState();
                break;
            case Msg.TellSent:
                TellMemory.Keep(TellOwner, new(DateTime.UtcNow, r.ReadString(), true, r.ReadString()));
                break;
            case Msg.Petitions:
                if (StaffView.Unpack(r.ReadText()) is { } view) Petitions.Know(view);
                break;
            case Msg.StaffMove:
                string place = r.ReadString();
                bool exact = r.ReadBoolean();
                if (exact)
                {
                    Vector3 at = new(r.ReadFinite(), r.ReadFinite(), r.ReadFinite());
                    if (!StaysHere(place)) break;
                    StopFollowing();
                    MovePlayer(at, "GameMaster");
                    TellPlace();
                }
                // The rules for journeys are the server's here, not those for spells and paths.
                else if (!StaysHere(place)) { WorldChanged?.Invoke(); TravelRequested?.Invoke(place, null); }
                break;
            case Msg.StaffHeal:
                if (!Character.IsAlive) break;
                foreach (var harm in Character.ActiveEffects.Where(e => e.IsDebuff).ToList()) Character.RemoveEffect(harm.Id);
                Character.SetHp(Character.MaxHp);
                Character.RestoreMana(Character.MaxMana);
                break;
        }
    }
}
