using Godot;
using System.Text.Json;
using CampCheck.UI;
using CampCheck.World;

namespace CampCheck.Diagnostics;

internal static class ChatChecks
{
    internal static void Run(GameplaySession game,Node3D model,WorldSession world)
    {
        var folder=Directory.CreateTempSubdirectory("CampCheck-chat-");
        try
        {
            void Require(bool ok,string why) { if (!ok) throw new InvalidOperationException(why); }
            var log=new ChatLog(folder.FullName);
            var live=NearMobTemplate.SkinBounds(model.GetChild(0),null);
            float clearance=model.Position.Y+(live?.Position.Y ?? float.NaN)*model.Scale.Y;
            var models=game.Content.Npcs.Select(n=>game.Actors.PortraitModel(n.Id)).Where(t=>t!=null).Distinct().ToArray();
            GD.Print($"CHAT standing clearance {clearance:F4}m, fitted {models.Count(t=>t!.IdleBounds!=null)}/{models.Length}");
            Require(ActionBarUI.ReflowColumns(355,5,70,false)==5 && ActionBarUI.ReflowColumns(215,5,70,true)==4,"grid counts");
            var slots=Enumerable.Range(0,12).Select(i=>game.ActionBar.SlotButtonForTest(i)).ToArray();
            var frame=slots[0].GetParent<Control>();
            var gesture=frame.GetChildren().OfType<WindowGesture>().Single();
            float pitch=slots[1].Position.X-slots[0].Position.X;
            float five=slots[0].Position.X+5*pitch;
            var start=frame.Size;
            var anchor=frame.Position;
            gesture.Reflow!(anchor,Vector2.Right,start,new Vector2(five+7-start.X,0));
            Require(frame.Size.X==five+5,"live horizontal grid rounding down");
            gesture.Reflow!(anchor,Vector2.Right,start,new Vector2(five+8-start.X,0));
            Require(frame.Size.X==five+10,"live horizontal grid rounding up");
            gesture.Finished!();
            Require(frame.Size.X==five,"trim width to five icons");
            Require(slots.GroupBy(s=>s.Position.Y).Select(g=>g.Count()).SequenceEqual(new[]{5,5,2}),"5/5/2 hotbar");
            var height=frame.Size.Y;
            var bottom=frame.Position+Vector2.Down*frame.Size.Y;
            gesture.Reflow!(bottom,Vector2.Up,frame.Size,new Vector2(0,pitch+8));
            Require(frame.Size.Y==height+pitch+10,"live vertical grid rounding");
            Require(Math.Abs(frame.GetRect().End.Y-bottom.Y)<.01f,"fixed bottom edge");
            gesture.Finished!();
            Require(frame.Size.Y==height+pitch && frame.GetRect().End.Y==bottom.Y,"trim height to four rows keeping bottom fixed");
            game.BindChat("first",folder.FullName);
            game.ChatInput("/macros");
            Require(game.MacroEditor.Visible,"macro window");
            game.MacroEditor.Close();
            var macro=game.Macros.Save(null,"Test 123","/timer 2 Ready\n/pause 1\n/say macro-finished");
            var bars=game.ActionBar.Snapshot();
            bars[0].Slots[0]=macro.Id;
            game.ActionBar.Restore(bars,[]);
            game.ActionBar.SlotButtonForTest(0).EmitSignal(BaseButton.SignalName.Pressed);
            Require(game.Macros.Running==macro.Name,"macro hotbar");
            game.Macros.Stop();
            int radius=game.Settings.TurnRadius;
            bars[0].Slots[0]=game.Macros.Save(null,"Tight turns","/turnradius 5").Id;
            game.ActionBar.Restore(bars,[]);
            game.ActionBar.SlotButtonForTest(0).EmitSignal(BaseButton.SignalName.Pressed);
            game.Macros.Tick(.1,false);
            Require(game.Settings.TurnRadius==5,"turn radius from a hotbar");
            game.ChatInput("/turnradius "+radius);
            game.Macros.Stop();
            var kill=game.Macros.Save(null,"kill","/kill");
            Require(game.Macros.Start(kill.Id),"start kill macro");
            game.Macros.Tick(.1,false);
            Require(File.ReadAllText(log.CharacterFile("first")).Contains(game.Escape.DebugEnabled
                ? "Target a living, attackable mob first." : "Enable Debug Mode in the Escape menu to use /kill."),"kill macro uses chat checks");
            game.Macros.Save(null,"Commands","/1\n/invite\n/camp");
            foreach(var op in new[]{"/click 1","/keypress W","/macro test","/","/pause NaN"})
            {
                try { game.Macros.Save(null,"Invalid",op); throw new InvalidOperationException("Allowed "+op); }
                catch(ArgumentException) { }
            }
            game.ChatInput("/macro Test 123");
            game.Macros.Tick(.1,false);
            game.Macros.Tick(.1,false);
            game.Macros.Tick(.5,false);
            Require(!File.ReadAllText(log.CharacterFile("first")).Contains("macro-finished"),"pause");
            game.Macros.Tick(.5,false);
            Require(File.ReadAllText(log.CharacterFile("first")).Contains("macro-finished"),"execution");
            game.ChatInput("/moblog no target");
            Require(!File.Exists(log.Reports),"no-target report");
            game.ChatInput("/target Guard Brookrock");
            Require(game.Target?.Name=="Guard Brookrock","target lookup");
            game._UnhandledInput(new InputEventKey { Keycode=Key.Slash,Pressed=true });
            var edit=game.GetViewport().GuiGetFocusOwner() as LineEdit;
            Require(edit?.Text=="/","chat focus");
            Require(game.Chat.SuggestionCount>20 && ChatUI.Match("/1").Count()==4 && ChatUI.Match("/moblogc").Single()=="/moblogclear","typeahead");
            edit!.EmitSignal(LineEdit.SignalName.TextSubmitted,"/moblog wrong deck [check] ⚑");
            game.ChatInput("/tar orc shaman");
            game.SelectTargetForTest("mob_gfay_orc_shaman");
            game.ChatInput("/moblog");
            game.ChatInput("/newchat Battles");
            game.ChatInput("/say first message");
            game.ChatInput("/clear");
            var lines=File.ReadAllLines(log.Reports);
            Require(lines.Length==2,"append");
            using var report=JsonDocument.Parse(lines[0]);
            Require(report.RootElement.GetProperty("Note").GetString()=="wrong deck [check] ⚑" &&
                report.RootElement.GetProperty("SourcePoint").GetInt32()==9447,"report content");
            game.BindChat("second",folder.FullName);
            Require(game.Macros.Items.Count==0,"macro isolation");
            game.ChatInput("/say second message");
            game.BindChat("first",folder.FullName);
            Require(game.Chat.WindowCount==2,"saved windows");
            Require(game.Macros.Find(macro.Id)==macro,"saved macros");
            game.ChatInput("/say third message");
            string chat=File.ReadAllText(log.CharacterFile("first"));
            Require(chat.Contains("first message") && chat.Contains("third message") && !chat.Contains("second message"),"per-character append");
            game.ChatInput("/moblogclear");
            var file=Directory.GetFiles(Path.Combine(folder.FullName,"archive")).Single();
            Require(!File.Exists(log.Reports) && File.ReadAllLines(file).SequenceEqual(lines),"archive integrity");
            game.ChatInput("/moblog new");
            Require(File.ReadAllLines(log.Reports).Length==1,"fresh reports");
            LootChecks.Run(world,folder.FullName);
            Require(clearance>=-.015f && clearance<.06f,"standing clearance");
            GD.Print("CHAT passed: typeahead, grid, macros, standing fit, reports, archive, layout, character logs");
        }
        finally { folder.Delete(true); }
    }
}
