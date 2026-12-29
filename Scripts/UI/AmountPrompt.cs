using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

/// <summary>Asks how many of a stack to pick up. Enter accepts.</summary>
internal partial class AmountPrompt : PointerPrompt
{
    private readonly LineEdit _amount;
    private int _most;
    private Action<int>? _chosen;
    internal LineEdit FieldForTest=>_amount;

    internal AmountPrompt() : base("AmountRoot",300)
    {
        _amount=At(Frame,new LineEdit{MaxLength=4,SelectAllOnFocus=true},14,54,170,54);
        Field(_amount);
        _amount.TextSubmitted+=_=>Accept();
        Btn(Frame,"Take",194,54,92,54,Accept,size:21);
    }

    internal void Ask(string name,int most,Action<int> chosen)
    {
        (_most,_chosen)=(most,chosen);
        Title.Text=$"{name}  ·  1 to {most}";
        _amount.Text=most.ToString();
        Open(_amount);
    }

    private void Accept()
    {
        if(!int.TryParse(_amount.Text,out int count) || count<1) { _amount.SelectAll(); return; }
        var chosen=_chosen;
        Close();
        chosen?.Invoke(Math.Min(count,_most));
    }
}

/// <summary>Asks how many coins to pick up, of each kind. Enter accepts.</summary>
internal partial class CoinPrompt : PointerPrompt
{
    private readonly CoinFields _coins;
    private int _most;
    private Action<int>? _chosen;
    internal LineEdit CoinForTest(int i)=>_coins[i];
    internal Button TakeForTest {get;}
    internal Button AllForTest {get;}

    internal CoinPrompt() : base("CoinPromptRoot",720)
    {
        _coins=new(Frame,14,54,126,()=>_coins!.Limit(_most));
        for(int i=0;i<4;i++) _coins[i].TextSubmitted+=_=>Take(_coins.Typed);
        TakeForTest=Btn(Frame,"Take",522,54,92,54,()=>Take(_coins.Typed),size:21);
        AllForTest=Btn(Frame,"All",622,54,84,54,()=>Take(_most),size:21);
    }

    /// <param name="unit">Which kind the player typed at first: 0 for platinum to 3 for copper.</param>
    internal void Ask(int most,int unit,Action<int> chosen)
    {
        (_most,_chosen)=(most,chosen);
        Title.Text=$"Up to {Coins.Of(most)}";
        _coins.Clear();
        Open(_coins[unit]);
    }

    private void Take(long copper)
    {
        if(copper<=0) return;
        var chosen=_chosen;
        Close();
        chosen?.Invoke((int)Math.Min(copper,_most));
    }
}
