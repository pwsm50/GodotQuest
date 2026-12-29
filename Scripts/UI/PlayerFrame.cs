using CampCheck.Game.Characters;
using Godot;
using CampCheck.World;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

internal partial class PlayerFrame : PanelContainer, ILook
{
    private static string FileName => UiLooks.FrameFile;
    private const int BarHeight = 18, BarStep = 21, FirstBar = 40, PortraitSize = 92, LevelSize = 20, TextSize = 16;
    private static readonly string[] Titles = ["HP", "Mana", "Stamina"];
    internal static readonly FreeSize Free=new(270,1600);
    private float _rowWidth = 420;
    private readonly Control _body, _dismiss;
    private readonly Panel _menu;
    private readonly Label _name, _level;
    private readonly Gauge[] _bars = new Gauge[3];
    private object? _who;
    private bool _newTarget;
    private readonly StyleBoxFlat _skin = Style("101219ed", "78613b", 16);
    private CharacterState? _character;
    private string? _assets;
    private CharacterDollView? _portrait;
    private readonly StyleBoxFlat _portraitGlow = Style("00000000","00000000",PortraitSize/2);
    private bool _background = true, _border = true, _showPortrait, _attacking;
    private Color _attackColor = new("ff3939");
    private int _rimWidth = 4, _strength = 70, _pulseRate = 60;
    private bool _preview;
    private static bool InTest => FloatingPanel.InTest;
    /// <summary>A long name with a long zone behind it is written smaller, not cut off.</summary>
    private void FitName()
    {
        float level = _level.Text=="" ? 0 : _level.GetThemeFont("font").GetStringSize(_level.Text, fontSize: LevelSize).X + 4;
        _level.Size = new(level,34);
        _level.Position = new(_name.Position.X + _rowWidth - level,3);
        _name.Size = new(_rowWidth - (level>0 ? level + 10 : 0),34);
        float wide = _name.GetThemeFont("font").GetStringSize(_name.Text, fontSize: 26).X;
        _name.AddThemeFontSizeOverride("font_size", wide <= _name.Size.X ? 26 : Math.Max(14, (int)(26 * _name.Size.X / wide)));
    }

    public string DisplayName => _name.Text;
    internal string LevelText => _level.Text;
    internal Color NameColor => Dresser.OwnInk(_name);
    internal Color LevelColor => _level.GetThemeColor("font_color");

    // Group members share the window's background, and their effects always have a row of their own.
    internal const int EffectRoom = 35;
    private readonly bool _member;
    private readonly string _key;
    private readonly EffectStrip? _effects;
    private bool _above;
    private NearMobTemplate? _model;
    private int _rows = 3;

    internal static bool Preference(string group,string key,bool fallback)
    {
        var config = new ConfigFile();
        return !InTest && config.Load(FileName)==Error.Ok ? config.GetValue(group,key,fallback).AsBool() : fallback;
    }

    internal static void SavePreference(string group,string key,bool value)
    {
        if (InTest) return;
        var config = new ConfigFile();
        config.Load(FileName);
        config.SetValue(group,key,value);
        if (config.SaveSafely(FileName)!=Error.Ok) GD.PushWarning("Could not save frame preferences.");
    }

    private void ReadChoices()
    {
        using var cfg = new ConfigFile();
        if (!InTest) cfg.Load(FileName);
        _background=cfg.GetValue(_key,"background",true).AsBool();
        _border=cfg.GetValue(_key,"border",true).AsBool();
        _showPortrait=cfg.GetValue(_key,"portrait",false).AsBool();
        _above=cfg.GetValue(_key,"above",!_member).AsBool();
        if (_key!="frame") return;
        _attackColor=cfg.GetValue(_key,"attack_color",new Color("ff3939")).AsColor();
        _rimWidth=Math.Clamp(cfg.GetValue(_key,"attack_width",4).AsInt32(),1,9);
        _strength=Math.Clamp(cfg.GetValue(_key,"attack_glow",70).AsInt32(),0,100);
        _pulseRate=Math.Clamp(cfg.GetValue(_key,"attack_rate",60).AsInt32(),0,150);
    }

    public void ReadLook()
    {
        ReadChoices();
        LayoutFrame();
        PlaceEffects();
        if (_effects!=null) KeepRoom();
        Paint();
    }

