using CampCheck.Game;
using CampCheck.Game.Combat;
using CampCheck.Shared;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Melody goes on in the next zone, on the normal way and with the debug teleport, and the songs still last. CAMP_CHECK_MELODY_ONLY=1, CAMP_CHECK_ONLINE_ONLY=melody.</summary>
internal static class SongTravelChecks
{
    internal static async Task Run(CampCheckApp app, Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until, bool teleports)
    {
        GameplaySession Game() => app.World!.Gameplay!;
        string[] songs = [AbilityDatabase.All.First(a => a.IsSong && a.Spell?.Id == 1750).Id, "bard_selos_accelerando", AbilityDatabase.All.First(a => a.IsSong && a.Spell?.Id == 7).Id];
        void Ready()
        {
            Game().Character.SetLevel(60);
            SkillDatabase.SetAllSkillsToCap(Game().Character);
            foreach (string id in songs) Game().Character.LearnAbility(id);
        }
        Game().Combat.StopSong();
        Ready();
        for (int i = 0; i < CombatEngine.MelodySlotCount; i++) Game().Combat.SetMelodySlot(i, songs.ElementAtOrDefault(i));
        Game().Combat.ToggleMelody();
        async Task Holds(string way)
        {
            var me = Game().Character;
            await Until(() => me.IsLevitating && me.IsInvisible && me.RunSpeedPercent >= 65, "the Song of Travel " + way, 30);
            ulong end = Time.GetTicksMsec() + 14000;
            int lost = 0;
            while (Time.GetTicksMsec() < end)
            {
                await app.ToSignal(app.GetTree(), SceneTree.SignalName.ProcessFrame);
                if (!me.IsLevitating || !me.IsInvisible || me.RunSpeedPercent < 65) lost++;
            }
            Check(lost == 0 && Game().Combat.IsMelodyEnabled, $"{way}: speed, floating and hiding stay while Melody goes round ({lost} frames without)");
        }
        await Holds("before the way");
        async Task Go(string how, Func<string, Task> travel)
        {
            string from = app.World!.ZoneCode, to = from == "gfaydark" ? "butcher" : "gfaydark";
            var before = Game();
            var heard = before.Combat.MelodyHeard.ToList();
            await travel(to);
            await Until(() => app.World?.ZoneCode == to && app.World.Gameplay is { } now && now != before, "the other zone", 60);
            var me = Game().Character;
            Check(Game().Combat.IsMelodyEnabled, $"Melody goes on {how}");
            Check(me.RunSpeedPercent >= 65 && me.IsLevitating && me.IsInvisible, $"and the Song of Travel is still there {how}: {me.RunSpeedPercent:0}% faster");
            Check(heard.Count > 0 && heard.All(Game().Combat.MelodyHeard.Contains), "songs that have been heard stay quiet");
            await Holds(how);
        }
        await Go("after a normal change of zone", to => app.TravelAsync(app.World!, to, null));
        if (teleports) await Go("after the debug teleport", to => app.DebugTravelAsync(app.World!, EqAssetsIndex.Load(app.World!.AssetsRoot).Zones[to]));
        Game().Combat.StopSong();
        string other = app.World!.ZoneCode == "gfaydark" ? "butcher" : "gfaydark";
        await app.TravelAsync(app.World, other, null);
        Check(app.World.ZoneCode == other && !Game().Combat.IsMelodyEnabled && Game().Combat.ActiveSong == null, "a Melody that was stopped stays stopped");
    }
}
