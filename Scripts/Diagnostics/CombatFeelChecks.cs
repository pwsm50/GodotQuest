using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Pursuit, guards and swimming in real zones. CAMP_CHECK_FEEL_ONLY picks chase, guards, temper or swim, so they can run side by side.</summary>
internal static class CombatFeelChecks
{
    private const float Dt = 1f/30f;

    internal static bool Run(string part, GameplaySession game, WorldSession world)
    {
        var errors = new List<string>();
        void Check(bool ok, string text) { GD.Print($"FEEL {(ok ? "ok  " : "FAIL")} {text}"); if (!ok) errors.Add(text); }
        game.Character.DebugUnkillable = true;
        world.Player!.InputEnabled = false;
        if (part == "chase") Chase(game,world,Check);
        else if (part == "guards") Guards(game,world,Check);
        else if (part == "swim") Swim(game,world,Check);
        else if (part == "temper") Temper(game,world,Check);
        else throw new ArgumentException("Unknown part "+part);
        GD.Print($"FEEL {part}: {errors.Count} failures");
        return errors.Count == 0;
    }

    internal static SpawnedNpc Spawn(GameplaySession game, Vector3 at, string model, float aggro=8, bool boss=false, int hp=100000)
    {
        var npc = game.SpawnForTest(new NpcDef
        {
            Id="feel_"+Guid.NewGuid().ToString("N"), Name="a test "+model, Kind=NpcKind.Mob, IsAttackable=true, ModelCode=model,
            Level=5, HeightFeet=6, MaxHp=hp, DamageMin=1, DamageMax=2, AttackDelaySeconds=2, AggroRangeMeters=aggro, IsRaidBoss=boss,
            RespawnSeconds=float.PositiveInfinity, OffsetX=at.X-game.Content.OriginX, OffsetZ=at.Z-game.Content.OriginZ, GroundHintY=at.Y
        });
        Mob(game,npc).AttacksOnSight = true;
        return npc;
    }

    private static CombatMob Mob(GameplaySession game, SpawnedNpc npc) => game.Combat.Mobs.Single(m=>m.DefId==npc.Id);
    private static Vector3 At(SpawnedNpc npc) => new(npc.WorldX,npc.WorldY,npc.WorldZ);
    private static float Gap(SpawnedNpc npc, Vector3 p) => At(npc).DistanceTo(p);

