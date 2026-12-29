using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Net;
using CampCheck.UI;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Player killing: who can attack whom, blows both ways, and what death by a player costs. CAMP_CHECK_ONLINE_ONLY=killing with --self-test.</summary>
internal static class KillingChecks
{
    internal static async Task Online(CampCheckApp app, OnlineClient friend, PlayerLook look, Func<Task<OnlineClient>> logIn, Func<OnlineClient, PlayerLook, Task<string?>> enter, Action<Vector3> walk, Action<string> Tell, Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until, Func<double, Task> Wait, Func<string, double, Task> Picture)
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
        TeamRule teams = TeamRule.None;
        bool late = false;
        string corpse = "", gift = "";
        List<string> goods = [];
        (string Killer, int Lost)? absence = null;
        int onPet = 0;
        void Listen(Msg kind, BinaryReader r)
        {
            switch (kind)
            {
                case Msg.Rivals:
                    told++;
                    var word = (PlayerKilling)r.ReadByte();
                    teams = (TeamRule)r.ReadByte();
                    r.ReadBoolean();
                    rule = (word, r.ReadBoolean());
                    rivals = Enumerable.Range(0, r.ReadUInt16()).Select(_ => r.ReadUInt16()).ToArray();
                    break;
                case Msg.RivalState: r.ReadUInt16(); states++; health = r.ReadInt32(); break;
                case Msg.RivalFall:
                    prize = (r.ReadString(), r.ReadInt32());
                    late = r.ReadBoolean();
                    corpse = r.ReadString();
                    goods = Enumerable.Range(0, r.ReadByte()).Select(_ => { string item = r.ReadString(); r.ReadUInt16(); return item; }).ToList();
                    break;
                case Msg.RivalAbsence: absence = (r.ReadString(), r.ReadInt32()); break;
                case Msg.RivalGift: r.ReadString(); r.ReadString(); gift = r.ReadText(); break;
                case Msg.RivalBlow:
                    r.ReadUInt16();
                    switch ((DuelBlow)r.ReadByte())
                    {
                        case DuelBlow.Hit: struck += r.ReadInt32(); break;
                        case DuelBlow.OnPet | DuelBlow.Hit: onPet += r.ReadInt32(); break;
                        case DuelBlow.Enchant: taken = SharedZone.ReadEffect(r); break;
                    }
                    break;
            }
        }
        friend.Quarrelled += Listen;
        friend.Partied += (kind, _) => { if (kind == Msg.Aid) helped++; };
        void State(int hp) => friend.Tell(Msg.RivalState, w =>
        {
            w.Write(hp); w.Write(500); w.Write(50);
            for (int i = 0; i < CombatEngine.Resists; i++) w.Write(0);
            w.Write((byte)0);
        });
        void Blow(DuelBlow kind, Action<BinaryWriter> body) => friend.Tell(Msg.RivalBlow, w => { w.Write(id); w.Write((byte)kind); body(w); });
        void Fall(int copper, ushort? to = null) => friend.Tell(Msg.RivalFall, w => { w.Write(to ?? id); w.Write(copper); w.Write("a corpse"); w.Write((byte)0); });
        void Hit(int amount, bool melee = true) => Blow(DuelBlow.Hit, w => { w.Write(amount); w.Write(melee); w.Write(false); });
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
        Fall(0);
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
        app.Online!.Tell(Msg.RivalFall, w => { w.Write(friend.Id); w.Write(5); w.Write("nothing"); w.Write((byte)0); });
        await Until(() => game.Combat.CoinsCopper == 82, "the coin back", 5);
        Check(prize == null, "nobody gets coin for a kill that was none");
        game.Combat.GiveLife();
        Check(me.ExperienceDebt > debt && game.Combat.CoinsCopper == 0 && game.Graves.All.Any(c => c.Copper == 82), "any other death costs experience as before");
        await Until(() => me.IsAlive, "the player's third return", 15);

        await Pets();
        await Items();
        await Leaving();
        await Teams();

