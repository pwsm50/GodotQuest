using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck;

// How test players fight. Everyone of one group or raid is a band with one camp and one enemy to bring down first.
// Bands pull, tank, heal, control and rest. What each member does comes from the abilities of their class.
public partial class GameplaySession
{
    private const float ThinkSeconds=.3f;
    private const float PullSeconds=25f;
    private const float FollowMeters=12f;
    private const float LostMeters=50f;
    private const float CasterMeters=28f;
    /// <summary>A raid boss gives up 60 m from its home, so it is fought near there.</summary>
    private const float BossReach=35f;
    private const float BandReach=BotRadius+30f;

    private sealed class Band
    {
        public readonly List<TestPlayer> Members=[];
        public Vector3 Camp;
        public bool WithPlayer;
        /// <summary>The people of the group or raid, and other people's test players in it.</summary>
        public readonly List<CharacterState> Guests=[];
        public bool Raid;
        /// <summary>The dragon of the Arena that this half of a raid fights, or -1.</summary>
        public int Dragon=-1;
        /// <summary>Living mobs in a fight with someone of the band.</summary>
        public readonly List<CombatMob> Foes=[];
        public CombatMob? Focus;
        public SpawnedNpc? Prey;
        public TestPlayer? Puller;
        public TestPlayer? Tank;
        public readonly Dictionary<string,double> Avoid=new();
        public float Think,PullTime,FightTime,Calm,Buffing;
        /// <summary>What the raid boss close by casts at everybody, the worst first.</summary>
        public ResistType[] Dangers=[];
        public double DangersAt=double.MinValue;
        public bool Solo=>Members.Count==1 && Guests.Count==0;
        public bool Fighting=>Foes.Count>0;
        public string Doing=>Focus!=null ? "fighting "+Focus.Name : Fighting ? "fighting" : Prey!=null ? "pulling "+Prey.Name : Calm<8f ? "resting" : "ready";
    }

    private readonly List<Band> _bands=[];
    private bool _bandsChanged=true;
    private bool _botsHold;
    /// <summary>For the raid checks: a raid that has fallen has lost.</summary>
    internal static bool FallenStayForTest;
    /// <summary>For checks: how many times slower than usual they decide. Above 1 they also lose the thread for four seconds now and then, and healers do not know what the others are casting.</summary>
    internal static float SlownessForTest=1f;
    /// <summary>For checks of the raids that are not EverQuest's. New ones have never heard of the rules: they let the dragons bleed unevenly, and with Terrorantula they
    /// stay in his cloud, cure no poison and leave him to somebody whose taunts he ignores.</summary>
    internal enum Lore { Usual, New }
    /// <summary>For checks: how often, from 0 to 1, somebody misses the warning of a timed attack and stays where they are.</summary>
    internal static float MistakesForTest;
    internal static Lore LoreForTest;
    /// <summary>For the raid checks: the boss that the raid gets ready for before it is there.</summary>
    internal static int ExpectedForTest;
    private static bool Drilled(CombatMob? foe)=>LoreForTest!=Lore.New && foe?.Raid?.TypeId is RaidMobs.Terrorantula or RaidMobs.Sleeper;
    /// <summary>Just outside of the cloud, and still near enough to heal those who fight him.</summary>
    private const float OutOfCloud=27f;
    private double _botClock;

    private static bool IsTank(ClassId cls)=>cls is ClassId.Warrior or ClassId.Paladin or ClassId.ShadowKnight;
    private static bool IsHealer(ClassId cls)=>cls is ClassId.Cleric or ClassId.Druid or ClassId.Shaman;

    // ------------------------------------------------------------------------------------------------ bands

    private void FormBands()
    {
        _bandsChanged=false;
        var before=_bots.Where(b=>b.Band!=null).ToDictionary(b=>b,b=>b.Band);
        _bands.Clear();
        foreach(var team in _bots.GroupBy(b=>Parties.InRaid(b.State) ? (object)("raid"+HalfOf(b.State)) : (object?)Parties.Of(b.State)??b))
        {
            var band=new Band {Raid=team.Key is string,Camp=team.First().Home};
            if(band.Raid && _fight?.Phase==ArenaPhase.Fighting) band.Dragon=HalfOf(team.First().State);
            band.Members.AddRange(team);
            band.Guests.AddRange((band.Raid ? Parties.Raiders.Where(m=>HalfOf(m)==HalfOf(team.First().State)) : (team.Key as Party)?.Members??[]).Where(m=>BotOf(m)==null));
            band.WithPlayer=band.Guests.Contains(Character);
            for(int i=0;i<band.Members.Count;i++) { band.Members[i].Band=band; band.Members[i].Place=i; }
            // A change of members does not end a fight.
            if(before.GetValueOrDefault(band.Members[0]) is {} old) (band.Camp,band.Focus,band.Calm,band.FightTime)=(old.Camp,old.Focus,old.Calm,old.FightTime);
            _bands.Add(band);
        }
    }

    internal void TickBots(float dt)
    {
        Loot.TickClaims(dt);
        TickFellows(dt);
        if(_bots.Count==0) return;
        _botClock+=dt;
        if(_bandsChanged) FormBands();
        var fights=_combatMobs.Values.Where(m=>m.Aggroed && m.IsAlive).ToList();
        foreach(var band in _bands) TickBand(band,fights,dt);
        foreach(var b in _bots) { TickBot(b,dt); Float(b,dt); }
    }

    /// <summary>A test player who levitates is drawn above the ground, as low as the ceiling asks for.</summary>
    private void Float(TestPlayer bot,float dt)
    {
        var at=At(bot.Actor);
        float room=0f;
        if(bot.State.IsLevitating && bot.Up && !bot.Actor.Swimming)
        {
            float tall=Actors.GetActorHeight(bot.Actor.Id);
            using var query=PhysicsRayQueryParameters3D.Create(at+Vector3.Up*.5f,at+Vector3.Up*(tall+CampCheck.World.Hover.Height),1);
            var hit=_world.WorldRoot.GetWorld3D().DirectSpaceState.IntersectRay(query);
            room=hit.Count==0 ? CampCheck.World.Hover.Height : Math.Clamp(hit["position"].AsVector3().Y-at.Y-tall,0f,CampCheck.World.Hover.Height);
        }
        bot.Hover.Step(at.Y,room,dt);
        bot.Actor.Hover=bot.Hover.Offset;
        bot.Actor.Ghostly=bot.Engine.IsGhostly;
    }

    /// <summary>What the bands are up to, for the traces of checks.</summary>
    internal string BandsForTest=>string.Join(" / ",_bands.Select(b=>$"{b.Members.Count} prey {b.Prey!=null} {b.PullTime:0} focus {b.Focus?.Name} fight {b.FightTime:0} foes {b.Foes.Count} away {(b.Focus is {} f ? new Vector3(f.X,f.Y,f.Z).DistanceTo(b.Camp) : -1):0} swings {b.Members.Count(m=>m.Engine.IsAutoAttacking)} casts {string.Join(",",b.Members.Select(m=>m.Engine.ActiveCast?.Name).OfType<string>().Distinct())}"));

