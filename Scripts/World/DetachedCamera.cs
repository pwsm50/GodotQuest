using CampCheck.UI;
using Godot;

namespace CampCheck.World;

/// <summary>
/// Debug: a second camera that flies freely, while the game goes on for the main one and draws what the main one sees. What
/// the main camera skips is hidden or red, see <see cref="CullWatch"/>. Everything that follows the camera, such as sounds,
/// fires and animations, still follows the main one, because that stays the camera of the window.
/// docs/reference/detached-camera.md.
/// </summary>
internal sealed partial class DetachedCamera : Node
{
    internal enum Show { Hidden, Red, All }

    /// <summary>Seen by this camera only.</summary>
    private const uint OwnLayer = 1u << 18;
    /// <summary>Not seen by this camera, only in the small picture of the main one.</summary>
    private const uint MainLayer = 1u << 17;
    private const float LookSeconds = .25f, AirSeconds = 2f, SlowestSpeed = 2f, FastestSpeed = 400f, Sight = 12000f;
    private static readonly Color DrawnColor = new(.35f, 1f, .5f), SkippedColor = new(1f, .25f, .2f);

    private readonly WorldSession _world;
    private readonly CullWatch _watch = new();
    private readonly StandardMaterial3D _red = Flat(new Color(1f, .08f, .05f, .55f));
    private readonly StandardMaterial3D _lines = Flat(Colors.White, colored: true);
    private SubViewport _view = null!, _small = null!;
    private Camera3D _eye = null!, _copy = null!;
    private Node3D _cone = null!;
    private MeshInstance3D _boxes = null!;
    private CanvasLayer _screen = null!, _panel = null!;
    private Label _counts = null!;
    private Button _showButton = null!, _boxButton = null!, _keysButton = null!;
    private float _yaw, _pitch, _speed = 25f, _wait, _airWait;
    private Vector3 _coneShape;
    private Vector2 _held;
    private bool _looking, _had3D;

    /// <summary>The keys and the mouse move this camera. Otherwise they move the character, and this camera stays where it is.</summary>
    internal bool Flies { get; private set; } = true;
    internal Show Skipped { get; private set; } = Show.Hidden;
    internal bool Boxes { get; private set; }
    /// <summary>Asks to be put away.</summary>
    internal event Action? Done;

    internal CullWatch Watch => _watch;
    internal Camera3D Eye => _eye;
    internal SubViewport View => _view;
    internal string Counts => _counts.Text;
    internal (Button Show, Button Boxes, Button Keys) ButtonsForTest => (_showButton, _boxButton, _keysButton);

    internal DetachedCamera(WorldSession world)
    {
        Name = "DetachedCamera";
        _world = world;
        // After everything that moves the main camera and the creatures.
        ProcessPriority = 10000;
    }

    private Camera3D Main => _world.CameraRig.Camera;

    private static StandardMaterial3D Flat(Color color, bool colored = false) => new()
    {
        ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded, AlbedoColor = color, VertexColorUseAsAlbedo = colored, DisableFog = true,
        CullMode = BaseMaterial3D.CullModeEnum.Disabled, Transparency = color.A < 1f ? BaseMaterial3D.TransparencyEnum.Alpha : BaseMaterial3D.TransparencyEnum.Disabled,
    };

    public override void _Ready()
    {
        var root = GetTree().Root;
        _view = Viewport("Detached", root);
        _view.AddChild(_eye = new Camera3D { Name = "Eye", Current = true, Fov = Main.Fov, Near = .1f, Far = Sight, CullMask = Main.CullMask & ~MainLayer | OwnLayer });
        _eye.GlobalTransform = Main.GlobalTransform;
        (_yaw, _pitch) = (Main.GlobalRotation.Y, Main.GlobalRotation.X);
        // A step back, to begin with the edge of the view in sight.
        _eye.GlobalPosition += Main.GlobalBasis.Z * 6f + Vector3.Up * 3f;
        _small = Viewport("MainView", root);
        _small.AddChild(_copy = new Camera3D { Name = "Eye", Current = true, CullMask = Main.CullMask & ~OwnLayer });

        AddChild(_cone = new Node3D { Name = "Outline", TopLevel = true });
        AddChild(_boxes = new MeshInstance3D { Name = "Boxes", TopLevel = true, MaterialOverride = _lines, Layers = OwnLayer, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off });

        // Over the 3D view and below every panel. The murk of the main camera is not in this one's eyes.
        AddChild(_screen = new CanvasLayer { Name = "Picture", Layer = -5 });
        var picture = new TextureRect { Texture = _view.GetTexture(), ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, MouseFilter = Control.MouseFilterEnum.Ignore };
        _screen.AddChild(picture);
        picture.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);

