using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Net;
using CampCheck.Shared;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Spells that move people, change their size, call corpses and let the caster look elsewhere. CAMP_CHECK_SPELLS_ONLY with a zone
/// code casts them there, and CAMP_CHECK_ONLINE_ONLY=spells sends them over a server.</summary>
internal static class WorldSpellChecks
{
    private static float Flat(Vector3 a, Vector3 b) => new Vector2(a.X - b.X, a.Z - b.Z).Length();

    internal static async Task<bool> RunZone(GameplaySession game, WorldSession world, Func<string, Task> capture)
    {
        int failures = 0;
        void Check(bool ok, string text)
        {
            GD.Print($"SPELLS {(ok ? "ok  " : "FAIL")} {text}");
            if (!ok) failures++;
        }
        async Task Wait(double seconds) => await game.ToSignal(game.GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);
        int before = Expansions.Open;
        Expansions.Set(Expansions.PlanesOfPower);
        var me = game.Character;
        var player = world.Player!;
        int said = 0;
        string Last() => string.Join(" ", game.Chat.Texts.Skip(said));
        async Task<bool> Cast(string id)
        {
            game.Combat.RestoreCompanionAndCooldowns(null, []);
            said = game.Chat.Texts.Count();
            bool began = game.TryCastForTest(id);
            for (int i = 0; i < 60 && game.Combat.IsCasting; i++) game.TickForTest(1, 10);
            // A teleport shows a wormhole first.
            await Wait(.3);
            return began;
        }
        async Task<bool> Until(Func<bool> done, double seconds = 8)
        {
            for (double t = 0; t < seconds && !done(); t += .1) await Wait(.1);
            return done();
        }
        DeathChecks.StandOnGround(world);
        me.SetLevel(65);
        me.SetAllAbilities(true);
        me.DebugUnkillable = true;
        await Wait(.5);

        // Death would take someone without a bind point to their home, in another zone.
        await Cast("cleric_bind_affinity");
        if (game.Combat.SafePoint?.Invoke() != null) Check(game.QuestRecord.Bind != null, "the character is bound here");

        // ----- turning
        await Cast("wizard_true_north");
        Check(Mathf.Abs(Mathf.AngleDifference(player.FacingYaw, GameplaySession.YawOf(0f))) < .01f, "True North turns the caster north");
        game.Escape.SetDebugEnabled(true);
        game.DebugTools?.Hide();
        game.SelectTarget(null);

        // ----- the sentinel notices who comes later
        await Cast("enchanter_sentinel");
        game.TickForTest(.5f, 5);
        Check(!Last().Contains("set off"), "a sentinel does not mind who is there already");
        var skeleton = game.Summon(MobCatalog.Catalog.Mobs.First(m => m.Name.Contains("decaying skeleton"))).FirstOrDefault() ?? throw new InvalidOperationException("there is nobody to call or no room");
        game.TickForTest(.5f, 5);
        Check(await Until(() => { game.TickForTest(.1f, 1); return game.Chat.Texts.Any(t => t.Contains("has set off your sentinel")); }, 3), "and tells when a creature comes");
        var body = new Vector3(skeleton.WorldX, skeleton.WorldY, skeleton.WorldZ);
        player.SetFacingYaw(player.FacingYaw + 2f);
        await Cast("cleric_sense_the_dead");
        Vector3 way = body - player.GlobalPosition;
        Check(Last().Contains("You sense undead") && Mathf.Abs(Mathf.AngleDifference(player.FacingYaw, MathF.Atan2(way.X, way.Z))) < .5f, $"Sense the Dead turns to it ({Last()})");

        // ----- other eyes
        game.SelectTarget(skeleton);
        bool looks = await Cast("wizard_bind_sight");
        await Wait(.2);
        Vector3 lens = world.CameraRig.Camera.GlobalPosition, ahead = -world.CameraRig.Camera.GlobalBasis.Z;
        Check(looks && game.SightForTest.Through == skeleton && Flat(lens, new(skeleton.WorldX, 0, skeleton.WorldZ)) < .5f && lens.Y > skeleton.WorldY, $"Bind Sight looks from the head of the target ({Last()})");
        Check(Mathf.Abs(Mathf.AngleDifference(MathF.Atan2(ahead.X, ahead.Z), skeleton.Yaw)) < .1f && game.Actors.BodyOf(skeleton.Id)?.IsVisibleInTree() != true, "the way it faces, without its body in the view");
        await capture("bind-sight");
        Vector3 stood = player.GlobalPosition;
        player.TeleportTo(stood + new Vector3(2f, 0f, 0f));
        await Wait(.3);
        game.TickForTest(.2f, 2);
        Check(game.SightForTest.Through == null && !me.SharesSight && game.Actors.SeenThrough == null, "and a step ends it");
        await Cast("wizard_eye_of_zomm");
        await Wait(.2);
        var eye = game.SightForTest;
        // Up, and where a ceiling is in the way, whichever way is open.
        foreach (var way2 in new[] { Vector3.Up, Vector3.Right, Vector3.Left, Vector3.Forward, Vector3.Back })
            if (game.SightForTest.At.DistanceTo(eye.At) < 2f) game.MoveEye(way2 * 6f);
        await Wait(.2);
        Check(eye.Flies && world.CameraRig.Camera.GlobalPosition.DistanceTo(game.SightForTest.At) < .5f && game.SightForTest.At.DistanceTo(eye.At) >= 2f && me.SharesSight, "Eye of Zomm flies on its own");
        await capture("eye-of-zomm");
        for (int i = 0; i < 40; i++) game.TickForTest(1, 10);
        Check(!game.SightForTest.Flies && world.CameraRig.Elsewhere == null, "and comes back after half a minute");

        // ----- sizes
        float tall = player.EyeHeight;
        game.SelectTarget(null, self: true);
        await Cast("shaman_shrink");
        Check(game.SpellSizeForTest == GameplaySession.Resized(ClassicHeights.GetHeightFeet(me.Draft.Race), 66) && player.EyeHeight < tall * .8f, $"Shrink makes the player {game.SpellSizeForTest} feet tall");
        await capture("shrunk");
        await Cast("shaman_grow");
        Check(game.SpellSizeForTest > ClassicHeights.GetHeightFeet(RaceId.Gnome), $"and Grow makes them {game.SpellSizeForTest} feet again");
        Check(GameplaySession.Resized(9f, 66) == 4f && GameplaySession.Resized(3f, 66) == 3f && GameplaySession.Resized(9f, 133) == 9f, "nobody gets smaller than a gnome or taller than an ogre");

        // ----- the player's corpse
        game.RemoveForTest(skeleton);
        me.DebugUnkillable = false;
        Vector3 fell = player.GlobalPosition;
        me.TakeDamage(me.MaxHp * 10);
        for (int i = 0; i < 10; i++) game.TickForTest(1, 10);
        await Until(() => me.IsAlive);
        me.DebugUnkillable = true;
        me.SetAllAbilities(true);
        player.TeleportTo(Open(world, fell, 20f));
        await Wait(.3);
        await Cast("necromancer_lesser_summon_corpse");
        Check(Last().Contains("too powerful"), $"Lesser Summon Corpse ends at level 35 ({Last()})");
        me.SetLevel(50);
        await Cast("necromancer_summon_corpse");
        var corpse = game.Graves.All.FirstOrDefault();
        Check(corpse != null && new Vector3(corpse.X, corpse.Y, corpse.Z).DistanceTo(player.GlobalPosition) < 1.5f, $"Summon Corpse brings it to the feet ({Last()})");

        me.SetLevel(65);

        // ----- the group
        game.SelectTarget(null);
        Check(!await Cast("magician_call_of_the_hero"), $"Call of the Hero needs somebody ({Last()})");
        game.ChatInput("/summongroup basic 50 warrior cleric wizard bard rogue");
        game.Parties.Invite(game.TestPlayers.First().State, me);
        game.ChatInput("/bot hold");
        game.TickForTest(1, 10);
        var (friend, _) = game.TestPlayers.First();
        Vector3 off = player.GlobalPosition;
        player.TeleportTo(Open(world, off, 40f));
        float apart = Flat(player.GlobalPosition, new(friend.WorldX, 0, friend.WorldZ));
        await Wait(.3);
        game.TickForTest(.2f, 2);
        game.SelectTarget(friend);
        await Cast("magician_call_of_the_hero");
        Check(Flat(new(friend.WorldX, 0, friend.WorldZ), player.GlobalPosition) < 6f, $"Call of the Hero brings a member from {apart:0} m away to {Flat(new(friend.WorldX, 0, friend.WorldZ), player.GlobalPosition):0.0} m ({Last()})");
        for (int i = 0; i < 8; i++) game.TickForTest(1, 10);
        Check(Flat(new(friend.WorldX, 0, friend.WorldZ), player.GlobalPosition) < 10f, "who then stays there");
        Check(!await Cast("wizard_translocate") && Last().Contains("test player"), "a test player cannot be sent away");
        if (game.Combat.SafePoint?.Invoke() is { } safe && world.Landing(safe) is { } spot)
        {
            await Cast("druid_lesser_succor");
            for (int i = 0; i < 5; i++) { game.TickForTest(1, 10); await Wait(.1); }
            Check(await Until(() => Flat(player.GlobalPosition, spot.At) < 3f), $"Lesser Succor takes the player to the safe place of the zone, now {Flat(player.GlobalPosition, spot.At):0.0} m away");
            Check(Flat(new(friend.WorldX, 0, friend.WorldZ), spot.At) < 15f, $"and the group with them, who stay there ({Flat(new(friend.WorldX, 0, friend.WorldZ), spot.At):0.0} m)");
            Check(world.ClosestFloor(spot.At.X, spot.At.Z, spot.At.Y, 3f, float.NaN) is var floor && !float.IsNaN(floor), "which has a floor");
            await capture("succor");
        }
        else GD.Print("SPELLS info this zone has no safe place to go to");
        game.ChatInput("/bot clear");
        Expansions.Set(before);
        GD.Print($"SPELLS zone: {failures} failures");
        return failures == 0;
    }

