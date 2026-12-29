using CampCheck.Game;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

internal partial class ChatUI
{
    private static readonly string[] Commands = (
        "help ? kill give bot summonmob repop summongroup summonraid invite kick leave groupcreate raidcreate raidinvite raidkick groupleader raiddisband raidloot trade trader bazaar duel follow split inspect friend ignore join list chat tellsound hidecorpses reply r afk anonymous roleplay lfg played surname autorun turnradius surrender pvp consent guild guildlist guildevents guildrank guildcreate guildinvite guildremove guildleave guildpromote guilddemote guildleader guildmotd guildstatus guildwar guildpeace guilddelete raid rs loot lootrules macros macro stopmacro moblog logmob moblogclear clearmoblog logs log " +
        "say s em me emote sh shout ooc auc auction general yell y g gsay group gu guildsay t tell hail h " +
        "newchat renamechat clear ui tar target con consider faction factions assist ass attack autoattack cast doability melody stopsong " +
        "sit stand duck book inventory map bestiary journal lockouts loc location who w time weather random ran roll camp " +
        "1 2 3 4 5 6 7 8 9 10 11 12").Split(' ').Concat(CampCheck.Game.Social.Emotes.Names).Select(c=>"/"+c).ToArray();
    /// <summary>For the help window. Short forms and gestures are left out.</summary>
    internal static IEnumerable<(string Command,string Hint)> CommandList=>Commands
        .Where(c=>char.IsLetter(c[1]) && CampCheck.Game.Social.Emotes.Find(c[1..])==null && Hint(c)!="")
        .GroupBy(Hint).Select(same=>(string.Join("  ",same),same.Key)).OrderBy(c=>c.Item1);
    // Commands that take a name out of a long list.
    private static readonly (string Command,Func<INameSearch> List)[] Named=[("/give ",()=>ItemSearch.Catalog),("/summonmob ",()=>MobCatalog.Catalog)];
    private static (string Command,INameSearch List,string Name)? Lookup(string text)
    {
        foreach(var (command,list) in Named)
            if(text.StartsWith(command,StringComparison.OrdinalIgnoreCase)) return (command,list(),text[command.Length..]);
        return null;
    }
    private const int MostItems=200;
    internal Func<IEnumerable<string>>? MacroNames;
    private readonly List<string> _matches=new();
    private readonly List<Label> _rows=new();
    private Panel _suggest=null!;
    private int _selected,_first;
    internal int SuggestionCount=>_matches.Count;

    private void MakeSuggestions()
    {
        _suggest=Box(_root,0,0,360,224,"0d1018fc","856b39",11);
        _suggest.ZIndex=50;
        for(int i=0;i<7;i++)
        {
            var row=Txt(_suggest,"",9,6+i*28,340,28,14,White);
            row.ClipText=true;
            _rows.Add(row);
        }
        _suggest.Hide();
    }

    internal static IEnumerable<string> Match(string prefix,IEnumerable<string>? names=null)
    {
        if(!prefix.StartsWith('/')) return [];
        if(Lookup(prefix) is var (command,list,name)) return list.Suggest(name,MostItems).Select(label=>command+label);
        var options=prefix.StartsWith("/macro ",StringComparison.OrdinalIgnoreCase)
            ? (names??[]).Select(n=>"/macro "+n)
            : Commands.AsEnumerable();
        return options.Where(c=>c.StartsWith(prefix,StringComparison.OrdinalIgnoreCase));
    }

    private void Suggest(string prefix)
    {
        _matches.Clear();
        _selected=_first=0;
        if(_active.Input.HasFocus()) _matches.AddRange(Match(prefix,MacroNames?.Invoke()));
        PaintSuggestions();
    }

