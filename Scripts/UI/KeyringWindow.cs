using CampCheck.Game.Characters;
using CampCheck.Game.Items;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

/// <summary>The keys of the character, which take no place in the bags. They move like everything else. docs/reference/keyring.md.</summary>
internal sealed partial class KeyringWindow : CanvasLayer
{
    private const int Pitch=126, RowHigh=134, Left=24, Top=100, Wide=2*Left+Keyring.Row*Pitch-6+BarWide+6, High=Top+3*RowHigh+18;
    private readonly CharacterSheetUI _sheet;
    private readonly CharacterState _character;
    private readonly Func<IEnumerable<int>> _remembered;
    private readonly Control _grid;
    private readonly List<ItemCell> _cells=[];
    /// <summary>Keys that a quest has noted for good, though the character has the thing itself no longer. They can only be looked at.</summary>
    private readonly InventoryItem _noted=new();
    private int _own=-1;

    internal IReadOnlyList<ItemCell> CellsForTest=>_cells;
    internal Button CloseForTest {get;}

    /// <param name="remembered">EverQuest's numbers of the keys that quests have noted.</param>
    internal KeyringWindow(CharacterSheetUI sheet,CharacterState character,Func<IEnumerable<int>> remembered)
    {
        (_sheet,_character,_remembered)=(sheet,character,remembered);
        Layer=24;
        var root=Root(this,"KeyringRoot");
        var p=Box(root,0,0,Wide,High,"101219","76603c",22);
        _=new FloatingPanel(root,p,"KeyringRoot",.7f,new Vector2(.62f,.3f));
        Icon(p,CharacterSheetUI.KeyPicture,Left,18,56);
        Txt(p,"Keyring",Left+72,14,460,62,30,Gold,true);
        CloseForTest=Btn(p,"×",Wide-84,18,60,56,Hide,size:32);
        Rule(p,Left,86,Wide-2*Left);
        Scroll(p,Left,Top,Wide-2*Left-BarWide,3*RowHigh,out var list,0);
        _grid=new Control{MouseFilter=Control.MouseFilterEnum.Pass};
        list.AddChild(_grid);
        Hide();
    }

    internal void Toggle()
    {
        if(Visible) { Hide(); return; }
        Fill();
        Show();
    }

    public override void _Process(double delta) { if(Visible) Fill(); }

    private void Fill()
    {
        var pack=_character.Inventory;
        var has=pack.KeyRing.Slots.OfType<InventoryItem>().Select(k=>k.Id).ToHashSet();
        var noted=_remembered().Select(DroppedItems.FindId).OfType<string>().Where(id=>!has.Contains(id)).Distinct().ToList();
        int own=pack.KeyRing.Slots.Length;
        if(own!=_own || !noted.SequenceEqual(_noted.Slots.Select(s=>s!.Id)))
        {
            _own=own;
            _noted.Slots=[..noted.Select(id=>new InventoryItem{Id=id})];
            _cells.Clear();
            Clear(_grid);
            for(int i=0;i<own+noted.Count;i++)
            {
                int at=i, x=i%Keyring.Row*Pitch, y=i/Keyring.Row*RowHigh;
                _cells.Add(i<noted.Count ? _sheet.MakeView(_grid,x,y,128,()=>_noted,at) : _sheet.MakeCell(_grid,x,y,128,()=>_character.Inventory.KeyRing,at-noted.Count));
            }
            _grid.CustomMinimumSize=new(0,(_cells.Count+Keyring.Row-1)/Keyring.Row*RowHigh-6);
        }
        foreach(var cell in _cells) cell.Update(_sheet.IsCarried(cell));
    }
}
