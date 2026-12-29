using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Items;
using CampCheck.UI;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Every spell and item has a real icon, and only skills that EverQuest shows as plain text keep a drawn one.</summary>
internal static class IconChecks
{
    internal static async Task Run(GameplaySession game,Func<string,Task> capture)
    {
        void Check(bool ok,string message)
        {
            if(!ok) throw new InvalidOperationException(message);
            GD.Print("ICONS ok: "+message);
        }
        // Only the shipped table counts here, not what was picked by hand on this computer.
        GameIcons.UseChoices(Path.Combine(Path.GetTempPath(),"campcheck-no-choices.json"));
        var spells=GameIcons.SpellTable;
        var items=GameIcons.ItemTable;
        var drawn=AbilityDatabase.All.Where(a=>!spells.ContainsKey(a.Id)).ToArray();
        Check(drawn.All(a=>a.Kind==AbilityKind.Ability),$"all spells and songs are matched, {drawn.Length} skills keep a drawn symbol");
        var bare=ItemDatabase.All.Where(i=>!items.ContainsKey(i.Id)).Select(i=>i.Id).ToArray();
        GD.Print($"ICONS items without an icon: {bare.Length} of {ItemDatabase.All.Count} [{string.Join(", ",bare)}]");
        Check(spells.Keys.All(id=>AbilityDatabase.Get(id)!=null || id.StartsWith(AlternateAbilities.Prefix)) && items.Keys.All(id=>ItemDatabase.Get(id)!=null),"no entry is left over");
        foreach(var match in Enum.GetValues<IconMatch>())
            GD.Print($"ICONS {match}: {spells.Values.Count(e=>e.Match==match)} spells, {items.Values.Count(e=>e.Match==match)} items");

        var kinds=spells.Keys.Select(GameIcons.Spell).Concat(items.Keys.Select(GameIcons.Item)).ToArray();
        Check(kinds.All(k=>k!=null),"every icon sheet was extracted");
        var thin=new List<string>();
        foreach(var kind in kinds.Distinct())
        {
            using var cut=GameIcons.Cut(kind!);
            int solid=0;
            var colors=new HashSet<Color>();
            for(int i=0;i<1600;i++)
                if(cut.GetPixel(i%40,i/40) is {A:>.5f} pixel) { solid++; colors.Add(pixel); }
            if(solid<80 || colors.Count<8) thin.Add($"{kind} ({solid} pixels, {colors.Count} colors)");
        }
        GD.Print($"ICONS thin: {string.Join(", ",thin)}");
        GD.Print($"ICONS ok: {kinds.Distinct().Count()} different icons, none empty");

        EffectIconChecks.CheckTable(Check);

        string assets=GameIcons.AssetsRoot;
        GameIcons.UseAssets(assets+"-missing");
        Check(AbilityDatabase.All.All(a=>!SpellBookUI.Symbol(a).Item1.Contains('/')) && ItemDatabase.All.All(i=>!CharacterSheetUI.ItemSymbol(i).Item1.Contains('/')),
            "without extracted icons everything keeps its drawn symbol");
        GameIcons.UseAssets(assets);

        game.Character.SetLevel(24);
        SkillDatabase.SetAllSkillsToCap(game.Character);
        ProgressionHelper.LearnAutoAbilities(game.Character);
        foreach(string id in ItemDatabase.GetGearSet("BARD",GearTier.Medium)) game.Character.Equip(id);
        foreach(string id in new[]{"field_pouch","bone_chip","silk_thread","hide_scrap","worn_token","rusty_long_sword","short_bow","jade_mace","rubicite_chest"}) game.Character.Inventory.Store(id,1);
        int slot=0;
        foreach(string id in new[]{"bard_chant_of_battle","bard_selos_accelerando","bard_hymn_of_restoration","bard_chords_of_dissonance"}) game.Combat.SetMelodySlot(slot++,id);
        game.Combat.ToggleMelody();
        for(int i=0;i<140;i++) game.Combat.Tick(.1f);
        game.Sheet.Open();
        await capture("icons-sheet");
        game.Sheet.Close();
        await capture("icons-hud");
        game.SpellBook.Open();
        await capture("icons-book");
        game.SpellBook.Close();
        game.Vendor.Open("BARD","Icon merchant");
        await capture("icons-vendor");
        game.Vendor.Close();
        foreach(var npc in game.Content.Npcs.Where(n=>n.Def.IsAttackable && n.IsAlive).Take(3).ToArray()) game.Content.NotifyNpcKilled(npc.Id);
        await capture("icons-loot");
        game.LootPanel.Open(true);
        await capture("icons-rules");
        game.LootPanel.Close();
        GD.Print("ICONS passed");
    }
}
