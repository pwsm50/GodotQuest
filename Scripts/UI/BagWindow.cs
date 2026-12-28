using CampCheck.Game.Items;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

/// <summary>One open container. It moves, snaps and wraps its slots the way a hotbar does.</summary>
internal partial class BagWindow : CanvasLayer
{
    private const int Cell=120, Gap=5, Header=40;
    private readonly Control _root,_dismiss;
    private readonly Panel _frame,_menu;
    private readonly Label _title;
    private readonly Button _close;
    private readonly ItemCell[] _cells;
    private readonly CharacterSheetUI _sheet;
    private readonly ScreenPlaces _places;
    private Vector2 _anchor,_direction;
    internal InventoryItem Container {get;}
    internal event Action? Closed;
    internal Control FrameForTest=>_frame;
    internal Button CellForTest(int i)=>_cells[i].Button;
    private BagWindowSave Data=>Container.Window!;

    internal BagWindow(CharacterSheetUI sheet,InventoryItem container)
    {
        _sheet=sheet;
        Container=container;
        Layer=21;
        _root=Root(this,"BagRoot");
        _frame=Box(_root,0,0,Cell,Cell,"0e1018f4","735d37",12);
        _frame.MouseFilter=Control.MouseFilterEnum.Stop;
        if(Data.Places is not {Count:>0}) Data.Places=[new() { X=Data.X,Y=Data.Y,Scale=Data.Cell,Columns=Data.Columns }];
        _places=new(_root,_frame,Data.Places,()=>_frame.Size,false);
        _title=Txt(_frame,ItemDatabase.Get(container.Id)?.Name??container.Id,12,3,80,Header-4,19,Gold,true);
        _close=Btn(_frame,"×",0,7,28,28,Close,size:20);
        _cells=new ItemCell[container.Slots.Length];
        for(int i=0;i<_cells.Length;i++)
        {
            _cells[i]=sheet.MakeCell(_frame,0,0,Cell,()=>container,i);
            var cell=_cells[i];
            cell.Button.GuiInput+=e=>{ if(!CharacterSheetUI.TakesRightClick(cell)) Context(e); };
        }
        _frame.GuiInput+=Context;
        _dismiss=At(_root,new Control{Visible=false,MouseFilter=Control.MouseFilterEnum.Stop},0,0,1,1);
        _dismiss.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        _dismiss.GuiInput+=e=>{ if(e is InputEventMouseButton {Pressed:true}) _dismiss.Hide(); };
        _menu=Box(_dismiss,0,0,316,160,"101219","77603a");
        _menu.MouseFilter=Control.MouseFilterEnum.Stop;
        new WindowGesture
        {
            Reflow=(corner,direction,start,delta)=>Resize(corner,direction,start+delta),
            Finished=()=>{
                if(_direction==Vector2.Zero) return;
                var direction=_direction;
                _direction=Vector2.Zero;
                Arrange();
                Place(_anchor-_frame.Size*(-direction).Max(Vector2.Zero));
            },
            Locked=()=>Data.Locked || _dismiss.Visible,
            EmptySlot=hit=>!sheet.IsCarrying && _cells.Any(c=>c.Button==hit && c.Stack==null),
            Changed=(pos,_)=>Place(pos)
        }.Bind(_frame,true);
        _root.Resized+=()=>Arrange();
        if(Data.Id.Length==0) Data.Id=Guid.NewGuid().ToString("N");
        // Bags are saved with the character.
        Ready+=()=>WindowSnap.Add(new() { Key="bag"+Data.Id,Root=_root,Panel=_frame,Places=_places,Locked=()=>Data.Locked,
            Fitted=(wide,length)=>Fitted(wide,length)?.Size,Fit=Fit,Save=()=>{} });
        Arrange();
    }

    internal void Close()
    {
        if(IsQueuedForDeletion()) return;
        Closed?.Invoke();
        Hide();
        QueueFree();
    }

    internal void UpdateCells()
    {
        foreach(var cell in _cells) cell.Update(_sheet.IsCarried(cell));
    }

    private const int SmallestCell=45, LargestCell=120;
    private float CellSize
    {
        get
        {
            float size=Math.Clamp(_places.Current.Scale,SmallestCell,LargestCell);
            return _places.Current.Exact ? size : UiEditController.Snap(size);
        }
    }
    private float Pitch=>CellSize+Gap;

    private void Arrange(Vector2 preview=default)
    {
        if(_root.Size.X<1 || _root.Size.Y<1) return;
        int count=_cells.Length;
        int maxCols=Math.Clamp((int)((_root.Size.X-Gap)/Pitch+.001f),1,count);
        int maxRows=Math.Max(1,(int)((_root.Size.Y-Gap-Header)/Pitch+.001f));
        int cols=Math.Clamp(_places.Current.Columns,Math.Min(maxCols,(count+maxRows-1)/maxRows),maxCols);
        int rows=(count+cols-1)/cols;
        var size=new Vector2(cols*Pitch+Gap,rows*Pitch+Gap+Header).Max(preview);
        if(!_places.Current.Exact) size=WindowGesture.GridSize(_root,size);
        _frame.Size=size;
        _title.Size=new(Math.Max(0,size.X-50),Header-4);
        _close.Position=new(size.X-35,7);
        for(int i=0;i<count;i++)
        {
            _cells[i].Button.Position=new(Gap+i%cols*Pitch,Header+(i/cols)*Pitch);
            _cells[i].Button.Scale=Vector2.One*CellSize/Cell;
        }
        _frame.Position=WindowGesture.GridPosition(_root,size,_places.Position(size));
        WindowSnap.Touch(_frame);
    }