    public PlayerFrame(string key="frame")
    {
        _key=key;
        _member=key.StartsWith("party_");
        Name = key=="frame" ? "PlayerFrame" : key;
        ReadChoices();
        AddThemeStyleboxOverride("panel", _skin);
        MouseFilter = MouseFilterEnum.Stop;
        _body = new Control { MouseFilter = MouseFilterEnum.Ignore };
        AddChild(_body);
        _name = Skin.Meant(Txt(_body, "", 18, 3, 420, 34, 26, Gold, true));
        _level = Skin.Meant(Txt(_body, "", 438, 3, 0, 34, LevelSize, White, align:Right, bold:true));
        GaugeKind[] kinds = [GaugeKind.Health, GaugeKind.Mana, GaugeKind.Stamina];
        for (int i = 0; i < kinds.Length; i++)
        {
            _bars[i] = At(_body, new Gauge(kinds[i], TextSize), 18, FirstBar + BarStep*i, 420, BarHeight);
        }
        if (key=="target" || _member)
        {
            _effects = new EffectStrip(null) { SingleRow=_member };
            _body.AddChild(_effects);
        }
        var overlay = new CanvasLayer { Layer=28 };
        AddChild(overlay);
        _dismiss = new Control { Visible=false, MouseFilter=MouseFilterEnum.Stop };
        overlay.AddChild(_dismiss);
        _dismiss.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        _dismiss.GuiInput += e => { if (e is InputEventMouseButton {Pressed:true}) _dismiss.Hide(); };
        _dismiss.VisibilityChanged += () => { if (!_dismiss.Visible) EndPreview(); };
        _menu = Box(_dismiss,0,0,300,_effects==null ? 216 : 270,"101219","77603a");
        _menu.MouseFilter = MouseFilterEnum.Stop;
        GuiInput += e =>
        {
            if (e is not InputEventMouseButton {Pressed:true,ButtonIndex:MouseButton.Right} right) return;
            OpenMenu(right.GlobalPosition);
            AcceptEvent();
        };
        VisibilityChanged += () => { if (!IsVisibleInTree()) _dismiss.Hide(); };
        Resized += LayoutFrame;
        Paint();
    }

    internal Func<List<(string,Action)>>? Actions;
    private void OpenMenu(Vector2 at)
    {
        EndPreview();
        Clear(_menu);
        var extra=Actions?.Invoke()??[];
        int y=50;
        int choices=1+(_member ? 0 : 2)+(_effects!=null || _key=="frame" ? 1 : 0);
        _menu.Size = new(300,54+(choices+extra.Count)*54);
        int yAction=50+choices*54;
        foreach(var (label,action) in extra)
        {
            Btn(_menu,label,12,yAction,276,46,()=>{_dismiss.Hide();action();},size:20);
            yAction+=54;
        }
        Section(_menu,_key=="frame" ? "PLAYER FRAME" : _member ? "GROUP MEMBER" : "TARGET FRAME",16,10,268);
        void Option(string name,bool on,Action toggle)
        {
            Btn(_menu,(on ? "Hide " : "Show ") + name,12,y,276,46,()=>{
                _dismiss.Hide();
                toggle();
                LayoutFrame();
                SavePreference(_key,name,!on);
            },size:20);
            y+=54;
        }
        Option("portrait",_showPortrait,()=>_showPortrait=!_showPortrait);
        if (!_member)
        {
            Option("background",_background,()=>_background=!_background);
            Option("border",_border,()=>_border=!_border);
        }
        if (_key=="frame")
            Btn(_menu,"Portrait highlight  ›",12,y,276,46,OpenHighlight,size:20);
        if (_effects!=null)
            Btn(_menu,_above ? "Move effects below" : "Move effects above",12,y,276,46,()=>{
                _above=!_above;
                SavePreference(_key,"above",_above);
                _dismiss.Hide();
                PlaceEffects();
                KeepRoom();
            },size:20);
        _menu.Position = at.Clamp(Vector2.Zero,(_dismiss.Size-_menu.Size).Max(Vector2.Zero));
        _dismiss.Show();
    }

