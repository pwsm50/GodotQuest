using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

/// <summary>Asks whether to join a group or raid. It stays until the player answers or the offer lapses.</summary>
internal partial class InvitePrompt : CanvasLayer
{
    private readonly Panel _box;
    private readonly Label _title,_detail;
    private readonly Button _join;
    internal event Action<bool>? Answered;
    internal string TitleForTest=>_title.Text;
    internal Button JoinForTest=>_join;
    internal Button DenyForTest {get;}

    /// <param name="height">Where it is on the screen, from the top.</param>
    internal InvitePrompt(float height=.3f)
    {
        Layer=27;
        var root=Root(this,"InviteRoot");
        _box=Box(root,0,0,480,178,"101219","77603a",14);
        _box.MouseFilter=Control.MouseFilterEnum.Stop;
        _title=Txt(_box,"",20,14,440,42,23,Gold,true,Center);
        _detail=Txt(_box,"",20,56,440,34,18,Muted,align:Center);
        _join=Btn(_box,"",20,106,214,52,()=>Answered?.Invoke(true),true,21);
        DenyForTest=Btn(_box,"Deny Invite",246,106,214,52,()=>Answered?.Invoke(false),size:21);
        void Arrange()=>_box.Position=((root.Size-_box.Size)*new Vector2(.5f,height)).Max(Vector2.Zero);
        root.Resized+=Arrange;
        Arrange();
        Hide();
    }

    internal void Ask(string from,bool raid,string detail)
        =>Ask($"{from} invites you to join a {(raid?"raid":"group")}",detail,raid ? "Join Raid" : "Join Group","Deny Invite");

    internal void Ask(string title,string detail,string yes,string no)
    {
        (_title.Text,_detail.Text,_join.Text,DenyForTest.Text)=(title,detail,yes,no);
        Show();
    }
}
