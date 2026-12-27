using CampCheck.Game.Tradeskills;

namespace CampCheck.Diagnostics;

internal static class TradeskillChecks
{
    private sealed class Roll(double value) : Random { public override double NextDouble() => value; }
    public static void Run()
    {
        var book = RecipeBook.Load();
        if (book.Recipes.Length != 7399 || book.Objects.Length == 0) throw new Exception("Recipe import");
        var sample = book.Recipes.Single(x => x.Id == 203);
        var items = sample.Inputs.SelectMany(p => Enumerable.Repeat(p.Key,p.Value)).Reverse().ToArray();
        var rogue = new Artisan(9,1,50,1,200,90,100,80,80);
        var win = book.Combine(203,12,items,rogue,new Roll(0));
        var loss = book.Combine(203,12,items,rogue,new Roll(.99));
        if (win is not { Success:true, SkillUp:true } || loss is not { Success:false, SkillUp:false }
            || !win.Returns.ContainsKey(24097) || !loss.Returns.ContainsKey(24097)
            || book.Combine(203,12,items,rogue with { ClassId=1 },new Roll(0)) != null
            || book.Combine(203,12,[..items,items[0]],rogue,new Roll(0)) != null
            || book.Combine(203,0,items,rogue,new Roll(0)) != null)
            throw new Exception("Poison combine");
    }
}
