using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Net;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>How fast health and mana come back, as the host sets it. CAMP_CHECK_EXPANSIONS_ONLY=1 has the rules and the window, CAMP_CHECK_ONLINE_ONLY=recovery the server.</summary>
internal static class RecoveryChecks
{
    internal static void Rules(Node app, Action<bool, string> check)
    {
        check(RecoveryRates.Private == new RecoveryRates(), "a private world begins with EverQuest's pace");
        try
        {
            var cleric = new CharacterState(PetChecks.Draft(ClassId.Cleric));
            cleric.SetLevel(50);
            SkillDatabase.SetAllSkillsToCap(cleric);
            var engine = new CombatEngine(cleric, 4711);
            var foe = new CombatMob { Id = 1, Name = "Post", Level = 50, Hp = 1000000, MaxHp = 1000000, AttackDelaySeconds = 100000f, Z = 500f };
            engine.AddMob(foe);
            (int Health, int Mana) Gain(int times, bool sits = false)
            {
                cleric.SetHp(1);
                cleric.RestoreMana(-cleric.Mana);
                engine.PlayerSitting = sits;
                for (int i = 0; i < times; i++) engine.Tick(6f);
                return (cleric.Hp - 1, cleric.Mana);
            }
            engine.Tick(.01f);
            int full = 4 + cleric.GetSkill(SkillDatabase.Meditate) / 15;
            check(Gain(2) == (2, 2 * full) && Gain(2, true).Mana == 2 * full, $"a cleric who stands gets {full} mana each time, as much as sitting");
            RecoveryRates.Set(new(500, 300, 150, 200));
            check(Gain(2) == (10, 6 * full) && Gain(2, true).Mana == 6 * full, "five times the health and three times the mana, sitting or not");
            foe.Aggroed = true;
            foe.Threat[engine] = 1f;
            check(engine.HasEngagedEnemy() && Gain(2) == (3, 4 * full) && Gain(2, true).Mana == 4 * full, "in combat the other two count, and half points are not lost");
            foe.Aggroed = false;
            foe.Threat.Clear();
            check(Gain(2) == (10, 6 * full), "and after it the first two again");

            // The usual experience times the host's rate, for kills and for quests, with the most that a kill may give along with it.
            RecoveryRates.Set(new());
            int kill = Experience.ForKill(cleric, 50, 75, 1), most = Experience.ForKill(cleric, 200, 200, 1);
            RecoveryRates.Set(new(Experience: 300));
            check(kill > 0 && Experience.ForKill(cleric, 50, 75, 1) == kill * 3 && Math.Abs(Experience.ForKill(cleric, 200, 200, 1) - most * 3L) <= 3 && Experience.Paced(50, 1000) == 3000, "three times the experience");
            RecoveryRates.Set(new(Experience: 50));
            check(Math.Abs(Experience.ForKill(cleric, 50, 75, 1) - kill / 2) <= 1 && Experience.Paced(50, 1000) == 500, "and half of it");
            check(RecoveryRates.ExperienceLately == 300 && Experience.Paced(50, 1000, RecoveryRates.ExperienceLately) == 3000, "the server still accepts what was earned just before the change");
            RecoveryRates.Set(new(Experience: RecoveryRates.Most));
            check(Experience.ForKill(cleric, 200, 200, 1) > most, "the highest rate does not overflow");

            Respawns(check);

            foreach (string? server in new[] { null, "Family" })
            {
                RecoveryRates.Set(new());
                var page = new ExpansionsPage(server);
                app.AddChild(page);
                var row = (Button)page.FindChild("Recovery3", true, false);
                string Rate() => ((Label)row.FindChild("Rate", true, false)).Text;
                if (server == null)
                {
                    row.EmitSignal(BaseButton.SignalName.Pressed);
                    row.EmitSignal(BaseButton.SignalName.Pressed);
                    check(Rate() == "200%" && RecoveryRates.Current == new RecoveryRates(ManaFighting: 200) && RecoveryRates.Private == RecoveryRates.Current, "the window sets the private world, which keeps it");
                }
                else
                {
                    RecoveryRates.Set(new(ManaFighting: 777));
                    check(row.Disabled && Rate() == "777%", "on a server it only shows what the host chose");
                }
                var more = (Button)page.FindChild("Recovery4", true, false);
                RecoveryRates.Set(new());
                if (server == null) more.EmitSignal(BaseButton.SignalName.Pressed);
                check(more.Disabled == (server != null) && RecoveryRates.Current.Experience == (server == null ? 150 : 100), "the experience rate is there too");
                var named = (Button)page.FindChild("Recovery6", true, false);
                RecoveryRates.Set(new());
                if (server == null) named.EmitSignal(BaseButton.SignalName.Pressed);
                check(named.Disabled == (server != null) && RecoveryRates.Current == (server == null ? new(RespawnNamed: 150) : new()), "and so are the respawn times");
                page.Free();
            }
        }
        finally { RecoveryRates.Set(new()); }
    }

