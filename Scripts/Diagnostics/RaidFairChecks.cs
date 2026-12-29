using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Do test players play by the rules of real ones? CAMP_CHECK_BOTS_ONLY=sizes:fair::[times]:[which]. First the same character in the same gear with a player's
/// engine and with a test player's, then a raid fight that is watched for revivals, mana, distance and sight. docs/reference/test-players.md.
/// </summary>
internal static class RaidFairChecks
{
    internal static Action<CombatMob>? Watch;
    internal static Action<float>? Look;

    /// <summary>Damage a second of every class: once as the player, once as a test player. Both do the same with the same mana.</summary>
    internal static void Same(GameplaySession game,int level)
    {
        const float Length=180f;
        foreach(var cls in Enum.GetValues<ClassId>().Where(c=>c!=ClassId.Beastlord))
        {
            (float Dps,float Spent) Bout(bool bot)
            {
                double sum=0,spent=0;
                for(int round=0;round<6;round++)
                {
                    var state=new CharacterState(PetChecks.Draft(cls));
                    state.SetLevel(level);
                    SkillDatabase.SetAllSkillsToCap(state);
                    SummonGear.Dress(state,GearTier.Medium);
                    var known=AbilityDatabase.ForClass(cls.ToString()).Where(a=>a.Level<=level && a.Kind!=AbilityKind.Instrument).ToArray();
                    foreach(var a in known) state.LearnAbility(a.Id);
                    state.RestoreAll();
                    var engine=bot ? new CombatEngine(state,game.Combat) : new CombatEngine(state,100+round);
                    var foe=new CombatMob {Id=900000+round,DefId="post",Name="Post",Level=level,Hp=10000000,MaxHp=10000000,Ac=CombatEngine.MobMitigation(level),DamageMin=1,DamageMax=2,AttackDelaySeconds=100000f,Z=1.5f};
                    engine.AddMob(foe);
                    engine.SetPlayerFacing(0f);
                    engine.SetTarget(foe);
                    engine.DamageDealt+=(_,n)=>sum+=n;
                    bool fights=SummonGear.Fights(cls);
                    if(fights) engine.StartAutoAttack();
                    var strikes=known.Where(a=>a.Kind==AbilityKind.Ability && a.TargetType==AbilityTarget.SingleEnemy && a.HasFlag(CombatEngine.StrikeFlag)).OrderByDescending(a=>CombatEngine.StrikeWorth(a,foe)).ToArray();
                    var bolt=known.Where(a=>a.IsSpell && a.TargetType==AbilityTarget.SingleEnemy && a.DamageMax>0f && a.HealMax<=0f && a.Spell is {AreaMeters:<=0f} && CombatEngine.Suits(a,foe)).MaxBy(a=>a.DamageAt(level));
                    for(int i=0;i<Length*10;i++)
                    {
                        engine.Tick(.1f);
                        foreach(var a in strikes) if(engine.IsAbilityReady(a.Id,out _)) engine.TryUseAbility(a.Id,foe);
                        if(bolt!=null && !engine.IsCasting && engine.IsAbilityReady(bolt.Id,out _)) { int before=state.Mana; engine.TryUseAbility(bolt.Id,foe); spent+=before-state.Mana; }
                    }
                }
                return ((float)(sum/6/Length),(float)(spent/6));
            }
            var (player,mana)=Bout(false);
            var (test,manaOfTest)=Bout(true);
            GD.Print(FormattableString.Invariant($"FAIR same {cls}: player {player:0.0} dps, test player {test:0.0} dps, {(test/Math.Max(.1f,player)-1):+0%;-0%}; mana {mana:0} and {manaOfTest:0}"));
        }
    }

    internal static void Run(GameplaySession game,int type,RaidTuning.Boss boss)
    {
        var team=new List<(SpawnedNpc Actor,CharacterState State,CombatEngine Engine)>();
        Dictionary<CharacterState,long> dealt=[],taken=[];
        Dictionary<CharacterState,int> casts=[],mana=[],gained=[],health=[];
        Dictionary<CharacterState,bool> up=[];
        int revived=0,blind=0,far=0,used=0;
        long healed=0,hurt=0;
        Dictionary<string,int> unseen=[];
        float farthest=0;
        CombatMob foe=null!;
        Watch=mob=>
        {
            foe=mob;
            foreach(var (actor,state) in game.TestPlayers)
            {
                var engine=game.EngineOf(state)!;
                team.Add((actor,state,engine));
                (dealt[state],taken[state],casts[state],mana[state],gained[state],health[state],up[state])=(0,0,0,state.Mana,0,state.Hp,true);
                engine.DamageDealt+=(_,n)=>dealt[state]+=n;
                engine.DamageReceived+=(_,n)=>taken[state]+=n;
                engine.AbilityCast+=ability=>
                {
                    casts[state]++;
                    used++;
                    if(!ability.TargetsEnemy || ability.IsSong || !foe.IsAlive) return;
                    float away=new Vector3(actor.WorldX,actor.WorldY,actor.WorldZ).DistanceTo(new(foe.X,foe.Y,foe.Z));
                    farthest=Math.Max(farthest,away-CombatEngine.ReachOf(ability));
                    if(away>CombatEngine.ReachOf(ability)+3f) far++;
                    if(CombatEngine.NeedsSight(ability) && !engine.Sees(foe)) { blind++; unseen[ability.Name]=unseen.GetValueOrDefault(ability.Name)+1; }
                };
            }
        };
        Look=dt=>
        {
            foreach(var (_,state,_) in team)
            {
                if(state.IsAlive && !up[state]) revived++;
                up[state]=state.IsAlive;
                gained[state]+=Math.Max(0,state.Mana-mana[state]);
                mana[state]=state.Mana;
                healed+=Math.Max(0,state.Hp-health[state]);
                hurt+=Math.Max(0,health[state]-state.Hp);
                health[state]=state.Hp;
            }
        };
        RaidSizeChecks.Outcome o;
        try { o=RaidSizeChecks.Fight(game,type,boss,boss.Players,boss.Now,boss.Spells); }
        finally { Watch=null; Look=null; }
        GD.Print(FormattableString.Invariant($"FAIR fight {boss.Name}: {(o.Won ? "won" : "lost")} in {o.Seconds:0} s, {o.Deaths} deaths, back to life {revived}, {used} abilities, {far} beyond their reach (most {farthest:0.0} m over), {blind} without sight; raid {o.Dealt/o.Seconds:0} dps, lost {hurt/o.Seconds:0} and healed {healed/o.Seconds:0} health a second; unseen {string.Join(", ",unseen.Select(u=>$"{u.Key} {u.Value}"))}"));
        foreach(var g in team.GroupBy(t=>t.State.Class).OrderByDescending(g=>g.Average(t=>dealt[t.State])))
            GD.Print(FormattableString.Invariant($"FAIR   {g.Key} x{g.Count()}: {g.Average(t=>dealt[t.State])/o.Seconds:0.0} dps each, {g.Average(t=>casts[t.State])*60/o.Seconds:0.0} abilities a minute, health {g.Average(t=>t.State.MaxHp):0}, AC {g.Average(t=>t.State.ArmorClass):0}, mana {g.Average(t=>t.State.MaxMana):0}, left {g.Average(t=>t.State.MaxMana>0 ? 100f*t.State.Mana/t.State.MaxMana : 0):0}%, back {g.Average(t=>gained[t.State])/o.Seconds*6:0.0} per 6 s | {string.Join(", ",g.First().State.EquippedItems().Select(i=>i.Name))}"));
    }
}
