using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Player;
using CampCheck.Shared;
using CampCheck.World;
using Godot;

namespace CampCheck;

/// <summary>What item effects do in the world: travel, short jumps, floating, zoom and illusions. See docs/reference/item-effects.md.</summary>
public partial class GameplaySession
{
    /// <summary>The spell gives no distance. This is a guess.</summary>
    private const float ShadowStepMeters = 15f;

    private int _shownRace;
    private readonly Dictionary<string, NearMobTemplate?> _illusionLooks = new();

    /// <summary>The race others see, as EverQuest numbers races.</summary>
    private int SeenRace => _shownRace != 0 ? _shownRace : Game.FactionBook.NumberOf(_draft.Race);

    private void WireItemEffects()
    {
        foreach (string id in Character.ActiveEffects.Where(CharacterState.StaysBehind).Select(e => e.Id).ToList()) Character.RemoveEffect(id);
        Combat.PlayerTeleported += Teleported;
        Combat.PlayerGated += () => TravelBySpell(Home.Zone, Home.Place);
        Combat.PlayerShadowStepped += ShadowStep;
        Combat.ItemSummoned += _ => { Sheet.UpdateBag(); WorldChanged?.Invoke(); };
        Combat.ReagentsUsed += () => { Sheet.UpdateBag(); WorldChanged?.Invoke(); };
        ActionBar.PickedUp = () => Sheet.CarriedId;
        ActionBar.PutBack = () => Sheet.PutBack();
        ActionBar.ItemPressed += Sheet.UseFromBar;
        ActionBar.Notice += text => Say(UI.ChatKind.System, text);
        Combat.ItemIdentified += TellOfItem;
        Sheet.ItemUsed += use => { if (CombatEngine.Identifies(use.Item) && !Sheet.IsCarrying) { ShowMessage(PickUpFirst); return; } if (use.Item.IsScroll) Scribe(use); else if (use.Item.IsReadable) ReadBook(use.Item); else Combat.TryUseItem(use); };
        Combat.ItemSpent += () => { Sheet.UpdateBag(); WorldChanged?.Invoke(); };
        TreeExiting += () =>
        {
            foreach (NearMobTemplate? look in _illusionLooks.Values)
                if (look != null && IsInstanceValid(look.Template)) look.Template.Free();
        };
    }

    private const string PickUpFirst = "Pick up the item that you want to know more about, then right-click this one.";

    private void ReadBook(Game.Items.ItemDef book)
    {
        if (Books.In(book) is { Length: > 0 } text) Reading.Read(book, text);
        else ShowMessage($"The writing in {book.Name} cannot be made out.");
    }

    private void TellOfItem()
    {
        if (Sheet.CarriedId is not { } id || Game.Items.ItemDatabase.Get(id) is not { } item) { ShowMessage(PickUpFirst); return; }
        Say(UI.ChatKind.System, item.Story != "" ? $"{item.Name}: {item.Story}" : $"Nothing more is known about {item.Name}.");
    }

    /// <summary>A spell or an item takes the player away, and their group with them.</summary>
    internal void Teleported(SpellDestination place)
    {
        if (WhyNotPort(place.Zone) is { } why) { ShowMessage(why, 4.0); return; }
        TakeGroupAlong();
        TravelBySpell(place.Zone, place);
    }

    /// <summary>Why no spell, item or corpse takes the player to a zone, or null. The way there over land asks the same.</summary>
    private string? WhyNotGo(string to) => WhyNotStaff(to) is { } staff ? staff : ZoneCopy.CodeOf(to) is var zone && !ZoneExits.IsOpen(EqAssetsIndex.CleanKey(_world.ZoneCode), EqAssetsIndex.CleanKey(zone)) ? $"The way to {ZoneExits.NameOf(EqAssetsIndex.CleanKey(zone))} is not open yet." : null;

    /// <summary>The same with the flags of the Planes of Power, which the ways over land ask for by themselves.</summary>
    private string? WhyNotPort(string zone)
        => (IsFrozen ? "You are frozen." : null) ?? WhyNotGo(zone) ?? TooLowFor(zone, Character.Level) ?? (IsThisZone(zone) ? null : PlaneAccess.WhyNot(EqAssetsIndex.CleanKey(ZoneCopy.CodeOf(zone)), Character.Level, QuestRecord.Memory));

    private bool IsThisZone(string zone) => EqAssetsIndex.CleanKey(ZoneCopy.CodeOf(zone)) == EqAssetsIndex.CleanKey(_world.ZoneCode);

    /// <summary>The levels of the older planes, for whoever comes from outside. Debug Mode opens them.</summary>
    private string? TooLowFor(string zone, int level)
        => Escape.DebugEnabled || IsThisZone(zone) ? null : PlaneAccess.TooLow(EqAssetsIndex.CleanKey(ZoneCopy.CodeOf(zone)), level);

    /// <summary>Where the player is bound. When that expansion has been closed since, where they began, and otherwise here.</summary>
    internal (string Zone, SpellDestination? Place) Home
        => QuestRecord.Bind is { } bind && WhyNotPort(bind.Zone) == null ? (bind.Zone, bind) : (WhyNotGo(_start.ZoneCode) == null ? _start.ZoneCode : _world.ZoneCode, null);

