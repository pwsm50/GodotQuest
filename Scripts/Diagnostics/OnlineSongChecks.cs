using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Bard songs with an instrument on a creature of a server. CAMP_CHECK_ONLINE_ONLY=songs runs only this.</summary>
internal static class OnlineSongChecks
{
    internal static async Task Run(CampCheckApp app, Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until)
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
    }
}
