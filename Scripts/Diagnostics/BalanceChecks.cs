using System.Globalization;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Measures how fights between test players and ordinary creatures of the real zones go, to find classes and levels that stand out.
/// CAMP_CHECK_BALANCE_ONLY=solo or group with --self-test, then what to try: solo:medium:20,30:cleric,druid:3 is the gear, the
/// levels, the classes and the number of creatures. The gear "start" is for level 1: what a new character has, wears and can do. Everything after the first word may be left out. It prints one line for each
/// fight and a summary, and judges nothing. docs/reference/balance.md.
/// </summary>
internal static class BalanceChecks
{
    private const float LongestFight=600f,LongestWait=600f,LongestCalm=300f;
    private static readonly int[] Levels=[1,5,10,20,30,40,50,55,60,65];

    /// <summary>What is open when a character of this level plays. Beastlords have no earlier time than Luclin.</summary>
    private static int EraFor(int level,ClassId cls)
        =>Math.Max(ClassicCharacterData.Era(cls),level<=50 ? Expansions.Classic : level<=55 ? Expansions.Kunark : level<=60 ? Expansions.Luclin : Expansions.PlanesOfPower);

    /// <summary>The same ordinary creatures for everyone: neither the weakest nor the strongest quarter of their level.</summary>
    private static CatalogMob[] Foes(int level,int era,int count)
    {
        static float Strength(CatalogMob m)=>(float)m.Type!.Hp*(m.Type.DamageMax+m.Type.DamageMin)/Math.Max(.5f,m.Type.AttackDelay);
        var all=MobCatalog.Catalog.Mobs.Where(m=>m.Kind==NpcKind.Mob && m.Type is {Raid:false,Swims:false} && m.Level<=level && m.MaxLevel>=level && m.Level>=level-2 && ZoneExits.Era(m.Zone)<=era)
            .Where(m=>MobClassDatabase.Find(m.Type!.Id,m.Zone,m.Name,level) is var p && !p.Has(MobSpecial.MeleeImmune) && !p.Has(MobSpecial.MagicImmune) && !p.Has(MobSpecial.PlayerImmune) && !p.Has(MobSpecial.BaneOnly) && !p.Has(MobSpecial.NeverAttacks))
            .OrderBy(Strength).ThenBy(m=>m.Key,StringComparer.Ordinal).ToArray();
        return Enumerable.Range(0,count).Select(i=>all[(int)(all.Length*(.25f+.5f*(i+.5f)/count))]).ToArray();
    }

