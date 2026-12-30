using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Net;
using CampCheck.Shared;
using CampCheck.UI;
using CampCheck.World;
using Godot;
using WorldTouch = CampCheck.Game.Combat.CombatEngine.WorldTouch;

namespace CampCheck;

// Spells that move somebody, change their size, call a corpse, or let the caster look elsewhere. They arrive in the game of
// whoever they land on, so those on other players work over the server like any other help. docs/reference/class-spells.md
public partial class GameplaySession
{
    private const double AnswerSeconds = 60;
    private const int LeastSacrifice = 46, MostSacrifice = 60;
    internal const int EssenceEmerald = 9963;
    private const float EyeSpeed = 9f, EyeTurn = 2.4f, EyeRoom = .4f, StepAway = .75f;

    /// <summary>Asks whether the player lets somebody else's spell work on them.</summary>
    internal InvitePrompt SpellPrompt { get; } = new(.2f);
    private (Action Yes, double Until)? _spellAsk;
    /// <summary>Whom the player has asked to give their life, and until when they can answer.</summary>
    private readonly Dictionary<ushort, double> _sacrifices = new();

    /// <summary>Feet that a spell has made of the player, or 0 for their own size. Changing zones ends it.</summary>
    private float _spellSize;
    internal float SpellSizeForTest => _spellSize;

    private (Vector3 At, float Reach, HashSet<string> Known)? _sentinel;

    private bool _fliesEye;
    private SpawnedNpc? _seesFor;
    private Vector3 _eye, _sightFrom;
    private float _eyesYaw;

    private static double Seconds => Time.GetTicksMsec() / 1000.0;

    private void WireWorldSpells()
    {
        AddChild(SpellPrompt);
        SpellPrompt.Answered += yes =>
        {
            SpellPrompt.Hide();
            var ask = _spellAsk;
            _spellAsk = null;
            if (yes && ask is { } open && open.Until >= Seconds && Character.IsAlive) open.Yes();
        };
        Combat.SafePoint = () => ZoneExits.SafePoint(EqAssetsIndex.CleanKey(_world.ZoneCode));
        Combat.WorldTouched += touch => TouchWorld(null, touch);
    }

    /// <summary>What speaks against a spell before it is cast, or null.</summary>
    private string? WhyNoWorldSpell(AbilityDef ability)
    {
        if (!CombatEngine.NeedsSomebodyElse(ability) || Combat.AllyTarget is not { } ally) return null;
        if (ability.Spell!.Has(CombatEngine.CallHero)) return Parties.Own?.Members.Contains(ally.Player) == true ? null : $"{ally.Player.Name} is not in your group.";
        if (ally.Aid == null) return $"{ally.Player.Name} is a test player and does not leave you.";
        if (!ability.Spell.Has(CombatEngine.Sacrifice)) return null;
        return ally.Player.Level < LeastSacrifice ? $"{ally.Player.Name} is not a worthy sacrifice." : ally.Player.Level > MostSacrifice ? $"{ally.Player.Name} is too powerful to be a sacrifice." : null;
    }

    /// <param name="on">The test player it lands on, or null for the player.</param>
    private void TouchWorld(TestPlayer? on, WorldTouch touch)
    {
        switch (touch.Kind)
        {
            case CombatEngine.CallHero when touch.Caster != (on?.Engine ?? Combat):
                var (x, y, z) = touch.Caster.Place;
                Bring(on, new Vector3(x, y, z), null);
                break;
            case CombatEngine.Evacuate when Combat.SafePoint?.Invoke() is { } safe && LandingHere(safe) is { } spot: Bring(on, spot.At, spot.Yaw); break;
            case CombatEngine.ChangeSize: ChangeSize(on, touch.Value); break;
            case CombatEngine.Translocate when on == null && (touch.Caster != Combat || touch.Ability == null): OfferTravel(touch); break;
            case CombatEngine.Sacrifice when touch.Caster != Combat && on == null: OfferSacrifice(touch); break;
            // What follows is only for whoever sits in front of the screen.
            case var _ when on != null: break;
            case CombatEngine.SenseUndead: TurnToNearest(touch, m => m.IsUndead, "undead"); break;
            case CombatEngine.SenseSummoned: TurnToNearest(touch, m => m.IsSummoned, "summoned creatures"); break;
            case CombatEngine.SenseAnimals: TurnToNearest(touch, m => m.IsAnimal, "animals"); break;
            case CombatEngine.TrueNorth: Turn(YawOf(0f)); break;
            case CombatEngine.Sentinel: PlaceSentinel(touch.Spell.AreaMeters); break;
            case CombatEngine.SummonCorpse: SummonCorpse(touch.Value); break;
            case CombatEngine.EndRain: EndRain(); break;
            case CombatEngine.BindSight: LookThrough(touch.Spell.TargetType == CombatEngine.PetTarget ? Combat.Pet is { } pet ? BodyOf(pet) : null : Target); break;
            case CombatEngine.FlyingEye: SendEye(); break;
        }
    }

