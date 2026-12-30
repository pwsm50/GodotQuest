using Godot;

namespace CampCheck.UI;

/// <summary>
/// Editable HUD mode (K key). Registered controls can be dragged and resized on a 5-unit grid,
/// locked, hidden, and persisted to user://ui_layout.cfg. All edits use viewport (canvas) coordinates.
/// Lead registers HUD panels with Register(id, displayName, control) and freezes gameplay input while IsEditing.
/// </summary>
public partial class UiEditController : CanvasLayer
{
    public const float GridStep = 5f;
    public const float MinPanelWidth = 40f;
    public const float MinPanelHeight = 30f;
    public const float GripHitSize = 24f;
    public static string LayoutStoragePath => UiLooks.EditorFile;
    /// <summary>The player wants to pick the interface of another character.</summary>
    internal event Action? LooksWanted;

    private sealed class Entry
    {
        public string Id = "";
        public string DisplayName = "";
        public Control Target = null!;

        // Snapshot captured at registration so Reset Layout can restore the code-defined placement.
        public float AnchorLeft;
        public float AnchorTop;
        public float AnchorRight;
        public float AnchorBottom;
        public float OffsetLeft;
        public float OffsetTop;
        public float OffsetRight;
        public float OffsetBottom;
        public bool OriginalVisible = true;

        public bool DefaultLocked;
        public bool DefaultHidden;

        public bool Locked;
        public bool Hidden;
        public bool Customized;
        public Rect2 StoredRect;

        /// <summary>A layer over the whole screen, whose windows move by themselves. It can only be hidden.</summary>
        public bool IsLayer => AnchorLeft == 0f && AnchorTop == 0f && AnchorRight == 1f && AnchorBottom == 1f;

        // Tracks whether the editor itself hid a previously visible control, so unhiding restores it
        // without forcing game-driven overlays (world map, menus) to stay visible.
        public bool HiddenByEditor;
        public bool VisibleBeforeEditorHide;

        public Button? RowSelectButton;
        public Button? RowLockButton;
        public Button? RowHideButton;
    }

    private readonly List<Entry> _entries = new();
    private readonly Dictionary<string, Entry> _byId = new(StringComparer.Ordinal);
    private bool _layoutLoaded;
    private ConfigFile _savedConfig = new();

    private Control _uiRoot = null!;
    private UiEditGridOverlay _grid = null!;
    private UiEditSelectionOverlay _selection = null!;
    private PanelContainer _topBar = null!;
    private PanelContainer _sidePanel = null!;
    private VBoxContainer _listBox = null!;
    private Label _statusLabel = null!;
    private Button _resetButton = null!;
    private Button _doneButton = null!;

    private Entry? _selected;
    private Entry? _dragEntry;
    private Vector2 _resizeDirection;
    private Vector2 _dragStartMouse;
    private Vector2 _dragMouse;
    private Rect2 _dragStartRect;

    public bool IsEditing { get; private set; }
    public int RegisteredCount => _entries.Count;
    public IReadOnlyList<string> RegisteredIds => _entries.Select(e => e.Id).ToList();
    public string SelectedId => _selected?.Id ?? "";

    public UiEditController()
    {
        Name = "UiEditController";
        Layer = 40;
        ProcessMode = ProcessModeEnum.Always;
        BuildUi();
        SetProcess(true);
        SetProcessInput(true);
        SetProcessUnhandledInput(true);
    }

    // ---------------------------------------------------------------------------------------------
    // Public registration and layout API
    // ---------------------------------------------------------------------------------------------

    /// <summary>Registers a HUD control for editing. Idempotent for an existing id. Saved layout is applied.</summary>
    public void Register(string id, string displayName, Control target, bool defaultLocked = false, bool defaultHidden = false)
    {
        if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("UI element id must not be empty.", nameof(id));
        if (target == null) throw new ArgumentNullException(nameof(target));
        if (_byId.ContainsKey(id)) return;

        EnsureLayoutLoaded();

        var entry = new Entry
        {
            Id = id,
            DisplayName = string.IsNullOrWhiteSpace(displayName) ? id : displayName,
            Target = target,
            AnchorLeft = target.AnchorLeft,
            AnchorTop = target.AnchorTop,
            AnchorRight = target.AnchorRight,
            AnchorBottom = target.AnchorBottom,
            OffsetLeft = target.OffsetLeft,
            OffsetTop = target.OffsetTop,
            OffsetRight = target.OffsetRight,
            OffsetBottom = target.OffsetBottom,
            OriginalVisible = target.Visible,
            DefaultLocked = defaultLocked,
            DefaultHidden = defaultHidden,
            Locked = defaultLocked,
            Hidden = defaultHidden,
        };

        _entries.Add(entry);
        _byId[id] = entry;
        ApplyConfig(entry, _savedConfig);

        if (IsEditing) RefreshChromeList();
        UpdateSelectionOverlay();
    }