    private static void Chase(GameplaySession game, WorldSession world, Action<bool,string> check)
    {
        var player = world.Player!;
        // Real patrol routes are known to be walkable, so the player runs along the longest one on the ground.
        var guide = game.Content.Npcs.Where(n=>n.Route?.Points.Count > 3 && n.WorldY < 12)
            .OrderByDescending(n=>n.Route!.Points.Count).First();
        var walk = new List<Vector3> { At(guide) };
        for (int i=0; i<20000 && walk.Count<400; i++)
        {
            game.Content.Tick(.1f);
            if (At(guide).DistanceTo(walk[^1]) >= .75f) walk.Add(At(guide));
        }
        player.TeleportTo(walk[4]);
        var wolf = Spawn(game,walk[0],"wol");
        var mob = Mob(game,wolf);
        game.TickForTest(1,30);
        check(mob.Aggroed,"a mob in range attacks");
        float reach = CombatEngine.MeleeRange(mob);

        float time = 0, worst = 0, ran = 0;
        var from = At(wolf);
        for (int i=5; i<walk.Count; i++)
        {
            float leg = walk[i].DistanceTo(walk[i-1]);
            player.TeleportTo(walk[i]);
            game.TickForTest(leg/5.6f,4);
            time += leg/5.6f; ran += leg;
            worst = Math.Max(worst,Gap(wolf,walk[i]));
        }
        check(mob.Aggroed && worst < reach+ran*.04f+6,$"chased {ran:F0} m in {time:F0} s, greatest gap {worst:F1} m");
        game.TickForTest(6,180);
        float held = Gap(wolf,player.GlobalPosition);
        check(held <= reach && held > reach*.4f,$"stops {held:F2} m away with {reach:F2} m reach");
        var stand = At(wolf);
        game.TickForTest(3,90);
        check(At(wolf) == stand,"stands still while the player stays in reach");

        // Straight-line speed over open ground, measured against the player's own.
        player.TeleportTo(player.GlobalPosition + new Vector3(0,400,0));
        player.TeleportTo(walk[^40]);
        var start = At(wolf);
        game.TickForTest(1,30);
        float speed = start.DistanceTo(At(wolf));
        check(speed is > 4.6f and < 5.45f,$"runs at {speed:F2} m/s against the player's {game.Character.RunSpeedMetersPerSecond:F2}");

        // The far side of the zone, with no trail in between.
        var far = At(game.Content.Npcs.Where(n=>n.WorldY<12).MaxBy(n=>At(n).DistanceTo(At(wolf)))!);
        float distance = Gap(wolf,far);
        player.TeleportTo(far);
        float limit = distance/5.376f*2.2f;
        float used = 0;
        for (; used<limit && Gap(wolf,far)>reach; used+=Dt*6) game.TickForTest(Dt*6,6);
        check(mob.Aggroed && Gap(wolf,far)<=reach,$"crossed the zone, {distance:F0} m in {used:F0} s, {Gap(wolf,far):F1} m left");

        // Up to a platform along the player's own path, then down after a jump.
        var deck = At(game.Content.Npcs.Where(n=>n.WorldY>18 && n.Def.Kind!=NpcKind.Mob).MinBy(n=>n.WorldY)!);
        float ground = world.SampleFloorNear(deck.X,deck.Z,2,12,12,float.NaN);
        var foot = new Vector3(deck.X,ground,deck.Z);
        var climber = Spawn(game,foot+new Vector3(1.5f,0,0),"orc",10);
        for (float y=ground; y<deck.Y; y+=1) { player.TeleportTo(new(deck.X,y,deck.Z)); game.DropCrumb(player.GlobalPosition); game.TickForTest(.1f,3); }
        player.TeleportTo(deck);
        game.DropCrumb(deck);
        used = 0;
        for (; used<30 && Gap(climber,deck)>reach; used+=Dt*6) game.TickForTest(Dt*6,6);
        check(Gap(climber,deck)<=reach+.1f,$"followed a {deck.Y-ground:F0} m climb in {used:F0} s, {Gap(climber,deck):F1} m left");
        var below = At(game.Content.Npcs.Where(n=>n.WorldY<deck.Y-8 && !n.Id.StartsWith("feel_")).MinBy(n=>At(n).DistanceTo(deck))!);
        player.TeleportTo(below);
        used = 0;
        for (; used<60 && Gap(climber,below)>reach; used+=Dt*6) game.TickForTest(Dt*6,6);
        check(Gap(climber,below)<=reach+.1f,$"came back down in {used:F0} s, {Gap(climber,below):F1} m left");

        // Only a raid boss goes home.
        player.TeleportTo(walk[4]);
        var boss = Spawn(game,walk[0],"orc",8,true);
        game.TickForTest(1,30);
        bool angry = Mob(game,boss).Aggroed;
        Mob(game,boss).Hp = 50;
        for (int i=5; i<220; i++) { player.TeleportTo(walk[i]); game.TickForTest(.14f,4); }
        for (int i=0; i<60; i++) game.TickForTest(1,30);
        check(angry && !Mob(game,boss).Aggroed && Gap(boss,walk[0])<.6f && Mob(game,boss).Hp==100000,$"a raid boss leashes, {Gap(boss,walk[0]):F1} m from home");
    }

