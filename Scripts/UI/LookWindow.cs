using CampCheck.Game;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

/// <summary>The interfaces of all characters. A click puts one on at once, to look at, and Keep makes it stay.</summary>
internal sealed partial class LookWindow : CanvasLayer
{
    internal const string RootName="CharacterLooks";
    private const int Wide=1380,High=980;
    private readonly Label _badge;
    private readonly VBoxContainer _list;
    private readonly Button _keep;
    private List<UiLook> _looks=[];
    private string _own="",_shown="";

    /// <summary>Puts on an interface.</summary>
    internal required Action<UiLook> Try { get; init; }
    /// <summary>The player has decided: the one that is on stays, or their own comes back.</summary>
    internal required Action<bool> Done { get; init; }
    internal IEnumerable<string> RowsForTest=>_looks.Select(l=>l.Name);

    internal LookWindow()
    {
        Layer=24;
        var root=Root(this,RootName);
        var p=Window(root,Wide,High,"CHARACTER UI","","person",()=>Close(false),out _badge,out _);
        Scroll(p,48,190,Wide-96,High-190-120,out _list);
        _keep=Btn(p,"Keep",Wide-48-2*200-12,High-94,200,62,()=>Close(true),true);
        Btn(p,"Cancel",Wide-48-200,High-94,200,62,()=>Close(false));
        Hide();
    }

    internal void Open(string own)
    {
        if (Visible) return;
        _own=_shown=own;
        _looks=UiLooks.List().OrderByDescending(l=>l.Id==own).ToList();
        Show();
        Display();
    }

    internal void Close(bool keep)
    {
        if (!Visible) return;
        Hide();
        Done(keep && _shown!=_own);
    }

    private void Display()
    {
        string? chosen=UiLooks.Default;
        _badge.Text=_looks.Find(l=>l.Id==chosen) is { } model ? $"New characters: {model.Name}" : "New characters: last played";
        _keep.Disabled=_shown==_own;
        Clear(_list);
        foreach (var look in _looks)
        {
            var row=Row(_list,84,()=>Pick(look),look.Id==_shown);
            row.Name="Look_"+look.Id;
            Txt(row,look.Name,26,8,900,40,28,Gold,true);
            Txt(row,$"Level {look.Level} {look.Class}{(look.Server=="" ? "" : "  ·  "+look.Server)}{(look.Id==_own ? "  ·  this character" : "")}",26,46,900,30,20,Muted);
            bool on=look.Id==chosen;
            var star=Btn(row,"Default",Wide-96-190,16,170,52,()=>{ UiLooks.SetDefault(on ? null : look); Display(); },on,21);
            star.Name="Default";
            star.TooltipText=on ? "New characters start with this UI" : "Start new characters with this UI";
        }
    }

    private void Pick(UiLook look)
    {
        if (look.Id==_shown) return;
        _shown=look.Id;
        Try(look);
        Display();
    }
}
