using CampCheck.Game.Characters;

namespace CampCheck.Game.Items;

/// <summary>What a player left where they died. Plain data that belongs to the zone it lies in.</summary>
public sealed class PlayerCorpse
{
    public string Id {get;set;}=Guid.NewGuid().ToString("N");
    public string Owner {get;set;}="";
    public string Zone {get;set;}="";
    public string Model {get;set;}="";
    public float Height {get;set;}
    public byte Face {get;set;}
    /// <summary>The owner did not show their helmet, so the corpse does not either.</summary>
    public bool HidesHelmet {get;set;}
    public float X {get;set;}
    public float Y {get;set;}
    public float Z {get;set;}
    public float Yaw {get;set;}
    /// <summary>Seconds of play since the death. Time away from the game does not count.</summary>
    public float Age {get;set;}
    /// <summary>What this death added to the owner's debt, less what a resurrection gave back.</summary>
    public long Debt {get;set;}
    public bool Raised {get;set;}
    /// <summary>Another player's resurrection that the owner has accepted, and is on the way to.</summary>
    public string? CalledBy {get;set;}
    public string? CalledWith {get;set;}
    public int Copper {get;set;}
    public Dictionary<EquipSlot,InventoryItem> Gear {get;set;}=[];
    public Inventory Pack {get;set;}=new();

    internal const float DecaySeconds=7*24*3600f, RaisableSeconds=3*3600f;
    internal bool IsEmpty=>Copper==0 && Gear.Count==0 && !Pack.AllIds().Any();
    internal bool IsGone=>Age>=(IsEmpty ? RaisableSeconds : DecaySeconds);
    internal bool CanRaise=>!Raised && Age<RaisableSeconds;
    internal string Name=>$"{Owner}'s corpse";

    // What another player may take after killing the owner. EverQuest left out what was held, and whatever was safe in a bag.
    private static bool IsHeld(EquipSlot slot)=>slot is EquipSlot.MainHand or EquipSlot.OffHand or EquipSlot.Range or EquipSlot.Ammo;
    private static bool MayGo(InventoryItem? item)=>item!=null && ItemDatabase.Get(item.Id) is {IsNoDrop:false,BagSlots:0};

    internal IEnumerable<InventoryItem> Spoils()=>Gear.Where(g=>!IsHeld(g.Key) && MayGo(g.Value)).OrderBy(g=>g.Key).Select(g=>g.Value).Concat(Pack.Root.Slots.Where(MayGo).Select(i=>i!));

    /// <summary>Takes one of them off the corpse, or gives null when it is not there any more.</summary>
    internal InventoryItem? TakeSpoil(string id)
    {
        if(Spoils().FirstOrDefault(i=>i.Id==id) is not {} item) return null;
        foreach(var slot in Gear.Where(g=>g.Value==item).Select(g=>g.Key).ToList()) Gear.Remove(slot);
        if(Array.IndexOf(Pack.Root.Slots,item) is >=0 and var at) Pack.Root.Slots[at]=null;
        return item;
    }
}

/// <summary>The corpses of players in every zone, and the only place that adds, moves or removes one.</summary>
internal sealed class Graveyard
{
    internal List<PlayerCorpse> All {get;private set;}=[];
    internal event Action<PlayerCorpse,bool>? Appeared;
    internal event Action<PlayerCorpse>? Vanished;

    internal void Restore(List<PlayerCorpse>? records)
    {
        foreach(var old in All) Vanished?.Invoke(old);
        All=records??[];
        foreach(var corpse in All) Appeared?.Invoke(corpse,true);
    }

    internal void Add(PlayerCorpse corpse) { All.Add(corpse); Appeared?.Invoke(corpse,false); }

    internal void Remove(PlayerCorpse corpse) { if(All.Remove(corpse)) Vanished?.Invoke(corpse); }

    internal void Move(PlayerCorpse corpse,float x,float y,float z)
    {
        (corpse.X,corpse.Y,corpse.Z)=(x,y,z);
        Vanished?.Invoke(corpse);
        Appeared?.Invoke(corpse,true);
    }

    internal void Tick(float dt)
    {
        foreach(var corpse in All.ToArray())
            if((corpse.Age+=dt)>=0f && corpse.IsGone) Remove(corpse);
    }
}