    private void TickBand(Band band,List<CombatMob> fights,float dt)
    {
        band.Foes.RemoveAll(m=>!m.IsAlive || !m.Aggroed);
        if(band.Focus is not {IsAlive:true,Aggroed:true}) band.Focus=null;
        band.FightTime=band.Fighting ? band.FightTime+dt : 0f;
        band.Calm=band.Fighting ? 0f : band.Calm+dt;
        band.Buffing-=dt;
        if(band.Prey!=null) band.PullTime+=dt;
        if((band.Think-=dt)>0f) return;
        band.Think=ThinkSeconds;

        if(band.WithPlayer && _world.Player is {IsGrounded:true} player && band.Prey==null && !band.Fighting &&
            player.GlobalPosition.DistanceTo(band.Camp)>FollowMeters && DragonPost(band)==null) band.Camp=player.GlobalPosition;
        if(!band.Fighting && band.Prey==null && DragonPost(band) is {} place) band.Camp=place;
        // Without their own player they go along with somebody else's.
        if(!band.WithPlayer && band.Prey==null && !band.Fighting && band.Guests.Select(PeerOf).FirstOrDefault(p=>p is {Look.Keeper:""}) is {} guide &&
            At(guide.Actor).DistanceTo(band.Camp)>FollowMeters) band.Camp=At(guide.Actor);

        band.Foes.Clear();
        var friends=band.Guests.Select(EngineOf).OfType<CombatEngine>().ToHashSet();
        foreach(var mob in fights)
        {
            if(!mob.IsAlive || !mob.Aggroed || mob.DebugUnkillable && mob.LocalDamage<=0 && mob.Holder==null) continue;
            if(band.Dragon>=0 && ArenaFight.Flies(mob.DefId)) { if(mob==Assigned(band)) band.Foes.Add(mob); continue; }
            // A server's creature can come after somebody who has done nothing.
            bool ours=mob.Threat.Keys.Append(mob.Holder).Any(e=>band.Members.Any(b=>b.Engine==e));
            // Strangers leave the player's fights to the player.
            if(ours && !band.WithPlayer && mob.LocalDamage>0) { foreach(var b in band.Members) b.Engine.Forget(mob); continue; }
            if(!ours && !friends.Contains(mob.Holder??Combat)) continue;
            if(new Vector3(mob.X,mob.Y,mob.Z).DistanceTo(band.Camp)<=BandReach) band.Foes.Add(mob);
            else foreach(var b in band.Members) b.Engine.Forget(mob);
        }
        band.Tank=band.Members.Where(b=>b.Up && IsTank(b.Class)).MinBy(b=>(b.Class!=ClassId.Warrior ^ band.Foes.Any(Drilled),b.Place)) ??
            band.Members.Where(b=>b.Up).OrderByDescending(b=>b.State.ArmorClass+b.State.MaxHp/10).FirstOrDefault();
        band.Focus=PickFocus(band);

        if(band.Prey!=null) FollowPull(band);
        else if(!band.Fighting && !_botsHold && Rested(band) && FindPrey(band) is {} prey)
        {
            band.Prey=prey;
            band.PullTime=0f;
            band.Puller=PickPuller(band);
        }
    }

    private CombatMob? PickFocus(Band band)
    {
        if(Assigned(band) is {Aggroed:true} dragon) return dragon;
        var open=band.Foes.Where(m=>!m.IsMezzed && !m.IsCharmed && !m.IsFeared).ToList();
        if(open.Count==0) return null;
        // The group helps with what the player attacks.
        if(band.WithPlayer && Target!=null && open.FirstOrDefault(m=>m.DefId==Target.Id) is {LocalDamage:>0} mine) return mine;
        if(band.Focus!=null && open.Contains(band.Focus)) return band.Focus;
        return open.OrderBy(m=>m.IsRooted).ThenBy(m=>m.Raid!=null).ThenBy(m=>(float)m.Hp/Math.Max(1,m.MaxHp)).ThenBy(m=>new Vector3(m.X,m.Y,m.Z).DistanceSquaredTo(band.Camp)).First();
    }

    /// <summary>Between fights everyone gets up again, heals, regains mana and casts buffs.</summary>
    private bool Rested(Band band)
    {
        if(band.Members.Any(b=>!b.Up)) return false;
        bool Ready(CharacterState s,float hp,float mana)=>s.Hp>=s.MaxHp*hp && (s.MaxMana==0 || s.Mana>=s.MaxMana*mana);
        if(!band.Members.All(b=>Ready(b.State,.75f,IsHealer(b.Class)?.6f:SummonGear.Fights(b.Class)?.2f:.45f))) return false;
        // Buffs may take a while, but not forever.
        return band.Calm>45f || band.Calm>3f && band.Buffing<=0f;
    }

    private SpawnedNpc? FindPrey(Band band)
    {
        int level=band.Members.Max(b=>b.State.Level),size=band.Members.Count;
        int above=band.Solo ? 0 : band.Raid ? 6 : size>=4 ? 3 : 1;
        if(Assigned(band) is {} dragon)
            return Content.FindNpc(dragon.DefId) is {} there && DragonPost(band)!=null && _bands.All(o=>o.Dragon<0 || Rested(o) && o.Members.All(b=>Planar(At(b.Actor),o.Camp)<14f)) ? there : null;
        SpawnedNpc? best=null;
        float bestScore=float.MaxValue;
        foreach(var npc in Content.Npcs)
        {
            if(!npc.IsAlive || npc.Busy || npc.Def.Kind!=NpcKind.Mob || !npc.Def.IsAttackable) continue;
            // Only a real raid takes on a raid boss.
            if(npc.Def.IsRaidBoss ? !band.Raid || size+band.Guests.Count<12 || npc.Def.Level>level+20 : npc.Def.Level>level+above) continue;
            var at=At(npc);
            float away=at.DistanceTo(band.Camp);
            if(away>(npc.Def.IsRaidBoss ? BossReach : BotRadius) || Math.Abs(at.Y-band.Camp.Y)>5f || band.Avoid.GetValueOrDefault(npc.Id)>_botClock) continue;
            if(!band.WithPlayer && npc==Target || !_combatMobs.TryGetValue(npc.Id,out var mob) || mob.Owner!=null || !mob.IsAlive ||
                mob.Aggroed || mob.IsInvisible || mob.Profile.Has(MobSpecial.MeleeImmune) && mob.Profile.Has(MobSpecial.MagicImmune) || mob.IsCharmed || mob.DebugUnkillable || mob.PlayerDamage>0) continue;
            if(_bands.Any(other=>other!=band && other.Prey==npc)) continue;
            float score=away-npc.Def.Level*.5f;
            if(score>=bestScore || !HasLineOfSight(npc,band.Camp) && (band.Members[0].Up==false || !HasLineOfSight(npc,At(band.Members[0].Actor)))) continue;
            best=npc;
            bestScore=score;
        }
        return best;
    }

    private static TestPlayer PickPuller(Band band)
        =>band.Dragon>=0 && band.Tank!=null ? band.Tank : band.Members.Where(b=>b.Up).MinBy(b=>b.Class switch {ClassId.Monk=>0,ClassId.Bard=>1,ClassId.Ranger=>2,ClassId.ShadowKnight=>3,_=>b==band.Tank?4:5})!;

    /// <summary>The puller fetches the prey, and the others wait for it at the camp.</summary>
    private void FollowPull(Band band)
    {
        var mob=_combatMobs.GetValueOrDefault(band.Prey!.Id);
        bool gone=mob is not {IsAlive:true} || !band.Prey.IsAlive || mob.Aggroed && !band.Foes.Contains(mob);
        bool arrived=mob is {Aggroed:true} && band.Dragon>=0 || mob is {Aggroed:true} && new Vector3(mob.X,mob.Y,mob.Z).DistanceTo(band.Camp)<14f;
        bool trouble=band.Puller is not {Up:true} puller || puller.State.Hp<puller.State.MaxHp/2 && mob?.Aggroed==true || band.Foes.Count(m=>m!=mob)>0;
        if(!gone && !arrived && !trouble && band.PullTime<PullSeconds && !(band.Solo && mob!.Aggroed)) return;
        if(!gone && !mob!.Aggroed && band.Dragon<0) band.Avoid[band.Prey.Id]=_botClock+60;
        band.Prey=null;
        band.Puller=null;
    }

