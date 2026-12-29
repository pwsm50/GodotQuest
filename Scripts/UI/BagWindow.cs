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
        bool scaled=Unscale(Data);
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
        Ready+=()=>
        {
            WindowSnap.Add(new() { Key="bag"+Data.Id,Root=_root,Panel=_frame,Places=_places,Steps=true,Locked=()=>Data.Locked,
                Fitted=(wide,length)=>Fitted(wide,length)?.Size,Fit=Fit,Save=()=>{} });
            if(scaled) WindowSnap.FitAgain(_frame);
        };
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

    private int CellSize=>(int)UiEditController.Snap(Math.Clamp(_places.Current.Scale,45,120));
    private int Pitch=>CellSize+Gap;

    private void Arrange(Vector2 preview=default)
    {
        if(_root.Size.X<1 || _root.Size.Y<1) return;
        int count=_cells.Length;
        int maxCols=Math.Clamp((int)(_root.Size.X-Gap)/Pitch,1,count);
        int maxRows=Math.Max(1,(int)(_root.Size.Y-Gap-Header)/Pitch);
        int cols=Math.Clamp(_places.Current.Columns,Math.Min(maxCols,(count+maxRows-1)/maxRows),maxCols);
        int rows=(count+cols-1)/cols;
        var size=WindowGesture.GridSize(_root,new Vector2(cols*Pitch+Gap,rows*Pitch+Gap+Header).Max(preview));
        _frame.Size=size;
        _title.Size=new(Math.Max(0,size.X-50),Header-4);
        _close.Position=new(size.X-35,7);
        for(int i=0;i<count;i++)
        {
            _cells[i].Button.Position=new(Gap+i%cols*Pitch,Header+i/cols*Pitch);
            _cells[i].Button.Scale=Vector2.One*CellSize/Cell;
        }
        _frame.Position=WindowGesture.GridPosition(_root,size,_places.Position(size));
        WindowSnap.Touch(_frame);
    }

    /// <summary>The slots keep their size, so the bag gets as wide or high as whole slots allow, and no more than that.</summary>
    private (int Columns,Vector2 Size)? Fitted(bool wide,float length)
    {
        int count=_cells.Length,most=(int)((length-Gap-(wide ? 0 : Header))/Pitch+.001f);
        if(most<1) return null;
        int columns=wide ? Math.Min(most,count) : (count+most-1)/most;
        var size=new Vector2(columns,(count+columns-1)/columns)*Pitch+new Vector2(Gap,Gap+Header);
        return size.X<=_root.Size.X && size.Y<=_root.Size.Y ? (columns,size) : null;
    }

    private void Fit(bool wide,float length)
    {
        if(Fitted(wide,length) is not {} fit) return;
        _places.Edit().Columns=Data.Columns=fit.Columns;
        var at=_frame.Position;
        Arrange();
        Place(at);
    }

    /// <summary>For a short time bags that were snapped had larger or smaller slots, marked as exact. They get their own size back.</summary>
    private static bool Unscale(BagWindowSave data)
    {
        var scaled=data.Places!.Where(p=>p.Exact).ToList();
        float usual=data.Places!.Find(p=>!p.Exact)?.Scale ?? data.Cell;
        foreach(var place in scaled) (place.Scale,place.Exact)=(usual,false);
        return scaled.Count>0;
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
        var label=Txt(_menu,$"Icon size   {CellSize} px",20,69,272,40,21,Gold);
        var slider=At(_menu,new HSlider{MinValue=45,MaxValue=120,Step=5,Value=CellSize,FocusMode=Control.FocusModeEnum.None},20,111,272,34);
        slider.ValueChanged+=value=>{
            _places.Edit().Scale=(float)value;
            Arrange();
            WindowSnap.Changed(_frame);
            label.Text=$"Icon size   {CellSize} px";
        };
        _menu.Position=click.GlobalPosition.Clamp(Vector2.Zero,(_dismiss.Size-_menu.Size).Max(Vector2.Zero));
        _dismiss.Show();
    }
}
