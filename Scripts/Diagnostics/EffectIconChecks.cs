using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Items;
using CampCheck.Shared;
using CampCheck.UI;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// The icons of buffs and debuffs, above all in the target window: CAMP_CHECK_ICONS_ONLY=effects alone, CAMP_CHECK_ONLINE_ONLY=fight on a server.
/// Without EverQuest's icons it makes sheets where every cell has a color of its own.
/// </summary>
internal static class EffectIconChecks
{
    /// <summary>Gives the game stand-in spell icons when it has none, until it is disposed.</summary>
    internal sealed class Sheets : IDisposable
    {
        private readonly string _real = GameIcons.AssetsRoot, _folder = Path.Combine(Path.GetTempPath(), "campcheck-effects-" + Guid.NewGuid().ToString("N"));
        internal bool Made { get; } = GameIcons.Effect("mob:6") == null;

        internal Sheets()
        {
            if (!Made) return;
            var set = IconSheets.Spells;
            Directory.CreateDirectory(Path.Combine(_folder, IconSheets.Folder));
            for (int sheet = 1; sheet <= 50; sheet++)
            {
                using var image = Image.CreateEmpty(IconSheets.SheetSize, IconSheets.SheetSize, false, Image.Format.Rgba8);
                for (int i = 0; i < set.PerSheet; i++)
                {
                    int icon = (sheet - 1) * set.PerSheet + i;
                    var (_, x, y) = set.Locate(icon);
                    image.FillRect(new Rect2I(x, y, set.Cell, set.Cell), Color.FromHsv(icon * .618f % 1f, .8f, .9f));
                }
                image.SavePng(Path.Combine(_folder, IconSheets.Folder, set.FileName(sheet)));
            }
            GameIcons.UseAssets(_folder);
            GameIcons.Repaint();
        }

        public void Dispose()
        {
            if (!Made) return;
            GameIcons.UseAssets(_real);
            GameIcons.Repaint();
            Directory.Delete(_folder, true);
        }
    }

    internal static async Task Run(GameplaySession game, Action<bool, string> Check, Func<string, Task> capture)
    {
        GameIcons.UseChoices(Path.Combine(Path.GetTempPath(), "campcheck-no-choices.json"));
        using var sheets = new Sheets();
        CheckTable(Check);

        async Task Settle() { await game.ToSignal(game.GetTree().CreateTimer(.4), SceneTreeTimer.SignalName.Timeout); }
        var npc = game.Content.Npcs.First(n => n.IsAlive && n.Def.IsAttackable);
        game.SelectTarget(npc);
        await Settle();
        var mob = game.MobOf(npc)!;
        var random = new Random(1);
        ActiveEffect Of(MobSpell spell) => SpellEffects.Build(spell, 50, 50, onPlayer: false, random)!;
        // From a creature alone, from an item alone, from a class but cast by a creature, and from a class.
        var learned = AbilityDatabase.All.Where(a => a.Spell != null).Select(a => a.Spell!.Id).ToHashSet();
        bool Lasts(MobSpell s) => s.DurationFormula != 0 && SpellEffects.Build(s, 50, 50, false, new Random(1)) != null;
        var creature = MobClassDatabase.Spells.First(s => Lasts(s) && s.IsBeneficial && !learned.Contains(s.Id));
        var item = ItemSpells.All.Values.First(s => Lasts(s) && !s.IsBeneficial && !learned.Contains(s.Id));
        var shared = MobClassDatabase.Spells.First(s => Lasts(s) && s.IsBeneficial && learned.Contains(s.Id));
        var twin = AbilityDatabase.All.First(a => a.Spell?.Id == shared.Id);
        var own = AbilityDatabase.Get("enchanter_root")!;
        var root = Of(own.Spell!);
        root.Id = own.Id;
        mob.Effects.Clear();
        foreach (var effect in new[] { Of(creature), Of(item), Of(shared), root })
        {
            effect.DurationSeconds = effect.RemainingSeconds = 600;
            mob.Effects.Add(effect);
        }
        await Settle();
        string?[] wanted = [GameIcons.Effect(creature.EffectId), GameIcons.Effect(item.EffectId), GameIcons.Spell(twin.Id), GameIcons.Spell(own.Id)];
        var shown = game.TargetFrameForTest.EffectSymbolsForTest;
        Check(wanted.All(w => w != null) && shown.SequenceEqual(wanted), $"the target window shows {creature.Name}, {item.Name}, {shared.Name} and {own.Name} with their own icons: {string.Join(", ", shown)}");
        await capture("effect-icons-target");
        mob.Effects.Clear();

        game.SelectTarget(null, self: true);
        game.Character.AddEffect(Of(item));
        await Settle();
        Check(game.TargetFrameForTest.EffectSymbolsForTest.Contains(wanted[1]), "and so it does on the player");
        game.Character.RemoveEffect(item.EffectId);
    }

    /// <summary>Effects have the icon of their spell, whoever cast it. Needs spell sheets.</summary>
    internal static void CheckTable(Action<bool, string> check)
    {
        var cast = MobClassDatabase.Spells.Concat(ItemSpells.All.Values).Concat(ClassSpells.All.Select(r => r.Spell)).DistinctBy(s => s.Id)
            .Where(s => s.DurationFormula != 0 || s.Has(21, 64)).ToArray();
        var bare = cast.Where(s => GameIcons.Effect(s.EffectId) == null).Select(s => $"{s.Id} {s.Name}").ToArray();
        check(cast.Length > 800 && bare.Length == 0, $"{cast.Length} lasting spells of creatures, items and classes have an icon, without one: [{string.Join(", ", bare)}]");
        var other = AbilityDatabase.All.Where(a => a.Spell != null).GroupBy(a => a.Spell!.Id)
            .Where(g => g.All(a => GameIcons.Effect("mob:" + g.Key) != GameIcons.Spell(a.Id))).Select(g => g.First().Name).ToArray();
        check(other.Length == 0, $"a creature's spell looks like the same spell in the book, not so: [{string.Join(", ", other)}]");
        check(GameIcons.Effect("mob:873") == "spells/118", "an item's Stalwart Regeneration looks like Regeneration");
        check(new[] { "bash", "mob:bash", "pet:bash", ClassSkills.DisarmEffect, ClassSkills.SneakEffect, ClassSkills.HideEffect, Experience.ExhaustionEffect }.All(id => GameIcons.Effect(id) != null),
            "skills and the weakness after a resurrection have an icon too");
        check(GameIcons.Effect("mob:nothing") == null && GameIcons.Effect("") == null, "an unknown effect keeps its drawn symbol");
    }
}
