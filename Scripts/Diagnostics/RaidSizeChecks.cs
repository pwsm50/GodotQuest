using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Raids of exactly 24 or 12 test players against every raid boss, in the gear that fits the way to it. With CAMP_CHECK_BOTS_ONLY:
/// sizes:list prints every raid boss.
/// sizes:run:[part/parts]:[times]:[which] fights them as they are now, or as in EverQuest when RAID_SIZE_EQ is set.
/// sizes:fit:[part/parts]:[which] changes the health until a raid that is still learning wins 3 of 10, and one that knows the fight 9 of 10.
/// sizes:refit does it again in small steps from the numbers of now, for the bosses that came out too easy or too hard.
/// sizes:tune:[part/parts]:[which] looks for health and damage that make the raid work for its victory, and prints them.
/// RAID_SIZE_SILK=all or a list of item numbers gives everyone who can the loot of Terrorantula.
/// Which: creature types or zones with commas. RAID_SIZE_PLAYERS=12 or 24 has another size of raid fight. docs/reference/raid-tuning.md.
/// </summary>
internal static class RaidSizeChecks
{
    private const float MostSeconds=900,Prepare=150;
    internal sealed record Outcome(bool Won,bool Wiped,bool Gone,bool Reset,float Seconds,int Deaths,float Left,long Dealt,long Taken,long Healed,int Tank);

    /// <summary>Level cap when the expansion was the newest.</summary>
    internal static int LevelOf(int era)=>era<=Expansions.Classic ? 50 : era<Expansions.PlanesOfPower ? 60 : 65;

    internal static bool Run(GameplaySession game,string order)
    {
        var words=order.Split(':');
        string what=words.ElementAtOrDefault(1)??"run";
        if(what=="list") { List(); return true; }
        var share=(words.ElementAtOrDefault(2)??"") is {Length:>0} s ? s.Split('/').Select(int.Parse).ToArray() : [1,1];
        int times=what is "tune" or "fit" or "refit" ? 1 : int.TryParse(words.ElementAtOrDefault(3),out int n) ? n : 1;
        var which=(words.ElementAtOrDefault(what is "tune" or "fit" or "refit" ? 3 : 4)??"").Split(',',StringSplitOptions.RemoveEmptyEntries);
        var folder=Directory.CreateTempSubdirectory("CampCheck-raidsizes-");
        if(float.TryParse(OS.GetEnvironment("RAID_SIZE_SLOW"),System.Globalization.CultureInfo.InvariantCulture,out float slow)) GameplaySession.SlownessForTest=slow;
        if(float.TryParse(OS.GetEnvironment("RAID_SIZE_MISTAKES"),System.Globalization.CultureInfo.InvariantCulture,out float mistakes)) GameplaySession.MistakesForTest=mistakes;
        if(Enum.TryParse(OS.GetEnvironment("RAID_SIZE_LORE"),true,out GameplaySession.Lore lore)) GameplaySession.LoreForTest=lore;
        bool fine=true;
        try
        {
            game.BindChat("raidsizes",folder.FullName);
            game.Escape.SetDebugEnabled(true);
            game.Character.DebugUnkillable=true;
            GameplaySession.FallenStayForTest=GameplaySession.NoLeashForTest=true;
            // Whoever lives here would only disturb.
            Empty(game);
            var bosses=RaidTuning.All.Where(b=>which.Length==0 || which.Contains(b.Key.ToString()) || which.Contains(b.Value.Zone)).OrderBy(b=>Array.IndexOf(which,b.Key.ToString())).ThenBy(b=>b.Key).Where((_,i)=>i%share[1]==share[0]-1).ToList();
            if(what=="giants") Giants(game,times);
            if(what is "giants") bosses.Clear();
            if(what=="fair") RaidFairChecks.Same(game,50);
            foreach(var (type,boss) in bosses)
            {
                try
                {
                    if(what=="tune") Tune(game,type,boss);
                    else if(what=="fit") Fit(game,type,boss);
                    else if(what=="refit") Refit(game,type,boss,Math.Log(boss.Now.Hp),boss.Blows);
                    else if(what=="fair") for(int i=0;i<times;i++) RaidFairChecks.Run(game,type,boss);
                    else for(int i=0;i<times;i++) Tell("RUN",type,boss,PlayersFor(boss),Fight(game,type,boss,PlayersFor(boss),OS.GetEnvironment("RAID_SIZE_EQ")!="" ? boss.Eq : Harder(boss.Now),OS.GetEnvironment("RAID_SIZE_EQ")!="" ? 1 : boss.Spells*Harder().Blows));
                }
                catch(Exception e) { fine=false; GD.Print($"SIZES failed {type} {boss.Name}: {e}"); }
            }
        }
        finally { GameplaySession.FallenStayForTest=GameplaySession.NoLeashForTest=false; GameplaySession.SlownessForTest=1; GameplaySession.ExpectedForTest=0; GameplaySession.MistakesForTest=0; SummonGear.ResistsForTest=[]; GameplaySession.LoreForTest=GameplaySession.Lore.Usual; SummonGear.SpoilsForTest=null; Expansions.Set(Expansions.Classic); folder.Delete(true); }
        GD.Print("SIZES finished");
        return fine;
    }

