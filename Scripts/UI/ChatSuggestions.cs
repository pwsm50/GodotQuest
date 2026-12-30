using CampCheck.Game;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

internal partial class ChatUI
{
    private static readonly string[] Commands = (
        "help ? kill give bot summonmob repop summongroup summonraid testguild invite kick leave groupcreate raidcreate raidinvite raidkick groupleader raiddisband raidloot trade trader bazaar duel follow split inspect friend ignore petition report join list chat tellsound hidecorpses reply r afk anonymous roleplay lfg played surname autorun turnradius surrender pvp consent guild guildlist guildevents dkp guildrank guildcreate guildinvite guildremove guildleave guildpromote guilddemote guildleader guildmotd guildstatus guildwar guildpeace guilddelete raid rs loot lootrules macros macro stopmacro moblog logmob moblogclear clearmoblog logs log " +
        "say s em me emote sh shout ooc auc auction general yell y g gsay group gu guildsay t tell hail h " +
        "newchat renamechat clear ui tar target con consider faction factions assist ass attack autoattack cast doability melody stopsong " +
        "sit stand duck book inventory map bestiary journal lockouts loc location who w time weather random ran roll camp " +
        "1 2 3 4 5 6 7 8 9 10 11 12").Split(' ').Concat(Net.Staff.Commands.Keys.Select(c=>c[1..])).Concat(CampCheck.Game.Social.Emotes.Names).Select(c=>"/"+c).ToArray();
    /// <summary>The player's rank on this server. Nobody else is offered the commands of the staff.</summary>
    internal static Net.StaffRank Staff;
    private static bool Offers(string c)=>!Net.Staff.Commands.TryGetValue(c,out var verb) || Net.Staff.Needs[verb]<=Staff;
    /// <summary>For the help window. Short forms and gestures are left out.</summary>
    internal static IEnumerable<(string Command,string Hint)> CommandList=>Commands
        .Where(c=>char.IsLetter(c[1]) && Offers(c) && CampCheck.Game.Social.Emotes.Find(c[1..])==null && Hint(c)!="")
        .GroupBy(Hint).Select(same=>(string.Join("  ",same),same.Key)).OrderBy(c=>c.Item1);
    // Commands that take a name out of a long list.
    private static readonly (string Command,Func<INameSearch> List)[] Named=[("/give ",()=>ItemSearch.Catalog),("/summonmob ",()=>MobCatalog.Catalog)];
    internal static (string Command,INameSearch List,string Name)? Lookup(string text)
    {
        foreach(var (command,list) in Named)
            if(text.StartsWith(command,StringComparison.OrdinalIgnoreCase)) return (command,list(),text[command.Length..]);
        return null;
    }
    private const int MostItems=200;
    internal Func<IEnumerable<string>>? MacroNames;
    private SuggestionList _suggest=null!;
    internal int SuggestionCount=>_suggest.Count;