    /// <summary>As many slots side by side as keep them near their size, so that the bag is that wide or high.</summary>
    private (int Columns,float Cell,Vector2 Size)? Fitted(bool wide,float length)
    {
        (int Columns,float Cell,Vector2 Size)? best=null;
        int count=_cells.Length;
        foreach(int columns in Enumerable.Range(1,count).Where(c=>count%c==0 || c==_places.Current.Columns))
        {
            int rows=(count+columns-1)/columns;
            float cell=(wide ? (length-Gap)/columns : (length-Gap-Header)/rows)-Gap;
            if(cell<SmallestCell || cell>LargestCell) continue;
            var size=new Vector2(columns,rows)*(cell+Gap)+new Vector2(Gap,Gap+Header);
            if(size.X>_root.Size.X+.1f || size.Y>_root.Size.Y+.1f) continue;
            if(best is not {} other || Math.Abs(Math.Log(cell/CellSize))<Math.Abs(Math.Log(other.Cell/CellSize))) best=(columns,cell,size);
        }
        return best;
    }

    private void Fit(bool wide,float length)
    {
        if(Fitted(wide,length) is not {} fit) return;
        var place=_places.Edit();
        (place.Columns,place.Scale,place.Exact)=(Data.Columns=fit.Columns,fit.Cell,true);
        var at=_frame.Position;
        Arrange();
        Place(at);
    }

    internal Rect2 Area=>new(_frame.Position,_frame.Size);

    /// <summary>The first time a bag opens it goes beside those that are open, from the lower right corner on.</summary>
    internal void FindPlace(IEnumerable<Rect2> taken)
    {
        var others=taken.Select(r=>r.Grow(Gap)).ToList();
        var free=_root.Size-_frame.Size;
        if(free.X<0 || free.Y<0) return;
        const int Step=20;
        for(float x=free.X;x>=0;x-=Step)
            for(float y=free.Y;y>=0;y-=Step)
            {
                var spot=new Rect2(x,y,_frame.Size);
                if(others.Exists(o=>o.Intersects(spot)) || !ScreenPlaces.IsFree(spot)) continue;
                Place(spot.Position);
                return;
            }
    }

    private void Place(Vector2 pos)
    {
        _places.MoveTo(pos,_frame.Size);
        Arrange();
    }

    private void Resize(Vector2 anchor,Vector2 direction,Vector2 desired)
    {
        var step=UiEditController.GridStep;
        var room=new Vector2(direction.X<0 ? anchor.X : _root.Size.X-anchor.X,direction.Y<0 ? anchor.Y : _root.Size.Y-anchor.Y);
        var size=WindowGesture.GridSize(_root,desired.Min((room/step).Floor()*step).Max(new Vector2(Pitch+Gap,Pitch+Gap+Header)));
        bool vertical=direction.X==0;
        (_anchor,_direction)=(anchor,direction);
        _places.Edit().Columns=Data.Columns=ActionBarUI.ReflowColumns(vertical ? size.Y-Header : size.X,Gap,Pitch,vertical,_cells.Length);
        // Only the live preview may extend beyond the wrapped slots.
        Arrange(new Vector2(vertical ? 0 : size.X,direction.Y==0 ? 0 : size.Y));
        var pos=anchor-size*(-direction).Max(Vector2.Zero)+(size-_frame.Size)*direction.Max(Vector2.Zero);
        _frame.Position=WindowGesture.GridPosition(_root,_frame.Size,pos);
        _places.MoveTo(_frame.Position,_frame.Size);
    }

    private void Context(InputEvent e)
    {
        if(e is not InputEventMouseButton {Pressed:true,ButtonIndex:MouseButton.Right} click) return;
        Clear(_menu);
        Btn(_menu,Data.Locked?"Unlock position":"Lock position",12,12,292,51,()=>{ Data.Locked=!Data.Locked; _dismiss.Hide(); },size:22);
        var label=Txt(_menu,$"Icon size   {CellSize:0} px",20,69,272,40,21,Gold);
        var slider=At(_menu,new HSlider{MinValue=45,MaxValue=120,Step=5,Value=CellSize,FocusMode=Control.FocusModeEnum.None},20,111,272,34);
        slider.ValueChanged+=value=>{
            var place=_places.Edit();
            (place.Scale,place.Exact)=((float)value,false);
            Arrange();
            WindowSnap.Changed(_frame);
            label.Text=$"Icon size   {CellSize:0} px";
        };
        _menu.Position=click.GlobalPosition.Clamp(Vector2.Zero,(_dismiss.Size-_menu.Size).Max(Vector2.Zero));
        _dismiss.Show();
    }
}