    private void EndPreview()
    {
        if (!_preview) return;
        _preview=false;
        LayoutFrame();
        if (InTest) return;
        using var cfg = new ConfigFile();
        cfg.Load(FileName);
        cfg.SetValue(_key,"attack_color",_attackColor);
        cfg.SetValue(_key,"attack_width",_rimWidth);
        cfg.SetValue(_key,"attack_glow",_strength);
        cfg.SetValue(_key,"attack_rate",_pulseRate);
        if (cfg.SaveSafely(FileName)!=Error.Ok) GD.PushWarning("Could not save portrait highlight settings.");
    }

    private void OpenHighlight()
    {
        _preview=true;
        LayoutFrame();
        Clear(_menu);
        _menu.Size=new(320,408);
        var frame=GetGlobalRect();
        float x=frame.End.X+12;
        if (x+_menu.Size.X>_dismiss.Size.X) x=frame.Position.X-_menu.Size.X-12;
        _menu.Position=new Vector2(x,frame.Position.Y).Clamp(Vector2.Zero,(_dismiss.Size-_menu.Size).Max(Vector2.Zero));
        Section(_menu,"AUTO-ATTACK",16,10,288);
        Txt(_menu,"Portrait color",18,55,165,42,20,White);
        var picker=At(_menu,new ColorPickerButton { Color=_attackColor,EditAlpha=false },190,55,110,42);
        picker.ColorChanged+=color=>{ _attackColor=color; Paint(); };
        void Slider(string title,int y,int min,int max,int step,int initial,string suffix,Action<int> set)
        {
            Txt(_menu,title,18,y,164,34,19,White);
            string Format(int v)=>suffix==" bpm" && v==0 ? "Steady" : v+suffix;
            var label=Txt(_menu,Format(initial),180,y,120,34,19,Gold,align:Right);
            var slider=At(_menu,new HSlider { MinValue=min,MaxValue=max,Step=step,Value=initial,
                FocusMode=FocusModeEnum.None },18,y+34,282,32);
            slider.ValueChanged+=v=>{ set((int)v); label.Text=Format((int)v); Paint(); };
        }
        Slider("Thickness",108,1,9,1,_rimWidth," px",v=>_rimWidth=v);
        Slider("Glow strength",186,0,100,5,_strength,"%",v=>_strength=v);
        Slider("Pulse speed",264,0,150,5,_pulseRate," bpm",v=>_pulseRate=v);
        Btn(_menu,"Reset",14,346,138,46,()=>{
            _attackColor=new("ff3939");
            _rimWidth=4; _strength=70; _pulseRate=60;
            OpenHighlight();
        },size:19);
        Btn(_menu,"Done",164,346,140,46,()=>_dismiss.Hide(),true,size:19);
    }

    public override void _UnhandledInput(InputEvent input)
    {
        if (!_dismiss.Visible || input is not InputEventKey {Pressed:true,Keycode:Key.Escape}) return;
        _dismiss.Hide();
        GetViewport().SetInputAsHandled();
    }

    public void Bind(CharacterState character, string? assets)
    {
        if (_character != null) _character.EquipmentChanged -= RefreshPortrait;
        _character = character;
        _assets = assets;
        character.EquipmentChanged += RefreshPortrait;
        LayoutFrame();
        Refresh();
    }

    public override void _ExitTree()
    {
        if (_character != null) _character.EquipmentChanged -= RefreshPortrait;
    }