    // ------------------------------------------------------------------------------------------------ one test player

    private void TickBot(TestPlayer b,float dt)
    {
        var band=b.Band;
        if(!b.Up)
        {
            // Only after the fight, and not at once: a boss who is out of the band's sight for a moment brings nobody back.
            if(band.Fighting) b.Revive=ReviveSeconds;
            if((b.Revive-=dt)>0f || band.Fighting || FallenStayForTest) return;
            Place(b.Actor,band.Camp);
            b.State.ClearEffects();
            b.State.RestoreAll();
            b.Engine.NotifyPlayerRevived();
            b.Actor.IsAlive=true;
            b.Actor.CurrentHp=b.State.Hp;
        }
        if((b.Talk-=dt)<=0f) BotChat(b);
        var at=At(b.Actor);
        var engine=b.Engine;
        engine.SetPlayerPosition(at.X,at.Y,at.Z);
        engine.PlayerMoving=false;
        if((b.Think-=dt)<=0f)
        {
            b.Think=(ThinkSeconds+_botRandom.NextSingle()*.15f)*SlownessForTest;
            if(SlownessForTest>1f && _botRandom.NextSingle()<.07f) b.Think=4f;
            engine.PlayerSitting=false;
            Think(b,band);
        }
        // Whoever knows him drops everything when he begins, and runs.
        if(InDanger(b,band.Focus) && engine.IsCasting && !engine.IsSongCasting) engine.CancelCast();
        // A spell needs a caster who stands still. Songs do not.
        if((band.WithPlayer || _decks.ContainsKey(b.Actor)) && !band.Fighting && KeepAboard(b.Actor,b.Place)) { }
        else if(!engine.IsFeigned && !(engine.IsCasting && !engine.IsSongCasting)) Move(b,band,at,dt);
        engine.PlayerMoving=At(b.Actor)!=at && !_decks.ContainsKey(b.Actor);
        engine.PlayerSitting=Sits(b,band);
        at=At(b.Actor);
        engine.SetPlayerPosition(at.X,at.Y,at.Z);
        engine.SetPlayerFacing(b.Actor.Yaw);
        engine.Tick(dt);
        b.Actor.CurrentHp=b.State.Hp;
        b.Actor.Def.MaxHp=b.State.MaxHp;
        if(b.Up) return;
        b.Actor.IsAlive=false;
        b.Revive=ReviveSeconds;
        Nearby(b.Actor,ChatKind.Combat,$"{b.Actor.Name} has fallen.");
    }

    private bool Misses(TestPlayer b,CombatMob foe)
    {
        if(MistakesForTest<=0f) return false;
        if(foe.Casting!=b.Heard) { b.Heard=foe.Casting; b.Asleep=_botRandom.NextSingle()<MistakesForTest; }
        return b.Asleep;
    }

    /// <summary>In the wrong place for the spell that is coming.</summary>
    private bool InDanger(TestPlayer b,CombatMob? foe)
        =>foe!=null && Drilled(foe) && !Misses(b,foe) && foe.Holder!=b.Engine && foe.Casting is {Warning:not "",HealthPercentAtOnce:>0} spell && (spell.SafeMeters>0 ? Away(b,foe)>spell.SafeMeters-1f : Away(b,foe)<spell.AreaMeters+1f);

    /// <summary>Whoever is wounded sits when there is nothing to do. Mana comes back as fast standing.</summary>
    private static bool Sits(TestPlayer b,Band band)
    {
        var (s,engine)=(b.State,b.Engine);
        if(engine.PlayerMoving || engine.IsCasting || engine.IsAutoAttacking || engine.IsFeigned || s.IsHelpless) return false;
        return !band.Fighting && s.Hp<s.MaxHp;
    }

    private void Move(TestPlayer b,Band band,Vector3 at,float dt)
    {
        if(b.State.IsStunned || b.State.IsMezzed || b.State.IsCharmed || b.State.IsRooted) return;
        float speed=b.State.RunSpeedMetersPerSecond;
        void Go(Vector3 goal,float stop,float pace) { if(at.DistanceTo(goal)>stop+.25f) Travel(b.Actor,b.Steering,goal,pace,dt,false,stop); }
        if(b.State.IsFeared)
        {
            // Panic goes round the camp. A raid boss that follows someone too far goes home and heals.
            float angle=MathF.Atan2(at.X-band.Camp.X,at.Z-band.Camp.Z)+(b.Place%2==0?.7f:-.7f);
            Go(band.Camp+new Vector3(MathF.Sin(angle),0,MathF.Cos(angle))*9f,0,speed*.75f);
            return;
        }
        if(band.Prey!=null && b==band.Puller && _combatMobs.TryGetValue(band.Prey.Id,out var prey))
        {
            if(prey.Aggroed) { if(!band.Solo) Go(band.Camp,1f,speed); }
            else
            {
                Go(At(band.Prey),PullReach(b,prey),speed);
                if(At(b.Actor).DistanceTo(At(band.Prey))<CombatEngine.SpellRangeMeters) Face(b.Actor,At(band.Prey));
            }
            return;
        }
        if(band.Focus is {} foe && band.Prey==null)
        {
            var target=new Vector3(foe.X,foe.Y,foe.Z);
            if(b.Engine.Target is {IsAlive:true,Aggroed:true} own && IsTank(b.Class)) target=new Vector3(own.X,own.Y,own.Z);
            bool held=foe.Holder==b.Engine;
            if(band.Dragon>=0 && StandAtDragon(b,foe,held,at) is {} spot) { Go(spot,1.2f,speed); Face(b.Actor,target); return; }
            // The other way when only those are spared who stand close.
            if(Drilled(foe) && foe.Casting is {SafeMeters:>0} light && !Misses(b,foe))
            {
                Go(target,light.SafeMeters*.7f,speed);
                Face(b.Actor,target);
                return;
            }
            // Out of the cloud before it bursts, all but the one he is after.
            if(Drilled(foe) && !held && !Misses(b,foe) && foe.Casting is {Warning:not "",AreaMeters:<OutOfCloud} && at.DistanceTo(target)<OutOfCloud)
            {
                Go(target+((at-target) with {Y=0f}).Normalized()*(OutOfCloud+1f),0f,speed);
                return;
            }
            if(SummonGear.Fights(b.Class))
            {
                float reach=CombatEngine.MeleeRange(foe);
                // Everyone but the one it fights goes behind it.
                if(!held && !IsTank(b.Class) && foe.Holder!=null)
                    target-=new Vector3(MathF.Sin(foe.Yaw+(b.Place%5-2)*.35f),0,MathF.Cos(foe.Yaw+(b.Place%5-2)*.35f))*reach*.55f;
                Go(target,IsTank(b.Class) || held || foe.Holder==null ? reach*.6f : .4f,speed);
            }
            else if(Drilled(foe) && !held && at.DistanceTo(target)<OutOfCloud-.5f) Go(target+((at-target) with {Y=0f}).Normalized()*(OutOfCloud+.5f),0f,speed);
            else if(Drilled(foe) && at.DistanceTo(target)>OutOfCloud+3f) Go(target,OutOfCloud+1f,speed);
            else if(at.DistanceTo(target)>CasterMeters || Content.FindNpc(foe.DefId) is {} npc && !HasLineOfSight(npc,at)) Go(target,8f,speed);
            var look=IsTank(b.Class) && b.Engine.Target is {IsAlive:true,Aggroed:true} t ? t : foe;
            Face(b.Actor,new Vector3(look.X,look.Y,look.Z));
            return;
        }
        if(band.Fighting) return;
        if(band.Guests.Count>0 && at.DistanceTo(band.Camp)>LostMeters) { Place(b.Actor,band.Camp); return; }
        if(!band.Solo)
        {
            // Everyone has a spot in the camp.
            float ring=2.5f+b.Place/6*1.8f;
            Go(band.Camp+Vector3.Right.Rotated(Vector3.Up,b.Place*Mathf.Tau/6f+b.Place/6*.5f)*ring,.6f,at.DistanceTo(band.Camp)>10f?speed:speed*.5f);
            return;
        }
        if((b.Roam-=dt)<=0f || Planar(at,b.Goal)<1f)
        {
            b.Roam=5f;
            b.Goal=b.Home+Vector3.Right.Rotated(Vector3.Up,_botRandom.NextSingle()*Mathf.Tau)*_botRandom.Next(5,59);
        }
        var goal=b.Goal;
        goal.Y=at.Y;
        StepToward(b.Actor,b.Steering,at,goal,speed*.5f*dt);
        if(At(b.Actor).DistanceTo(b.Home)>BotRadius) { Place(b.Actor,at); b.Roam=0f; }
    }

