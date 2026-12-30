using CampCheck.Shared;
using Godot;

namespace CampCheck.World;

/// <summary>
/// Thick fog in the gaps between the old zones of a joined one, where their cut-off edges would show, see <see cref="FogBank"/>.
/// It is one sheet over the screen, drawn before all that is see-through, and the water draws its own part of it.
/// </summary>
internal sealed partial class ZoneSky
{
    private const int MostBanks = 8; // Shaders/banks.gdshaderinc
    /// <summary>Farther away than this from all banks the zone's own fog hides them, and they cost nothing.</summary>
    private const float BankMeters = 1100f;
    private MeshInstance3D? _bankSheet;
    private ShaderMaterial? _bank;
    private FogBank[] _banks = [];

    /// <summary>For the checks: shows the zone without them.</summary>
    internal bool BanksForTest { set { _banksOff = !value; if (_bankSheet != null) _bankSheet.Visible = value; } }
    private bool _banksOff;

    private void Gather(ZoneRenderer? zone)
    {
        if (_bank != null || JoinedZones.Find(_zone)?.FogBanks is not { Length: > 0 } banks) return;
        const float unit = .3048f;
        _banks = banks;
        var land = new Vector4[MostBanks];
        var air = new Vector4[MostBanks];
        for (int i = 0; i < banks.Length; i++)
        {
            var (l, b) = (banks[i].Land, banks[i]);
            land[i] = new Vector4(-l.MaxY, l.MinX, -l.MinY, l.MaxX) * unit;
            air[i] = new Vector4(b.Top * unit, b.Ends * unit, b.Soft * unit, b.Density);
        }
        _bank = new ShaderMaterial { Shader = GD.Load<Shader>("res://Shaders/banks.gdshader"), RenderPriority = (int)Material.RenderPriorityMin + 1 };
        foreach (var look in zone?.Waters.Select(w => w.Look).Append(_bank) ?? [_bank])
        {
            look.SetShaderParameter("banks", banks.Length);
            look.SetShaderParameter("bank_land", land);
            look.SetShaderParameter("bank_air", air);
        }
        AddChild(_bankSheet = Everywhere(new MeshInstance3D { Name = "Banks", Mesh = new QuadMesh { Size = Vector2.One, Material = _bank } }));
        Thicken(Look);
    }

    /// <summary>They have the color of the air, so they go by the hour, the weather and the eyes.</summary>
    private void Thicken(SkyLook look)
    {
        if (_bank == null) return;
        var air = look.Fog.SrgbToLinear() * _env.FogLightEnergy;
        _bank.SetShaderParameter("bank_color", new Vector3(air.R, air.G, air.B));
        bool near = GetViewport()?.GetCamera3D() is not { } eye || !eye.IsInsideTree() || _banks.Any(b => Away([b.Land], eye.GlobalPosition.Z / .3048f, -eye.GlobalPosition.X / .3048f) * .3048f < BankMeters);
        _bankSheet!.Visible = _murk == null && near && !_banksOff;
    }
}