    /// <summary>RAID_SIZE_HARDER=1.2,1.1: a fifth more health and a tenth harder blows and spells than now.</summary>
    private static (float Hp,float Blows) Harder()=>OS.GetEnvironment("RAID_SIZE_HARDER").Split(',') is [var hp,var blows] ? (hp.ToFloat(),blows.ToFloat()) : (1,1);
    private static RaidTuning.Strength Harder(RaidTuning.Strength now)
    {
        var (hp,blows)=Harder();
        return new((int)(now.Hp*hp),(int)(now.Min*blows),(int)(now.Max*blows));
    }

    private static int PlayersFor(RaidTuning.Boss boss)=>int.TryParse(OS.GetEnvironment("RAID_SIZE_PLAYERS"),out int n) ? n : boss.Players;

    /// <summary>The death of a boss can bring the next one, who would come into the fight after.</summary>
    private static void Empty(GameplaySession game)
    {
        foreach(var npc in game.Content.Npcs.Where(m=>m.IsAlive && m.Def.Kind==NpcKind.Mob).ToList()) game.RemoveForTest(npc);
    }

    private static void List()
    {
        var gates=RaidGates.All.SelectMany(g=>g.Bosses).ToHashSet();
        foreach(var mob in MobCatalog.Catalog.Mobs.Where(m=>m.Type is {} t && (t.Raid || RaidMobs.Find(t.Id)!=null || gates.Contains(t.Id))).OrderBy(m=>m.Type!.Id))
        {
            var def=Bestiary.DefOf(mob,mob.Level);
            var profile=MobClassDatabase.Find(def.NpcTypeId,mob.Zone,mob.Name,mob.Level,def.GuildClass);
            GD.Print("SIZES boss "+System.Text.Json.JsonSerializer.Serialize(new {id=mob.Type!.Id,zone=mob.Zone,name=mob.Name,level=def.Level,hp=def.MaxHp,min=def.DamageMin,max=def.DamageMax,delay=def.AttackDelaySeconds,
                era=ZoneExits.Era(mob.Zone),gate=gates.Contains(mob.Type.Id),raid=mob.Type.Raid,specials=profile.Specials.Keys.Select(k=>k.ToString()).ToArray(),spells=profile.Spells.Entries.Select(e=>e.Spell.Name).Distinct().ToArray()}));
        }
    }

    private static readonly Dictionary<string,IReadOnlySet<string>> Known=[];
    /// <summary>What the bosses drop who had to die on the way to this one.</summary>
    private static IReadOnlySet<string> Spoils(RaidTuning.Boss boss)
    {
        string key=boss.Name+string.Join(',',boss.After);
        if(Known.TryGetValue(key,out var known)) return known;
        var types=boss.After.SelectMany(a=>int.TryParse(a,out int one) ? [one] : RaidTuning.All.Where(b=>b.Value.Zone==a).Select(b=>b.Key)).Where(t=>RaidTuning.Find(t)!=boss).ToHashSet();
        return Known[key]=MobCatalog.Catalog.Mobs.Where(m=>m.Type!=null && types.Contains(m.Type.Id)).SelectMany(m=>LootTables.Possible(m.Zone,Bestiary.DefOf(m,m.Level)))
            .Select(DroppedItems.FindId).OfType<string>().ToHashSet();
    }

