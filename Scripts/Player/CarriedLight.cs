using CampCheck.Game.Items;
using CampCheck.World;
using Godot;

namespace CampCheck.Player;

/// <summary>The light around somebody who wears or carries something that shines. Like that of fires it is weak by day, and has a shadow when it is among the nearest.</summary>
internal sealed partial class CarriedLight : OmniLight3D
{
    private float _full;
    private bool _flickers;
    /// <summary>The number of the light, see <see cref="ItemLight"/>.</summary>
    internal int Kind { get; private set; }

    /// <summary>Gives a body the light it should have now, or takes it away.</summary>
    /// <param name="height">Of the body, in meters.</param>
    internal static void On(Node3D body, int kind, float height)
    {
        var now = body.GetNodeOrNull<CarriedLight>("CarriedLight");
        if (ItemLight.Of(kind).Strength == 0)
        {
            if (now == null) return;
            body.RemoveChild(now);
            now.QueueFree();
            return;
        }
        if (now == null) body.AddChild(now = new CarriedLight { Name = "CarriedLight" });
        now.Position = Vector3.Up * height * .75f;
        if (now.Kind != kind) now.Become(kind);
    }

    private void Become(int kind)
    {
        var (strength, tone) = ItemLight.Of(kind);
        Kind = kind;
        LightColor = tone switch
        {
            ItemLight.Tone.Fire => new Color(1f, .72f, .42f),
            ItemLight.Tone.Red => new Color(1f, .42f, .3f),
            ItemLight.Tone.Blue => new Color(.5f, .7f, 1f),
            _ => new Color(.95f, .96f, 1f),
        };
        _flickers = tone == ItemLight.Tone.Fire;
        OmniRange = 5f + 1.1f * strength;
        _full = .5f + .11f * strength;
        (OmniAttenuation, LightSpecular) = (.8f, .2f);
        (DistanceFadeEnabled, DistanceFadeBegin, DistanceFadeLength) = (true, 45f, 20f);
        Shine();
    }

    private void Shine() => LightEnergy = _full * FireLights.Strength * (_flickers ? FireLights.Flicker(GetInstanceId() % 97) : 1f);

    public override void _EnterTree() => LightShadows.Carry(this, GetParent<Node3D>());

    public override void _ExitTree() => LightShadows.PutAway(this);

    public override void _Process(double delta) => Shine();
}