    /// <summary>Removes a control from editing without changing its current placement.</summary>
    public bool Unregister(string id)
    {
        if (!_byId.TryGetValue(id, out Entry? entry)) return false;
        if (_selected == entry) _selected = null;
        if (_dragEntry == entry) EndDrag(save: false);
        _entries.Remove(entry);
        _byId.Remove(id);
        if (IsEditing) RefreshChromeList();
        UpdateSelectionOverlay();
        return true;
    }

    public void Toggle()
    {
        if (IsEditing) ExitEditMode();
        else EnterEditMode();
    }

    public void EnterEditMode()
    {
        if (IsEditing) return;
        IsEditing = true;
        _uiRoot.Visible = true;
        _grid.Visible = true;
        _selection.Visible = true;
        foreach (Entry entry in _entries)
        {
            if (!IsInstanceValid(entry.Target)) continue;
            ConvertToFreeRect(entry);
        }
        RefreshChromeList();
        SetStatus("");
        UpdateSelectionOverlay();
    }

    public void ExitEditMode()
    {
        if (!IsEditing) return;
        EndDrag(save: true);
        IsEditing = false;
        _uiRoot.Visible = false;
        _grid.Visible = false;
        _selection.ShowSelection = false;
        _selection.QueueRedraw();
        SaveLayout();
    }

    public static float SnapValue(float value)
    {
        if (!float.IsFinite(value) || value == 0f) return 0f;
        return MathF.Round(value / GridStep, MidpointRounding.AwayFromZero) * GridStep;
    }

    /// <summary>Alias used by callers/tests.</summary>
    public static float Snap(float value) => SnapValue(value);

    public static Rect2 SnapRect(Rect2 rect)
    {
        float x = SnapValue(rect.Position.X);
        float y = SnapValue(rect.Position.Y);
        float w = MathF.Max(MinPanelWidth, SnapValue(rect.Size.X));
        float h = MathF.Max(MinPanelHeight, SnapValue(rect.Size.Y));
        return new Rect2(x, y, w, h);
    }

    public void Select(string id)
    {
        if (string.IsNullOrEmpty(id) || !_byId.TryGetValue(id, out Entry? entry))
        {
            _selected = null;
            UpdateRowSelection();
            UpdateSelectionOverlay();
            return;
        }
        _selected = entry;
        UpdateRowSelection();
        UpdateSelectionOverlay();
    }

    /// <summary>Sets a registered control's viewport rect (snapped to the 5 grid) unless locked.</summary>
    public bool SetSelectedRect(string id, float x, float y, float w, float h)
    {
        if (!_byId.TryGetValue(id, out Entry? entry)) return false;
        if (entry.Locked || entry.IsLayer) return false;

        Rect2 snapped = SnapRect(new Rect2(x, y, w, h));
        entry.Customized = true;
        entry.StoredRect = snapped;
        if (!IsInstanceValid(entry.Target)) return false;
        SetTargetGlobalRect(entry, snapped);
        FloatingPanel.Of(entry.Target)?.Save();
        WindowSnap.Changed(entry.Target);
        _selected = entry;
        UpdateRowSelection();
        UpdateSelectionOverlay();
        SaveLayout();
        return true;
    }

    public Rect2 GetRect(string id)
    {
        if (!_byId.TryGetValue(id, out Entry? entry)) return new Rect2();
        if (!IsInstanceValid(entry.Target)) return entry.StoredRect;
        return entry.Target.GetGlobalRect();
    }

    public bool MoveSelectedBy(float dx, float dy)
    {
        if (_selected == null || _selected.Locked || !IsInstanceValid(_selected.Target)) return false;
        Rect2 current = SnapRect(_selected.Target.GetGlobalRect());
        return SetSelectedRect(_selected.Id, current.Position.X + dx, current.Position.Y + dy, current.Size.X, current.Size.Y);
    }

