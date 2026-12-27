using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck;

public partial class GameplaySession
{
    private const float BotRadius=60f;
    private static readonly string[] BotNames=["Kessa","Orlen","Tavin","Miriel","Jorin","Lysa","Doran","Vella","Arden","Bren","Cerys","Delia","Enid","Finn","Greta","Hale","Iris","Juno","Kira","Lorn","Mara","Nolan","Oren"];
    private static readonly string[] Banter=[
        "Anyone looking for a healer?", "Mind if I hunt here?", "How's the hunting today?",
        "I think I took a wrong turn.", "Anyone need a hand?", "I'll keep an eye out for trouble.",
        "I could use a little more mana.", "Anyone seen anything unusual?", "Nice spot for a camp.",
        "Who's pulling next?", "I should have brought another bag.", "Anyone else working on their spells?"
    ];

    // Bots are session actors only. They never enter the roster, spawn pool or world save.
    private sealed class TestPlayer(SpawnedNpc actor,CharacterState state,Vector3 home)
    {
        public readonly SpawnedNpc Actor=actor;
        public readonly CharacterState State=state;
        public readonly CombatEngine Engine=new(state);
        public readonly Vector3 Home=home;
        public readonly Pursuit Steering=new();
        public Vector3 Goal=home;
        public SpawnedNpc? Enemy;
        public CombatMob? Live,Opponent;
        public float Think,Talk,Roam,Spell,Revive,Hunt;
        public int LastLine=-1;
    }
    private readonly List<TestPlayer> _bots=new();
    private readonly Random _botRandom=new();
    internal IEnumerable<(SpawnedNpc Actor,CharacterState State)> TestPlayers=>_bots.Select(b=>(b.Actor,b.State));

    private void BotCommand(string arg)
    {
        void Info(string text)=>Say(ChatKind.System,text);
        if(arg.StartsWith("group ",StringComparison.OrdinalIgnoreCase)) { FormBotGroup(arg[6..]); return; }
        switch(arg.ToLowerInvariant())
        {
            case "list":
                Info($"{_bots.Count} local test players in this zone.");
                foreach(var b in _bots)
                    Info($"{b.Actor.Name} · level {b.State.Level} Cleric · {b.State.Hp}/{b.State.MaxHp} HP · {b.State.Mana}/{b.State.MaxMana} mana · {b.State.ActiveEffects.Count} buffs · {b.Enemy?.Name??(b.State.IsAlive?"roaming":"reviving")}");
                return;
            case "clear":
                if(_bots.Any(b=>b.Actor==Target)) SelectTarget(null,false);
                Parties.Quiet=true;
                foreach(var b in _bots) { if(Parties.Of(b.State)!=null || Parties.InRaid(b.State)) Parties.Leave(b.State); Actors.RemoveTestPlayer(b.Actor.Id); }
                Parties.Quiet=false;
                _bots.Clear();
                CheckInvitation();
                Info("Dismissed all local test players.");
                return;
        }
        if(!int.TryParse(arg==""?"1":arg,out int count) || count<1 || count>BotNames.Length-_bots.Count)
        {
            Info("Use /bot [count], /bot list or /bot clear. Up to 23 local test players.");
            return;
        }
        if(SummonBots(count)) Info("Local test players hunt within 60 m. Their kills affect the zone. Use /bot clear to dismiss them.");
    }

    private bool SummonBots(int count)
    {
        if(_world.Player is not {} player) return false;
        var home=player.GlobalPosition;
        home.Y=_world.ClosestFloor(home.X,home.Z,home.Y,4,float.NaN);
        if(!float.IsFinite(home.Y)) { Say(ChatKind.System,"Stand near solid ground to summon test players."); return false; }
        for(int i=0;i<count;i++) SpawnBot(home);
        return true;
    }