    internal static Outcome Fight(GameplaySession game,int type,RaidTuning.Boss boss,int players,RaidTuning.Strength strength,float spells,Func<int,RaidTuning.Growth>? grow=null)
    {
        int era=boss.Era>0 ? boss.Era : ZoneExits.Era(boss.Zone);
        game.ChatInput("/bot clear");
        Expansions.Set(era);
        SummonGear.SpoilsForTest=Spoils(boss);
        GameplaySession.ExpectedForTest=type;
        SummonGear.ResistsForTest=GameplaySession.SlownessForTest>1f ? [] : [..GameplaySession.DangersOf(MobClassDatabase.Find(type,boss.Zone,boss.Name,60),RaidMobs.Find(type)).Take(2).Select(CombatEngine.ResistCode)];
        game.ChatInput("/bot hold");
        game.SummonWholeRaidForTest(players<=12,$"{(OS.GetEnvironment("RAID_SIZE_GEAR") is {Length:>0} gear ? gear : boss.Best ? "best" : "medium")} {LevelOf(era)}",players<=12 ? ClassId.Ranger : ClassId.Monk);
        if(game.TestPlayers.Count()!=players) throw new InvalidOperationException($"{game.TestPlayers.Count()} came instead of {players}");
        var clock=System.Diagnostics.Stopwatch.StartNew();
        // They take the time to drink their mana back.
        for(float t=0;t<Prepare;t+=5) { Empty(game); game.TickForTest(5,10); foreach(var (_,state) in game.TestPlayers) state.RestoreMana(state.MaxMana); }
        Empty(game);
        if(OS.GetEnvironment("RAID_SIZE_SILK") is {Length:>0} pieces) foreach(var (_,state) in game.TestPlayers) RaidGearChecks.Outfit(state,pieces);
        foreach(var (_,state) in game.TestPlayers) state.RestoreAll();
        List<(SpawnedNpc Npc,CombatMob Mob)> all=[];
        foreach(int each in boss.Together.Length>0 ? boss.Together : [type])
        {
            if(MobCatalog.Catalog.ByType(boss.Zone,each) is not {} mob) throw new InvalidOperationException("not in the catalog");
            if(game.Summon(mob,1) is not [var made]) throw new InvalidOperationException("no room");
            all.Add((made,game.Combat.Mobs.First(m=>m.DefId==made.Id)));
        }
        foreach(var (npc,foe) in all)
        {
        // Growth with the level is part of the creature, so only the ratio to today's strength counts.
        var (now,power)=(strength,spells);
        if(grow?.Invoke(npc.Def.NpcTypeId) is {} grown) (now,power)=(new((int)(foe.MaxHp*grown.Health),(int)(foe.DamageMin*grown.Blows),(int)(foe.DamageMax*grown.Blows)),grown.Blows);
        (npc.Def.MaxHp,foe.MaxHp,foe.Hp,npc.CurrentHp)=(now.Hp,now.Hp,now.Hp,now.Hp);
        (foe.DamageMin,foe.DamageMax,foe.SpellPower)=(now.Min,now.Max,power);
        npc.Def.IsRaidBoss=true;
        npc.Def.IsAttackable=foe.IsAttackable=true;
        npc.Def.Kind=NpcKind.Mob;
        // Some cannot be touched until a script says so.
        foe.Shield=false;
        foe.AttacksOnSight=false;
        foe.Wary=false;
        }
        long prepared=clock.ElapsedMilliseconds;
        if(OS.GetEnvironment("BOT_TRACE")!="") GD.Print("T "+game.DangersForTest);
        if(OS.GetEnvironment("BOT_TRACE")!="") { var war=game.TestPlayers.First().State; GD.Print("T MRof "+string.Join("; ",war.ActiveEffects.Select(e=>e.Name+" "+e.ResistModifiers.GetValueOrDefault("SV_MAGIC")))+" gear "+war.GetResist("SV_MAGIC")+" "+war.RaceName); }
        if(OS.GetEnvironment("BOT_TRACE")!="") foreach(string code in new[] { "SV_MAGIC","SV_FIRE","SV_COLD","SV_POISON","SV_DISEASE" }) GD.Print($"T {code} "+string.Join(" ",game.TestPlayers.Select(b=>b.State.ClassName[..3]+b.State.GetResist(code))));
        // Strangers leave alone what the player has targeted.
        game.SelectTarget(null);
        bool Lives((SpawnedNpc Npc,CombatMob Mob) m)=>m.Npc.IsAlive && m.Mob.IsAlive;
        long dealt=0,taken=0;
        var up=game.TestPlayers.ToDictionary(b=>b.State,_=>true);
        foreach(var (_,state) in game.TestPlayers)
        {
            var engine=game.EngineOf(state)!;
            engine.DamageDealt+=(_,amount)=>dealt+=amount;
            engine.DamageReceived+=(_,amount)=>taken+=amount<20000 ? amount : 0;
        }
        RaidFairChecks.Watch?.Invoke(all[0].Mob);
        int tank=game.TestPlayers.Max(b=>b.State.MaxHp),deaths=0;
        game.ChatInput("/bot hunt");
        float waited=0,seconds=0,calm=0;
        bool wiped=false,reset=false;
        while(waited<60 && !all.Any(m=>m.Mob.Aggroed)) { game.TickForTest(.5f,5); waited+=.5f; }
        if(all.FirstOrDefault(m=>m.Mob.Aggroed).Mob is not {} first) throw new InvalidOperationException("the raid does not begin the fight");
        // A crowd answers together.
        foreach(var (_,other) in all) if(!other.Aggroed) first.Holder?.Anger(other);
        while(all.Any(Lives) && seconds<MostSeconds && !wiped)
        {
            var (npc,foe)=all.First(Lives);
            game.TickForTest(.5f,5);
            seconds+=.5f;
            RaidFairChecks.Look?.Invoke(.5f);
            foreach(var (_,state) in game.TestPlayers) { if(up[state] && !state.IsAlive) deaths++; up[state]=state.IsAlive; }
            // Somebody who plays dead or stands far away may be left over.
            calm=all.Any(m=>Lives(m) && m.Mob.Aggroed) ? 0 : calm+.5f;
            int down=up.Values.Count(u=>!u);
            wiped=down==up.Count || calm>=2 && down*2>=up.Count;
            if(!wiped && calm>=20) { reset=true; break; }
            if(OS.GetEnvironment("BOT_TRACE")!="" && seconds%(OS.GetEnvironment("BOT_TRACE")=="2" ? .5f : 5f)==0)
                GD.Print($"T {seconds} {all.Count(Lives)} left <{game.BandsForTest}> boss {foe.Hp}/{foe.MaxHp} [{string.Join(",",foe.Effects.Select(e=>e.Name))}] casts {foe.Casting?.Name} {foe.CastRemaining:0.0} aggro={foe.Aggroed} on {foe.Holder?.Player.ClassName} {foe.Holder?.Player.Hp} away {new Vector3(npc.WorldX,npc.WorldY,npc.WorldZ).DistanceTo(new(game.Combat.PlayerX,game.Combat.PlayerY,game.Combat.PlayerZ)):0} up {up.Values.Count(u=>u)}: "+
                    string.Join(" ",game.TestPlayers.Select(b=>$"{b.State.ClassName[..3]}{100*b.State.Hp/Math.Max(1,b.State.MaxHp)}/{(b.State.MaxMana>0 ? 100*b.State.Mana/b.State.MaxMana : 0)}{(b.State.IsFeared ? "F" : "")}{(b.State.IsStunned ? "S" : "")}")));
            if(npc.IsAlive && !game.Content.Npcs.Contains(npc)) break;
        }
        if(OS.GetEnvironment("BOT_TRACE")!="") GD.Print($"T prepared in {prepared} ms, fought {seconds} s in {clock.ElapsedMilliseconds-prepared} ms");
        bool won=all.All(m=>!m.Mob.IsAlive),gone=!won && all.Any(m=>m.Mob.IsAlive && !game.Content.Npcs.Contains(m.Npc));
        long health=(long)strength.Hp*all.Count,rest=all.Sum(m=>(long)Math.Max(0,m.Mob.Hp));
        var result=new Outcome(won,wiped,gone,reset,seconds,deaths,won ? 0 : (float)rest/health,dealt,taken,Math.Max(0,dealt-(health-rest)),tank);
        Empty(game);
        game.ChatInput("/bot clear");
        game.Character.RestoreAll();
        return result;
    }

