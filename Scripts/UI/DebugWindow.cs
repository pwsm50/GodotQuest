using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Player;
using CampCheck.Shared;
using CampCheck.World;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

internal partial class DebugWindow : CanvasLayer, ILook
{
    private readonly PlayerController _player;
    private readonly Label _status, _state;
    private readonly Button _flight;
    private readonly OptionButton _race, _class, _face;
    private readonly RaceId[] _races = Enum.GetValues<RaceId>();
    private IReadOnlyList<ClassId> _classes = [];
    private IReadOnlyList<int> _faces = [];
    private readonly CharacterDraft _draft;
    private bool _busy;
    private readonly Button _protectPlayer, _protectSpawns, _abilities;
    public event Action<bool>? AllAbilitiesChanged;
    public event Action? PickIcons;
    internal event Action? TuneSkills, Detach;
    internal Button AllAbilitiesForTest => _abilities;

    public void ShowAllAbilities(bool on)
    {
        _abilities.Text = "Use all abilities   ·   " + (on ? "On" : "Off");
        Mark(_abilities, on);
        _allAbilities = on;
    }
    private bool _allAbilities;
    public bool ProtectSpawns => _protectSpawns.ButtonPressed;
    public event Action<bool>? PlayerProtectionChanged;

    public void SetProtection(bool player, bool spawns)
    {
        _protectPlayer.ButtonPressed = player;
        _protectSpawns.ButtonPressed = spawns;
    }
    private readonly List<Button> _actions = [];
    public event Action<NpcDef>? Spawn;
    public event Action<CharacterDraft>? ChangeCharacter;
    public event Action<EqZoneRef>? Travel;
    internal event Action<ItemDef,int>? Give;
    internal event Action<ItemDef>? Look;
    internal event Action<CatalogMob,int>? Summon;
    private const int MostRows=200;
    private Button _giveTab=null!,_give=null!;
    private LineEdit _itemSearch=null!;
    private ItemList _items=null!;
    private SpinBox _amount=null!;
    internal (Button Tab,LineEdit Search,ItemList List,SpinBox Amount,Button Give) ItemsForTest=>(_giveTab,_itemSearch,_items,_amount,_give);

    private Button _summon=null!;
    private LineEdit _mobSearch=null!;
    private ItemList _mobs=null!;
    private SpinBox _mobAmount=null!;
    private Label _mobCount=null!;
    private readonly List<CatalogMob> _foundMobs=[];
    internal string StatusForTest=>_status.Text;
    internal (LineEdit Search,ItemList List,SpinBox Amount,Button Summon) MobsForTest=>(_mobSearch,_mobs,_mobAmount,_summon);