    public bool ResizeSelectedBy(float dw, float dh)
    {
        if (_selected == null || _selected.Locked || !IsInstanceValid(_selected.Target)) return false;
        Rect2 current = SnapRect(_selected.Target.GetGlobalRect());
        return SetSelectedRect(_selected.Id, current.Position.X, current.Position.Y, current.Size.X + dw, current.Size.Y + dh);
    }

    public bool SetLocked(string id, bool locked)
    {
        if (!_byId.TryGetValue(id, out Entry? entry)) return false;
        entry.Locked = locked;
        if (locked && _dragEntry == entry) EndDrag(save: true);
        ApplyLockVisual(entry);
        UpdateRowState(entry);
        UpdateSelectionOverlay();
        SetStatus(locked ? $"Locked '{entry.DisplayName}'." : $"Unlocked '{entry.DisplayName}'.");
        SaveLayout();
        return true;
    }

    public bool IsLocked(string id) => _byId.TryGetValue(id, out Entry? entry) && entry.Locked;

    public bool IsHidden(string id) => _byId.TryGetValue(id, out Entry? entry) && entry.Hidden;

    /// <summary>Returns the control's actual visibility state (editor-hidden or game-hidden).</summary>
    public bool IsHiddenInTree(string id)
    {
        if (!_byId.TryGetValue(id, out Entry? entry)) return true;
        if (entry.Hidden) return true;
        return !IsInstanceValid(entry.Target) || !entry.Target.Visible;
    }

    public bool SetHidden(string id, bool hidden)
    {
        if (!_byId.TryGetValue(id, out Entry? entry)) return false;
        if (entry.Hidden == hidden) return true;
        entry.Hidden = hidden;
        ApplyHiddenState(entry);
        ApplyLockVisual(entry);
        UpdateRowState(entry);
        UpdateSelectionOverlay();
        SetStatus(hidden ? $"Hidden '{entry.DisplayName}'. Use the list to show it again." : $"Shown '{entry.DisplayName}'.");
        SaveLayout();
        return true;
    }

    public void SaveLayout()
    {
        _layoutLoaded = true;
        var cfg = new ConfigFile();
        foreach (Entry entry in _entries)
        {
            if (!IsInstanceValid(entry.Target)) continue;
            Rect2 rect = entry.IsLayer ? entry.StoredRect : entry.Target.GetGlobalRect();
            // The window's own scale comes on top of this size.
            if (FloatingPanel.Of(entry.Target) != null) rect.Size = entry.Target.Size;
            cfg.SetValue(entry.Id, "x", rect.Position.X);
            cfg.SetValue(entry.Id, "y", rect.Position.Y);
            cfg.SetValue(entry.Id, "w", rect.Size.X);
            cfg.SetValue(entry.Id, "h", rect.Size.Y);
            cfg.SetValue(entry.Id, "customized", entry.Customized);
            cfg.SetValue(entry.Id, "locked", entry.Locked);
            cfg.SetValue(entry.Id, "hidden", entry.Hidden);
        }
        cfg.KeepUnknown(LayoutStoragePath, (window, _) => _entries.Exists(e => e.Id == window));
        Error err = cfg.SaveSafely(LayoutStoragePath);
        if (err != Error.Ok)
            GD.PushWarning($"EverQuest UI edit: could not save {LayoutStoragePath} ({err}).");
        _savedConfig = cfg;
    }

    public void LoadLayout()
    {
        var cfg = new ConfigFile();
        Error err = cfg.Load(LayoutStoragePath);
        if (err != Error.Ok) cfg = new ConfigFile();
        _savedConfig = cfg;
        _layoutLoaded = true;

        foreach (Entry entry in _entries)
        {
            ApplyConfig(entry, cfg);
            ApplyLockVisual(entry);
        }
        if (IsEditing) RefreshChromeList();
        UpdateSelectionOverlay();
    }

    /// <summary>Another character's interface: what is hidden or locked. Windows with a handle read their own places.</summary>
    internal void Reread()
    {
        var cfg = new ConfigFile();
        if (cfg.Load(LayoutStoragePath) != Error.Ok) cfg = new ConfigFile();
        _savedConfig = cfg;
        _layoutLoaded = true;
        foreach (Entry entry in _entries)
        {
            if (!IsInstanceValid(entry.Target)) continue;
            entry.Locked = cfg.GetValue(entry.Id, "locked", entry.DefaultLocked).AsBool();
            entry.Hidden = cfg.GetValue(entry.Id, "hidden", entry.DefaultHidden).AsBool();
            entry.Customized = cfg.GetValue(entry.Id, "customized", false).AsBool();
            ApplyHiddenState(entry);
            UpdateRowState(entry);
        }
        UpdateSelectionOverlay();
    }