    /// <summary>Ground at about the same height, as far away as wanted, or less far in narrow places.</summary>
    private static Vector3 Open(WorldSession world, Vector3 from, float away)
    {
        for (; away > 2f; away *= .8f)
            for (int i = 0; i < 16; i++)
            {
                Vector3 at = from + Vector3.Left.Rotated(Vector3.Up, i * Mathf.Tau / 16f) * away;
                float floor = world.ClosestFloor(at.X, at.Z, from.Y, 4f, float.NaN);
                if (!float.IsNaN(floor)) return at with { Y = floor + .05f };
            }
        return from;
    }

    /// <summary>The same between two players. The second one only sends and hears messages.</summary>
    internal static async Task Online(GameplaySession game, WorldSession world, OnlineClient friend, Action<Vector3> walk, Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until, Func<double, Task> Wait)
    {
        ushort me = game.Online!.Id;
        var aid = new List<(AidKind Kind, string Spell)>();
        friend.Partied += (kind, r) =>
        {
            if (kind == Msg.Aid) { r.ReadUInt16(); r.ReadUInt16(); aid.Add(((AidKind)r.ReadByte(), r.ReadString())); }
        };
        void Land(string id) => friend.Tell(Msg.Aid, w => { w.Write(me); w.Write((byte)AidKind.Spell); w.Write(id); w.Write(1f); w.Write(false); w.Write(0); w.Write(0); w.Write(0); w.Write(false); });
        var player = world.Player!;
        int before = Expansions.Open;
        Expansions.Set(Expansions.PlanesOfPower);

        Vector3 there = player.GlobalPosition + new Vector3(25f, 0f, 0f);
        walk(there);
        await Wait(1);
        Land("magician_call_of_the_hero");
        await Until(() => Flat(player.GlobalPosition, there) < 3f, "the call", 8);
        Check(true, "Call of the Hero from another player brings this one to them");

        float size = 0f;
        friend.Appeared += (_, look, _) => size = look.Size;
        Land("shaman_shrink");
        await Until(() => game.SpellSizeForTest > 0f && size == game.SpellSizeForTest, "the new size", 8);
        Check(true, $"Shrink from another player arrives, and they see {size} feet");

        // Sent away, but only with their leave.
        var ports = new List<string>();
        game.PortTaken += port => ports.Add(port.Zone);
        Land("wizard_translocate_combine");
        await Until(() => game.SpellPrompt.Visible, "the question", 5);
        Check(game.SpellPrompt.TitleForTest.Contains("send you away"), "Translocate asks first");
        game.SpellPrompt.DenyForTest.EmitSignal(BaseButton.SignalName.Pressed);
        await Wait(.3);
        Check(!game.SpellPrompt.Visible && ports.Count == 0, "and a no is a no");

        // Rain ends for everybody.
        double ends = -1;
        friend.RainEnded += (_, at) => ends = at;
        friend.Tell(Msg.RainEnds, _ => { });
        await Until(() => ends >= 0, "word of the weather", 5);
        Check(Math.Abs(ends - GameClock.Exact) < 60, "the server tells when rain ends");

        // A sacrifice: asked, accepted, and paid once.
        game.Character.SetLevel(50);
        Land("necromancer_sacrifice");
        await Until(() => game.SpellPrompt.Visible, "the request", 5);
        aid.Clear();
        game.SpellPrompt.JoinForTest.EmitSignal(BaseButton.SignalName.Pressed);
        await Until(() => aid.Contains((AidKind.Sacrificed, "necromancer_sacrifice")), "the sacrifice", 5);
        Check(!game.Character.IsAlive, "Sacrifice kills whoever agrees to it and tells the caster");
        await Until(() => game.Character.IsAlive, "the return to life", 20);
        friend.Tell(Msg.Aid, w => { w.Write(me); w.Write((byte)AidKind.Sacrificed); w.Write("necromancer_sacrifice"); w.Write(0f); });
        await Wait(.6);
        Check(!game.Character.Inventory.AllIds().Contains("essence_emerald"), "nobody gets an emerald without having cast the spell");
        Expansions.Set(before);
    }
}