        // Peace: by the group, by the priest, by the host.
        walk(app.World!.Player!.GlobalPosition + new Vector3(2, 0, 0));
        await Until(() => game.Rivals.Any(), "the rival once more", 5);
        game.ChatInput("/invite Second");
        await Wait(.5);
        friend.Tell(Msg.PartyAnswer, w => w.Write(true));
        await Until(() => !game.Rivals.Any() && rivals.Length == 0, "peace in a group", 5);
        Check(!Other().Def.IsAttackable, "members of a group cannot attack each other");
        void Help() => app.Online!.Tell(Msg.Aid, w => { w.Write(friend.Id); w.Write((byte)AidKind.Heal); w.Write("minor_healing"); w.Write(5); w.Write(false); });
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
        friend.Tell(Msg.DuelBlow, w => { w.Write((byte)DuelBlow.Hit); w.Write(90_000); w.Write(true); w.Write(false); });
        await Until(() => game.Combat.Foe == null, "its end", 5);
        Check(me is { Hp: 1, IsAlive: true }, "a duel between rivals spares the loser");
        await Until(() => game.Rivals.Any(), "rivals after the duel", 5);
        me.FollowsDiscord = false;
        me.RestoreAll();
        await Wars();

        async Task Met(string what)
        {
            await Until(() => me.IsAlive && !app.Entering, "the player alive, " + what, 20);
            walk(app.World!.Player!.GlobalPosition + new Vector3(2, 0, 0));
            await Until(() => game.Rivals.Any() && rivals.Contains(id), "the rival, " + what, 8);
            State(400);
            await Until(() => game.Rivals.Single().MaxHp == 500, "the friend's health, " + what, 5);
            me.RestoreAll();
        }

        async Task Pets()
        {
            await Met("with a pet");
            void Pet(PetLook pet) => friend.Tell(Msg.Pet, w => { w.Write((byte)0); pet.Write(w); });
            void Goes() { var at = app.World!.Player!.GlobalPosition; friend.Tell(Msg.PetMoves, w => PetMove.WriteAll(w, (uint)Time.GetTicksMsec(), [new(0, at.X + 1, at.Y, at.Z, 0, false, 0)]), steady: false); }
            var wolf = new PetLook("Fang", "wol", 0, 12, 70, 4, false, 0);
            Pet(wolf);
            Goes();
            await Until(() => game.RivalPets.Any(), "the friend's pet", 5);
            var actor = game.OtherPets.Single();
            Check(game.RivalPets.Single() is { Hp: 70 } && actor.Def.IsAttackable, "a rival's pet can be attacked");
            game.SelectTarget(actor);
            var here = app.World!.Player!;
            await Wait(.5);
            here.SetFacingYaw(Mathf.Atan2(actor.WorldX - here.GlobalPosition.X, actor.WorldZ - here.GlobalPosition.Z));
            int before = struck;
            game.ToggleAutoAttack();
            for (int i = 0; i < 30 && onPet == 0; i++) { Goes(); await Wait(1); }
            Check(onPet > 0 && struck == before && game.FightsRival, $"blows on it reach its owner's game as blows on the pet ({onPet})");
            if (game.Combat.IsAutoAttacking) game.ToggleAutoAttack();
            Pet(wolf with { Health = 0 });
            await Until(() => !game.RivalPets.Any(), "the end of the pet", 5);
            Pet(PetLook.None);
            Check(!actor.Def.IsAttackable, "a dead one is left alone");

            var own = new PetState { Name = "Rex", TemplateId = "test:Rex", Level = 20, MaxHp = 300, Hp = 300 };
            game.Combat.ShowPet(own);
            Blow(DuelBlow.OnPet | DuelBlow.Hit, w => { w.Write(40); w.Write(true); w.Write(false); });
            await Until(() => own.Hp is > 200 and < 300, "the blow on the player's pet", 5);
            await Wait(.3);
            Check(me.Hp == me.MaxHp && own.Target == game.Rivals.Single(), "the player's pet is hurt instead of the player, and fights back");
            Blow(DuelBlow.OnPet | DuelBlow.Hit, w => { w.Write(9000); w.Write(true); w.Write(false); });
            await Until(() => game.Combat.Pet == null, "the death of the player's pet", 5);
            Check(me.IsAlive, "and can be killed");
        }

