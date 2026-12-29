using System.Diagnostics;
using CampCheck.World;
using Godot;

namespace CampCheck;

// A zone that was loaded because the player came close to its zone line, and then did not cross. docs/reference/zone-lines.md.
public sealed partial class WorldSession
{
    private const double DismantlingMs = 2;

    /// <summary>Moves the character to where they really arrive, before anybody sees the zone.</summary>
    internal void ExpectAt(Vector3 at, float yaw)
    {
        PlayerSpawn = at;
        Player!.TeleportTo(at);
        Player.SetFacingYaw(yaw);
        CameraRig.AddYaw(yaw - Mathf.Pi - CameraRig.Yaw);
        CameraRig.Snap();
    }

    private const int StepFrames = 2;
    private static readonly float[] DrawnUpTo = [5f, 20f, 60f, 200f, float.MaxValue];

    /// <summary>
    /// Draws the zone in a tiny picture that nobody sees. The graphics card gets everything ready for the first picture of a
    /// zone, which would hold up the crossing. In steps, first the light and then ever further away, none of them is felt.
    /// </summary>
    /// <param name="skyFollows">It goes on with the sky that is on screen now, see <see cref="ZoneSky.Follow"/>.</param>
    internal async Task DrawAheadAsync(SubViewport view, bool skyFollows, Func<bool> stop)
    {
        if (DisplayServer.GetName() == "headless" || WorldRoot.GetNodeOrNull<WorldEnvironment>("WorldEnvironment") is not { } air) return;
        var (camera, screen) = (CameraRig.Camera, _host.GetViewport());
        var (usual, far, lit) = (air.Environment, camera.Far, Sun.Visible);
        view.Size = Vector2I.One * 64;
        view.Msaa3D = screen.Msaa3D;
        view.ScreenSpaceAA = screen.ScreenSpaceAA;
        camera.MakeCurrent();
        using var plain = new Godot.Environment();
        using var low = (Godot.Environment)usual.Duplicate();
        (air.Environment, camera.Far, Sun.Visible) = (plain, .2f, false);
        await NextFrame(_host);
        view.RenderTargetUpdateMode = SubViewport.UpdateMode.Always;
        try
        {
            if (!await Seen()) return;
            Sun.Visible = lit;
            if (!await Seen()) return;
            low.Sky = null;
            (low.BackgroundMode, low.AmbientLightSource, low.ReflectedLightSource) = (Godot.Environment.BGMode.Color, Godot.Environment.AmbientSource.Color, Godot.Environment.ReflectionSource.Disabled);
            air.Environment = low;
            if (!await Seen()) return;
            // A new sky takes long, wherever it is drawn first.
            if (!skyFollows) air.Environment = usual;
            foreach (float reach in DrawnUpTo)
            {
                camera.Far = MathF.Min(reach, far);
                if (!await Seen()) return;
            }
        }
        finally
        {
            if (GodotObject.IsInstanceValid(view)) view.RenderTargetUpdateMode = SubViewport.UpdateMode.Disabled;
            if (GodotObject.IsInstanceValid(air)) air.Environment = usual;
            if (GodotObject.IsInstanceValid(camera)) camera.Far = far;
            if (GodotObject.IsInstanceValid(Sun)) Sun.Visible = lit;
        }

        async Task<bool> Seen()
        {
            for (int i = 0; i < StepFrames; i++)
            {
                if (stop() || !GodotObject.IsInstanceValid(view)) return false;
                await NextFrame(_host);
                Pace.Mark("drawn ahead");
            }
            return !stop();
        }
    }

    /// <summary>Frees a zone that nobody entered, a little each frame, because the player goes on in another one.</summary>
    internal async Task DismantleAsync(Node holder)
    {
        StopWarming();
        // It is taken apart over many frames, and nothing in it may look for a part that is gone.
        holder.ProcessMode = Node.ProcessModeEnum.Disabled;
        DropRest();
        if (_filling is { } filling)
        {
            // Whoever loaded it has reported what went wrong.
            try { await filling; } catch (Exception) { }
        }
        var parts = Gameplay?.Unused() ?? [];
        parts.AddRange(new Node?[] { Hud, Mobs }.OfType<Node>());
        (Gameplay, Hud, Mobs) = (null, null!, null!);
        if (_models is { } models)
        {
            _models = null;
            if (_warming != null) await _warming;
            parts.AddRange(models.Release());
        }
        if (NearTemplate is { } near && GodotObject.IsInstanceValid(near.Template)) parts.Add(near.Template);
        if (!_sharedBody && _playerTemplate != NearTemplate && GodotObject.IsInstanceValid(_playerTemplate.Template) && _playerTemplate.Template.GetParent() == null) parts.Add(_playerTemplate.Template);
        parts.AddRange(WorldRoot.GetChildren());
        parts.Add(WorldRoot);
        parts.Add(holder);
        var clock = Stopwatch.StartNew();
        foreach (var part in parts)
            foreach (Node node in GodotObject.IsInstanceValid(part) ? part.GetChildren().Append(part) : [])
            {
                if (!GodotObject.IsInstanceValid(node)) continue;
                Pace.Step("free " + node.Name, node.Free);
                if (clock.Elapsed.TotalMilliseconds < DismantlingMs || !GodotObject.IsInstanceValid(_host)) continue;
                await NextFrame(_host);
                clock.Restart();
            }
    }
}