    // ------------------------------------------------------------------------------------------------ decisions

    private void Think(TestPlayer b,Band band)
    {
        var engine=b.Engine;
        if(engine.IsFeigned && engine.HasLainLong) engine.StopFeigning();
        if(b.State.IsHelpless || engine.IsFeigned || InDanger(b,band.Focus)) return;
        // Area spells and songs reach the mobs of the fight and no others.
        // Whoever a creature is after keeps the time of its spells, also when it has run out of sight.
        foreach(var stranger in engine.Mobs.Where(m=>!band.Foes.Contains(m) && !engine.Holds(m) && m.DefId!=band.Prey?.Id).ToList()) engine.RemoveMob(stranger.Id);
        foreach(var foe in band.Foes) engine.AddMob(foe);
        if(b.Class==ClassId.Bard) Sing(b,band.Fighting);
        if(engine.IsCasting && !engine.IsSongCasting) return;
        if(band.Prey!=null && b==band.Puller) { Pull(b,band); return; }
        if(band.Fighting)
        {
            if(Survive(b,band) || Drilled(band.Focus) && CurePoison(b,band) || Heal(b,band) || Hold(b,band) || Subdue(b,band)) return;
            if(band.Focus is {} foe && band.Prey==null) Attack(b,band,foe);
            else if(engine.IsAutoAttacking) engine.StopAutoAttack();
            return;
        }
        if(engine.IsAutoAttacking) engine.StopAutoAttack();
        ChooseWeapons(b,null);
        // Mana for a resurrection comes first.
        if(b==_raiser) return;
        if(Heal(b,band) || Prepare(b,band)) band.Buffing=(b.Engine.ActiveCast?.CastTimeSeconds??0f)+1.5f;
    }

    private static bool Has(CharacterState s,AbilityDef a)=>s.HasEffect(a.Id) || s.HasEffect("song:"+a.Id);
    private static bool Has(CombatMob mob,AbilityDef a)=>mob.Effects.Any(e=>e.Id==a.Id || e.Id=="song:"+a.Id);
    private static bool Affords(TestPlayer b,AbilityDef a,float keep=0f)
        =>b.Engine.GetCooldownRemaining(a.Id)<=0f && b.State.Mana-a.ManaCost>=b.State.MaxMana*keep;
    private static bool Controls(AbilityDef a)=>Sleeps(a) || a.HasFlag("root") || Charms(a) || a.HasFlag("fear") || a.HasFlag("lull") || a.HasFlag("stun") || a.Spell is {IsBeneficial:false} spell && spell.DurationFormula!=0 && spell.Has(21,23);
    // The flags are missing where a spell does not reach creatures of the highest level.
    private static bool Sleeps(AbilityDef a)=>a.HasFlag("mez") || a.Spell is {IsBeneficial:false} spell && spell.Has(31);
    private static bool Charms(AbilityDef a)=>a.HasFlag("charm") || a.Spell is {IsBeneficial:false} spell && spell.Has(22);
    private static bool WorksOn(AbilityDef a,CombatMob mob)=>a.Spell!=null ? CombatEngine.Suits(a,mob) : !a.Name.Contains("Undead") || mob.IsUndead;
    private static bool Heals(AbilityDef a)=>a.IsSpell && a.HealMax>0f && !a.TargetsEnemy && a.Spell is null or {DurationFormula:0,IsLifetap:false};
    /// <summary>What a heal is good for. Complete Healing never gets to give all it has.</summary>
    private static float HealFor(TestPlayer b,AbilityDef a,CharacterState ally)=>Math.Min(a.HealAt(b.State.Level),ally.MaxHp*.5f);
    private static bool Blast(AbilityDef a)=>a.Spell?.TargetType==CombatEngine.AreaAroundTarget;
    private float Away(TestPlayer b,CombatMob mob)=>At(b.Actor).DistanceTo(new Vector3(mob.X,mob.Y,mob.Z));

    private bool Use(TestPlayer b,AbilityDef a,CombatMob? mob=null)
    {
        if(mob!=null) Face(b.Actor,new Vector3(mob.X,mob.Y,mob.Z));
        b.Engine.SetPlayerFacing(b.Actor.Yaw);
        return b.Engine.TryCast(a.Id,mob);
    }

    private static AbilityDef? PullAbility(TestPlayer b,CombatMob prey)=>b.Abilities.Where(a=>a.TargetType==AbilityTarget.SingleEnemy && a.IsSpell && !Controls(a) && !Blast(a) &&
            (a.DamageMax>0f || a.HpPerTick<0 || a.HasFlag("snare")) && WorksOn(a,prey) && Affords(b,a))
        .OrderByDescending(a=>a.HasFlag("snare")).ThenBy(a=>a.ManaCost).FirstOrDefault();
    private static float PullReach(TestPlayer b,CombatMob prey)=>PullAbility(b,prey)!=null ? CasterMeters : CombatEngine.MeleeRange(prey)*.7f;

    private void Pull(TestPlayer b,Band band)
    {
        if(!_combatMobs.TryGetValue(band.Prey!.Id,out var prey) || prey.Aggroed) { b.Engine.StopAutoAttack(); return; }
        if(!HasLineOfSight(band.Prey,At(b.Actor))) return;
        float away=Away(b,prey);
        if(away<=CasterMeters+1f && PullAbility(b,prey) is {} spell) Use(b,spell,prey);
        else if(away<=CombatEngine.MeleeRange(prey))
        {
            ChooseWeapons(b,prey);
            b.Engine.SetTarget(prey);
            if(!b.Engine.IsAutoAttacking) b.Engine.StartAutoAttack();
        }
    }

    /// <summary>Disciplines wait for a fight worth them: a defensive one when it gets tight, another at the start of a long fight.</summary>
    private static bool Calls(TestPlayer b,Band band,Discipline style,bool hunted,float health)
    {
        if(b.Engine.ActiveDiscipline!=null || style.ResistsAll || style.StopsFear || style.StopsSpells || band.Focus is not {IsAlive:true} foe) return false;
        if(style.Taken<0 || style.NeverHit || style.AlwaysRipostes || style.AlwaysDodges || style.AlwaysParries) return hunted && health<.5f;
        bool useful=style.Dealt>0 && style.Taken<=0 || style.AlwaysCrits || style.AlwaysDoubles || style.Quicker>0 || style.AlwaysHits || style.Leech>0
            || style.Next!="" || style.SlaysUndead && foe.IsUndead;
        return useful && !hunted && b.Engine.IsAutoAttacking && foe.Hp>foe.MaxHp*.5f && foe.MaxHp>b.State.MaxHp*4;
    }

