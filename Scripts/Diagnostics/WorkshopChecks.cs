using CampCheck.Game.Characters;
using CampCheck.Game.Items;
using CampCheck.Game.Tradeskills;
using CampCheck.UI;
using Godot;

namespace CampCheck.Diagnostics;

internal static class WorkshopChecks
{
    private sealed class Roll(double fraction): Random
    {
        public override double NextDouble() => fraction;
    }

    internal static int Run(Node scene)
    {
        try
        {
            TradeskillChecks.Run();
            var w=Workshop.Shared.Value;
            if(w.Book.Objects.Length!=277 || w.Book.Objects.Any(s=>s.Required=="∅" || s.Excluded=="∅"))
                throw new Exception("Station gates");
            var draft=new CharacterDraft { Name="Smith", Class=ClassId.Warrior,
                Race=RaceId.Human, Deity=ClassicCharacterData.GetDeities(RaceId.Human,ClassId.Warrior)[0] };
            draft.SetBonus(StatId.Stamina,CharacterCreationRules.BonusAttributePoints);
            var actor=new CharacterState(draft);
            var forge=w.Stations("qeynos2").Concat(w.Stations("freportw")).First(s=>s.Type==17);
            var b=w.Tools(actor,[forge]).First();
            foreach(int n in new[]{5546,5547,13006}) actor.Inventory.Grant(DroppedItems.IdOf(n));
            bool Has(int n)=>actor.Inventory.AllIds().Contains(DroppedItems.IdOf(n));
            if(w.Attempt(actor,[],b.Key,3531,new Roll(0)).Rolled || !Has(5546)) throw new Exception("Range");
            if(!w.Attempt(actor,[forge],b.Key,3531,new Roll(.99)).Rolled || !Has(5546) || Has(5555) || Has(13006))
                throw new Exception("Failed combine");
            if(w.Attempt(actor,[forge],b.Key,3531,new Roll(0)).Rolled) throw new Exception("Missing materials");
            foreach(int n in new[]{5547,13006}) actor.Inventory.Grant(DroppedItems.IdOf(n));
            if(!w.Attempt(actor,[forge],b.Key,3531,new Roll(0)).Rolled || !Has(5555) || !Has(5546)
                || actor.GetSkill("Blacksmithing")!=1) throw new Exception("Success and skill gain");
            foreach(int n in new[]{17162,13087,13088,13193}) actor.Inventory.Grant(DroppedItems.IdOf(n));
            if(!w.Attempt(actor,[],"kit/17162",1816,new Roll(0)).Rolled || !Has(13090)) throw new Exception("Carried kit");
            var ui=new CraftWindow(actor,()=>w.Tools(actor,[forge]).ToArray(),(key,id)=>w.Attempt(actor,[forge],key,id,new Roll(0)));
            scene.AddChild(ui);
            ui.Toggle();
            ui.Close();
            ui.QueueFree();
            GD.Print("WORKSHOP passed");
            return 0;
        }
        catch(Exception ex) { GD.Print("WORKSHOP failed "+ex); return 1; }
    }
}
