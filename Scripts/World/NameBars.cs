using CampCheck.UI;
using Godot;

namespace CampCheck.World;

/// <summary>
/// The thin health and mana bars below the name of a creature, without any numbers. They follow the look that the player
/// chose for all bars. Creatures without mana have only the first. docs/reference/bars.md
/// </summary>
internal sealed class NameBars
{
    private const float Unit = .005f, Wide = 160f, HealthHigh = 8f, ManaHigh = 7f, Gap = 3f;
    /// <summary>From the middle of the name to the top of the first bar.</summary>
    private const float Below = .062f;
    /// <summary>What stands below the name moves down, or the name up, by this much.</summary>
    internal const float Room = .08f;

    private static readonly Lazy<QuadMesh> Quad = new(() => new QuadMesh { Size = Vector2.One });
    // All bars of a kind share one material, and only how full they are is their own.
    private static readonly Lazy<ShaderMaterial> Red = new(() => Paint(GaugeKind.Health, HealthHigh)), Blue = new(() => Paint(GaugeKind.Mana, ManaHigh));

    private readonly MeshInstance3D _health;
    private MeshInstance3D? _mana;
    private float _trail, _wait, _drop;
    private bool _low, _fresh = true;

    internal float HealthPart { get; private set; } = -1;
    /// <summary>Below zero while there is no mana bar.</summary>
    internal float ManaPart { get; private set; } = -1;

    internal NameBars(Label3D name) => _health = Bar(name, Red.Value, Below);

    private static ShaderMaterial Paint(GaugeKind kind, float high)
    {
        var paint = new ShaderMaterial { Shader = GD.Load<Shader>("res://Shaders/name_bar.gdshader") };
        paint.SetShaderParameter("size", new Vector2(Wide, high));
        paint.SetShaderParameter("unit", Unit);
        // Blue is much darker than red.
        void Tint() => Gauge.Tint(paint, kind, Gauge.Look, kind == GaugeKind.Mana ? .4f : .1f);
        Tint();
        Gauge.LookChanged += Tint;
        return paint;
    }

    private static MeshInstance3D Bar(Label3D name, Material paint, float below)
    {
        var bar = new MeshInstance3D
        {
            Mesh = Quad.Value, MaterialOverride = paint, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
            // It turns to the camera in the shader, so its box has to hold every way it can face.
            CustomAabb = new Aabb(Vector3.One * -.5f, Vector3.One),
        };
        bar.SetInstanceShaderParameter("below", below);
        name.AddChild(bar);
        return bar;
    }

    /// <summary>The next health is another creature's, not a loss.</summary>
    internal void Forget() => _fresh = true;

    /// <param name="mana">From 0 to 1, or below zero for a creature without mana.</param>
    internal void Show(Label3D name, float health, float mana, float delta)
    {
        if (health != HealthPart)
        {
            if (_fresh || health >= _trail) _trail = health;
            else if (health < HealthPart) (_wait, _drop) = (Gauge.TrailWaits, _trail - health);
            HealthPart = health;
            _health.SetInstanceShaderParameter("part", health);
            _health.SetInstanceShaderParameter("trail", _trail);
            bool low = health is > 0 and < Gauge.LowPart;
            if (low != _low || _fresh) _health.SetInstanceShaderParameter("low", _low = low);
        }
        else if (_trail > health)
        {
            if (_wait > 0) _wait -= delta;
            else _health.SetInstanceShaderParameter("trail", _trail = Math.Max(health, _trail - _drop * delta / Gauge.TrailDrains));
        }
        _fresh = false;
        if (mana == ManaPart) return;
        ManaPart = mana;
        if (mana < 0) { if (_mana != null) _mana.Visible = false; return; }
        _mana ??= Bar(name, Blue.Value, Below + (HealthHigh + Gap) * Unit);
        _mana.Visible = true;
        _mana.SetInstanceShaderParameter("part", mana);
        _mana.SetInstanceShaderParameter("trail", mana);
    }

    internal void Remove()
    {
        _health.QueueFree();
        _mana?.QueueFree();
    }
}
