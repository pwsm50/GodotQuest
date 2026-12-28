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
    /// <summary>The models in its main and off hand, when they show. Missing in older saves.</summary>
    public string[]? Held {get;set;}
    /// <summary>The body texture, which is the armor of a person, and the head. Missing in older saves.</summary>
    public byte? Skin {get;set;}
    public byte Head {get;set;}
    /// <summary>What kind of creature it was, for its robe and the colors it wears. Missing in older saves and for players.</summary>
    public int Kind {get;set;}
    /// <summary>What a player's corpse wears and holds, see <see cref="Player.WornGear"/>. Null for creatures.</summary>
    public string? Worn {get;set;}
    public byte Face {get;set;}
    /// <summary>The id of the creature that it was, while the game runs.</summary>
    [System.Text.Json.Serialization.JsonIgnore] internal string Source="";

    /// <summary>The body of a creature that has just died, with nothing to take.</summary>
    internal static Remains Of(string zone,SpawnedNpc npc)
    {
        var (skin,head)=World.ActorModels.LookOf(zone,npc.Def);
        return new() {Name=npc.Name,Model=npc.Def.ModelCode,Height=npc.Def.HeightFeet,X=npc.WorldX,Y=npc.WorldY,Z=npc.WorldZ,Yaw=npc.Yaw,
            Source=npc.Id,Held=LootTables.InHands(zone,npc),Skin=(byte)skin,Head=(byte)head,Kind=CreatureGear.TypeOf(zone,npc.Def)};
    }

    /// <summary>The same body without what is on it, for those who may not take it.</summary>
    internal Remains Bare() => new() {Id=Id,Name=Name,Model=Model,Height=Height,X=X,Y=Y,Z=Z,Yaw=Yaw,Held=Held,Skin=Skin,Head=Head,Kind=Kind,Worn=Worn,Face=Face};
}

internal sealed class LootLedger(CharacterState character, CombatEngine combat, string zone)
{
    internal List<Remains> Pending {get;private set;}=[];
    internal Dictionary<string,LootRule> Rules {get;private set;}=new();
    internal event Action<Remains,bool>? Created;
    internal event Action<string>? Collected;
    internal event Action<string>? Message;
    internal event Action? Changed;
    internal PartyRoster? Roster;
    internal Func<CharacterState,CombatEngine?>? Wallet;
    private readonly Dictionary<Remains,RaidLoot> _assignable=[];
    private readonly Dictionary<Remains,float> _openRolls=[];
    /// <summary>What other players of a server left lying. The first to reach for it gets it.</summary>
    internal List<Remains> Free {get;private set;}=[];
    /// <summary>The player reaches for something on a free corpse. <see cref="Adopt"/> brings the answer.</summary>
    internal event Action<Remains>? Reached;
    private readonly Dictionary<string,string> _wanted=[];

    internal void SetFree(List<Remains> all) { Free=all; Changed?.Invoke(); }

    /// <param name="drop">Null for everything.</param>
    internal void Reach(Remains corpse,InventoryItem? drop)
    {
        if(!Free.Contains(corpse)) return;
        if(drop!=null && character.Inventory.Refuses(drop.Id)) { Message?.Invoke(ItemDatabase.Get(drop.Id)!.AlreadyOwned); return; }
        _wanted[corpse.Id]=drop?.Id??"";
        Reached?.Invoke(corpse);
    }

    /// <summary>A free corpse is the player's now, and what they reached for goes into the bags.</summary>
    internal void Adopt(Remains corpse)
    {
        Pending.Add(corpse);
        Created?.Invoke(corpse,true);
        _wanted.Remove(corpse.Id,out string? item);
        if(string.IsNullOrEmpty(item))
        {
            TakeCorpse(corpse);
            TellNoRoom(corpse.Drops,"No room. Unclaimed loot stays here.");
        }
        else if(corpse.Drops.Find(d=>d.Id==item) is {} drop) { Take(corpse,drop); return; }
        Changed?.Invoke();
    }

    /// <summary>Gives a corpse up, because others may have it now.</summary>
    internal void LetGo(Remains corpse)
    {
        if(!Pending.Remove(corpse)) return;
        Collected?.Invoke(corpse.Id);
        Changed?.Invoke();
    }

    internal void EndRaid() { _assignable.Clear(); _openRolls.Clear(); }
    internal void TickClaims(float dt)
    {
        if(_openRolls.Count==0 || Roster==null) return;
        foreach(var corpse in _openRolls.Keys.ToArray())
        {
            if((_openRolls[corpse]-=dt)>0) continue;
            _openRolls.Remove(corpse);
            var eligible=Roster.Raiders.Where(m=>m!=character && m.IsAlive).ToArray();
            if(eligible.Length>0) Award(corpse,eligible[Random.Shared.Next(eligible.Length)]);
        }
    }
    internal bool Assignable(Remains corpse)=>_assignable.ContainsKey(corpse) && Roster?.RaidLeader==character;
    internal bool NeedsLeader(Remains corpse)=>_assignable.ContainsKey(corpse) && _assignable[corpse]==RaidLoot.Leader;

    internal void Award(Remains corpse,CharacterState member)
    {
        if(!_assignable.ContainsKey(corpse) || !Roster!.InRaid(member) || !Pending.Contains(corpse)) return;
        if(member==character) TakeCorpse(corpse);
        else if(Wallet?.Invoke(member) is {} wallet)
        {
            wallet.AddCoins(corpse.Copper);
            corpse.Copper=0;
            foreach(var drop in corpse.Drops.ToArray())
            {
                drop.Count=member.Inventory.Gain(drop.Id,drop.Count);
                if(drop.Count==0) corpse.Drops.Remove(drop);
            }
        }
        Finish(corpse);
        Message?.Invoke(Pending.Contains(corpse) ? $"{member.Name} cannot take everything. Remaining loot stays here." :
            $"{member.Name} received the loot from {corpse.Name}.");
        Changed?.Invoke();
    }