    private static void Tell(string word,int type,RaidTuning.Boss boss,int players,Outcome o,string more="")
        =>GD.Print(FormattableString.Invariant($"SIZES {word} {type}|{boss.Zone}|{boss.Name}|{players}|{(o.Won ? "won" : o.Wiped ? "wiped" : o.Gone ? "gone" : o.Reset ? "reset" : "time")}|{o.Seconds:0}|deaths {o.Deaths}|left {o.Left:P0}|{o.Dealt/Math.Max(1,o.Seconds):0} dps|{o.Taken/Math.Max(1,o.Seconds):0} taken|healed {o.Healed}|tank {o.Tank}{more}"));

    /// <summary>
    /// Health so that the raid needs the wanted minutes, and blows and spells so that a few of it fall but it wins. Never stronger than three times EverQuest's.
    /// The death touch is no matter of numbers, so its victims do not count.
    /// </summary>
    // The boss's health follows from how long the fight should last, its blows from how many fall.
    // Fights differ a lot from one time to the next, so every step is smaller than the last one.
    private static void Tune(GameplaySession game,int type,RaidTuning.Boss boss)
    {
        float target=boss.Minutes*60,least=boss.Together.Length>0 ? 300 : boss.Players<=12 ? 120 : 150,many=boss.Players/5f,touch=RaidMobs.Find(type)?.DeathTouchSeconds??0;
        float hp=(boss.Ours??boss.Eq).Hp,power=boss.Ours!=null ? boss.Blows : 1f,step=.6f;
        int good=0,resets=0,rounds=0,turns=0,way=0;
        Outcome? last=null;
        void Turn(int to) { if(way!=0 && to!=way) { turns++; step=MathF.Max(.12f,step*.6f); } way=to; }
        while(rounds++<24 && good<3)
        {
            var o=last=Fight(game,type,boss,boss.Players,new((int)hp,Math.Max(1,(int)(boss.Eq.Min*power)),Math.Max(2,(int)(boss.Eq.Max*power))),power);
            float fell=o.Deaths-(touch>0 ? o.Seconds/touch : 0);
            if(o.Gone) { Tell("TRY",type,boss,boss.Players,o,"|gone"); break; }
            if(o.Reset && resets++<3) { rounds--; continue; }
            Tell("TRY",type,boss,boss.Players,o,FormattableString.Invariant($"|hp {hp:0}|power {power:0.00}|target {target:0}"));
            if(o.Won)
            {
                bool time=o.Seconds>target*.65f && o.Seconds<target*1.4f;
                if(fell<=many && time && (o.Deaths>=1 || power>=3 || good>0 || step<.2f)) { good++; continue; }
                good=0;
                if(!time) hp*=MathF.Pow(Math.Clamp(target/o.Seconds,.3f,6f),step<.3f ? .5f : .8f);
                // Nobody is in danger: harder blows.
                if(fell>many) { Turn(-1); power/=1+step*.5f; }
                else if(time && power<3) { Turn(1); power=Math.Min(3,power*(1+step)); }
            }
            else
            {
                good=0;
                if(!o.Wiped) hp*=Math.Clamp((1-o.Left)*target*1.2f/o.Seconds,.4f,.9f);
                else if(o.Seconds>target*1.3f) hp*=.95f;
                else if(o.Left>.6f && o.Dealt>0) hp=MathF.Max(hp*.7f,MathF.Min(hp,o.Dealt/o.Seconds*1.7f*target/Math.Max(1,boss.Together.Length)));
                if(o.Wiped) { Turn(-1); power/=1+step; }
            }
            power=Math.Max(.05f,power);
            // A shorter fight before the blows become a joke.
            if(power<.4f && target>least && (turns>1 || rounds>5)) { float less=Math.Max(least,target*.65f); hp*=less/target; target=less; power=Math.Max(power,.45f); }
        }
        GD.Print(FormattableString.Invariant($"SIZES TUNED {type}|{boss.Name}|{good}|{hp:0}|{power:0.000}|{target:0}|{(last!.Won ? "won" : "lost")}|{last.Seconds:0}|{last.Deaths}|{last.Dealt/Math.Max(1,last.Seconds):0}"));
    }