    /// <summary>What someone does for their own life, before anything else.</summary>
    private bool Survive(TestPlayer b,Band band)
    {
        float health=(float)b.State.Hp/b.State.MaxHp;
        bool hunted=band.Foes.Any(m=>m.Holder==b.Engine && !m.IsMezzed);
        foreach(var a in b.Abilities.Where(a=>(a.TargetType==AbilityTarget.Self || a.HasFlag(CombatEngine.HealingFlag)) && Affords(b,a)))
        {
            if(Discipline.Of(a.Id) is {} style) { if(Calls(b,band,style,hunted,health) && Use(b,a)) return true; continue; }
            if(a.HasFlag("feign")) { if(hunted && health<.25f && !IsTank(b.Class) && band.Members.Any(o=>o!=b && o.Up) && Use(b,a)) return true; }
            else if(a.Kind==AbilityKind.Ability && (a.HealMax>0f || a.HasFlag(CombatEngine.HealingFlag))) { if(health<(a.RecastSeconds>100f?.25f:.6f) && Use(b,a)) return true; }
            else if(a.IsSpell && a.HpPerTick>0 && a.ManaPerTick>=0) { if(health<.5f && !Buffed(b,b.State,a) && Use(b,a)) return true; }
        }
        // Alone and losing, a frightened enemy buys time.
        return band.Solo && hunted && health<.5f && band.Focus is {} foe && b.Abilities.FirstOrDefault(a=>a.HasFlag("fear") && Affords(b,a)) is {} fear &&
            !foe.Profile.Has(MobSpecial.FearImmune) && Use(b,fear,foe);
    }

    private IEnumerable<CombatEngine> Allies(Band band)
    {
        var all=band.Members.Where(b=>b.Up).Select(b=>b.Engine);
        return all.Concat(band.Guests.Where(g=>g.IsAlive).Select(EngineOf).OfType<CombatEngine>());
    }

    private static float Between(CombatEngine a,CombatEngine b)=>new Vector3(a.PlayerX,a.PlayerY,a.PlayerZ).DistanceTo(new(b.PlayerX,b.PlayerY,b.PlayerZ));

    private bool CurePoison(TestPlayer b,Band band)
    {
        if(b.Abilities.LastOrDefault(a=>a.IsSpell && a.TargetType==AbilityTarget.SingleAlly && a.Spell?.Effects.Any(e=>e.Kind==36 && e.Base<0)==true && Affords(b,a)) is not {} cure) return false;
        static bool Sick(CombatEngine e)=>e.Player.ActiveEffects.Any(x=>x.PoisonCounters>0 && x.RemainingSeconds>5f);
        return Allies(band).Where(e=>Sick(e) && Between(e,b.Engine)<CombatEngine.ReachOf(cure) && !band.Members.Any(o=>o!=b && o.Engine.CastAlly==e && o.Engine.ActiveCast?.Name==cure.Name))
            .MinBy(e=>(float)e.Player.Hp/e.Player.MaxHp) is {} sick && b.Engine.TryCast(cure.Id,sick);
    }

    private bool Heal(TestPlayer b,Band band)
    {
        var heals=b.Abilities.Where(a=>Heals(a) && a.TargetType==AbilityTarget.SingleAlly && Affords(b,a)).OrderBy(a=>a.HealAt(b.State.Level)).ToList();
        if(heals.Count==0) return false;
        bool healer=IsHealer(b.Class),alone=!band.Members.Any(o=>o!=b && o.Up && IsHealer(o.Class));
        CombatEngine? worst=null;
        float lowest=1f,missing=0f;
        foreach(var ally in Allies(band))
        {
            if(ally!=b.Engine && Between(ally,b.Engine)>CombatEngine.SongRangeMeters-1f) continue;
            // Count what is already on its way, so that a raid's healers spread out.
            float coming=SlownessForTest>1f ? 0f : band.Members.Where(o=>o!=b && o.Engine.CastAlly==ally).Sum(o=>o.Engine.ActiveCast is {} cast ? HealFor(o,cast,ally.Player) : 0f);
            float hp=(ally.Player.Hp+coming)/ally.Player.MaxHp;
            bool tanking=band.Foes.Any(m=>(m.Holder??Combat)==ally);
            float limit=!band.Fighting ? .85f : healer ? tanking?.75f:.6f : alone?.55f:.35f;
            if(hp>=limit || hp-(tanking?.15f:0f)>=lowest) continue;
            lowest=hp-(tanking?.15f:0f);
            worst=ally;
            missing=ally.Player.MaxHp-ally.Player.Hp-coming;
        }
        if(worst!=null)
        {
            var heal=heals.LastOrDefault(a=>HealFor(b,a,worst.Player)<=missing)??heals[0];
            return worst==b.Engine ? b.Engine.TryCast(heal.Id,b.Engine) : b.Engine.TryCast(heal.Id,worst);
        }
        if(!band.Fighting) return false;
        // A slow heal for whoever takes the blows.
        var slow=b.Abilities.LastOrDefault(a=>a.IsSpell && a.TargetType==AbilityTarget.SingleAlly && a.HpPerTick>0 && a.Spell?.IsLifetap!=true && Affords(b,a,.4f));
        var tank=slow==null ? null : Allies(band).FirstOrDefault(e=>band.Foes.Any(m=>(m.Holder??Combat)==e) && e.Player.Hp<e.Player.MaxHp*.95f && !Buffed(b,e.Player,slow) && !CombatEngine.Overpowers(slow,e.Player.Level) && Between(e,b.Engine)<CombatEngine.ReachOf(slow));
        return tank!=null && b.Engine.TryCast(slow!.Id,tank);
    }

    /// <summary>Tanks take what has turned on somebody else. The first one looks after the focus, the others after the rest.</summary>
    private bool Hold(TestPlayer b,Band band)
    {
        if(!IsTank(b.Class)) return false;
        bool Loose(CombatMob m)
        {
            if(m.IsMezzed || m.IsCharmed || m.Holder==b.Engine) return false;
            var cls=(m.Holder??Combat).Player.Class;
            return !IsTank(cls);
        }
        var stray=(band.Tank==b && band.Focus is {} focus && Loose(focus) ? focus : null) ?? band.Foes.Where(Loose).MinBy(m=>Away(b,m));
        if(stray==null) return false;
        if(b.Abilities.FirstOrDefault(a=>a.HasFlag("taunt") && Affords(b,a)) is {} taunt && Away(b,stray)<CombatEngine.ReachOf(taunt)) Use(b,taunt,stray);
        else if(band.Tank!=b) b.Engine.SetTarget(stray);
        return false;
    }

    /// <summary>Everything but the focus is put to sleep, or rooted where nobody can do that.</summary>
    private bool Subdue(TestPlayer b,Band band)
    {
        if(band.Focus==null || band.Foes.Count<2) return false;
        bool Taken(CombatMob m)=>band.Members.Any(o=>o!=b && o.Engine.Target==m && o.Engine.ActiveCast is {} cast && Controls(cast));
        bool Held(CombatMob m)=>m.Effects.Any(e=>(e.IsMez || e.IsRoot || e.IsCharm || e.IsStun) && e.RemainingSeconds>3f);
        // Another tank already has it.
        bool Tanked(CombatMob m)=>m.Holder!=null && m.Holder!=band.Tank?.Engine && IsTank(m.Holder.Player.Class);
        var adds=band.Foes.Where(m=>m!=band.Focus && !Held(m) && !Taken(m) && !Tanked(m) && m.Raid==null && Away(b,m)<CombatEngine.SongRangeMeters).ToList();
        if(adds.Count==0) return false;
        bool sleepers=band.Members.Any(o=>o!=b && o.Up && o.Abilities.Any(a=>Sleeps(a) && a.TargetType==AbilityTarget.SingleEnemy));
        foreach(var add in adds.OrderByDescending(m=>m.Holder!=null && !IsTank(m.Holder.Player.Class)))
        {
            var spell=b.Abilities.Where(a=>a.TargetType==AbilityTarget.SingleEnemy && WorksOn(a,add) && !Blast(a) && Affords(b,a) &&
                    (Sleeps(a) && !add.Profile.Has(MobSpecial.MezImmune) || a.HasFlag("root") && !sleepers && !add.Profile.Has(MobSpecial.SnareImmune) ||
                     Charms(a) && adds.Count>1 && !add.Profile.Has(MobSpecial.CharmImmune)))
                .OrderByDescending(Sleeps).ThenByDescending(a=>a.Level).FirstOrDefault();
            if(spell!=null && Use(b,spell,add)) return true;
        }
        return false;
    }

