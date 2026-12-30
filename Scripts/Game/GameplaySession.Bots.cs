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
    /// <summary>How many a player can have.</summary>
    internal const int MostBots=PartyRoster.MostRaiders-1;
    /// <summary>A check in which the player only looks on, so that a test player has their spot in the raid.</summary>
    private bool _playerWatches;
    /// <summary>More than one player can have, because a server gives every name only once.</summary>
    internal static readonly string[] BotNames=["Kessa","Orlen","Tavin","Miriel","Jorin","Lysa","Doran","Vella","Arden","Bren","Cerys","Delia","Enid","Finn","Greta","Hale","Iris","Juno","Kira","Lorn","Mara","Nolan","Oren",
        "Alden","Bertram","Caspian","Dagan","Edric","Falk","Gavin","Hector","Ivar","Jasper","Kellan","Leoric","Magnus","Nestor","Osric","Perrin","Quill","Rowan","Soren","Torvin","Ulric","Varek","Wendel","Yorick","Zane","Aldric","Brom","Corwin","Darian","Emeric",
        "Aria","Brienne","Celia","Dara","Elowen","Fiona","Gwen","Hilda","Isolde","Jessa","Katrin","Liora","Moira","Nessa","Odette","Petra","Quinna","Rhea","Selene","Tamsin","Una","Vera","Willa","Ysolde","Zelda","Adela","Bridget","Corinna","Dahlia","Esme",
        "Alaric","Boden","Cedric","Dorian","Eamon","Fergus","Gareth","Hadrian","Isen","Joran","Kelvin","Lucan","Merrick","Norvin","Olin","Padric","Quentin","Roland","Sterling","Tobias","Uther","Viktor","Warrick","Xander","Yannick","Zoltan","Ansel","Baldric","Conrad","Duncan",
        "Alina","Briony","Calla","Delphine","Edda","Freya","Gilda","Honora","Ingrid","Jolene","Kerra","Lenora","Maeve","Noreen","Orla","Phaedra","Rowena","Sabine","Thea","Ursa","Valda","Wilma","Yvaine","Zinnia","Ardith","Beryl","Clio","Dorit","Elspeth","Fenna"];
    private static readonly string[] Banter=[
        "Anyone looking for a healer?", "Mind if I hunt here?", "How's the hunting today?",
        "I think I took a wrong turn.", "Anyone need a hand?", "I'll keep an eye out for trouble.",
        "I could use a little more mana.", "Anyone seen anything unusual?", "Nice spot for a camp.",
        "Who's pulling next?", "I should have brought another bag.", "Anyone else working on their spells?"
    ];

    private static readonly HashSet<string> Women=["Kessa","Miriel","Lysa","Vella","Cerys","Delia","Enid","Greta","Iris","Juno","Kira","Mara",
        "Aria","Brienne","Celia","Dara","Elowen","Fiona","Gwen","Hilda","Isolde","Jessa","Katrin","Liora","Moira","Nessa","Odette","Petra","Quinna","Rhea","Selene","Tamsin","Una","Vera","Willa","Ysolde","Zelda","Adela","Bridget","Corinna","Dahlia","Esme",
        "Alina","Briony","Calla","Delphine","Edda","Freya","Gilda","Honora","Ingrid","Jolene","Kerra","Lenora","Maeve","Noreen","Orla","Phaedra","Rowena","Sabine","Thea","Ursa","Valda","Wilma","Yvaine","Zinnia","Ardith","Beryl","Clio","Dorit","Elspeth","Fenna"];
    private const float ReviveSeconds=10f;
    private static string SummonHelp=>$"basic, medium or best · level 1 to {CharacterState.MaxLevel} · class names";

    // Bots are session actors only. They never enter the roster, spawn pool or world save.
    private sealed class TestPlayer(SpawnedNpc actor,CharacterState state,CombatEngine engine,GearTier gear,Vector3 home,ushort id)
    {
        /// <summary>On a server, the id that everybody else knows them by. Otherwise 0.</summary>
        public readonly ushort Id=id;
        public readonly SpawnedNpc Actor=actor;
        public readonly CharacterState State=state;
        public readonly CombatEngine Engine=engine;
        public readonly GearTier Gear=gear;
        public readonly AbilityDef[] Abilities=state.KnownAbilityIds.Select(AbilityDatabase.Get).OfType<AbilityDef>().Where(a=>!a.LendsGoodwill).ToArray();
        public readonly Pursuit Steering=new();
        public readonly World.Hover Hover=new();
        public Vector3 Home=home;
        public Vector3 Goal=home;
        public Band Band=null!;
        public int Place;
        public float Think,Talk,Roam,Revive;
        /// <summary>The spell they last heard coming, and whether they missed it.</summary>
        public MobSpell? Heard;
        public bool Asleep;
        public int LastLine=-1;
        public bool SingsForBattle;
        /// <summary>Their usual weapons, while they hold others against a creature that feels nothing else, and that creature.</summary>
        public (string? Main,string? Off)? Laid;
        public string ArmedFor="";
        public ClassId Class=>State.Class;
        public bool Up=>State.IsAlive;
        // What the server knows of them.
        public readonly Vitals Told=new();
        public Net.PlayerMove Sent;
        public bool? Standing;
    }

    /// <summary>What to summon: gear, level, and classes to put in front of the usual mix.</summary>
    private readonly record struct SummonOrder(GearTier Gear,int Level,ClassId[] Classes,int Count);

    private readonly List<TestPlayer> _bots=new();
    private readonly Random _botRandom=new();
    internal CombatEngine TankForTest=>_bots[0].Engine;
    internal IEnumerable<(SpawnedNpc Actor,CharacterState State)> TestPlayers=>_bots.Select(b=>(b.Actor,b.State));

    private static string GearName(GearTier gear)=>gear switch {GearTier.Medium=>"medium gear",GearTier.BestInSlot=>"best-in-slot gear",_=>"basic gear"};

    private SummonOrder? ReadOrder(string arg,bool counted)
    {
        var gear=GearTier.Starter;
        int count=1,level=Math.Max(6,Character.Level);
        var classes=new List<ClassId>();
        foreach(string word in arg.ToLowerInvariant().Replace("best in slot","best").Replace("shadow knight","shadowknight").Split([' ',','],StringSplitOptions.RemoveEmptyEntries))
        {
            if(int.TryParse(word,out int n))
            {
                if(counted) { count=n; counted=false; }
                else if(n>=1 && n<=CharacterState.MaxLevel) level=n;
                else return null;
                if(count<1) return null;
            }
            else if(word is "basic" or "starter") gear=GearTier.Starter;
            else if(word is "medium" or "mid") gear=GearTier.Medium;
            else if(word is "best" or "bis" or "best-in-slot" or "bestinslot") gear=GearTier.BestInSlot;
            else if(Enum.TryParse<ClassId>(ItemDatabase.NormalizeClassName(word),true,out var cls) && Enum.IsDefined(cls)) classes.Add(cls);
            else return null;
        }
        return new(gear,level,classes.ToArray(),Math.Max(count,classes.Count));
    }

    private void BotCommand(string arg)
    {
        void Info(string text)=>Say(ChatKind.System,text);
        if(arg.StartsWith("group ",StringComparison.OrdinalIgnoreCase)) { FormBotGroup(arg[6..]); return; }
        switch(arg.ToLowerInvariant())
        {
            case "list":
                if(_bandsChanged) FormBands();
                Info($"{_bots.Count} local test players in this zone.");
                foreach(var b in _bots)
                    Info($"{b.Actor.Name} · level {b.State.Level} {b.State.RaceName} {b.State.ClassName} · {GearName(b.Gear)} · {b.State.Hp}/{b.State.MaxHp} HP · {b.State.Mana}/{b.State.MaxMana} mana · {b.State.ActiveEffects.Count} buffs · {(b.Up ? b.Band.Doing : "fallen")}");
                return;
            case "clear": _following=null; ClearBots(); Info("Dismissed all local test players."); return;
            case "hold": _botsHold=true; Info("Test players stop pulling. They still defend themselves, you and their group."); return;
            case "hunt": _botsHold=false; Info("Test players hunt again."); return;
        }
        if(ReadOrder(arg,counted:true) is not {} order || order.Count>MostBots+(_playerWatches ? 1 : 0)-_bots.Count)
        {
            Info($"Use /bot [count] [{SummonHelp}], /bot list, /bot hold, /bot hunt or /bot clear. Up to {MostBots} local test players.");
            return;
        }
        if(WhyNoBots(order.Count) is {} full) { Info(full); return; }
        var classes=order.Classes.Concat(Enumerable.Range(0,order.Count).SelectMany(_=>Shuffled(OpenClasses()))).Take(order.Count).ToArray();
        SummonBots(order,classes,()=>Info("Test players hunt within 60 m. Their kills affect the zone. Use /bot clear to dismiss them."));
    }

    private static ClassId[] OpenClasses()=>Enum.GetValues<ClassId>().Where(c=>Expansions.Has(ClassicCharacterData.Era(c))).ToArray();
    private T[] Shuffled<T>(T[] all) { _botRandom.Shuffle(all); return all; }
    private T Any<T>(params T[] choices)=>choices[_botRandom.Next(choices.Length)];

    private void ClearBots()
    {
        if(_bots.Any(b=>b.Actor==Target)) SelectTarget(null);
        Parties.Quiet=true;
        foreach(var b in _bots)
        {
            b.Engine.Retire();
            // On a server they leave their group there.
            if(Online==null && (Parties.Of(b.State)!=null || Parties.InRaid(b.State))) Parties.Leave(b.State);
            Actors.RemoveTestPlayer(b.Actor.Id);
        }
        Parties.Quiet=false;
        if(_bots.Count>0 || _botsAsked!=null) Online?.Tell(Net.Msg.BotClear,_=>{});
        _botsAsked=null;
        _bots.Clear();
        _bandsChanged=true;
        CheckInvitation();
    }

    /// <param name="then">What to do when they are here. On a server that takes a moment.</param>
    /// <param name="guild">In a private world: all of the player's test guild comes first.</param>
    private void SummonBots(SummonOrder order,IReadOnlyList<ClassId> classes,Action then,bool guild=false)
    {
        if(Online==null) { if(BringBots(order,classes,null,guild)) then(); return; }
        if(!_zoneKnown || IsShared && !HasCreatures) { Say(ChatKind.System,"The zone is still waking up. Try again in a moment."); return; }
        if(BotHome() is not {} here || !float.IsFinite(here.Y)) { Say(ChatKind.System,NoGround); return; }
        // The server gives each an id and a name that nobody else there has.
        AskForBots(classes.Count,granted=>{ if(BringBots(order,classes,granted)) then(); });
    }

    private const string NoGround="Stand near solid ground to summon test players.";
    /// <summary>Where they arrive. Without ground near the player, the height is not a number.</summary>
    private Vector3? BotHome()
    {
        if(_world.Player is not {} player) return null;
        var home=player.GlobalPosition;
        // Aboard a ship the deck will do.
        if(Ferries?.Carrier==null) home.Y=_world.ClosestFloor(home.X,home.Z,home.Y,IsWet(home)?40:4,float.NaN);
        return home;
    }

    private bool BringBots(SummonOrder order,IReadOnlyList<ClassId> classes,IReadOnlyList<(ushort Id,string Name)>? granted,bool guild=false)
    {
        if(BotHome() is not {} home) return false;
        if(!float.IsFinite(home.Y)) { Say(ChatKind.System,NoGround); return false; }
        if(granted!=null) for(int i=0;i<classes.Count;i++) SpawnBot(home,classes[i],order.Gear,order.Level,granted[i]);
        else foreach(var (name,cls) in ChooseBots(classes,guild)) SpawnBot(home,cls,order.Gear,order.Level,(0,name),_hall?.TestMembers.Any(m=>m.Name==name)==true);
        if(granted!=null) AnnounceBots(granted.Count);
        _bandsChanged=true;
        return true;
    }

    /// <param name="known">They come more than once, so they have the same race each time.</param>
    private void SpawnBot(Vector3 home,ClassId cls,GearTier gear,int level,(ushort Id,string Name) who,bool known=false)
    {
        string name=who.Name;
        var def=ClassicCharacterData.GetClass(cls);
        var races=def.PlayableRaces.Where(r=>Expansions.Has(ClassicCharacterData.Era(r,cls))).DefaultIfEmpty(def.PlayableRaces[0]).ToArray();
        var race=known ? races[name.Sum(c=>c)%races.Length] : Any(races);
        var draft=new CharacterDraft {Name=name,Race=race,Class=cls,Gender=Women.Contains(name)?GenderId.Female:GenderId.Male,
            Deity=CharacterCreationRules.GetAvailableDeities(race,cls)[0]};
        draft.SetBonus(SummonGear.Fights(cls)?StatId.Stamina:def.ManaStat??StatId.Stamina,CharacterCreationRules.BonusAttributePoints);
        SpawnBot(home,draft,gear,level,who.Id);
    }

    /// <summary>For the balance check: test players have only the gear, the skill and the spells of a new character.</summary>
    internal static bool NewcomersForTest;
    private static void MakeNewcomer(CharacterState state)
    {
        StartingGear.Dress(state);
        foreach(string id in state.KnownAbilityIds.ToArray())
            if(AbilityDatabase.Get(id) is {HasVendorScroll:true,IsAutoGranted:false}) state.RemoveAbility(id);
        foreach(string skill in state.Skills.Keys.ToArray()) state.SetSkill(skill,0);
        Training.Begin(state);
    }

    private CharacterState SpawnBot(Vector3 home,CharacterDraft draft,GearTier gear,int level,ushort id)
    {
        int index=_bots.Count;
        var (cls,race)=(draft.Class,draft.Race);
        var state=new CharacterState(draft);
        state.SetLevel(level);
        SkillDatabase.SetAllSkillsToCap(state);
        SummonGear.Dress(state,gear);
        // Everything the class has by this level, scrolls from merchants included.
        foreach(var ability in AbilityDatabase.ForClass(cls.ToString()).Where(a=>a.Level<=level && a.Kind!=AbilityKind.Instrument)) state.LearnAbility(ability.Id);
        state.RestoreAll();
        var actor=new SpawnedNpc {Def=new NpcDef {Id="test_player_"+index,Name=draft.Name+" [Bot]",
            ModelCode=state.RaceDef.ModelCode(draft.Gender),HeightFeet=ClassicHeights.GetHeightFeet(race),Level=level,MaxHp=state.MaxHp},
            CurrentHp=state.Hp,IsPlayer=true,Gear=Player.WornGear.Of(state),Light=ItemLight.Of(state)};
        Place(actor,home);
        var engine=new CombatEngine(state,Combat);
        if(NewcomersForTest) MakeNewcomer(state); // The engine gives skill to whoever has none.
        var bot=new TestPlayer(actor,state,engine,gear,home,id);
        if(id!=0) engine.Far=new FarFights(this,id);
        var entry=home+Vector3.Right.Rotated(Vector3.Up,index*2.4f)*2;
        for(int i=0;i<4;i++) StepToward(actor,bot.Steering,At(actor),entry,.4f);
        KeepAboard(actor,index);
        Actors.SpawnActor(actor);
        _bots.Add(bot);
        WireBot(bot);
        BotChat(bot);
        return state;
    }

    private void WireBot(TestPlayer bot)
    {
        var (engine,actor)=(bot.Engine,bot.Actor);
        WireMobActions(engine);
        WirePets(engine);
        engine.Group=()=>GroupOf(bot.State);
        engine.PlayerSwung+=_=>Play(bot,AvatarAnimState.Attack);
        engine.DamageReceived+=(_,_)=>Play(bot,AvatarAnimState.Damage);
        engine.VisualEffect+=(spell,mob,cast)=>{
            if(cast && spell.Kind!=AbilityKind.Ability) Play(bot,AvatarAnimState.Cast);
            if(mob==null && !cast && engine.HelpsAnother(spell)) return;
            Feedback.Play(spell,mob??Stand(bot),cast);
            if(!cast && bot.Id!=0) TellLanding(bot.Id,spell,mob);
        };
        engine.AreaStruck+=(ability,meters,again)=>{
            Feedback.ShowReach(actor.Id,ability,At(actor),meters,again);
            if(bot.Id!=0) TellReach(bot.Id,ability,meters,again);
        };
        engine.AllyReached+=ShowAlly;
        engine.AllyReached+=(ability,friend)=>{ if(bot.Id!=0) TellHelp(bot.Id,ability,friend); };
        engine.AbilityCast+=ability=>{
            if(ability.IsAttack || ability.IsShot) Play(bot,ability.IsShot?AvatarAnimState.Ranged:AvatarAnimState.Attack);
            if(Notable(bot,null)) Nearby(actor,ChatKind.Combat,$"{actor.Name} {(ability.IsSong?"sings":ability.IsSpell?"casts":"uses")} {ability.Name}."); };
        engine.WorldTouched+=touch=>TouchWorld(bot,touch);
        engine.RaidShout+=ShowRaidShout;
        engine.MobPushed+=PushBack;
        WireBotGear(bot);
        engine.PlayerSummoned+=mob=>Place(actor,new Vector3(mob.X,mob.Y,mob.Z));
        engine.PlayerThrown+=(mob,outward,_)=>{
            var at=At(actor);
            var away=new Vector3(at.X-mob.X,0,at.Z-mob.Z);
            away=away.LengthSquared()<.01f ? Vector3.Forward : away.Normalized();
            for(int i=0;i<Math.Min(20,(int)outward);i++) StepToward(actor,bot.Steering,At(actor),At(actor)+away*2,1);
        };
    }

    private void Play(TestPlayer bot,AvatarAnimState state)
    {
        Actors.PlayOneShot(bot.Actor.Id,state);
        if(bot.Id!=0) TellFor(bot.Id,Net.Msg.Gesture,w=>w.Write((byte)state));
    }

    /// <summary>A stand-in for effects that play on a test player.</summary>
    private static CombatMob Stand(TestPlayer bot)=>new() {DefId=bot.Actor.Id,Position=bot.Actor.WorldPosition,Yaw=bot.Actor.Yaw};

    /// <summary>A raid says far too much. From one, the player reads about their own group and their own target.</summary>
    private bool Notable(TestPlayer bot,CombatMob? mob)
        =>!Parties.InRaid(bot.State) || Parties.Own!=null && Parties.Of(bot.State)==Parties.Own || mob!=null && mob.DefId==Target?.Id;

    private void ShowOtherHit(CombatEngine engine,CombatMob mob,int amount,string source)
    {
        if(_bots.FirstOrDefault(b=>b.Engine==engine) is not {} bot) return;
        if(mob.IsAlive) Actors.PlayOneShot(mob.DefId,AvatarAnimState.Damage);
        if(!Notable(bot,mob) || !Combat.InTextRange(mob)) return;
        Feedback.Float(mob,"Damage",-amount);
        Say(ChatKind.Combat,CombatEngine.DamageLine(CombatEngine.Of(bot.Actor.Name,source),amount,mob.Name));
    }

    private void ShowAlly(AbilityDef spell,CombatEngine friend)
    {
        if(friend==Combat) Feedback.Play(spell,null,false);
        else if(_bots.FirstOrDefault(b=>b.Engine==friend) is {} bot) Feedback.Play(spell,Stand(bot),false);
        else if(_peers.Values.FirstOrDefault(p=>p.Engine==friend) is {} peer)
            Feedback.Play(spell,new() {DefId=peer.Actor.Id,Position=peer.Actor.WorldPosition,Yaw=peer.Actor.Yaw},false);
    }

    private void Announce(SpawnedNpc npc,CombatMob mob,string text)
    {
        if(mob.Holder==null) ShowMessage(text);
        else Nearby(npc,ChatKind.Combat,text);
    }

    internal CombatEngine? EngineOf(CharacterState member)=>member==Character ? Combat : _bots.FirstOrDefault(b=>b.State==member)?.Engine??FriendOf(member);
    private CombatEngine? FriendOf(CharacterState person)
    {
        foreach(var (id,peer) in _peers) if(_persons.GetValueOrDefault(id)==person) return FriendOf(id,peer);
        return null;
    }
    private IEnumerable<CombatEngine> GroupOf(CharacterState member)=>Parties.Of(member)?.Members.Select(EngineOf).OfType<CombatEngine>()??[];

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
}