    /// <summary>sizes:giants::[times]: the groups in which the fire giants of the private castle come, or the one that GIANTS_PACK names. GIANTS=lords' health,blows,others' health,blows.</summary>
    private static void Giants(GameplaySession game,int times)
    {
        var tried=OS.GetEnvironment("GIANTS").Split(',') is [var a,var b,var c,var d] ? new[] {a,b,c,d}.Select(w=>w.ToFloat()).ToArray() : null;
        RaidTuning.Growth Of(int type)=>tried==null ? RaidTuning.InCopy("soldungb",type)!.Value : type is 32002 or 32054 ? new(tried[2],tried[3]) : new(tried[0],tried[1]);
        foreach(var (name,pack) in new (string,int[])[] { ("two giants",[32002,32054]), ("King Tranix and two",[32022,32002,32002]), ("Warlord Skarlon and two",[32020,32002,32054]), ("Magi Rokyl and two",[32000,32002,32002]), ("four giants",[32002,32002,32002,32054]), ("both lords and four",[32022,32020,32002,32002,32002,32054]) })
            for(int i=0,again=0;i<times && name.Contains(OS.GetEnvironment("GIANTS_PACK"));i++)
            {
                var row=new RaidTuning.Boss { Name=name,Zone="soldungb",Players=12,Minutes=4,Together=pack };
                var o=Fight(game,pack[0],row,12,new(1,1,1),1,Of);
                // A frightened giant ran out of everybody's sight, which the castle's walls prevent.
                if(o.Reset && again++<times) { i--; continue; }
                Tell("GIANTS",pack[0],row,12,o);
            }
    }