        async Task Items()
        {
            Tell("killing items on");
            await Wait(1);
            await Met("for an item");
            me.Inventory.Root = new() { Slots = new InventoryItem?[12] };
            me.Inventory.Overflow.Clear();
            var bag = ItemDatabase.Get("field_pouch")!;
            var free = ItemDatabase.All.First(i => i is { IsNoDrop: false, BagSlots: 0, IsLore: false, StackLimit: <= 1 });
            var other = ItemDatabase.All.Last(i => i is { IsNoDrop: false, BagSlots: 0, IsLore: false, StackLimit: <= 1 });
            var bound = ItemDatabase.All.First(i => i is { IsNoDrop: true, BagSlots: 0 });
            me.Inventory.Receive(new InventoryItem { Id = free.Id });
            me.Inventory.Receive(new InventoryItem { Id = other.Id });
            me.Inventory.Receive(new InventoryItem { Id = bound.Id });
            me.Inventory.Receive(new InventoryItem { Id = bag.Id, Slots = [new InventoryItem { Id = free.Id }, .. new InventoryItem?[bag.BagSlots - 1]] });
            string? blade = me.EquippedItemIds.GetValueOrDefault(EquipSlot.MainHand);
            prize = null;
            game.ChatInput("/pvp");
            Check(Shown("one item that you wear or carry"), "/pvp tells that an item can be taken");
            await Until(() => game.Rivals.Any(), "the rival", 5);
            Hit(90_000);
            await Until(() => prize != null, "the prize with items", 5);
            Check(goods.Count(g => g == free.Id) == 1 && !goods.Contains(bound.Id) && !goods.Contains(bag.Id) && (blade == null || goods.Count(g => g == blade) == 0), $"the killer may choose from {goods.Count} things, but not weapons, bags, what is in them, or No Drop items");
            var body = game.Graves.All.First(c => c.Id == corpse);
            friend.Tell(Msg.RivalTake, w => { w.Write(corpse); w.Write(bound.Id); });
            await Wait(.6);
            Check(gift == "" && body.Pack.AllIds().Contains(bound.Id), "nothing else is handed over");
            // For a moment that item is all there is, so that taking it empties the corpse.
            var (gear, coins, pack) = (body.Gear, body.Copper, body.Pack);
            body.Gear = [];
            body.Copper = 0;
            body.Pack = new Inventory();
            int free1 = Array.FindIndex(pack.Root.Slots, i => i?.Id == free.Id);
            (body.Pack.Root.Slots[0], pack.Root.Slots[free1]) = (pack.Root.Slots[free1], null);
            var spot = new Vector3(body.X, body.Y, body.Z);
            int marked = game.Tombstones.Places.Count(p => p == spot);
            Check(marked > 0, "a tombstone on the map while something is on the corpse");
            friend.Tell(Msg.RivalTake, w => { w.Write(corpse); w.Write(free.Id); });
            await Until(() => gift.Contains(free.Id), "the item", 5);
            await Wait(.2);
            // Earlier corpses may lie on the same spot.
            Check(body.IsEmpty && game.Tombstones.Places.Count(p => p == spot) == marked - 1, $"which goes when the killer takes the last thing ({marked} there before)");
            (body.Gear, body.Copper, body.Pack) = (gear, coins, pack);
            Check(body.Pack.AllIds().Count(i => i == free.Id) == 1 && Shown("from your corpse"), "the item leaves the corpse, and the one in the bag stays");
            gift = "";
            friend.Tell(Msg.RivalTake, w => { w.Write(corpse); w.Write(goods.First(g => g != free.Id)); });
            await Wait(.6);
            Check(gift == "", "there is only one");

            // The other way around: the player wins, and chooses in the window.
            await Met("for the player's prize");
            app.Online!.Tell(Msg.RivalBlow, w => { w.Write(friend.Id); w.Write((byte)DuelBlow.Hit); w.Write(1); w.Write(true); w.Write(false); });
            await Wait(.3);
            friend.Tell(Msg.RivalFall, w => { w.Write(id); w.Write(50); w.Write("their corpse"); w.Write((byte)1); w.Write(free.Id); w.Write((ushort)1); });
            await Until(() => game.Spoils.Visible, "the window", 5);
            await Picture("3w-spoils", .3);
            Check(game.Spoils.GoodsForTest.SequenceEqual([free.Id]), "the player sees what there is to take");
            ushort asker = 0;
            void Asked(Msg kind, BinaryReader r) { if (kind == Msg.RivalTake) asker = r.ReadUInt16(); }
            friend.Quarrelled += Asked;
            int had = me.Inventory.AllIds().Count(i => i == free.Id);
            game.Spoils.ButtonForTest(0).EmitSignal(BaseButton.SignalName.Pressed);
            await Until(() => asker == id, "the choice", 5);
            friend.Quarrelled -= Asked;
            friend.Tell(Msg.RivalGift, w => { w.Write(id); w.Write("their corpse"); w.WriteText($"[{{\"Id\":\"{free.Id}\",\"Count\":1}}]"); });
            await Until(() => me.Inventory.AllIds().Count(i => i == free.Id) == had + 1, "the item for the player", 5);
            Check(!game.Spoils.Visible, "and gets it");
            Tell("killing items off");
        }

