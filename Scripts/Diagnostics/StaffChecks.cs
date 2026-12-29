using System.Text.Json;
using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Net;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Sunset Home and the gear of the game masters. docs/reference/sunset-home.md.</summary>
internal static class StaffChecks
{
    private static SpawnedNpc Named(GameplaySession game, string name) => game.Content.Npcs.Single(n => n.Name == name);
    private static int Good(GameplaySession game, string name) => game.Vendor.Goods.ToList().FindIndex(o => o.Item.Name == name);

    private static bool Take(GameplaySession game, string merchant, string item)
    {
        game.OpenShopForTest(Named(game, merchant));
        bool got = Good(game, item) is >= 0 and var at && game.Vendor.BuyGoods(at);
        game.Vendor.Close();
        return got;
    }

    /// <summary>In Sunset Home itself, in a private world.</summary>
    internal static void Run(GameplaySession game)
    {
        int failed = 0;
        void Check(bool ok, string what)
        {
            if (!ok) failed++;
            GD.Print($"STAFF {(ok ? "ok" : "FAILED")} {what}");
        }
        var here = game.Content.Npcs.Where(n => n.IsAlive).ToList();
        Check(here.Count == 28, $"{here.Count} people are there");
        Check(!here.Any(n => n.Def.IsAttackable), "none of them can be attacked: " + string.Join(", ", here.Where(n => n.Def.IsAttackable).Select(n => n.Name)));
        GD.Print("STAFF heights: " + string.Join(", ", here.Select(n => $"{n.Name} {n.WorldY:0.0}")));
        Check(here.GroupBy(n => (Mathf.Round(n.WorldX * 2), Mathf.Round(n.WorldZ * 2))).All(g => g.Count() == 1), "nobody stands inside somebody else");
        Check(Named(game, "Banker Yalon").Def.IsBanker, "there is a bank");

        var goods = new Dictionary<string, ItemDef>();
        int sellers = 0;
        foreach (var npc in here.Where(n => n.Def.IsMerchant))
        {
            game.OpenShopForTest(npc);
            if (game.Vendor.Goods.Count > 0) sellers++;
            foreach (var offer in game.Vendor.Goods)
            {
                goods[offer.Item.Id] = offer.Item;
                if (offer.Item.Name != "Cloth Cap" && game.Vendor.Asking(offer) != 0) Check(false, $"{offer.Item.Name} is not free");
            }
            game.Vendor.Close();
        }
        Check(sellers == 13 && goods.Count == 129, $"{sellers} merchants with {goods.Count} different goods");
        var gear = goods.Values.Where(i => i.IsStaffOnly).ToList();
        Check(gear.Count == 124 && gear.All(i => i.IsNoDrop), $"{gear.Count} of them are for game masters only, the others are {string.Join(", ", goods.Values.Except(gear).Select(i => i.Name))}");
        Check(!SaveAudit.Common.Value.Overlaps(gear.Select(i => i.Id)), "the server knows that no player can have bought them");

        var who = game.Character;
        var lost = gear.Where(i => i.Kind != ItemKind.Other && who.CannotEquip(i, i.Slot) is { } why && !why.StartsWith("Your class") && !why.StartsWith("Your race") && !why.Contains("hand")).ToList();
        Check(lost.Count == 0, $"a {who.Race} {who.Class} finds nothing but the limits of class and race: {string.Join(", ", lost.Select(i => i.Name + " " + who.CannotEquip(i, i.Slot)))}");
        var dead = gear.Where(i => i.Click is { } click && (ItemSpells.Get(click.SpellId) is not { } spell || !spell.Effects.Any(e => e.Kind == 83 ? spell.Destination != null : CampCheck.Game.Combat.CombatEngine.WorksForTest(e.Kind)))).ToList();
        GD.Print("STAFF without a working effect: " + string.Join(", ", dead.Select(i => i.Name)));

        int purse = game.Combat.CoinsCopper;
        Check(Take(game, "Al`eik K`vorr", "Twisted Breastplate of Despair") && game.Combat.CoinsCopper == purse, "a breastplate costs nothing");
        Check(!Take(game, "Al`eik K`vorr", "Twisted Breastplate of Despair"), "nobody gets a second one");
        var plate = goods["twisted_breastplate_of_despair"];
        float bare = who.MaxHp;
        Check(who.Equip(plate.Id), "it can be worn");
        float dressed = who.MaxHp;
        Check(dressed >= bare + 100 && who.ActiveEffects.Any(e => e.IsWorn && e.Source == plate.Name), $"it gives its health ({bare} to {dressed}) and its effect");
        who.IsStaff = false;
        Check(who.MaxHp < dressed - 90 && !who.ActiveEffects.Any(e => e.IsWorn && e.Source == plate.Name), $"without the right it gives nothing ({who.MaxHp})");
        Check(who.CannotEquip(goods["twisted_helm_of_despair"], EquipSlot.Head) == StaffShops.NotYours && who.CannotEquip(goods.Values.Single(i => i.Name == "Cloth Cap"), EquipSlot.Head) == null, "and nothing more of it can be put on");
        string? said = null;
        void Hear(string text) => said = text;
        game.Combat.Message += Hear;
        Check(!game.Combat.TryUseItem(new(goods["belt_of_translocation"], false, () => -1, () => { })) && said == StaffShops.NotYours, "nor used: " + said);
        who.IsStaff = true;
        Check(who.MaxHp == dressed, "with the right it works again");
        game.Combat.Message -= Hear;
        if (failed > 0) throw new InvalidOperationException($"{failed} staff checks failed");
        GD.Print("STAFF passed");
    }

