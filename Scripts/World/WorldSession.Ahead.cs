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