    /// <summary>Fighters take bane weapons against a creature that nothing else hurts, and their own again afterwards.</summary>
    private static void ChooseWeapons(TestPlayer b,CombatMob? foe)
    {
        if(b.Gear==GearTier.Starter || !SummonGear.Fights(b.Class)) return;
        string needs=foe!=null && foe.Profile.Has(MobSpecial.BaneOnly) ? foe.DefId : "";
        if(needs==b.ArmedFor) return;
        b.ArmedFor=needs;
        if(b.Laid is {} usual)
        {
            b.State.Unequip(EquipSlot.OffHand);
            if(usual.Main!=null) b.State.Equip(usual.Main,EquipSlot.MainHand);
            if(usual.Off!=null) b.State.Equip(usual.Off,EquipSlot.OffHand);
            b.Laid=null;
        }
        if(needs=="") return;
        var held=(b.State.GetEquippedItem(EquipSlot.MainHand)?.Id,b.State.GetEquippedItem(EquipSlot.OffHand)?.Id);
        if(SummonGear.ArmAgainst(b.State,foe!)) b.Laid=held;
    }

    private void Attack(TestPlayer b,Band band,CombatMob foe)
    {
        var engine=b.Engine;
        if(IsTank(b.Class) && band.Tank!=b && engine.Target is {IsAlive:true,Aggroed:true,IsMezzed:false} own && own.Holder==engine) foe=own;
        if((IsTank((foe.Holder??Combat).Player.Class) || band.FightTime>5f) && DrainsHealer(b,foe)) return;
        if(band.Dragon>=0 && WaitsForOther(band,foe))
        {
            if(engine.IsAutoAttacking) engine.StopAutoAttack();
            if(engine.Pet is {IsAlive:true}) engine.CommandPetFollow();
            return;
        }
        ChooseWeapons(b,foe);
        float away=Away(b,foe);
        bool mine=foe.Holder==engine,tanked=IsTank((foe.Holder??Combat).Player.Class);
        // Give the tank a moment to get hold of it.
        if(!IsTank(b.Class) && !mine && !tanked && band.Tank!=null && IsTank(band.Tank.Class) && band.FightTime<3f) return;
        if(engine.Target!=foe) engine.SetTarget(foe);
        if(engine.Pet is {IsAlive:true} pet && pet.Target!=foe) engine.CommandPetAttack(foe);
        if((SummonGear.Fights(b.Class) || mine && away<=CombatEngine.MeleeRange(foe)) && !engine.IsAutoAttacking) engine.StartAutoAttack();
        if(away<=CombatEngine.MeleeRange(foe) && SummonGear.Fights(b.Class))
            foreach(var a in b.Abilities.Where(a=>a.Kind==AbilityKind.Ability && a.TargetType==AbilityTarget.SingleEnemy && !a.HasFlag("taunt") && !a.HasFlag("utility") && Affords(b,a))
                .OrderByDescending(a=>CombatEngine.StrikeWorth(a,foe)))
                if(foe.IsAlive) Use(b,a,foe);
        if(!foe.IsAlive || Content.FindNpc(foe.DefId) is {} npc && !HasLineOfSight(npc,At(b.Actor))) return;

        // A bard keeps a runner from getting away.
        if(foe.Fleeing && !foe.Effects.Any(e=>e.IsSnare) && !engine.IsSongCasting && b.Abilities.LastOrDefault(a=>a.IsSong && a.TargetType==AbilityTarget.SingleEnemy && a.HasFlag("snare")) is {} chain && Use(b,chain,foe)) return;

        float left=(float)foe.Hp/Math.Max(1,foe.MaxHp),mana=b.State.MaxMana==0 ? 0f : (float)b.State.Mana/b.State.MaxMana;
        // Too much too soon turns it on the caster.
        float held=foe.Threat.GetValueOrDefault(foe.Holder??Combat);
        if(!mine && tanked && held>0f && foe.Threat.GetValueOrDefault(engine)>held*.85f) return;
        float keep=IsHealer(b.Class) && !band.Solo ? .5f : .1f;
        var spells=b.Abilities.Where(a=>a.IsSpell && a.TargetsEnemy && WorksOn(a,foe) && Affords(b,a,keep)).ToList();
        bool Area(AbilityDef a)=>a.TargetType==AbilityTarget.PBAE || Blast(a);
        // Where an area spell would fall there have to be several enemies, and nobody asleep.
        bool Pays(AbilityDef a)
        {
            float reach=a.Spell?.AreaMeters??CombatEngine.PbaERadiusMeters;
            var near=band.Foes.Where(m=>(Blast(a) ? m.DistanceTo(foe.X,foe.Y,foe.Z) : Away(b,m))<=reach).ToList();
            return near.Count>=3 && !near.Any(m=>m.IsMezzed)
                && !_combatMobs.Values.Any(m=>m.IsAlive && !m.Aggroed && (Blast(a) ? m.DistanceTo(foe.X,foe.Y,foe.Z) : Away(b,m))<=reach && Content.FindNpc(m.DefId)?.Def.IsPeacefulGuard==true);
        }
        int level=b.State.Level;
        AbilityDef? pick=
            // Weaken it, stop its spells and keep it from running.
            spells.Where(a=>!Area(a) && Weakens(a,foe) && !Weakened(foe,a)).OrderByDescending(a=>a.SlowPct>0f).ThenByDescending(a=>a.Level).FirstOrDefault() ??
            (foe.Casting!=null ? spells.LastOrDefault(a=>!Area(a) && a.HasFlag("stun") && !foe.ShrugsOffStuns) : null) ??
            (left<.35f && !foe.Profile.Has(MobSpecial.SnareImmune) && !foe.Effects.Any(e=>e.IsSnare || e.IsRoot) ? spells.LastOrDefault(a=>!Area(a) && a.HasFlag("snare") && !a.HasFlag("root")) : null) ??
            (left>.3f ? spells.Where(a=>!Area(a) && a.HpPerTick<0 && !Controls(a)).OrderBy(a=>a.HpPerTick).Take(4).FirstOrDefault(a=>!Has(foe,a)) : null) ??
            spells.LastOrDefault(a=>Area(a) && a.DamageMax>0f && Pays(a));
        if(pick==null)
        {
            var strikes=spells.Where(a=>!Area(a) && a.DamageMax>0f && !Controls(a)).ToList();
            bool drain=b.State.Hp<b.State.MaxHp*.7f && strikes.Any(a=>a.HealMax>0f);
            if(drain) strikes.RemoveAll(a=>a.HealMax<=0f);
            // The three strongest in turn, for fire and cold are not resisted alike.
            var best=strikes.OrderByDescending(a=>a.DamageAt(level)).Take(3).ToArray();
            if(best.Length>0 && (mana>.3f || left<.4f || band.Solo)) pick=best[_botRandom.Next(best.Length)];
        }
        if(pick!=null) Use(b,pick,foe);
    }