    /// <summary>Who attacks on sight, who helps and who runs, plus the sounds and water names they rely on.</summary>
    private static void Temper(GameplaySession game, WorldSession world, Action<bool,string> check)
    {
        var player = world.Player!;
        int angry = game.Content.Npcs.Count(n=>n.Def.AttacksOnSight), orcs = game.Content.Npcs.Count(n=>n.Def.IsAttackable && n.Def.Name.StartsWith("orc"));
        check(angry>50 && angry==orcs,$"{angry} spawns attack on sight and all are orcs");
        var orc = game.Content.Npcs.Where(n=>n.Def.AttacksOnSight && n.WorldY<12 && n.IsAlive && n.Route==null
            && game.Content.Npcs.Count(o=>o.Def.Kind==NpcKind.Guard && Gap(o,At(n))<60)==0).First();
        Vector3 Beside(SpawnedNpc npc, float distance)
        {
            for (int a=0; a<24; a++)
            {
                var p = At(npc) + Vector3.Forward.Rotated(Vector3.Up,a*Mathf.Pi/12)*distance;
                p.Y = world.ClosestFloor(p.X,p.Z,npc.WorldY,1.5f,float.NaN);
                if (!float.IsNaN(p.Y) && game.HasLineOfSight(npc,p)) return p;
            }
            throw new InvalidOperationException("No open ground");
        }
        player.TeleportTo(Beside(orc,5));
        game.TickForTest(.5f,15);
        check(Mob(game,orc).Aggroed,"an orc attacks a level 1 player on sight");
        void Calm() { foreach (var m in game.Combat.Mobs) m.Aggroed = false; player.TeleportTo(new(0,300,0)); game.TickForTest(20,600); }
        Calm();
        game.Character.SetLevel(30);
        player.TeleportTo(Beside(orc,5));
        game.TickForTest(.5f,15);
        check(!Mob(game,orc).Aggroed,"the same orc leaves a level 30 player alone");
        game.Character.SetLevel(1);
        Calm();
        var wolf = game.Content.Npcs.First(n=>n.Def.Name=="a black wolf" && n.IsAlive && n.WorldY<12);
        player.TeleportTo(Beside(wolf,3));
        game.TickForTest(1,30);
        check(!Mob(game,wolf).Aggroed,"a wolf minds its own business");

        // Two orcs and a wolf: hurting one orc brings the other, and nobody runs while a friend fights on.
        Calm();
        var place = At(orc);
        SpawnedNpc Bystander(Vector3 at, string name)
        {
            var npc = Spawn(game,at,name=="orc" ? "orc" : "wol");
            npc.Def.Name = name=="orc" ? "orc test" : "a test wolf";
            Mob(game,npc).AttacksOnSight = false;
            return npc;
        }
        game.Content.NotifyNpcKilled(orc.Id);
        var hurt = Bystander(place,"orc");
        var friend = Bystander(Beside(hurt,4),"orc");
        var loner = Bystander(Beside(hurt,3),"wolf");
        player.TeleportTo(Beside(hurt,2));
        game.TickForTest(1,30);
        check(!Mob(game,hurt).Aggroed && !Mob(game,friend).Aggroed,"passive mobs wait");
        Mob(game,hurt).Aggroed = true;
        game.TickForTest(1.5f,45);
        check(!Mob(game,friend).Aggroed,"a mob that was not hurt does not call");
        Mob(game,hurt).PlayerDamage = 10;
        game.TickForTest(1.5f,45);
        check(Mob(game,friend).Aggroed && !Mob(game,loner).Aggroed,"a hurt orc brings the other orc, not the wolf");
        Mob(game,hurt).Hp = 15000;
        game.TickForTest(1,30);
        check(!Mob(game,hurt).Fleeing,"it stands its ground beside a friend");
        // Clear out the camp, or the next orc along answers the call.
        foreach (var other in game.Content.Npcs.Where(n=>n.Def.SocialGroup=="orc" && n!=hurt && n.IsAlive && Gap(n,At(hurt))<70).ToArray())
        {
            Mob(game,other).Hp = 0;
            game.Content.NotifyNpcKilled(other.Id);
        }
        foreach (var m in game.Combat.Mobs.Where(m=>m.DefId!=hurt.Id)) m.Aggroed = false;
        var from = At(hurt);
        bool ran = false;
        for (int i=0; i<60; i++) { game.TickForTest(.1f,3); ran |= Mob(game,hurt).Fleeing; }
        check(ran && Gap(hurt,from)>6,$"alone at 15% health it ran {Gap(hurt,from):F0} m in 6 s");
        Mob(game,hurt).Hp = 60000;
        for (int i=0; i<150; i++) game.TickForTest(.1f,3);
        check(!Mob(game,hurt).Fleeing && Gap(hurt,player.GlobalPosition)<=CombatEngine.MeleeRange(Mob(game,hurt))+.1f,"it comes back once healed");

        string[] pools = ["d_w1","t50_agua1","d_ow1","tox_w1","t75_everfrost_w1","d_halas_halaswater1","t50_water1","t50_newwat1","d_gnewwat1","t75_grnwat01","tau_gdw1","d_vkwater01","t75_vewater1"], solid = ["d_rockw2","d_btow1","d_ektow1","d_gfaydark_rockw2","d_lava001","d_underwater1","d_pawwater","d_hayplow1","d_vewater1","d_vtunderwat1","d_birdwater","d_newlav1","d_blackgoo0001"];
        check(pools.All(n=>WaterSurface.Classify(n,n.Contains("tox") ? "tox" : n.Contains("halas") ? "halas" : "everfrost")==WaterSurface.Kind.Pool)
            && solid.All(n=>WaterSurface.Classify(n,"butcher")==WaterSurface.Kind.None) && WaterSurface.Classify("t50_falls1","hole")==WaterSurface.Kind.Fall,"water is told apart from stone and lava");
        check(new[]{"d_lava001","d_lavastorm_lava001","t75_newlav1","d_hotlava01","d_lava","t50_veelava1"}.All(n=>LavaSurface.Classify(n)==LavaSurface.Kind.Pool)
            && new[]{"d_lfall01","d_hlfall01","d_lavafall1"}.All(n=>LavaSurface.Classify(n)==LavaSurface.Kind.Fall)
            && new[]{"d_lavaflo01","d_lavaceil01","d_maglava01","d_lava2","d_slava","d_lavabrick","d_lavastorm_wall1"}.All(n=>LavaSurface.Classify(n)==LavaSurface.Kind.None),"molten lava is told apart from cooled lava");
        check(new[]{"d_a12_01","t75_a12_01","d_cd_falls01","t75_cd_falls01"}.All(SludgeSurface.Classify) && !new[]{"d_cd_ceiling01","t75_newwat1","d_newlav1","d_falls1","t75_charpoop1"}.Any(SludgeSurface.Classify),"sludge is told apart from water, lava and stone");
        var sounds = new ClassicSounds(world.AssetsRoot);
        string[] basics = ["swing","punchhit","club","stab","flshhit1","flshhit2","kickhit","bashshld","waterin","waterout","watundlp","gethit1m","gethit4fb","death_m","death_fl"];
        var missing = basics.Where(n=>!sounds.Has(n)).Concat(game.Content.Npcs.Where(n=>n.Def.IsAttackable).Select(n=>n.Def.ModelCode).Distinct()
            .SelectMany(m=>new[]{"att","hit","die"}.SelectMany(a=>CombatSounds.MobSounds(m,a))).Where(n=>!sounds.Has(n))).ToArray();
        check(sounds.Count>500 && missing.Length==0 && sounds.Get("orc_hit") is { } clip && clip.GetLength()>.1,$"{sounds.Count} classic sounds, missing: {string.Join(' ',missing)}");
        GD.Print("FEEL silent models: "+string.Join(' ',game.Content.Npcs.Where(n=>n.Def.IsAttackable && CombatSounds.MobSounds(n.Def.ModelCode,"hit").Length==0).Select(n=>n.Def.ModelCode).Distinct()));
    }