    internal void Restore(List<Remains> records,Dictionary<string,LootRule> rules)
    {
        foreach(var old in Pending) Collected?.Invoke(old.Id);
        EndRaid();
        Pending=records;
        Rules=rules;
        // Older saves can still have currency waiting on a corpse.
        foreach(var corpse in Pending.ToArray())
        {
            TakeCoins(corpse);
            if(corpse.Copper==0 && corpse.Drops.Count==0) Pending.Remove(corpse);
            else Created?.Invoke(corpse,true);
        }
    }

    /// <summary>What a kill yields. Checks replace it to get a known result.</summary>
    internal Func<SpawnedNpc,LootRoll> Roll {get;set;}=npc=>LootTables.Left(zone,npc);

    internal void Kill(SpawnedNpc npc)
    {
        var (copper,drops)=Roll(npc);
        var corpse=Remains.Of(zone,npc);
        (corpse.Copper,corpse.Drops)=(copper,drops);
        Pending.Add(corpse);
        Created?.Invoke(corpse,false);
        if(copper==0 && drops.Count==0) { Finish(corpse); Changed?.Invoke(); return; }
        if(Roster?.InRaid(character)==true)
        {
            _assignable[corpse]=Roster.Mode;
            // Local bots wait before trying to claim free-for-all loot. A player
            // taking it first removes the claim through Finish.
            if(Roster.Mode==RaidLoot.Free) _openRolls[corpse]=Random.Shared.Next(10,21);
            if(Roster.Winner() is {} recipient) { Award(corpse,recipient); return; }
            if(NeedsLeader(corpse)) { Changed?.Invoke(); return; }
        }
        // Assigned raid loot goes to its recipient through Award instead.
        TakeCoins(corpse);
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

    /// <summary>What auto-sell pays: half the value, so that a merchant pays more. Zero for what cannot be sold.</summary>
    internal static long AutoPrice(ItemDef item,int count=1)
        =>item.IsNoDrop || item.ValueCopper<=0 ? 0 : Math.Max(1,(long)item.ValueCopper*count/2);

    private void Transfer(Remains corpse,InventoryItem drop,LootRule rule)
    {
        if(ItemDatabase.Get(drop.Id) is not {} item) return;
        int count=drop.Count;
        switch(rule)
        {
            case LootRule.Loot:
                if(character.Inventory.Refuses(drop.Id)) { Message?.Invoke(item.AlreadyOwned); return; }
                drop.Count=character.Inventory.Gain(drop.Id,count);
                if(drop.Count<count) Message?.Invoke($"You loot {item.Name} ×{count-drop.Count}.");
                break;
            case LootRule.Sell:
                long value=AutoPrice(item,count);
                if(value<=0 || value>int.MaxValue-combat.CoinsCopper) return;
                combat.AddCoins((int)value);
                Message?.Invoke($"Sold {item.Name} ×{count} for {Currency.Format((int)value)}.");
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
            { _assignable.Remove(corpse); _openRolls.Remove(corpse); Collected?.Invoke(corpse.Id); }
    }

    internal void Take(Remains corpse,InventoryItem? drop)
    {
        if(Free.Contains(corpse)) { Reach(corpse,drop); return; }
        if(!Pending.Contains(corpse) || NeedsLeader(corpse)) return;
        if(drop==null) TakeCoins(corpse);
        else if(corpse.Drops.Contains(drop))
        {
            Transfer(corpse,drop,LootRule.Loot);
            if(drop.Count>0) TellNoRoom([drop],"No room. The item remains in the loot window.");
        }
        Finish(corpse);
        Changed?.Invoke();
    }

    /// <summary>Lore items that stay behind had a message of their own.</summary>
    private void TellNoRoom(IEnumerable<InventoryItem> left,string text)
    {
        if(left.Any(d=>!character.Inventory.Refuses(d.Id))) Message?.Invoke(text);
    }

    /// <summary>Collects a drop into the slot it was dragged to.</summary>
    internal bool TakeTo(Remains corpse,InventoryItem drop,InventoryItem bag,int slot)
    {
        if(Free.Contains(corpse)) { Reach(corpse,drop); return false; }
        if(!Pending.Contains(corpse) || NeedsLeader(corpse) || !corpse.Drops.Contains(drop)) return false;
        if(character.Inventory.Refuses(drop.Id)) { Message?.Invoke(ItemDatabase.Get(drop.Id)!.AlreadyOwned); return false; }
        int left=character.Inventory.GainAt(bag,slot,drop.Id,drop.Count);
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

    private void TakeCorpse(Remains corpse)
    {
        TakeCoins(corpse);
        foreach(var drop in corpse.Drops.ToArray()) Transfer(corpse,drop,LootRule.Loot);
        Finish(corpse);
    }

    internal void TakeAll()
    {
        foreach(var corpse in Pending.ToArray())
            if(!NeedsLeader(corpse)) TakeCorpse(corpse);
        foreach(var corpse in Free.ToArray()) Reach(corpse,null);
        TellNoRoom(Pending.Where(c=>!NeedsLeader(c)).SelectMany(c=>c.Drops),"No room. Unclaimed loot stays here.");
        Changed?.Invoke();
    }
}
