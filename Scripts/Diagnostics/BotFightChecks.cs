using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Lets summoned groups and raids fight practice mobs at every gear level. Run with CAMP_CHECK_BOTS_ONLY=1,
/// or with gear, later, laterraid, speed, classes, player, raid or named for one part. later:<name> has a full raid fight one creature.</summary>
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

    /// <summary>The mobs stand east of the player, so the way there has to be level and free, with no guard near who would join in.</summary>
    internal static void StandInTheOpen(WorldSession world)
    {
        var space=world.WorldRoot.GetWorld3D().DirectSpaceState;
        var others=world.Gameplay!.Content.Npcs.Where(n=>n.IsAlive).Select(n=>new Vector3(n.WorldX,n.WorldY,n.WorldZ)).ToArray();
        bool Free(Vector3 from,float quiet)
        {
            if(others.Any(o=>o.DistanceTo(from+Vector3.Right*10)<quiet)) return false;
            foreach(float side in new[]{0f,3f,6f})
            {
                var last=from+new Vector3(0,0,side);
                for(int x=0;x<=28;x+=2)
                {
                    var at=from+new Vector3(x,0,side);
                    at.Y=world.ClosestFloor(at.X,at.Z,last.Y,1.2f,float.NaN);
                    // What the feet stand on has to be the ground, not something above it.
                    if(!float.IsFinite(at.Y) || Math.Abs(at.Y-from.Y)>3f || Math.Abs(world.ClosestFloor(at.X,at.Z,from.Y,50f,float.NaN)-at.Y)>.1f) return false;
                    using var ray=PhysicsRayQueryParameters3D.Create(last+Vector3.Up,at+Vector3.Up,1);
                    if(x>0 && space.IntersectRay(ray).Count>0) return false;
                    last=at;
                }
            }
            return true;
        }
        var start=world.Player!.GlobalPosition;
        foreach(float quiet in new[]{70f,45f,30f})
        for(int ring=0;ring<40;ring++)
            for(int i=0;i<Math.Max(1,ring*6);i++)
            {
                var at=start+Vector3.Right.Rotated(Vector3.Up,i*Mathf.Tau/Math.Max(1,ring*6))*ring*8;
                at.Y=world.ClosestFloor(at.X,at.Z,start.Y,50f,float.NaN);
                if(!float.IsFinite(at.Y) || !Free(at,quiet)) continue;
                world.Player.TeleportTo(at+Vector3.Up*.05f);
                GD.Print($"BOTS info stands at {at}, nobody within {quiet} m");
                return;
            }
        GD.Print("BOTS info no level ground near the start");
    }

    internal static bool Run(GameplaySession game,string part)
    {
        GameplaySession.BotsLeadForTest=true;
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

            if(Does("later")) Gear(Check);
            // Bosses of each expansion against raids of its time, and one by name.
            if(Does("laterraid")) foreach(var (open,order,name) in new[]{(1,"/summonraid best 60","Trakanon"),(2,"/summonraid best 60","Lord Yelinak"),(3,"/summonraid best 60","Lord Inquisitor Seru"),(4,"/summonraid best 65","Rallos Zek")})
                Boss(open,order,name);
            if(part.StartsWith("later:")) { var p=part.Split(':'); Boss(p.Length>3 ? int.Parse(p[3]) : 4,p.Length>2 ? p[2] : "/summonraid best 65",p[1]); }
            void Boss(int open,string order,string name)
            {
                Expansions.Set(open);
                game.Escape.SetDebugEnabled(true);
                game.ChatInput("/bot clear");
                if(MobCatalog.Catalog.Find(name,1,out _) is not [var entry]) { Check(false,$"{name} is in the catalog"); return; }
                game.ChatInput(order);
                var made=game.Summon(entry.Item,1);
                var clock=System.Diagnostics.Stopwatch.StartNew();
                var t=Fight(made,600);
                GD.Print($"BOTS info {Expansions.Names[open]}, {order} against {entry.Label} (level {made[0].Def.Level} {made[0].MaxHp} hp): {Tell(t)}, left {t.Left} hp, {clock.Elapsed.TotalMilliseconds/(t.Seconds*10):0.00} ms per tick");
                Check(t.Damage.Values.Sum()>0,$"{name} is fought");
                GD.Print("BOTS info hands: "+string.Join(" | ",game.TestPlayers.Where(b=>SummonGear.Fights(b.State.Class)).DistinctBy(b=>b.State.Class).Select(b=>$"{b.State.ClassName} {b.State.GetEquippedItem(EquipSlot.MainHand)?.Name} + {b.State.GetEquippedItem(EquipSlot.OffHand)?.Name}")));
                foreach(var m in made.Where(m=>m.IsAlive)) game.RemoveForTest(m);
                game.ChatInput("/bot clear");
                game.Character.RestoreAll();
                Expansions.Set(Expansions.Classic);
            }

            // What a full raid costs in each frame of a fight, 60 times a second.
            if(Does("speed"))
            {
                Expansions.Set(Expansions.PlanesOfPower);
                foreach(string size in new[]{"small ",""})
                {
                    var arrival=System.Diagnostics.Stopwatch.StartNew();
                    game.ChatInput($"/summonraid {size}best 65");
                    GD.Print($"BOTS info {game.TestPlayers.Count()} test players came in {arrival.ElapsedMilliseconds} ms");
                    var boss=Mob(65,int.MaxValue/2,200,600,20,0,"Practice dragon");
                    boss.Def.IsRaidBoss=true;
                    game.TickForTest(70,700);
                    var times=new List<double>();
                    for(int i=0;i<900;i++) { var clock=System.Diagnostics.Stopwatch.StartNew(); game.TickForTest(1/60f,1); times.Add(clock.Elapsed.TotalMilliseconds); }
                    times.Sort();
                    GD.Print($"BOTS info {game.TestPlayers.Count()} test players in a fight: {times.Average():0.00} ms a frame, {times[(int)(times.Count*.99)]:0.00} ms in the worst hundredth, focus {game.Combat.Mobs.Any(m=>m.DefId==boss.Id && m.Aggroed)}");
                    game.RemoveForTest(boss);
                }
                game.ChatInput("/bot clear");
                Expansions.Set(Expansions.Classic);
            }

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
            if(Does("classes")) foreach(var cls in Enum.GetValues<ClassId>().Where(c=>Expansions.Has(ClassicCharacterData.Era(c))))
            {
                var known=AbilityDatabase.ForClass(cls.ToString()).Where(a=>a.Kind!=AbilityKind.Instrument && a.Id!="bard_melody").ToArray();
                var used=all.Used.GetValueOrDefault(cls)??[];
                GD.Print($"BOTS info {cls} used {used.Count} of {known.Length}, never: {string.Join(", ",known.Where(a=>!used.Contains(a.Id)).Select(a=>a.Name))}");
                // Strikes share one timer, so fighters use the best one only.
                Check(used.Count>=(cls==ClassId.Rogue?1:cls is ClassId.Warrior or ClassId.Monk?2:4),$"{cls} uses its abilities");
            }
            game.ChatInput("/bot clear");
            Check(!game.TestPlayers.Any() && game.Combat.Mobs.All(m=>m.Holder==null && m.Threat.Count==0),"nothing remembers dismissed test players");
        }
        finally { folder.Delete(true); Expansions.Set(Expansions.Classic); }
        GD.Print($"BOTS finished, {wrong} issues");
        return wrong==0;
    }

    /// <summary>What each class wears with each expansion open: nothing from a later one, nothing it cannot wear, and more than before.</summary>
    private static void Gear(Action<bool,string> check)
    {
        CharacterState Dressed(ClassId cls,int level,GearTier tier)
        {
            var state=new CharacterState(PetChecks.Draft(cls));
            state.SetLevel(level);
            SkillDatabase.SetAllSkillsToCap(state);
            SummonGear.Dress(state,tier);
            return state;
        }
        try
        {
            foreach(var tier in new[]{GearTier.Medium,GearTier.BestInSlot}) foreach(var cls in Enum.GetValues<ClassId>())
            {
                int before=0;
                for(int open=Math.Max(0,ClassicCharacterData.Era(cls));open<=Expansions.PlanesOfPower;open++)
                {
                    Expansions.Set(open);
                    int level=ClassicLeveling.MaxLevel;
                    var s=Dressed(cls,level,tier);
                    var worn=s.EquippedItems().ToArray();
                    int empty=Enum.GetValues<EquipSlot>().Count(slot=>slot!=EquipSlot.Ammo && s.GetEquippedItem(slot)==null);
                    int worth=s.MaxHp+s.MaxMana+s.ArmorClass;
                    // The hand-written sets hold two of some Lore items' mirrors and made-up pieces without a source.
                    var late=worn.Where(i=>SummonGear.SourceOf(i) is {} from && from.Era>open).ToArray();
                    var high=worn.Where(i=>tier==GearTier.Medium && level>50 && SummonGear.SourceOf(i) is {} from && from.Level>level-5).ToArray();
                    if(late.Length>0 || high.Length>0 || empty>(level>50 ? 0 : 2) || s.GetEquippedItem(EquipSlot.MainHand)==null || worth<before) check(false,$"{tier} {cls} at {level}, expansion {open}: later {string.Join(", ",late.Select(i=>i.Name))}, too high {string.Join(", ",high.Select(i=>i.Name))}, {empty} slots empty, worth {worth} after {before}");
                    GD.Print($"BOTS info {tier} {cls} {level} {Expansions.Names[open]}: {s.MaxHp} hp {s.ArmorClass} ac {s.AttackPower} atk {s.MaxMana} mana {s.HastePct:0}% haste, {empty} empty, "+
                        string.Join(" / ",new[]{EquipSlot.MainHand,EquipSlot.OffHand,EquipSlot.Chest,EquipSlot.Finger1}.Select(slot=>s.GetEquippedItem(slot)?.Name??"-")));
                    before=worth;
                    if(open>0 && !Dressed(cls,50,tier).EquippedItems().All(i=>SummonGear.SourceOf(i) is not {} from || from.Era==0)) check(false,$"{tier} {cls} at 50 wears later gear");
                }
            }
            check(true,"every class was dressed for every expansion");
        }
        finally { Expansions.Set(Expansions.Classic); }
    }
}
