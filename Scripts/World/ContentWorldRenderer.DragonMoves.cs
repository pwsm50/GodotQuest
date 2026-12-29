using CampCheck.Game;
using CampCheck.Game.Content;
using CampCheck.Player;
using Godot;

namespace CampCheck.World;

// How the moves of the dragons in the Arena look: breath, snapping head, wings, tail and the blasts that punish a raid.
// The rules are in ArenaFight.Moves.cs. docs/reference/dragon-flight.md.
public partial class ContentWorldRenderer
{
    /// <summary>The jaws open so long after the breath's movement begins.</summary>
    private const float JawsOpen = .85f, JetSeconds = 1.1f, MostTwist = 2.4f;

    private sealed class Jet
    {
        internal Actor By = null!;
        internal CpuParticles3D Stream = null!;
        internal BoneAttachment3D Mouth = null!;
        internal float Yaw, Age;
    }

    private readonly List<Jet> _jets = [];
    private static GradientTexture2D? _puff;
    internal int MoveEffects { get; private set; }

    /// <summary>A dragon gathers for a move, or the move lands.</summary>
    internal void ShowMove(SpawnedNpc npc, DragonDeed deed)
    {
        if (!_actors.TryGetValue(npc.Id, out var actor) || !actor.Flies || actor.Rig is not { } rig) return;
        bool fire = deed.Who == 0;
        Vector3 at = new(deed.X, deed.Y, deed.Z);
        if (actor.Pose == null) rig.AddChild(actor.Pose = new DragonPose { Name = "DragonPose" });
        var pose = actor.Pose;
        MoveEffects++;
        if (!deed.Lands)
        {
            float wind = ArenaFight.WindUp(deed.Move);
            actor.Gathers = wind + (deed.Move is DragonMove.Breath or DragonMove.Snap ? JetSeconds : .5f);
            actor.PoseWay?.Kill();
            // The wings need no turns of the bones.
            if (deed.Move == DragonMove.Buffet) return;
            var way = actor.PoseWay = actor.Holder.CreateTween();
            if (deed.Move is DragonMove.Breath or DragonMove.Snap)
            {
                way.TweenInterval(MathF.Max(.01f, wind - JawsOpen));
                way.TweenCallback(Callable.From(() => { actor.Gathers = 0f; PlayOneShot(npc.Id, AvatarAnimState.Cast); actor.Gathers = JawsOpen + JetSeconds; }));
                if (deed.Move != DragonMove.Snap) return;
                float turn = Math.Clamp(Mathf.AngleDifference(npc.Yaw, deed.Yaw), -MostTwist, MostTwist);
                // The head is there at once. The breath comes after it.
                var head = actor.Holder.CreateTween();
                head.TweenMethod(Callable.From((float a) => pose.Neck = a), pose.Neck, turn, .22f).SetTrans(Tween.TransitionType.Back).SetEase(Tween.EaseType.Out);
                head.TweenInterval(wind + JetSeconds - .3f);
                head.TweenMethod(Callable.From((float a) => pose.Neck = a), turn, 0f, .6f).SetTrans(Tween.TransitionType.Sine);
            }
            else if (deed.Move == DragonMove.Rake)
            {
                way.TweenMethod(Callable.From((float a) => pose.Tail = a), pose.Tail, 1.5f, wind - .15f).SetTrans(Tween.TransitionType.Sine);
                way.TweenMethod(Callable.From((float a) => pose.Tail = a), 1.5f, -1.7f, .35f).SetTrans(Tween.TransitionType.Quad);
                way.TweenMethod(Callable.From((float a) => pose.Tail = a), -1.7f, 0f, .8f).SetTrans(Tween.TransitionType.Sine);
            }
            // Three hard beats of the wings.
            else foreach (var ap in actor.AnimPlayers) ap.Player.SpeedScale = 2.6f;
            return;
        }
        switch (deed.Move)
        {
            case DragonMove.Breath or DragonMove.Snap: Breathe(actor, rig, deed, fire); break;
            case DragonMove.Buffet:
                foreach (var ap in actor.AnimPlayers) ap.Player.SpeedScale = 1f;
                Puffs(at + Vector3.Up * .8f, 160, 1.1f, new Vector3(MathF.Sin(deed.Yaw), 0f, MathF.Cos(deed.Yaw)), ArenaFight.BuffetDegrees, 1f, 22f, 2.2f, new Color(.62f, .5f, .36f, .5f), new Color(.5f, .42f, .32f, 0f), false);
                break;
            case DragonMove.Rake:
                Puffs(at + Vector3.Up * .6f, 90, .9f, -new Vector3(MathF.Sin(deed.Yaw), 0f, MathF.Cos(deed.Yaw)), 180f - ArenaFight.RakeDegrees, 1f, 24f, 1.7f, new Color(.6f, .47f, .33f, .55f), new Color(.5f, .4f, .3f, 0f), false);
                break;
            default:
                // Everything around it burns or freezes.
                Puffs(at + Vector3.Up * (actor.HeightMeters * .5f + HoverOf(npc)), deed.Move == DragonMove.Clash ? 260 : 150, 1.3f, Vector3.Up, 180f, 0f, deed.Move == DragonMove.Clash ? 42f : 30f, 6f, Hot(fire), Cold(fire), true);
                break;
        }
    }

