using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

internal partial class MacroWindow : CanvasLayer
{
    private readonly MacroBook _book;
    private readonly CharacterState _character;
    private readonly LineEdit _name;
    private readonly TextEdit _script;
    private readonly Label _info,_status;
    private readonly VBoxContainer _list;
    private readonly Button _delete,_copy;
    private readonly OptionButton _ability;
    private readonly Button _picture;
    private readonly SuggestionList _suggest;
    private string? _typed;
    private string? _id,_icon;
    /// <summary>All the icons to choose from, made when first needed.</summary>
    internal MacroIconPicker? Picker { get; private set; }
    internal Button PictureForTest=>_picture;
    /// <summary>The picture and color of a macro: what the player picked, or the book.</summary>
    internal static (string,int) Symbol(GameMacro macro)=>GameIcons.Picked(macro.Icon) ?? ("book",5);
    private readonly Func<ConfirmPrompt> _sure;
    internal Button DeleteForTest=>_delete;
    internal Button CopyForTest=>_copy;
    internal LineEdit NameForTest=>_name;
    internal string InfoForTest=>_info.Text;
    internal TextEdit ScriptForTest=>_script;
    internal SuggestionList SuggestionsForTest=>_suggest;
    internal void EditForTest(GameMacro macro)=>Edit(macro);

    internal MacroWindow(MacroBook book,CharacterState character,Func<ConfirmPrompt> sure)
    {
        _book=book;
        _character=character;
        _sure=sure;
        Layer=19;
        var root=Root(this,"MacroRoot");
        var p=Window(root,1480,1000,"MACROS","One game action per line","book",Close,
            out _status,out _,"Drag a saved macro onto a hotbar to use it.","Seconds  ·  /stopmacro to cancel");
        Box(p,38,194,388,680);
        Section(p,"MY MACROS",62,210,340);
        Scroll(p,54,270,356,500,out _list);
        Btn(p,"+  New macro",62,788,340,62,()=>Edit(null));
        _name=At(p,new LineEdit {PlaceholderText="Macro name",MaxLength=MacroBook.LongestName},540,194,372,66);
        _picture=Btn(p,"",460,194,66,66,OpenPicker);
        _picture.TooltipText="Choose an icon";
        Field(_name,26);
        _copy=Btn(p,"Duplicate",928,194,154,66,Duplicate,size:22);
        _delete=Btn(p,"Delete",1098,194,160,66,Delete,size:22);
        Btn(p,"Save",1274,194,166,66,()=>SaveEntry(),true);
        _ability=At(p,new Dropdown(),460,280,482,62);
        Field(_ability,22);
        _ability.ItemSelected+=index=>{
            if(index==0) return;
            Append("/cast "+_ability.GetItemText((int)index));
            _ability.Select(0);
        };
        Btn(p,"+ Say",958,280,144,62,()=>Append("/say "),size:22);
        Btn(p,"+ Pause",1118,280,150,62,()=>Append("/pause 1"),size:22);
        Btn(p,"+ Timer",1284,280,156,62,()=>Append("/timer 10 Ready"),size:22);
        _script=At(p,new TextEdit { PlaceholderText="/say Pulling %t\n/attack on\n/pause 2\n/timer 10 Check target",
            WrapMode=TextEdit.LineWrappingMode.Boundary },460,360,980,362);
        Field(_script,25);
        _suggest=new(root);
        _script.TextChanged+=Suggest;
        _script.CaretChanged+=()=>{ if(Typed()!=_typed) _suggest.Hide(); };
        _script.FocusExited+=_suggest.Hide;
        root.Resized+=_suggest.Hide;
        _info=Txt(p,"",464,728,972,64,22,Muted,wrap:true);
        Btn(p,"Stop",1080,802,152,66,_book.Stop);
        Btn(p,"Save & run",1248,802,192,66,()=>{ if(SaveEntry()) _book.Start(_id!); },true,22);
        Txt(p,"/pause waits   ·   /timer counts down separately",464,802,605,66,22,Muted);
        Edit(null);
        Hide();
    }

    internal void Toggle()
    {
        if(Visible) { Close(); return; }
        _ability.Clear();
        _ability.AddItem("+ Spell, song or ability");
        foreach(var a in AbilityDatabase.For(_character).Where(_character.CanUse).Select(a=>a.Name).Distinct().Order())
            _ability.AddItem(a);
        ListEntries();
        Show();
    }

    internal void Close()
    {
        Picker?.Close();
        _suggest.Hide();
        _name.ReleaseFocus();
        _script.ReleaseFocus();
        Hide();
    }

    /// <summary>The line that is being written, up to the caret. Null in the middle of a word or with text selected.</summary>
    private string? Typed()
    {
        if(_script.GetCaretCount()!=1 || _script.HasSelection()) return null;
        string line=_script.GetLine(_script.GetCaretLine());
        int at=_script.GetCaretColumn();
        return at<line.Length && !char.IsWhiteSpace(line[at]) ? null : line[..at].TrimStart();
    }

    private void Suggest()
    {
        _typed=Typed();
        if(_typed is not {Length:>0} typed || !_script.HasFocus()) { _suggest.Hide(); return; }
        int line=_script.GetCaretLine(),column=_script.GetCaretColumn();
        // Under the start of the command, at the height of the caret, as a long line wraps.
        var start=_script.GetRectAtLineColumn(line,column-typed.Length);
        var caret=_script.GetRectAtLineColumn(line,column);
        if(caret.Position.Y<0) { _suggest.Hide(); return; }
        var to=_script.GetGlobalTransform();
        var spot=new Rect2(to*new Vector2(Math.Max(0,start.Position.X),caret.Position.Y),new Vector2(1,caret.Size.Y)*to.Scale);
        _suggest.Show(ChatUI.MatchMacro(typed),spot,above:false,scale:Math.Max(1,to.Scale.X*1.4f),wide:480);
    }

