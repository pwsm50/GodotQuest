using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.UI;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>The imported loot tables: complete, tied to the creatures in the game, and rolled at their stored rates.</summary>
internal static class LootTableChecks
{
    internal static void Run()
    {
        static void Check(bool ok,string message) { if(!ok) throw new InvalidOperationException(message); }

        var items=new HashSet<int>();
        foreach(var table in LootTables.Tables.Values)
            foreach(var e in table.Groups.SelectMany(g=>g.Entries))
            {
                // A few source chances are over 100: certain, or a heavier weight in a pick.
                Check(e.Chance>0 && e.Count>0 && e.Copies>0,"drop entry numbers");
                items.Add(e.Item);
            }
        foreach(int item in items)
        {
            var def=ItemDatabase.Get(DroppedItems.IdOf(item));
            Check(def!=null && GameIcons.ItemTable.ContainsKey(def.Id),$"item {item} exists and has an icon");
        }
        Check(LootTables.Creatures.Values.All(c=>c.Table==0 || LootTables.Tables.ContainsKey(c.Table)) &&
            LootTables.Creatures.Values.SelectMany(c=>c.Extra).All(LootTables.Tables.ContainsKey),"every creature's table exists");

        int matched=0;
        var unknown=new List<string>();
        foreach(var zone in ClassicZoneContentDatabase.Zones.Values)
            foreach(var npc in zone.Npcs.Where(n=>n.IsAttackable))
                foreach(var (type,name) in npc.Choices?.Select(c=>(c.Type,c.Name)) ?? [(npc.SourceType??0,npc.Name)])
                {
                    var one=new NpcDef{Name=name,Level=npc.Level,SourceType=type};
                    if(LootTables.Find(zone.ZoneCode,one)!=null) matched++;
                    else unknown.Add($"{zone.ZoneCode}: {name}");
                }
        GD.Print($"LOOT {LootTables.Creatures.Count} creature types, {LootTables.Tables.Count} tables, {items.Count} items. " +
            $"{matched} attackable spawns matched, {unknown.Count} not: {string.Join(", ",unknown.Distinct())}");

        // Rates, measured with a fixed seed. The tolerance is about four standard deviations.
        var random=new Random(1999);
        void Rate(int type,string item,double low,double high)
        {
            const int kills=20000;
            var creature=LootTables.Creatures[type];
            int seen=0;
            for(int i=0;i<kills;i++)
            {
                var drops=new List<InventoryItem>();
                LootTables.Roll(LootTables.Tables[creature.Table],random,drops);
                if(drops.Any(d=>ItemDatabase.Get(d.Id)!.Name==item)) seen++;
            }
            double percent=100.0*seen/kills;
            Check(percent>=low && percent<=high,$"{creature.Name} drops {item} at {percent:0.0}%, expected {low} to {high}");
        }
        Rate(58009,"Crushbone Belt",23.7,26.3);
        // March 2000, plus the drops that had been removed by then. An old and a new item share one place.
        Rate(66171,"Mask of Deception",36,39);
        Rate(66171,"Guise of the Deceiver",36,39);
        Rate(66135,"Manastone",23.7,26.3);
        Rate(48011,"Rubicite Greaves",11.5,13.5);
        Rate(48011,"Ravenscale Leggings",11.5,13.5);
        Rate(44094,"Torn Parchment",100,100);
        Rate(44094,"Journeyman's Boots",100,100);
        Rate(32040,"Cloak of Flames",26.5,29.5);
        Rate(32040,"Red Dragon Tooth",26.5,29.5);
        Rate(73057,"White Dragon Scales",34.0,38.0);
        // The Box of Abu-Kar comes from a list that every creature of level 35 or more shares.
        var shared=LootTables.Tables[97356];
        Check(shared.MinLevel==35 && LootTables.Creatures[32040].Extra.Contains(97356) && !LootTables.Creatures[48011].Extra.Contains(97356),"the shared list for level 35");
        var nagafen=new NpcDef{Name="Lord Nagafen",Level=55,SourceType=32040};
        long coin=0;
        int fewest=int.MaxValue;
        for(int i=0;i<20000;i++)
        {
            var (copper,drops)=LootTables.Roll("soldungb",nagafen,random);
            Check(copper is >=5500 and <=25500,"coin range");
            coin+=copper;
            fewest=Math.Min(fewest,drops.Sum(d=>d.Count));
        }
        Check(coin/20000 is >15000 and <16000 && fewest==3,$"Nagafen's coin average {coin/20000} and at least three drops, fewest {fewest}");
        GD.Print("LOOT tables passed: items, icons, creatures, measured rates");
    }
}