    private void SpawnBot(Vector3 home)
    {
        int index=_bots.Count;
        var draft=new CharacterDraft {Name=BotNames[index],Race=RaceId.Human,Class=ClassId.Cleric,
            Gender=index is 0 or 3 or 5 or 7 ? GenderId.Female : GenderId.Male,
            Deity=CharacterCreationRules.GetAvailableDeities(RaceId.Human,ClassId.Cleric)[0]};
        draft.SetBonus(StatId.Stamina,CharacterCreationRules.BonusAttributePoints);
        var state=new CharacterState(draft);
        state.SetLevel(Math.Max(6,Character.Level));
        state.SetEquipmentSet(GearTier.Starter);
        SkillDatabase.SetAllSkillsToCap(state);
        ProgressionHelper.LearnAutoAbilities(state);
        foreach(string spell in new[]{"cleric_minor_warding","cleric_healing","cleric_smite"}) state.LearnAbility(spell);
        state.RestoreAll();
        var actor=new SpawnedNpc {Def=new NpcDef {Id="test_player_"+index,Name=draft.Name+" [Bot]",
            ModelCode=draft.Gender==GenderId.Female?"huf":"hum",HeightFeet=6,Level=state.Level,MaxHp=state.MaxHp},
            CurrentHp=state.Hp};
        Place(actor,home);
        var bot=new TestPlayer(actor,state,home);
        var entry=home+Vector3.Right.Rotated(Vector3.Up,index*2.4f)*2;
        for(int i=0;i<4;i++) StepToward(actor,bot.Steering,At(actor),entry,.4f);
        Actors.SpawnActor(actor);
        _bots.Add(bot);
        bot.Engine.PlayerSwung+=_=>Actors.PlayOneShot(actor.Id,AvatarAnimState.Attack);
        bot.Engine.MobSwung+=_=>{if(bot.Enemy!=null) Actors.PlayOneShot(bot.Enemy.Id,AvatarAnimState.Attack);};
        bot.Engine.VisualEffect+=(spell,_,cast)=>{
            if(cast) Actors.PlayOneShot(actor.Id,AvatarAnimState.Cast);
            var subject=!cast && spell.TargetType==AbilityTarget.SingleEnemy ? bot.Live :
                new CombatMob {DefId=actor.Id,Position=actor.WorldPosition,Yaw=actor.Yaw};
            if(subject!=null) Feedback.Play(spell,subject,cast);
        };
        bot.Engine.AbilityCast+=spell=>Nearby(actor,ChatKind.Combat,$"{actor.Name} casts {spell.Name}.");
        bot.Engine.DamageDealt+=(target,amount)=>{
            if(target!=bot.Opponent || bot.Live==null || bot.Enemy==null) return;
            _botAttacker=bot.State;
            try { Combat.TestPlayerHit(bot.Live,actor.Name,amount); }
            finally { _botAttacker=null; }
            bot.Enemy.CurrentHp=bot.Live.Hp;
        };
        BotChat(bot);
    }

    private void BotChat(TestPlayer b)
    {
        int line;
        do line=_botRandom.Next(Banter.Length); while(line==b.LastLine);
        b.LastLine=line;
        if(Parties.InRaid(Character) && Parties.InRaid(b.State) && _botRandom.Next(4)==0)
            Say(ChatKind.Raid,$"[Raid] {b.Actor.Name}  {Banter[line]}");
        else if(Parties.Own!=null && Parties.Of(b.State)==Parties.Own && _botRandom.Next(3)==0)
            Say(ChatKind.Group,$"[Group] {b.Actor.Name}  {Banter[line]}");
        else Nearby(b.Actor,ChatKind.Say,$"{b.Actor.Name} says, “{Banter[line]}”");
        b.Talk=_botRandom.Next(16,46);
    }

    private void ReleaseEnemy(TestPlayer b)
    {
        if(b.Opponent!=null) b.Engine.RemoveMob(b.Opponent.Id);
        b.Engine.ClearMobs();
        b.Enemy=null;
        b.Opponent=b.Live=null;
        b.Think=1;
        b.Roam=0;
    }