    public void ResetLayout()
    {
        _savedConfig = new ConfigFile();
        _layoutLoaded = true;
        EndDrag(save: false);
        foreach (Entry entry in _entries)
        {
            if (!IsInstanceValid(entry.Target)) continue;
            entry.Locked = entry.DefaultLocked;
            entry.Hidden = entry.DefaultHidden;
            entry.Customized = false;
            entry.StoredRect = new Rect2();
            RestoreOriginalPlacement(entry);
            entry.HiddenByEditor = false;
            entry.VisibleBeforeEditorHide = false;
            if (entry.Hidden) ApplyHiddenState(entry);
            ApplyLockVisual(entry);
            if (FloatingPanel.Of(entry.Target) is { } window) window.Reset();
            else if (IsEditing) ConvertToFreeRect(entry);
        }
        if (IsEditing) RefreshChromeList();
        UpdateSelectionOverlay();
        SetStatus("Layout reset to the defaults.");
        SaveLayout();
    }

    // ---------------------------------------------------------------------------------------------
    // Input handling
    // ---------------------------------------------------------------------------------------------

    public override void _Input(InputEvent @event)
    {
        if (!IsEditing) return;

        // Ctrl counts at once, also while the mouse stands still.
        if (@event is InputEventKey { Keycode: Key.Ctrl, Echo: false } ctrl && _dragEntry != null && _resizeDirection == Vector2.Zero && _dragMouse != _dragStartMouse)
            Drag(_dragEntry, _dragMouse, ctrl.Pressed);

        if (@event is InputEventMouseButton button)
        {
            Vector2 pos = button.Position;

            if (_dragEntry != null)
            {
                if (button.ButtonIndex == MouseButton.Left && !button.Pressed)
                {
                    if (!button.CtrlPressed) WindowSnap.Loose();
                    EndDrag(save: true);
                }
                GetViewport().SetInputAsHandled();
                return;
            }

            if (IsOverChrome(pos)) return; // let editor buttons and scroll list receive the event

            if (button.ButtonIndex == MouseButton.Left && button.Pressed)
            {
                Entry? hit = HitTest(pos);
                if (hit == null)
                {
                    Select("");
                }
                else
                {
                    Select(hit.Id);
                    if (!hit.Locked && IsInstanceValid(hit.Target))
                    {
                        Rect2 rect = hit.Target.GetGlobalRect();
                        var offset = pos - rect.GetCenter();
                        var edge = rect.Size / 2 - offset.Abs();
                        _dragEntry = hit;
                        _resizeDirection = edge.X <= GripHitSize && edge.Y <= GripHitSize ? offset.Sign() : Vector2.Zero;
                        _dragStartMouse = _dragMouse = pos;
                        _dragStartRect = rect;
                        SetStatus(_resizeDirection != Vector2.Zero
                            ? $"Resizing '{hit.DisplayName}' (5 unit grid)..."
                            : $"Moving '{hit.DisplayName}' (5 unit grid)...");
                    }
                    else if (hit.Locked)
                    {
                        SetStatus($"'{hit.DisplayName}' is locked. Unlock it in the list to edit.");
                    }
                }
                GetViewport().SetInputAsHandled();
                return;
            }

            // Right/middle clicks and wheel over the canvas are consumed so the game camera/HUD do not react.
            GetViewport().SetInputAsHandled();
            return;
        }

        if (@event is InputEventMouseMotion motion)
        {
            if (_dragEntry != null)
            {
                Drag(_dragEntry, _dragMouse = motion.Position, motion.CtrlPressed);
                GetViewport().SetInputAsHandled();
                return;
            }
            if (IsOverChrome(motion.Position)) return;
            // Swallow hover motion on the canvas while editing so the game camera does not orbit.
            GetViewport().SetInputAsHandled();
        }
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (IsTextInputFocused()) return;
        bool isEscape = @event is InputEventKey { Pressed: true, Echo: false } key && (key.Keycode == Key.Escape || key.PhysicalKeycode == Key.Escape);
        if (KeyBindings.Pressed(@event) == GameAction.EditInterface)
        {
            Toggle();
            GetViewport().SetInputAsHandled();
        }
        else if (isEscape && IsEditing)
        {
            ExitEditMode();
            GetViewport().SetInputAsHandled();
        }
    }