    /// <summary>Weapon damage a second against a creature of the same level that never dies, from behind, and what that creature's blows do from the front.</summary>
    private static void Blows(int[] levels)
    {
        foreach(int level in levels) foreach(var cls in Enum.GetValues<ClassId>())
        {
            Expansions.Set(EraFor(level,cls));
            foreach(var tier in new[]{GearTier.Starter,GearTier.Medium,GearTier.BestInSlot})
            {
                var state=new CharacterState(PetChecks.Draft(cls));
                state.SetLevel(level);
                SkillDatabase.SetAllSkillsToCap(state);
                SummonGear.Dress(state,tier);
                state.RestoreAll();
                var kind=Foes(level,EraFor(level,ClassId.Warrior),1)[0];
                var def=kind.Make(new Random(1),level);
                CombatMob Foe(bool strikes)=>new() {Id=1,DefId="post",Name="Post",Level=level,Hp=1000000,MaxHp=1000000,Ac=CombatEngine.MobMitigation(level),DamageMin=def.DamageMin,DamageMax=def.DamageMax,
                    AttackDelaySeconds=strikes ? def.AttackDelaySeconds : 100000f,Z=1.5f,Yaw=strikes ? MathF.PI : 0f};
                (float,float) Bout(bool strikes)
                {
                    var engine=new CombatEngine(state,4711);
                    var foe=Foe(strikes);
                    engine.AddMob(foe);
                    engine.SetPlayerFacing(0f);
                    engine.SetTarget(foe);
                    long dealt=0,taken=0; int blows=0,hits=0;
                    engine.DamageDealt+=(_,n)=>dealt+=n;
                    engine.PlayerStruck+=(_,_,hit)=>{ blows++; if(hit) hits++; };
                    engine.DamageReceived+=(_,n)=>taken+=n;
                    var strikesOf=AbilityDatabase.ForClass(cls.ToString()).Where(a=>a.Kind==AbilityKind.Ability && a.Level<=level && a.TargetType==AbilityTarget.SingleEnemy && a.HasFlag(CombatEngine.StrikeFlag)).ToArray();
                    foreach(var a in strikesOf) state.LearnAbility(a.Id);
                    engine.StartAutoAttack();
                    if(strikes) { foe.Aggroed=true; engine.StopAutoAttack(); }
                    for(int i=0;i<6000;i++)
                    {
                        engine.Tick(.1f);
                        state.RestoreAll();
                        foe.Hp=foe.MaxHp;
                        if(strikes) continue;
                        foreach(var a in strikesOf.OrderByDescending(a=>CombatEngine.StrikeWorth(a,foe))) if(engine.IsAbilityReady(a.Id,out _)) engine.TryUseAbility(a.Id,foe);
                    }
                    return strikes ? (taken/600f,0f) : (dealt/600f,hits/(float)Math.Max(1,blows));
                }
                var (dps,aim)=Bout(false);
                var (pain,_)=Bout(true);
                ItemDef? main=state.GetEquippedItem(EquipSlot.MainHand),off=state.GetEquippedItem(EquipSlot.OffHand);
                GD.Print(string.Create(CultureInfo.InvariantCulture,$"BALANCE blows,{cls},{tier},{level},{dps:0.0},{aim:0.00},{pain:0.0},{state.MaxHp},{state.ArmorClass},{state.HastePct:0},{main?.Name} {main?.WeaponDamage}/{main?.WeaponDelay} + {off?.Name} {off?.WeaponDamage}/{off?.WeaponDelay},{def.DamageMin}-{def.DamageMax}/{def.AttackDelaySeconds}"));
            }
        }
        Expansions.Set(Expansions.Classic);
    }