    /// <summary>Which rate a place follows, and that timers run by it.</summary>
    private static void Respawns(Action<bool, string> check)
    {
        var plains = ZonePopulation.Load("southkarana")!;
        int horse = plains.Types.Values.First(t => t.Name == "Quillmane").Id;
        var roams = plains.Points.First(p => p.Point!.Group.Entries.Any(e => e.Type == horse)).Point!;
        check(plains.PaceOf(roams, horse) == RespawnKind.Named && plains.PaceOf(roams, roams.Group.Entries.First(e => e.Type != 0 && e.Type != horse).Type) == RespawnKind.Normal, "Quillmane can come in many places, whose usual creatures stay ordinary");
        var tower = ZonePopulation.Load("kurn")!;
        var digger = tower.Points.First(p => p.Point!.Group.Entries.Any(e => e.Type != 0 && tower.Types[e.Type].Name == "Burynai excavator")).Point!;
        check(tower.PaceOf(digger, tower.Types.Values.First(t => t.Name == "Burynai excavator").Id) == RespawnKind.Normal, "a whole kind with a capital letter is no named creature");
        int camps = 0, bosses = 0, wrong = 0;
        foreach (string zone in ZonePopulation.Codes)
            if (ZonePopulation.Load(zone) is { } all)
                foreach (var point in all.Points.Select(p => p.Point!))
                {
                    var types = point.Group.Entries.Where(e => e.Type != 0).Select(e => all.Types[e.Type]).ToList();
                    var paces = types.Select(t => all.PaceOf(point, t.Id)).ToList();
                    if (types.Any(t => t.Raid || RaidMobs.Find(t.Id) != null)) { bosses++; if (paces.Any(p => p != RespawnKind.Raid)) wrong++; }
                    else if (paces.Count > 1 && paces.All(p => p == RespawnKind.Named)) camps++;
                }
        check(wrong == 0 && bosses > 100 && camps > 100, $"{camps} places where placeholders go by the rate of the named, {bosses} places of raid bosses that go by none");

        RecoveryRates.Set(new(Respawn: 50, RespawnNamed: 200));
        var world = new ContentRuntime(ZonePopulation.Merge("southkarana", "South Karana", ClassicZoneContentDatabase.GetZone("southkarana")));
        world.Tick(.1f);
        var dead = world.Npcs.First(n => n.IsAlive && n.Def is { IsAttackable: true, Point: { Event: null, Group.Limit: 0, RespawnSeconds: > 100 } p } && p.Zone.PaceOf(p, n.Def.OccupantType) == RespawnKind.Normal);
        world.NotifyNpcKilled(dead.Def.Id);
        float left = dead.RespawnTimer;
        for (int i = 0; i < 20; i++) world.Tick(.5f);
        check(Math.Abs(left - dead.RespawnTimer - 20) < .1f, $"half the time: 10 seconds take {left - dead.RespawnTimer:0.0} off the timer");
        RecoveryRates.Set(new(Respawn: 200, RespawnNamed: 50));
        left = dead.RespawnTimer;
        for (int i = 0; i < 20; i++) world.Tick(.5f);
        check(Math.Abs(left - dead.RespawnTimer - 5) < .1f, "a change counts at once for one that waits already, and the rate of the named does not touch it");
        RecoveryRates.Set(new());
    }