    // ------------------------------------------------------------------------------------------------ moving and sizes

    private void Bring(TestPlayer? bot, Vector3 at, float? yaw)
    {
        if (bot != null)
        {
            Place(bot.Actor, at);
            bot.Goal = at;
            // The group stays where the spell put it, instead of walking back.
            if (bot.Band is { Raid: false } band) band.Camp = at;
            bot.Engine.SetPlayerPosition(at.X, at.Y, at.Z);
            return;
        }
        if (_world.Player is not { } player) return;
        Jump(at, yaw ?? player.FacingYaw, () => { MovePlayer(at); if (yaw is { } way) Turn(way); });
    }

    private void Turn(float yaw)
    {
        _world.Player?.SetFacingYaw(yaw);
        _world.CameraRig.AddYaw(yaw - Mathf.Pi - _world.CameraRig.Yaw);
    }

    /// <summary>EverQuest's rule: whole feet, and nobody gets smaller than a gnome or taller than an ogre.</summary>
    internal static float Resized(float size, int percent)
    {
        float least = ClassicHeights.GetHeightFeet(RaceId.Gnome), most = ClassicHeights.GetHeightFeet(RaceId.Ogre), part = percent / 100f;
        if (part < 1f && size > least)
        {
            size = size == most ? 8f : size is 5.5f or 6f ? 5f : size;
            return Math.Max(least, MathF.Floor(size * part - .5f));
        }
        return part > 1f && size < most ? Math.Min(most, MathF.Floor(size * part + .5f)) : size;
    }

    private void ChangeSize(TestPlayer? bot, int percent)
    {
        if (bot != null)
        {
            float now = Resized(bot.Actor.Def.HeightFeet, percent);
            if (now == bot.Actor.Def.HeightFeet) return;
            bot.Actor.Def.HeightFeet = now;
            Actors.ReplaceActor(bot.Actor);
            return;
        }
        float own = IllusionBody(_shownRace, _draft.Gender)?.Size ?? ClassicHeights.GetHeightFeet(_draft.Race), before = _spellSize > 0f ? _spellSize : own, after = Resized(before, percent);
        if (after == before) { ShowMessage(percent < 100 ? "You cannot get any smaller." : "You cannot get any bigger."); return; }
        _spellSize = after == own ? 0f : after;
        _world.Player?.Resize(after);
        Equipment?.Refresh(Character);
        Actors.InvalidateMarker();
    }

    private void OfferTravel(WorldTouch touch)
    {
        var place = touch.Spell.Destination;
        string where = ZoneExits.NameOf(EqAssetsIndex.CleanKey(place?.Zone ?? Home.Zone));
        string detail = $"{touch.Spell.Name}  ·  to {where}";
        if (touch.Caster != Combat) { AskForSpell($"{touch.Caster.Player.Name} wants to send you away", detail, "Go", Go); return; }
        double until = Seconds + AnswerSeconds;
        // The spell has to end before its caster can leave.
        _sure.Ask(Question.LeaveBySpell, "Do you want to leave?", detail, "Go", "Stay here", () => Callable.From(Go).CallDeferred(), still: () => Character.IsAlive && Seconds < until);

        void Go()
        {
            Combat.CancelCast();
            if (place != null) TravelBySpell(place.Zone, place);
            else TravelBySpell(Home.Zone, Home.Place);
        }
    }

    private void OfferSacrifice(WorldTouch touch)
    {
        if (Character.Level is < LeastSacrifice or > MostSacrifice || touch.Ability is not { } ability || touch.Caster.Aid is not FarAid far) return;
        AskForSpell($"{touch.Caster.Player.Name} asks for your life", "You die, and they get an Essence Emerald", "Die", () =>
        {
            far.Port(AidKind.Sacrificed, ability, 0f);
            Combat.GiveLife();
        });
    }

    private void AskForSpell(string title, string detail, string yes, Action then)
    {
        if (_spellAsk != null || !Character.IsAlive) return;
        _spellAsk = (then, Seconds + AnswerSeconds);
        SpellPrompt.Ask(title, detail, yes, "Stay here");
    }

