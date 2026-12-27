using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Items;
using CampCheck.Game.Tradeskills;
using Godot;

namespace CampCheck.Diagnostics;

internal static class GatheringChecks
{
    private sealed class First : Random
    {
        public override int Next(int maxValue)=>0;
        public override int Next(int minValue,int maxValue)=>minValue;
        public override double NextDouble()=>0;
    }

    internal static int Run()
    {
        try
        {
            ForageChecks.Run();
            var draft=new CharacterDraft {Name="Tester",Race=RaceId.WoodElf,Class=ClassId.Ranger,Deity=DeityId.Tunare};
            draft.SetBonus(StatId.Stamina,CharacterCreationRules.BonusAttributePoints);
            var actor=new CharacterState(draft);
            ProgressionHelper.LearnAutoAbilities(actor);
            Gathering.WatchLoadout(actor);
            actor.RestoreSave(new Game.CharacterSave { Level=1 });
            var rng=new First();
            if(!actor.HasLearned(Gathering.ForageId) || !actor.HasLearned(Gathering.FishingId)
                || actor.GetSkill("Forage")!=50 || AbilityDatabase.For(actor).Count(a=>a.Id==Gathering.ForageId)!=1)
                throw new Exception("Spellbook registration");
            bool Has(int eq)=>actor.Inventory.AllIds().Contains(DroppedItems.IdOf(eq));
            Gathering.Attempt(actor,"gfaydark",false,false,rng);
            if(!Has(13044)) throw new Exception("Forage");
            actor.Inventory.Grant(DroppedItems.IdOf(13100));
            actor.Inventory.Grant(DroppedItems.IdOf(13101));
            Gathering.Attempt(actor,"oot",true,false,rng);
            if(!Has(13101) || actor.GetSkill("Fishing")!=0) throw new Exception("Dry land");
            Gathering.Attempt(actor,"oot",true,true,rng);
            if(Has(13101) || !Has(13019) || actor.GetSkill("Fishing")!=1) throw new Exception("Fishing");
            // A refused attempt must not start the reuse time; a real one must.
            var engine=new CombatEngine(actor,1);
            bool shore=false;
            int casts=0;
            engine.Hindrance=a=>Gathering.Refusal(actor,a.Id==Gathering.FishingId,shore);
            engine.AbilityCast+=_=>casts++;
            actor.Inventory.Grant(DroppedItems.IdOf(13101));
            if(engine.TryUseAbility(Gathering.FishingId) || casts!=0 || engine.GetCooldownRemaining(Gathering.FishingId)>0)
                throw new Exception("Refused attempt started the reuse time");
            shore=true;
            if(!engine.TryUseAbility(Gathering.FishingId) || casts!=1 || engine.GetCooldownRemaining(Gathering.FishingId)<=0)
                throw new Exception("Real attempt did not start the reuse time");
            GD.Print("GATHERING passed");
            return 0;
        }
        catch(Exception e) { GD.Print("GATHERING failed "+e); return 1; }
    }
}