    /// <param name="quietly">After a death, which is no teleport to look at.</param>
    private void TravelBySpell(string zone, SpellDestination? place, bool quietly = false)
    {
        zone = ZoneCopy.KeyOf(zone);
        if (WhyNotPort(zone) is { } why) { ShowMessage(why, 4.0); return; }
        if (!StaysHere(zone))
        {
            if (quietly) TravelRequested?.Invoke(zone, place);
            else TakePort(zone, place);
            return;
        }
        if (LandingHere(place) is not { } spot) return;
        void Go() { if (place != null) Arrive(place); else MovePlayer(spot.At); }
        if (quietly) Go();
        else Jump(spot.At, spot.Yaw, Go);
    }

    private void MovePlayer(Vector3 at, [System.Runtime.CompilerServices.CallerMemberName] string why = "")
    {
        if (_world.Player is not { } player) return;
        player.TeleportTo(at, why);
        LeaveShip();
        Combat.SetPlayerPosition(at.X, at.Y, at.Z);
        _trail.Clear();
        _lineArmed = false;
        _lineFrom = null;
    }

    /// <summary>A short jump in a random direction, over ground the player could have walked.</summary>
    private void ShadowStep()
    {
        if (_world.Player is not { } player) return;
        Vector3 from = player.GlobalPosition;
        for (int tries = 0; tries < 12; tries++)
        {
            float angle = GD.Randf() * MathF.Tau, far = ShadowStepMeters * (.4f + .6f * GD.Randf());
            float x = from.X + MathF.Cos(angle) * far, z = from.Z + MathF.Sin(angle) * far;
            float floor = _world.ClosestFloor(x, z, from.Y, 4f, float.NaN);
            if (float.IsNaN(floor)) continue;
            var to = new Vector3(x, floor + .05f, z);
            if (!ClearPath(from, to)) continue;
            MovePlayer(to);
            return;
        }
        ShowMessage("There is nowhere to step to.");
    }

    /// <summary>Brings the body, the camera and the neighbours in line with the player's effects.</summary>
    private void ShowEffectsOnPlayer()
    {
        if (_world.Player is not { } player) return;
        player.IsLevitating = Character.IsLevitating;
        if (_world.Sky != null) _world.Sky.Eyes = Character.NightSight;
        float fov = Settings.FovDegrees * (1f - Math.Clamp(Character.ZoomPercent, 0, 90) / 100f);
        if (!Mathf.IsEqualApprox(_world.CameraRig.Camera.Fov, fov)) _world.CameraRig.Camera.Fov = fov;
        if (Character.IllusionRace != _shownRace) ShowIllusion(player, Character.IllusionRace);
        if (Character.Mount != null && (player.IsSwimming || !Mounts.Allows(_world.ZoneCode)))
        {
            Combat.Dismount();
            ShowMessage(player.IsSwimming ? "Your mount will not swim." : "Your mount stays outside.");
        }
        if (Character.Mount != _shownMount)
        {
            _shownMount = Character.Mount;
            player.Ride(_shownMount == null ? null : Actors.Stable(_shownMount));
        }
    }

    private const string InTheSaddle = "You are in the saddle. Remove the mount from your effects to get off.";
    private MountDef? _shownMount;

    /// <summary>The idol of Terrorantula makes a spider of 1.3 m, which others see by the size that the game tells them.</summary>
    private const float IdolFeet = 1.3f / EqRaceHeights.CharacterMetersPerFoot;

    internal void ShowIllusion(PlayerController player, int race)
    {
        _shownRace = race;
        _spellSize = 0f;
        player.Ground = Actors.Ground;
        if (race == 0) player.EndIllusion();
        else if (IllusionLook(race) is var (look, size)) player.ShowIllusion(look, Character.IsSpider ? _spellSize = IdolFeet : size, ActorModels.HidesGear(IllusionBody(race, _draft.Gender)!.Value.Code));
        Equipment?.Refresh(Character);
        Actors.InvalidateMarker();

        Reweigh();
    }

    /// <summary>The model and height in feet of a race that a spell lets somebody look like.</summary>
    private static (string Code, float Size)? IllusionBody(int race, GenderId gender)
    {
        RaceDef? def = Game.FactionBook.RaceOf(race) is { } playable ? ClassicCharacterData.GetRace(playable) : null;
        // Trees are not creatures in the EverQuest files. A treant is the nearest.
        string code = def?.ModelCode(gender) ?? race switch
        {
            14 => "wer", 27 => "fmt.frog", 42 or 120 => "wol", 43 => "bea", 46 => "imp", 38 => "spi", 60 => "ske", 75 => "ele", 82 => "sca", 85 => "spe", 143 => "tre", _ => "",
        };
        return code == "" ? null : (code, def?.HeightFeet ?? (EqRaceHeights.TryGetFeet(code, null, out float feet, out _) ? feet : 6f));
    }

    private (NearMobTemplate Look, float Size)? IllusionLook(int race)
    {
        if (IllusionBody(race, _draft.Gender) is not var (code, size)) return null;
        if (!_illusionLooks.TryGetValue(code, out NearMobTemplate? look))
        {
            try
            {
                if (EqRaceModels.Resolve(_world.AssetsRoot, code, text => GD.Print("EverQuest: " + text)) is { } model)
                    look = NearMobTemplate.LoadRace(model, code, size * EqRaceHeights.CharacterMetersPerFoot, _world.AssetsRoot, 0, text => GD.Print("EverQuest: " + text));
            }
            catch (Exception ex) { GD.PushWarning($"EverQuest: illusion model {code} failed to load ({ex.Message})."); }
            _illusionLooks[code] = look;
        }
        return look == null ? null : (look, size);
    }
}
