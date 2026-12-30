using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Shared;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck;

// Death, corpses, binding and resurrection. See docs/reference/experience-and-death.md.
public partial class GameplaySession
{
    private const float DeathSeconds = 2.5f, LootReachMeters = 7f, DragReachMeters = 30f, RaiseReachMeters = 40f;
    private const float HealerReachMeters = 100f, LongestWaitSeconds = 120f, RaiseSeconds = 6f;
    /// <summary>What is left of health after a resurrection.</summary>
    private const float RaisedHealth = .25f;

    internal Graveyard Graves { get; } = new();

    /// <summary>A corpse this close takes the place of the dead player's body. One washed ashore or off a ship does not.</summary>
    private const float SamePlaceMeters = 3f;

    private Vector3? _lastGround;
    private ContentWorldRenderer.LastPose? _lastPose;
    private PlayerCorpse? _fresh;
    private TestPlayer? _raiser;
    private float _waited, _raising;
    private bool _released, _exhausted;

    private void WireDeath()
    {
        Combat.ZoneModifier = Experience.ZoneModifier(EqAssetsIndex.CleanKey(_world.ZoneCode));
        Graves.Appeared += (corpse, old) => { if (IsHere(corpse)) Actors.ShowCorpse(corpse, old, old ? null : _lastPose); };
        Graves.Vanished += corpse => Actors.RemoveCorpse(corpse.Id);
        Combat.PlayerBound += BindHere;
        Combat.CorpseRaised += RaiseOwn;
        Combat.CorpseSought += () => ShowMessage(Whereabouts(), 6.0);
    }

    internal bool IsHere(PlayerCorpse corpse) => ZoneCopy.KeyOf(corpse.Zone) == ZoneCopy.KeyOf(_world.Place);
    private static Vector3 At(PlayerCorpse corpse) => new(corpse.X, corpse.Y, corpse.Z);
    private float Away(PlayerCorpse corpse) => (_world.Player?.GlobalPosition ?? Vector3.Zero).DistanceTo(At(corpse));
    private PlayerCorpse? Nearest(Func<PlayerCorpse, bool>? fits = null)
        => Graves.All.Where(c => IsHere(c) && (fits == null || fits(c))).MinBy(Away);

    // ------------------------------------------------------------------------------------------------ dying

    /// <summary>Remembers where the player last stood, so that nobody's things end up in lava.</summary>
    private void NoteGround()
    {
        if (_world.Player is { IsGrounded: true, IsBurning: false, IsAboard: false } player) _lastGround = player.GlobalPosition;
    }

    private Vector3 RestingPlace()
    {
        Vector3 at = _world.Player?.GlobalPosition ?? _spawnPosition;
        if (OverboardAt() is { } sea) return sea;
        if (_world.Player?.IsBurning == true || !_world.Map.Contains(at.X, at.Z)) return _lastGround ?? _spawnPosition;
        if (_world.Player?.IsGrounded == true || _world.Regions?.Contains(at + Vector3.Up * .3f) == true) return at;
        float floor = _world.ClosestFloor(at.X, at.Z, at.Y, 1e5f, float.NaN);
        return float.IsNaN(floor) ? _lastGround ?? at : new Vector3(at.X, floor + .05f, at.Z);
    }

    private static bool IsSamePlace(Vector3 a, Vector3 b) => new Vector2(a.X - b.X, a.Z - b.Z).Length() < SamePlaceMeters;