    /// <summary>Finds level shallows to wade through: a spot and a direction with five metres of knee to waist deep water.</summary>
    internal static (Vector3 From, Vector3 Along) Shallows(WorldSession world)
    {
        var bounds = world.Meta.Bounds;
        var rng = new Random(11);
        bool Knee(float x, float z, out float bed)
        {
            bed = world.Map.SampleHeight(x,z,float.NaN);
            bed = float.IsNaN(bed) ? bed : world.ClosestFloor(x,z,bed-.5f,1.6f,float.NaN);
            return !float.IsNaN(bed) && world.Water!.Contains(new(x,bed+.15f,z)) && !world.Water.Contains(new(x,bed+.95f,z));
        }
        for (int i=0; i<200000; i++)
        {
            float x = Mathf.Lerp(bounds.MinX,bounds.MaxX,rng.NextSingle()), z = Mathf.Lerp(bounds.MinZ,bounds.MaxZ,rng.NextSingle());
            if (!Knee(x,z,out float bed)) continue;
            for (int a=0; a<16; a++)
            {
                var along = Vector3.Forward.Rotated(Vector3.Up,a*Mathf.Pi/8);
                float last = bed;
                bool good = true;
                for (float d=.5f; d<=5 && good; d+=.5f)
                {
                    good = Knee(x+along.X*d,z+along.Z*d,out float next) && Math.Abs(next-last)<.3f;
                    last = next;
                }
                if (good) return (new(x,bed,z),along);
            }
        }
        throw new InvalidOperationException("No shallows");
    }

