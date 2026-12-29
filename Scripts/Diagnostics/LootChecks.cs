using CampCheck.Game;
using CampCheck.Game.Items;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

internal static class LootChecks
{
    internal static void Run(WorldSession world,string folder)
    {
        static void Check(bool ok,string message) { if(!ok) throw new InvalidOperationException(message); }
        LootTableChecks.Run();
        MerchantChecks.Run(world.Gameplay!,world);
        var inv=new Inventory();
        Check(inv.Root.Slots.Length==12 && inv.Store("bone_chip",21)==0 && inv.Root.Slots[1]?.Count==1,"stack spill");
        Check(inv.Store("field_pouch",2)==0,"unstackable pouches");
        var pouch=inv.Root.Slots[2]!;
        var child=inv.Root.Slots[3]!;
        Check(inv.Move(inv.Root,3,pouch,0) && !inv.Move(inv.Root,2,child,0),"nested bag cycle");
        int Bones()=>inv.Root.Contents().Where(x=>x.Id=="bone_chip").Sum(x=>x.Count);
        Check(!inv.Move(inv.Root,0,child,0) && !inv.Split(inv.Root,0,child,0,5) && child.Slots[0]==null && inv.Root.Slots[0]?.Count==20 && Bones()==21,"nothing goes into a bag inside a bag, and nothing is lost or doubled by trying");
        // Saves from before that rule may have things in there. They stay and can be taken out.
        (child.Slots[0],inv.Root.Slots[0])=(inv.Root.Slots[0],null);
        Check(inv.Move(child,0,inv.Root,0) && child.Slots[0]==null && Bones()==21,"nested stack comes out");
        (child.Slots[0],inv.Root.Slots[0])=(inv.Root.Slots[0],null);
        Check(inv.Store("silk_thread",500)==200 && child.Slots.Skip(1).All(x=>x==null) && Bones()==21,"full inventory remainder");
        Check(Currency.Format(1234)=="1p  2g  3s  4c","currency");
        var game=world.Gameplay!;
        var ledger=game.Loot;
        int before=game.Combat.CoinsCopper;
        var victims=game.Content.Npcs.Where(n=>n.Def.IsAttackable && n.IsAlive).Take(2).ToArray();
        // Real tables may give nothing, so the window is checked with a known corpse.
        int coin=7;
        ledger.Roll=_=>new(coin,[new(){Id="bone_chip"}]);
        foreach(var npc in victims) game.Content.NotifyNpcKilled(npc.Id);
        Check(game.LootPanel.Visible && ledger.Pending.Count==2 && game.Actors.CorpseCount==2,"kill aggregation");
        int coins=coin*victims.Length;
        Check(game.Combat.CoinsCopper==before+coins && ledger.Pending.All(c=>c.Copper==0),"automatic coin credit");
        int checkedClips=0;
        foreach(var corpse in ledger.Pending)
        {
            var holder=game.Actors.GetNode<Node3D>("Npc_"+corpse.Id);
            foreach(var ap in NearMobTemplate.FindAll<AnimationPlayer>(holder))
            {
                if(!ap.IsPlaying()) continue;
                var clip=NearMobTemplate.PickClip(ap,AvatarAnimState.Death,out var duration);
                Check(clip!=null && ap.CurrentAnimation==clip,"native death clip");
                ap.Advance(duration+1);
                Check(!ap.IsPlaying() && Math.Abs(ap.CurrentAnimationPosition-duration)<.001,"death held at end");
                checkedClips++;
            }
        }
        GD.Print($"CHAT held native death clips: {checkedClips}");
        game.LootPanel.Close();
        game.ChatInput("/lootrules");
        Check(game.LootPanel.Visible,"rules");
        game.ChatInput("/loot");
        var first=ledger.Pending[0];
        var material=first.Drops[0].Id;
        ledger.Rules[material]=LootRule.Sell;
        var snapshot=new CharacterSave();
        snapshot.Capture(world);
        snapshot.Pack=inv;
        snapshot.Write(folder);
        var saved=CharacterSave.Read(folder).Single();
        Check(saved.Pack!.Root.Slots[2]!.Slots[0]!.Slots[0]!.Count==20,"nested save");
        ledger.Restore(saved.ZoneLoot[world.ZoneCode],saved.LootRules);
        Check(ledger.Rules[material]==LootRule.Sell && ledger.Pending.Count==2 && ledger.Pending[0].Id==first.Id,"loot save");
        Check(game.Combat.CoinsCopper==before+coins,"no duplicate credit on restore");
        game.Character.Inventory.Grant("field_pouch");
        game.Sheet.UpdateBag();
        ledger.TakeAll();
        ledger.TakeAll();
        Check(game.LootPanel.Visible,"player-opened loot window stays when empty");
        Check(game.Actors.CorpseCount==0 && ledger.Pending.Count==0 && game.Combat.CoinsCopper==before+coins,"single collection");
        coin=0;
        ledger.Kill(victims[0]);
        Check(game.Combat.CoinsCopper==before+coins+Math.Max(1,ItemDatabase.Get(material)!.ValueCopper/2),"auto sell pays half");
        var bound=ItemDatabase.All.First(i=>i.IsNoDrop && i.ValueCopper>100);
        var roll=ledger.Roll;
        int purse=game.Combat.CoinsCopper;
        ledger.Roll=_=>new(0,[new(){Id=bound.Id}]);
        ledger.SetRule(bound.Id,LootRule.Sell);
        ledger.Kill(victims[0]);
        Check(game.Combat.CoinsCopper==purse && ledger.Pending.Single().Drops.Single().Id==bound.Id,"auto sell leaves No Drop items");
        ledger.Take(bound.Id);
        ledger.SetRule(bound.Id,LootRule.Manual);
        ledger.Roll=roll;
        int count=game.Character.Inventory.AllIds().Count(x=>x==material);
        ledger.SetRule(material,LootRule.Destroy);
        ledger.Kill(victims[0]);
        ledger.SetRule(material,LootRule.Loot);
        ledger.Kill(victims[0]);
        Check(game.Character.Inventory.AllIds().Count(x=>x==material)==count+1 && !ledger.Pending.SelectMany(x=>x.Drops).Any(x=>x.Id==material),"auto loot and destroy");
        void Slay() => game.Content.NotifyNpcKilled(game.Content.Npcs.First(n=>n.Def.IsAttackable && n.IsAlive).Id);
        ledger.TakeAll();
        game.LootPanel.Close();
        Slay();
        Check(ledger.Pending.Count==0 && !game.LootPanel.Visible,"a fully auto-looted kill opens nothing");
        ledger.SetRule(material,LootRule.Manual);
        Slay();
        Check(game.LootPanel.Visible,"kill opens loot window");
        ledger.TakeAll();
        Check(ledger.Pending.Count==0 && !game.LootPanel.Visible,"emptied loot window closes itself");
        game.ChatInput("/loot");
        Slay();
        ledger.TakeAll();
        Check(ledger.Pending.Count==0 && game.LootPanel.Visible,"a kill does not take over a window the player opened");
        game.LootPanel.Close();
        ledger.Roll=_=>new(13,[]);
        int prior=game.Combat.CoinsCopper;
        ledger.Kill(victims[0]);
        Check(ledger.Pending.Count==0 && game.Combat.CoinsCopper==prior+13,"coin-only kill");
        ledger.Restore([new Remains{Copper=9}],ledger.Rules);
        Check(ledger.Pending.Count==0 && game.Combat.CoinsCopper==prior+22,"collect legacy coins");
        GD.Print("CHAT loot passed: corpses, rules, currency, aggregation, capacity, nested bags, save round trip");
    }
}