    private void LeaveCorpse()
    {
        // The coin goes to a player who struck the last blow, and only creatures and accidents cost experience.
        bool fell = FellToRival(out ushort? slayer);
        int prize = slayer != null ? Combat.CoinsCopper : 0;
        Combat.TrySpendCoins(prize);
        Vector3 at = RestingPlace();
        RaceDef race = ClassicCharacterData.GetRace(_draft.Race);
        var corpse = new PlayerCorpse
        {
            Owner = Character.Name, Zone = _world.Place, Model = race.ModelCode(_draft.Gender), Height = race.HeightFeet, Face = (byte)_draft.FaceIndex,
            X = at.X, Y = at.Y, Z = at.Z, Yaw = _world.Player?.FacingYaw ?? 0f, Debt = fell ? 0 : Character.OweForDeath(), Copper = Combat.CoinsCopper,
        };
        Combat.TrySpendCoins(corpse.Copper);
        Character.LeaveBelongings(corpse);
        bool takesPlace = _world.Player is { } body && IsSamePlace(body.GlobalPosition, at);
        _lastPose = takesPlace ? _world.Player!.PoseNow : null;
        Graves.Add(corpse);
        _lastPose = null;
        // Only one of the two is seen.
        if (takesPlace) _world.Player!.LeaveBody();
        if (slayer is { } winner) TellFall(winner, prize, corpse);
        _fresh = corpse;
        (_waited, _raising, _released) = (0f, 0f, false);
        _raiser = null;
        Sheet.UpdateBag();
        ShowMessage("You have been slain! Your belongings stay on your corpse.", 5.0);
        if (corpse.Debt > 0) Say(ChatKind.System, $"You will earn the next {Character.ExperienceDebt:N0} experience at half the rate.");
        WorldChanged?.Invoke();
    }

    /// <summary>A cleric among the player's friends brings them back once the fight is over.</summary>
    private bool AwaitsResurrection(float step)
    {
        // Somebody calls, and the player has not answered yet.
        if (_raiseCall != null && !_released) return true;
        if (_fresh is not { } corpse || _released || (_waited += step) > LongestWaitSeconds) return _raiser is { } && EndWait();
        var healer = _bots.Where(b => b.Up && b.Band is { WithPlayer: true } && At(b.Actor).DistanceTo(At(corpse)) < HealerReachMeters && BestRaise(b) != null)
            .OrderByDescending(b => BestRaise(b)!.Level).FirstOrDefault();
        if (healer == null) return EndWait();
        if (_raiser != healer)
        {
            _raiser = healer;
            _raising = 0f;
            Say(ChatKind.System, $"{healer.Actor.Name} will resurrect you when the fight is over. Type /release to go to your bind point instead.");
        }
        AbilityDef spell = BestRaise(healer)!;
        if (healer.Band.Fighting || healer.State.Mana < spell.ManaCost) { _raising = 0f; return true; }
        if ((_raising += step) < RaiseSeconds) return true;
        healer.State.SpendMana((int)spell.ManaCost);
        return false;
    }

    private bool EndWait() { _raiser = null; return false; }

    private static AbilityDef? BestRaise(TestPlayer b) => b.Abilities.Where(a => a.HasFlag("resurrect")).MaxBy(a => a.Level);

    private void Release()
    {
        if (Character.IsAlive) { ShowMessage("You are not dead."); return; }
        _released = true;
    }

    /// <summary>The player is alive again, and has to be somewhere.</summary>
    private void ReturnToLife()
    {
        var (corpse, raiser) = (_fresh, _raiser);
        _fresh = null;
        _raiser = null;
        if (corpse != null && raiser != null) { Raise(corpse, BestRaise(raiser)!, raiser.Actor.Name); return; }
        if (FollowCall()) return;
        // A bind point that cannot be reached leaves the player here.
        MovePlayer(_spawnPosition);
        var (home, bind) = Home;
        ShowMessage($"You return to {ZoneExits.NameOf(home)}. Type /corpse to learn where your belongings are.", 6.0);
        TravelBySpell(home, bind, quietly: true);
    }

    // ------------------------------------------------------------------------------------------------ resurrection and binding

    internal void RaiseOwn(AbilityDef spell)
    {
        if (Nearest(c => c.CanRaise) is { } corpse && Away(corpse) <= RaiseReachMeters) Raise(corpse, spell, Character.Name);
        else if (!RaiseOther(spell)) ShowMessage("There is no corpse nearby that can be resurrected.");
    }

    private void Raise(PlayerCorpse corpse, AbilityDef spell, string by)
    {
        long back = corpse.Debt * spell.RestoresPercent / 100;
        corpse.Raised = true;
        _gravesChanged = true;
        corpse.Debt -= back;
        Character.ForgiveDebt(back);
        MovePlayer(At(corpse));
        Character.SetHp(Math.Max(1, (int)(Character.MaxHp * RaisedHealth)));
        Character.RestoreMana(-Character.Mana);
        ShowMessage($"{by} brings you back to your corpse.", 5.0);
        // The most powerful resurrection leaves nobody exhausted.
        if (spell.RestoresPercent < 100 && Character.AddEffect(Experience.Exhaustion(Character.Race))) Say(ChatKind.System, "You are exhausted.");
        WorldChanged?.Invoke();
    }