    public DebugWindow(WorldSession world, CharacterDraft draft, List<string> placeholderNames, Func<string,bool,int> placeholders)
    {
        _draft=draft.Clone();
        _player=world.Player!;
        Name="DebugWindow";
        Layer=23;
        var root=Root(this,"DebugRoot");
        var p=Window(root,1760,1290,"DEBUG","Flight, character and world controls","star",
            Hide,out _state,out _);
        var index=EqAssetsIndex.Load(world.AssetsRoot);
        Box(p,38,194,496,756);
        Section(p,"MOVEMENT",64,216,442);
        _flight=Btn(p,"",64,269,442,63,()=>_player.SetDebugMovement(true,!_player.Flying));
        Txt(p,"Speed  (m/s)",64,350,218,60,23,White);
        var speed=At(p,new SpinBox {MinValue=1,MaxValue=150,Step=1,Value=_player.DebugSpeed},295,350,211,60);
        Field(speed.GetLineEdit());
        speed.ValueChanged+=v=>_player.DebugSpeed=(float)v;
        Btn(p,"Detach camera",64,427,442,60,()=>Detach?.Invoke());
        Section(p,"CHARACTER",64,513,442);
        OptionButton Choice(string label,int y)
        {
            Txt(p,label,64,y,116,58,22,White);
            var option=At(p,new Dropdown {FitToLongestItem=false},180,y,326,58);
            Field(option,22);
            return option;
        }
        _race=Choice("Race",565);
        _class=Choice("Class",635);
        _face=Choice("Face",705);
        foreach (var race in _races) _race.AddItem(ClassicCharacterData.GetRace(race).Name);
        _race.Select(Array.IndexOf(_races,draft.Race));
        _race.ItemSelected+=_=>RefreshChoices();
        RefreshChoices();
        Txt(p,"Changes save. Gear and abilities are kept separately for each class.",64,773,446,76,20,Muted,wrap:true);
        _actions.Add(Btn(p,"Apply character",64,863,442,62,Apply,true));

        var variants = new Dictionary<string,List<NpcDef>>(StringComparer.OrdinalIgnoreCase);
        void Add(NpcDef def)
        {
            if (!variants.TryGetValue(def.Name,out var group)) variants.Add(def.Name,group=[]);
            if (!group.Any(x=>x.ModelCode==def.ModelCode)) group.Add(def);
        }
        foreach(var zone in ClassicZoneContentDatabase.Zones.Values)
            foreach(var npc in zone.Npcs.Where(n=>n.IsAttackable)) Add(npc);
        var sizes = ClassicZoneContentDatabase.Zones.Values.SelectMany(z=>z.Npcs).GroupBy(n=>n.ModelCode,StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g=>g.Key,g=>g.GroupBy(n=>n.HeightFeet).MaxBy(s=>s.Count())!.Key,StringComparer.OrdinalIgnoreCase);
        foreach(var model in index.Mobs.Values.Concat(index.Races.Values).DistinctBy(m=>m.FileFull))
        {
            if (!File.Exists(model.FileFull)) continue;
            string label=DebugModelNames.Names.GetValueOrDefault(model.Code,model.Name);
            if (string.IsNullOrWhiteSpace(label) || label.StartsWith("EQ model",StringComparison.OrdinalIgnoreCase)
                || label.Equals(model.Code,StringComparison.OrdinalIgnoreCase)) continue;
            Add(new NpcDef {Name=label, ModelCode=model.Code, Kind=NpcKind.Mob, IsAttackable=true,
                HeightFeet=sizes.TryGetValue(model.Code,out float usual) ? usual : EqRaceHeights.HeightMetersForRace(model.Code,label)/EqRaceHeights.CharacterMetersPerFoot});
        }
        var zones=index.Zones.Values.Where(z=>File.Exists(z.FileFull)).OrderBy(z=>z.Name).ToList();
        var mobNames=variants.Keys.OrderBy(n=>n,StringComparer.OrdinalIgnoreCase).ToList();
        Button Protection(string caption, int x, int width)
        {
            var button = Btn(p, caption + "   ·   Off", x, 965, width, 62, () => {}, size: 22);
            button.ToggleMode = true;
            button.Toggled += on =>
            {
                button.Text = caption + (on ? "   ·   On" : "   ·   Off");
                Mark(button, on);
            };
            return button;
        }
        _protectPlayer = Protection("Unkillable player", 38, 496);
        _protectPlayer.Toggled += on => PlayerProtectionChanged?.Invoke(on);
        _protectSpawns = Protection("Unkillable new spawns", 559, 568);
        Txt(p,"Applies to future spawns only.",1174,965,518,62,21,Muted);
        _abilities = Btn(p, "", 38, 1043, 496, 62, () => AllAbilitiesChanged?.Invoke(!_allAbilities), size: 22);
        ShowAllAbilities(false);
        Btn(p, "Raise or lower skills", 559, 1043, 350, 62, () => TuneSkills?.Invoke(), size: 22);
        Btn(p, "Pick icons", 925, 1043, 202, 62, () => PickIcons?.Invoke(), size: 22);
        Txt(p, "Every class, no level or mana needed.", 1174, 1043, 518, 62, 21, Muted);
        var status=Box(p,38,1124,1684,66);
        _status=Txt(status,"",18,0,1648,66,22,Gold);
        Report($"{zones.Count} zones");
        Control Page()=>At(p,new Control {MouseFilter=Control.MouseFilterEnum.Ignore},0,0,1760,1290);
        Control creatures=Page(),looks=Page();
        BuildMobs(creatures);
        void Browser(Control p,int x,string title,List<string> names,string action,Action<int> select,Action<int>? changed=null,Button? appearances=null,Control? tabs=null)
        {
            Box(p,x,194,568,756);
            if(title.Length>0) Section(p,title,x+22,216,524);
            var search=At(p,new LineEdit {ClearButtonEnabled=true,PlaceholderText="Search by name"},x+22,269,524,64);
            Field(search,22);
            var list=At(p,new ItemList {AllowSearch=false,FocusMode=Control.FocusModeEnum.None},x+22,347,524,426);
            Dress(list);
            bool clearing=false;
            var source=names;
            var filtered=new List<int>();
            Label? summary=null;
            int Selected()=>list.GetSelectedItems() is [var i] && i<filtered.Count ? filtered[i] : -1;
            void Run()
            {
                if (_busy || !Visible) return;
                int i=Selected();
                if(i<0) { Report("Select a name first."); return; }
                search.ReleaseFocus();
                if(!clearing) { select(i); return; }
                string name=source[i];
                int killed=placeholders(name,true);
                Report($"{name}   ·   {killed} placeholders killed   ·   Normal respawn rules apply.");
                Preview();
            }
            void Preview()
            {
                int i=Selected();
                if(!clearing) changed?.Invoke(i);
                else summary!.Text=i<0 ? "No matching spawn groups in this zone" :
                    $"{placeholders(source[i],false)} live placeholders in this zone";
            }
            void Filter(string term)
            {
                term=term.Trim();
                list.Clear();
                filtered.Clear();
                for(int i=0;i<source.Count;i++)
                    if(source[i].Contains(term,StringComparison.OrdinalIgnoreCase))
                    {
                        filtered.Add(i);
                        list.AddItem(source[i]);
                    }
                if(filtered.Count>0) list.Select(0);
                Preview();
            }
            search.TextChanged+=Filter;
            list.ItemSelected+=_=>Preview();
            list.ItemActivated+=_=>{ if(!clearing) Run(); };
            var run=Btn(p,action,x+22,863,524,62,Run,true);
            _actions.Add(run);
            if(appearances!=null && tabs!=null)
            {
                summary=Txt(p,"",x+22,789,524,54,21,Muted);
                summary.Hide();
                var named=Btn(tabs,"Creatures",x+22,204,170,54,()=>{},true,21);
                var spawn=Btn(tabs,"Models",x+200,204,146,54,()=>{},false,21);
                var rare=Btn(tabs,"Placeholders",x+354,204,192,54,()=>{},false,21);
                void Creatures(bool on)
                {
                    creatures.Visible=on;
                    p.Visible=!on;
                    Mark(named,on);
                    if(on) { Mark(spawn,false); Mark(rare,false); }
                }
                void Switch(bool mode)
                {
                    Creatures(false);
                    clearing=mode;
                    Mark(spawn,!mode);
                    Mark(rare,mode);
                    appearances.Visible=!mode;
                    summary.Visible=mode;
                    source=mode ? placeholderNames : names;
                    run.Text=mode ? "Kill all placeholders" : action;
                    search.PlaceholderText=mode ? "Search this zone by mob name" : "Search by name";
                    search.Text="";
                    Filter("");
                }
                Creatures(true);
                named.Pressed+=()=>Creatures(true);
                spawn.Pressed+=()=>Switch(false);
                rare.Pressed+=()=>Switch(true);
                VisibilityChanged+=()=>{ if(Visible && clearing) Preview(); };
            }
            Filter("");
        }
        int variant=0;
        string current="";
        var cycle=Btn(looks,"Next appearance",581,789,524,54,()=>{
            if (_busy || current.Length==0) return;
            var group=variants[current];
            variant=(variant+1)%group.Count;
            Report($"{current}   ·   Appearance {variant+1} of {group.Count}");
        },size:20);
        Browser(looks,559,"",mobNames,"Spawn model",i=>{
            var mob=variants[mobNames[i]][variant];
            Spawn?.Invoke(mob);
        },i=>{
            current=i<0 ? "" : mobNames[i];
            variant=0;
            cycle.Disabled=i<0 || variants[current].Count<=1;
        },cycle,p);
        Control travel=Page(),items=Page(),effects=Page();
        Browser(travel,1152,"",zones.Select(z=>z.Name).ToList(),"Teleport",i=>Travel?.Invoke(zones[i]));
        Txt(travel,"First visit prepares the zone locally.",1174,789,518,54,21,Muted);
        BuildItems(items);
        BuildEffects(effects);
        var travelTab=Btn(p,"Teleport",1174,204,164,54,()=>{},true,21);
        _giveTab=Btn(p,"Give items",1346,204,172,54,()=>{},false,21);
        _effectTab=Btn(p,"Effects",1526,204,172,54,()=>{},false,21);
        (Button Tab,Control Page)[] pages=[(travelTab,travel),(_giveTab,items),(_effectTab,effects)];
        void Switch(Control shown)
        {
            foreach(var (tab,page) in pages)
            {
                Mark(tab,page==shown);
                page.Visible=page==shown;
            }
            if(shown==items && _items.ItemCount==0) FindItems("");
            if(shown==effects && _effects.ItemCount==0) FindEffects();
        }
        foreach(var (tab,page) in pages) tab.Pressed+=()=>Switch(page);
        Switch(travel);
    }