    private static string Hint(string cmd)=>cmd switch
    {
        _ when Lookup(cmd) is var (_,list,name)=>list.HintFor(name),
        "/give"=>"debug · item name [count]",
        "/summonmob"=>"debug · any creature by name [count]",
        "/repop"=>"debug · bring back every dead creature of the zone",
        "/time"=>"the hour in Norrath · debug: 9 pm sets it",
        "/weather"=>"the weather here · debug: rain / snow / clear / auto [1-3]",
        "/macro"=>"name · run saved macro",
        "/macros"=>"open editor",
        "/stopmacro"=>"cancel sequence",
        "/kill"=>"debug · defeat targeted mob",
        "/bot"=>"[count] [gear] [level] [classes] · list · hold · hunt · clear",
        "/summongroup"=>"basic / medium / best · level · classes · five test players",
        "/summonraid"=>"small / large / full · basic / medium / best · level · 11, 23, 47 or 71 test players",
        "/leave"=>"leave group or raid · number or name of a channel",
        "/join"=>"name[:password] · open or enter a chat channel",
        "/list"=>"your channels · [number] who is there",
        "/chat"=>"invite / password / kick / owner · channel name",
        "/tellsound"=>"on / off · a sound for each tell",
        "/hidecorpses"=>"all / allbutgroup / looted / none",
        "/moblog" or "/logmob"=>"[note] · report target",
        "/moblogclear" or "/clearmoblog"=>"archive reports",
        "/cast" or "/doability"=>"name or slot · use a spell or ability",
        "/tar" or "/target"=>"name · or self",
        "/attack"=>"on / off · auto-attack",
        "/pet"=>"attack / back off / follow / guard / sit",
        "/tell" or "/t"=>"name message · invite please",
        "/help"=>"first steps, keys and commands",
        "/invite"=>"[name] · to your group",
        "/kick"=>"[name] · out of your group",
        "/groupcreate"=>"start a group",
        "/groupleader"=>"[name] · hand the group over",
        "/raidcreate"=>"start a raid",
        "/raidinvite"=>"[name] · to your raid",
        "/raidkick"=>"[name] · out of your raid",
        "/raiddisband"=>"end the raid",
        "/raidloot"=>"free / leader / roundrobin / random / roll 100",
        "/loot"=>"loot that waits for you",
        "/lootrules"=>"what to do with each item by itself",
        "/logs"=>"where reports and chat logs are",
        "/say" or "/s"=>"message · to those nearby · %t is your target",
        "/em" or "/me" or "/emote"=>"what you do · to those nearby",
        "/shout" or "/sh"=>"message · to everybody in the zone",
        "/ooc"=>"message · out of character",
        "/auction" or "/auc"=>"message · for buying and selling",
        "/gsay" or "/g" or "/group"=>"message · to your group",
        "/gu" or "/guildsay"=>"message · to your guild",
        "/hail" or "/h"=>"greet your target",
        "/renamechat"=>"name · of this chat window",
        "/ui"=>"use the interface of another character",
        "/clear"=>"empty this chat window",
        "/con" or "/consider"=>"how your target regards you and how strong it is",
        "/faction"=>"[name] · how others regard you",
        "/factions"=>"the window of all your standings",
        "/assist" or "/ass"=>"target what your target fights",
        "/melody"=>"play your Melody, on or off · bards",
        "/stopsong"=>"end your song",
        "/sit" or "/stand" or "/duck"=>"change your posture",
        "/book"=>"spell book",
        "/inventory"=>"character sheet and bags",
        "/map"=>"map of the zone",
        "/bestiary"=>"[name] · every creature, or your target",
        "/journal"=>"quests",
        "/lockouts"=>"when you may fight raid bosses in private again",
        "/skills"=>"your skills",
        "/language"=>"[name] · which language you speak",
        "/loc" or "/location"=>"where you stand",
        "/newchat"=>"[window name], such as Combat, Talk or System",
        "/random" or "/roll"=>"[min] [max]",
        "/camp"=>"return to roster",
        "/corpse"=>"find or drag your corpse, or a friend's",
        "/consent"=>"name · may drag your corpses",
        "/trade"=>"trade with the targeted player, or give things to a creature",
        "/trader"=>"sell from your trader's satchels in the Bazaar",
        "/bazaar"=>"search what players sell in the Bazaar",
        "/duel"=>"challenge the targeted player",
        "/shield"=>"warriors take blows for the targeted player",
        "/follow"=>"run after the targeted player, again to stop",
        "/split"=>"platinum gold silver copper · share with your group",
        "/inspect"=>"look at the targeted player's gear · on / off",
        "/friend"=>"[name] · add, remove or list friends",
        "/ignore"=>"[name] · hear nothing from somebody, again to undo",
        "/reply" or "/r"=>"message · to whoever sent you the last tell",
        "/afk"=>"[message] · tells are answered by themselves",
        "/anonymous"=>"/who shows only your name",
        "/roleplay"=>"/who shows only your name and guild",
        "/lfg"=>"look for a group, on or off",
        "/played"=>"how long you have played",
        "/surname"=>"name · once, from level 20",
        "/yell" or "/y"=>"call for help to everybody nearby",
        "/general"=>"message · to everybody in the zone",
        "/who" or "/w"=>"friends / lfg / level [to level] / any word",
        "/reports"=>"[number] [dismiss / warn / kick / undo / ban] · suspected cheating, if the host lets you",
        "/autorun"=>"run on by yourself, on or off",
        "/turnradius"=>"1 to 100 · how wide a circle the turn keys make",
        "/pvp"=>"who can attack you",
        "/surrender"=>"give up a duel",
        "/guild"=>"open the guild window",
        "/guildlist"=>"list the members of your guild",
        "/guildevents"=>"open the calendar of your guild",
        "/guildrank"=>"name rank · give somebody a rank",
        "/guildcreate"=>"name · found a guild",
        "/guildinvite"=>"[name] · invite a player",
        "/guildremove"=>"[name] · take somebody out",
        "/guildleave"=>"leave your guild",
        "/guildpromote"=>"[name] · one rank up",
        "/guilddemote"=>"[name] · one rank down",
        "/guildleader"=>"[name] · hand the guild over",
        "/guildmotd"=>"[text] · message of the day",
        "/guildstatus"=>"[name] · which guild they are in",
        "/guildwar"=>"days guild · war with another guild, if both leaders say so",
        "/guildpeace"=>"guild · end a war, or turn one down",
        "/guilddelete"=>"name · end your guild",
        "/release"=>"do not wait for a resurrection",
        _ when char.IsDigit(cmd[1])=>"hotbar slot · with a message: chat channel",
        _ when CampCheck.Game.Social.Emotes.Find(cmd[1..])!=null=>"gesture, at your target",
        _=>""
    };