        async Task Leaving()
        {
            await Met("who leaves");
            Hit(1);
            await Until(() => game.FightsRival, "a fight", 5);
            game.ChatInput("/camp");
            await Wait(.5);
            Check(app.World?.Gameplay == game && !app.Entering, "nobody camps in the middle of a fight");
            friend.Close();
            await Until(() => Shown("has left in the middle of a fight"), "the body", 8);
            await Wait(1.5);
            Check(game.OtherPlayers.Any() && game.Rivals.Any(), "whoever quits in a fight stays behind as a body");
            void Strike(int amount) => app.Online!.Tell(Msg.RivalBlow, w => { w.Write(friend.Id); w.Write((byte)DuelBlow.Hit); w.Write(amount); w.Write(true); w.Write(false); });
            Strike(100);
            await Until(() => game.Rivals.Single().Hp == 300, "the wound", 5);
            absence = null;
            await Return();
            await Until(() => absence != null, "word of the wound", 6);
            Check(absence == ("", 100) && game.OtherPlayers.Count() == 1, "back again, they have lost what the body lost, and there is only one of them");

            await Met("who leaves again");
            Hit(1);
            await Wait(.5);
            friend.Close();
            await Until(() => game.Chat.Texts.Count(t => t.Contains("has left in the middle of a fight")) == 2, "the second body", 8);
            Strike(5000);
            await Until(() => Shown("What Second owes you"), "the death of the body", 5);
            Check(Shown("Second has been slain by Firsty") && !game.Rivals.Any(r => r.IsAlive), "the body can be killed");
            await Until(() => !game.OtherPlayers.Any(), "the body's end", 15);
            absence = null;
            int purse = game.Combat.CoinsCopper;
            await Return();
            await Until(() => absence != null, "word of the death", 6);
            Check(absence == ("Firsty", 0), "its owner hears of it on the way back");
            Fall(321, 0);
            await Until(() => game.Combat.CoinsCopper == purse + 321, "the late prize", 5);
            Check(true, "and the coin follows then");
            Fall(321, 0);
            await Wait(.5);
            Check(game.Combat.CoinsCopper == purse + 321, "only once");

            // What the player's own game does when it hears the same.
            await Met("after all that");
            long debt = me.ExperienceDebt;
            game.HearAbsenceForTest("Second", 0);
            await Until(() => !me.IsAlive, "the player's late death", 5);
            Check(me.ExperienceDebt == debt && Shown("Second has slain you"), "a player whose body was killed dies on the way back, without owing experience");
        }

        async Task Return()
        {
            friend = await logIn();
            friend.Quarrelled += Listen;
            friend.Partied += (kind, _) => { if (kind == Msg.Aid) helped++; };
            told = 0;
            Check(await enter(friend, look) == null, "the friend comes back");
        }