    private readonly List<ItemDef> _found=[];
    private Label _itemCount=null!;

    private void BuildItems(Control p)
    {
        Box(p,1152,194,568,756);
        _itemSearch=At(p,new LineEdit {ClearButtonEnabled=true,PlaceholderText="Search every item by name"},1174,269,524,64);
        Field(_itemSearch,22);
        _itemSearch.TextChanged+=FindItems;
        _items=At(p,new ItemList {AllowSearch=false,FocusMode=Control.FocusModeEnum.None},1174,347,524,426);
        Dress(_items);
        _items.ItemActivated+=_=>GiveSelected();
        _items.ItemClicked+=(row,_,button)=>{ if(button==(long)MouseButton.Right && row<_found.Count) Look?.Invoke(_found[(int)row]); };
        _itemCount=Txt(p,"",1174,789,290,54,21,Muted);
        Txt(p,"Amount",1464,789,86,54,21,White);
        _amount=At(p,new SpinBox {MinValue=1,MaxValue=ItemSearch.MaxCount,Step=1,Value=1},1554,787,144,58);
        Field(_amount.GetLineEdit(),22);
        _give=Btn(p,"Give item",1174,863,524,62,GiveSelected,true);
        _actions.Add(_give);
    }

    private void FindItems(string term)
    {
        // A list of every item would be slow to fill, and nobody reads that far.
        var found=ItemSearch.Catalog.Find(term,MostRows,out int total);
        _items.Clear();
        _found.Clear();
        foreach(var entry in found)
        {
            _found.Add(entry.Item);
            int row=_items.AddItem(entry.Label);
            _items.SetItemTooltip(row,$"{entry.Item.ItemType}\n{entry.Item.Description}".Trim());
        }
        if(found.Count>0) _items.Select(0);
        _items.GetVScrollBar().Value=0;
        _itemCount.Text=total>found.Count ? $"First {found.Count} of {total:N0}" : $"{total:N0} items";
    }

