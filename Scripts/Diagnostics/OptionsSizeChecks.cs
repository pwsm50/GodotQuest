using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Makes the settings window wider and higher with the mouse. CAMP_CHECK_LAYOUT_ONLY=options with --self-test, and
/// CAMP_CHECK_ONLINE_ONLY=options on a server. It needs a display, because it resizes the game's window.
/// </summary>
internal static class OptionsSizeChecks
{
    internal static async Task Run(WorldSession world,Action<bool,string> check,Func<string,Task> picture)
    {
        var game=world.Gameplay!;
        var menu=game.Escape;
        var window=game.GetWindow();
        var view=game.GetViewport();
        var first=window.Size;
        bool had3D=!view.Disable3D;
        view.Disable3D=true; // Only the window matters, and the world is slow to draw without a graphics card.
        async Task Frames(int n=4) { for(int i=0;i<n;i++) await game.ToSignal(game.GetTree(),SceneTree.SignalName.ProcessFrame); }
        async Task Resize(Vector2I size)
        {
            window.Size=size;
            for(int i=0;i<60 && window.Size!=size;i++) await Frames(1);
            await Frames(6);
        }
        async Task Haul(Vector2 from,Vector2 by)
        {
            async Task Move(Vector2 at,bool held) { view.PushInput(new InputEventMouseMotion{Position=at,GlobalPosition=at,ButtonMask=held?MouseButtonMask.Left:0},true); await Frames(2); }
            async Task Button(Vector2 at,bool down) { view.PushInput(new InputEventMouseButton{Position=at,GlobalPosition=at,ButtonIndex=MouseButton.Left,Pressed=down},true); await Frames(2); }
            await Move(from,false); await Button(from,true); await Move(from+by/2,true); await Move(from+by,true); await Button(from+by,false);
            await Frames();
        }
        static bool Near(float a,float b,float by=6)=>Math.Abs(a-b)<=by;
        static bool Same(Rect2 a,Rect2 b)=>Near(a.Position.X,b.Position.X,1) && Near(a.Position.Y,b.Position.Y,1) && Near(a.Size.X,b.Size.X,1) && Near(a.Size.Y,b.Size.Y,1);
        var page=menu.OptionsForTest;
        var list=menu.OptionsScrollForTest;
        Rect2 Area()=>page.GetGlobalRect();
        string[] tabs=["graphics","themes","audio","gameplay","chat","controls"];
        bool Unscaled()=>Near(page.Scale.X,.76f,.01f) && Near(page.Scale.Y,.76f,.01f);

        await Resize(new(1920,1080));
        menu.OpenOptions();
        await Frames(20);
        var usual=Area();
        check(Unscaled() && Near(usual.Size.X,1326*.76f) && Near(list.Size.Y,560),$"it opens in its usual size  {usual}, list {list.Size}");
        await picture("options-usual");

        await Haul(new(usual.End.X-3,usual.GetCenter().Y),new(400,0));
        var wide=Area();
        check(Near(wide.Size.X,usual.Size.X+400) && Near(wide.Size.Y,usual.Size.Y) && Near(wide.Position.X,usual.Position.X) && Unscaled(),$"the right side makes it wider only  {wide}");
        await Haul(new(wide.GetCenter().X,wide.End.Y-3),new(0,250));
        var high=Area();
        check(Near(high.Size.Y,usual.Size.Y+250) && Near(high.Size.X,wide.Size.X) && Unscaled(),$"the lower side makes it higher only  {high}");
        check(Near(list.Size.Y,560+250/.76f,9),$"the list gets all of the height  {list.Size}");
        await Haul(high.Position+new Vector2(4,4),new(-200,-100));
        var large=Area();
        check(Near(large.Size.X,high.Size.X+200) && Near(large.Size.Y,high.Size.Y+100) && Near(large.End.X,high.End.X) && Near(large.End.Y,high.End.Y) && Unscaled(),$"a corner does both without scaling  {large}");
        foreach(string tab in tabs)
        {
            menu.SelectTab(tab);
            await Frames(tab=="themes" ? 30 : 6);
            check(Same(Area(),large) && list.GetChild<Control>(0).Size.X<=list.Size.X+1,$"{tab} fits  {Area()}");
            await picture("options-"+tab);
        }
        float row=menu.ThemesForTest[0].Position.Y;
        check(menu.ThemesForTest.Count(s=>s.Position.Y==row)>3,"more themes lie beside each other");

        FloatingPanel.ReadAll();
        await Frames();
        check(Same(Area(),large),"the size comes back from the file  "+Area());
        menu.Close(); await Frames(); menu.OpenOptions(); await Frames();
        check(Same(Area(),large),"and is there when it opens again");

        foreach(var size in new Vector2I[] { new(1280,1024),new(1280,720),new(3440,1440) })
        {
            await Resize(size);
            check(new Rect2(Vector2.Zero,view.GetVisibleRect().Size).Grow(.1f).Encloses(Area()) && Unscaled(),$"{size}: it fits the screen  {Area()} of {view.GetVisibleRect().Size}");
        }
        await Resize(new(1920,1080));
        check(Same(Area(),large),"back on the first screen it is as before");

        await Haul(new(large.End.X-3,large.End.Y-3),new(-3000,-3000));
        var small=Area();
        check(Near(small.Size.X,usual.Size.X) && small.Size.Y<usual.Size.Y-50 && list.Size.Y>=200 && small.Position.IsEqualApprox(large.Position) && Unscaled(),$"it stops at its smallest size  {small}, list {list.Size}");
        foreach(string tab in tabs)
        {
            menu.SelectTab(tab);
            await Frames(6);
            check(Same(Area(),small),$"{tab} keeps the smallest size  {Area()}");
        }
        await picture("options-small");
        await Haul(new(small.End.X-3,small.End.Y-3),new(9000,9000));
        var most=Area();
        var screen=view.GetVisibleRect().Size;
        check(most.End.X<=screen.X && most.End.Y<=screen.Y && most.End.X>screen.X-10 && most.End.Y>screen.Y-10 && Unscaled(),$"and at the edge of the screen  {most}");
        await picture("options-most");
        menu.SelectTab("graphics");
        menu.Close();
        view.Disable3D=!had3D;
        await Resize(first);
    }
}