    /// <summary>A slow, or a loss of armor or resistance. Only a strong enemy is worth the last one.</summary>
    private static bool Weakens(AbilityDef a,CombatMob mob)=>a.DamageMax<=0f && a.HpPerTick==0 && a.DurationSeconds>0f && !Controls(a) && !a.HasFlag("snare") &&
        (a.SlowPct>0f ? !mob.Profile.Has(MobSpecial.SlowImmune) : a.AcModifier<0 || a.ResistModifiers.Values.Any(v=>v<0) && mob.MaxHp>5000);

    /// <summary>The mob already has this spell or a stronger one of the same kind.</summary>
    private static bool Weakened(CombatMob mob,AbilityDef a)=>mob.Effects.Any(e=>e.Id==a.Id || a.SlowPct>0f ? e.Id==a.Id || !e.OnlySlowsFeet && e.SlowPct>=a.SlowPct :
        a.AcModifier<0 ? e.AcModifier<=a.AcModifier : e.ResistModifiers.Values.Sum()<=a.ResistModifiers.Values.Sum() && e.ResistModifiers.Count>0);

    // ------------------------------------------------------------------------------------------------ between fights

    private static string Kind(AbilityDef a)=>string.Join(',',a.StatModifiers.Keys.Order())+(a.AcModifier!=0?" ac":"")+(a.HastePct!=0f?" haste":"")+
        (a.ManaPerTick!=0?" mana":"")+(a.HpPerTick!=0?" hp":"")+(a.RunSpeedPct!=0f?" run":"")+string.Join(',',a.Flags);

    private static bool Wants(CharacterState s,AbilityDef a)
    {
        bool fights=SummonGear.Fights(s.Class);
        if(a.Spell!=null)
        {
            // Nobody has the mana for all that EverQuest offers, so everyone gets what their part needs.
            var l=a.LastingAt(ClassicLeveling.MaxLevel);
            bool Raises(StatId stat)=>l.StatModifiers.GetValueOrDefault(stat)>0;
            return l.MaxHpModifier>0 || l.RunSpeedPct>0f || l.ManaPerTick>0 && s.MaxMana>0 || fights && (l.HastePct>0f || l.AttackModifier>0 || Raises(StatId.Strength)) ||
                IsTank(s.Class) && (l.AcModifier>0 || l.HpPerTick>0 || l.DamageShield>0 || Raises(StatId.Stamina) || Raises(StatId.Agility)) || s.MaxMana>0 && s.ClassDef.ManaStat is {} own && Raises(own);
        }
        if(a.ManaPerTick!=0) return s.MaxMana>0;
        if(a.HastePct!=0f) return fights;
        if(a.AcModifier!=0 || a.RunSpeedPct!=0f || a.StatModifiers.ContainsKey(StatId.Stamina)) return true;
        if(a.StatModifiers.ContainsKey(StatId.Strength) || a.StatModifiers.ContainsKey(StatId.Agility) || a.StatModifiers.ContainsKey(StatId.Dexterity)) return fights;
        return !a.StatModifiers.ContainsKey(StatId.Intelligence) || s.ClassDef.ManaStat==StatId.Intelligence;
    }

    /// <summary>Buffs that make someone stronger. Disguises, resistances and what costs health are left alone.</summary>
    private static bool Worthwhile(AbilityDef a)
    {
        if(a.Spell==null) return true;
        if(a.HasFlag("utility") || a.HasFlag("dispel") || a.Spell.IsLifetap || a.Spell.DurationFormula==0) return false;
        var l=a.LastingAt(ClassicLeveling.MaxLevel);
        return l.HpPerTick>=0 && (l.HpPerTick>0 || l.ManaPerTick>0 || l.AcModifier>0 || l.MaxHpModifier>0 || l.HastePct>0f || l.RunSpeedPct>0f || l.DamageShield>0 ||
            l.AttackModifier>0 || l.StatModifiers.Any(m=>m.Value>0 && m.Key!=StatId.Charisma));
    }

    /// <summary>Whether someone has this buff, or one at least as strong in its place, for a while longer.</summary>
    private static bool Buffed(TestPlayer b,CharacterState s,AbilityDef a)=>Covered(s.ActiveEffects,a,b.State.Level);
    /// <summary>Whether a new buff would find a place, or renew one that is there.</summary>
    private static bool HasPlace(CharacterState s,AbilityDef a)=>!s.BuffsFull || s.HasEffect(a.Id);
    private static bool Covered(IEnumerable<ActiveEffect> effects,AbilityDef a,int level)
    {
        var next=a.LastingAt(level);
        return effects.Any(e=>SpellStacking.Compare(e,next)==SpellStacking.Outcome.Weaker || (e.IsPermanent || e.RemainingSeconds>Math.Min(45f,a.DurationSeconds*.25f)) &&
            (e.Id==a.Id || e.Name==a.Name || SpellStacking.Compare(next,e)==SpellStacking.Outcome.Stronger ||
             AbilityDatabase.ForEffect(e.Id) is {} have && have.ClassName==a.ClassName && Kind(have)==Kind(a) && have.Level>=a.Level));
    }

    private bool Prepare(TestPlayer b,Band band)
    {
        // Buffs leave enough for the next fight.
        float keep=IsHealer(b.Class) ? .65f : .5f;
        if(b.Engine.Pet is not {IsAlive:true} && b.Abilities.LastOrDefault(a=>a.IsPetSummon && a.PetTemplateId!=ClassSpells.PetPrefix+CombatEngine.Decoy && Affords(b,a)) is {} pet) return Use(b,pet);
        if(b.Engine.Pet is {IsAlive:true} own && b.Abilities.LastOrDefault(a=>a.TargetType==AbilityTarget.Pet && a.DurationSeconds>=60f && (a.HastePct>0f || a.AcModifier>0 || a.StatModifiers.Count>0) && Affords(b,a,keep)) is {} spur &&
            !Covered(own.Effects,spur,b.State.Level) && Use(b,spur)) return true;
        var buffs=b.Abilities.Where(a=>a.IsSpell && !a.TargetsEnemy && a.TargetType!=AbilityTarget.Pet && !a.IsPetSummon && (a.HealMax<=0f || a.Spell!=null) &&
                a.DurationSeconds>=(a.Spell==null ? 60f : 300f) && !a.HasFlag("feign") && Worthwhile(a))
            .GroupBy(Kind).Select(g=>g.MaxBy(a=>a.Level)!).Where(a=>Affords(b,a,keep))
            // What brings mana back comes first, and what runs out soon comes last.
            .OrderByDescending(a=>a.ManaPerTick>0).ThenByDescending(a=>a.LastingAt(b.State.Level).MaxHpModifier>0).ThenByDescending(a=>a.HastePct>0f).ThenByDescending(a=>a.DurationSeconds).ToList();
        // The own group first, then the rest of the raid.
        var group=Parties.Of(b.State);
        var allies=Allies(band).OrderBy(e=>e!=Combat).ThenBy(e=>e!=b.Engine).ThenBy(e=>group==null || !group.Members.Contains(e.Player)).ToList();
        if(ResistFor(b,band,allies,group)) return true;
        foreach(var buff in buffs)
        {
            if(buff.TargetType==AbilityTarget.Self) { if(Wants(b.State,buff) && !Buffed(b,b.State,buff) && HasPlace(b.State,buff)) return Use(b,buff); continue; }
            if(allies.FirstOrDefault(e=>Between(e,b.Engine)<CombatEngine.ReachOf(buff) && Wants(e.Player,buff) && !Buffed(b,e.Player,buff) && HasPlace(e.Player,buff) && !CombatEngine.Overpowers(buff,e.Player.Level) &&
                (buff.TargetType!=AbilityTarget.Group || e==b.Engine || group!=null && group.Members.Contains(e.Player)) &&
                !band.Members.Any(o=>o!=b && o.Engine.CastAlly==e && o.Engine.ActiveCast?.Name==buff.Name)) is {} ally) return b.Engine.TryCast(buff.Id,ally);
        }
        return false;
    }

