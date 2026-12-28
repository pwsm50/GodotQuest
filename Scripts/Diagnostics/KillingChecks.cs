using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Net;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Player killing: who can attack whom, blows both ways, and what death by a player costs. CAMP_CHECK_ONLINE_ONLY=killing with --self-test.</summary>
internal static class KillingChecks
{
    internal static async Task Online(CampCheckApp app, OnlineClient friend, PlayerLook look, Action<Vector3> walk, Action<string> Tell, Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until, Func<double, Task> Wait, Func<string, double, Task> Picture)
    {
        var game = app.World!.Gameplay!;
        var me = game.Character;
        ushort id = app.Online!.Id;
        var rule = (Rule: PlayerKilling.Off, Red: false);
        ushort[] rivals = [];
        int struck = 0, states = 0, told = 0, health = -1;
        ActiveEffect? taken = null;
        (string Name, int Copper)? prize = null;
        int helped = 0;
        friend.Quarrelled += (kind, r) =>
        {
            switch (kind)
            {
                case Msg.Rivals:
                    told++;
                    rule = ((PlayerKilling)r.ReadByte(), r.ReadBoolean());
                    rivals = Enumerable.Range(0, r.ReadUInt16()).Select(_ => r.ReadUInt16()).ToArray();
                    break;
                case Msg.RivalState: r.ReadUInt16(); states++; health = r.ReadInt32(); break;
                case Msg.RivalFall: prize = (r.ReadString(), r.ReadInt32()); break;
                case Msg.RivalBlow:
                    r.ReadUInt16();
                    switch ((DuelBlow)r.ReadByte())
                    {
                        case DuelBlow.Hit: struck += r.ReadInt32(); break;
                        case DuelBlow.Enchant: taken = SharedZone.ReadEffect(r); break;
                    }
                    break;
            }
        };
        friend.Partied += (kind, _) => { if (kind == Msg.Aid) helped++; };
        void State(int hp) => friend.Tell(Msg.RivalState, w =>
        {
            w.Write(hp); w.Write(500); w.Write(50);
            for (int i = 0; i < CombatEngine.Resists; i++) w.Write(0);
            w.Write((byte)0);
        });
        void Blow(DuelBlow kind, Action<BinaryWriter> body) => friend.Tell(Msg.RivalBlow, w => { w.Write(id); w.Write((byte)kind); body(w); });
        void Hit(int amount, bool melee = true) => Blow(DuelBlow.Hit, w => { w.Write(amount); w.Write(melee); });
        void Turn(bool red, int level = 20) => friend.Look(look = look with { Level = (byte)level, Red = red });
        bool Shown(string text) => game.Chat.Texts.Any(t => t.Contains(text));
        SpawnedNpc Other() => game.OtherPlayers.Single();

        me.SetLevel(20);
        me.RestoreAll();
        var here = app.World.Player!.GlobalPosition;
        walk(here + new Vector3(2, 0, 0));
        Turn(true);
        await Until(() => told > 0 && rule is { Rule: PlayerKilling.Choice, Red: true }, "the rule for the friend", 5);
        await Wait(1.2);
        Check(rivals.Length == 0 && !game.Rivals.Any() && Other().IsRed && !Other().Def.IsAttackable && !game.IsRed, "someone who follows Discord has a red name and cannot attack someone who does not");
        Hit(50);
        friend.Tell(Msg.RivalFall, w => { w.Write(id); w.Write(0); });
        await Wait(.5);
        Check(me.Hp == me.MaxHp && !Shown("has been slain"), "their blows are not passed on");
        game.SelectTarget(Other());
        game.ToggleAutoAttack();
        Check(!game.Combat.IsAutoAttacking, "nor can the player attack them");

        // The priest's work, as the script on the server does it.
        me.FollowsDiscord = true;
        await Until(() => game.Rivals.Any() && rivals.Contains(id), "the two as rivals", 5);
        State(400);
        await Until(() => game.Rivals.Single().MaxHp == 500 && states > 0, "how the two are", 5);
        Check(game.IsRed && Other().Def.IsAttackable && game.Rivals.Single().Hp == 400 && health == me.Hp && Shown("You follow Discord"), "two who follow Discord can attack each other, and know how the other is");
        Check(!game.Combat.HasEngagedEnemy(), "meeting a rival is no fight yet");
        await Picture("3u-rival", .3);

        Turn(true, 25);
        await Until(() => !game.Rivals.Any() && rivals.Length == 0, "the end by levels", 5);
        Check(!Other().Def.IsAttackable, "five levels apart they cannot");
        Turn(true, 16);
        await Until(() => game.Rivals.Any(), "four levels", 5);
        State(400);
        await Until(() => game.Rivals.Single().MaxHp == 500, "the friend's health", 5);

        // Blows and spells of the player.
        game.SelectTarget(null);
        game.SelectTarget(Other());
        app.World.Player.SetFacingYaw(Mathf.Atan2(Other().WorldX - here.X, Other().WorldZ - here.Z));
        game.ToggleAutoAttack();
        Check(game.Combat.IsAutoAttacking, "auto-attack works on a rival");
        await Until(() => struck > 0, "a blow on the friend", 30);
        Check(game.Combat.HasEngagedEnemy(), "and is a fight");
        game.ToggleAutoAttack();
        me.SetAllAbilities(true);
        var root = AbilityDatabase.All.First(a => a.Spell is { } s && s.Name == "Root");
        for (int i = 0; i < 6 && taken == null; i++)
        {
            game.Combat.TryUseAbility(root.Id, game.Rivals.Single());
            await Wait(root.CastTimeSeconds + 1);
        }
        me.SetAllAbilities(false);
        Check(taken is { IsRoot: true }, "a spell takes hold of the friend: " + taken?.Name);

        // Blows of the friend, and the last one.
        me.RestoreAll();
        int full = me.Hp;
        Hit(10);
        await Until(() => me.Hp <= full - 10, "the friend's blow", 5);
        me.RestoreAll();
        Hit(90, melee: false);
        await Until(() => me.Hp < full, "the friend's spell", 5);
        Check(full - me.Hp is >= 55 and <= 60, $"a spell does two thirds to a player ({full - me.Hp} of 90)");
        me.RestoreAll();
        game.Combat.AddCoins(1234);
        int coins = game.Combat.CoinsCopper;
        long debt = me.ExperienceDebt;
        Hit(90_000);
        await Until(() => prize != null, "the friend's prize", 5);
        Check(!me.IsAlive && prize == ("Firsty", coins) && game.Combat.CoinsCopper == 0 && me.ExperienceDebt == debt && Shown("Firsty has been slain by Second"), $"the killer takes the coin, and the dead owe no experience ({prize}, {coins})");
        Check(game.Graves.All.Any(c => c.Owner == "Firsty" && c.Copper == 0), "their belongings stay on a corpse");
        await Until(() => me.IsAlive, "the player's return", 15);

        // A poison kills too, and a creature's last blow still costs experience.
        walk(app.World!.Player!.GlobalPosition + new Vector3(2, 0, 0));
        await Until(() => game.Rivals.Any(), "the rival again", 5);
        await Wait(.6);
        prize = null;
        me.SetHp(20);
        Blow(DuelBlow.Enchant, w => SharedZone.WriteEffect(w, new ActiveEffect { Id = "test_killing", Name = "Test Poison", IsDebuff = true, HpPerTick = -5000, DurationSeconds = 60, RemainingSeconds = 60 }));
        await Until(() => prize != null, "the end by poison", 12);
        Check(!me.IsAlive && me.ExperienceDebt == debt, "a rival's poison kills and counts as theirs");
        await Until(() => me.IsAlive, "the player's next return", 15);
        game.Combat.AddCoins(77);
        prize = null;
        app.Online!.Tell(Msg.RivalFall, w => { w.Write(friend.Id); w.Write(5); });
        await Until(() => game.Combat.CoinsCopper == 82, "the coin back", 5);
        Check(prize == null, "nobody gets coin for a kill that was none");
        game.Combat.GiveLife();
        Check(me.ExperienceDebt > debt && game.Combat.CoinsCopper == 0 && game.Graves.All.Any(c => c.Copper == 82), "any other death costs experience as before");
        await Until(() => me.IsAlive, "the player's third return", 15);

        // Peace: by the group, by the priest, by the host.
        walk(app.World!.Player!.GlobalPosition + new Vector3(2, 0, 0));
        await Until(() => game.Rivals.Any(), "the rival once more", 5);
        game.ChatInput("/invite Second");
        await Wait(.5);
        friend.Tell(Msg.PartyAnswer, w => w.Write(true));
        await Until(() => !game.Rivals.Any() && rivals.Length == 0, "peace in a group", 5);
        Check(!Other().Def.IsAttackable, "members of a group cannot attack each other");
        void Help() => app.Online!.Tell(Msg.Aid, w => { w.Write(friend.Id); w.Write((byte)AidKind.Heal); w.Write("minor_healing"); w.Write(5); });
        Help();
        await Until(() => helped == 1, "help among the same", 5);
        me.FollowsDiscord = false;
        await Until(() => !game.IsRed, "the way back to Order", 5);
        Help();
        await Wait(.6);
        Check(helped == 1 && Shown("no longer attack you"), "someone who keeps to Order cannot help someone who does not");
        game.ChatInput("/leave");
        await Wait(1.5);
        Check(!game.Rivals.Any(), "back in Order nobody can attack the player");
        Turn(false);
        Tell("killing everyone");
        await Until(() => game.Rivals.Any() && rule is { Rule: PlayerKilling.Everyone, Red: true }, "a server where everyone can", 5);
        Turn(false, 5);
        me.SetLevel(5);
        await Until(() => !game.Rivals.Any() && !rule.Red, "the safety of beginners", 5);
        Check(true, "where everyone can be attacked, beginners cannot");
        me.SetLevel(20);
        Turn(true);
        me.FollowsDiscord = true;
        await Until(() => game.Rivals.Any(), "rivals", 5);
        Tell("killing off");
        await Until(() => !game.Rivals.Any() && rule is { Rule: PlayerKilling.Off, Red: false }, "peace by the host", 5);
        Hit(50);
        await Wait(.5);
        Check(!Other().IsRed, "the host can switch it off");
        Tell("killing choice");
        await Until(() => game.Rivals.Any(), "the first rule again", 5);

        // A duel between rivals still spares the loser.
        friend.Tell(Msg.DuelAsk, w => w.Write(id));
        await Until(() => game.DuelPrompt.Visible, "a challenge", 5);
        game.DuelPrompt.JoinForTest.EmitSignal(BaseButton.SignalName.Pressed);
        await Until(() => game.Combat.Foe != null && !game.Rivals.Any(), "a duel between rivals", 5);
        friend.Tell(Msg.DuelBlow, w => { w.Write((byte)DuelBlow.Hit); w.Write(90_000); w.Write(true); });
        await Until(() => game.Combat.Foe == null, "its end", 5);
        Check(me is { Hp: 1, IsAlive: true }, "a duel between rivals spares the loser");
        await Until(() => game.Rivals.Any(), "rivals after the duel", 5);
        me.FollowsDiscord = false;
        me.RestoreAll();
    }
}