    /// <summary>
    /// Finds the health at which a raid that is still learning wins 3 of 10, and one that knows the fight 9 of 10. A win makes the boss healthier and a defeat
    /// weaker, by how clear it was. The blows grow only when the fight would last too long otherwise, and shrink when it would be over at once.
    /// </summary>
    private static void Fit(GameplaySession game,int type,RaidTuning.Boss boss)
    {
        // Seven minutes are enough for a boss that nobody fears. Rather harder blows than a longer fight.
        float Fiercest=8;
        float most=Math.Min(420,boss.Minutes*60*2.5f),power=boss.Blows;
        double size=Math.Log(boss.Now.Hp),pace=0;
        // The health for the shortest fight that is still one.
        double Least()=>pace<=0 ? 0 : Math.Log(pace*boss.Minutes*60*.4);
        Outcome Try(float slow)
        {
            GameplaySession.SlownessForTest=slow;
            for(int again=0;;again++)
            {
                Outcome o;
                // Now and then a raid stands there and does nothing.
                try { o=Fight(game,type,boss,boss.Players,new((int)Math.Exp(size),Math.Max(1,(int)(boss.Eq.Min*power)),Math.Max(2,(int)(boss.Eq.Max*power))),power); }
                catch(InvalidOperationException) when(again<3) { continue; }
                if(o.Gone) throw new InvalidOperationException("it went away");
                // No blow may take the healthiest player's whole health.
                Fiercest=Math.Min(Fiercest,Math.Max(1,o.Tank*.9f/boss.Eq.Max));
                if(o.Reset && again<3) continue;
                pace=Math.Max(pace,o.Dealt/Math.Max(20.0,o.Seconds)/Math.Max(1,boss.Together.Length));
                Tell(slow>1 ? "LEARNS" : "KNOWS",type,boss,boss.Players,o,FormattableString.Invariant($"|hp {Math.Exp(size):0}|power {power:0.00}"));
                return o;
            }
        }
        size+=.12;
        double[] steps=[.3,.25,.22,.18,.15,.12,.1,.08];
        List<double> late=[];
        foreach(double step in steps)
        {
            var o=Try(4);
            if(o.Won && o.Seconds>most && power<Fiercest) { power=Math.Min(Fiercest,power*1.25f); size+=Math.Log(Math.Clamp(most*.8/o.Seconds,.5,1)); late.Clear(); }
            else size+=step*(o.Won ? .35+.65*(1-(double)o.Deaths/boss.Players) : -(.25+.75*Math.Min(1,o.Left*2)));
            if(!o.Won && size<Least()) { size=Least(); power*=.8f; late.Clear(); }
            late.Add(size);
        }
        Refit(game,type,boss,late.TakeLast(4).Average(),power);
    }