    /// <summary>
    /// A raid that knows its boss protects itself against what he casts: magic for a dragon's roar, fire or cold for his breath.
    /// One that is new to him has not found out yet.
    /// </summary>
    private ResistType[] DangersFor(Band band)
    {
        if(!band.Raid || SlownessForTest>1f) return [];
        if(_botClock-band.DangersAt<10) return band.Dangers;
        band.DangersAt=_botClock;
        var boss=ExpectedForTest!=0 ? MobClassDatabase.Find(ExpectedForTest,RaidTuning.Find(ExpectedForTest)?.Zone??"",RaidTuning.Find(ExpectedForTest)?.Name??"",60) : null;
        var rules=RaidMobs.Find(ExpectedForTest);
        if(ExpectedForTest==0)
        {
            var near=Content.Npcs.Where(n=>n.IsAlive && n.Def.IsRaidBoss && _combatMobs.ContainsKey(n.Id)).Select(n=>(Npc:n,Away:At(n).DistanceTo(band.Camp))).Where(n=>n.Away<200f).OrderBy(n=>n.Away).FirstOrDefault().Npc;
            if(near!=null) (boss,rules)=(_combatMobs[near.Id].Profile,_combatMobs[near.Id].Raid);
        }
        return band.Dangers=boss==null ? [] : DangersOf(boss,rules);
    }

    internal static ResistType[] DangersOf(MobProfile boss,RaidRules? rules)
    {
        // Whatever holds everybody is the worst, the more the oftener it comes. Protection does little against a spell that hardly anybody resists.
        static float Weight(MobSpell s,float recast,int adjust)=>(s.AreaMeters<=0f ? 1f : s.Has(21,22,23) ? 12f : 3f)*36f/Math.Clamp(recast,6f,60f)*(adjust<=-100 ? .25f : 1f);
        var spells=boss.Spells.Entries.Concat(rules?.Spells??[]).Where(e=>e.MinLevel<=boss.Level && e.MaxLevel>=boss.Level).Select(e=>(e.Spell,Weight:Weight(e.Spell,e.Recast>0 ? e.Recast : e.Spell.RecastSeconds,e.Spell.ResistAdjust+e.ResistAdjust)));
        if(boss.Spells.Proc is {} proc) spells=spells.Append((proc,Weight(proc,proc.RecastSeconds,proc.ResistAdjust)));
        return [..spells.Where(s=>!s.Spell.IsBeneficial && s.Spell.Resist is ResistType.Magic or ResistType.Fire or ResistType.Cold or ResistType.Poison or ResistType.Disease)
            .GroupBy(s=>s.Spell.Resist).OrderByDescending(g=>g.Sum(s=>s.Weight)).Select(g=>g.Key)];
    }

    internal string DangersForTest=>string.Join(" | ",_bands.Select(d=>string.Join(",",d.Dangers)+": "+string.Join("; ",d.Members.SelectMany(m=>m.State.ActiveEffects.Where(e=>e.ResistModifiers.Any(r=>r.Value>0) && e.DurationSeconds>60).Select(e=>e.Name)).GroupBy(n=>n).Select(g=>g.Key+" "+g.Count()))));

    /// <summary>The strongest protection of this caster for whoever has less.</summary>
    private bool ResistFor(TestPlayer b,Band band,List<CombatEngine> allies,Party? group)
    {
        foreach(var type in DangersFor(band))
        {
            string code=CombatEngine.ResistCode(type);
            int Worth(AbilityDef a)=>a.LastingAt(b.State.Level) is var l && l.HpPerTick>=0 ? l.ResistModifiers.GetValueOrDefault(code) : 0;
            var best=b.Abilities.Where(a=>a.IsSpell && a.TargetType is AbilityTarget.SingleAlly or AbilityTarget.Group && a.DurationSeconds>=300f && Worth(a)>0 && Affords(b,a,.3f))
                .MaxBy(a=>(a.TargetType==AbilityTarget.Group ? 1.25f : 1f)*Worth(a));
            if(best==null) continue;
            var next=best.LastingAt(b.State.Level);
            bool Has(ActiveEffect e)=>SpellStacking.Compare(e,next)==SpellStacking.Outcome.Weaker || e.ResistModifiers.GetValueOrDefault(code)>=Worth(best)*.8f && (e.IsPermanent || e.RemainingSeconds>60f);
            if(allies.FirstOrDefault(e=>Between(e,b.Engine)<CombatEngine.ReachOf(best) && !e.Player.ActiveEffects.Any(Has) && HasPlace(e.Player,best) && !CombatEngine.Overpowers(best,e.Player.Level) &&
                (best.TargetType!=AbilityTarget.Group || e==b.Engine || group!=null && group.Members.Contains(e.Player)) &&
                !band.Members.Any(o=>o!=b && o.Engine.CastAlly==e && o.Engine.ActiveCast?.LastingAt(o.State.Level).ResistModifiers.GetValueOrDefault(code)>0)) is {} ally && b.Engine.TryCast(best.Id,ally)) return true;
        }
        return false;
    }

    /// <summary>One melody for battle and one for rest and travel, each from the best songs of the bard's level.</summary>
    private void Sing(TestPlayer b,bool battle)
    {
        var engine=b.Engine;
        if(engine.IsMelodyEnabled && b.SingsForBattle==battle) return;
        if(engine.IsMelodyEnabled) engine.StopSong();
        // A song sung by hand, such as a lullaby, ends first.
        else if(engine.IsSongCasting) return;
        b.SingsForBattle=battle;
        var songs=b.Abilities.Where(a=>a.IsSong && !a.HasFlag("utility") && !Controls(a)).OrderByDescending(a=>a.Level).ToList();
        AbilityDef? Best(Func<AbilityDef,bool> of)=>songs.FirstOrDefault(of);
        AbilityDef?[] list=battle
            ? [Best(a=>a.HastePct>0f),Best(a=>a.TargetType==AbilityTarget.Group && a.HpPerTick>0),
               DangersFor(b.Band).Select(t=>Best(a=>a.TargetType==AbilityTarget.Group && a.ResistModifiers.GetValueOrDefault(CombatEngine.ResistCode(t))>0)).FirstOrDefault(a=>a!=null)??Best(a=>a.TargetType==AbilityTarget.PBAE && a.HpPerTick<0),Best(a=>a.TargetType==AbilityTarget.SingleEnemy && a.DamageMax>0f),
               Best(a=>a.TargetType==AbilityTarget.SingleEnemy && a.AcModifier<0)??Best(a=>a.Id=="bard_chant_of_battle")]
            : [Best(a=>a.TargetType==AbilityTarget.Group && a.Spell?.Effects.Any(e=>e.Kind==15 && e.Base>0)==true),Best(a=>a.HpPerTick>0),Best(a=>a.RunSpeedPct>0f),Best(a=>a.ResistModifiers.Count>0),Best(a=>a.Id=="bard_chant_of_battle"),Best(a=>a.Id=="bard_jaxans_jig")];
        var set=list.OfType<AbilityDef>().Distinct().ToArray();
        for(int i=0;i<CombatEngine.MelodySlotCount;i++) engine.SetMelodySlot(i,i<set.Length?set[i].Id:null);
        if(set.Length>0) engine.ToggleMelody();
    }
}
