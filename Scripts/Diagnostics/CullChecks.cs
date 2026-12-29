using CampCheck.Game;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// The camera that is detached to see what the main one skips. CAMP_CHECK_FEEL_ONLY=cull with --zone, CAMP_CHECK_ONLINE_ONLY=cull
/// on a server. With a display it compares the tool's count with that of Godot's renderer in many directions.
/// </summary>
internal static class CullChecks
{
    internal static async Task World(GameplaySession game, WorldSession world, Action<bool, string> check, Func<string, Task> capture)
    {
        async Task Frames(int n) { for (int i = 0; i < n; i++) await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame); }
        async Task Key(Key key, bool shift = false)
        {
            foreach (bool down in new[] { true, false })
            {
                game.GetViewport().PushInput(new InputEventKey { PhysicalKeycode = key, Keycode = key, Pressed = down, ShiftPressed = shift });
                await Frames(1);
            }
            await Frames(2);
        }
        bool draws = DisplayServer.GetName() != "headless";
        var (rig, root) = (world.CameraRig, game.GetTree().Root);
        game.Character.DebugUnkillable = true;
        await Frames(draws ? 90 : 30);

        await Key(Godot.Key.F12);
        check(game.FreeCamera == null, "without debug mode the key does nothing");
        game.Escape.SetDebugEnabled(true);
        game.DebugTools!.Hide();
        world.Player!.SetDebugMovement(true, false);
        await Frames(3);

        if (draws) await Compare(game, world, check, Frames);

        var before = draws ? Picture(root) : null;
        await Key(Godot.Key.F12);
        var tool = game.FreeCamera;
        check(tool != null, "the key detaches the camera");
        if (tool == null) return;
        await Frames(20);
        check(root.GetCamera3D() == rig.Camera && !world.Player.InputEnabled, "the main camera stays the one that the game follows, and the character stands still");
        check(tool.Watch.Pieces.Any(p => p.Seen) && tool.Watch.Pieces.Any(p => !p.Seen), "some pieces are drawn and some skipped: " + tool.Counts.Replace('\n', ' '));

        var (eye, stood) = (tool.Eye.GlobalPosition, world.Player.GlobalPosition);
        Input.ParseInputEvent(new InputEventKey { PhysicalKeycode = Godot.Key.W, Keycode = Godot.Key.W, Pressed = true });
        await Frames(20);
        check(tool.Eye.GlobalPosition.DistanceTo(eye) > .1f && world.Player.GlobalPosition.DistanceTo(stood) < .2f, "the keys fly the camera and not the character");
        await Key(Godot.Key.F12, true);
        eye = tool.Eye.GlobalPosition;
        await Frames(40);
        check(!tool.Flies && tool.Eye.GlobalPosition == eye && world.Player.GlobalPosition.DistanceTo(stood) > .1f, "after the switch they move the character and not the camera");
        Input.ParseInputEvent(new InputEventKey { PhysicalKeycode = Godot.Key.W, Keycode = Godot.Key.W, Pressed = false });
        await Frames(3);

        // Turning the main camera changes at once what counts.
        var seen = tool.Watch.Pieces.Where(p => p.Seen).Select(p => p.Node).ToHashSet();
        rig.AddYaw(Mathf.Pi);
        await Frames(2);
        check(!seen.SetEquals(tool.Watch.Pieces.Where(p => p.Seen).Select(p => p.Node)), "turning the main camera changes what is skipped");
        rig.AddYaw(-Mathf.Pi);
        await Key(Godot.Key.F12, true);

        // From high behind, with the whole view ahead.
        var main = rig.Camera;
        tool.Eye.GlobalPosition = main.GlobalPosition + main.GlobalBasis.Z * 90f + Vector3.Up * 160f;
        tool.LookAlong(main.GlobalRotation.Y, -.75f);
        await Frames(20);
        await capture("cull-hidden");
        tool.ButtonsForTest.Show.EmitSignal(BaseButton.SignalName.Pressed);
        tool.ButtonsForTest.Boxes.EmitSignal(BaseButton.SignalName.Pressed);
        await Frames(20);
        check(tool.Skipped == DetachedCamera.Show.Red && tool.Boxes, "the buttons show the skipped pieces in red, and the boxes");
        await capture("cull-red");
        tool.SetBoxes(false);
        tool.Set(DetachedCamera.Show.All);
        await Frames(10);
        await capture("cull-all");
        tool.Set(DetachedCamera.Show.Hidden);

