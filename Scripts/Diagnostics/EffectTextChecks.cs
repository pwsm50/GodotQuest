using System.Reflection;
using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Items;
using CampCheck.UI;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Every buff and debuff says all that it does. CAMP_CHECK_ITEMFX_ONLY=texts, and part of =1. A new property of ActiveEffect fails here
/// until CharacterSheetUI.EffectEffectParts has words for it, or until it is listed below as nothing a player needs to know.
/// </summary>
internal static class EffectTextChecks
{
    // How an effect is kept, shown or resisted, and details of something that has words already.
    private static readonly HashSet<string> Silent =
    [
        "Id", "Name", "Source", "IsDebuff", "DurationSeconds", "RemainingSeconds", "IconGlyph", "FromCreature", "Lines", "Caster", "BiteIn",
        "OutlastsZoning", "SecondSave", "RootLevel", "RootResist", "RootAdjust", "RootHold",
        // Both only say how SlowPct and SnarePct are meant.
        "IsSnare", "OnlySlowsFeet",
    ];

    internal static void Rules(Action<bool, string> Check)
    {
        var mute = new List<string>();
        int told = 0;
        foreach (PropertyInfo property in typeof(ActiveEffect).GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
        {
            if (!property.CanWrite || Silent.Contains(property.Name)) continue;
            var effect = new ActiveEffect { Id = "check", Name = "Check" };
            object? value = property.PropertyType switch
            {
                var t when t == typeof(bool) => true,
                var t when t == typeof(int) => 7,
                var t when t == typeof(float) => 7f,
                var t when t == typeof(string) => "Somebody",
                var t when t == typeof(NightSight) => NightSight.Infravision,
                var t when t == typeof(Dictionary<StatId, int>) => new Dictionary<StatId, int> { [StatId.Charisma] = -7 },
                var t when t == typeof(Dictionary<string, int>) => new Dictionary<string, int> { ["SV_FIRE"] = -7 },
                _ => null,
            };
            if (value != null) property.SetValue(effect, value);
            if (value == null || !Says(effect)) mute.Add(property.Name);
            else told++;
        }
        Check(mute.Count == 0, $"{told} kinds of effects have words{(mute.Count == 0 ? "" : ", but not " + string.Join(", ", mute))}");

        // Each part of each spell alone, so that one that has words does not hide another that has none.
        var spells = ItemSpells.All.Values.Concat(MobClassDatabase.Spells).Concat(AbilityDatabase.All.Select(a => a.Spell).OfType<MobSpell>()).DistinctBy(s => s.Id).ToList();
        var silent = new List<string>();
        var idle = new Dictionary<int, List<string>>();
        int lasting = 0;
        foreach (MobSpell spell in spells)
            foreach (bool onPlayer in new[] { true, false })
            {
                if (Make(spell, onPlayer) is { } whole)
                {
                    lasting++;
                    if (!Says(whole)) silent.Add($"{spell.Name} [{spell.Id}]");
                }
                foreach (MobSpellEffect fx in spell.Effects)
                {
                    MobSpell alone = spell with { Effects = [fx] };
                    if (Make(alone, onPlayer) is not { } part)
                    {
                        if (onPlayer && !spell.IsBeneficial && spell.DurationFormula != 0 && fx.Base != 0) (idle.TryGetValue(fx.Kind, out var list) ? list : idle[fx.Kind] = []).Add(spell.Name);
                    }
                    else if (fx.Value(60, new Random(1)) != 0 && !Says(part)) silent.Add($"{spell.Name} [{spell.Id}], kind {fx.Kind}");
                }
            }
        Check(silent.Count == 0, $"{lasting} lasting effects of {spells.Count} spells say all they do{(silent.Count == 0 ? "" : $", but not {silent.Count}: " + string.Join("; ", silent.Distinct().Take(20)))}");
        foreach (var (kind, names) in idle.OrderBy(i => i.Key)) GD.Print($"ITEMFX   harmful kind {kind} is no lasting effect here: {names.Count}, such as {string.Join(", ", names.Distinct().Take(5))}");

        // Counters by themselves are no effect, but a cure needs them.
        MobSpell? touch = MobClassDatabase.Spells.FirstOrDefault(s => s.Name == "Itraer Vius Touch");
        string text = touch == null ? "" : string.Join(", ", CharacterSheetUI.EffectEffectParts(Make(touch, true)!));
        Check(text.Contains("Blinded") && text.Contains("Curse (9 counters)"), "Itraer Vius Touch: " + text);
        var endless = spells.Where(s => Make(s, true) is { IsBlind: true, DurationSeconds: <= 0 }).Select(s => s.Name).ToList();
        Check(endless.Count == 0, $"no blindness lasts forever{(endless.Count == 0 ? "" : ", but " + string.Join(", ", endless))}");
        Check(touch != null && Make(touch, true)!.DurationSeconds == 300, "that of the Itraer Vius lasts five minutes, 50 ticks");
    }

    /// <summary>The view comes back however blindness ends. Works the same in a private world and on a server.</summary>
    /// <param name="relog">Leaves for character select and comes back, or null where there is none.</param>
    internal static async Task Sight(CampCheckApp app, Action<bool, string> Check, Func<Task>? relog)
    {
        GameplaySession Game() => app.World!.Gameplay!;
        async Task Frames(double seconds = .1) { await app.ToSignal(app.GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout); await app.ToSignal(app.GetTree(), SceneTree.SignalName.ProcessFrame); }
        ActiveEffect Of(string name) => Make(MobClassDatabase.Spells.First(s => s.Name == name), true)!;
        async Task Blind(string name = "Itraer Vius Touch", float left = 300f)
        {
            var effect = Of(name);
            effect.RemainingSeconds = left;
            Game().Character.AddEffect(effect);
            await Frames();
            if (!Game().SeesNothingForTest) Check(false, name + " blinds");
        }
        Game().Character.DebugUnkillable = true;
        Game().Character.ClearEffects();
        await Blind(left: 1f);
        await Frames(1.5);
        Check(!Game().SeesNothingForTest, "sight returns when blindness runs out");
        await Blind(left: 1f);
        await Blind("Sunbeam", 3f);
        await Frames(1.3);
        Check(Game().SeesNothingForTest, "a second blindness goes on when the first is over");
        await Frames(2);
        Check(!Game().SeesNothingForTest, "and sight returns after the second");
        await Blind(left: 2f);
        await Blind();
        await Frames(2.2);
        Check(Game().SeesNothingForTest && Game().Character.ActiveEffects.Count(e => e.IsBlind) == 1, "the same blindness again begins anew");
        var cure = ItemSpells.All.Values.Concat(AbilityDatabase.All.Select(a => a.Spell).OfType<MobSpell>()).First(s => s.DurationFormula == 0 && s.Effects.Any(e => e.Kind == 116 && e.Base <= -9));
        Game().Combat.LandForTest(cure);
        await Frames();
        Check(!Game().SeesNothingForTest, $"sight returns with a cure of the curse ({cure.Name})");

        string here = app.World!.ZoneCode, there = here == "butcher" ? "gfaydark" : "butcher";
        await Blind();
        await app.TravelAsync(app.World!, there, null);
        await Frames(.5);
        Game().Character.DebugUnkillable = true;
        Check(app.World!.ZoneCode == there && Game().SeesNothingForTest && Game().Character.IsBlind, "blindness that still runs comes along to the next zone");
        Game().Character.RemoveEffect(Of("Itraer Vius Touch").Id);
        await Frames();
        Check(!Game().SeesNothingForTest, "and sight returns there when it ends");
        await Blind(left: 60f);
        Game().Character.ClearEffects();
        await app.TravelAsync(app.World!, here, null);
        await Frames(.5);
        Check(app.World!.ZoneCode == here && !Game().SeesNothingForTest, "blindness that is over stays behind");
        if (relog != null)
        {
            await Blind();
            await relog();
            await Frames(.5);
            Check(Game().SeesNothingForTest == Game().Character.IsBlind, $"after character select the view fits the debuffs (blind: {Game().Character.IsBlind})");
            Game().Character.ClearEffects();
            await Frames();
            Check(!Game().SeesNothingForTest, "and sight returns when it ends");
        }
        await Blind();
        Game().Character.DebugUnkillable = false;
        Game().Combat.GiveLife();
        await Frames();
        Check(!Game().Character.IsAlive && !Game().SeesNothingForTest, "death ends blindness");
        for (int i = 0; i < 60 && !Game().Character.IsAlive; i++) await Frames(.5);
        await Frames(.5);
        Check(Game().Character.IsAlive && !Game().SeesNothingForTest, "and the character sees when back to life");
    }

    private static ActiveEffect? Make(MobSpell spell, bool onPlayer) => SpellEffects.Build(spell, 60, 60, onPlayer, new Random(1));
    private static bool Says(ActiveEffect effect) => CharacterSheetUI.EffectEffectParts(effect).Any(p => p.Length > 0);
}