    internal static async Task Online(CampCheckApp app, Func<Task<OnlineClient>> again, Func<string> settings, Action<string> tell, Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until)
    {
        var game = app.World!.Gameplay!;
        await Until(() => game.HasCreatures, "the server's creatures", 30);
        var me = game.Character;
        me.SetLevel(50);
        SkillDatabase.SetAllSkillsToCap(me);
        me.RestoreAll();
        me.DebugUnkillable = true;
        app.World.Player!.SetSitting(false);
        async Task<(int Health, int Mana)> Next()
        {
            me.SetHp(1);
            me.RestoreMana(-me.Mana);
            await Until(() => me.Hp != 1, "health to come back", 8);
            return (me.Hp - 1, me.Mana);
        }
        Check(RecoveryRates.Current == new RecoveryRates(), "a new server has EverQuest's pace");
        var (usual, mana) = await Next();
        tell("recovery health rest 5000");
        tell("recovery health combat 2000");
        tell("recovery mana 300");
        await Until(() => RecoveryRates.Current == new RecoveryRates(5000, 300, 2000, 300), "word of the new rates", 10);
        Check(true, "a command on the server changes them for those who play");
        var (fast, richer) = await Next();
        Check(fast == usual * 50, $"health out of combat: {usual} before, {fast} now");
        Check(mana > 10 && richer == mana * 3, $"mana of a cleric who stands: {mana} before, {richer} now");
        var mob = game.Content.Npcs.Where(n => n.IsRemote && n.IsAlive && n.Def.Kind == NpcKind.Mob).Select(n => game.MobOf(n)).First(m => m is { MaxHp: > 100, Owner: null, Raid: null, Aggroed: false, IsAttackable: true })!;
        app.World.Player!.TeleportTo(new Vector3(mob.X, mob.Y + .1f, mob.Z + 2f));
        game.Combat.Anger(mob, 1000);
        await Until(() => game.Combat.HasEngagedEnemy(), "a fight with a creature of the server", 10);
        // Its blows take health away, so the gain is looked for among the changes.
        int most = 0, last = me.Hp;
        double end = Time.GetTicksMsec() + 14000;
        while (Time.GetTicksMsec() < end)
        {
            await app.ToSignal(app.GetTree(), SceneTree.SignalName.ProcessFrame);
            if (me.Hp > me.MaxHp - 200) me.SetHp(100);
            else if (game.Combat.HasEngagedEnemy()) most = Math.Max(most, me.Hp - last);
            last = me.Hp;
        }
        Check(most > 0 && most <= usual * 20 && most >= usual * 20 - 60, $"health in combat: {most} at most in one frame, {usual * 20} without a blow in it");
        tell("recovery mana 5");
        tell("recovery nonsense");
        await Until(() => settings().Contains("5000"), "the server's settings file", 10);
        var other = await again();
        Check(other.Recovery == new RecoveryRates(5000, 300, 2000, 300), "whoever logs in later hears of them, and nonsense changes nothing");

        me.SetLevel(Math.Clamp(mob.Level, 1, 50));
        RecoveryRates was = RecoveryRates.Current;
        int usually = Experience.ForKill(me, mob.Level, game.Combat.ZoneModifier, 1);
        tell("experience 300");
        tell("experience 5");
        await Until(() => RecoveryRates.Current == was with { Experience = 300 }, "word of the experience rate", 10);
        long before = me.Experience;
        game.Combat.DebugKill(mob);
        await Until(() => me.Experience > before, "the experience for the kill", 10);
        Check(Math.Abs(me.Experience - before - usually * 3L) <= 3, $"a kill gives three times as much: {usually} before, {me.Experience - before} now");
        tell("recovery normal");
        await Until(() => RecoveryRates.Current == new RecoveryRates(Experience: 300), "the usual regeneration, with the experience rate left alone", 10);
        await Until(() => settings().Contains("\"Experience\": 300"), "the experience rate in the server's settings file", 10);

        // Greater Faydark's creatures take 640 seconds, so 32 at the fastest rate. The kill came before the change.
        var npc = game.Content.Npcs.First(n => n.IsRemote && game.MobOf(n) == mob);
        tell("respawn normal 5");
        tell("respawn raid 5");
        await Until(() => RecoveryRates.Current == new RecoveryRates(Experience: 300, Respawn: 5), "word of the respawn times", 10);
        double died = Time.GetTicksMsec();
        await Until(() => npc.IsAlive, "the creature to come back", 45);
        Check(true, $"{npc.Name} is back {(Time.GetTicksMsec() - died) / 1000:0} seconds after the change");
        await Until(() => settings().Contains("\"Respawn\": 5,"), "the respawn times in the server's settings file", 10);
        me.DebugUnkillable = false;
    }
}