        async Task Wars()
        {
            void Ask(GuildAct act, string text, byte? days = null) => friend.Tell(Msg.GuildAsk, w => { w.Write((byte)act); w.Write(text); if (days is { } d) w.Write(d); });
            Turn(false, 40);
            await Until(() => !game.Rivals.Any() && !game.IsRed, "two who keep to Order", 5);
            game.ChatInput("/guildcreate Red Hand");
            Ask(GuildAct.Create, "Blue Shield");
            await Until(() => game.GuildName == "Red Hand" && Other().Title.Contains("Blue Shield"), "two guilds", 5);
            game.ChatInput("/guildwar 15 Blue Shield");
            await Until(() => Shown("lasts 1 to 14 days"), "the longest war", 5);
            game.ChatInput("/guildwar 3 Nobody Here");
            await Until(() => Shown("There is no guild called Nobody Here"), "a guild that is none", 5);
            game.ChatInput("/guildwar 3 blue shield");
            await Until(() => Shown("You challenge Blue Shield to a war of 3 days"), "the challenge", 5);
            await Wait(1.5);
            Check(!game.Rivals.Any() && rivals.Length == 0, "one leader alone starts no war");
            Ask(GuildAct.War, "Red Hand", 5);
            await Until(() => Shown("Blue Shield challenges your guild to a war of 5 days"), "other days", 5);
            await Wait(1.2);
            Check(!game.Rivals.Any(), "nor do two who want different lengths");
            game.ChatInput("/guildwar Blue Shield 5");
            await Until(() => game.Rivals.Any() && rivals.Contains(id), "the war", 5);
            Check(Other().Def.IsAttackable && !Other().IsRed && !game.IsRed && Shown("at war with Blue Shield for 5 days"), "guilds at war can attack each other, twenty levels apart and without Discord");
            game.ChatInput("/pvp");
            Check(Shown("Your guild is at war with Blue Shield. Its members"), "/pvp tells of it");
            State(400);
            await Until(() => game.Rivals.Single().MaxHp == 500, "the enemy's health", 5);
            int full = me.Hp;
            Hit(5);
            await Until(() => me.Hp < full, "a blow in the war", 5);
            game.GuildPanel.Open(GuildTab.History);
            await Until(() => game.GuildPanel.ViewForTest is { Wars.Count: 1 }, "the war in the window", 5);
            await Picture("3x-guild-war", .3);
            game.GuildPanel.Close();
            Tell("killing off");
            await Until(() => !game.Rivals.Any(), "no wars on such a server", 5);
            Tell("killing choice");
            await Until(() => game.Rivals.Any(), "the war again", 5);
            Ask(GuildAct.Peace, "");
            await Until(() => Shown("Blue Shield offers your guild peace"), "the offer of peace", 5);
            await Wait(1.2);
            Check(game.Rivals.Any(), "one leader alone ends no war");
            game.ChatInput("/guildpeace");
            await Until(() => !game.Rivals.Any() && rivals.Length == 0 && Shown("have made peace"), "peace", 5);
            Check(!Other().Def.IsAttackable, "peace ends it for both");
            // A guild that ends takes its wars along.
            game.ChatInput("/guildwar 1 Blue Shield");
            Ask(GuildAct.War, "Red Hand", 1);
            await Until(() => game.Rivals.Any(), "a second war", 5);
            Ask(GuildAct.Delete, "Blue Shield");
            await Until(() => !game.Rivals.Any() && Shown("because that guild is no more"), "the end of a guild", 5);
            Check(true, "a war ends with one of the guilds");
        }

        async Task Teams()
        {
            Tell("killing teams race");
            await Until(() => teams == TeamRule.Race && !game.Rivals.Any(), "teams by race", 5);
            Check(!Other().Def.IsAttackable, "members of a team cannot attack each other");
            game.ChatInput("/pvp");
            Check(Shown("Your team: "), "/pvp tells the team");
            var kin = look;
            byte foe = PlayerTeams.Of(TeamRule.Race, game.LookNow()) == 4 ? (byte)RaceId.Human : (byte)RaceId.Troll;
            friend.Look(look = look with { Race = foe, Level = 28 });
            await Until(() => game.Rivals.Any(), "somebody of another team", 5);
            Check(Other().Def.IsAttackable, "other teams can, up to eight levels apart");
            game.ChatInput("/invite Second");
            await Until(() => Shown("belongs to another team"), "the refusal", 5);
            Check(true, "different teams do not group");
            int was = helped;
            app.Online!.Tell(Msg.Aid, w => { w.Write(friend.Id); w.Write((byte)AidKind.Heal); w.Write("minor_healing"); w.Write(5); w.Write(false); });
            await Wait(.5);
            Check(helped == was, "nor help each other");
            friend.Look(look = look with { Level = 29 });
            await Until(() => !game.Rivals.Any(), "nine levels", 5);
            Tell("killing teams deity");
            byte god = PlayerTeams.Of(TeamRule.Deity, game.LookNow()) == 3 ? (byte)DeityId.Tunare : (byte)DeityId.Innoruuk;
            friend.Look(look = look with { Deity = god, Level = 60 });
            await Until(() => teams == TeamRule.Deity && game.Rivals.Any(), "teams by deity", 5);
            Check(true, "teams by deity fight whatever their levels");
            Tell("killing teams off");
            await Until(() => teams == TeamRule.None && !game.Rivals.Any(), "the end of the teams", 5);
            friend.Look(look = kin);
            await Until(() => game.Rivals.Any(), "everybody for themselves", 5);
        }
    }
}
