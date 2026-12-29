using CampCheck.Game.Tradeskills;
using CampCheck.UI;
using Godot;

namespace CampCheck;

public partial class GameplaySession
{
    private CraftWindow _craft=null!;

    private void SetupCrafting()
    {
        var workshop=Workshop.Shared.Value;
        var stations=new List<(Station Station,Vector3 At,Label3D Label)>();
        foreach(var s in workshop.Stations(_world.ZoneCode))
        {
            Vector3 at=_mapper?.ToWorld(s.X,s.Y,s.Z) ?? new Vector3(-s.Y,s.Z,s.X)*.3048f;
            var label=new Label3D
            {
                Text=Workshop.StationName(s.Type)+"   [C]", Position=at+Vector3.Up*1.25f,
                Billboard=BaseMaterial3D.BillboardModeEnum.Enabled, Modulate=new Color("f5d48b"),
                OutlineSize=6, FontSize=36, Visible=false
            };
            AddChild(label);
            stations.Add((s,at,label));
        }
        IEnumerable<Station> Nearby() => _world.Player is not {} player ? [] : stations
            .Where(p=>p.At.DistanceSquaredTo(player.GlobalPosition)<=16)
            .OrderBy(p=>p.At.DistanceSquaredTo(player.GlobalPosition)).Select(p=>p.Station);
        _craft=new CraftWindow(Character,()=>workshop.Tools(Character,Nearby()).ToArray(),(key,id)=>{
            if(Sheet.IsCarrying || GetViewport().GuiIsDragging()) return new(false,"Finish moving your item first.");
            var result=workshop.Attempt(Character,Nearby(),key,id,Random.Shared);
            if(result.Rolled)
            {
                Sheet.UpdateBag();
                if(Vendor.IsOpen) Vendor.Refresh();
                WorldChanged?.Invoke();
                ShowMessage(result.Message);
            }
            return result;
        });
        AddWindow(_craft);
        Sheet.InventoryChanged+=_craft.InventoryUpdated;
        if(stations.Count==0) return;
        var timer=new Godot.Timer { WaitTime=.25,Autostart=true };
        timer.Timeout+=()=>{
            if(_world.Player is not {} player) return;
            foreach(var entry in stations)
                entry.Label.Visible=entry.At.DistanceSquaredTo(player.GlobalPosition)<=16;
        };
        AddChild(timer);
    }
}