    private void GiveSelected()
    {
        if(_busy || !Visible) return;
        if(_items.GetSelectedItems() is not [var row] || row>=_found.Count) { Report("Select an item first."); return; }
        _itemSearch.ReleaseFocus();
        // A typed amount counts even if Enter was not pressed.
        _amount.Apply();
        _amount.GetLineEdit().ReleaseFocus();
        Give?.Invoke(_found[row],(int)_amount.Value);
    }

    private void BuildMobs(Control p)
    {
        Box(p,559,194,568,756);
        _mobSearch=At(p,new LineEdit {ClearButtonEnabled=true,PlaceholderText="Search every creature by name or zone"},581,269,524,64);
        Field(_mobSearch,22);
        _mobSearch.TextChanged+=FindMobs;
        _mobs=At(p,new ItemList {AllowSearch=false,FocusMode=Control.FocusModeEnum.None},581,347,524,426);
        Dress(_mobs);
        _mobs.ItemActivated+=_=>SummonSelected();
        _mobCount=Txt(p,"",581,789,290,54,21,Muted);
        Txt(p,"Amount",871,789,86,54,21,White);
        _mobAmount=At(p,new SpinBox {MinValue=1,MaxValue=MobCatalog.MaxCount,Step=1,Value=1},961,787,144,58);
        Field(_mobAmount.GetLineEdit(),22);
        _summon=Btn(p,"Summon ahead",581,863,524,62,SummonSelected,true);
        _actions.Add(_summon);
        VisibilityChanged+=()=>{ if(Visible && _mobs.ItemCount==0) FindMobs(_mobSearch.Text); };
    }