    private void Complete()
    {
        int line=_script.GetCaretLine(),column=_script.GetCaretColumn();
        bool apart=column<_script.GetLine(line).Length;
        _script.Select(line,column-_typed!.Length,line,column);
        // One step for undo.
        _script.InsertTextAtCaret(_suggest.Chosen+(apart ? "" : " "));
        _suggest.Hide();
    }

    public override void _Input(InputEvent e)
    {
        if(!Visible || !_suggest.Visible) return;
        if(e is InputEventMouseButton {Pressed:true} m && !_suggest.Covers(m.Position)) { _suggest.Hide(); return; }
        if(e is InputEventKey {Pressed:true} key)
        {
            if(key.ShiftPressed || key.CtrlPressed || key.AltPressed || key.MetaPressed) return;
            if(key.Keycode==Key.Escape) { _suggest.Hide(); GetViewport().SetInputAsHandled(); return; }
            // With nothing to choose between, the arrows move through the text.
            if(_suggest.Count==1 && key.Keycode is (Key.Up or Key.Down or Key.Pageup or Key.Pagedown)) { _suggest.Hide(); return; }
        }
        // Enter starts the next line, unless something was picked with the arrows or a name is not finished.
        if(!_suggest.Input(e,_suggest.Moved || _suggest.Unfinished(_typed!),out bool chosen)) return;
        if(chosen) Complete();
        GetViewport().SetInputAsHandled();
    }

    private void Append(string line)
    {
        _suggest.Hide();
        _script.Text=(_script.Text.TrimEnd()+"\n"+line).TrimStart();
        _script.GrabFocus();
        _script.SetCaretLine(_script.GetLineCount()-1);
        _script.SetCaretColumn(_script.GetLine(_script.GetCaretLine()).Length);
    }

    private void Edit(GameMacro? item)
    {
        if(item?.Id!=_id) Picker?.Close();
        _suggest.Hide();
        _id=item?.Id;
        _icon=item?.Icon;
        ShowPicture();
        _name.Text=item?.Name ?? "";
        _script.Text=item?.Script ?? "";
        _delete.Disabled=_copy.Disabled=item==null;
        _info.Text="Use /cast with a learned name or first-bar slot. %t inserts your target.";
        ListEntries();
    }

    private void ShowPicture()
    {
        Clear(_picture);
        var (symbol,tone)=GameIcons.Picked(_icon) ?? ("book",5);
        Icon(_picture,symbol,4,4,58,tone);
        Picker?.Mark(_icon);
    }

    private void OpenPicker()
    {
        if(Picker?.Visible==true) { Picker.Close(); return; }
        if(Picker==null)
        {
            Picker=new MacroIconPicker();
            Picker.Picked+=PickIcon;
            AddChild(Picker);
        }
        Picker.Open(_icon);
    }

    // A saved macro shows its new icon at once. A new one gets it with Save.
    private void PickIcon(string? icon)
    {
        try
        {
            if(_id is {} id) _book.SetIcon(id,icon);
            _icon=icon;
            ShowPicture();
            ListEntries();
        }
        catch(Exception e) { _info.Text=e.Message; Picker?.Mark(_icon); }
    }

    private void ListEntries()
    {
        Clear(_list);
        foreach(var m in _book.Items)
        {
            var row=Row(_list,70,()=>Edit(m),m.Id==_id);
            var (symbol,tone)=Symbol(m);
            Icon(row,symbol,9,9,52,tone);
            Txt(row,m.Name,72,0,268,70,24,m.Id==_id ? Gold : "c3bbab",bold:true);
            row.TooltipText=m.Script;
            row.SetDragForwarding(Callable.From<Vector2,Variant>(_=>{
                var preview=new Control {MouseFilter=Control.MouseFilterEnum.Ignore};
                Icon(preview,symbol,-32,-32,64,tone);
                row.SetDragPreview(preview);
                return m.Id;
            }),default,default);
        }
    }

    private bool SaveEntry()
    {
        try
        {
            var saved=_book.Save(_id,_name.Text,_script.Text,_icon);
            Edit(saved);
            _info.Text="Saved. Drag the name on the left to a hotbar.";
            return true;
        }
        catch(Exception e) { _info.Text=e.Message; return false; }
    }

    // Copies what is on screen. Changes that were not saved go to the copy alone.
    private void Duplicate()
    {
        try
        {
            Edit(_book.Save(null,_book.FreeName(_name.Text),_script.Text,_icon));
            _info.Text="Duplicated.";
            _name.GrabFocus();
            _name.SelectAll();
        }
        catch(Exception e) { _info.Text=e.Message; }
    }

    private void Delete()
    {
        if(_id is not {} id || _book.Items.FirstOrDefault(m=>m.Id==id) is not {} macro) return;
        _sure().Ask(Question.DeleteMacro,$"Delete the macro {macro.Name}?","You cannot get it back.","Delete","Keep it",()=>{
            try { _book.Delete(id); Edit(null); }
            catch(Exception e) { _info.Text=e.Message; }
        },still:()=>Visible);
    }

    public override void _Process(double delta)
    {
        if(Visible) _status.Text=_book.Status;
    }
}
