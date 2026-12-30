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
    /// <summary>It got away and left a chest instead of a body, see <see cref="ArenaFight.Escapes"/>. Missing in older saves.</summary>
    public bool Chest {get;set;}
    /// <summary>The id of the creature that it was, while the game runs.</summary>
    [System.Text.Json.Serialization.JsonIgnore] internal string Source="";
    /// <summary>The player has taken something from it.</summary>
    internal bool Touched;

    /// <summary>The body of a creature that has just died, with nothing to take.</summary>
    internal static Remains Of(string zone,SpawnedNpc npc)
    {
        var (skin,head)=World.ActorModels.LookOf(zone,npc.Def);
        return new() {Name=npc.Name,Model=npc.Def.ModelCode,Height=npc.Def.HeightFeet,X=npc.WorldX,Y=npc.WorldY,Z=npc.WorldZ,Yaw=npc.Yaw,
            Source=npc.Id,Held=LootTables.InHands(zone,npc),Skin=(byte)skin,Head=(byte)head,Kind=CreatureGear.TypeOf(zone,npc.Def),Chest=ArenaFight.Escapes(npc)};
    }

    /// <summary>The same body without what is on it, for those who may not take it.</summary>
    internal Remains Bare() => new() {Id=Id,Name=Name,Model=Model,Height=Height,X=X,Y=Y,Z=Z,Yaw=Yaw,Held=Held,Skin=Skin,Head=Head,Kind=Kind,Worn=Worn,Face=Face,Chest=Chest};
}

/// <summary>All of one item that waits in the zone, whoever dropped it.</summary>
/// <param name="Count">What the player may take now.</param>
/// <param name="Held">What the raid leader has to assign first.</param>
/// <param name="Bodies">The corpses that it lies on, and how many on each.</param>
internal sealed record LootPile(string Id,int Count,int Held,List<(Remains Corpse,int Count)> Bodies);

internal sealed class LootLedger
{
    private readonly CharacterState character;
    private readonly CombatEngine combat;
    private readonly string zone;

    internal LootLedger(CharacterState character, CombatEngine combat, string zone)
    {
        (this.character,this.combat,this.zone)=(character,combat,zone);
        Roll=npc=>LootTables.Left(zone,npc);
        character.NotForSaleChanged+=()=>Changed?.Invoke();
    }

    internal List<Remains> Pending {get;private set;}=[];
    internal Dictionary<string,LootRule> Rules {get;private set;}=new();
    internal event Action<Remains,bool>? Created;
    internal event Action<string>? Collected;
    internal event Action<string>? Message;
    internal event Action? Changed;
    internal PartyRoster? Roster;
    internal CharacterState Owner=>character;
    internal Func<CharacterState,CombatEngine?>? Wallet;
    private readonly Dictionary<Remains,RaidLoot> _assignable=[];
    private readonly Dictionary<Remains,float> _openRolls=[];
    /// <summary>What other players of a server left lying. The first to reach for it gets it.</summary>
    internal List<Remains> Free {get;private set;}=[];
    /// <summary>The player reaches for something on a free corpse. <see cref="Adopt"/> brings the answer.</summary>
    internal event Action<Remains>? Reached;
    /// <summary>What the player wants from a free corpse, by its id. Without an item it is everything.</summary>
    private readonly Dictionary<string,(string? Item,LootRule Rule,int Most)> _wanted=[];

    /// <summary>The player reaches for something mythical, of which a world has a single one. Whether they get it is decided elsewhere, and it comes from there.</summary>
    internal event Action<string>? Claims;

    /// <summary>Somebody has it, so nothing that lies here is it.</summary>
    internal void StripMythical(Func<string,bool> gone)
    {
        foreach(var corpse in Pending.Concat(Free).Where(c=>Relic.Strip(c,gone)).ToArray()) Finish(corpse);
        Changed?.Invoke();
    }

    internal void SetFree(List<Remains> all) { Free=all; Changed?.Invoke(); }

    private void Reach(Remains corpse,string? item=null,LootRule rule=LootRule.Loot,int most=int.MaxValue)
    {
        _wanted[corpse.Id]=(item,rule,most);
        Reached?.Invoke(corpse);
    }

