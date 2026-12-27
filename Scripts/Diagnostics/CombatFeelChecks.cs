using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Pursuit, guards and swimming in real zones. CAMP_CHECK_FEEL_ONLY picks chase, guards or swim, so they can run side by side.</summary>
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
        else throw new ArgumentException("Unknown part "+part);
        GD.Print($"FEEL {part}: {errors.Count} failures");
        return errors.Count == 0;
    }

    private static SpawnedNpc Spawn(GameplaySession game, Vector3 at, string model, float aggro=8, bool boss=false, int hp=100000)
    {
        var npc = game.SpawnForTest(new NpcDef
        {
            Id="feel_"+Guid.NewGuid().ToString("N"), Name="a test "+model, Kind=NpcKind.Mob, IsAttackable=true, ModelCode=model,
            Level=5, HeightFeet=6, MaxHp=hp, DamageMin=1, DamageMax=2, AttackDelaySeconds=2, AggroRangeMeters=aggro, IsRaidBoss=boss,
            RespawnSeconds=float.PositiveInfinity, OffsetX=at.X-game.Content.OriginX, OffsetZ=at.Z-game.Content.OriginZ, GroundHintY=at.Y
        });
        // Mobs in the live game leave the player alone until attacked. This one is allowed to start.
        Mob(game,npc).AggroTargetId = 0;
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

    private static void Guards(GameplaySession game, WorldSession world, Action<bool,string> check)
    {
        var player = world.Player!;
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

        int tested = 0, good = 0;
        foreach (var guard in guards.Where(g=>g.Route==null && !g.Busy).OrderBy(g=>g.WorldY).Take(8))
        {
            // Stay well away, so only the guard can react.
            player.TeleportTo(At(game.Content.Npcs.MaxBy(n=>Gap(n,At(guard)))!));
            var post = At(guard);
            float yaw = guard.Yaw;
            Vector3? spot = null;
            for (int a=0; a<12 && spot==null; a++)
            {
                var p = post + Vector3.Forward.Rotated(Vector3.Up,a*Mathf.Pi/6)*7;
                float y = world.ClosestFloor(p.X,p.Z,post.Y,1,float.NaN);
                if (!float.IsNaN(y) && game.HasLineOfSight(guard,new(p.X,y,p.Z))) spot = new(p.X,y,p.Z);
            }
            if (spot==null) continue;
            tested++;
            long xp = game.Character.Experience;
            int loot = game.Loot.Pending.Count;
            var pawn = Spawn(game,spot.Value,"orc",8,hp:150);
            bool left = false;
            float seconds = 0;
            for (; seconds<60 && (pawn.IsAlive || guard.Busy); seconds+=.2f)
            {
                game.TickForTest(.2f,6);
                left |= Gap(guard,post)>1;
            }
            bool ok = !pawn.IsAlive && left && !guard.Busy && Gap(guard,post)<.05f && Math.Abs(guard.Yaw-yaw)<.01f
                && game.Character.Experience==xp && game.Loot.Pending.Count==loot;
            if (ok) good++;
            else GD.Print($"FEEL guard {guard.Name} at {post}: mob alive {pawn.IsAlive}, left {left}, busy {guard.Busy}, {Gap(guard,post):F1} m from post after {seconds:F0} s");
        }
        check(tested>0 && good==tested,$"{good} of {tested} posted guards killed an intruder and returned, with no reward for the player");

        var patrol = guards.Where(g=>g.Route!=null && !g.Busy).MinBy(g=>g.WorldY)!;
        var broke = At(patrol);
        var prey = Spawn(game,broke+new Vector3(5,0,0),"orc",8,hp:150);
        float wait = 0;
        for (; wait<60 && (prey.IsAlive || patrol.Busy); wait+=.2f) game.TickForTest(.2f,6);
        var resumed = At(patrol);
        for (int i=0; i<300; i++) game.TickForTest(.1f,1);
        check(!prey.IsAlive && At(patrol)!=resumed,$"a patrolling guard killed its target and resumed after {wait:F0} s");

        // A player who did the work keeps the reward.
        var keeper = guards.Where(g=>g.Route==null && !g.Busy).MinBy(g=>g.WorldY)!;
        var shared = Spawn(game,At(keeper)+new Vector3(3,0,0),"orc",8,hp:150);
        Mob(game,shared).PlayerDamage = 100;
        long had = game.Character.Experience + game.Character.Level*1000000L;
        for (int i=0; i<200 && shared.IsAlive; i++) game.TickForTest(.2f,6);
        check(!shared.IsAlive && shared.KillCredited,"the player keeps credit after doing most of the damage");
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