    private static Color Hot(bool fire) => fire ? new Color(1f, .62f, .18f, .75f) : new Color(.75f, .95f, 1f, .6f);
    private static Color Cold(bool fire) => fire ? new Color(.75f, .1f, .02f, 0f) : new Color(.15f, .4f, .95f, 0f);

    private void Breathe(Actor actor, Skeleton3D rig, DragonDeed deed, bool fire)
    {
        var mouth = new BoneAttachment3D { BoneName = rig.FindBone("ja") >= 0 ? "ja" : "he" };
        rig.AddChild(mouth);
        const float speed = 50f;
        var stream = Particles(700, ArenaFight.ConeMeters / speed * 1.15f, 4.6f, Hot(fire), Cold(fire), true);
        (stream.InitialVelocityMin, stream.InitialVelocityMax, stream.Spread) = (speed * .75f, speed, deed.Move == DragonMove.Snap ? 11f : 17f);
        stream.EmissionShape = CpuParticles3D.EmissionShapeEnum.Sphere;
        stream.EmissionSphereRadius = .5f;
        stream.TopLevel = true;
        stream.Emitting = false;
        actor.Holder.AddChild(stream);
        var jet = new Jet { By = actor, Stream = stream, Mouth = mouth, Yaw = deed.Yaw };
        _jets.Add(jet);
    }

    /// <summary>The stream follows the mouth and points at the ground far ahead.</summary>
    private void TickJets(float delta)
    {
        for (int i = _jets.Count - 1; i >= 0; i--)
        {
            var jet = _jets[i];
            jet.Age += delta;
            if (!IsInstanceValid(jet.Stream) || !IsInstanceValid(jet.Mouth)) { _jets.RemoveAt(i); continue; }
            Vector3 from = jet.Mouth.GlobalPosition, way = new(MathF.Sin(jet.Yaw), 0f, MathF.Cos(jet.Yaw));
            float down = MathF.Max(0f, from.Y - jet.By.Npc.WorldY - 1f);
            jet.Stream.GlobalTransform = new Transform3D(Basis.Identity, from);
            jet.Stream.Direction = (way * ArenaFight.ConeMeters * .6f + Vector3.Down * down).Normalized();
            // Not before the mouth's place is known.
            jet.Stream.Emitting = jet.Age is > .02f and < JetSeconds;
            if (jet.Age < JetSeconds + 1.5f) continue;
            jet.Stream.QueueFree();
            jet.Mouth.QueueFree();
            _jets.RemoveAt(i);
        }
    }

    private void Puffs(Vector3 at, int amount, float seconds, Vector3 way, float spread, float flat, float speed, float size, Color from, Color to, bool shines)
    {
        var burst = Particles(amount, seconds, size, from, to, shines);
        (burst.OneShot, burst.Explosiveness, burst.Direction, burst.Spread, burst.Flatness) = (true, .85f, way, spread, flat);
        (burst.InitialVelocityMin, burst.InitialVelocityMax, burst.DampingMin, burst.DampingMax) = (speed * .55f, speed, 6f, 12f);
        burst.EmissionShape = CpuParticles3D.EmissionShapeEnum.Sphere;
        burst.EmissionSphereRadius = 2f;
        AddChild(burst);
        burst.GlobalPosition = at;
        burst.Emitting = true;
        burst.CreateTween().TweenCallback(Callable.From(burst.QueueFree)).SetDelay(seconds * 2f + .5f);
    }

    private static CpuParticles3D Particles(int amount, float seconds, float size, Color from, Color to, bool shines)
    {
        _puff ??= new GradientTexture2D
        {
            Fill = GradientTexture2D.FillEnum.Radial, FillFrom = new(.5f, .5f), FillTo = new(.5f, 0f), Width = 64, Height = 64,
            Gradient = new Gradient { Offsets = [0f, .45f, 1f], Colors = [Colors.White, new Color(1f, 1f, 1f, .55f), new Color(1f, 1f, 1f, 0f)] },
        };
        var grows = new Curve();
        grows.AddPoint(new(0f, .22f));
        grows.AddPoint(new(1f, 1f));
        return new CpuParticles3D
        {
            Amount = amount, Lifetime = seconds, Randomness = .4f, LocalCoords = false, Gravity = Vector3.Zero, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
            ScaleAmountMin = size * .6f, ScaleAmountMax = size * 1.3f, ScaleAmountCurve = grows, AngleMin = 0f, AngleMax = 360f,
            ColorRamp = new Gradient { Offsets = [0f, .35f, 1f], Colors = [from, from.Lerp(to, .4f) with { A = from.A * .8f }, to] },
            Mesh = new QuadMesh
            {
                Size = Vector2.One,
                Material = new StandardMaterial3D
                {
                    ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded, Transparency = BaseMaterial3D.TransparencyEnum.Alpha, VertexColorUseAsAlbedo = true, AlbedoTexture = _puff,
                    BlendMode = shines ? BaseMaterial3D.BlendModeEnum.Add : BaseMaterial3D.BlendModeEnum.Mix, BillboardMode = BaseMaterial3D.BillboardModeEnum.Particles,
                    BillboardKeepScale = true, CullMode = BaseMaterial3D.CullModeEnum.Disabled, DisableReceiveShadows = true,
                },
            },
        };
    }
}