    private void FindMobs(string term)
    {
        var found=MobCatalog.Catalog.Find(term,MostRows,out int total);
        _mobs.Clear();
        _foundMobs.Clear();
        foreach(var entry in found)
        {
            var mob=entry.Item;
            _foundMobs.Add(mob);
            int row=_mobs.AddItem($"{mob.Name}   ·   {mob.Levels}   ·   {mob.ZoneName}");
            _mobs.SetItemTooltip(row,$"{mob.Name}\nLevel {mob.Levels}   ·   {mob.ZoneName}\n{(mob.Kind==NpcKind.QuestNpc ? "Quest character" : mob.Kind==NpcKind.Npc ? "Townsperson" : mob.Kind.ToString())}");
        }
        if(found.Count>0) _mobs.Select(0);
        _mobs.GetVScrollBar().Value=0;
        _mobCount.Text=total>found.Count ? $"First {found.Count} of {total:N0}" : total==1 ? "1 creature" : $"{total:N0} creatures";
    }

    private void SummonSelected()
    {
        if(_busy || !Visible) return;
        if(_mobs.GetSelectedItems() is not [var row] || row>=_foundMobs.Count) { Report("Select a creature first."); return; }
        _mobSearch.ReleaseFocus();
        // A typed amount counts even if Enter was not pressed.
        _mobAmount.Apply();
        _mobAmount.GetLineEdit().ReleaseFocus();
        Summon?.Invoke(_foundMobs[row],(int)_mobAmount.Value);
    }

    private static void Dress(ItemList list)
    {
        list.AddThemeStyleboxOverride("panel",Style("090b10","2e2a22"));
        list.AddThemeStyleboxOverride("selected",Highlight());
        list.AddThemeColorOverride("font_color",new Color(White));
        list.AddThemeColorOverride("font_selected_color",new Color(Gold));
        list.AddThemeFontSizeOverride("font_size",22);
        list.AddThemeConstantOverride("v_separation",10);
    }

    private void RefreshChoices()
    {
        var cls=_class.Selected>=0 ? _classes[_class.Selected] : _draft.Class;
        int face=_face.Selected>=0 ? _faces[_face.Selected] : _draft.FaceIndex;
        var race=_races[_race.Selected];
        _classes=ClassicCharacterData.GetPlayableClasses(race);
        _faces=CharacterCreationRules.GetFaces(race,_draft.Gender);
        _class.Clear();
        _face.Clear();
        foreach(var c in _classes) _class.AddItem(ClassicCharacterData.GetClass(c).Name);
        foreach(var f in _faces) _face.AddItem($"Preset {f+1}");
        _class.Select(Math.Max(0,_classes.ToList().IndexOf(cls)));
        _face.Select(Math.Max(0,_faces.ToList().IndexOf(face)));
    }

    private void Apply()
    {
        if (_busy) return;
        var next=_draft.Clone();
        next.Race=_races[_race.Selected];
        next.Class=_classes[_class.Selected];
        next.FaceIndex=_faces[_face.Selected];
        var allowed=CharacterCreationRules.GetAvailableDeities(next.Race,next.Class);
        if(!allowed.Contains(next.Deity)) next.Deity=allowed.FirstOrDefault();
        if(CharacterCreationRules.Validate(next).FirstOrDefault() is {} error) { Report(error); return; }
        ChangeCharacter?.Invoke(next);
    }

    public void Report(string text,bool busy=false)
    {
        _status.Text=text;
        _busy=busy;
        foreach(var button in _actions) button.Disabled=busy;
    }

    public override void _Process(double delta)
    {
        if(!Visible) return;
        var title=_player.Flying ? "Fly   ·   On" : "Fly   ·   Off";
        if (_flight.Text==title) return;
        _flight.Text=title;
        Mark(_flight,_player.Flying);
        _state.Text=_player.Flying ? "Flight · No collision" : "Ground movement";
    }
}
