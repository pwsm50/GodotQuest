using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

// A target's strip follows its frame. Player strips have independent placement and preferences.
internal partial class EffectStrip : Panel, ILook
{
    private readonly bool? _debuff;
    private readonly string _key;
    private readonly Control _items;
    private readonly List<(ActiveEffect Effect, Label Timer)> _slots = new();
    internal List<string> SymbolsForTest { get; } = new();
    private bool _names;
    private IReadOnlyList<ActiveEffect> _effects = [];
    private int _icons;
    /// <summary>The player wants rid of a buff of theirs.</summary>
    internal event Action<string>? Removed;

    public EffectStrip(bool? debuff)
    {
        _debuff = debuff;
        _key = debuff == true ? "debuffs" : "buffs";
        MouseFilter = debuff.HasValue ? MouseFilterEnum.Stop : MouseFilterEnum.Ignore;
        if (debuff.HasValue)
        {
            AddThemeStyleboxOverride("panel",Style("101219ed","78613b"));
            _names = PlayerFrame.Preference(_key,"names",false);
            Hide();
            GuiInput += input =>
            {
                if (input is not InputEventMouseButton {Pressed:true,ButtonIndex:MouseButton.Right}) return;
                _names = !_names;
                PlayerFrame.SavePreference(_key,"names",_names);
                Rebuild();
                AcceptEvent();
            };
        }
        else AddThemeStyleboxOverride("panel",new StyleBoxEmpty());
        _items = new Control { MouseFilter=MouseFilterEnum.Ignore };
        AddChild(_items);
    }

    public void ReadLook()
    {
        if (!_debuff.HasValue) return;
        _names = PlayerFrame.Preference(_key,"names",false);
        Rebuild();
    }

    public void Sync(IReadOnlyList<ActiveEffect> effects)
    {
        _effects = effects;
        if (_icons != GameIcons.Version) { Rebuild(); return; }
        int index = 0;
        foreach (var effect in effects)
        {
            if (!Shows(effect)) continue;
            if (index >= _slots.Count || _slots[index].Effect != effect) { Rebuild(); return; }
            index++;
        }
        if (index != _slots.Count) Rebuild();
        else UpdateTimers();
    }

    // An effect of worn gear lasts as long as the gear is on, so it is not worth an icon.
    private bool Shows(ActiveEffect effect) => !effect.IsWorn && (!_debuff.HasValue || effect.IsDebuff == _debuff);

    private void UpdateTimers()
    {
        foreach (var (effect,timer) in _slots)
        {
            int seconds = Math.Max(0,(int)Math.Ceiling(effect.RemainingSeconds));
            timer.Text = effect.IsPermanent ? "∞" : seconds >= 3600 ? $"{seconds/3600}h" :
                seconds >= 60 ? $"{seconds/60}m" : $"{seconds}s";
        }
    }

    private const int TargetCell = 34;
    /// <summary>Keep every effect in one row, with smaller icons when there are many.</summary>
    internal bool SingleRow;
    private int _targetColumns = 1;
    internal void FitBar(float width)
    {
        int columns = Math.Max(1,(int)(width+4)/TargetCell);
        if (columns == _targetColumns) return;
        _targetColumns = columns;
        if (_slots.Count > 0) Rebuild();
    }

    /// <summary>How high the icons of a target are with this many rows, with a little room on both sides.</summary>
    internal static float RoomFor(int rows) => rows*TargetCell+4;
    /// <summary>The rows that the icons of a target take now.</summary>
    internal int Rows => (_slots.Count+_targetColumns-1)/_targetColumns;

    private void Rebuild()
    {
        _icons = GameIcons.Version;
        Clear(_items);
        _slots.Clear();
        SymbolsForTest.Clear();
        bool player = _debuff.HasValue;
        int cell = player ? 40 : TargetCell;
        int columns = _names ? 1 : player ? 7 : _targetColumns;
        if (SingleRow && _effects.Count(Shows) is var count && count > columns)
        {
            cell = Math.Max(12,columns*TargetCell/count);
            columns = count;
        }
        int nameWidth = 0;
        if (_names)
        {
            var measure = Txt(_items,"",0,0,1,1,17);
            var font = measure.GetThemeFont("font");
            foreach (var effect in _effects)
                if (Shows(effect)) nameWidth = Math.Max(nameWidth,Mathf.CeilToInt(font.GetStringSize(effect.Name,fontSize:17).X));
            measure.Hide();
        }
        int rowWidth = nameWidth + 104;
        foreach (var e in _effects)
        {
            if (!Shows(e)) continue;
            int i = _slots.Count;
            int x = (player ? 6 : 0) + (i%columns)*cell;
            int y = (player ? 6 : 0) + (i/columns)*cell;
            var ability = AbilityDatabase.ForEffect(e.Id);
            var (symbol,tone) = GameIcons.Effect(e.Id) is {} own ? (own,0) : ability != null ? SpellBookUI.Symbol(ability) : (e.IsDebuff ? "bolt" : "shield",e.IsDebuff ? 2 : 6);
            var row = At(_items,new Control { MouseFilter=MouseFilterEnum.Pass },x,y,_names ? rowWidth : cell-3,cell-3);
            HoverCard.Attach(row,()=>AbilityCards.For(e,symbol,tone,ability is { Spell: null } ? ability.Description : null,_debuff==false && !e.IsPermanent ? "Double-click to remove" : null));
            if (_debuff == false && !e.IsPermanent)
            {
                row.GuiInput += input =>
                {
                    if (input is not InputEventMouseButton {Pressed:true,DoubleClick:true,ButtonIndex:MouseButton.Left}) return;
                    row.AcceptEvent();
                    Removed?.Invoke(e.Id);
                };
            }
            Icon(row,symbol,0,0,cell-4,tone);
            if (_names) Txt(row,e.Name,44,0,nameWidth,36,17,White);
            var timer = Txt(row,"",_names ? rowWidth-52 : 0,_names ? 0 : cell-22,
                _names ? 52 : cell-4,_names ? 36 : 18,player ? 15 : 13,
                e.IsDebuff ? "ffaaa2" : White,align:_names ? Right : Center,bold:true);
            timer.AddThemeConstantOverride("outline_size",5);
            timer.AddThemeColorOverride("font_outline_color",Colors.Black);
            _slots.Add((e,timer));
            SymbolsForTest.Add(symbol);
        }
        if (player) Visible = _slots.Count>0;
        if (_slots.Count>0)
        {
            int width = _names ? rowWidth : cell*Math.Min(columns,_slots.Count)-4;
            int height = cell*((_slots.Count+columns-1)/columns)-4;
            Size = new Vector2(width,height) + (player ? new Vector2(12,12) : Vector2.Zero);
            _items.Size = Size;
        }
        UpdateTimers();
    }
}
