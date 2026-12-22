using CampCheck.Game.Items;
using Godot;

namespace CampCheck.UI;

public partial class CharacterSheetUI
{
    public event Action? OpenBook;
    public event Action? OpenJournal;
    public Func<int>? Coins { get; set; }
    private Label _money = null!, _bagCount = null!, _itemName = null!, _itemKind = null!, _numbers = null!, _comparison = null!;
    private TextureRect _inspectIcon = null!;
    private GridContainer _bagGrid = null!;
    private string _bagSignature = "";
    private int _bagPage;
    private EquipSlot _inspected = EquipSlot.MainHand;
    private int _bagIndex = -1;
    private readonly Dictionary<EquipSlot,Texture2D> _icons = new();

    private Control BuildBag()
    {
        var pane = UiKit.VBox(13);
        var header = UiKit.HBox();
        header.AddChild(CourtTheme.Heading("Adventurer’s Bag",36));
        header.AddChild(UiKit.Spacer());
        _bagCount = UiKit.Label("",21,UiKit.Gold,false);
        header.AddChild(_bagCount);
        pane.AddChild(header);
        _bagGrid = new GridContainer { Columns = 7, SizeFlagsHorizontal = Control.SizeFlags.ShrinkCenter };
        _bagGrid.AddThemeConstantOverride("h_separation",10);
        _bagGrid.AddThemeConstantOverride("v_separation",10);
        pane.AddChild(_bagGrid);
        var page = UiKit.HBox();
        page.AddChild(CourtTheme.Tab("Previous", () => { _bagPage--; UpdateBag(); }));
        page.AddChild(UiKit.Spacer());
        _money = CourtTheme.Heading("",23);
        _money.VerticalAlignment = VerticalAlignment.Center;
        page.AddChild(_money);
        page.AddChild(UiKit.Spacer());
        page.AddChild(CourtTheme.Tab("Next", () => { _bagPage++; UpdateBag(); }));
        pane.AddChild(page);
        pane.AddChild(CourtTheme.Rule());
        var info = UiKit.VBox(14);
        var title = UiKit.HBox(20);
        _inspectIcon = new TextureRect { CustomMinimumSize = new Vector2(94,94), ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered };
        title.AddChild(_inspectIcon);
        var labels = UiKit.VBox();
        _itemName = CourtTheme.Heading("",32);
        _itemName.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        _itemName.AddThemeColorOverride("font_color",CourtTheme.Violet);
        _itemKind = UiKit.Label("",21,UiKit.Gold,false);
        labels.AddChild(_itemName);
        labels.AddChild(_itemKind);
        title.AddChild(labels);
        info.AddChild(title);
        _numbers = UiKit.Label("",23,CourtTheme.Ivory,false);
        _numbers.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        info.AddChild(_numbers);
        _comparison = UiKit.Label("",21,UiKit.Good,false);
        _comparison.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        info.AddChild(_comparison);
        var detail = UiKit.Panel(info,UiKit.PanelStyle(new Color("160e20"),new Color("9771bc"),4,1,24));
        detail.SizeFlagsVertical = Control.SizeFlags.ExpandFill;
        pane.AddChild(detail);
        pane.AddChild(UiKit.Label("Hover to inspect    ·    Right-click to equip or remove",19,UiKit.Muted,false));
        return CourtTheme.Inset(pane,870);
    }

    private void UpdateBag()
    {
        int coins = Coins?.Invoke() ?? 0;
        _money.Text = $"{coins/1000} pp    {coins/100%10} gp    {coins/10%10} sp    {coins%10} cp";
        var items = _character.Bag;
        int pages = Math.Max(1,(items.Count+27)/28);
        _bagPage = (_bagPage + pages) % pages;
        _bagCount.Text = $"{items.Count} items    ·    {_bagPage+1} / {pages}";
        string signature = $"{_bagPage}:" + string.Join('|',items);
        if (signature != _bagSignature)
        {
            _bagSignature = signature;
            _bagIndex = -1;
            foreach (Node child in _bagGrid.GetChildren()) { _bagGrid.RemoveChild(child); child.QueueFree(); }
            for (int i=0;i<28;i++)
            {
                int index = _bagPage*28+i;
                var item = index < items.Count ? ItemDatabase.Get(items[index]) : null;
                var cell = new PanelContainer { CustomMinimumSize = new Vector2(106,100) };
                cell.AddThemeStyleboxOverride("panel",CourtTheme.Panel(new Color("07070c"),item == null ? new Color("4a4034") : CourtTheme.Brass));
                if (item != null)
                {
                    var (symbol,tone)=Symbol(item.Slot);
                    Folio.Icon(cell,symbol,0,0,88,tone);
                    cell.MouseExited+=HideItem;
                    Folio.FollowRow(cell,()=>_tip);
                    cell.MouseEntered += () => { _bagIndex = index; Inspect(); ShowItem(item); };
                    cell.GuiInput += e =>
                    {
                        if (e is not InputEventMouseButton { ButtonIndex: MouseButton.Right, Pressed: true }) return;
                        if (index >= items.Count || items[index] != item.Id) return;
                        var previous = _character.GetEquippedItem(item.Slot);
                        if (!_character.Equip(item.Id)) { _comparison.Text = "Your class cannot equip this item."; return; }
                        HideItem();
                        items.RemoveAt(index);
                        if (previous != null) items.Insert(index,previous.Id);
                        _inspected = item.Slot;
                        UpdateBag();
                    };
                }
                _bagGrid.AddChild(cell);
            }
        }
        Inspect();
    }

    private void Inspect()
    {
        var item = _bagIndex >= 0 && _bagIndex < _character.Bag.Count
            ? ItemDatabase.Get(_character.Bag[_bagIndex]) : _character.GetEquippedItem(_inspected);
        _inspectIcon.Texture = _icons[item?.Slot ?? _inspected];
        _itemName.Text = item?.Name ?? ItemDatabase.SlotDisplayName(_inspected);
        _itemKind.Text = item == null ? "Empty slot" : $"{ItemDatabase.SlotDisplayName(item.Slot)}    ·    {item.ItemType}    ·    {(_bagIndex < 0 ? "Equipped" : "In bag")}";
        _numbers.Text = _comparison.Text = "";
        if (item == null) return;
        string stats = string.Join("     ",item.Stats.Where(p => p.Key != "AC" && p.Value != 0).Select(p => $"{p.Value:+0;-0} {p.Key}"));
        _numbers.Text = (item.IsWeapon ? $"Damage   {item.WeaponDamage}        Delay   {item.WeaponDelay}" : $"Armor class   {item.Ac}")
            + (stats.Length > 0 ? "\n"+stats : "") + "\n\n" + item.Description;
        if (_bagIndex >= 0 && _character.GetEquippedItem(item.Slot) is { } worn)
        {
            int change = item.IsWeapon ? item.WeaponDamage-worn.WeaponDamage : item.Ac-worn.Ac;
            _comparison.Text = $"Compared with {worn.Name}     {change:+0;-0;0} {(item.IsWeapon ? "damage" : "AC")}";
            _comparison.AddThemeColorOverride("font_color",change < 0 ? UiKit.Bad : UiKit.Good);
        }
    }
}