    /// <summary>
    /// Halves the way between the health that a raid which knows the fight still beats and the one that is too much for it, until a new raid loses as well.
    /// A boss whom nobody fears gets harder blows, since a longer fight would change nothing.
    /// </summary>
    private static void Refit(GameplaySession game,int type,RaidTuning.Boss boss,double size,float power)
    {
        float Fiercest=6;
        double low=0,high=0;
        float most=Math.Min(420,boss.Minutes*60*2.5f);
        (double Size,float Power,int Knows,int Tries,int Learns,int Length)? best=null;
        bool Try(float slow,ref int length)
        {
            GameplaySession.SlownessForTest=slow;
            for(int again=0;;again++)
            {
                Outcome o;
                // Now and then a raid stands there and does nothing.
                try { o=Fight(game,type,boss,boss.Players,new((int)Math.Exp(size),Math.Max(1,(int)(boss.Eq.Min*power)),Math.Max(2,(int)(boss.Eq.Max*power))),power); }
                catch(InvalidOperationException) when(again<3) { continue; }
                if(o.Gone) throw new InvalidOperationException("it went away");
                // No blow may take the healthiest player's whole health.
                Fiercest=Math.Min(Fiercest,Math.Max(1,o.Tank*.9f/boss.Eq.Max));
                if(o.Reset && again<3) continue;
                Tell(slow>1 ? "LEARNS" : "KNOWS",type,boss,boss.Players,o,FormattableString.Invariant($"|hp {Math.Exp(size):0}|power {power:0.00}"));
                if(o.Won) length+=(int)o.Seconds;
                return o.Won;
            }
        }
        for(int round=0;round<7;round++)
        {
            int knows=0,learns=0,tries=0,length=0,rest=0;
            while(tries<7 && tries-knows<2) { tries++; if(Try(1,ref length)) knows++; }
            if(tries-knows>=2)
            {
                high=size;
                if(low>0 && high-low<.05) break;
                // Harder blows that kill everybody at once are no better: back by half.
                size=low>0 ? (low+high)/2 : size-.06;
                // Far too much for them: weaker blows rather than a fight that is over at once.
                if(low<=0 && best==null && knows<3) power*=.8f;
                if(low<=0 && best!=null) { power=MathF.Sqrt(power*best.Value.Power); high=0; }
                continue;
            }
            for(int i=0;i<6;i++) if(Try(4,ref rest)) learns++;
            length/=Math.Max(1,knows);
            best=(size,power,knows,tries,learns,length);
            if(learns<=4) break;
            if(length>most*.8f && learns==6 && power<Fiercest) { power=Math.Max(power,Math.Min(Fiercest,power*1.35f)); if(length>most) size+=Math.Log(most/length); low=high=0; continue; }
            low=size;
            double next=high>0 ? (low+high)/2 : size+(learns==6 ? .1 : .05);
            if(next-size<.02) break;
            size=next;
        }
        if(best is not {} b) { GD.Print($"SIZES REFIT {type}|{boss.Name}|nothing found"); return; }
        GD.Print(FormattableString.Invariant($"SIZES FIT {type}|{boss.Name}|{Math.Exp(b.Size):0}|{b.Power:0.000}|knows {b.Knows}/{b.Tries}|learns {b.Learns}/6|{b.Length}|{Math.Exp(b.Size)/boss.Now.Hp:0.00}"));
    }
}