    internal static bool Run(GameplaySession game,string order)
    {
        var words=order.Split(':');
        if(words[0]=="blows") { Blows(words.Length>1 && words[1]!="" ? words[1].Split(',').Select(int.Parse).ToArray() : Levels); GD.Print("BALANCE finished"); return true; }
        string Word(int i,string usual)=>words.Length>i && words[i]!="" ? words[i] : usual;
        bool group=words[0]=="group";
        string gear=Word(1,"medium");
        GameplaySession.NewcomersForTest=gear=="start";
        if(gear=="start") gear="basic";
        int[] levels=Word(2,"")=="" ? Levels : Word(2,"").Split(',').Select(int.Parse).ToArray();
        var classes=Word(3,"")=="" ? Enum.GetValues<ClassId>() : Word(3,"").Split(',').Select(c=>Enum.Parse<ClassId>(c,true)).ToArray();
        int count=int.Parse(Word(4,"4"));
        var folder=Directory.CreateTempSubdirectory("CampCheck-balance-");
        int number=0;
        Vector3 at=new(game.Combat.PlayerX,game.Combat.PlayerY,game.Combat.PlayerZ);

        // Only the two sides of the fight are in the zone.
        void Clear()
        {
            foreach(var npc in game.Content.Npcs.Where(n=>!n.IsPlayer).ToArray()) game.RemoveForTest(npc);
        }
        SpawnedNpc Bring(CatalogMob mob,int level,float x,float z)
        {
            var def=mob.Make(new Random(1),level);
            def.Id="balance_"+number++;
            def.OffsetX=at.X-game.Content.OriginX+x;
            def.OffsetZ=at.Z-game.Content.OriginZ+z;
            def.GroundHintY=at.Y;
            var npc=game.SpawnForTest(def);
            // It waits for the test players and has no eye for the player.
            var foe=game.Combat.Mobs.First(m=>m.DefId==npc.Id);
            foe.AttacksOnSight=foe.Wary=false;
            return npc;
        }

        // One fight. Creature by creature, and everyone healthy and rested at its start.
        (bool Won,bool Away,int Deaths,float Seconds,float Least,float Mana,float Dealt,float Taken) Fight(CatalogMob mob,int level,int many)
        {
            var team=game.TestPlayers.ToArray();
            Clear();
            foreach(var (actor,state) in team) { state.RestoreAll(); game.Place(actor,at+Vector3.Right*2); }
            var foes=Enumerable.Range(0,many).Select(i=>Bring(mob,level,20,i*2.5f)).ToArray();
            float waited=0f,seconds=0f,least=1f;
            int health=team.Sum(t=>t.State.MaxHp),taken=0,deaths=0;
            var up=team.ToDictionary(t=>t.State,_=>true);
            void Hurt(CombatMob _,int amount)=>taken+=amount;
            foreach(var (_,state) in team) game.EngineOf(state)!.DamageReceived+=Hurt;
            bool trace=OS.GetEnvironment("BOT_TRACE")!="";
            // A creature that got away badly hurt counts for itself. A player would have run it down.
            float low=1f,calm=0f;
            while(seconds<LongestFight && waited<LongestWait && calm<LongestCalm && foes.Any(f=>f.IsAlive))
            {
                game.TickForTest(.5f,5);
                if(foes.Any(f=>game.Combat.Mobs.Any(m=>m.DefId==f.Id && m.Aggroed))) { seconds+=.5f; calm=0f; } else { waited+=.5f; if(seconds>0f) calm+=.5f; }
                low=Math.Min(low,foes.Max(f=>f.IsAlive ? (game.Combat.Mobs.FirstOrDefault(m=>m.DefId==f.Id)?.Hp??f.MaxHp)/(float)f.MaxHp : 0f));
                if(trace && (seconds+waited)%5==0)
                    foreach(var (actor,state) in team)
                    {
                        var e=game.EngineOf(state)!;
                        var m=game.Combat.Mobs.FirstOrDefault(m=>m.DefId==foes[0].Id);
                        GD.Print($"T {waited}+{seconds} {state.ClassName} {state.Hp}/{state.MaxHp} m{state.Mana} at {actor.WorldX-at.X:0},{actor.WorldY-at.Y:0},{actor.WorldZ-at.Z:0} cast={e.ActiveCast?.Name} auto={e.IsAutoAttacking} | {m?.Name} {m?.Hp}/{m?.MaxHp} at {m?.X-at.X:0},{m?.Y-at.Y:0},{m?.Z-at.Z:0} on {(m?.Aggroed==true ? m.Holder?.Player.ClassName??"player" : "nobody")} casting {m?.CastingName} flees {m?.Fleeing} [{string.Join(", ",m?.Effects.Select(x=>x.Name)??[])}] [{string.Join(", ",state.ActiveEffects.Select(x=>x.Name))}]");
                    }
                foreach(var (_,state) in team)
                {
                    if(up[state] && !state.IsAlive) deaths++;
                    up[state]=state.IsAlive;
                    least=Math.Min(least,Math.Max(0,state.Hp)/(float)state.MaxHp);
                }
                if(team.All(t=>!t.State.IsAlive)) break;
            }
            foreach(var (_,state) in team) game.EngineOf(state)!.DamageReceived-=Hurt;
            bool won=foes.All(f=>!f.IsAlive);
            int pool=team.Sum(t=>t.State.MaxMana);
            float mana=pool==0 ? 0f : 1f-team.Sum(t=>t.State.Mana)/(float)pool;
            int left=foes.Where(f=>f.IsAlive).Sum(f=>game.Combat.Mobs.FirstOrDefault(m=>m.DefId==f.Id)?.Hp??f.MaxHp);
            float dealt=(foes.Sum(f=>f.MaxHp)-left)/Math.Max(1f,seconds);
            foreach(var f in foes) game.RemoveForTest(f);
            // The fallen get up again, and pets that remain come back to their owners.
            for(int i=0;i<60 && game.TestPlayers.Any(t=>!t.State.IsAlive);i++) game.TickForTest(.5f,5);
            return (won,!won && deaths==0 && low<.3f,deaths,seconds,least,mana,dealt,taken/Math.Max(1f,seconds));
        }

        void Try(string who,string summon,int level,int era,(string Name,int Level,int Many)[] kinds)
        {
            Expansions.Set(era);
            Clear();
            game.ChatInput("/bot clear");
            game.ChatInput(summon);
            GD.Print("BALANCE team "+string.Join(" | ",game.TestPlayers.Select(t=>$"{t.State.ClassName} {t.State.Level} {t.State.MaxHp} hp {t.State.ArmorClass} ac {t.State.MaxMana} mana, skill {t.State.GetSkill(SkillDatabase.CombatSkillForWeapon(t.State.GetEquippedItem(EquipSlot.MainHand)!))}, {string.Join("+",t.State.EquippedItems().Select(i=>i.Name).TakeLast(2))}, {string.Join(" ",t.State.KnownAbilityIds)}")));
            foreach(var (name,foeLevel,many) in kinds)
            {
                int won=0,away=0,deaths=0,tried=0;
                float seconds=0f,least=0f,mana=0f;
                foreach(var mob in Foes(foeLevel,EraFor(level,ClassId.Warrior),count))
                {
                    var r=Fight(mob,foeLevel,many);
                    // Some are invisible, and a team without the spell for it never sees them.
                    if(r.Seconds==0f) { GD.Print($"BALANCE unseen,{who},{gear},{level},{name},{mob.Name} ({mob.Zone})"); continue; }
                    tried++;
                    if(r.Won) { won++; seconds+=r.Seconds; least+=r.Least; mana+=r.Mana; }
                    if(r.Away) away++;
                    deaths+=r.Deaths;
                    GD.Print(string.Create(CultureInfo.InvariantCulture,$"BALANCE fight,{who},{gear},{level},{name},{mob.Name} ({mob.Zone}),{foeLevel},{mob.Type!.Hp},{many},{(r.Won ? "won" : r.Away ? "escaped" : r.Deaths>0 ? "lost" : "undecided")},{r.Deaths},{r.Seconds:0},{r.Least:0.00},{r.Mana:0.00},{r.Dealt:0.0},{r.Taken:0.0}"));
                }
                GD.Print(string.Create(CultureInfo.InvariantCulture,$"BALANCE sum,{who},{gear},{level},{name},{won},{away},{tried},{deaths},{(won==0 ? 0 : seconds/won):0},{(won==0 ? 0 : least/won):0.00},{(won==0 ? 0 : mana/won):0.00}"));
            }
        }

        try
        {
            game.BindChat("balance",folder.FullName);
            game.Character.DebugUnkillable=true;
            foreach(int level in levels)
            {
                // The lowest level that is still worth full experience.
                int blue=Enumerable.Range(1,level).First(l=>Experience.Con(level,l) is ConColor.LightBlue or ConColor.Blue or ConColor.White);
                if(!group)
                    foreach(var cls in classes)
                        Try(cls.ToString(),$"/bot 1 {gear} {level} {cls}",level,EraFor(level,cls),blue==level ? [("even",level,1)] : [("even",level,1),("blue",blue,1)]);
                else
                {
                    string kin=string.Join(' ',classes.Length==15 ? [ClassId.Warrior,ClassId.Cleric,ClassId.Enchanter,ClassId.Rogue,ClassId.Wizard] : classes);
                    Try(kin.Replace(' ','+'),$"/summongroup {gear} {level} {kin}",level,classes.Length==15 ? EraFor(level,ClassId.Warrior) : classes.Max(c=>EraFor(level,c)),
                        [("two levels above",Math.Min(level+2,68),1),("two even",level,2),("three even",level,3)]);
                }
            }
        }
        finally
        {
            GameplaySession.NewcomersForTest=false;
            game.ChatInput("/bot clear");
            folder.Delete(true);
            Expansions.Set(Expansions.Classic);
        }
        GD.Print("BALANCE finished");
        return true;
    }
}
