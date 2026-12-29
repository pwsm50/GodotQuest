using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Net;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Bard songs with an instrument on a creature of a server. CAMP_CHECK_ONLINE_ONLY=songs runs only this.</summary>
internal static class OnlineSongChecks
{
    internal static async Task Run(CampCheckApp app, Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until, Net.OnlineClient friend, Func<Vector3, Net.PlayerMove> near)
    {
        var game = app.World!.Gameplay!;
        await Until(() => game.HasCreatures, "the server's creatures", 30);
        game.Character.SetAllAbilities(true);
        game.Character.SetLevel(50);
        SkillDatabase.SetAllSkillsToCap(game.Character);
        foreach (string song in new[] { SkillDatabase.Stringed, SkillDatabase.Brass }) game.Character.SetSkill(song, 200);
        game.Character.RestoreAll();
        game.Character.DebugUnkillable = true;
        var npc = game.Content.Npcs.Where(n => n.IsRemote && n.IsAlive && n.Def.Kind == NpcKind.Mob && n.Route == null && game.MobOf(n) is { MaxHp: > 100, Owner: null, Raid: null, Aggroed: false, IsAttackable: true })
            .MaxBy(n => game.MobOf(n)!.MaxHp)!;
        var mob = game.MobOf(npc)!;
        app.World.Player!.TeleportTo(new Vector3(npc.WorldX - 2.5f, npc.WorldY + .1f, npc.WorldZ));

        // Anybody can hold this one, and the player here is no bard.
        ItemDef mandolin = ItemDatabase.All.First(i => i is { Name: "A Mandolin", Tune.Tenths: 20 });
        int Wound() => -mob.Effects.Where(e => e.Id == "song:bard_chords_of_dissonance").Select(e => e.HpPerTick).FirstOrDefault();
        async Task<int> Sing()
        {
            int before = Wound();
            // A bash or a kick of the guards nearby breaks a song that is being started. The player begins again, as a person would.
            await Until(() =>
            {
                if (!game.Combat.IsCasting && game.Combat.ActiveSongName == "") game.Combat.TryUseAbility("bard_chords_of_dissonance");
                return Wound() > 0 && Wound() != before;
            }, "the song to take hold", 40);
            return Wound();
        }
        // What the server takes from the creature. It heals a little between the ticks, so the largest step counts.
        async Task<int> Lost()
        {
            int last = mob.Hp, most = 0;
            await Until(() => { most = Math.Max(most, last - mob.Hp); last = mob.Hp; return most >= Wound() - 1 && most > 0; }, "the server's tick", 15);
            return most;
        }
        if (game.Character.GetEquippedItem(EquipSlot.OffHand) != null) game.Character.Unequip(EquipSlot.OffHand);
        int whole = mob.Hp, voice = await Sing();
        ulong landed = Time.GetTicksMsec();
        await Until(() => mob.Hp <= whole - voice, "the first wound, with the song's landing", 2);
        Check(true, $"the song wounds as it lands, {Time.GetTicksMsec() - landed} ms after this game sang it");
        int taken = await Lost();
        Check(voice == 14 && taken == 14, $"Chords of Dissonance by voice takes {taken} of {voice} from {npc.Name} on the server");
        game.Combat.StopSong();
        Check(game.Character.Equip(mandolin.Id), "the player takes a mandolin");
        int played = await Sing();
        taken = await Lost();
        Check(played == 28 && taken == 28, $"and with a mandolin {taken} of {played}");
        game.Combat.StopSong();

        // The singer's game says how strong the song is, and the game of whoever hears it works it out.
        var selo = AbilityDatabase.Get("bard_selos_accelerando")!;
        void Hear(float power) => friend.Tell(Net.Msg.Aid, w => { w.Write(app.Online!.Id); w.Write((byte)Net.AidKind.Spell); w.Write(selo.Id); w.Write(power); w.Write(false); w.Write(0); w.Write(0); w.Write(0); w.Write(false); });
        float Running() => game.Character.ActiveEffects.FirstOrDefault(e => e.Id == "song:" + selo.Id)?.RunSpeedPct ?? 0f;
        Hear(1f);
        await Until(() => Running() > 0f, "a friend's running song", 5);
        float walked = Running();
        Hear(2f);
        await Until(() => Running() > walked, "the friend's drum", 5);
        Check(Running() == (int)walked * 2, $"another player's Selo's Accelerando makes {walked:0}% by voice and {Running():0}% with a drum");
        // And the own song, played for the group.
        var heard = new List<(string Song, float Power)>();
        friend.Partied += (kind, r) =>
        {
            if (kind != Net.Msg.Aid) return;
            r.ReadUInt16(); r.ReadUInt16();
            if ((Net.AidKind)r.ReadByte() == Net.AidKind.Spell) heard.Add((r.ReadString(), r.ReadSingle()));
        };
        friend.Tell(Net.Msg.PartyAsk, w => { w.Write((byte)Net.PartyAct.Invite); w.Write(game.Character.Name); w.Write(""); w.Write(0); });
        await Until(() => game.Invitation.Visible, "the friend's invitation", 5);
        game.Invitation.JoinForTest.EmitSignal(BaseButton.SignalName.Pressed);
        await Until(() => game.Parties.Own?.Members.Count == 2, "the group", 5);
        var stand = app.World.Player.GlobalPosition;
        friend.Jump(stand, "check");
        friend.Move(near(stand));
        var hymn = AbilityDatabase.All.First(a => a.Spell?.Id == 7 && a.IsSong);
        await Until(() =>
        {
            if (!game.Combat.IsCasting && game.Combat.ActiveSongName == "") game.Combat.TryUseAbility(hymn.Id);
            return heard.Count > 0;
        }, "the hymn for the group", 40);
        Check(heard[0] == (hymn.Id, 2f), $"the own {hymn.Name} reaches the friend at {heard[0].Power:0.0} times its strength with a mandolin");
        game.Combat.StopSong();
    }