    private void LayoutFrame()
    {
        if (_body == null || Size.X < 1) return;
        bool portrait = (_showPortrait || _preview) && (_character!=null || _model!=null);
        int x = portrait ? PortraitSize + 24 : 18;
        float height = portrait || _rows==3 ? 112 : _rows==1 ? 72 : 44;
        if (!Mathf.IsEqualApprox(Size.Y,height)) Size=new(Size.X,height);
        float width = Math.Max(120, Size.X-x-18);
        _name.Position = new(x,3);
        _rowWidth = width;
        FitName();
        for (int i=0; i<3; ++i)
        {
            _bars[i].Visible = i<_rows;
            _bars[i].Position = new(x,FirstBar+BarStep*i);
            _bars[i].Size = new(width,BarHeight);
        }
        PlaceEffects();
        if (portrait)
        {
            if (_portrait == null)
            {
                var glow = At(_body,new Panel { MouseFilter=MouseFilterEnum.Ignore },
                    10,10,PortraitSize,PortraitSize);
                glow.AddThemeStyleboxOverride("panel",_portraitGlow);
            }
            _portrait ??= At(_body, new CharacterDollView {
                CustomMinimumSize=Vector2.Zero, MouseFilter=MouseFilterEnum.Ignore,
                Material=new ShaderMaterial { Shader=new Shader { Code="""
                    shader_type canvas_item;
                    uniform bool attacking = false;
                    uniform vec4 attack_color : source_color;
                    uniform float rim_width = 0.044;
                    void fragment() {
                        float radius = length(UV - vec2(0.5));
                        float aa = max(fwidth(radius), 0.001);
                        vec4 face = texture(TEXTURE, UV);
                        vec3 backdrop = mix(vec3(0.14,0.16,0.20), vec3(0.04,0.05,0.08), radius * 2.0);
                        vec3 portrait = mix(backdrop, face.rgb, face.a);
                        float edge = attacking ? 0.5-rim_width : 0.478;
                        float rim = smoothstep(edge-aa, edge, radius);
                        vec3 border = attacking ? attack_color.rgb : vec3(0.63,0.51,0.30);
                        COLOR = vec4(mix(portrait, border, rim),
                                     1.0-smoothstep(0.5-aa, 0.5, radius));
                    }
                    """ } }
            }, 10, 10, PortraitSize, PortraitSize);
            _portrait.Show();
            RefreshPortrait();
        }
        else _portrait?.Hide();
        Paint();
    }

    private void RefreshPortrait()
    {
        if ((!_showPortrait && !_preview) || _portrait==null) return;
        if (_character!=null) _portrait.ShowPortrait(_character,_assets);
        else if (_model!=null) _portrait.ShowActorPortrait(_model);
    }

    /// <summary>Where the frame starts in its slot. The effects' row keeps its place while it is empty.</summary>
    internal float SpaceAbove=>_above ? EffectRoom : 0;

    /// <summary>What the icons of a target take outside of the frame, so that a window snapped there leaves them room.
    /// One row is always kept free, or everything would jump with the first effect.</summary>
    internal (float Above,float Below) Outside=>_effects==null || _member ? (0,0) : _above ? (_room,0) : (0,_room);
    internal Rect2 EffectsForTest=>_effects!.GetGlobalRect();
    internal IReadOnlyList<string> EffectSymbolsForTest=>_effects!.SymbolsForTest;
    internal void PlaceEffectsForTest(bool above) { _above=above; PlaceEffects(); KeepRoom(); }
    private float _room=EffectStrip.RoomFor(1);
    private int _roomRows=1;
    private bool _roomAbove;
    private Tween? _opening;

    /// <summary>Opens for further rows, and closes again only for another target.</summary>
    private void KeepRoom()
    {
        if (_member) return;
        if (_roomAbove!=_above) { _roomAbove=_above; WindowSnap.Touch(this); }
        int rows=Math.Max(_effects!.Rows,_newTarget ? 1 : _roomRows);
        _newTarget=false;
        if (rows==_roomRows) return;
        _roomRows=rows;
        _opening?.Kill();
        void Open(float room) { _room=room; WindowSnap.Touch(this); }
        if (!IsInsideTree()) { Open(EffectStrip.RoomFor(rows)); return; }
        _opening=CreateTween();
        _opening.TweenMethod(Callable.From<float>(Open),_room,EffectStrip.RoomFor(rows),.2);
    }

    private void PlaceEffects()
    {
        if (_effects==null) return;
        _effects.FitBar(_bars[0].Size.X);
        _effects.Position=new Vector2(_bars[0].Position.X,_above ? (_member ? -EffectRoom+3 : -_effects.Size.Y-5) : _member ? Size.Y-6 : Size.Y+5);
    }

