using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Items;

namespace CampCheck.Game.Tradeskills;

internal static class Gathering
{
    internal const string FishingId="gather_fishing", ForageId="gather_forage";
    private static readonly Lazy<Forage> Tables=new(()=>Forage.Parse(Workshop.Table("Forage.json")));
    // TAKP items.itemtype 36 and 37. Check the type IDs rather than matching display names.
    private static readonly HashSet<int> Poles=[1755,9666,9969,13100,16863,22857,24727,25154,29193];
    private static readonly HashSet<int> Bait=[6882,12562,12563,13101,13102,13106,16864,22703,22704,22705,
        22706,22707,22708,22709,22711,22712,22713,22714,22715,22716,22717,22718,22720,22721,22722,22723,
        22724,22725,22726,22727,22729,22730,22731,22732,22733,22734,22735,22736,22737,22738,22739,22740,
        22741,22742,22743,22744,22858,25155];

    internal static void Register()
    {
        // Empty SkillId keeps the automatic combat skill roll off rejected attempts.
        AbilityDatabase.Add(new AbilityDef {Id=FishingId,ClassName="ALL",Name="Fishing",
            Kind=AbilityKind.Ability,RecastSeconds=10,Description="Fish by the water with a fishing pole and bait in your pack."});
        AbilityDatabase.Add(new AbilityDef {Id=ForageId,ClassName="ALL",Name="Forage",
            Kind=AbilityKind.Ability,RecastSeconds=100,Description="Search the area for food, water and local materials."});
    }

    internal static IEnumerable<AbilityDef> Available(CharacterState actor)
    {
        yield return AbilityDatabase.Get(FishingId)!;
        if(actor.Race is RaceId.WoodElf or RaceId.Iksar || Workshop.Cap(actor,"Forage")>0)
            yield return AbilityDatabase.Get(ForageId)!;
    }

    internal static void Learn(CharacterState actor,List<string> learned)
    {
        foreach(var a in Available(actor))
            if(actor.LearnAbility(a.Id)) learned.Add(a.Id);
        if(!actor.LearnsByDoing && actor.HasLearned(ForageId) && actor.GetSkill("Forage")==0)
            actor.SetSkill("Forage",actor.Race is RaceId.WoodElf or RaceId.Iksar ? 50 : 1);
    }

    internal static void WatchLoadout(CharacterState actor)
    {
        actor.EquipmentChanged+=()=>
        {
            if(!actor.HasLearned(FishingId) || !actor.HasLearned(ForageId) &&
                (actor.Race is RaceId.WoodElf or RaceId.Iksar || Workshop.Cap(actor,"Forage")>0))
                Learn(actor,[]);
        };
    }

    private static bool Matches(string id,HashSet<int> types) =>
        DroppedItems.NumberOf(id) is int n && types.Contains(n);

    private static int Cap(CharacterState actor,bool fishing)
    {
        int cap=Workshop.Cap(actor,fishing?"Fishing":"Forage");
        return !fishing && actor.Race is RaceId.WoodElf or RaceId.Iksar ? Math.Max(50,cap) : cap;
    }

    private static string? Equipped(CharacterState actor,HashSet<int> types) =>
        actor.GetEquippedItem(EquipSlot.MainHand) is {} i && Matches(i.Id,types) ? i.Id : null;

    private static string? Carried(CharacterState actor,HashSet<int> types) =>
        actor.Inventory.Root.Contents().FirstOrDefault(i=>Matches(i.Id,types))?.Id;

    /// <summary>Why an attempt cannot be made now, or null if it can. Changes nothing.</summary>
    internal static string? Refusal(CharacterState actor,bool fishing,bool nearWater)
    {
        if(!actor.IsAlive) return "You cannot gather while dead.";
        if(Cap(actor,fishing)==0) return "This skill is unavailable at your level.";
        if(Training.Untaught(actor,fishing?SkillDatabase.Fishing:SkillDatabase.Forage) is {} untaught) return untaught;
        if(!fishing) return null;
        if((Equipped(actor,Poles)??Carried(actor,Poles))==null) return "You need a fishing pole.";
        if(Carried(actor,Bait)==null) return "You need fishing bait in your pack.";
        return nearWater ? null : "Move closer to open water.";
    }

    internal static string Attempt(CharacterState actor,string zone,bool fishing,bool nearWater,Random rng)
    {
        if(Refusal(actor,fishing,nearWater) is {} refusal) return refusal;
        var pack=actor.Inventory;
        string skill=fishing?"Fishing":"Forage";
        int cap=Cap(actor,fishing);
        int value=Math.Min(cap,actor.GetSkill(skill));
        FindResult result;
        if(fishing)
        {
            var held=Equipped(actor,Poles);
            var pole=held??Carried(actor,Poles)!;
            var bait=Carried(actor,Bait)!;
            result=Tables.Value.Cast(zone,value,rng);
            if(result.Outcome is FindOutcome.Found or FindOutcome.LostBait) pack.Take(bait);
            if(result.Outcome==FindOutcome.BrokenPole)
            {
                if(held!=null) actor.Unequip(EquipSlot.MainHand);
                else pack.Take(pole);
            }
        }
        else result=Tables.Value.Gather(zone,value,rng);

        string text=result.Outcome switch
        {
            FindOutcome.BrokenPole=>"Your fishing pole broke.",
            FindOutcome.LostBait=>"You lost your bait.",
            _=>fishing?"You didn't catch anything.":"You found nothing here."
        };
        if(result.Item is int n && DroppedItems.FindId(n) is {} id)
        {
            text=pack.Grant(id) ? (fishing?"You caught ":"You found ")+ItemDatabase.Get(id)!.Name+"." : ItemDatabase.Get(id)!.AlreadyOwned;
        }
        if(value<cap && rng.NextDouble()<Training.Chance(actor,skill,value,result.Item!=null))
        {
            actor.SetSkill(skill,value+1);
            text+=$" {skill} increased to {value+1}.";
        }
        return text;
    }
}
