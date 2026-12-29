using CampCheck.Game.Content;
using CampCheck.Game.Combat;
using CampCheck.Game.Items;
using CampCheck.Net;
using CampCheck.Shared;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck;

// Corpses of players on a server. This game keeps its own player's, and tells the server where they lie. Others can resurrect
// that player, who may be in any zone by then, and drag a corpse with the player's leave. docs/reference/online.md.
public partial class GameplaySession
{
    /// <summary>Somebody calls the player back to a corpse. The player answers.</summary>
    internal InvitePrompt RaisePrompt { get; } = new(.12f);
    private bool _gravesChanged = true, _arrived;
    private (string By, string Corpse, string Spell)? _raiseCall;

    private void ShareGraves(OnlineClient net)
    {
        AddChild(RaisePrompt);
        RaisePrompt.Answered += AnswerRaise;
        Graves.Appeared += (_, _) => _gravesChanged = true;
        Graves.Vanished += _ => _gravesChanged = true;
        net.Rescued += HearGraves;
        WentOffline += () => net.Rescued -= HearGraves;
    }

    private void TickGraves()
    {
        if (!_arrived)
        {
            _arrived = true;
            if (Graves.All.Exists(c => c.CalledWith != null && IsHere(c))) FollowCall();
            // A journey that failed is not made up for later.
            foreach (var c in Graves.All) (c.CalledBy, c.CalledWith) = (null, null);
        }
        if (!_gravesChanged) return;
        _gravesChanged = false;
        var all = Graves.All.OrderBy(c => c.Age).Take(100).ToList();
        Online?.Tell(Msg.Graves, w =>
        {
            w.Write((byte)all.Count);
            foreach (var c in all) new Grave(c.Id, ZoneCopy.KeyOf(c.Zone), c.Name, c.Model, c.Height, At(c), c.Yaw, c.CanRaise, Player.WornGear.Of(c).Items, c.Face).Write(w);
        });
    }

    private void HearGraves(Msg kind, BinaryReader r)
    {
        if (!IsInstanceValid(RaisePrompt)) return;
        if (kind == Msg.GraveMoved)
        {
            string id = r.ReadString(), zone = r.ReadString();
            Vector3 to = new(r.ReadFinite(), r.ReadFinite(), r.ReadFinite());
            if (Graves.All.Find(c => c.Id == id) is not { } moved) return;
            moved.Zone = zone;
            Graves.Move(moved, to.X, to.Y, to.Z);
            WorldChanged?.Invoke();
            return;
        }
        (string by, string corpse, string spell) = (r.ReadString(), r.ReadString(), r.ReadString());
        if (by == "" || Graves.All.Find(c => c.Id == corpse) is not { CanRaise: true } mine || RaiseSpells.Get(spell) is not { } ability)
        {
            if (_raiseCall != null) Say(ChatKind.System, "The call to your corpse has faded.");
            _raiseCall = null;
            RaisePrompt.Hide();
            return;
        }
        _raiseCall = (by, corpse, spell);
        string back = ability.RestoresPercent > 0 && mine.Debt > 0 ? $"  ·  takes away {ability.RestoresPercent}% of its debt" : "";
        RaisePrompt.Ask($"{by} wants to resurrect you", ZoneNames.Of(ZoneCopy.KeyOf(mine.Zone)) + back, "Return", "Stay here");
    }

    private void AnswerRaise(bool yes)
    {
        RaisePrompt.Hide();
        if (_raiseCall is not { } call) return;
        _raiseCall = null;
        Online?.Tell(Msg.RaiseAnswer, w => w.Write(yes));
        if (!yes || Graves.All.Find(c => c.Id == call.Corpse) is not { } corpse) return;
        (corpse.CalledBy, corpse.CalledWith) = (call.By, call.Spell);
        // The dead first have to get up, which ReturnToLife does.
        if (Character.IsAlive) FollowCall();
        else _released = true;
    }

    /// <summary>Goes to the corpse that the player has been called to. In another zone the rest happens on arrival.</summary>
    private bool FollowCall()
    {
        if (Graves.All.Find(c => c.CalledWith != null) is not { } corpse) return false;
        if (!IsHere(corpse))
        {
            if (WhyNotPort(corpse.Zone) is { } why)
            {
                (corpse.CalledBy, corpse.CalledWith) = (null, null);
                ShowMessage(why, 4.0);
                return false;
            }
            WorldChanged?.Invoke();
            TravelBySpell(corpse.Zone, null);
            return true;
        }
        var spell = RaiseSpells.Get(corpse.CalledWith!);
        string by = corpse.CalledBy ?? "";
        (corpse.CalledBy, corpse.CalledWith) = (null, null);
        if (spell == null || !corpse.CanRaise) return false;
        Raise(corpse, spell, by);
        return true;
    }

    /// <summary>The nearest corpse of another player.</summary>
    private Remains? OthersCorpse(float reach)
    {
        Vector3 at = _world.Player?.GlobalPosition ?? Vector3.Zero;
        float Off(Remains c) => at.DistanceTo(new Vector3(c.X, c.Y, c.Z));
        return _bodies.Values.Where(b => b.Named).Select(b => b.What).Where(c => Off(c) <= reach).MinBy(Off);
    }

    private bool RaiseOther(AbilityDef spell)
    {
        if (Online == null || OthersCorpse(RaiseReachMeters) is not { } corpse) return false;
        Online.Tell(Msg.RaiseAsk, w => { w.Write(corpse.Id); w.Write(spell.Id); });
        return true;
    }

    private bool DragOther()
    {
        if (Online == null || OthersCorpse(DragReachMeters) is not { } corpse) return false;
        Online.Tell(Msg.DragGrave, w => { w.Write(corpse.Id); w.Write(false); });
        return true;
    }

    private void Consent(string name)
    {
        if (Online == null) { Say(ChatKind.System, "There is nobody else here."); return; }
        if (name.Length == 0 && PersonAt(Target) is { } person) name = person.Name;
        if (name.Length is 0 or > 64) { Say(ChatKind.System, "/consent name lets another player drag your corpses until you log out."); return; }
        Online.Tell(Msg.Consent, w => w.Write(name));
    }
}