        BuildPanel();
        // The window's own picture would lie behind this one. Its camera stays the one that everything follows.
        (_had3D, root.Disable3D) = (!root.Disable3D, true);
        Look();
        Follow();
    }

    private SubViewport Viewport(string name, Window root)
    {
        var view = new SubViewport
        {
            Name = name, GuiDisableInput = true, HandleInputLocally = false, RenderTargetUpdateMode = SubViewport.UpdateMode.Always,
            ScreenSpaceAA = root.ScreenSpaceAA, Msaa3D = root.Msaa3D, PositionalShadowAtlasSize = root.PositionalShadowAtlasSize,
            PositionalShadowAtlasQuad3 = root.PositionalShadowAtlasQuad3, World3D = _world.WorldRoot.GetWorld3D(),
        };
        AddChild(view);
        return view;
    }

    private void BuildPanel()
    {
        AddChild(_panel = new CanvasLayer { Name = "Panel", Layer = 24 });
        var root = Folio.Root(_panel, "DetachedCameraRoot");
        const int wide = 1130, high = 300;
        var box = Folio.Box(root, 0, 0, wide, high, "0a0c12e8", "433a2c", 18);
        box.MouseFilter = Control.MouseFilterEnum.Stop;
        Folio.Txt(box, "MAIN CAMERA", 24, 14, 420, 40, 24, Folio.Gold, bold: true, space: 2);
        _counts = Folio.Txt(box, "", 24, 58, 560, 160, 23);
        _counts.VerticalAlignment = VerticalAlignment.Top;
        Folio.At(box, new TextureRect { Texture = _small.GetTexture(), ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered, MouseFilter = Control.MouseFilterEnum.Ignore }, 600, 14, 508, 204);
        _showButton = Folio.Btn(box, "", 24, 230, 290, 54, () => Set((Show)(((int)Skipped + 1) % 3)), size: 21);
        _boxButton = Folio.Btn(box, "", 326, 230, 200, 54, () => SetBoxes(!Boxes), size: 21);
        _keysButton = Folio.Btn(box, "", 538, 230, 330, 54, SwitchKeys, size: 21);
        Folio.Btn(box, $"Back   ({KeyBindings.Name(GameAction.DetachCamera)})", 880, 230, 228, 54, () => Done?.Invoke(), size: 21);
        void Place()
        {
            float scale = Math.Clamp(root.Size.Y / 1440f, .55f, 1.2f);
            box.Scale = Vector2.One * scale;
            box.Position = new Vector2((root.Size.X - wide * scale) / 2f, 12f);
        }
        root.Resized += Place;
        Place();
        Caption();
    }

    private void Caption()
    {
        _showButton.Text = Skipped switch { Show.Hidden => "Skipped   ·   Hidden", Show.Red => "Skipped   ·   Red", _ => "Skipped   ·   Shown" };
        _boxButton.Text = "Boxes   ·   " + (Boxes ? "On" : "Off");
        Folio.Mark(_boxButton, Boxes);
        _keysButton.Text = $"Keys   ·   {(Flies ? "Camera" : "Character")}   ({KeyBindings.Name(GameAction.DetachedKeys)})";
    }

    internal void Set(Show how)
    {
        foreach (var piece in _watch.Pieces) Restore(piece);
        Skipped = how;
        foreach (var piece in _watch.Pieces) Mark(piece);
        Caption();
    }

    internal void SetBoxes(bool on)
    {
        Boxes = _boxes.Visible = on;
        _wait = 0f;
        Caption();
    }

    internal void SwitchKeys()
    {
        Flies = !Flies;
        Release();
        Caption();
    }

    public override void _ExitTree()
    {
        Release();
        foreach (var piece in _watch.Pieces) Restore(piece);
        _watch.Clear();
        foreach (var sheet in _sheets) if (IsInstanceValid(sheet)) RenderingServer.InstanceSetLayerMask(sheet.GetInstance(), sheet.Layers);
        _sheets.Clear();
        if (_had3D) GetTree().Root.Disable3D = false;
    }

    public override void _Process(double delta)
    {
        if (!IsInstanceValid(_world.CameraRig) || GetViewport().GetCamera3D() != Main)
        {
            // Another zone, character select or a wormhole.
            Done?.Invoke();
            return;
        }
        Fly((float)delta);
        Follow();
        _watch.Judge(Main);
        foreach (var piece in _watch.Pieces) if (piece.Marked == piece.Seen) { Restore(piece); Mark(piece); }
        if ((_wait -= (float)delta) <= 0f) { _wait = LookSeconds; Look(); }
        if ((_airWait -= (float)delta) <= 0f) { _airWait = AirSeconds; Clear(); }
    }

    /// <summary>The air of the zone without its fog, or the fog would hide what this camera is for.</summary>
    private void Clear()
    {
        if (GetViewport().FindWorld3D().Environment is not { } air) return;
        var clear = (Godot.Environment)air.Duplicate();
        (clear.FogEnabled, clear.VolumetricFogEnabled) = (false, false);
        _eye.Environment = clear;
    }

    private void Follow()
    {
        var root = GetTree().Root;
        var size = root.Size;
        if (_view.Size != size) _view.Size = size;
        _view.Scaling3DScale = root.Scaling3DScale;
        var little = new Vector2I(508, Math.Max(2, Mathf.RoundToInt(508f * size.Y / Math.Max(1, size.X))));
        if (_small.Size != little) _small.Size = little;
        (_copy.GlobalTransform, _copy.Fov, _copy.Near, _copy.Far) = (Main.GlobalTransform, Main.Fov, Main.Near, Main.Far);
        var shape = new Vector3(Main.Fov, Main.Far, size.X / (float)Math.Max(1, size.Y));
        if (shape != _coneShape) Outline(_coneShape = shape);
        _cone.GlobalTransform = Main.GlobalTransform.Orthonormalized();
    }

    /// <summary>The edges and the sides of the main camera's view.</summary>
    private void Outline(Vector3 shape)
    {
        foreach (var old in _cone.GetChildren()) old.QueueFree();
        float high = Mathf.Tan(Mathf.DegToRad(shape.X) * .5f), wide = high * shape.Z, far = shape.Y;
        Vector3[] end = [new(-wide * far, high * far, -far), new(wide * far, high * far, -far), new(wide * far, -high * far, -far), new(-wide * far, -high * far, -far)];
        var (edges, sides) = (new List<Vector3>(), new List<Vector3>());
        for (int i = 0; i < 4; i++)
        {
            var next = end[(i + 1) % 4];
            edges.AddRange([Vector3.Zero, end[i], end[i], next]);
            sides.AddRange([Vector3.Zero, end[i], next]);
        }
        // A cross section every so often shows how wide the view is there.
        foreach (float at in new[] { 10f, 50f, 100f, 250f, 500f, 1000f })
            if (at < far) for (int i = 0; i < 4; i++) edges.AddRange([end[i] * (at / far), end[(i + 1) % 4] * (at / far)]);
        void Add(List<Vector3> points, Mesh.PrimitiveType type, Material look) => _cone.AddChild(new MeshInstance3D
        {
            Mesh = MeshOf(points.ToArray(), null, type), MaterialOverride = look, Layers = OwnLayer, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
        });
        Add(edges, Mesh.PrimitiveType.Lines, Flat(new Color(1f, .85f, .2f)));
        Add(sides, Mesh.PrimitiveType.Triangles, Flat(new Color(1f, .85f, .2f, .05f)));
    }

    private static ArrayMesh MeshOf(Vector3[] points, Color[]? colors, Mesh.PrimitiveType type)
    {
        using var arrays = new Godot.Collections.Array();
        arrays.Resize((int)Mesh.ArrayType.Max);
        arrays[(int)Mesh.ArrayType.Vertex] = points;
        if (colors != null) arrays[(int)Mesh.ArrayType.Color] = colors;
        var mesh = new ArrayMesh();
        mesh.AddSurfaceFromArrays(type, arrays);
        return mesh;
    }

    /// <summary>Finds what is new or gone, and does again what the game may have undone.</summary>
    private void Look()
    {
        _watch.Gather(_world.WorldRoot.GetWorld3D(), Main.CullMask & ~OwnLayer, Ours, Restore);
        _watch.Judge(Main);
        foreach (var piece in _watch.Pieces) Mark(piece);
        Count();
        if (Boxes) DrawBoxes();
    }

    /// <summary>
    /// Also leaves out the sheets that fill the window with something meant for the main camera: the outline of the target, the
    /// sun's rays, and the dark of the treetops, above which this camera likes to be.
    /// </summary>
    private bool Ours(GeometryInstance3D node)
    {
        if ((node.Layers & OwnLayer) != 0) return true;
        if (node is not MeshInstance3D { Mesh: QuadMesh } || node.ExtraCullMargin < 10000f && !ZoneSky.IsSheet(node)) return false;
        RenderingServer.InstanceSetLayerMask(node.GetInstance(), MainLayer);
        _sheets.Add(node);
        return true;
    }
    private readonly HashSet<GeometryInstance3D> _sheets = new();

    // All of this tells only the renderer. The nodes keep what the game gave them, and Restore says that again.
    private void Mark(CullWatch.Piece piece)
    {
        if (!IsInstanceValid(piece.Node)) return;
        var node = piece.Node;
        // From here the distance to this camera would count instead of that to the main one.
        if (node.VisibilityRangeEnd > 0f || node.VisibilityRangeBegin > 0f)
            RenderingServer.InstanceGeometrySetVisibilityRange(piece.Rid, 0f, 0f, 0f, 0f, RenderingServer.VisibilityRangeFadeMode.Disabled);
        piece.Marked = !piece.Seen;
        if (piece.Seen) return;
        // What walls hide is on a layer that no camera sees.
        if (piece.Walled && Skipped != Show.Hidden) RenderingServer.InstanceSetLayerMask(piece.Rid, OwnLayer);
        if (Skipped == Show.All) return;
        if (Skipped == Show.Red) RenderingServer.InstanceGeometrySetMaterialOverlay(piece.Rid, _red.GetRid());
        // Its shadow can still fall into the view, so that stays.
        else if (node.CastShadow == GeometryInstance3D.ShadowCastingSetting.Off) RenderingServer.InstanceSetLayerMask(piece.Rid, 0);
        else RenderingServer.InstanceGeometrySetCastShadowsSetting(piece.Rid, RenderingServer.ShadowCastingSetting.ShadowsOnly);
    }

    private static void Restore(CullWatch.Piece piece)
    {
        if (!IsInstanceValid(piece.Node)) return;
        var node = piece.Node;
        RenderingServer.InstanceGeometrySetVisibilityRange(piece.Rid, node.VisibilityRangeBegin, node.VisibilityRangeEnd, node.VisibilityRangeBeginMargin, node.VisibilityRangeEndMargin, (RenderingServer.VisibilityRangeFadeMode)(long)node.VisibilityRangeFadeMode);
        if (!piece.Marked) return;
        RenderingServer.InstanceGeometrySetMaterialOverlay(piece.Rid, node.MaterialOverlay?.GetRid() ?? default);
        RenderingServer.InstanceSetLayerMask(piece.Rid, node.Layers);
        RenderingServer.InstanceGeometrySetCastShadowsSetting(piece.Rid, (RenderingServer.ShadowCastingSetting)(long)node.CastShadow);
        piece.Marked = false;
    }

    private void Count()
    {
        string Line(string name, CullWatch.Kind? kind)
        {
            var some = _watch.Pieces.Where(p => kind == null || p.Kind == kind).ToList();
            int seen = some.Count(p => p.Seen);
            int walled = some.Count(p => p.Walled);
            return $"{name}:  {seen:N0} drawn,  {some.Count - seen:N0} skipped" + (kind == null && walled > 0 ? $"  ({walled:N0} by walls)" : "");
        }
        long all = _watch.Pieces.Sum(p => (long)p.Triangles), drawn = _watch.Pieces.Where(p => p.Seen).Sum(p => (long)p.Triangles);
        _counts.Text = string.Join("\n", Line("Pieces", null), Line("Zone", CullWatch.Kind.Zone), $"Zone triangles:  {(all == 0 ? 0 : 100 * drawn / all)}% drawn",
            Line("Creatures and players", CullWatch.Kind.Bodies), Line("Other", CullWatch.Kind.Other));
    }

    private void DrawBoxes()
    {
        var (points, colors) = (new List<Vector3>(), new List<Color>());
        foreach (var piece in _watch.Pieces)
        {
            // The sky, the mist and the like are around every camera.
            if (piece.Box.GetLongestAxisSize() > 20000f) continue;
            var color = piece.Seen ? DrawnColor : SkippedColor;
            for (int i = 0; i < 8; i++)
                foreach (int side in new[] { 1, 2, 4 })
                {
                    if ((i & side) != 0) continue;
                    points.Add(Corner(piece.Box, i));
                    points.Add(Corner(piece.Box, i | side));
                    colors.Add(color);
                    colors.Add(color);
                }
        }
        _boxes.Mesh = points.Count == 0 ? null : MeshOf(points.ToArray(), colors.ToArray(), Mesh.PrimitiveType.Lines);
        static Vector3 Corner(Aabb box, int i) => box.Position + box.Size * new Vector3(i & 1, i >> 1 & 1, i >> 2 & 1);
    }

    private void Fly(float dt)
    {
        if (!Flies || GetViewport().GuiGetFocusOwner() is LineEdit or TextEdit) return;
        static float Pull(params GameAction[] actions) => actions.Any(KeyBindings.Held) ? 1f : 0f;
        var way = -_eye.GlobalBasis.Z * (Pull(GameAction.MoveForward) - Pull(GameAction.MoveBack))
            + _eye.GlobalBasis.X * (Pull(GameAction.TurnRight, GameAction.StrafeRight) - Pull(GameAction.TurnLeft, GameAction.StrafeLeft))
            + Vector3.Up * (Pull(GameAction.Jump) - Pull(GameAction.Walk));
        if (way != Vector3.Zero) Move(way.LimitLength() * _speed * dt);
    }

    internal void Move(Vector3 step) => _eye.GlobalPosition += step;

    internal void LookAlong(float yaw, float pitch)
    {
        (_yaw, _pitch) = (yaw, Mathf.Clamp(pitch, -1.55f, 1.55f));
        _eye.GlobalBasis = new Basis(Vector3.Up, _yaw) * new Basis(Vector3.Right, _pitch);
    }

    private void Release()
    {
        if (!_looking) return;
        _looking = false;
        Input.MouseMode = Input.MouseModeEnum.Visible;
        Input.WarpMouse(_held);
    }

    public override void _Notification(int what)
    {
        if (what == NotificationApplicationFocusOut) Release();
    }

    // While the mouse is held it stands in the middle of the window, where a panel may be.
    public override void _Input(InputEvent input)
    {
        if (!_looking || input is not (InputEventMouseMotion or InputEventMouseButton)) return;
        Mouse(input);
        GetViewport().SetInputAsHandled();
    }

    public override void _UnhandledInput(InputEvent input)
    {
        if (Flies && input is InputEventMouse && Mouse(input)) GetViewport().SetInputAsHandled();
    }

    private bool Mouse(InputEvent input)
    {
        switch (input)
        {
            case InputEventMouseButton { ButtonIndex: MouseButton.Right or MouseButton.Left } button:
                if (button.Pressed && !_looking)
                {
                    (_looking, _held) = (true, GetViewport().GetMousePosition());
                    Input.MouseMode = Input.MouseModeEnum.Captured;
                }
                else if (!button.Pressed) Release();
                return true;
            case InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.WheelUp }: _speed = MathF.Min(FastestSpeed, _speed * 1.25f); return true;
            case InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.WheelDown }: _speed = MathF.Max(SlowestSpeed, _speed / 1.25f); return true;
            case InputEventMouseMotion motion when _looking: LookAlong(_yaw - motion.Relative.X * CameraRig.MouseSensitivity, _pitch - motion.Relative.Y * CameraRig.MouseSensitivity); return true;
        }
        return false;
    }
}
