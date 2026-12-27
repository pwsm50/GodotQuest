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
    private int SeenRace => _shownRace != 0 ? _shownRace : (int)_draft.Race + 1;

    private void WireItemEffects()
    {
        Combat.PlayerTeleported += place => { TakeGroupAlong(); TravelBySpell(place.Zone, place); };
        Combat.PlayerGated += () => TravelBySpell(QuestRecord.Bind?.Zone ?? _start.ZoneCode, QuestRecord.Bind);
        Combat.PlayerShadowStepped += ShadowStep;
        Combat.ItemSummoned += _ => { Sheet.UpdateBag(); WorldChanged?.Invoke(); };
        Sheet.ItemUsed += use => Combat.TryUseItem(use);
        Combat.ItemSpent += () => { Sheet.UpdateBag(); WorldChanged?.Invoke(); };
        TreeExiting += () =>
        {
            foreach (NearMobTemplate? look in _illusionLooks.Values)
                if (look != null && IsInstanceValid(look.Template)) look.Template.Free();
        };
    }

    /// <param name="quietly">After a death, which is no teleport to look at.</param>
    private void TravelBySpell(string zone, SpellDestination? place, bool quietly = false)
    {
        zone = EqAssetsIndex.CleanKey(zone);
        if (zone != EqAssetsIndex.CleanKey(_world.ZoneCode))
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

    private void MovePlayer(Vector3 at)
    {
        if (_world.Player is not { } player) return;
        player.TeleportTo(at);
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
        float fov = Settings.FovDegrees * (1f - Math.Clamp(Character.ZoomPercent, 0, 90) / 100f);
        if (!Mathf.IsEqualApprox(_world.CameraRig.Camera.Fov, fov)) _world.CameraRig.Camera.Fov = fov;
        if (Character.IllusionRace != _shownRace) ShowIllusion(player, Character.IllusionRace);
    }

    private void ShowIllusion(PlayerController player, int race)
    {
        _shownRace = race;
        if (race == 0) player.EndIllusion();
        else if (IllusionLook(race) is var (look, size)) player.ShowIllusion(look, size);
        Equipment?.Refresh(Character);
        Actors.InvalidateMarker();

        Reweigh();
    }

    private (NearMobTemplate Look, float Size)? IllusionLook(int race)
    {
        bool playable = race <= Enum.GetValues<RaceId>().Length;
        RaceDef? def = playable ? ClassicCharacterData.GetRace((RaceId)(race - 1)) : null;
        // Trees are not creatures in the EverQuest files. A treant is the nearest.
        string code = def?.ModelCode(_draft.Gender) ?? race switch { 60 => "ske", 75 => "ele", 143 => "tre", _ => "" };
        if (code == "") return null;
        float size = def?.HeightFeet ?? (EqRaceHeights.TryGetFeet(code, null, out float feet, out _) ? feet : 6f);
        if (!_illusionLooks.TryGetValue(code, out NearMobTemplate? look))
        {
            try
            {
                if (EqRaceModels.Resolve(_world.AssetsRoot, code, text => GD.Print("EverQuest: " + text)) is { } model)
                    look = NearMobTemplate.LoadRace(model, def?.Name ?? code, size * EqRaceHeights.CharacterMetersPerFoot, _world.AssetsRoot, 0, text => GD.Print("EverQuest: " + text));
            }
            catch (Exception ex) { GD.PushWarning($"EverQuest: illusion model {code} failed to load ({ex.Message})."); }
            _illusionLooks[code] = look;
        }
        return look == null ? null : (look, size);
    }
}
