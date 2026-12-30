using CampCheck.Game.Tradeskills;
using Godot;

namespace CampCheck;

public partial class GameplaySession
{
    private void SetupGathering()
    {
        // Save restoration replaces the learned list, then signals EquipmentChanged.
        Gathering.WatchLoadout(Character);
        // Refused here, an attempt does not start the reuse time.
        Combat.Hindrance=ability=>
        {
            if(ability.IsClassSkill) return WhyNoClassSkill(ability);
            if(ability.Id is not (Gathering.ForageId or Gathering.FishingId)) return WhyNoWorldSpell(ability);
            if(Sheet.IsCarrying || GetViewport().GuiIsDragging()) return "Finish moving the item first.";
            bool fish=ability.Id==Gathering.FishingId;
            return Gathering.Refusal(Character,fish,fish && WaterInReach());
        };
        Combat.AbilityCast+=ability=>
        {
            if(ability.Id is not (Gathering.ForageId or Gathering.FishingId)) return;
            bool fish=ability.Id==Gathering.FishingId;
            string message=Gathering.Attempt(Character,_world.OldZoneAt(_world.Player?.GlobalPosition),fish,fish && WaterInReach(),Random.Shared);
            Sheet.UpdateBag();
            _craft.InventoryUpdated();
            if(Vendor.IsOpen) Vendor.Refresh();
            WorldChanged?.Invoke();
            ShowMessage(message);
        };
    }

    // Query the current liquid regions without moving the character or modifying the world.
    private bool WaterInReach()
    {
        if(_world.Water is not {} water || _world.Player is not {} body || body.Flying || body.IsSwimming) return false;
        for(int spoke=0;spoke<12;spoke++)
        {
            var direction=Vector3.Forward.Rotated(Vector3.Up,spoke*Mathf.Tau/12);
            for(int reach=0;reach<=4;reach++)
            for(int depth=0;depth<=6;depth++)
            {
                var p=body.GlobalPosition+direction*reach+Vector3.Down*(depth*.5f);
                if(water.Contains(p) && !water.Burns(p) && !water.IsSlime(p)) return true;
            }
        }
        return false;
    }
}