    private void FindEnemy(TestPlayer b)
    {
        var at=At(b.Actor);
        foreach(var npc in Content.Npcs.Where(n=>n.IsAlive && n.Def.Kind==NpcKind.Mob && n.Def.IsAttackable &&
            !n.Def.IsRaidBoss && !n.Busy && n.Def.Level<=b.State.Level+2 && n!=Target &&
            At(n).DistanceSquaredTo(b.Home)<=BotRadius*BotRadius && Math.Abs(n.WorldY-at.Y)<5 &&
            !_bots.Any(other=>other.Enemy==n)).OrderBy(n=>At(n).DistanceSquaredTo(at)).Take(6))
        {
            if(!_combatMobs.TryGetValue(npc.Id,out var mob) || mob.Owner!=null || !mob.IsAlive || mob.Aggroed || mob.IsCharmed ||
                mob.DebugUnkillable || mob.PlayerDamage>0 || !HasLineOfSight(npc,at)) continue;
            b.Enemy=npc;
            b.Live=mob;
            b.Hunt=25;
            // Isolate swing timers and aggro so a bot's opponent never attacks the player by proxy.
            b.Opponent=new CombatMob {Id=mob.Id,DefId=mob.DefId,Name=mob.Name,Hp=mob.Hp,MaxHp=mob.MaxHp,
                Level=mob.Level,Ac=mob.Ac,Position=mob.Position,BodyRadius=mob.BodyRadius,
                DamageMin=mob.DamageMin,DamageMax=mob.DamageMax,AttackDelaySeconds=mob.AttackDelaySeconds};
            b.Engine.SetTarget(b.Opponent);
            break;
        }
    }

    internal void TickBots(float dt)
    {
        Loot.TickClaims(dt);
        foreach(var b in _bots)
        {
            if(!b.State.IsAlive)
            {
                if((b.Revive-=dt)>0) continue;
                Place(b.Actor,b.Home);
                b.State.RestoreAll();
                b.Actor.IsAlive=true;
            }
            if((b.Talk-=dt)<=0) BotChat(b);
            b.Spell-=dt;
            var at=At(b.Actor);
            var engine=b.Engine;
            if(b.Enemy!=null && (!b.Enemy.IsAlive || b.Live is not {IsAlive:true,Aggroed:false,PlayerDamage:0} ||
                b.Enemy==Target || b.Enemy.Busy || At(b.Enemy).DistanceTo(b.Home)>BotRadius || (b.Hunt-=dt)<0))
                ReleaseEnemy(b);
            if((b.Think-=dt)<=0)
            {
                b.Think=.8f;
                if(b.Enemy!=null && !HasLineOfSight(b.Enemy,at)) ReleaseEnemy(b);
                else if(b.Enemy==null && b.State.Hp>b.State.MaxHp/3) FindEnemy(b);
            }
            if(b.Opponent!=null && b.Live!=null)
            {
                b.Opponent.Position=b.Live.Position;
                b.Opponent.Hp=b.Live.Hp;
            }
            engine.SetPlayerPosition(at.X,at.Y,at.Z);
            engine.PlayerMoving=false;
            if(!engine.IsCasting && b.Spell<=0)
            {
                b.Spell=1;
                if(b.State.Hp<b.State.MaxHp*.55f) engine.TryCast("cleric_healing");
                else if(!b.State.ActiveEffects.Any(e=>e.Id=="cleric_minor_warding" || e.Name=="Minor Warding"))
                    engine.TryCast("cleric_minor_warding");
                else if(b.Enemy!=null && at.DistanceTo(At(b.Enemy))<3 && engine.TryCast("cleric_smite",b.Opponent))
                    b.Spell=6;
            }
            if(b.Enemy!=null)
            {
                b.Goal=At(b.Enemy);
                Face(b.Actor,b.Goal);
                if(!engine.IsCasting && at.DistanceTo(b.Goal)<2 && !engine.IsAutoAttacking) engine.StartAutoAttack();
            }
            else if((b.Roam-=dt)<=0 || Planar(at,b.Goal)<1)
            {
                b.Roam=5;
                b.Goal=b.Home+Vector3.Right.Rotated(Vector3.Up,_botRandom.NextSingle()*Mathf.Tau)*_botRandom.Next(5,59);
            }
            if(!engine.IsCasting && Planar(at,b.Goal)>1.25f)
            {
                var goal=b.Goal;
                goal.Y=at.Y;
                StepToward(b.Actor,b.Steering,at,goal,(b.Enemy==null?2.7f:5f)*dt);
                if(At(b.Actor).DistanceTo(b.Home)>BotRadius) { Place(b.Actor,at); b.Roam=0; }
                engine.PlayerMoving=At(b.Actor)!=at;
            }
            engine.Tick(dt);
            b.Actor.CurrentHp=b.State.Hp;
            if(!b.State.IsAlive)
            {
                ReleaseEnemy(b);
                b.Actor.IsAlive=false;
                b.Revive=10;
                Nearby(b.Actor,ChatKind.Combat,$"{b.Actor.Name} has fallen.");
            }
        }
    }
}
