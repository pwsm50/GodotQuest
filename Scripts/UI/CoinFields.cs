using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

/// <summary>Four input fields for an amount of money: platinum, gold, silver, copper.</summary>
internal sealed class CoinFields
{
    private static readonly (string Name,int Worth)[] Units=[("p",1000),("g",100),("s",10),("c",1)];
    private readonly LineEdit[] _fields=new LineEdit[4];
    internal LineEdit this[int i]=>_fields[i];

    /// <param name="typed">Called with every key.</param>
    /// <param name="drop">A click on a field while coins are on the pointer. True when it took them.</param>
    internal CoinFields(Control parent,int left,int y,int pitch,Action? typed=null,Func<bool>? drop=null)
    {
        for(int i=0;i<4;i++)
        {
            var field=_fields[i]=At(parent,new LineEdit{MaxLength=7,PlaceholderText="0"},left+i*pitch,y,88,52);
            Field(field,22);
            if(typed!=null) field.TextChanged+=_=>typed();
            if(drop!=null) field.GuiInput+=e=>{
                if(e is not InputEventMouseButton {Pressed:true,ButtonIndex:MouseButton.Left} || !drop()) return;
                field.AcceptEvent();
                field.ReleaseFocus();
            };
            Txt(parent,Coins.For(Units[i].Name)+Units[i].Name,left+i*pitch+90,y,28,52,16,Gold);
        }
    }

    internal bool Empty=>_fields.All(f=>string.IsNullOrWhiteSpace(f.Text));
    /// <summary>What the fields add up to, in copper.</summary>
    internal long Typed
    {
        get
        {
            long sum=0;
            for(int i=0;i<4;i++) if(int.TryParse(_fields[i].Text,out int n) && n>0) sum+=(long)n*Units[i].Worth;
            return sum;
        }
    }

    internal void Clear() { foreach(var field in _fields) field.Text=""; }
    internal void Fill(int copper)
    {
        for(int i=0;i<4;copper%=Units[i++].Worth) _fields[i].Text=copper/Units[i].Worth is >0 and var n ? n.ToString() : "";
    }
    /// <summary>Nobody can give more than they have.</summary>
    internal void Limit(int most) { if(Typed>most) Fill(most); }
}
