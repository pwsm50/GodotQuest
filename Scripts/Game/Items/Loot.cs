using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;

namespace CampCheck.Game.Items;

public enum LootRule { Manual, Loot, Sell, Destroy }

public sealed class Remains
{
    public string Id {get;set;}=Guid.NewGuid().ToString("N");
    public string Name {get;set;}="";
    public string Model {get;set;}="";
    public float Height {get;set;}
    public float X {get;set;}
    public float Y {get;set;}
    public float Z {get;set;}
    public float Yaw {get;set;}
    public int Copper {get;set;}
    public List<InventoryItem> Drops {get;set;}=[];
}

internal sealed class LootLedger(CharacterState character, CombatEngine combat)
{
    internal List<Remains> Pending {get;private set;}=[];
    internal Dictionary<string,LootRule> Rules {get;private set;}=new();
    internal event Action<Remains,bool>? Created;
    internal event Action<string>? Collected;
    internal event Action<string>? Message;
    internal event Action? Changed;

    internal void Restore(List<Remains> records,Dictionary<string,LootRule> rules)
    {
        foreach(var old in Pending) Collected?.Invoke(old.Id);
        Pending=records;
        Rules=rules;
        foreach(var corpse in Pending) Created?.Invoke(corpse,true);
    }

    internal void Kill(SpawnedNpc npc,int copper)
    {
        var corpse=new Remains {Name=npc.Name, Model=npc.Def.ModelCode, Height=npc.Def.HeightFeet,
            X=npc.WorldX,Y=npc.WorldY,Z=npc.WorldZ,Yaw=npc.Yaw,Copper=Math.Max(0,copper)};
        // Provisional supplies until authored loot tables are available.
        var name=npc.Name.ToLowerInvariant();
        string material=name.Contains("skeleton") ? "bone_chip" : name.Contains("spider") ? "silk_thread" :
            new[]{"bear","wolf","bat","rat","cat","lion","puma"}.Any(name.Contains) ? "hide_scrap" : "worn_token";
        corpse.Drops.Add(new(){Id=material});
        if(Random.Shared.Next(10)==0) corpse.Drops.Add(new(){Id="field_pouch"});
        Pending.Add(corpse);
        Created?.Invoke(corpse,false);
        foreach(var drop in corpse.Drops.ToArray())
            if(Rules.GetValueOrDefault(drop.Id) is var rule && rule!=LootRule.Manual)
                Transfer(corpse,drop,rule);
        Finish(corpse);
        Changed?.Invoke();
    }

    internal void SetRule(string id,LootRule rule)
    {
        if(rule==LootRule.Manual) Rules.Remove(id);
        else Rules[id]=rule;
        Changed?.Invoke();
    }

    private void Transfer(Remains corpse,InventoryItem drop,LootRule rule)
    {
        if(ItemDatabase.Get(drop.Id) is not {} item) return;
        int count=drop.Count;
        switch(rule)
        {
            case LootRule.Loot:
                drop.Count=character.Inventory.Store(drop.Id,count);
                if(drop.Count<count) Message?.Invoke($"You loot {item.Name} ×{count-drop.Count}.");
                break;
            case LootRule.Sell:
                int value=checked(item.ValueCopper*count);
                if(value<=0 || value>int.MaxValue-combat.CoinsCopper) return;
                combat.AddCoins(value);
                Message?.Invoke($"Sold {item.Name} ×{count} for {Currency.Format(value)}.");
                drop.Count=0;
                break;
            case LootRule.Destroy:
                Message?.Invoke($"Destroyed {item.Name} ×{count}.");
                drop.Count=0;
                break;
        }
        if(drop.Count==0) corpse.Drops.Remove(drop);
    }

    private void Finish(Remains corpse)
    {
        if(corpse.Copper==0 && corpse.Drops.Count==0 && Pending.Remove(corpse))
            Collected?.Invoke(corpse.Id);
    }

    internal void Take(Remains corpse,InventoryItem? drop)
    {
        if(!Pending.Contains(corpse)) return;
        if(drop==null) TakeCoins(corpse);
        else if(corpse.Drops.Contains(drop))
        {
            Transfer(corpse,drop,LootRule.Loot);
            if(drop.Count>0) Message?.Invoke("No room. The item remains in the loot window.");
        }
        Finish(corpse);
        Changed?.Invoke();
    }

    /// <summary>Collects a drop into the slot it was dragged to.</summary>
    internal bool TakeTo(Remains corpse,InventoryItem drop,InventoryItem bag,int slot)
    {
        if(!Pending.Contains(corpse) || !corpse.Drops.Contains(drop)) return false;
        int left=character.Inventory.StoreAt(bag,slot,drop.Id,drop.Count);
        if(left==drop.Count) return false;
        Message?.Invoke($"You loot {ItemDatabase.Get(drop.Id)?.Name} ×{drop.Count-left}.");
        drop.Count=left;
        if(left==0) corpse.Drops.Remove(drop);
        Finish(corpse);
        Changed?.Invoke();
        return true;
    }

    private void TakeCoins(Remains corpse)
    {
        if(corpse.Copper<=0 || corpse.Copper>int.MaxValue-combat.CoinsCopper) return;
        combat.AddCoins(corpse.Copper);
        Message?.Invoke($"You loot {Currency.Format(corpse.Copper)}.");
        corpse.Copper=0;
    }

    internal void TakeAll()
    {
        foreach(var corpse in Pending.ToArray())
        {
            TakeCoins(corpse);
            foreach(var drop in corpse.Drops.ToArray()) Transfer(corpse,drop,LootRule.Loot);
            Finish(corpse);
        }
        if(Pending.Count>0) Message?.Invoke("No room. Unclaimed loot stays here.");
        Changed?.Invoke();
    }
}
