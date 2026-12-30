using CampCheck.Game.Content;
using Godot;

namespace CampCheck.World;

/// <summary>
/// The shell of magic over the Sleeper, in place of EverQuest's object of flat faces (SLFF200, door 46 of the tomb). It is as large as that one,
/// and what is solid stays as it was. It stands while he sleeps, grows weaker with every warder that dies, and breaks when he wakes.
/// </summary>
internal sealed partial class WardDomeNode : Node3D
{
    internal const string Model = "SLFF200", Painted = "veliumshine";
    private const float Sight = 420f, BreakSeconds = 5f;
    internal Vector3 Reach { get; private set; }
    internal float Power { get; private set; } = 1f;
    internal float Broken { get; private set; }
    internal bool Stands { get; private set; } = true;
    private float _wanted = 1f;
    private MeshInstance3D _shell = null!;
    private OmniLight3D _lamp = null!;
    private readonly List<ShaderMaterial> _looks = new();

    /// <summary>The new shell for this door, or null for every other door or when its model is not the known one.</summary>
    internal static WardDomeNode? Make(DoorDef def, DoorModel model)
    {
        if (!def.Model.Equals(Model, StringComparison.OrdinalIgnoreCase)) return null;
        var points = ShrineOrb.Corners(model.Mesh, Painted);
        if (points.Count < 12) return null;
        Vector3 low = points.Aggregate(Vector3.Inf, (a, b) => a.Min(b)), high = points.Aggregate(-Vector3.Inf, (a, b) => a.Max(b)), size = high - low;
        if (size.Y < 1f || MathF.Min(size.X, size.Z) < MathF.Max(size.X, size.Z) * .6f) return null;
        // Where it is widest. Below that it draws in again, as the painted one does.
        var axis = (low + high) * .5f;
        float Out(Vector3 p) => new Vector2((p.X - axis.X) / size.X, (p.Z - axis.Z) / size.Z).Length();
        float most = points.Max(Out), waist = points.Where(p => Out(p) > most * .97f).Average(p => p.Y);
        waist = Math.Clamp(waist, low.Y, low.Y + size.Y * .5f);
        var node = new WardDomeNode { Name = "WardDome", Position = axis with { Y = waist }, Reach = new Vector3(size.X * .51f, high.Y - waist, size.Z * .51f) };
        node.Build(waist - low.Y);
        return node;
    }

    private void Build(float below)
    {
        const int Around = 112, Up = 56;
        var look = TombMagic.Look("ward_dome", 1);
        look.SetShaderParameter("reach", Reach);
        _looks.Add(look);
        float first = -MathF.Asin(Math.Clamp(below / Reach.Y, 0f, .98f));
        var points = new Vector3[(Up + 1) * (Around + 1)];
        var normals = new Vector3[points.Length];
        var indices = new List<int>();
        for (int row = 0; row <= Up; row++)
            for (int turn = 0; turn <= Around; turn++)
            {
                float h = Mathf.Lerp(first, MathF.PI / 2, row / (float)Up), a = turn * MathF.Tau / Around;
                var on = new Vector3(MathF.Cos(a) * MathF.Cos(h), MathF.Sin(h), MathF.Sin(a) * MathF.Cos(h));
                int at = row * (Around + 1) + turn;
                (points[at], normals[at]) = (on * Reach, (on / Reach).Normalized());
                if (row < Up && turn < Around) indices.AddRange([at, at + 1, at + Around + 1, at + 1, at + Around + 2, at + Around + 1]);
            }
        AddChild(_shell = TombMagic.Part("Shell", TombMagic.Made(points, normals, null, null, [.. indices], look), Sight));
        _shell.CustomAabb = new Aabb(-Reach * 1.15f, Reach * 2.3f);

        var specks = TombMagic.Look("ward_motes", 1);
        specks.SetShaderParameter("low_wide", Reach.X * .92f);
        specks.SetShaderParameter("high_wide", Reach.X * .92f);
        specks.SetShaderParameter("round_top", 1f);
        specks.SetShaderParameter("pace", .020f);
        specks.SetShaderParameter("grain", .06f);
        _looks.Add(specks);
        var motes = TombMagic.Motes("Motes", 170, Reach.X, Reach.Y, 130f, specks);
        motes.Position = Vector3.Down * below;
        AddChild(motes);

        AddChild(_lamp = TombMagic.Lamp("Glow", new Color(.42f, .50f, 1f), MathF.Max(Reach.X, Reach.Z) * 2.4f, 200f));
        _lamp.Position = Vector3.Up * Reach.Y * .72f;
    }

    internal void Show(int warders, bool sleeps, bool atOnce)
    {
        _wanted = .45f + .55f * warders / WardCrystals.Warders.Length;
        if (sleeps && !Stands) (Broken, Power) = (0f, atOnce ? _wanted : 0f); // a new Sleeper after a repop
        Stands = sleeps;
        if (atOnce) (Power, Broken) = (_wanted, sleeps ? 0f : 1f);
        // Nobody should run into a shell that is gone.
        if (GetParent() is CollisionObject3D body && body.CollisionLayer != 0 != sleeps)
        {
            if (!sleeps) _solid = body.CollisionLayer;
            body.CollisionLayer = sleeps ? _solid : 0;
        }
    }
    private uint _solid;

    public override void _Process(double delta)
    {
        double now = TombMagic.Now(delta);
        float breath = TombMagic.Breath(now);
        Power = Mathf.MoveToward(Power, _wanted, (float)delta / 3f);
        if (!Stands) Broken = MathF.Min(1f, Broken + (float)delta / BreakSeconds);
        Visible = Broken < 1f;
        if (!Visible) return;
        foreach (var look in _looks)
        {
            look.SetShaderParameter("power", Power * (look == _looks[0] ? 1f : 1f - Broken));
            look.SetShaderParameter("breath", breath);
        }
        _looks[0].SetShaderParameter("broken", Broken);
        // A flash as it breaks.
        float flash = Broken > 0f ? 5f * MathF.Exp(-Broken * 9f) : 0f;
        _lamp.LightEnergy = (4.2f * Power * (.75f + .45f * breath) + flash * 4f) * (1f - Broken);
    }
}