    /// <summary>A free corpse is the player's now, and what they reached for happens to it.</summary>
    internal void Adopt(Remains corpse)
    {
        Pending.Add(corpse);
        Created?.Invoke(corpse,true);
        if(_wanted.Remove(corpse.Id,out var wish) && wish.Item!=null) Handle([corpse],wish.Item,wish.Rule,wish.Most);
        else
        {
            TakeCorpse(corpse);
            TellNoRoom(corpse.Drops,"No room. Unclaimed loot stays here.");
        }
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
            foreach(var drop in corpse.Drops.Where(d=>!Relic.Is(d.Id)).ToArray())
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
    internal Func<SpawnedNpc,LootRoll> Roll {get;set;}

    /// <summary>The guild's points may have to do with what a raid has killed. Returns what lies free of it, or null when it is loot as usual.</summary>
    internal Func<SpawnedNpc,LootRoll,List<InventoryItem>?>? Auction;

    /// <summary>Things that nobody wanted for their points, on the body that they lay on.</summary>
    internal void LayFree(Remains body,List<InventoryItem> things)
    {
        var what=body.Bare();
        (what.Id,what.Drops)=(Guid.NewGuid().ToString("N"),things);
        Pending.Add(what);
        Created?.Invoke(what,true);
        Changed?.Invoke();
    }

    internal void Kill(SpawnedNpc npc)
    {
        var (copper,drops)=Roll(npc);
        // The one mythical thing of a world is for whoever takes it, see GameplaySession.Relic.cs.
        if(Roster?.InRaid(character)==true && Auction?.Invoke(npc,new(copper,drops)) is {} free) (copper,drops)=(0,[..free,..drops.Where(d=>Relic.Is(d.Id))]);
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

    /// <summary>Sets what happens to an item from now on, which includes all of it that waits in this zone.</summary>
    internal void SetRule(string id,LootRule rule)
    {
        if(rule==LootRule.Manual) Rules.Remove(id);
        else
        {
            Rules[id]=rule;
            HandleAll(id,rule,int.MaxValue);
        }
        Changed?.Invoke();
    }

    /// <summary>The waiting loot by item, in the order in which it dropped.</summary>
    internal List<LootPile> Piles()
    {
        var all=new Dictionary<string,LootPile>();
        foreach(var corpse in Pending.Concat(Free))
        {
            bool held=NeedsLeader(corpse);
            foreach(var drops in corpse.Drops.GroupBy(d=>d.Id))
            {
                int count=drops.Sum(d=>d.Count);
                var pile=all.GetValueOrDefault(drops.Key) ?? new(drops.Key,0,0,[]);
                pile.Bodies.Add((corpse,count));
                all[drops.Key]=held ? pile with {Held=pile.Held+count} : pile with {Count=pile.Count+count};
            }
        }
        return [.. all.Values];
    }

    /// <summary>Collects an item from every corpse that has it.</summary>
    internal void Take(string id,int most=int.MaxValue)
    {
        HandleAll(id,LootRule.Loot,most);
        Changed?.Invoke();
    }

    private void HandleAll(string id,LootRule rule,int most)
    {
        if(ItemDatabase.Get(id) is not {} item || rule==LootRule.Sell && !CanAutoSell(item)) return;
        var own=Pending.Where(c=>!NeedsLeader(c) && c.Drops.Any(d=>d.Id==id)).ToArray();
        var free=Free.Where(c=>c.Drops.Any(d=>d.Id==id)).ToArray();
        if(own.Length>0)
        {
            most-=Handle(own,id,rule,most);
            // Whatever did not fit must not cost others their chance at a free corpse.
            if(own.Any(c=>c.Drops.Any(d=>d.Id==id))) return;
        }
        else if(free.Length>0 && rule==LootRule.Loot && character.Inventory.Refuses(id)) { Message?.Invoke(item.AlreadyOwned); return; }
        foreach(var corpse in free)
        {
            if(most<=0 || rule==LootRule.Loot && character.Inventory.Refuses(id)) return;
            Reach(corpse,id,rule,most);
            most-=corpse.Drops.Where(d=>d.Id==id).Sum(d=>d.Count);
            // Only one of these can be owned, and the answer is still on its way.
            if(rule==LootRule.Loot && item.IsLore) return;
        }
    }

    /// <summary>Does the same with an item on several corpses, and tells it once. Returns how many it was done with.</summary>
    private int Handle(Remains[] corpses,string id,LootRule rule,int most)
    {
        if(ItemDatabase.Get(id) is not {} item) return 0;
        bool refused=rule==LootRule.Loot && character.Inventory.Refuses(id),full=false;
        int done=0;
        long paid=0;
        foreach(var corpse in corpses)
        {
            foreach(var drop in corpse.Drops.Where(d=>d.Id==id).ToArray())
            {
                int wanted=Math.Min(drop.Count,most-done);
                if(wanted<=0) break;
                var (count,coins)=Move(corpse,drop,item,rule,wanted);
                done+=count;
                paid+=coins;
                full|=count<wanted && !Relic.Is(id);
            }
            Finish(corpse);
        }
        Tell(item,rule,done,paid);
        if(refused) Message?.Invoke(item.AlreadyOwned);
        else if(full && rule==LootRule.Loot && !character.Inventory.Refuses(id)) Message?.Invoke("No room. The rest stays in the loot window.");
        return done;
    }

    /// <summary>What auto-sell pays: half the value, so that a merchant pays more. Zero for what cannot be sold.</summary>
    internal static long AutoPrice(ItemDef item,int count=1)
        =>item.IsNoDrop || item.ValueCopper<=0 ? 0 : Math.Max(1,(long)item.ValueCopper*count/2);

    /// <summary>What the player marked as not for sale stays on the corpse, like No Drop items.</summary>
    internal bool CanAutoSell(ItemDef item)=>AutoPrice(item)>0 && !Relic.Is(item.Id) && !character.NotForSale.Contains(item.Id);

    private void Transfer(Remains corpse,InventoryItem drop,LootRule rule)
    {
        if(ItemDatabase.Get(drop.Id) is not {} item) return;
        if(rule==LootRule.Loot && character.Inventory.Refuses(drop.Id)) { Message?.Invoke(item.AlreadyOwned); return; }
        var (count,paid)=Move(corpse,drop,item,rule,drop.Count);
        Tell(item,rule,count,paid);
    }

    /// <summary>Takes up to that many off a corpse. Returns how many went, and what they were sold for.</summary>
    private (int Count,long Paid) Move(Remains corpse,InventoryItem drop,ItemDef item,LootRule rule,int most)
    {
        corpse.Touched=true;
        if(rule==LootRule.Loot && Relic.Is(drop.Id)) { Claims?.Invoke(drop.Id); return (0,0); }
        int count=most;
        long paid=0;
        if(rule==LootRule.Loot) count-=character.Inventory.Gain(drop.Id,most);
        else if(rule==LootRule.Sell)
        {
            paid=CanAutoSell(item) ? AutoPrice(item,most) : 0;
            if(paid<=0 || paid>int.MaxValue-combat.CoinsCopper) return (0,0);
            combat.AddCoins((int)paid);
        }
        drop.Count-=count;
        if(drop.Count==0) corpse.Drops.Remove(drop);
        return (count,paid);
    }

    private void Tell(ItemDef item,LootRule rule,int count,long paid)
    {
        if(count==0) return;
        Message?.Invoke(rule switch {
            LootRule.Sell=>$"Sold {item.Name} ×{count} for {Currency.Format((int)paid)}.",
            LootRule.Destroy=>$"Destroyed {item.Name} ×{count}.",
            _=>$"You loot {item.Name} ×{count}."
        });
    }

    private void Finish(Remains corpse)
    {
        if(corpse.Copper==0 && corpse.Drops.Count==0 && Pending.Remove(corpse))
            { _assignable.Remove(corpse); _openRolls.Remove(corpse); Collected?.Invoke(corpse.Id); }
    }

    /// <summary>Collects waiting coins. A free corpse is claimed whole.</summary>
    internal void TakeAllCoins()
    {
        foreach(var corpse in Pending.Where(c=>c.Copper>0 && !NeedsLeader(c)).ToArray()) { TakeCoins(corpse); Finish(corpse); }
        foreach(var corpse in Free.Where(c=>c.Copper>0).ToArray()) Reach(corpse);
        Changed?.Invoke();
    }

    /// <summary>Lore items that stay behind had a message of their own.</summary>
    private void TellNoRoom(IEnumerable<InventoryItem> left,string text)
    {
        if(left.Any(d=>!Relic.Is(d.Id) && !character.Inventory.Refuses(d.Id))) Message?.Invoke(text);
    }

    /// <summary>Collects an item into the slot it was dragged to, as many as go in there.</summary>
    /// <param name="most">Zero for all.</param>
    internal bool TakeTo(string id,InventoryItem bag,int slot,int most=0)
    {
        if(ItemDatabase.Get(id) is not {} item || !Pending.Concat(Free).Any(c=>c.Drops.Any(d=>d.Id==id))) return false;
        if(most<=0) most=int.MaxValue;
        if(character.Inventory.Refuses(id)) { Message?.Invoke(item.AlreadyOwned); return false; }
        int done=0;
        var own=Pending.Where(c=>!NeedsLeader(c) && c.Drops.Any(d=>d.Id==id)).ToArray();
        if(own.Length>0 && Relic.Is(id)) { Claims?.Invoke(id); return false; }
        foreach(var corpse in own)
        {
            bool full=false;
            foreach(var drop in corpse.Drops.Where(d=>d.Id==id).ToArray())
            {
                int wanted=Math.Min(drop.Count,most-done);
                int count=wanted-character.Inventory.GainAt(bag,slot,id,wanted);
                done+=count;
                drop.Count-=count;
                if(drop.Count==0) corpse.Drops.Remove(drop);
                full=count<wanted || done==most;
                if(full) break;
            }
            Finish(corpse);
            if(full) break;
        }
        // The server answers later, so this one goes wherever there is room.
        if(own.Length==0 && Free.Find(c=>c.Drops.Any(d=>d.Id==id)) is {} free) Reach(free,id,most:most);
        if(done==0) return false;
        Tell(item,LootRule.Loot,done,0);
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
        foreach(var corpse in Free.ToArray()) Reach(corpse);
        TellNoRoom(Pending.Where(c=>!NeedsLeader(c)).SelectMany(c=>c.Drops),"No room. Unclaimed loot stays here.");
        Changed?.Invoke();
    }
}