    /// <summary>Finds deep open water for the player checks and pictures: the bed below and the dry point above.</summary>
    internal static (Vector3 Bed, float Surface) DeepWater(WorldSession world, Func<Vector3,float,bool>? open=null)
    {
        var bounds = world.Meta.Bounds;
        var rng = new Random(7);
        (Vector3 Bed, float Surface) best = default;
        for (int i=0; i<20000; i++)
        {
            float x = Mathf.Lerp(bounds.MinX,bounds.MaxX,rng.NextSingle()), z = Mathf.Lerp(bounds.MinZ,bounds.MaxZ,rng.NextSingle());
            float top = world.Map.SampleHeight(x,z,float.NaN), bed = world.ClosestFloor(x,z,top-20,19.5f,float.NaN);
            if (float.IsNaN(bed) || world.Water?.Contains(new(x,bed+1,z)) != true) continue;
            float y = bed+1;
            while (y<bed+60 && world.Water.Contains(new(x,y+.1f,z))) y += .1f;
            if (y-bed > best.Surface-best.Bed.Y && open?.Invoke(new(x,bed,z),y) != false) best = (new(x,bed,z),y);
        }
        return best;
    }

    private static void Guards(GameplaySession game, WorldSession world, Action<bool,string> check)
    {
        var player = world.Player!;
        // The guards at Kelethin's gate stand together. With the strength of Kunark's time one blow is enough, so that no colleague finishes the work.
        Expansions.Set(Expansions.Kunark);
        var guards = game.Content.Npcs.Where(n=>n.Def.Kind==NpcKind.Guard).ToArray();
        // Undisturbed zone first: how often do guards find something, and does everyone get home?
        int kills = 0;
        game.Content.NpcKilled += (_,_) => kills++;
        ulong clock = Time.GetTicksMsec();
        double slowest = 0;
        for (int i=0; i<1200; i++)
        {
            ulong t = Time.GetTicksUsec();
            game.TickForTest(.1f,1);
            slowest = Math.Max(slowest,(Time.GetTicksUsec()-t)/1000.0);
        }
        GD.Print($"FEEL quiet zone: {kills} guard kills in 120 s, {(Time.GetTicksMsec()-clock)/1200.0:F2} ms average tick, {slowest:F1} ms worst");

        // Open ground near a guard, starting the search in a given direction.
        Vector3? Spot(SpawnedNpc guard, float distance, int turn)
        {
            for (int a=0; a<12; a++)
            {
                var p = At(guard) + Vector3.Forward.Rotated(Vector3.Up,(a+turn)*Mathf.Pi/6)*distance;
                float y = world.ClosestFloor(p.X,p.Z,guard.WorldY,distance*.35f,float.NaN);
                if (!float.IsNaN(y) && game.HasLineOfSight(guard,new(p.X,y,p.Z))) return new(p.X,y,p.Z);
            }
            return null;
        }

        int tested = 0, good = 0;
        foreach (var guard in guards.Where(g=>g.Route==null && !g.Busy).OrderBy(g=>g.WorldY).Take(8))
        {
            // Stay well away, so only the guard can react.
            player.TeleportTo(At(game.Content.Npcs.MaxBy(n=>Gap(n,At(guard)))!));
            for (int i=0; i<300 && guard.Busy; i++) game.TickForTest(.2f,6);
            var post = At(guard);
            float yaw = guard.Yaw;
            Vector3? spot = Spot(guard,7,0);
            if (spot==null) continue;
            tested++;
            long xp = game.Character.Experience;
            int loot = game.Loot.Pending.Count;
            var pawn = Spawn(game,spot.Value,"orc",8,hp:40);
            bool left = false;
            float seconds = 0;
            float vigil = 0, close = 99;
            for (; seconds<60 && (pawn.IsAlive || guard.Busy); seconds+=.2f)
            {
                game.TickForTest(.2f,6);
                left |= Gap(guard,post)>1;
                if (pawn.IsAlive || vigil>0 && Gap(guard,At(pawn))>2.6f) continue;
                close = Math.Min(close,Gap(guard,At(pawn)));
                if (close<=1.4f) vigil += .2f;
            }
            // A second mob may call the guard away from the first body, so only the shortest stay counts as a failure.
            bool ok = !pawn.IsAlive && close<1.4f && vigil>=3 && left && !guard.Busy && Gap(guard,post)<.05f && Math.Abs(guard.Yaw-yaw)<.01f
                && game.Character.Experience==xp && game.Loot.Pending.Count==loot;
            if (ok) good++;
            else GD.Print($"FEEL guard {guard.Name} at {post}: mob alive {pawn.IsAlive}, left {left}, busy {guard.Busy}, {Gap(guard,post):F1} m from post after {seconds:F0} s, stood {vigil:F1} s {close:F1} m from the body");
        }
        check(tested>0 && good==tested,$"{good} of {tested} posted guards killed an intruder, stood over the body and returned, with no reward for the player");

        var patrol = guards.Where(g=>g.Route!=null && !g.Busy).MinBy(g=>g.WorldY)!;
        var broke = At(patrol);
        var prey = Spawn(game,Spot(patrol,5,0)!.Value,"orc",8,hp:150);
        float wait = 0;
        for (; wait<60 && (prey.IsAlive || patrol.Busy); wait+=.2f) game.TickForTest(.2f,6);
        var resumed = At(patrol);
        for (int i=0; i<300; i++) game.TickForTest(.1f,1);
        check(!prey.IsAlive && At(patrol)!=resumed,$"a patrolling guard killed its target and resumed after {wait:F0} s");

        // Two intruders: the second one right after the first, without a pause.
        var busy = guards.Where(g=>g.Route==null && !g.Busy).MinBy(g=>g.WorldY)!;
        var first = Spawn(game,Spot(busy,2.5f,0)!.Value,"orc",8,hp:60);
        var second = Spawn(game,Spot(busy,7,6)!.Value,"orc",8,hp:60);
        for (int i=0; i<900 && first.IsAlive && second.IsAlive; i++) game.TickForTest(1/30f,1);
        var rest = first.IsAlive ? first : second;
        check(first.IsAlive!=second.IsAlive && game.FoeOf(busy.Id)==rest,"a guard turns to the next mob the moment the first one dies");
        for (int i=0; i<900 && rest.IsAlive; i++) game.TickForTest(1/30f,1);
        check(!rest.IsAlive,"and kills it");
        for (int i=0; i<300 && busy.Busy; i++) game.TickForTest(.2f,6);

        // A mob that always stays a few steps ahead draws the guard to its limit and no farther.
        var home = At(busy);
        var bait = Spawn(game,Spot(busy,7,0)!.Value,"orc",8);
        var outward = new Vector3(world.Meta.Bounds.MinX+world.Meta.Bounds.MaxX,0,world.Meta.Bounds.MinZ+world.Meta.Bounds.MaxZ)/2 - home;
        outward.Y = 0;
        outward = outward.Normalized();
        float farthest = 0, dropped = -1;
        for (int i=0; i<3000 && (busy.Busy || i<30); i++)
        {
            game.TickForTest(1/30f,1);
            float gone = Gap(busy,home);
            farthest = Math.Max(farthest,gone);
            if (dropped>=0) continue;
            if (game.FoeOf(busy.Id)!=bait && i>30) dropped = gone;
            // Once the guard gives up, the bait runs on out of reach.
            var ahead = At(busy)+outward*(dropped>=0 ? 60 : 6);
            float floor = world.ClosestFloor(ahead.X,ahead.Z,busy.WorldY,6,busy.WorldY);
            var fake = Mob(game,bait);
            (bait.WorldX,bait.WorldY,bait.WorldZ) = (fake.X,fake.Y,fake.Z) = (ahead.X,floor,ahead.Z);
        }
        check(farthest is > 57 and <= GameplaySession.GuardPostMeters && dropped>50,$"a guard chased {farthest:F1} m from its post, gave up and {(busy.Busy ? "is still out" : "went home")}");
        check(!busy.Busy && Gap(busy,home)<.05f,"and is back at its post");

        // Helping a guard earns nothing if the guard makes the kill.
        var keeper = guards.Where(g=>g.Route==null && !g.Busy).MinBy(g=>g.WorldY)!;
        var shared = Spawn(game,Spot(keeper,3,0)!.Value,"orc",8,hp:150);
        Mob(game,shared).PlayerDamage = 100;
        long had = game.Character.Experience;
        int bodies = game.Actors.CorpseCount, chests = game.Loot.Pending.Count;
        for (int i=0; i<200 && shared.IsAlive; i++) game.TickForTest(.2f,6);
        check(!shared.IsAlive && !shared.KillCredited && game.Character.Experience==had && game.Loot.Pending.Count==chests && game.Actors.CorpseCount>bodies,
            "a guard's kill gives nothing, even after the player did most of the damage");
        bool civilians = game.Content.Npcs.Any(n=>!n.IsAlive && n.Def.Kind!=NpcKind.Mob);
        check(!civilians,"guards leave merchants, quest givers and each other alone");
    }

