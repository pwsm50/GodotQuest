using CampCheck.Game;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Debug mode's creature summoning: the list, the window, the chat, and whether a summoned creature fights, rewards and
/// saves as it does at home. CAMP_CHECK_SUMMON_ONLY=1 runs in Greater Faydark, a zone code runs it there.
/// </summary>
internal static class SummonChecks
{
    internal static async Task Run(GameplaySession game,WorldSession world,Func<string,Task> capture)
    {
        void Check(bool ok,string message)
        {
            if(!ok) throw new InvalidOperationException(message);
            GD.Print("SUMMON ok: "+message);
        }
        async Task Frames() { for(int i=0;i<3;i++) await game.ToSignal(game.GetTree(),SceneTree.SignalName.ProcessFrame); }
        async Task Click(Control c)
        {
            var at=c.GetGlobalRect().GetCenter();
            game.GetViewport().PushInput(new InputEventMouseMotion{Position=at,GlobalPosition=at},true);
            foreach(bool down in new[]{true,false})
                game.GetViewport().PushInput(new InputEventMouseButton{Position=at,GlobalPosition=at,ButtonIndex=MouseButton.Left,Pressed=down},true);
            await Frames();
        }
        async Task Press(Key key,char letter='\0')
        {
            foreach(bool down in new[]{true,false})
                game.GetViewport().PushInput(new InputEventKey{Keycode=key,PhysicalKeycode=key,Unicode=down?letter:0,Pressed=down},true);
            await Frames();
        }
        async Task Type(string text) { foreach(char c in text) await Press(Key.None,c); }

        var (stand,facing)=(world.Player!.GlobalPosition,world.Player.FacingYaw);

        // ----- the list
        var clock=System.Diagnostics.Stopwatch.StartNew();
        var catalog=MobCatalog.Catalog;
        GD.Print($"SUMMON {catalog.Count} creatures of {catalog.Mobs.Select(m=>m.Zone).Distinct().Count()} zones, waited {clock.ElapsedMilliseconds} ms");
        Check(ZonePopulation.Codes.All(z=>ZoneExits.NameOf(z)!=z),"every zone has a name");
        foreach(string zone in ZonePopulation.Codes)
            if(ZonePopulation.Load(zone) is {} population)
                foreach(var type in population.Types.Values)
                    if(!type.Unseen && catalog.ByType(zone,type.Id)?.Name.Replace('\'','`')!=type.Name.Replace('\'','`')) throw new InvalidOperationException($"{type.Name} of {zone} is missing");
        var labels=catalog.Find("",int.MaxValue,out _);
        var wrong=labels.FirstOrDefault(e=>catalog.Named(e.Label)!=e || catalog.Named(e.Item.Key)!=e);
        Check(wrong==null,"every name in the list leads to its own creature"+(wrong==null ? "" : ": "+wrong.Label));
        var odd=catalog.Mobs.Select(m=>(m,Def:m.Make(Random.Shared))).Where(x=>x.Def.Name!=x.m.Name || x.Def.Level<x.m.Level || x.Def.Level>x.m.MaxLevel || x.Def.Point!=null || x.Def.HomeZone!=x.m.Zone).ToList();
        Check(odd.Count==0,"every creature can be made: "+string.Join(", ",odd.Take(5).Select(x=>x.m.Key+" "+x.Def.Name)));
        Check(catalog.Resolve("lord nagafen") is ({Item.Zone:"soldungb"},1) && catalog.Resolve("Lord Nagafen 2")?.Count==2,"a unique name is enough");
        var pawns=catalog.Find("orc pawn",5,out _);
        Check(pawns[0].Item.Zone==MobCatalog.Here || !catalog.Mobs.Any(m=>m.Zone==MobCatalog.Here && m.Name=="orc pawn"),"the local one comes first");
        Check(catalog.Find("blackburrow gnoll",5,out int gnolls).All(e=>e.Item.Zone=="blackburrow") && gnolls>5,"a zone's name narrows the search");

        // ----- fighting and rewards
        game.Escape.SetDebugEnabled(false);
        int before=game.Content.Npcs.Count;
        game.ChatInput("/summonmob Lord Nagafen");
        Check(game.Content.Npcs.Count==before,"/summonmob needs debug mode");
        game.Escape.SetDebugEnabled(true);
        game.DebugTools!.Hide();
        game.Character.DebugUnkillable=true;
        CombatMob Foe(SpawnedNpc n)=>game.Combat.Mobs.Single(m=>m.DefId==n.Id);
        SpawnedNpc One(string label)
        {
            var made=game.Summon((catalog.Resolve(label) ?? throw new InvalidOperationException("Nobody is called "+label)).Entry.Item);
            Check(made.Count==1 && made[0].IsAlive && game.Target==made[0],$"{label} appears and is targeted");
            return made[0];
        }
        (long Xp,Dictionary<int,int> Standing,List<Remains> Corpses) Kill(SpawnedNpc npc)
        {
            long xp=game.Character.Experience;
            var standing=game.Factions.AllEarned.ToDictionary(f=>f.Key,f=>f.Value);
            List<Remains> corpses=[];
            void Fell(Remains r,bool old)=>corpses.Add(r);
            game.Loot.Created+=Fell;
            game.Combat.DebugKill(Foe(npc));
            game.Loot.Created-=Fell;
            return (game.Character.Experience-xp,game.Factions.AllEarned.Where(f=>f.Value!=standing.GetValueOrDefault(f.Key)).ToDictionary(f=>f.Key,f=>f.Value),corpses);
        }

        var nagafen=One("Lord Nagafen");
        var dragon=Foe(nagafen);
        Check(nagafen.Def is {Level:55,IsRaidBoss:true,NpcTypeId:32040,AttacksOnSight:true} && nagafen.MaxHp>=20000,$"Nagafen is the raid boss, {nagafen.MaxHp:N0} hit points");
        Check(dragon.Raid!=null && dragon.Profile.TypeId==32040 && dragon.Profile.Spells.Entries.Count>0,"with his raid rules and spells");
        for(int i=0;i<40 && !dragon.Aggroed;i++) game.TickForTest(.25f,1);
        Check(dragon.Aggroed,"he attacks on sight");
        await capture("summon-nagafen");
        var spoils=Kill(nagafen);
        Check(spoils.Xp>0,$"he gives {spoils.Xp:N0} experience");
        var hits=FactionTable.Hits(nagafen.Def.FactionGroup);
        Check(hits.Count>0 && spoils.Standing.Count>0 && spoils.Standing.Keys.All(hits.ContainsKey),"he moves his factions: "+string.Join(", ",spoils.Standing.Select(f=>$"{FactionTable.Name(f.Key)} {f.Value:+#;-#}")));
        Check(spoils.Corpses is [{Name:"Lord Nagafen",Drops.Count:>0}],"he drops "+string.Join(", ",spoils.Corpses[0].Drops.Select(d=>ItemDatabase.Get(d.Id)!.Name)));
        var table=LootTables.Creatures[32040];
        Check(LootTables.Find("soldungb",nagafen.Def)==table,"from his own table");

        var gnoll=One("blackburrow/17002");
        Check(gnoll.Name=="a gnoll shaman" && Foe(gnoll).Profile.Class==Game.Characters.ClassId.Shaman && LootTables.Find(gnoll.Def.HomeZone!,gnoll.Def)?.Type==17002,"a gnoll shaman has a shaman's spells and its own loot");
        Check(gnoll.Def.Level is >=7 and <=11,"at a level it has in the wild");
        Kill(gnoll);

        var pawn=One(catalog.Mobs.First(m=>m.Zone=="gfaydark" && m.Name=="orc pawn").Key);
        Check(Foe(pawn).Profile.TypeId>0 || Foe(pawn).Profile.Name.Contains("orc"),"an orc pawn keeps its class");
        Check(Kill(pawn).Xp>0 && LootTables.Find("gfaydark",pawn.Def)?.Name.Contains("orc")==true,"and its rewards");

        // ----- peaceful ones
        var merchant=catalog.Mobs.First(m=>m.Kind==NpcKind.Merchant && m.Zone!=world.ZoneCode && m.Type is {} t && MerchantStock.For(m.Zone,m.Make(Random.Shared)).Count>5);
        var trader=game.Summon(merchant)[0];
        Check(!trader.Def.IsAttackable && trader.Def.IsMerchant && !game.Combat.Mobs.Any(m=>m.DefId==trader.Id),$"{trader.Name} of {merchant.ZoneName} is a peaceful merchant");
        game.Factions.Add(FactionTable.Primary(trader.Def.FactionGroup),2000);
        game.TryTradeForTest(trader);
        Check(game.Vendor.IsOpen,"who opens a shop");
        game.Vendor.Close();

        // ----- what a death brings
        async Task<List<SpawnedNpc>> After(SpawnedNpc npc)
        {
            var known=game.Content.Npcs.Where(n=>n.IsAlive).ToHashSet();
            Kill(npc);
            game.TickForTest(.2f,2);
            await Frames();
            return game.Content.Npcs.Where(n=>n.IsAlive && !known.Contains(n)).ToList();
        }
        var second=await After(One("Varsoon"));
        Check(second.Any(n=>n.Name=="Varsoon the Undying" && n.Def.Level>1),"Varsoon's death brings Varsoon the Undying");
        var sharks=await After(One("a diseased shark"));
        Check(sharks.Count(n=>n.Name=="a young shark")==3,"a diseased shark leaves three young ones");

        // ----- quests, away from home as well
        int scripted=0;
        foreach(var giver in catalog.Mobs.Where(m=>m.Zone!=world.ZoneCode && m.Kind==NpcKind.QuestNpc).Take(60))
        {
            if(game.Summon(giver).FirstOrDefault() is not {} npc) continue;
            if(!npc.Def.IsAttackable && game.Converse(npc,"Hail")) scripted++;
            game.Content.EndDialog();
            game.RemoveForTest(npc);
        }
        Check(scripted>10,$"{scripted} of 60 quest characters from other zones answer a hail");

        // ----- saving
        var folder=Directory.CreateTempSubdirectory("campcheck-summon");
        try
        {
            var vox=One("Lady Vox");
            int level=vox.Def.Level,hp=vox.MaxHp;
            var shaman=One("blackburrow/17002");
            int shamanLevel=shaman.Def.Level;
            game.CaptureWorld("test").Write(folder.FullName);
            var save=WorldSave.Read(folder.FullName,world.ZoneCode)!;
            Check(save.Actors[vox.Id].Created?.SummonedAs=="permafrost/73057","a summoned creature is saved by its entry");
            game.RemoveForTest(vox);
            game.RemoveForTest(shaman);
            game.RestoreWorld(folder.FullName,"test");
            var back=game.Content.FindNpc(vox.Id);
            Check(back is {IsAlive:true,Def.IsRaidBoss:true} && back.Def.Level==level && back.MaxHp==hp && back.Def.NpcTypeId==73057 && Foe(back).Raid!=null && back.Def.FactionGroup>0,"and comes back whole");
            Check(game.Content.FindNpc(shaman.Id)?.Def.Level==shamanLevel,"at the same level");
            game.Combat.DebugKill(Foe(back!));
            game.Combat.DebugKill(Foe(game.Content.FindNpc(shaman.Id)!));
        }
        finally { folder.Delete(true); }

        // ----- the window
        // Lady Vox's roar may have driven the player to a place without room.
        game.Character.ClearEffects();
        world.Player.GlobalPosition=stand;
        world.Player.SetFacingYaw(facing);
        await Press(Key.F8);
        if(!game.DebugTools!.Visible) game.DebugTools.Show();
        await Frames();
        var ui=game.DebugTools.MobsForTest;
        Check(ui.Search.IsVisibleInTree() && ui.List.ItemCount==200,"the window starts with the first 200 creatures");
        await Click(ui.Search);
        await Type("emperor crush");
        Check(ui.List.GetItemText(0).StartsWith("Emperor Crush   ·   18"),"typing finds the creature: "+ui.List.GetItemText(0));
        await capture("summon-window");
        int emperors=game.Content.Npcs.Count(n=>n.Name=="Emperor Crush");
        ui.Amount.GetLineEdit().Text="3";
        await Click(ui.Summon);
        var three=game.Content.Npcs.Where(n=>n.Name=="Emperor Crush").Skip(emperors).ToList();
        Check(three.Count==3 && three.Select(n=>(n.WorldX,n.WorldZ)).Distinct().Count()==3,$"three appear side by side ({three.Count} of 3 found room, {game.DebugTools.StatusForTest})");
        await capture("summon-three");
        foreach(var n in three) game.Combat.DebugKill(Foe(n));
        game.DebugTools.Hide();

        // ----- the chat
        game.Chat.Begin("/");
        await Type("summonmob fippy");
        Check(game.Chat.SuggestionCount>=1,"the chat suggests names");
        await capture("summon-chat");
        await Press(Key.Tab);
        var input=(LineEdit)game.GetViewport().GuiGetFocusOwner();
        Check(input.Text=="/summonmob Fippy Darkpaw " && game.Chat.SuggestionCount==0,"Tab completes: "+input.Text);
        await Press(Key.Enter);
        Check(game.Target?.Name=="Fippy Darkpaw","and Enter summons him");
        Kill(game.Target!);
        GD.Print("SUMMON passed");
    }
}