    /// <summary>Somebody has given their life for the player's spell.</summary>
    private void TakeSacrifice(ushort from, Peer peer)
    {
        if (!_sacrifices.Remove(from, out double until) || until < Seconds || ItemDatabase.Get(DroppedItems.FindId(EssenceEmerald) ?? "") is not { } emerald) return;
        Character.Inventory.Grant(emerald.Id);
        ShowMessage($"{peer.Look.Name} gives their life. You hold an {emerald.Name}.", 5.0);
        Sheet.UpdateBag();
        WorldChanged?.Invoke();
    }

    /// <summary>Notes whom the player's own Sacrifice was cast on, so that nothing else can bring an emerald.</summary>
    private void NoteSacrifice(AbilityDef ability, CombatEngine friend)
    {
        if (ability.Spell?.Has(CombatEngine.Sacrifice) != true) return;
        foreach (var (id, peer) in _peers) if (peer.Engine == friend) _sacrifices[id] = Seconds + AnswerSeconds + 5;
    }

    // ------------------------------------------------------------------------------------------------ corpses and weather

    private void SummonCorpse(int most)
    {
        if (_world.Player is not { } player) return;
        Vector3 at = player.GlobalPosition;
        if (Target != null && PersonAt(Target) is { } person)
        {
            if (Parties.Own?.Members.Contains(person) != true) ShowMessage($"{person.Name} is not in your group.");
            else if (person.Level > most) ShowMessage($"{person.Name} is too powerful for this spell.");
            else if (_bodies.Values.Where(b => b.Named && b.What.Name == person.Name + "'s corpse").Select(b => b.What).MinBy(b => at.DistanceTo(new Vector3(b.X, b.Y, b.Z))) is not { } theirs)
                ShowMessage($"You cannot sense a corpse of {person.Name} in this zone.");
            else Online?.Tell(Msg.DragGrave, w => { w.Write(theirs.Id); w.Write(true); });
            return;
        }
        if (Character.Level > most) { ShowMessage("You are too powerful for this spell."); return; }
        if (Nearest() is not { } own) { ShowMessage("You cannot sense a corpse of yours in this zone."); return; }
        Graves.Move(own, at.X, at.Y, at.Z);
        ShowMessage("You summon your corpse.", 4.0);
        WorldChanged?.Invoke();
    }

    private void EndRain()
    {
        if (_world.Sky.Mood.Indoors || Weather.At(_world.Sky.WeatherArea).Kind == Falling.Dry) { ShowMessage("The sky is clear already."); return; }
        if (Online != null) Online.Tell(Msg.RainEnds, _ => { });
        else Weather.End(_world.ZoneCode, GameClock.Exact);
        ShowMessage("The sky clears.");
    }

    // ------------------------------------------------------------------------------------------------ senses

    private void TurnToNearest(WorldTouch touch, Func<CombatMob, bool> fits, string what)
    {
        if (_world.Player is not { } player) return;
        Vector3 at = player.GlobalPosition;
        var near = Combat.Mobs.Where(m => m.IsAlive && fits(m) && m.DistanceTo(at.X, at.Y, at.Z) <= touch.Spell.AreaMeters).MinBy(m => m.DistanceTo(at.X, at.Y, at.Z));
        if (near == null) { ShowMessage($"You do not sense any {what} nearby."); return; }
        Turn(MathF.Atan2(near.X - at.X, near.Z - at.Z));
        ShowMessage($"You sense {what} in this direction.");
    }

    private IEnumerable<SpawnedNpc> CreaturesWithin(Vector3 at, float reach) => Content.Npcs.Where(n => n.IsAlive && At(n).DistanceTo(at) <= reach);

    private void PlaceSentinel(float reach)
    {
        if (_world.Player is not { } player) return;
        Vector3 at = player.GlobalPosition;
        _sentinel = (at, reach, CreaturesWithin(at, reach).Select(n => n.Id).ToHashSet());
        ShowMessage("A sentinel watches this place.");
    }

    private void LookThrough(SpawnedNpc? eyes)
    {
        if (eyes is not { IsAlive: true }) { ShowMessage("You have no valid target."); EndSight(); return; }
        if (_seesFor == null) _sightFrom = _world.Player?.GlobalPosition ?? Vector3.Zero;
        (_seesFor, _fliesEye, _eyesYaw) = (eyes, false, eyes.Yaw);
        Actors.SeenThrough = eyes.Id;
        _world.CameraRig.AddYaw(eyes.Yaw - Mathf.Pi - _world.CameraRig.Yaw);
    }

