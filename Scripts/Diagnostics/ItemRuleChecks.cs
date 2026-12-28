using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Items;

namespace CampCheck.Diagnostics;

/// <summary>Lore, No Rent, races and deities. Needs no world. InventoryChecks runs it.</summary>
internal static class ItemRuleChecks
{
    internal static void Run(Action<bool,string> check)
    {
        static ItemDef Item(int number)=>ItemDatabase.Get(DroppedItems.IdOf(number))!;
        static CharacterState Someone(RaceId race,ClassId cls,DeityId? deity=null)
        {
            var draft=new CharacterDraft{Name="Tester",Race=race,Class=cls,Deity=deity??CharacterCreationRules.GetAvailableDeities(race,cls)[0]};
            draft.SetBonus(StatId.Stamina,CharacterCreationRules.BonusAttributePoints);
            return new CharacterState(draft);
        }
        static int Held(CharacterState who,ItemDef item)=>who.Inventory.AllIds().Count(id=>id==item.Id);

        ItemDef cap=Item(1001),small=Item(1013),ring=Item(13731),bag=Item(17310),dagger=Item(7012);
        check(small.Name=="Small Cloth Cap" && cap.Races!.Contains(RaceId.Iksar) && !cap.Races.Contains(RaceId.Dwarf) && !small.Races!.Contains(RaceId.Troll),"items know the races that they are made for");
        var dwarf=Someone(RaceId.Dwarf,ClassId.Warrior);
        check(dwarf.CannotEquip(cap,EquipSlot.Head)=="Your race cannot equip that item." && dwarf.Equip(small.Id),"a dwarf wears the small cap and not the ordinary one");
        check(Someone(RaceId.VahShir,ClassId.Beastlord).CannotEquip(Item(1025),EquipSlot.Head)==null,"a Vah Shir wears the large one");
        int odd=0,sets=0;
        foreach(RaceId race in Enum.GetValues<RaceId>())
            foreach(ClassId cls in Enum.GetValues<ClassId>())
            {
                if(CharacterCreationRules.GetAvailableDeities(race,cls).Count==0) continue;
                var fresh=Someone(race,cls);
                fresh.SetEquipmentSet(GearTier.Starter);
                sets++;
                foreach(var (slot,id) in fresh.EquippedItemIds)
                    if(fresh.CannotEquip(ItemDatabase.Get(id)!,slot) is {} why) { odd++; Godot.GD.Print($"RULES note: {race} {cls} {id}: {why}"); }
            }
        check(sets>60 && odd==0,$"all {sets} kinds of new characters may wear what they start with");

        ItemDef hat=Item(1528);
        check(hat.Deities==8 && Someone(RaceId.Iksar,ClassId.Necromancer,DeityId.CazicThule).CannotEquip(hat,EquipSlot.Head)==null
            && Someone(RaceId.Human,ClassId.Necromancer,DeityId.Innoruuk).CannotEquip(hat,EquipSlot.Head)=="Your deity does not allow that item.","only followers of Cazic-Thule wear their god's hat");

        var who=Someone(RaceId.Human,ClassId.Warrior);
        check(ring.IsLore && who.Inventory.Gain(ring.Id,2)==1 && who.Inventory.Gain(ring.Id)==1 && !who.Inventory.Grant(ring.Id) && Held(who,ring)==1,"of a Lore item only one comes in");
        check(who.Inventory.Take(ring.Id) && who.Equip(ring.Id,EquipSlot.Finger1) && who.Inventory.Refuses(ring.Id) && who.CannotEquip(ring,EquipSlot.Finger2)!=null,"one that is worn counts, also for the other finger");
        check(who.MoveEquipped(EquipSlot.Finger1,EquipSlot.Finger2)==null && who.GetEquippedItem(EquipSlot.Finger2)==ring,"it still moves to the other finger");
        check(who.Inventory.Store(ring.Id)==0 && who.Unequip(EquipSlot.Finger2)==ring && Held(who,ring)==1,"and back into a bag");
        who.Vault.Own.Slots[0]=who.Inventory.Root.Slots[0];
        who.Inventory.Root.Slots[0]=null;
        check(Held(who,ring)==0 && who.Inventory.Refuses(ring.Id),"one in the bank counts too");

        check(bag is {IsNoRent:true,BagSlots:>0},"a summoned satchel does not last");
        who=Someone(RaceId.Human,ClassId.Paladin);
        who.Inventory.Store(bag.Id);
        who.Inventory.Root.Slots[0]!.Slots[0]=new(){Id=dagger.Id};
        who.Vault.Own.Slots[0]=new(){Id=bag.Id,Slots=[new(){Id="bone_chip",Count=3}]};
        ItemDef shadow=Item(6309);
        who.SetLevel(60);
        check(shadow.IsNoRent && who.Equip(shadow.Id) ,"a summoned hammer can be wielded");
        who.Expire();
        check(who.GetEquippedItem(EquipSlot.MainHand)==null && Held(who,shadow)==0 && Held(who,bag)==0 && Held(who,dagger)==1 && who.Inventory.AllIds().Count(i=>i=="bone_chip")==3 && who.Vault.Own.Slots[0]==null,
            "after a long absence No Rent items are gone, and what was in their bags is kept");
    }
}
