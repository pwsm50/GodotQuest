using CampCheck.Shared;
using Godot;

namespace CampCheck.UI;

/// <summary>
/// Draws the baked shaded zone map, live mob dots and a camera arrow. Used both as the HUD minimap and
/// as the large M-key world map canvas.
/// </summary>
public partial class MinimapCanvas : Control
{
    private Texture2D? _texture;
    private MapFileData? _map;
    private MobSimulation? _simulation;
    private Func<int, bool>? _isNear;
    private readonly bool _expanded;
    private Vector3 _cameraPosition;
    private Vector3 _cameraTarget;
    private float _cameraYaw;
    private bool _hasPlayer;
    private Vector3 _playerPosition;
    private float _playerYaw;

    public bool HasPlayerMarker => _hasPlayer;

    private static readonly Color FarMobColor = new(1.0f, 0.56f, 0.18f, 0.62f);
    private static readonly Color NearMobColor = new(1.0f, 0.86f, 0.36f, 1.0f);
    private static readonly Color BackdropColor = new(0.015f, 0.022f, 0.032f, 0.95f);
    private static readonly Color CameraLineColor = new(0.62f, 0.84f, 1.0f, 0.95f);

    public MinimapCanvas(bool expanded = false)
    {
        _expanded = expanded;
        MouseFilter = MouseFilterEnum.Ignore;
        ClipContents = true;
    }

    public void Configure(Texture2D texture, MapFileData map, MobSimulation simulation)
    {
        _texture = texture;
        _map = map;
        _simulation = simulation;
        QueueRedraw();
    }

    public void SetNearCheck(Func<int, bool>? isNear)
    {
        _isNear = isNear;
    }

    public void SetCamera(Vector3 position, float yaw, Vector3 target)
    {
        _cameraPosition = position;
        _cameraYaw = yaw;
        _cameraTarget = target;
    }

    /// <summary>Switches the map arrow from the benchmark camera to the player's position and facing.</summary>
    public void SetPlayer(Vector3 position, float yaw)
    {
        _hasPlayer = true;
        _playerPosition = position;
        _playerYaw = yaw;
    }

    public override void _Draw()
    {
        var whole = new Rect2(Vector2.Zero, Size);
        DrawRect(whole, BackdropColor);
        if (_texture == null || _map == null) return;

        Rect2 area = FitArea(_map);
        DrawTextureRect(_texture, area, false, Colors.White);
        DrawRect(area, new Color(0.91f, 0.78f, 0.47f, 0.75f), false, 2f);

        if (_simulation != null && _map.Width > 0 && _map.Height > 0)
        {
            float baseSize = _expanded ? 5.0f : 2.4f;
            foreach (SimulationMob mob in _simulation.Mobs)
            {
                if (!_map.TryMapToUnit(mob.Position.X, mob.Position.Z, out float u, out float v)) continue;
                if (u < 0f || u > 1f || v < 0f || v > 1f) continue;
                Vector2 p = new(area.Position.X + u * area.Size.X, area.Position.Y + v * area.Size.Y);
                bool near = _isNear != null && _isNear(mob.Id);
                float half = near ? baseSize * 0.62f : baseSize * 0.42f;
                // Dark backing keeps dots readable over bright grass.
                DrawRect(new Rect2(p.X - half - 1f, p.Y - half - 1f, half * 2f + 2f, half * 2f + 2f), new Color(0f, 0f, 0f, near ? 0.75f : 0.35f));
                DrawRect(new Rect2(p.X - half, p.Y - half, half * 2f, half * 2f), near ? NearMobColor : FarMobColor);
            }
        }

        if (_hasPlayer) DrawPlayerMarker(area);
        else DrawCameraMarker(area);
    }

    private void DrawPlayerMarker(Rect2 area)
    {
        Vector2 p = WorldToMap(_playerPosition, area, clamp: true);
        Vector2 dir = new(MathF.Sin(_playerYaw), MathF.Cos(_playerYaw));
        if (dir.LengthSquared() < 0.001f) dir = Vector2.Down;
        dir = dir.Normalized();
        float length = _expanded ? 38f : 20f;
        DrawLine(p, p + dir * length, new Color(0f, 0f, 0f, 0.7f), _expanded ? 8f : 6f, true);
        DrawLine(p, p + dir * length, CameraLineColor, _expanded ? 4.5f : 3.5f, true);
        DrawCircle(p, _expanded ? 10f : 7f, new Color(0.04f, 0.13f, 0.28f, 0.95f));
        DrawCircle(p, _expanded ? 5.5f : 3.8f, new Color(0.76f, 0.91f, 1.0f, 1f));
    }

    private void DrawCameraMarker(Rect2 area)
    {
        if (_map == null) return;
        Vector2 cam = WorldToMap(_cameraPosition, area, clamp: true);
        Vector2 target = WorldToMap(_cameraTarget, area, clamp: true);
        Vector2 dir = target - cam;
        if (dir.LengthSquared() < 0.01f)
            dir = new Vector2(-MathF.Sin(_cameraYaw), -MathF.Cos(_cameraYaw));
        dir = dir.Normalized();
        float length = _expanded ? 34f : 18f;
        DrawLine(cam, cam + dir * length, new Color(0f, 0f, 0f, 0.65f), _expanded ? 7f : 5f, true);
        DrawLine(cam, cam + dir * length, CameraLineColor, _expanded ? 4f : 3f, true);
        DrawCircle(cam, _expanded ? 9f : 6f, new Color(0.05f, 0.17f, 0.35f, 0.95f));
        DrawCircle(cam, _expanded ? 5f : 3.5f, new Color(0.72f, 0.88f, 1.0f, 1f));
    }

    private Vector2 WorldToMap(Vector3 world, Rect2 area, bool clamp)
    {
        if (_map == null) return area.Position;
        float spanX = MathF.Max(_map.MaxX - _map.MinX, 1e-4f);
        float spanZ = MathF.Max(_map.MaxZ - _map.MinZ, 1e-4f);
        float u = (world.X - _map.MinX) / spanX;
        float v = (world.Z - _map.MinZ) / spanZ;
        if (clamp) { u = Math.Clamp(u, 0f, 1f); v = Math.Clamp(v, 0f, 1f); }
        return new Vector2(area.Position.X + u * area.Size.X, area.Position.Y + v * area.Size.Y);
    }

    private Rect2 FitArea(MapFileData map)
    {
        const float pad = 4f;
        float innerW = MathF.Max(1f, Size.X - pad * 2f);
        float innerH = MathF.Max(1f, Size.Y - pad * 2f);
        float mapAspect = map.Width / (float)Math.Max(1, map.Height);
        float areaAspect = innerW / innerH;
        float w, h;
        if (mapAspect > areaAspect)
        {
            w = innerW;
            h = innerW / mapAspect;
        }
        else
        {
            h = innerH;
            w = innerH * mapAspect;
        }
        return new Rect2(pad + (innerW - w) * 0.5f, pad + (innerH - h) * 0.5f, w, h);
    }
}
