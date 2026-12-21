using CampCheck.Shared;
using Godot;

namespace CampCheck.World;

/// <summary>
/// Orbit/pan camera. Interactive mode: WASD pans, right-drag orbits, wheel zooms. Benchmark mode: a fixed,
/// deterministic 360-degree orbit around the camp focus; no input is read.
/// </summary>
public partial class CameraRig : Node3D
{
    // Kept just outside the 42 m mob field so the whole camp is in view and nearby mobs do not fill the screen.
    public const float BenchmarkDistance = 60f;
    public const float BenchmarkElevation = 0.36f;
    public const float OrbitPeriodSeconds = 32f;

    private readonly MapFileData _map;
    private readonly bool _benchmarkMode;
    private Vector3 _target;
    private float _yaw = 0.42f;
    private float _elevation = BenchmarkElevation;
    private float _distance = BenchmarkDistance;
    private double _time;
    private bool _dragging;

    public Camera3D Camera { get; }
    public bool BenchmarkMode => _benchmarkMode;
    public Vector3 Target => _target;
    public float Yaw => _yaw;

    public CameraRig(MapFileData map, Vector3 focus, bool benchmarkMode)
    {
        Name = "CameraRig";
        _map = map;
        _benchmarkMode = benchmarkMode;
        _target = focus + new Vector3(0f, 1.35f, 0f);
        Camera = new Camera3D
        {
            Name = "WorldCamera",
            Fov = 68f,
            Near = 0.1f,
            Far = 1800f,
            Current = true,
        };
        AddChild(Camera);
        UpdateCamera();
    }

    public override void _Ready()
    {
        Camera.Current = true;
    }

    public override void _Process(double delta)
    {
        float dt = (float)Math.Min(delta, 0.1);
        if (_benchmarkMode)
        {
            _time += dt;
            _yaw = 0.42f + (float)(_time * Math.Tau / OrbitPeriodSeconds);
            _elevation = BenchmarkElevation;
            _distance = BenchmarkDistance;
            UpdateCamera();
            return;
        }

        Vector3 forward = new(-MathF.Sin(_yaw), 0f, -MathF.Cos(_yaw));
        Vector3 right = new(MathF.Cos(_yaw), 0f, -MathF.Sin(_yaw));
        Vector3 move = Vector3.Zero;
        if (Input.IsPhysicalKeyPressed(Key.W)) move += forward;
        if (Input.IsPhysicalKeyPressed(Key.S)) move -= forward;
        if (Input.IsPhysicalKeyPressed(Key.D)) move += right;
        if (Input.IsPhysicalKeyPressed(Key.A)) move -= right;
        if (move.LengthSquared() > 1e-6f)
        {
            move = move.Normalized();
            bool boost = Input.IsPhysicalKeyPressed(Key.Shift);
            float speed = _distance * 0.85f * (boost ? 2.4f : 1f);
            _target += move * speed * dt;
            float span = MathF.Max(_map.MaxX - _map.MinX, _map.MaxZ - _map.MinZ) * 0.5f + 60f;
            float cx = (_map.MinX + _map.MaxX) * 0.5f;
            float cz = (_map.MinZ + _map.MaxZ) * 0.5f;
            _target.X = Math.Clamp(_target.X, cx - span, cx + span);
            _target.Z = Math.Clamp(_target.Z, cz - span, cz + span);
        }
        float ground = _map.SampleHeight(_target.X, _target.Z, _target.Y - 1.35f);
        _target.Y = Mathf.Lerp(_target.Y, ground + 1.35f, 1f - MathF.Exp(-6f * dt));
        UpdateCamera();
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (_benchmarkMode) return;
        switch (@event)
        {
            case InputEventMouseButton mb when mb.ButtonIndex == MouseButton.Right:
                _dragging = mb.Pressed;
                Input.MouseMode = _dragging ? Input.MouseModeEnum.Captured : Input.MouseModeEnum.Visible;
                break;
            case InputEventMouseButton mb when mb.Pressed && mb.ButtonIndex == MouseButton.WheelUp:
                _distance = Mathf.Clamp(_distance * 0.9f, 8f, 260f);
                UpdateCamera();
                break;
            case InputEventMouseButton mb when mb.Pressed && mb.ButtonIndex == MouseButton.WheelDown:
                _distance = Mathf.Clamp(_distance * 1.1f, 8f, 260f);
                UpdateCamera();
                break;
            case InputEventMouseMotion motion when _dragging:
                _yaw -= motion.Relative.X * 0.0035f;
                _elevation = Mathf.Clamp(_elevation + motion.Relative.Y * 0.0035f, 0.06f, 1.35f);
                UpdateCamera();
                break;
        }
    }

    private void UpdateCamera()
    {
        float ce = MathF.Cos(_elevation);
        Vector3 offset = new(MathF.Sin(_yaw) * ce, MathF.Sin(_elevation), MathF.Cos(_yaw) * ce);
        Vector3 position = _target + offset * _distance;
        float ground = _map.SampleHeight(position.X, position.Z, _target.Y - 1.35f);
        if (position.Y < ground + 1.0f) position.Y = ground + 1.0f;
        Vector3 dir = _target - position;
        if (dir.LengthSquared() < 1e-6f) dir = Vector3.Forward;
        Camera.Position = position;
        Camera.Basis = Basis.LookingAt(dir.Normalized(), Vector3.Up);
    }
}
