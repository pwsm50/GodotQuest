using System.Text.Json;
using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.UI;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Debug mode's "Use all abilities" and the icon picker, driven through real pointer events where a player would click.</summary>
internal static class DebugToolChecks
{
    /// <summary>What an ability says when it wants something that this check does not have, such as a shield, a pet, a trap or another player.</summary>
    private static readonly string[] Missing=["You need a ","You do not have ","There is no trap","You have no target","needs somebody else as its target"];

    internal static async Task Run(GameplaySession game,WorldSession world,Func<string,Task> capture)
    {
        void Check(bool ok,string message)
        {
            if(!ok) throw new InvalidOperationException(message);
            GD.Print("DEBUG ok: "+message);
        }
        async Task Frames() { for(int i=0;i<3;i++) await game.ToSignal(game.GetTree(),SceneTree.SignalName.ProcessFrame); }
        async Task Click(Control c)
        {
            var at=c.GetGlobalRect().GetCenter();
            game.GetViewport().PushInput(new InputEventMouseMotion{Position=at,GlobalPosition=at},true);
            foreach(bool down in new[]{true,false})
                game.GetViewport().PushInput(new InputEventMouseButton{Position=at,GlobalPosition=at,ButtonIndex=MouseButton.Left,Pressed=down},true);
            await Frames();
        }
        var c=game.Character;
        var combat=game.Combat;
        string folder=Directory.CreateTempSubdirectory("CampCheck-icons-").FullName;
        string file=Path.Combine(folder,"icon-choices.json");
        GameIcons.UseChoices(file);

        c.SetLevel(5);
        SkillDatabase.SetAllSkillsToCap(c);
        ProgressionHelper.LearnAutoAbilities(c);
        game.ActionBar.Refresh();
        string State()=>JsonSerializer.Serialize(new { c.Level,c.Experience,Skills=c.Skills.OrderBy(s=>s.Key),Abilities=c.KnownAbilitySources.OrderBy(a=>a.Key),Gear=c.EquippedItemIds.OrderBy(g=>g.Key) });
        string Slots()=>JsonSerializer.Serialize(new { Bars=game.ActionBar.Snapshot().Select(b=>b.Slots),Melody=combat.MelodySlots });
        string before=State(),slots=Slots();

        game.SetAllAbilities(true);
        Check(!c.AllAbilities,"all abilities need debug mode");
        game.Escape.SetDebugEnabled(true);
        await Frames();
        Check(!c.AllAbilities && !c.KnowsAbility("wizard_frost_bolt"),"debug mode alone keeps the normal limits");
        if(OS.GetEnvironment("CAMP_CHECK_PLACEHOLDERS_ONLY")=="1")
        {
            var player=world.Player!;
            float y=player.GlobalPosition.Y;
            player.SetTestInput(Vector2.Zero,walk:true);
            for(int i=0;i<30;i++) player._PhysicsProcess(1.0/60);
            player.ClearTestInput();
            Check(player.Phasing && player.GlobalPosition.Y < y-1,"flight descends through the ground");
            player.SetDebugMovement(true,false);
            Check(!player.Phasing,"dropping restores collision");
            var links=game.Content.PlaceholderLinks(true).ToList();
            var name=links.Select(l=>l.Name).Distinct().First(n=>game.DebugPlaceholders(n,false)>0);
            var live=game.Content.Npcs.Where(n=>n.IsAlive).ToList();
            var expected=links.Where(l=>l.Name==name && l.Slot.Name!=name).Select(l=>l.Slot).ToHashSet();
            Check(game.DebugPlaceholders(name,true)==expected.Count,"all eligible occupants killed");
            game.TickForTest(.1f,2);
            Check(live.All(n=>n.IsAlive!=expected.Contains(n)),"selected name and unrelated slots spared");
            Check(game.DebugPlaceholders(name,true)==0,"no repeat credit for corpses");
            return;
        }
        await Click(game.DebugTools!.AllAbilitiesForTest);
        Check(c.AllAbilities && AbilityDatabase.All.All(c.CanUse),$"the button allows all {AbilityDatabase.All.Count} abilities at level {c.Level}");
        Check(Slots()==slots,"the hotbars start out as they were");
        await capture("debug-window");
        game.DebugTools.Hide();

        // Cast everything once, except alternate abilities, which CAMP_CHECK_ALTERNATE_ONLY tests, on a dummy that stands in the character's own spot.
        c.DebugUnkillable=true;
        var dummy=game.SpawnForTest(new NpcDef { Id="debug_dummy",Name="a practice dummy",Kind=NpcKind.Mob,Level=1,MaxHp=1000000,DamageMin=1,DamageMax=1,ModelCode="orc",HeightFeet=5,IsAttackable=true });
        game.TickForTest(.05f,1);
        var mob=combat.Mobs.Single(m=>m.DefId==dummy.Id);
        var failed=new List<string>();
        var owned=c.Inventory.AllIds().ToHashSet();
        bool served=false,buffed=false;
        AbilityDef? cast=null;
        string said="";
        game.SelectTarget(dummy);
        void OnCast(AbilityDef a)=>cast=a;
        void OnMessage(string text)=>said=text;
        combat.AbilityCast+=OnCast;
        combat.Message+=OnMessage;
        foreach(var a in AbilityDatabase.All.Where(a=>a.Id!="bard_melody" && !a.HasFlag("travel") && !a.IsAlternate))
        {
            var at=world.Player!.GlobalPosition;
            (mob.X,mob.Y,mob.Z,mob.Hp)=(at.X,at.Y,at.Z,mob.MaxHp);
            (dummy.WorldX,dummy.WorldY,dummy.WorldZ)=(at.X,at.Y,at.Z);
            // Every spell starts afresh, and what only works on some creatures is left to CAMP_CHECK_COMBAT_ONLY.
            mob.Effects.Clear();
            combat.StopSong();
            c.ClearEffects();
            // Some of them share a timer, only one pet can serve at a time, and some call up a thing of which nobody can own two.
            combat.RestoreCompanionAndCooldowns(null,[]);
            foreach(string made in c.Inventory.AllIds().Where(id=>!owned.Contains(id)).ToList()) c.Inventory.Take(made);
            if(!CombatEngine.Suits(a,mob)) continue;
            if(a.TargetType==AbilityTarget.Pet) { combat.TryUseAbility("necromancer_cavorting_bones"); combat.Tick(10f); }
            (cast,said)=(null,"");
            bool began=combat.TryUseAbility(a.Id,mob);
            for(int i=0;i<400 && cast==null && combat.IsCasting;i++)
            {
                (mob.X,mob.Y,mob.Z)=(at.X,at.Y,at.Z);
                combat.Tick(.1f);
            }
            (served,buffed)=(served || combat.Pet!=null,buffed || c.ActiveEffects.Any(e=>!e.IsDebuff));
            if((!began || cast?.Id!=a.Id) && !Missing.Any(said.Contains)) failed.Add($"{a.Id}: {said}");
        }
        combat.AbilityCast-=OnCast;
        combat.Message-=OnMessage;
        Check(failed.Count==0,$"every ability can be cast without mana, failed: [{string.Join(", ",failed)}]");
        Check(State()==before,"casting them teaches nothing and raises no skill");
        Check(served && buffed,"spells of other classes work");

        combat.StopSong();
        game.SpellBook.Open();
        await Frames();
        Check(game.SpellBook.FilteredCount==AbilityDatabase.All.Count(a=>a.Level<=ClassicLeveling.LastLevel) && game.SpellBook.TotalKnownCount==AbilityDatabase.All.Count,"the spell book lists every class");
        await capture("debug-book");
        game.SpellBook.SetNameFilterForTest("wizard");
        Check(game.SpellBook.FilteredAbilities.Count>0 && game.SpellBook.FilteredAbilities.All(a=>a.ClassName=="WIZARD" || a.Name.Contains("wizard",StringComparison.OrdinalIgnoreCase)),"searching for a class works");
        game.SpellBook.SetNameFilterForTest("");
        game.SpellBook.Close();

        // Melody is for bards alone, also while everyone has all abilities. The slots are kept all the same.
        await Frames();
        Check(!world.Hud.Songs.SlotForTest(0).IsVisibleInTree(),"another class sees no Melody slots");
        combat.SetMelodySlot(0,"bard_chant_of_battle");
        Check(!combat.ToggleMelody(),"and cannot play a Melody");
        game.TickForTest(.5f,5);
        var bars=game.ActionBar.Snapshot();
        bars[0].Slots[11]="wizard_frost_bolt";
        foreach(var place in bars[0].Places!) place.Scale=1.2f;
        game.ActionBar.Restore(bars,[]);
        combat.StopSong();
        while(combat.GetCooldownRemaining("wizard_frost_bolt")>0) combat.Tick(.1f);
        (mob.X,mob.Y,mob.Z,mob.Hp)=(world.Player!.GlobalPosition.X,world.Player.GlobalPosition.Y,world.Player.GlobalPosition.Z,mob.MaxHp);
        Check(combat.TryUseAbility("wizard_frost_bolt",mob),"cast from another class");

        var save=new CharacterSave();
        save.Capture(world);
        Check(save.DebugAbilities && save.Hotbars[0].Slots[11]=="wizard_frost_bolt" && save.OtherHotbars[0].Slots[11]!="wizard_frost_bolt" && save.Abilities.Count==c.KnownAbilitySources.Count,"the save keeps the normal set apart");
        save=JsonSerializer.Deserialize<CharacterSave>(JsonSerializer.Serialize(save))!;
        var warrior=save.Draft.Clone();
        var bard=save.Draft.Clone();
        (bard.Race,bard.Class)=(RaceId.WoodElf,ClassId.Bard);
        bard.Deity=CharacterCreationRules.GetAvailableDeities(bard.Race,bard.Class).FirstOrDefault();
        bard.FaceIndex=CharacterCreationRules.GetFaces(bard.Race)[0];
        save.ApplyDebugDraft(bard);
        Check(save.Hotbars[0].Slots[11]=="wizard_frost_bolt" && save.OtherHotbars.Length==0 && save.ClassLoadouts[ClassId.Warrior].Hotbars[0].Slots[11]!="wizard_frost_bolt","changing class carries the debug set along");
        save.ApplyDebugDraft(warrior);
        save.Restore(world);
        await Frames();
        Check(c.AllAbilities && game.ActionBar.Snapshot()[0].Slots[11]=="wizard_frost_bolt","a reload keeps it on");
        Check(combat.MelodySlots[0]=="bard_chant_of_battle","the Melody slots survive the reload");
        c.AddEffect(new ActiveEffect { Id="shaman_feet_like_cat",Name="Feet like Cat",DurationSeconds=60,RemainingSeconds=60 });

        // Everything stays when debug mode ends, at ordinary costs.
        c.SetDebugSkill(SkillDatabase.Swimming,c.GetSkill(SkillDatabase.Swimming)+20);
        int swims=c.GetSkill(SkillDatabase.Swimming);
        game.Escape.SetDebugEnabled(false);
        await Frames();
        Check(c.AllAbilities && !c.IsEffortless && AbilityDatabase.All.All(c.CanUse) && game.ActionBar.Snapshot()[0].Slots[11]=="wizard_frost_bolt","without debug mode all abilities and the hotbar stay");
        Check(c.GetSkill(SkillDatabase.Swimming)==swims && c.HasEffect("shaman_feet_like_cat"),"so do raised skills and buffs");
        bool Bolt()
        {
            combat.StopSong();
            while(combat.GetCooldownRemaining("wizard_frost_bolt")>0 || combat.IsCasting) combat.Tick(.1f);
            (mob.X,mob.Y,mob.Z,mob.Hp)=(world.Player!.GlobalPosition.X,world.Player.GlobalPosition.Y,world.Player.GlobalPosition.Z,mob.MaxHp);
            if(!combat.TryUseAbility("wizard_frost_bolt",mob)) return false;
            for(int i=0;i<200 && combat.IsCasting;i++) { (mob.X,mob.Y,mob.Z)=(world.Player.GlobalPosition.X,world.Player.GlobalPosition.Y,world.Player.GlobalPosition.Z); combat.Tick(.1f); }
            return mob.Hp<mob.MaxHp;
        }
        Check(c.MaxMana==0 && Bolt() && Bolt(),"a warrior casts a wizard's spell in normal play");
        save=new CharacterSave();
        save.Capture(world);
        save=JsonSerializer.Deserialize<CharacterSave>(JsonSerializer.Serialize(save))!;
        Check(!save.DebugEnabled && save.DebugAbilities,"the save has them without debug mode");
        c.SetAllAbilities(false);
        c.ResetDebugSkills();
        save.Restore(world);
        await Frames();
        Check(!game.Escape.DebugEnabled && c.AllAbilities && !c.IsEffortless && c.GetSkill(SkillDatabase.Swimming)==swims && game.ActionBar.Snapshot()[0].Slots[11]=="wizard_frost_bolt" && Bolt(),"and brings them back");
        var wizard=new CharacterDraft { Name="Tester",Race=RaceId.HighElf,Class=ClassId.Wizard };
        wizard.Deity=CharacterCreationRules.GetAvailableDeities(wizard.Race,wizard.Class).FirstOrDefault();
        wizard.SetBonus(StatId.Intelligence,CharacterCreationRules.BonusAttributePoints);
        var mage=new CharacterState(wizard);
        mage.SetLevel(10);
        mage.SetAllAbilities(true);
        var dear=AbilityDatabase.All.Where(a=>a.Kind==AbilityKind.Spell && !a.IsAlternate).MaxBy(a=>a.ManaCost)!;
        Check(mage.ManaFor(dear)==0,"in debug mode nothing costs mana");
        mage.PaysForAll=true;
        Check(mage.MaxMana>0 && mage.ManaFor(dear)==mage.MaxMana && mage.ManaFor(AbilityDatabase.Get("wizard_frost_bolt")!)>0,$"after it {dear.Name} takes all {mage.MaxMana} mana of a level 10 wizard instead of {dear.ManaCost:0}");

        // The button takes them back.
        game.Escape.SetDebugEnabled(true);
        Check(c.IsEffortless,"with debug mode they are free again");
        c.ResetDebugSkills();
        c.AddEffect(new ActiveEffect { Id="shaman_feet_like_cat",Name="Feet like Cat",DurationSeconds=60,RemainingSeconds=60 });
        game.SetAllAbilities(false);
        game.Escape.SetDebugEnabled(false);
        await Frames();
        Check(!c.AllAbilities && Slots()==slots,"turning Use all abilities off brings the hotbars and Melody back");
        Check(Math.Abs(game.ActionBar.Snapshot()[0].Scale-1.2f)<.01f,"a resized hotbar stays resized");
        Check(State()==before,"level, experience, skills, abilities and gear are unchanged");
        Check(combat.Pet==null && !combat.IsMelodyEnabled && c.ActiveEffects.All(e=>AbilityDatabase.ForEffect(e.Id) is not {} a || e.IsDebuff || c.HasLearned(a.Id)),"borrowed pets, songs and buffs end");
        Check(!combat.TryUseAbility("wizard_frost_bolt",mob) && AbilityDatabase.All.Count(c.CanUse)==c.KnownAbilitySources.Count,"only learned abilities work again");
        game.Escape.SetDebugEnabled(true);
        game.SetAllAbilities(true);
        Check(game.ActionBar.Snapshot()[0].Slots[11]=="wizard_frost_bolt","turning it on again brings the debug hotbar back");
        int learned=c.KnownAbilitySources.Count;
        c.SetLevel(15);
        Check(c.KnownAbilitySources.Count>learned,"levels gained meanwhile still teach their abilities");

        await Icons();
        game.Escape.SetDebugEnabled(false);
        Check(!game.IconPicker!.Visible && GameIcons.Spell("warrior_kick")!=null,"picked icons stay on without debug mode");
        GameIcons.UseChoices(Path.Combine(folder,"none.json"));
        Directory.Delete(folder,true);
        GD.Print("DEBUG passed");

        async Task Icons()
        {
            game.DebugTools!.Show();
            await Frames();
            await Click(game.DebugTools.FindChildren("*","Button",true,false).OfType<Button>().Single(b=>b.Text=="Pick icons"));
            var picker=game.IconPicker!;
            Check(picker.Visible && !game.DebugTools.Visible,"the icon picker opens");
            picker.ShowForTest(0,"Everything","");
            GD.Print("DEBUG missing: "+string.Join(", ",Enumerable.Range(0,picker.ListForTest.ItemCount).Select(picker.ListForTest.GetItemText)));
            int missing=picker.ListForTest.ItemCount;
            Check(missing==AbilityDatabase.All.Where(a=>!GameIcons.SpellTable.ContainsKey(a.Id)).Select(a=>a.Name).Distinct().Count()
                +ItemDatabase.All.Where(i=>i.InWorld && !GameIcons.ItemTable.ContainsKey(i.Id)).Select(i=>i.Name).Distinct().Count(),$"{missing} names are missing an icon");
            await capture("picker-missing");
            // One name that several classes share, which one click has to serve.
            int at=Enumerable.Range(0,missing-1).First(i=>AbilityDatabase.All.Count(a=>a.Name==picker.ListForTest.GetItemText(i))>1);
            string shared=picker.ListForTest.GetItemText(at),next=picker.ListForTest.GetItemText(at+1);
            var alike=AbilityDatabase.All.Where(a=>a.Name==shared).Select(a=>a.Id).ToArray();
            picker.ListForTest.Select(at);
            await Click(picker.CellForTest(2));
            Check(alike.All(id=>GameIcons.Spell(id)=="spells/2"),$"one click gives all {alike.Length} of {shared} an icon");
            Check(picker.ListForTest.ItemCount==missing-1 && picker.ListForTest.GetItemText(picker.ListForTest.GetSelectedItems()[0])==next,"the next missing one is selected");
            picker.ShowForTest(1,"Other items","worn token");
            Check(picker.ListForTest.ItemCount==1,"borrowed icons can be found");
            await Frames();
            var other=Enumerable.Range(0,144).Select(picker.CellForTest).First(b=>!b.Disabled && !b.TooltipText.StartsWith(GameIcons.Item("worn_token")!));
            string wanted=other.TooltipText.Split('\n')[0];
            await Click(other);
            Check(GameIcons.Item("worn_token")==wanted && CharacterSheetUI.ItemSymbol(ItemDatabase.Get("worn_token")!).Item1==wanted,"and replaced");
            var read=new IconChoices(file);
            Check(read.Spells.Count==alike.Length && read.Items["worn_token"].Icon==wanted && read.Items["worn_token"].Before.Contains("Token of Mastery"),"the file holds every pick and what it replaced");
            GD.Print(File.ReadAllText(file));
            picker.ShowForTest(2,"Everything","");
            Check(picker.ListForTest.ItemCount==2,"picks are listed");
            await Frames();
            await capture("picker-picked");
            picker.ListForTest.Select(1);
            await Click(picker.UndoForTest);
            Check(!GameIcons.Choices.Items.ContainsKey("worn_token") && GameIcons.Item("worn_token")!=wanted,"a pick can be undone");
            picker.ShowForTest(1,"Everything","");
            await Frames();
            await capture("picker-borrowed");
            File.WriteAllText(file,"{ broken");
            Check(new IconChoices(file).Items.ContainsKey("worn_token") && File.Exists(file+".damaged"),"a damaged file falls back to the copy before it");
            File.Copy(file+".bak",file,true);
        }
    }
}
