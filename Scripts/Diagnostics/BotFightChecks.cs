using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.UI;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Lets summoned groups and raids fight practice mobs at every gear level. Run with CAMP_CHECK_BOTS_ONLY=1,
/// or with gear, classes, player, raid or named for one part.</summary>
internal static class BotFightChecks
{
    private sealed class Tally
    {
        public readonly Dictionary<ClassId,HashSet<string>> Used=[];
        public readonly HashSet<string> OnFriends=[];
        public readonly Dictionary<string,int> Damage=[],Swings=[];
        public int Kills,Deaths,Slept,Left;
        public float Seconds,TankTime,HeldTime;
    }

    internal static bool Run(GameplaySession game,string part)
    {
        int wrong=0;
        bool Does(string name)=>part=="1" || part==name;
        void Check(bool ok,string name) { GD.Print($"BOTS {(ok?"ok":"ISSUE")} {name}"); if(!ok) wrong++; }
        var folder=Directory.CreateTempSubdirectory("CampCheck-botfights-");
        var all=new Tally();
        int number=0;
        SpawnedNpc Mob(int level,int hp,int min,int max,float x,float z,string name="Practice orc")=>game.SpawnForTest(new NpcDef {Id="bot_fight_"+number++,Name=name,Kind=NpcKind.Mob,
            ModelCode="ske",IsAttackable=true,MaxHp=hp,Level=level,DamageMin=min,DamageMax=max,AttackDelaySeconds=2.5f,RespawnSeconds=float.PositiveInfinity,
            OffsetX=game.Combat.PlayerX-game.Content.OriginX+x,OffsetZ=game.Combat.PlayerZ-game.Content.OriginZ+z,GroundHintY=game.Combat.PlayerY});

        Tally Fight(IReadOnlyList<SpawnedNpc> mobs,float seconds,bool keep=false)
        {
            var t=new Tally();
            var up=game.TestPlayers.ToDictionary(b=>b.State,_=>true);
            foreach(var (_,state) in game.TestPlayers)
            {
                var engine=game.EngineOf(state)!;
                engine.AbilityCast+=a=>{ foreach(var tally in new[]{t,all}) { if(!tally.Used.TryGetValue(state.Class,out var set)) tally.Used[state.Class]=set=[]; set.Add(a.Id); } };
                engine.DamageDealt+=(_,amount)=>t.Damage[state.ClassName]=t.Damage.GetValueOrDefault(state.ClassName)+amount;
                engine.PlayerStruck+=(_,_,hit)=>{ if(hit) t.Swings[state.ClassName]=t.Swings.GetValueOrDefault(state.ClassName)+1; };
                engine.AllyReached+=(a,_)=>t.OnFriends.Add(a.Id);
            }
            bool trace=OS.GetEnvironment("BOT_TRACE")!="";
            while(t.Seconds<seconds && mobs.Any(m=>m.IsAlive))
            {
                game.TickForTest(.5f,5);
                t.Seconds+=.5f;
                foreach(var m in game.Combat.Mobs.Where(m=>m.IsAlive && m.Aggroed && mobs.Any(n=>n.Id==m.DefId)))
                {
                    if(m.IsMezzed) { t.Slept++; continue; }
                    t.HeldTime+=.5f;
                    if(m.Holder?.Player.Class is ClassId.Warrior or ClassId.Paladin or ClassId.ShadowKnight) t.TankTime+=.5f;
                }
                foreach(var (_,state) in game.TestPlayers)
                {
                    if(up[state] && !state.IsAlive) t.Deaths++;
                    if(trace && t.Seconds%4==0) GD.Print($"T {t.Seconds} {state.ClassName} {state.Hp}/{state.MaxHp} m{state.Mana} cast={game.EngineOf(state)!.ActiveCast?.Name} tgt={game.EngineOf(state)!.Target?.DefId}{(game.EngineOf(state)!.Target is {} g ? $" {g.Hp} holder={g.Holder?.Player.ClassName} mez={g.IsMezzed} away={g.DistanceTo(game.EngineOf(state)!.PlayerX,game.EngineOf(state)!.PlayerY,game.EngineOf(state)!.PlayerZ):0.0}" : "")} swings={t.Swings.GetValueOrDefault(state.ClassName)}");
                    up[state]=state.IsAlive;
                }
            }
            t.Kills=mobs.Count(m=>!m.IsAlive);
            // What is left would join the next fight.
            foreach(var m in mobs.Where(m=>m.IsAlive))
                if(game.Combat.Mobs.FirstOrDefault(c=>c.DefId==m.Id) is {} rest) { t.Left+=rest.Hp; if(!keep) game.Combat.DismissMob(rest); }
            return t;
        }
        string Tell(Tally t)=>$"{t.Kills} kills, {t.Deaths} deaths, {t.Seconds:0} s, tanks held {(t.HeldTime<=0?0:t.TankTime/t.HeldTime):P0}, asleep {t.Slept/2} s, {t.OnFriends.Count} kinds of help, damage a second {string.Join(" ",t.Damage.Select(d=>$"{d.Key} {d.Value/t.Seconds:0.0}"))}";

        try
        {
            game.BindChat("botfights",folder.FullName);
            long xp=game.Character.Experience;
            if(Does("gear")) foreach(int level in new[]{15,50})
            {
                var speeds=new List<float>();
                foreach(string gear in new[]{"basic","medium","best"})
                {
                    game.ChatInput("/bot clear");
                    game.ChatInput($"/summongroup {gear} {level} warrior cleric enchanter rogue wizard");
                    var states=game.TestPlayers.Select(b=>b.State).ToArray();
                    Check(states.Length==5 && states.All(s=>s.Level==level && AbilityDatabase.ForClass(s.Class.ToString()).Where(a=>a.Level<=level && a.Kind!=AbilityKind.Instrument).All(a=>s.HasLearned(a.Id))),$"{gear} {level}: five of level {level} with all their abilities");
                    GD.Print($"BOTS info {gear} {level}: "+string.Join(" | ",states.Select(s=>$"{s.ClassName} {s.MaxHp} hp {s.ArmorClass} ac {s.AttackPower} atk {s.MaxMana} mana, "+
                        string.Join("+",new[]{EquipSlot.MainHand,EquipSlot.OffHand,EquipSlot.Back,EquipSlot.Shoulders,EquipSlot.Range}.Select(slot=>s.GetEquippedItem(slot)?.Name??"-")))));
                    int hp=level*level*3/2;
                    var mobs=Enumerable.Range(0,4).Select(i=>Mob(level-1,hp,level/2,level*2,18+i%2*3,i/2*3)).ToList();
                    var t=Fight(mobs,400);
                    GD.Print($"BOTS info {gear} {level}: {Tell(t)}");
                    speeds.Add(t.Kills/t.Seconds);
                }
                Check(speeds[2]>speeds[0],$"level {level}: best gear beats basic gear");
            }
            Check(game.Character.Experience==xp,"strangers' kills give the player nothing");

            // Every class, alone among a changing company, so that each shows what it does.
            if(Does("classes")) foreach(string company in new[]{"paladin shaman bard ranger necromancer","warrior cleric rogue wizard bard","shadowknight druid enchanter monk magician"})
                foreach(int level in new[]{12,34,50})
                {
                    game.ChatInput("/bot clear");
                    game.ChatInput($"/summongroup medium {level} {company}");
                    var t=Fight(Enumerable.Range(0,3).Select(i=>Mob(level-1,level*level*3/2,level/2,level*2,18+i*2,i*2)).ToList(),420);
                    GD.Print($"BOTS info {company} {level}: {Tell(t)}");
                    // The spells and songs of the game end near level 34, so level 50 fights are long.
                    Check(t.Kills>=(level<50?3:1) && t.Deaths<5,$"{company} {level} wins");
                    Check(t.OnFriends.Count>0,$"{company} {level} help each other");
                }

            // The player in the group: experience is shared, and the healer looks after them.
            if(Does("player")) {
            game.ChatInput("/bot clear");
            game.Character.SetLevel(20);
            game.ChatInput("/summongroup medium 20 warrior cleric enchanter monk wizard");
            game.Parties.Invite(game.TestPlayers.First().State,game.Character);
            game.Character.TakeDamage(game.Character.MaxHp*6/10);
            int hurt=game.Character.Hp,loot=game.Loot.Pending.Count;
            xp=game.Character.Experience;
            Check(Fight([Mob(20,600,5,20,18,0)],240).Kills==1,"a kill with the player");
            Check(game.Character.Experience>xp && game.Character.Experience-xp<=Experience.ForKill(game.Character,20,game.Combat.ZoneModifier,6),"shared experience");
            Check(game.Character.Hp>hurt,"the player is healed");
            Check(game.Character.ActiveEffects.Any(e=>!e.IsDebuff && !e.IsWorn),"the player is buffed");
            // A mob on the player is taken off them.
            var bully=Mob(20,2500,5,20,3,0);
            game.Combat.Mobs.First(m=>m.DefId==bully.Id).Aggroed=true;
            game.TickForTest(8,80);
            Check(game.Combat.Mobs.FirstOrDefault(m=>m.DefId==bully.Id) is not {IsAlive:true} rescued || rescued.Holder!=null,"the tank takes a mob off the player");
            game.ChatInput("/bot hold");
            Fight([bully],90);
            var calm=Mob(18,200,1,5,18,0);
            // It must not start the fight itself when someone is still on the way back past it.
            game.Combat.Mobs.First(m=>m.DefId==calm.Id).AttacksOnSight=false;
            game.TickForTest(20,200);
            Check(calm.IsAlive && game.Combat.Mobs.First(m=>m.DefId==calm.Id).Aggroed==false,"hold stops the pulling");
            game.ChatInput("/bot hunt");
            Check(Fight([calm],180).Kills==1,"hunt starts it again");
            game.ChatInput("/leave");
            }

            // A raid against a boss.
            if(Does("raid")) foreach(string gear in new[]{"basic","best"})
            {
                game.ChatInput("/summonraid "+gear+" 50");
                Check(game.TestPlayers.Select(b=>b.State.Class).Distinct().Count()==14,"a raid has every class");
                var boss=Mob(55,60000,120,420,20,0,"Practice dragon");
                boss.Def.IsRaidBoss=true;
                var clock=System.Diagnostics.Stopwatch.StartNew();
                var t=Fight([boss],600);
                GD.Print($"BOTS info raid {gear}: {Tell(t)}, boss {t.Left} hp, {clock.Elapsed.TotalMilliseconds/(t.Seconds*10):0.00} ms per tick");
                if(gear=="best") Check(t.Kills==1,"a best-in-slot raid kills the boss");
            }
            // Creatures of the real zones, as /summonmob brings them.
            if(Does("named")) foreach(var (order,name,count) in new[]{("/summongroup medium 12","gnoll shaman",3),("/summongroup medium 24","orc centurion",3),
                ("/summongroup best 50","fire giant warrior",1),("/summonraid best 50","Lord Nagafen",1),("/summonraid best 50","Cazic Thule",1)})
            {
                game.Escape.SetDebugEnabled(true);
                if(MobCatalog.Catalog.Find(name,1,out _) is not [var entry]) { Check(false,$"{name} is in the catalog"); continue; }
                game.ChatInput("/bot clear");
                game.ChatInput(order);
                var made=game.Summon(entry.Item,count);
                string who=string.Join(", ",made.Select(m=>$"level {m.Def.Level} {m.MaxHp} hp"));
                var t=Fight(made,name=="Cazic Thule" ? 300 : 500);
                GD.Print($"BOTS info {order} against {entry.Label} ({who}): {Tell(t)}, left {t.Left} hp");
                Check(made.Count==count && (t.Kills==count || name=="Cazic Thule" && t.Damage.Values.Sum()>0),$"{name} is fought");
                foreach(var m in made.Where(m=>m.IsAlive)) game.RemoveForTest(m);
                game.Character.RestoreAll();
            }
            if(Does("classes")) foreach(var cls in Enum.GetValues<ClassId>())
            {
                var known=AbilityDatabase.ForClass(cls.ToString()).Where(a=>a.Kind!=AbilityKind.Instrument && a.Id!="bard_melody").ToArray();
                var used=all.Used.GetValueOrDefault(cls)??[];
                GD.Print($"BOTS info {cls} used {used.Count} of {known.Length}, never: {string.Join(", ",known.Where(a=>!used.Contains(a.Id)).Select(a=>a.Name))}");
                // Strikes share one timer, so fighters use the best one only.
                Check(used.Count>=(cls is ClassId.Rogue or ClassId.Monk?2:cls==ClassId.Warrior?3:4),$"{cls} uses its abilities");
            }
            game.ChatInput("/bot clear");
            Check(!game.TestPlayers.Any() && game.Combat.Mobs.All(m=>m.Holder==null && m.Threat.Count==0),"nothing remembers dismissed test players");
        }
        finally { folder.Delete(true); }
        GD.Print($"BOTS finished, {wrong} issues");
        return wrong==0;
    }
}