        await Key(Godot.Key.F12);
        check(game.FreeCamera == null && !root.Disable3D && world.Player.InputEnabled, "the same key goes back");
        await Frames(10);
        if (draws)
        {
            await capture("cull-back");
            await Compare(game, world, check, Frames);
        }
        await Key(Godot.Key.F12);
        check(game.FreeCamera != null, "it can be detached again");
        game.Escape.SetDebugEnabled(false);
        await Frames(3);
        check(game.FreeCamera == null && !root.Disable3D, "leaving debug mode puts it away");
    }

    /// <summary>Godot counts each surface of a piece.</summary>
    private static int Surfaces(GeometryInstance3D node) => node switch
    {
        MultiMeshInstance3D { Multimesh.Mesh: { } one } => one.GetSurfaceCount(),
        GpuParticles3D particles => Enumerable.Range(0, particles.DrawPasses).Sum(i => particles.GetDrawPassMesh(i)?.GetSurfaceCount() ?? 0),
        CpuParticles3D { Mesh: { } drop } => drop.GetSurfaceCount(),
        _ => RenderingServer.MeshGetSurfaceCount(node.GetBase()),
    };

    private static Image Picture(Viewport view) => view.GetTexture().GetImage();

    /// <summary>The tool's count against that of the renderer, all around and up and down.</summary>
    private static async Task Compare(GameplaySession game, WorldSession world, Action<bool, string> check, Func<int, Task> frames)
    {
        var (rig, watch) = (world.CameraRig, new CullWatch());
        int directions = 0, off = 0, worst = 0;
        string all = "";
        game.GetTree().Paused = true;
        for (int turn = 0; turn < 24; turn++)
        {
            rig.AddYaw(Mathf.Tau / 24f);
            await frames(1);
            watch.Gather(world.WorldRoot.GetWorld3D(), rig.Camera.CullMask, _ => false);
            watch.Judge(rig.Camera);
            int mine = watch.Pieces.Where(p => p.Seen).Sum(p => Surfaces(p.Node));
            await game.ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
            int godot = (int)RenderingServer.ViewportGetRenderInfo(game.GetTree().Root.GetViewportRid(), RenderingServer.ViewportRenderInfoType.Visible, RenderingServer.ViewportRenderInfo.ObjectsInFrame);
            all += $" {mine}/{godot}";
            directions++;
            if (mine != godot)
            {
                off++;
                // Whoever stands closest to the edge is the likely one.
                all += "[" + string.Join(",", watch.Pieces.Where(p => p.Seen && Surfaces(p.Node) == mine - godot).Take(6).Select(p => p.Node.GetType().Name + ":" + p.Node.Name)) + "]";
            }
            worst = Math.Max(worst, Math.Abs(mine - godot));
        }
        game.GetTree().Paused = false;
        // One name over a head at the very edge can differ: its box changes with its text.
        check(worst <= 2 && off <= directions / 6, $"the tool counts as Godot's renderer in {directions - off} of {directions} directions, at most {worst} apart (tool/Godot:{all}), {watch.Pieces.Count} pieces");
    }

    internal static async Task Online(CampCheckApp app, Action<string> tell, Action<bool, string> check, Func<Func<bool>, string, double, Task> until, Func<string, Task> capture)
    {
        var game = app.World!.Gameplay!;
        game.Escape.SetDebugEnabled(true);
        game.DetachCamera(true);
        check(!game.Escape.DebugEnabled && game.FreeCamera == null, "on a server the camera stays where it is without the host's word");
        tell("debug " + game.Character.Name);
        await until(() => app.Online!.MayDebug, "the host's word", 10);
        await World(game, app.World!, check, capture);
        game.Escape.SetDebugEnabled(true);
        game.DetachCamera(true);
        check(game.FreeCamera != null, "with the host's word it detaches");
        tell("debug " + game.Character.Name);
        await until(() => game.FreeCamera == null, "the camera goes back when the host takes the tools away", 10);
        check(!game.GetTree().Root.Disable3D, "and the world is drawn again");
    }
}