    /// <summary>An area song passes over a guard at peace and one who fights a stranger, but not one who fights the player. CAMP_CHECK_ONLINE_ONLY=songguards runs only this.</summary>
    internal static async Task Guards(CampCheckApp app, OnlineClient friend, Action<Vector3> walk, Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until)
    {
        const string Song = "bard_chords_of_dissonance";
        var game = app.World!.Gameplay!;
        await Until(() => game.HasCreatures, "the server's creatures", 30);
        game.Character.SetAllAbilities(true);
        game.Character.SetLevel(50);
        SkillDatabase.SetAllSkillsToCap(game.Character);
        game.Character.RestoreAll();
        game.Character.DebugUnkillable = true;
        var guard = game.Content.Npcs.Where(n => n.IsRemote && n.IsAlive && n.Def.IsPeacefulGuard && game.MobOf(n) is { IsGuard: true, Aggroed: false }).MinBy(n => n.Def.Level)!;
        var law = game.MobOf(guard)!;
        int sounded = 0, felt = 0;
        game.Combat.AreaStruck += (ability, _, _) => { if (ability.Id == Song) sounded++; };
        // A guard who resists was reached as well.
        game.Combat.Message += text => { if (text.StartsWith(guard.Name + " resisted your ")) felt++; };
        bool Reached() => felt > 0 || law.Effects.Any(e => e.Id == "song:" + Song);
        void Beside() => app.World.Player!.TeleportTo(new Vector3(guard.WorldX - 2.5f, guard.WorldY + .1f, guard.WorldZ));
        async Task Sing(int times)
        {
            sounded = 0;
            await Until(() =>
            {
                Beside();
                if (!game.Combat.HasActiveSong && !game.Combat.IsSongCasting) game.Combat.TryUseAbility(Song);
                return sounded >= times || times > 3 && Reached();
            }, "the song to sound", 40);
        }
        void Hit() => friend.Tell(Msg.Hit, w => { w.Write(guard.Number); w.Write(5); w.Write(false); w.Write(false); w.Write(false); });

        await Sing(3);
        Check(!Reached() && !law.Aggroed && law.Hp == law.MaxHp, $"an area song sounds {sounded} times beside {guard.Name} and leaves it alone, {law.Hp}/{law.MaxHp}");
        walk(new Vector3(guard.WorldX + 3, guard.WorldY, guard.WorldZ));
        await Task.Delay(600);
        Hit();
        await Until(() => law.Aggroed && law.Holder != null, "the guard to turn on the other player", 5);
        await Sing(2);
        Check(!Reached() && law.Aggroed && law.Holder != null, $"{guard.Name} fights a stranger, and the song passes over it");
        // The player joins in, so now it may be hit.
        game.Combat.DamageMob(law, 1, "melee", melee: true);
        await Sing(5);
        Check(Reached(), $"once the player fights {guard.Name}, the song reaches it");
        game.Combat.StopSong();
    }
}
