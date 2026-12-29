using CampCheck.UI;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Suggestions while a macro is written: CAMP_CHECK_MACROTEXT_ONLY=1 alone, CAMP_CHECK_ONLINE_ONLY=macrotext on a server.</summary>
internal static class MacroTextChecks
{
    internal static async Task Run(GameplaySession game,Action<bool,string> check,Func<double,Task> wait,Func<string,Task> picture)
    {
        var folder=Directory.CreateTempSubdirectory("CampCheck-macro-text-");
        try
        {
            game.BindChat("text",folder.FullName);
            var editor=game.MacroEditor;
            var text=editor.ScriptForTest;
            var list=editor.SuggestionsForTest;
            async Task Send(InputEvent e) { game.GetViewport().PushInput(e,true); await wait(.04); }
            async Task Press(Key key,bool shift=false)
            {
                await Send(new InputEventKey {Keycode=key,PhysicalKeycode=key,Pressed=true,ShiftPressed=shift});
                await Send(new InputEventKey {Keycode=key,PhysicalKeycode=key,ShiftPressed=shift});
            }
            async Task Type(string letters)
            {
                foreach(char c in letters) await Send(new InputEventKey {Unicode=c,Pressed=true});
                await wait(.05);
            }
            async Task Click(Vector2 spot,MouseButton button=MouseButton.Left)
            {
                await Send(new InputEventMouseButton {ButtonIndex=button,Pressed=true,Position=spot,GlobalPosition=spot});
                await Send(new InputEventMouseButton {ButtonIndex=button,Position=spot,GlobalPosition=spot});
            }

            editor.Toggle();
            text.GrabFocus();
            await wait(.1);
            await Type("/");
            check(list.Visible && list.Count>20,$"a slash lists {list.Count} commands");
            await picture("macro-text-all");
            await Type("pau");
            check(list.Visible && list.Chosen=="/pause","pauses, which only macros have, are there");
            await Press(Key.Tab);
            check(text.Text=="/pause " && !list.Visible,"Tab completes: "+text.Text);
            await Type("1");
            await Press(Key.Enter);
            check(text.Text=="/pause 1\n","Enter starts the next line");
            await Type("/sa");
            var line=text.GetGlobalTransform()*(Vector2)text.GetRectAtLineColumn(1,3).Position;
            check(list.Visible && list.BoxForTest.Position.Y>line.Y && list.BoxForTest.Position.Y<line.Y+80,"the list is under the line that is written");
            await picture("macro-text-second-line");
            await Press(Key.Enter);
            check(text.Text=="/pause 1\n/sa\n" && !list.Visible,"Enter leaves a line as typed when nothing was picked");
            await Type("/gu");
            await Press(Key.Down);
            await Press(Key.Down);
            string third=list.Chosen;
            await Press(Key.Enter);
            check(text.GetLine(2)==third+" " && third!="/gu" && text.GetLineCount()==3,"the arrows pick and Enter fills in: "+text.GetLine(2));
            await Press(Key.Enter);
            await Type("/tim");
            await Click(list.BoxForTest.Position+list.BoxForTest.Size*new Vector2(.3f,.25f));
            check(text.GetLine(3) is "/time " or "/timer " && !list.Visible && text.HasFocus(),"a click fills in: "+text.GetLine(3));
            text.Undo();
            await wait(.1);
            check(text.GetLine(3)=="/tim","one undo takes it back: "+text.GetLine(3));

            await Type("e");
            await Press(Key.Escape);
            check(!list.Visible && editor.Visible && text.HasFocus(),"Escape closes only the list");
            await Press(Key.Up);
            check(text.GetCaretLine()==2,"the arrows move through the text again");
            await Press(Key.End);
            await Press(Key.Enter);
            await Type("/ma");
            check(list.Visible && !ChatUI.MatchMacro("/ma").Contains("/macro") && ChatUI.MatchMacro("/ma").Contains("/macros") && ChatUI.Match("/ma").Contains("/macro"),"running another macro is not offered, as it is not allowed");
            await Press(Key.Up,true);
            check(!list.Visible,"selecting text closes the list");

            text.Text="hello /sa";
            text.SetCaretColumn(9);
            await Type("y");
            check(!list.Visible,"nothing in the middle of a line");
            text.Text="  /s hello";
            text.SetCaretColumn(4);
            await Type("a");
            check(list.Visible && list.Chosen=="/say","a command before other words is looked up by itself");
            await Press(Key.Tab);
            check(text.Text=="  /say hello","and completed without touching the words: "+text.Text);

            text.Text=string.Join("\n",Enumerable.Repeat("/sit",30))+"\n";
            text.SetCaretLine(30);
            await wait(.1);
            await Type("/");
            var screen=editor.GetViewport().GetVisibleRect();
            line=text.GetGlobalTransform()*(Vector2)text.GetRectAtLineColumn(30,1).Position;
            check(list.Visible && screen.Encloses(list.BoxForTest) && !list.Covers(line+new Vector2(2,8)),"at the bottom of a long macro it stays on the screen and beside the line");
            await picture("macro-text-bottom");
            await Press(Key.Pagedown);
            check(list.Moved,"Page Down goes through the list");

            text.Text="";
            await Type("/give rubicite br");
            check(list.Count>1,"item names are found as in the chat");
            await Press(Key.Enter);
            check(text.Text.StartsWith("/give ") && text.Text.EndsWith(' ') && text.GetLineCount()==1 && !list.Visible,"and Enter fills in an unfinished one: "+text.Text);

            text.Text="";
            await Type("/s");
            check(list.Visible,"the list is open");
            editor.Close();
            check(!list.Visible,"it closes with the window");
            editor.Toggle();
            check(!list.Visible,"and stays closed when that opens again");
            editor.Close();

            var pull=game.Macros.Save(null,"Pull","/say Pulling %t\n/attack on","drawn/flame/2");
            editor.Toggle();
            editor.EditForTest(pull);
            async Task Copy() => await Click(editor.CopyForTest.GetGlobalRect().GetCenter());
            await Copy();
            var copy=game.Macros.Items[^1];
            check(game.Macros.Items.Count==2 && copy.Name=="Pull copy" && copy.Id!=pull.Id && copy.Script==pull.Script && copy.Icon==pull.Icon,"Duplicate makes "+copy.Name);
            check(editor.NameForTest.HasFocus() && editor.NameForTest.GetSelectedText()=="Pull copy","its name is ready to be typed over");
            await picture("macro-text-duplicate");
            await Copy();
            check(game.Macros.Items[^1].Name=="Pull copy 2","a copy of the copy is "+game.Macros.Items[^1].Name);
            editor.EditForTest(pull);
            text.Text="/say Changed";
            await Copy();
            check(game.Macros.Items[^1] is {Name:"Pull copy 3",Script:"/say Changed"} && game.Macros.Find(pull.Id)==pull,"unsaved changes go to the copy, the first stays as it was");
            text.Text="no command";
            await Copy();
            check(game.Macros.Items.Count==4 && editor.InfoForTest.StartsWith("Step 1"),"a faulty text is not copied: "+editor.InfoForTest);
            var longest=game.Macros.Save(null,new string('x',MacroBook.LongestName),"/sit");
            check(game.Macros.FreeName(longest.Name).Length==MacroBook.LongestName,"a long name stays within the limit");
            editor.EditForTest(null!);
            check(editor.CopyForTest.Disabled,"a macro that was never saved can't be duplicated");
            game.BindChat("text",folder.FullName);
            check(game.Macros.Items.Count==5,"copies are saved");
            editor.Close();

            game.Chat.Begin("/stan");
            check(game.Chat.SuggestionCount==1,"the chat still suggests");
            await Press(Key.Tab);
            check(game.Chat.DraftForTest=="/stand ","and completes: "+game.Chat.DraftForTest);
            await Press(Key.Escape);
            game.Chat.Begin("/s");
            await Press(Key.Down);
            check(game.Chat.DraftForTest=="/s" && game.Chat.SuggestionCount>1,"the arrows choose in the chat");
            await picture("macro-text-chat");
            await Press(Key.Escape);
            check(game.Chat.SuggestionCount==0 && game.Chat.DraftForTest=="","Escape empties the chat line");
        }
        finally { folder.Delete(true); }
    }
}