    public override void _Process(double delta)
    {
        // Keep user-hidden elements hidden even if game code calls Show() on them.
        foreach (Entry entry in _entries)
        {
            if (!entry.Hidden || !IsInstanceValid(entry.Target)) continue;
            if (entry.Target.Visible)
            {
                entry.VisibleBeforeEditorHide = true;
                entry.HiddenByEditor = true;
                entry.Target.Visible = false;
            }
        }

        if (IsEditing) UpdateSelectionOverlay();
    }

    // ---------------------------------------------------------------------------------------------
    // Internals
    // ---------------------------------------------------------------------------------------------

    private void BuildUi()
    {
        _uiRoot = new Control
        {
            Name = "UiEditRoot",
            Visible = false,
            MouseFilter = Control.MouseFilterEnum.Ignore,
        };
        AddChild(_uiRoot);
        _uiRoot.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);

        _grid = new UiEditGridOverlay();
        _uiRoot.AddChild(_grid);
        _grid.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);

        _selection = new UiEditSelectionOverlay();
        _uiRoot.AddChild(_selection);
        _selection.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);

        // Top bar.
        var topRow = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        topRow.AddThemeConstantOverride("separation", 14);
        var title = UiKit.Label("UI EDIT MODE", 22, UiKit.Gold);
        title.VerticalAlignment = VerticalAlignment.Center;
        topRow.AddChild(title);
        _statusLabel = UiKit.Label("", 18, UiKit.Text);
        _statusLabel.VerticalAlignment = VerticalAlignment.Center;
        _statusLabel.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        _statusLabel.ClipText = true;
        topRow.AddChild(_statusLabel);
        var looks = MakeButton("Character UI", 18);
        looks.Pressed += () => LooksWanted?.Invoke();
        topRow.AddChild(looks);
        _resetButton = MakeButton("Reset Layout", 18);
        _resetButton.Pressed += ResetLayout;
        topRow.AddChild(_resetButton);
        _doneButton = MakeButton("Done", 18);
        _doneButton.Pressed += ExitEditMode;
        topRow.AddChild(_doneButton);

        _topBar = new PanelContainer
        {
            Name = "UiEditTopBar",
            MouseFilter = Control.MouseFilterEnum.Stop,
            CustomMinimumSize = new Vector2(0, 52),
        };
        _topBar.AddThemeStyleboxOverride("panel", UiKit.PanelStyle(UiKit.PanelSolid, UiKit.Gold, 10, 2, 10));
        _topBar.AddChild(topRow);
        _uiRoot.AddChild(_topBar);
        _topBar.AnchorLeft = 0f;
        _topBar.AnchorRight = 1f;
        _topBar.AnchorTop = 0f;
        _topBar.AnchorBottom = 0f;
        _topBar.OffsetLeft = 20f;
        _topBar.OffsetRight = -20f;
        _topBar.OffsetTop = 12f;
        _topBar.OffsetBottom = 72f;

        // Right-side element list.
        var sideBox = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        sideBox.AddThemeConstantOverride("separation", 8);
        var sideTitle = UiKit.Label("UI ELEMENTS", 22, UiKit.Gold);
        sideBox.AddChild(sideTitle);

        var scroll = new ScrollContainer
        {
            Name = "UiEditElementScroll",
            MouseFilter = Control.MouseFilterEnum.Stop,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
        };
        sideBox.AddChild(scroll);
        _listBox = new VBoxContainer
        {
            Name = "UiEditElementList",
            MouseFilter = Control.MouseFilterEnum.Ignore,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
        };
        _listBox.AddThemeConstantOverride("separation", 6);
        scroll.AddChild(_listBox);

        _sidePanel = new PanelContainer
        {
            Name = "UiEditSidePanel",
            MouseFilter = Control.MouseFilterEnum.Stop,
            CustomMinimumSize = new Vector2(404, 0),
        };
        _sidePanel.AddThemeStyleboxOverride("panel", UiKit.PanelStyle(UiKit.PanelSolid, UiKit.PanelBorder, 10, 2, 12));
        _sidePanel.AddChild(sideBox);
        _uiRoot.AddChild(_sidePanel);
        _sidePanel.AnchorLeft = 1f;
        _sidePanel.AnchorRight = 1f;
        _sidePanel.AnchorTop = 0f;
        _sidePanel.AnchorBottom = 1f;
        _sidePanel.OffsetLeft = -424f;
        _sidePanel.OffsetRight = -16f;
        _sidePanel.OffsetTop = 86f;
        _sidePanel.OffsetBottom = -24f;
    }

    private static Button MakeButton(string text, int fontSize)
    {
        var button = new Button
        {
            Text = text,
            MouseFilter = Control.MouseFilterEnum.Stop,
            CustomMinimumSize = new Vector2(0, 36),
            FocusMode = Control.FocusModeEnum.None,
        };
        button.AddThemeFontSizeOverride("font_size", fontSize);
        return button;
    }

    private void EnsureLayoutLoaded()
    {
        if (_layoutLoaded) return;
        _layoutLoaded = true;
        var cfg = new ConfigFile();
        if (cfg.Load(LayoutStoragePath) != Error.Ok) cfg = new ConfigFile();
        _savedConfig = cfg;
    }

    /// <summary>
    /// The editor used to pin a whole layer to the size of the screen it was opened on, and its windows were placed within that.
    /// Null if that did not happen to this one.
    /// </summary>
    internal static Rect2? OldArea(string id)
    {
        var cfg = new ConfigFile();
        if (FloatingPanel.InTest || cfg.Load(LayoutStoragePath) != Error.Ok || !cfg.GetValue(id, "customized", false).AsBool()) return null;
        float Read(string key) => (float)cfg.GetValue(id, key, 0.0).AsDouble();
        var area = new Rect2(Read("x"), Read("y"), Read("w"), Read("h"));
        return area.Size.X >= 1f && area.Size.Y >= 1f ? area : null;
    }

    private void ApplyConfig(Entry entry, ConfigFile cfg)
    {
        entry.Locked = entry.DefaultLocked;
        entry.Hidden = entry.DefaultHidden;
        entry.Customized = false;
        entry.StoredRect = new Rect2();
        if (!IsInstanceValid(entry.Target)) return;

        RestoreOriginalPlacement(entry);
        entry.HiddenByEditor = false;
        entry.VisibleBeforeEditorHide = false;

        if (cfg.HasSection(entry.Id))
        {
            if (cfg.HasSectionKey(entry.Id, "locked"))
                entry.Locked = cfg.GetValue(entry.Id, "locked", entry.DefaultLocked).AsBool();
            if (cfg.HasSectionKey(entry.Id, "hidden"))
                entry.Hidden = cfg.GetValue(entry.Id, "hidden", entry.DefaultHidden).AsBool();

            bool customized = cfg.HasSectionKey(entry.Id, "customized") &&
                              cfg.GetValue(entry.Id, "customized", false).AsBool();
            if (customized &&
                cfg.HasSectionKey(entry.Id, "x") && cfg.HasSectionKey(entry.Id, "y") &&
                cfg.HasSectionKey(entry.Id, "w") && cfg.HasSectionKey(entry.Id, "h"))
            {
                float x = (float)cfg.GetValue(entry.Id, "x", 0.0).AsDouble();
                float y = (float)cfg.GetValue(entry.Id, "y", 0.0).AsDouble();
                float w = (float)cfg.GetValue(entry.Id, "w", MinPanelWidth).AsDouble();
                float h = (float)cfg.GetValue(entry.Id, "h", MinPanelHeight).AsDouble();
                Rect2 rect = new(x, y, MathF.Max(MinPanelWidth, w), MathF.Max(MinPanelHeight, h));
                entry.Customized = true;
                entry.StoredRect = rect;
                if (FloatingPanel.Of(entry.Target) is { } window)
                {
                    if (!window.Placed) window.MoveTo(ParentRect(entry.Target, rect).Position);
                    else window.Layout();
                }
                else if (!entry.IsLayer) SetTargetGlobalRect(entry, rect);
            }
        }

        ApplyHiddenState(entry);
        if (IsEditing) ConvertToFreeRect(entry);
    }

    private void RestoreOriginalPlacement(Entry entry)
    {
        Control target = entry.Target;
        target.AnchorLeft = entry.AnchorLeft;
        target.AnchorTop = entry.AnchorTop;
        target.AnchorRight = entry.AnchorRight;
        target.AnchorBottom = entry.AnchorBottom;
        target.OffsetLeft = entry.OffsetLeft;
        target.OffsetTop = entry.OffsetTop;
        target.OffsetRight = entry.OffsetRight;
        target.OffsetBottom = entry.OffsetBottom;
        target.Visible = entry.OriginalVisible;
    }

    private void ApplyHiddenState(Entry entry)
    {
        if (!IsInstanceValid(entry.Target)) return;
        if (entry.Hidden)
        {
            if (entry.Target.Visible)
            {
                entry.VisibleBeforeEditorHide = true;
                entry.HiddenByEditor = true;
            }
            entry.Target.Visible = false;
        }
        else
        {
            bool restore = entry.HiddenByEditor && entry.VisibleBeforeEditorHide;
            entry.HiddenByEditor = false;
            entry.VisibleBeforeEditorHide = false;
            if (restore) entry.Target.Visible = true;
        }
    }

    private void ApplyLockVisual(Entry entry)
    {
        // Nothing on the target itself changes; reserved for future tinting and to keep one call site.
    }

    private void ConvertToFreeRect(Entry entry)
    {
        // Layers follow the screen, and windows with a handle of their own are free already.
        if (!IsInstanceValid(entry.Target) || entry.IsLayer || FloatingPanel.Of(entry.Target) != null) return;
        Rect2 global = entry.Target.GetGlobalRect();
        if (global.Size.X < 1f || global.Size.Y < 1f) return;
        SetTargetGlobalRect(entry, global);
    }

    /// <summary>A place on the screen in the units of the parent, which UI Scale can enlarge.</summary>
    private static Rect2 ParentRect(Control target, Rect2 globalRect)
    {
        if (target.GetParent() is not Control parent || !IsInstanceValid(parent)) return globalRect;
        var scale = parent.GetGlobalTransform().Scale;
        return new Rect2((globalRect.Position - parent.GlobalPosition) / scale, globalRect.Size / scale);
    }

    private static void SetTargetGlobalRect(Entry entry, Rect2 globalRect, Vector2 pull = default)
    {
        Control target = entry.Target;
        Rect2 local = ParentRect(target, globalRect);
        if (FloatingPanel.Of(target) is { } window)
        {
            window.MoveTo(local.Position, local.Size, pull);
            return;
        }
        target.AnchorLeft = 0f;
        target.AnchorTop = 0f;
        target.AnchorRight = 0f;
        target.AnchorBottom = 0f;
        target.OffsetLeft = local.Position.X;
        target.OffsetTop = local.Position.Y;
        target.OffsetRight = local.End.X;
        target.OffsetBottom = local.End.Y;
    }

    private Entry? HitTest(Vector2 pos)
    {
        for (int i = _entries.Count - 1; i >= 0; i--)
        {
            Entry entry = _entries[i];
            if (entry.Hidden || entry.IsLayer || !IsInstanceValid(entry.Target)) continue;
            if (!entry.Target.IsVisibleInTree()) continue;
            Rect2 rect = entry.Target.GetGlobalRect();
            if (rect.HasPoint(pos)) return entry;
        }
        return null;
    }

    private bool IsOverChrome(Vector2 pos)
    {
        if (_topBar.Visible && _topBar.GetGlobalRect().HasPoint(pos)) return true;
        if (_sidePanel.Visible && _sidePanel.GetGlobalRect().HasPoint(pos)) return true;
        return false;
    }

    private bool IsTextInputFocused()
    {
        Control? focus = GetViewport().GuiGetFocusOwner();
        return focus is LineEdit or TextEdit;
    }

    private void Drag(Entry entry, Vector2 mouse, bool ctrl)
    {
        if (!IsInstanceValid(entry.Target) || entry.Locked) return;
        Vector2 delta = mouse - _dragStartMouse;
        var rect = new Rect2(_dragStartRect.Position + delta, _dragStartRect.Size);
        if (_resizeDirection != Vector2.Zero)
        {
            var size = (_dragStartRect.Size + delta * _resizeDirection).Max(new Vector2(MinPanelWidth,MinPanelHeight));
            var shift = (_dragStartRect.Size - size) * (Vector2.One - _resizeDirection) / 2;
            rect = new Rect2(_dragStartRect.Position + shift, size);
        }
        Rect2 snapped = SnapRect(rect);
        bool moves = _resizeDirection == Vector2.Zero;
        if (moves) snapped.Position = WindowSnap.Carry(entry.Target, snapped.Position, ctrl, delta.Length());
        SetTargetGlobalRect(entry, snapped, _resizeDirection);
        if (moves) WindowSnap.Carried(entry.Target);
        else WindowSnap.Resizing(entry.Target);
        entry.Customized = true;
        entry.StoredRect = snapped;
        UpdateSelectionOverlay();
    }

    private void EndDrag(bool save)
    {
        Entry? entry = _dragEntry;
        _dragEntry = null;
        _resizeDirection = Vector2.Zero;
        if (entry != null && save)
        {
            if (IsInstanceValid(entry.Target))
            {
                FloatingPanel.Of(entry.Target)?.Save();
                WindowSnap.Drop(entry.Target);
            }
            SaveLayout();
            UpdateRowState(entry);
        }
    }

    private void SetStatus(string text)
    {
        if (_statusLabel != null && IsInstanceValid(_statusLabel)) _statusLabel.Text = text;
    }

    private void UpdateSelectionOverlay()
    {
        if (_selection == null || !IsInstanceValid(_selection)) return;
        if (!IsEditing || _selected == null || _selected.Hidden || !IsInstanceValid(_selected.Target))
        {
            _selection.ShowSelection = false;
            _selection.QueueRedraw();
            return;
        }
        _selection.ShowSelection = true;
        _selection.TargetRect = _selected.Target.GetGlobalRect();
        _selection.Locked = _selected.Locked;
        _selection.QueueRedraw();
    }

    private void RefreshChromeList()
    {
        if (_listBox == null || !IsInstanceValid(_listBox)) return;
        foreach (Node child in _listBox.GetChildren())
        {
            _listBox.RemoveChild(child);
            child.QueueFree();
        }

        foreach (Entry entry in _entries)
        {
            entry.RowSelectButton = null;
            entry.RowLockButton = null;
            entry.RowHideButton = null;
            if (!IsInstanceValid(entry.Target)) continue;

            var row = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
            row.AddThemeConstantOverride("separation", 4);
            row.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;

            var selectButton = new Button
            {
                Text = entry.DisplayName,
                Alignment = HorizontalAlignment.Left,
                ClipText = true,
                MouseFilter = Control.MouseFilterEnum.Stop,
                CustomMinimumSize = new Vector2(0, 34),
                SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
                FocusMode = Control.FocusModeEnum.None,
                TooltipText = "Select " + entry.DisplayName,
            };
            selectButton.AddThemeFontSizeOverride("font_size", 15);
            selectButton.Pressed += () => Select(entry.Id);

            var lockButton = new Button
            {
                Text = "Lock",
                ToggleMode = true,
                ClipText = true,
                MouseFilter = Control.MouseFilterEnum.Stop,
                CustomMinimumSize = new Vector2(74, 34),
                FocusMode = Control.FocusModeEnum.None,
                TooltipText = "Lock or unlock this element",
            };
            lockButton.AddThemeFontSizeOverride("font_size", 14);
            lockButton.Toggled += pressed => SetLocked(entry.Id, pressed);

            var hideButton = new Button
            {
                Text = "Hide",
                ToggleMode = true,
                ClipText = true,
                MouseFilter = Control.MouseFilterEnum.Stop,
                CustomMinimumSize = new Vector2(78, 34),
                FocusMode = Control.FocusModeEnum.None,
                TooltipText = "Hide or show this element",
            };
            hideButton.AddThemeFontSizeOverride("font_size", 14);
            hideButton.Toggled += pressed => SetHidden(entry.Id, pressed);

            row.AddChild(selectButton);
            row.AddChild(lockButton);
            row.AddChild(hideButton);
            _listBox.AddChild(row);

            entry.RowSelectButton = selectButton;
            entry.RowLockButton = lockButton;
            entry.RowHideButton = hideButton;
            UpdateRowState(entry);
        }
    }

    private void UpdateRowSelection()
    {
        foreach (Entry entry in _entries) UpdateRowState(entry);
    }

    private void UpdateRowState(Entry entry)
    {
        if (entry.RowSelectButton != null && IsInstanceValid(entry.RowSelectButton))
        {
            string prefix = _selected == entry ? "> " : "";
            string suffix = entry.Hidden ? " (hidden)" : "";
            entry.RowSelectButton.Text = prefix + entry.DisplayName + suffix;
            entry.RowSelectButton.AddThemeColorOverride("font_color", _selected == entry ? UiKit.Gold : UiKit.Text);
        }
        if (entry.RowLockButton != null && IsInstanceValid(entry.RowLockButton))
        {
            entry.RowLockButton.SetPressedNoSignal(entry.Locked);
            entry.RowLockButton.Text = entry.Locked ? "Locked" : "Lock";
        }
        if (entry.RowHideButton != null && IsInstanceValid(entry.RowHideButton))
        {
            entry.RowHideButton.SetPressedNoSignal(entry.Hidden);
            entry.RowHideButton.Text = entry.Hidden ? "Show" : "Hide";
        }
    }
}