    public void ShowUnit(string title,int hp,int max, NearMobTemplate? model=null,
        IReadOnlyList<ActiveEffect>? effects=null,CharacterState? player=null,string? assets=null,int level=0,Color? levelColor=null,Color? nameColor=null,object? who=null)
    {
        who ??= player;
        if (!ReferenceEquals(_who,who))
        {
            // Somebody else with less health has not lost any.
            _who=who;
            _newTarget=true;
            foreach (var bar in _bars) bar.Forget();
        }
        int rows=player!=null ? 3 : max>0 ? 1 : 0;
        Visible = rows > 0;
        if (_rows!=rows || _model!=model || _character!=player)
        {
            if (_character!=null) _character.EquipmentChanged-=RefreshPortrait;
            _character=player;
            if (_character!=null) _character.EquipmentChanged+=RefreshPortrait;
            _assets=assets;
            _rows=rows;
            _model=model;
            LayoutFrame();
        }
        if (player!=null) Refresh();
        else if (rows>0)
        {
            _bars[0].Reserve(Titles[0],Full(max));
            SetBar(0,hp,max);
        }
        string rank=level>0 ? $"Level {level}" : "";
        if(_name.Text!=title || _level.Text!=rank) { _name.Text=title; _level.Text=rank; FitName(); }
        var ink=nameColor??new Color(Gold);
        if(NameColor!=ink) _name.AddThemeColorOverride("font_color",ink);
        if(level>0 && LevelColor!=(levelColor??Colors.White)) _level.AddThemeColorOverride("font_color",levelColor??Colors.White);
        _effects?.Sync(effects??Array.Empty<ActiveEffect>());
        PlaceEffects();
        if (_effects!=null) KeepRoom();
    }

    public void Refresh()
    {
        if (_character is not {} c) return;
        _name.Text = c.Name;
        // The bars of one character line up, also where the numbers stand beside them.
        string widest = new[] { c.MaxHp, c.MaxMana, c.MaxEndurance }.Select(Full).MaxBy(t => t.Length)!;
        foreach (var bar in _bars) bar.Reserve(Titles[2],widest);
        SetBar(0,c.Hp,c.MaxHp);
        SetBar(1,c.Mana,c.MaxMana);
        SetBar(2,c.Endurance,c.MaxEndurance);
    }

    private void SetBar(int index,int current,int max)
    {
        _bars[index].MaxValue = Math.Max(1,max);
        _bars[index].Value = Math.Clamp(current,0,max);
        _bars[index].Write(Titles[index],right:$"{current} / {max}");
    }

    private static string Full(int max) => $"{max} / {max}";

    public void SetAutoAttack(bool enabled)
    {
        if (_attacking == enabled) return;
        _attacking = enabled;
        Paint();
    }

    private void Paint()
    {
        _skin.BgColor = _background && !_member ? new Color("101219ed") : Colors.Transparent;
        bool face = (_attacking || _preview) && _portrait is { Visible:true };
        bool frame = _attacking && !face;
        if (_portrait?.Material is ShaderMaterial shader)
        {
            shader.SetShaderParameter("attacking",face);
            shader.SetShaderParameter("attack_color",_attackColor);
            shader.SetShaderParameter("rim_width",_rimWidth/(float)PortraitSize);
        }
        if (face) UpdatePortraitGlow();
        else _portraitGlow.ShadowSize=0;
        _skin.SetBorderWidthAll(frame || _border && !_member ? 2 : 0);
        _skin.BorderColor = new Color(frame ? "cf4944" : "78613b");
        _skin.ShadowSize = frame ? 4 : 0;
        _skin.ShadowColor = new Color("db312218");
        SetProcess(frame || (face && _pulseRate>0 && _strength>0));
    }

    private void UpdatePortraitGlow()
    {
        float pulse = _pulseRate==0 ? 1f : .5f+.5f*Mathf.Sin(Time.GetTicksMsec()*.001f*Mathf.Tau*_pulseRate/60f);
        float amount = _strength*.01f;
        _portraitGlow.ShadowColor = new Color(_attackColor,amount*(.48f+.52f*pulse));
        _portraitGlow.ShadowSize = amount==0 ? 0 : 4+Mathf.RoundToInt(amount*(5+8*pulse));
    }

    public override void _Process(double delta)
    {
        if ((!_attacking && !_preview) || !IsVisibleInTree()) return;
        if (_portrait is { Visible:true }) { UpdatePortraitGlow(); return; }
        float pulse = .5f + .5f * Mathf.Sin(Time.GetTicksMsec() * .005f);
        _skin.ShadowColor = new Color(.87f,.12f,.08f,.055f+.085f*pulse);
        _skin.ShadowSize = 3 + Mathf.RoundToInt(2*pulse);
    }
}