    /// <summary>On a server: who may go in, what they get there, and what is left when the host takes the right back.</summary>
    internal static async Task Online(CampCheckApp app, OnlineClient friend, CharacterSave guest, PlayerLook look, string files, Action<string> server, Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until, Func<double, Task> Wait)
    {
        GameplaySession Game() => app.World!.Gameplay!;
        bool In(string zone) => app.World is { Gameplay: { Entering: false, HasCreatures: true } } w && w.ZoneCode == zone && !app.Passing && !app.Entering && !app.ChangingForTest;
        string[] Reports() => Directory.Exists(Path.Combine(files, "reports")) ? Directory.GetFiles(Path.Combine(files, "reports"), "report.txt", SearchOption.AllDirectories).Select(File.ReadAllText).ToArray() : [];
        var home = new CampCheck.Game.Combat.SpellDestination(StaffShops.Zone, 0, 100, 0, 0);

        await Until(() => Game().HasCreatures && Game().OtherPlayers.Any(), "the server's zone and the second player", 60);
        string first = app.World!.ZoneCode;
        Check(!Game().Character.IsStaff && !Game().Travel(home), "an ordinary player cannot go to Sunset Home");
        Check((await friend.EnterAsync(guest.Id, StaffShops.Zone, look, Game().MoveNow()))?.Contains("game masters") == true, "and the server lets nobody in whose game tries it anyway");

        server("gm Firsty senior");
        await Until(() => Game().StaffRank == StaffRank.Senior, "the rank of a Senior Guide", 5);
        Check(!Game().Character.IsStaff && !Game().Travel(home), "a Senior Guide cannot go there");
        Game().ChatInput("/gmzone cshome");
        await Wait(2);
        Check(app.World!.ZoneCode == first && !app.Passing && !app.Entering, "also not with the command for it");

        server("gm Firsty gm");
        await Until(() => Game().Character.IsStaff, "the rank of a GM", 5);
        Check(!app.Online!.MayDebug, "a GM needs no debug tools for it");
        Game().ChatInput("/gmgive Second Twisted Breastplate of Despair");
        await Wait(1);
        string log = Path.Combine(files, "gmlog.txt");
        string Log() => File.Exists(log) ? File.ReadAllText(log) : "";
        Check(!Log().Contains("Twisted"), "a GM cannot give the gear to a player");
        Check(Game().Travel(home), "but can travel there");
        await Until(() => In(StaffShops.Zone), "Sunset Home", 90);
        Check(Game().Content.Npcs.Count(n => n.IsAlive && n.IsRemote) == 28, "its people are the server's");
        var npc = Named(Game(), "Al`eik K`vorr");
        app.World!.Player!.TeleportTo(new Vector3(npc.WorldX + 1f, npc.WorldY + .1f, npc.WorldZ));
        await Wait(1);
        Check(Take(Game(), "Al`eik K`vorr", "Twisted Breastplate of Despair") && Game().Character.Inventory.Take("twisted_breastplate_of_despair") && Game().Character.Equip("twisted_breastplate_of_despair"), "they take a breastplate and put it on");
        float dressed = Game().Character.MaxHp;
        await Until(() => Log().Contains("takes from Sunset Home Twisted Breastplate of Despair"), "the line in the log", 40);
        Check(Reports().Length == 0, "it is in the log, and nobody is reported for it" + string.Concat(Reports()));

        // Their start city is not among the stand-in zones.
        Game().QuestRecord.Bind = new(first, 0, 0, 5, 0);
        server("gm Firsty off");
        await Until(() => !Game().Character.IsStaff, "the end of the rank", 5);
        Check(Game().Character.MaxHp < dressed - 90, "the breastplate gives nothing any more");
        await Until(() => app.World?.ZoneCode != StaffShops.Zone && In(app.World?.ZoneCode ?? ""), "the way out", 90);
        Check(true, $"and they are sent out, to {app.World!.ZoneCode}");
        await Wait(17);
        Check(!Game().Character.IsStaff && Reports().Length == 0, "still no report" + string.Concat(Reports()));
        Check(!Game().Travel(home), "they cannot go back");

        server("debug Paula");
        await Until(() => app.Online!.MayDebug && Game().Character.IsStaff, "the host's word", 5);
        Check(Game().Character.MaxHp >= dressed - 1, "with the host's debug tools it all works too");
    }
}