    internal static IEnumerable<string> Match(string prefix,IEnumerable<string>? names=null)
    {
        if(!prefix.StartsWith('/')) return [];
        if(Lookup(prefix) is var (command,list,name)) return list.Suggest(name,MostItems).Select(label=>command+label);
        var options=prefix.StartsWith("/macro ",StringComparison.OrdinalIgnoreCase)
            ? (names??[]).Select(n=>"/macro "+n)
            : Commands.Where(Offers);
        return options.Where(c=>c.StartsWith(prefix,StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>What fits a line of a macro. Pauses and timers exist only there, and a macro can't run another.</summary>
    internal static IEnumerable<string> MatchMacro(string prefix)=>!prefix.StartsWith('/') || Lookup(prefix)!=null
        ? Match(prefix)
        : MacroCommands.Where(c=>Offers(c) && c.StartsWith(prefix,StringComparison.OrdinalIgnoreCase));
    private static readonly string[] MacroCommands=[..Commands.Where(c=>c!="/macro"),"/pause","/timer"];

    private void Suggest(string prefix)
    {
        if(_active.Input.HasFocus()) _suggest.Show(Match(prefix,MacroNames?.Invoke()),_active.Input.GetGlobalRect(),above:true);
        else _suggest.Hide();
    }

    internal static string Hint(string cmd)=>cmd switch
    {
        _ when Lookup(cmd) is var (_,list,name)=>list.HintFor(name),
        "/give"=>"debug · item name [count]",
        "/summonmob"=>"debug · any creature by name [count]",
        "/repop"=>"debug · bring back every dead creature of the zone",
        "/time"=>"the hour in Norrath · debug: 9 pm sets it",
        "/weather"=>"the weather here · debug: storm / blizzard / thunderstorm / dust / rain / snow [1-3] / clear / auto",
        "/macro"=>"name · run saved macro",
        "/macros"=>"open editor",
        "/pause"=>"seconds · wait before the next step",
        "/timer"=>"seconds [name] · counts down by itself",
        "/stopmacro"=>"cancel sequence",
        "/kill"=>"debug · defeat targeted mob",
        "/bot"=>"[count] [gear] [level] [classes] · list · hold · hunt · clear",
        "/summongroup"=>"basic / medium / best · level · classes · five test players",
        "/summonraid"=>"small · basic / medium / best · level · you lead 11 or 23 test players",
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
        "/raidloot"=>"free / leader / roundrobin / random / roll 100 / dkp",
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
        "/who" or "/w"=>"friends / gm / lfg / level [to level] / any word",
        "/reports"=>"[number] [dismiss / warn / kick / undo / ban] · suspected cheating, if the host lets you",
        "/autorun"=>"run on by yourself, on or off",
        "/turnradius"=>"1 to 100 · how wide a circle the turn keys make",
        "/pvp"=>"who can attack you",
        "/surrender"=>"give up a duel",
        "/guild"=>"open the guild window",
        "/guildlist"=>"list the members of your guild",
        "/dkp"=>"open your guild's DKP; award opens the window to give it",
        "/guildevents"=>"open the calendar of your guild",
        "/guildrank"=>"name rank · give somebody a rank",
        "/testguild"=>"[name] · give yourself a guild with 23 test players, in a private world",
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
        "/sharetells"=>"pick private tells that the game masters may read · off",
        "/petition"=>"[text] · ask the game masters for help · delete",
        "/report"=>"name what they did · to the game masters, with the last lines of open chat",
        "/petitions"=>"staff · the window of petitions · [number] [take / reply / up / close]",
        "/gmplayers"=>"staff · everybody online and where they are",
        "/find"=>"staff · [name] · where somebody is",
        "/goto"=>"staff · [name] · go to a player, also in another zone",
        "/summon"=>"staff · [name] · bring a player to you",
        "/hideme"=>"staff · nobody sees you, on or off",
        "/gm"=>"staff · on / off · your rank at your name",
        "/warn"=>"staff · name text",
        "/mute" or "/silence"=>"staff · name [30m / 2h / 1d] [reason]",
        "/unmute" or "/unsilence"=>"staff · [name] · may talk again",
        "/freeze"=>"staff · [name] · has to stand still, for half an hour at most",
        "/unfreeze"=>"staff · [name] · may move again",
        "/gmkick"=>"staff · name [reason] · off the server, they can come back",
        "/summoncorpse"=>"staff · [name] · brings a player's corpses to you",
        "/revive"=>"staff · [name] · back to life at their corpse, without a debt",
        "/gmheal"=>"staff · [name] · full health and mana, or yours",
        "/gmhistory"=>"staff · [name] · what the staff has done about somebody",
        "/gmnote"=>"staff · name text · for their history",
        "/suspend"=>"staff · name 12h / 3d [reason] · no login for a while",
        "/unsuspend"=>"staff · name · may log in again",
        "/broadcast"=>"staff · text · to the whole server",
        "/gmkill"=>"staff · end the targeted creature, without loot or experience",
        "/gmzone"=>"staff · zone · go there",
        "/ban"=>"staff · name [reason] · for good",
        "/unban"=>"staff · name",
        "/gmgive"=>"staff · name item [how many] · replace what was lost",
        "/gmfought"=>"staff · name · they took part in the last kill and may loot what is mythical",
        "/gmlog"=>"staff · [lines] · what the staff has done",
        "/release"=>"do not wait for a resurrection",
        _ when char.IsDigit(cmd[1])=>"hotbar slot · with a message: chat channel",
        _ when CampCheck.Game.Social.Emotes.Find(cmd[1..])!=null=>"gesture, at your target",
        _=>""
    };

    private void Complete()
    {
        var edit=_active.Input;
        edit.Text=_suggest.Chosen+" ";
        edit.CaretColumn=edit.Text.Length;
        Suggest(edit.Text);
    }

    private bool SuggestInput(InputEvent e)
    {
        if(!_active.Input.HasFocus()) return false;
        // Enter sends what was typed, or first fills in the highlighted name.
        bool used=_suggest.Input(e,_suggest.Unfinished(_active.Input.Text),out bool chosen);
        if(chosen) Complete();
        return used;
    }
}