    private static void Swim(GameplaySession game, WorldSession world, Action<bool,string> check)
    {
        var player = world.Player!;
        var bounds = world.Meta.Bounds;
        var rng = new Random(7);
        Vector3? bed = null;
        float depth = 0;
        // The height map holds the water's surface, so look for a floor underneath it first.
        float Floor(float x, float z)
        {
            float top = world.Map.SampleHeight(x,z,float.NaN);
            float under = world.ClosestFloor(x,z,top-20,19.5f,float.NaN);
            return float.IsNaN(under) ? top : under;
        }
        for (int i=0; i<200000 && depth<12; i++)
        {
            float x = Mathf.Lerp(bounds.MinX,bounds.MaxX,rng.NextSingle()), z = Mathf.Lerp(bounds.MinZ,bounds.MaxZ,rng.NextSingle());
            if (!world.Map.Contains(x,z) || !world.Map.Contains(x+25,z)) continue;
            float y = Floor(x,z);
            if (float.IsNaN(y) || !game.IsWet(new(x,y,z)) || !game.IsWet(new(x+25,y+8,z))) continue;
            float d = 0;
            while (d<40 && game.IsWet(new(x,y+d,z))) d += 1;
            if (d>depth) { depth = d; bed = new(x,y,z); }
        }
        check(bed!=null && depth>=8,$"found water {depth:F0} m deep");
        if (bed is not {} low) return;

        foreach (string model in new[]{"orc","fis"})
        {
            // Hang in mid-water above and to the side, out of reach of anything that only walks.
            var hang = low + new Vector3(14,depth*.6f,0);
            player.TeleportTo(hang);
            var mob = Spawn(game,low,model,60);
            float reach = CombatEngine.MeleeRange(Mob(game,mob));
            bool swam = false, dry = false;
            float seconds = 0;
            for (; seconds<20 && Gap(mob,hang)>reach*.75f; seconds+=Dt*3)
            {
                game.TickForTest(Dt*3,3);
                swam |= mob.Swimming;
                dry |= !game.IsWet(At(mob));
            }
            check(swam && !dry && Gap(mob,hang)<=reach,$"{model} swam up {mob.WorldY-low.Y:F1} m and stopped {Gap(mob,hang):F1} m away after {seconds:F0} s");
            var above = low + new Vector3(5,depth+6,3);
            player.TeleportTo(above);
            bool left = false;
            for (int i=0; i<60; i++) { game.TickForTest(.1f,3); left |= !game.IsWet(At(mob)); }
            check(!left,$"{model} stays under the surface below a player in the air");
            game.Combat.Mobs.Single(m=>m.DefId==mob.Id).DebugUnkillable = false;
            game.Content.NotifyNpcKilled(mob.Id);
        }

        // Onto the shore: the orc leaves the water, the fish does not.
        Vector3? shore = null, wade = null;
        for (int i=0; i<200000 && shore==null; i++)
        {
            float a = rng.NextSingle()*Mathf.Tau, r = 5+rng.NextSingle()*400;
            var p = low + new Vector3(MathF.Cos(a)*r,0,MathF.Sin(a)*r);
            if (!world.Map.Contains(p.X,p.Z)) continue;
            p.Y = Floor(p.X,p.Z);
            if (float.IsNaN(p.Y) || game.IsWet(p)) continue;
            for (int k=0; k<16; k++)
            {
                var q = p + Vector3.Forward.Rotated(Vector3.Up,k*Mathf.Pi/8)*15;
                if (!world.Map.Contains(q.X,q.Z)) continue;
                q.Y = Floor(q.X,q.Z);
                if (q.Y<p.Y && p.Y-q.Y<7 && game.IsWet(q)) { shore = p; wade = q; break; }
            }
        }
        check(shore!=null,"found a shore");
        if (shore is not {} dryLand || wade is not {} shallow) return;
        player.TeleportTo(dryLand);
        var walker = Spawn(game,shallow,"orc",60);
        var fish = Spawn(game,shallow,"fis",60);
        Mob(game,walker).Aggroed = Mob(game,fish).Aggroed = true;
        bool beached = false;
        for (int i=0; i<200; i++) { game.TickForTest(.1f,3); beached |= !game.IsWet(At(fish)); }
        check(Gap(walker,dryLand)<=CombatEngine.MeleeRange(Mob(game,walker))+.1f,$"a land mob came ashore, {Gap(walker,dryLand):F1} m left");
        check(!beached && Mob(game,fish).Aggroed,"a fish stayed in the water and stayed angry");
    }
}