    private void PaintSuggestions()
    {
        if(_matches.Count==0 || !_active.Input.HasFocus()) { _suggest.Hide(); return; }
        int count=Math.Min(_rows.Count,_matches.Count);
        _first=Math.Clamp(_first,_selected-count+1,_selected);
        _first=Math.Clamp(_first,0,_matches.Count-count);
        var rect=_active.Input.GetGlobalRect();
        _suggest.Size=new(Math.Min(370,_root.Size.X),12+count*28);
        _suggest.Position=new Vector2(rect.Position.X,rect.Position.Y>_suggest.Size.Y+5
            ? rect.Position.Y-_suggest.Size.Y-5 : rect.End.Y+5).Clamp(Vector2.Zero,(_root.Size-_suggest.Size).Max(Vector2.Zero));
        for(int i=0;i<_rows.Count;i++)
        {
            var row=_rows[i];
            row.Visible=i<count;
            if(!row.Visible) continue;
            bool active=_first+i==_selected;
            string c=_matches[_first+i];
            // The rows are narrow, so a list of names leaves out the command.
            row.Text=(active?"  ›  ":"     ")+(Lookup(c)?.Name ?? c)+"     "+Hint(c);
            row.AddThemeColorOverride("font_color",new Color(active ? Gold : White));
            row.AddThemeStyleboxOverride("normal",Style(active?"30291f":"00000000","00000000",6,0));
        }
        _suggest.Show();
    }

    private void Complete()
    {
        var edit=_active.Input;
        edit.Text=_matches[_selected]+" ";
        edit.CaretColumn=edit.Text.Length;
        Suggest(edit.Text);
    }

    private bool SuggestInput(InputEvent e)
    {
        if(!_suggest.Visible || !_active.Input.HasFocus()) return false;
        int change=0;
        if(e is InputEventKey {Pressed:true} k)
        {
            if(k.Keycode==Key.Tab) { Complete(); return true; }
            // Enter takes the name that was typed, or first fills in the highlighted one.
            string text=_active.Input.Text;
            if(k.Keycode is Key.Enter or Key.KpEnter && Lookup(text) is var (_,list,name) && (_selected>0 || !list.CanResolve(name))) { Complete(); return true; }
            change=k.Keycode switch { Key.Down=>1,Key.Up=>-1,Key.Pagedown=>7,Key.Pageup=>-7,_=>0 };
        }
        if(e is InputEventMouseButton {Pressed:true} m && _suggest.GetGlobalRect().HasPoint(m.Position))
        {
            if(m.ButtonIndex==MouseButton.Left)
            {
                _selected=Math.Clamp(_first+(int)((m.Position.Y-_suggest.Position.Y-6)/28),0,_matches.Count-1);
                Complete();
                return true;
            }
            change=m.ButtonIndex switch { MouseButton.WheelUp=>-1,MouseButton.WheelDown=>1,_=>0 };
        }
        if(change==0) return false;
        _selected=Math.Clamp(_selected+change,0,_matches.Count-1);
        PaintSuggestions();
        return true;
    }
}
