using System.Text.Json;
using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Items;
using static CampCheck.Diagnostics.MobClassChecks;

namespace CampCheck.Diagnostics;

/// <summary>What fits in which gear slot, what it adds, and how it is saved. Needs no world. InventoryChecks runs it.</summary>
internal static class GearSlotChecks
{
    internal static void Run(Action<bool,string> check)
    {
        ItemDef Named(string name)=>ItemDatabase.All.First(i=>i.Name.Equals(name,StringComparison.OrdinalIgnoreCase));
        ItemDef cloak=Named("Cloak of Flames"),shield=Named("Kite Shield"),bow=Named("Longbow"),arrow=Named("Arrow"),
            lute=Named("Lute"),dagger=Named("Dagger"),greatsword=Named("Two Handed Sword");
        foreach(var slot in Enum.GetValues<EquipSlot>())
            check(ItemDatabase.All.Any(i=>i.Fits(slot)),$"something fits in {ItemDatabase.SlotDisplayName(slot)}");
        check(!ItemDatabase.All.Any(i=>i.BagSlots>0 && i.Slots.Any()),"no container is worn, because its contents would be lost");

        var warrior=MobClassChecks.Player(ClassId.Warrior,20);
        int ac=warrior.ArmorClass;
        float haste=warrior.HastePct;
        check(warrior.Equip(shield.Id) && warrior.GetEquippedItem(EquipSlot.OffHand)==shield && warrior.ArmorClass==ac+shield.Ac && shield.Ac>0,"a shield goes in the off hand and adds its armor");
        check(warrior.Equip(cloak.Id) && warrior.ArmorClass>=ac+shield.Ac+cloak.Ac && cloak.Ac>0 && warrior.HastePct>haste,"a cloak goes on the back and adds armor and haste");
        check(warrior.GetAttributeLines().First(l=>l.Key=="AC").Parts.Any(p=>p.Source==cloak.Name),"the armor tooltip names the cloak");
        warrior.Unequip(EquipSlot.Back);
        check(warrior.ArmorClass==ac+shield.Ac && warrior.HastePct==haste,"taking it off removes them");
        check(!warrior.Equip(greatsword.Id),"a two-handed weapon needs an empty off hand");
        warrior.Unequip(EquipSlot.OffHand);
        check(warrior.Equip(greatsword.Id) && !warrior.Equip(shield.Id),"and then keeps it empty");
        check(warrior.Equip(bow.Id) && warrior.GetEquippedItem(EquipSlot.MainHand)==greatsword,"a bow leaves the main hand alone");
        check(warrior.Equip(arrow.Id,null,20) && warrior.EquippedCount(EquipSlot.Ammo)==20,"a stack of arrows is worn whole");
        check(!MobClassChecks.Player(ClassId.Warrior,12).Equip(dagger.Id,EquipSlot.OffHand) && !MobClassChecks.Player(ClassId.Cleric,50).Equip(Named("Mace").Id,EquipSlot.OffHand),"no second weapon without Dual Wield");

        int Hurt(string main,string? off)
        {
            var fighter=MobClassChecks.Player(ClassId.Warrior,20);
            fighter.DebugUnkillable=true;
            fighter.Equip(main);
            if(off!=null && !fighter.Equip(off,EquipSlot.OffHand)) return -1;
            var engine=Engine(fighter);
            var wisp=Custom(engine,ClassId.Warrior,10,MobSpecial.MagicWeaponOnly);
            engine.SetTarget(wisp);
            engine.StartAutoAttack();
            Fight(engine,120);
            return wisp.MaxHp-wisp.Hp;
        }
        const string plain="fine_steel_long_sword",magic="short_sword_of_the_ykesha";
        int alone=Hurt(plain,null),second=Hurt(plain,magic),first=Hurt(magic,null);
        check(alone==0 && second>0 && second<first,$"an off-hand weapon strikes on its own, less often than the main hand ({second} against {first})");

        var bard=MobClassChecks.Player(ClassId.Bard,20);
        bard.Equip(lute.Id);
        check(bard.GetEquippedItem(EquipSlot.OffHand)==lute && SkillDatabase.SongPowerMultiplier(BardInstrument.Stringed,bard)>1,"an off-hand lute strengthens songs");

        // The gear of a save from before these slots existed.
        CharacterState Load(ClassId cls,string gear)
        {
            var save=JsonSerializer.Deserialize<CharacterSave>($$"""{"Level":20,"Gear":{{gear}},"Bag":["{{shield.Id}}"]}""")!;
            var state=MobClassChecks.Player(cls,20);
            state.RestoreSave(save);
            return state;
        }
        var old=Load(ClassId.Bard,$$"""{"MainHand":"{{lute.Id}}","Ear1":"bone_earring","Ear2":"bone_earring_2"}""");
        check(old.GetEquippedItem(EquipSlot.OffHand)==lute && old.GetEquippedItem(EquipSlot.MainHand)==null && old.EquippedItemIds.Count==3
            && old.Inventory.AllIds().SequenceEqual([shield.Id]),"an old save keeps its gear, and its lute moves to the off hand");
        old=Load(ClassId.Ranger,$$"""{"MainHand":"{{bow.Id}}","Range":"{{Named("Hunting Bow").Id}}"}""");
        check(old.GetEquippedItem(EquipSlot.Range)!.Name=="Hunting Bow" && old.Inventory.AllIds().Contains(bow.Id),"a moved item without a free slot goes to the inventory");
        var again=JsonSerializer.Deserialize<CharacterSave>(JsonSerializer.Serialize(new CharacterSave{Level=20,Gear=new(warrior.EquippedItemIds),GearCounts=new(warrior.EquippedCounts)}))!;
        var loaded=MobClassChecks.Player(ClassId.Warrior,20);
        loaded.RestoreSave(again);
        check(loaded.EquippedItemIds.OrderBy(g=>g.Key).SequenceEqual(warrior.EquippedItemIds.OrderBy(g=>g.Key)) && loaded.EquippedCount(EquipSlot.Ammo)==20,"new slots and the arrow count survive a save");
    }
}