    private void TickExhaustion()
    {
        bool still = Character.ActiveEffects.Any(e => e.Id == Experience.ExhaustionEffect);
        if (_exhausted && !still && Character.IsAlive) Say(ChatKind.System, "You feel your strength return.");
        _exhausted = still;
    }

    internal void BindHere()
    {
        if (_world.Player is not { } player || _mapper is not { } mapper) { ShowMessage("You cannot bind here."); return; }
        if (_world.Copy != null) { ShowMessage("You cannot bind in a private place."); return; }
        Vector3 eq = mapper.ToEq(player.GlobalPosition);
        QuestRecord.Bind = new SpellDestination(_world.ZoneCode, eq.X, eq.Y, eq.Z, HeadingOf(player.FacingYaw));
        ShowMessage($"You are bound here, in {_world.Meta.ZoneName}.", 5.0);
        WorldChanged?.Invoke();
    }

    // ------------------------------------------------------------------------------------------------ belongings

    internal bool LootCorpse(PlayerCorpse corpse)
    {
        if (!Character.IsAlive || _reviveTimer > 0f || !Graves.All.Contains(corpse)) return false;
        if (Away(corpse) > LootReachMeters) { ShowMessage("You are too far away from your corpse."); return false; }
        if (corpse.Copper <= int.MaxValue - Combat.CoinsCopper) { Combat.AddCoins(corpse.Copper); corpse.Copper = 0; }
        Character.TakeBelongings(corpse);
        if (corpse.IsEmpty)
        {
            Graves.Remove(corpse);
            ShowMessage("You take back your belongings.", 4.0);
        }
        else
        {
            // It shows what is left on it.
            Graves.Move(corpse, corpse.X, corpse.Y, corpse.Z);
            ShowMessage("You cannot carry everything. The rest stays on your corpse.", 5.0);
        }
        Sheet.UpdateBag();
        Sheet.Refresh();
        WorldChanged?.Invoke();
        return true;
    }

    private bool ClickCorpse(Vector2 screen)
    {
        Camera3D camera = _world.CameraRig.Camera;
        Vector3 origin = camera.ProjectRayOrigin(screen), ray = camera.ProjectRayNormal(screen);
        PlayerCorpse? best = null;
        float far = camera.Far;
        using var query = PhysicsRayQueryParameters3D.Create(origin, origin + ray * far, 1);
        var wall = _world.WorldRoot.GetWorld3D().DirectSpaceState.IntersectRay(query);
        if (wall.Count != 0) far = origin.DistanceTo(wall["position"].AsVector3()) + 1f;
        foreach (PlayerCorpse corpse in Graves.All.Where(IsHere))
        {
            Vector3 to = At(corpse) + Vector3.Up * .4f - origin;
            float along = to.Dot(ray);
            if (along > 0f && along <= far && (to - ray * along).Length() <= 1f) (best, far) = (corpse, along);
        }
        return best != null && (LootCorpse(best) || true);
    }

    private void CorpseCommand()
    {
        if (!Character.IsAlive || _world.Player is not { } player) return;
        if (Nearest() is { } near && Away(near) <= DragReachMeters && Away(near) > 2f)
        {
            Vector3 at = player.GlobalPosition;
            Graves.Move(near, at.X, at.Y, at.Z);
            ShowMessage("You drag your corpse to your feet.", 5.0);
            WorldChanged?.Invoke();
        }
        else if (Nearest() is { } close && Away(close) <= 2f || !DragOther()) Say(ChatKind.System, Whereabouts());
    }

    private string Whereabouts()
    {
        if (Nearest() is { } here)
        {
            Vector3 way = At(here) - (_world.Player?.GlobalPosition ?? Vector3.Zero);
            string where = Direction(At(here));
            return $"Your corpse lies {way.Length():F0} m away{(where == "" ? "" : " to the " + where)}.";
        }
        return Graves.All.LastOrDefault() is { } other ? $"Your corpse lies in {ZoneNames.Of(ZoneCopy.KeyOf(other.Zone))}." : "You have no corpse.";
    }
}