    private void SendEye()
    {
        if (_world.Player is not { } player) return;
        EndSight(keep: true);
        _fliesEye = true;
        _sightFrom = player.GlobalPosition;
        _eye = _sightFrom + Vector3.Up * player.EyeHeight;
        _world.CameraRig.AddYaw(player.FacingYaw - Mathf.Pi - _world.CameraRig.Yaw);
        ShowMessage("You look through the eye. Move to fly it, jump to come back.", 5.0);
    }

    /// <param name="keep">Another spell of sight takes over, so the spell itself stays.</param>
    private void EndSight(bool keep = false)
    {
        if (_seesFor == null && !_fliesEye) return;
        (_seesFor, _fliesEye) = (null, false);
        Actors.SeenThrough = null;
        if (keep) return;
        _world.CameraRig.Elsewhere = null;
        foreach (string id in Character.ActiveEffects.Where(e => e.SharesSight).Select(e => e.Id).ToList()) Character.RemoveEffect(id);
    }

    private void TickWorldSpells(float dt)
    {
        if (_spellAsk is { } ask && (ask.Until < Seconds || !Character.IsAlive))
        {
            _spellAsk = null;
            SpellPrompt.Hide();
        }
        if (_sentinel is { } watch)
        {
            var here = CreaturesWithin(watch.At, watch.Reach).ToList();
            if (here.Find(n => !watch.Known.Contains(n.Id)) is { } comer)
            {
                _sentinel = null;
                ShowMessage($"{comer.Name} has set off your sentinel.", 5.0);
            }
            else watch.Known.IntersectWith(here.Select(n => n.Id));
        }
        if (_seesFor == null && !_fliesEye || _world.Player is not { } player) return;
        if (!Character.IsAlive || !Character.SharesSight || player.GlobalPosition.DistanceTo(_sightFrom) > StepAway || _seesFor is { IsAlive: false } || _seesFor is { } seen && seen != Target && !StillHere(seen)) { EndSight(); return; }
        if (_seesFor is { } eyes)
        {
            // The view turns with the creature, and the mouse looks around from there.
            _world.CameraRig.AddYaw(Mathf.AngleDifference(_eyesYaw, eyes.Yaw));
            _eyesYaw = eyes.Yaw;
            _world.CameraRig.Elsewhere = (At(eyes) + Vector3.Up * eyes.Def.HeightFeet * ClassicHeights.MetersPerFoot * .85f, true);
            return;
        }
        if (GetViewport().GuiGetFocusOwner() is not (LineEdit or TextEdit)) FlyEye(dt);
        if (_fliesEye) _world.CameraRig.Elsewhere = (_eye, true);
    }

    private bool StillHere(SpawnedNpc npc) => Content.FindNpc(npc.Id) == npc || _peers.Values.Any(p => p.Actor == npc) || _bots.Any(b => b.Actor == npc) || PetAt(npc) != null;

    private void FlyEye(float dt)
    {
        static float Pull(GameAction one, GameAction other) => (KeyBindings.Held(one) ? 1f : 0f) - (KeyBindings.Held(other) ? 1f : 0f);
        if (KeyBindings.Held(GameAction.Jump)) { EndSight(); return; }
        _world.CameraRig.AddYaw(Pull(GameAction.TurnLeft, GameAction.TurnRight) * EyeTurn * dt);
        Basis look = _world.CameraRig.Camera.GlobalBasis;
        MoveEye((-look.Z * Pull(GameAction.MoveForward, GameAction.MoveBack) + look.X * Pull(GameAction.StrafeRight, GameAction.StrafeLeft)).LimitLength() * EyeSpeed * dt);
    }

    /// <summary>The eye stops before walls, and slides along them.</summary>
    internal void MoveEye(Vector3 step)
    {
        var space = _world.WorldRoot.GetWorld3D()?.DirectSpaceState;
        for (int tries = 0; tries < 3 && step.LengthSquared() > 1e-8f && space != null; tries++)
        {
            using var query = PhysicsRayQueryParameters3D.Create(_eye, _eye + step + step.Normalized() * EyeRoom, 1 | ZoneDoors.SolidLayer);
            if (_world.Player is { } player) query.Exclude = [player.GetRid()];
            var wall = space.IntersectRay(query);
            if (wall.Count == 0) { _eye += step; return; }
            step = step.Slide(wall["normal"].AsVector3());
        }
    }

    internal (bool Flies, Vector3 At, SpawnedNpc? Through) SightForTest => (_fliesEye, _eye, _seesFor);
}
