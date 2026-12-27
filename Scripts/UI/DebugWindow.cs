using CampCheck.Game.Characters;
using CampCheck.Game.Content;
using CampCheck.Player;
using CampCheck.Shared;
using CampCheck.World;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

internal partial class DebugWindow : CanvasLayer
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

    public DebugWindow(WorldSession world, CharacterDraft draft, List<string> placeholderNames, Func<string,bool,int> placeholders)
    {
        _draft=draft.Clone();
        _player=world.Player!;
        Name="DebugWindow";
        Layer=23;
        var root=Root(this,"DebugRoot");
        var p=Window(root,1760,1290,"DEBUG","Flight, character and world controls","star",
            Hide,out _state,out _,"F8   ·   Show or hide this window","Escape   ·   Debug mode");
        var index=EqAssetsIndex.Load(world.AssetsRoot);
        Box(p,38,194,496,756);
        Section(p,"MOVEMENT",64,216,442);
        _flight=Btn(p,"",64,269,442,63,()=>_player.SetDebugMovement(true,!_player.Flying));
        Txt(p,"Speed  (m/s)",64,350,218,60,23,White);
        var speed=At(p,new SpinBox {MinValue=1,MaxValue=150,Step=1,Value=_player.DebugSpeed},295,350,211,60);
        Field(speed.GetLineEdit());
        speed.ValueChanged+=v=>_player.DebugSpeed=(float)v;
        Txt(p,"Space rises    ·    Shift descends",64,419,448,38,21,Muted);
        Txt(p,"Double-tap Space to fly or fall",64,457,448,38,21,Muted);
        Section(p,"CHARACTER",64,513,442);
        OptionButton Choice(string label,int y)
        {
            Txt(p,label,64,y,116,58,22,White);
            var option=At(p,new OptionButton {FitToLongestItem=false,FocusMode=Control.FocusModeEnum.None},180,y,326,58);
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
        Btn(p, "Pick icons", 559, 1043, 568, 62, () => PickIcons?.Invoke(), size: 22);
        Txt(p, "Every class, no level or mana needed.", 1174, 1043, 518, 62, 21, Muted);
        var status=Box(p,38,1124,1684,66);
        _status=Txt(status,"",18,0,1648,66,22,Gold);
        Report($"{mobNames.Count} mob names    ·    {zones.Count} zones    ·    Choose a name or search.");
        void Browser(int x,string title,List<string> names,string action,Action<int> select,Action<int>? changed=null,Button? appearances=null)
        {
            Box(p,x,194,568,756);
            if(appearances==null) Section(p,title,x+22,216,524);
            var search=At(p,new LineEdit {ClearButtonEnabled=true,PlaceholderText="Search by name"},x+22,269,524,64);
            Field(search,22);
            var list=At(p,new ItemList {AllowSearch=false,FocusMode=Control.FocusModeEnum.None},x+22,347,524,426);
            list.AddThemeStyleboxOverride("panel",Style("090b10","2e2a22"));
            list.AddThemeStyleboxOverride("selected",Highlight());
            list.AddThemeColorOverride("font_color",new Color(White));
            list.AddThemeColorOverride("font_selected_color",new Color(Gold));
            list.AddThemeFontSizeOverride("font_size",22);
            list.AddThemeConstantOverride("v_separation",10);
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
            if(appearances!=null)
            {
                summary=Txt(p,"",x+22,789,524,54,21,Muted);
                summary.Hide();
                var spawn=Btn(p,"Spawn mob",x+22,204,240,54,()=>{},true,21);
                var rare=Btn(p,"Placeholders",x+272,204,274,54,()=>{},false,21);
                void Switch(bool mode)
                {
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
                spawn.Pressed+=()=>Switch(false);
                rare.Pressed+=()=>Switch(true);
                VisibilityChanged+=()=>{ if(Visible && clearing) Preview(); };
            }
            Filter("");
        }
        int variant=0;
        string current="";
        var cycle=Btn(p,"Next appearance",581,789,524,54,()=>{
            if (_busy || current.Length==0) return;
            var group=variants[current];
            variant=(variant+1)%group.Count;
            Report($"{current}   ·   Appearance {variant+1} of {group.Count}");
        },size:20);
        Browser(559,"SPAWN MOB",mobNames,"Spawn ahead",i=>{
            var mob=variants[mobNames[i]][variant];
            Spawn?.Invoke(mob);
        },i=>{
            current=i<0 ? "" : mobNames[i];
            variant=0;
            cycle.Disabled=i<0 || variants[current].Count<=1;
        },cycle);
        Txt(p,"First visit prepares the zone locally.",1174,789,518,54,21,Muted);
        Browser(1152,"TELEPORT",zones.Select(z=>z.Name).ToList(),"Teleport",i=>Travel?.Invoke(zones[i]));
    }

    private void RefreshChoices()
    {
        var cls=_class.Selected>=0 ? _classes[_class.Selected] : _draft.Class;
        int face=_face.Selected>=0 ? _faces[_face.Selected] : _draft.FaceIndex;
        var race=_races[_race.Selected];
        _classes=CharacterCreationRules.GetAvailableClasses(race);
        _faces=CharacterCreationRules.GetFaces(race);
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
