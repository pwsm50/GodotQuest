using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.UI;
using Godot;

namespace CampCheck;

public partial class GameplaySession
{
    internal ChatUI Chat { get; private set; } = null!;
    internal MacroBook Macros { get; } = new();
    internal MacroWindow MacroEditor { get; private set; } = null!;
    private ChatLog _logs = null!;
    private string? _chatId;
    private readonly Queue<string> _pendingChat = new();

    private void InitializeChat()
    {
        AddChild(Chat);
        Chat.Submitted += ChatInput;
        AddChild(MacroEditor);
        Macros.Command+=line=>ChatInput(line);
        Macros.Message+=message=>Say(ChatKind.System,message);
        ActionBar.Macros=Macros;
        Macros.Changed+=ActionBar.RefreshMacros;
        Chat.MacroNames=()=>Macros.Items.Select(m=>m.Name);
        InitializeRooms();
    }

    internal void BindChat(string id, string? testFolder = null)
    {
        if (testFolder != null) _logs=new ChatLog(testFolder);
        _chatId=id;
        Macros.Load(Path.Combine(_logs.Root,"macros",id+".json"));
        Chat.LoadLayout(Path.Combine(_logs.Root,"layout",id+".json"));
        Say(ChatKind.System,$"{Character.Name} entered {_world.Meta.ZoneName}. /help lists commands. {(Online==null ? "Social chat is local." : "You are on "+Online.Server.Name+".")}");
    }

    private void Say(ChatKind kind, string text)
    {
        if (Chat == null || string.IsNullOrWhiteSpace(text)) return;
        var now=DateTimeOffset.Now;
        Chat.Write(kind,text,now);
        if (_chatId == null && _pendingChat.Count >= 100) return;
        _pendingChat.Enqueue($"[{now:O}] [{Character.Name}] [{_world.ZoneCode}] [{kind}] {ItemLinks.Plain(text)}");
        if (_chatId == null) return;
        try
        {
            while (_pendingChat.TryPeek(out var entry))
            {
                _logs.Append(_chatId,entry);
                _pendingChat.Dequeue();
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            Chat.Write(ChatKind.System,"Chat log write failed: "+e.Message,now);
        }
    }

    private static float[] XYZ(Vector3 p) => [p.X,p.Y,p.Z];
    private float[]? Loc(Vector3 p) => _world.ZoneCode=="gfaydark" ? [-p.X/.3048f,p.Z/.3048f,p.Y/.3048f] : null;

    private void ReportTarget(string note)
    {
        if (Target is not { } n) { Say(ChatKind.Reports,"Select a mob or NPC first."); return; }
        var pos=new Vector3(n.WorldX,n.WorldY,n.WorldZ);
        var player=_world.Player;
        var here=player?.GlobalPosition ?? Vector3.Zero;
        var camera=_world.CameraRig.Camera;
        var d=n.Def;
        var floor=_world.ClosestFloor(pos.X,pos.Z,pos.Y,80,float.NaN);
        _combatMobs.TryGetValue(n.Id,out var mob);
        var snapshot = new
        {
            Version=1, Utc=DateTimeOffset.UtcNow, Note=note, Zone=_world.ZoneCode, _world.Meta.ZoneName,
            n.Name, PointId=n.Id, d.SourcePoint, NpcType=d.OccupantType!=0 ? d.OccupantType : d.SourceType,
            Definition=d, Group=d.Choices, d.LegacyType, EpicPool=OS.GetEnvironment("CAMP_CHECK_EPIC_SPAWNS")=="1",
            n.IsAlive,n.CurrentHp,n.MaxHp,n.RespawnTimer,
            WorldXYZ=XYZ(pos), LocYXZ=Loc(pos), n.Yaw, n.OffsetX,n.OffsetZ,
            FloorY=floor, AboveFloor=pos.Y-floor, HomeX=n.OriginX+d.OffsetX,HomeZ=n.OriginZ+d.OffsetZ,
            n.PathIndex,n.PathDirection,n.WaitTimer,Route=n.Route,
            Combat=mob, Model=Actors.DescribeActor(n.Id), Distance=pos.DistanceTo(here),
            LineOfSight=HasLineOfSight(n,here),
            Observer=new { Id=_chatId,Character.Name,Character.RaceName,Character.ClassName,Character.Level,
                Character.Hp,Character.Mana,WorldXYZ=XYZ(here),LocYXZ=Loc(here),FacingYaw=player?.FacingYaw,
                Combat.IsAutoAttacking, Casting=Combat.ActiveCast?.Name },
            Camera=new { WorldXYZ=XYZ(camera.GlobalPosition),Direction=XYZ(-camera.GlobalBasis.Z),camera.Fov,
                OnScreen=camera.IsPositionInFrustum(pos),Fps=Engine.GetFramesPerSecond() },
            Nearby=Content.Npcs.Where(a=>a!=n && a.IsAlive).OrderBy(a=>System.Numerics.Vector3.DistanceSquared(a.WorldPosition,n.WorldPosition))
                .Take(8).Select(a=>new {a.Id,a.Name,a.WorldX,a.WorldY,a.WorldZ,a.Def.RoamPathId})
        };
        _logs.Report(snapshot);
        Say(ChatKind.Reports,"Logged "+n.Name+(note.Length>0 ? " — "+note : "")+". /logs shows the folder.");
    }

    private void FindChatTarget(string name)
    {
        if (name.Length==0) { Say(ChatKind.System,"Usage: /target name"); return; }
        if (name.Equals("self",StringComparison.OrdinalIgnoreCase) || name.Equals(Character.Name,StringComparison.OrdinalIgnoreCase))
        { SelectTarget(null,self:true); return; }
        name=name.Replace('_',' ');
        var position=_world.Player?.GlobalPosition ?? Vector3.Zero;
        var match=Content.Npcs.Concat(_bots.Select(b=>b.Actor)).Concat(_peers.Values.Select(p=>p.Actor)).Where(n=>n.IsAlive && !n.Unseen && n.Name.Contains(name,StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(n=>n.Name.Equals(name,StringComparison.OrdinalIgnoreCase))
            .ThenBy(n=>position.DistanceSquaredTo(new Vector3(n.WorldX,n.WorldY,n.WorldZ))).FirstOrDefault();
        if (match!=null) SelectTarget(match);
        else Say(ChatKind.System,"No matching target found.");
    }

    /// <summary>The Turn Radius slider of the Controls tab, for a macro on a hotbar.</summary>
    private void TurnRadiusCommand(string arg)
    {
        const int min=Player.PlayerController.MinTurnRadius, max=Player.PlayerController.MaxTurnRadius;
        if (arg.Length>0)
        {
            if (!int.TryParse(arg,out int wanted) || wanted is <min or >max) { Say(ChatKind.System,$"Usage: /turnradius {min} to {max}"); return; }
            Settings.TurnRadius=wanted;
            Settings.Save();
            if (_world.Player is {} player) player.TurnRadius=wanted;
        }
        Say(ChatKind.System,$"Turn radius: {Player.PlayerController.TurnRadiusText(Settings.TurnRadius)}");
    }

    internal void ChatInput(string line, ChatKind channel = ChatKind.Say)
    {
        string[] parts=line.Split(' ',2,StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length==0) return;
        bool slash=line.StartsWith('/');
        string cmd=slash ? parts[0].ToLowerInvariant() : "";
        string arg=slash ? parts.ElementAtOrDefault(1)?.Trim() ?? "" : line;
        // As in EverQuest, a number with words after it talks in that channel. Alone it is a slot of the hotbar.
        if (slash && arg.Length>0 && int.TryParse(cmd.AsSpan(1),out int room) && room is >=0 and <=Game.Social.ChatRooms.Most)
        { TalkInRoom(room,arg.Replace("%t",Target?.Name ?? "nobody",StringComparison.OrdinalIgnoreCase)); return; }
        if (slash && int.TryParse(cmd.AsSpan(1),out int key) && key is >=1 and <=12)
        { arg=key.ToString(); cmd="/cast"; }
        string targetName=Target?.Name ?? (TargetingSelf ? Character.Name : "your target");
        void Info(string message) => Say(ChatKind.System,message);
        void Social(ChatKind kind)
        {
            if (arg.Length==0) { Info("Enter a message after the command."); return; }
            var message=arg.Replace("%t",targetName,StringComparison.OrdinalIgnoreCase);
            if (kind==ChatKind.Tell && !message.Contains(' ')) { Info("Usage: /tell name message"); return; }
            if (Online!=null && TalkOnline(kind,message)) { }
            else Say(kind,kind==ChatKind.Emote ? $"{Character.Name} {message}" :
                kind==ChatKind.Say ? Spoken(kind, SpeakerName, message, InTongue(Spoken(kind).Language)) : $"[local] {Character.Name}  {message}");
            if (kind==ChatKind.Tell) AnswerTell(message);
            if (kind==ChatKind.Say) SayNearQuests(message);
            if (kind==ChatKind.Say && Target!=null && !SpeakToTarget(message) && message.StartsWith("hail",StringComparison.OrdinalIgnoreCase))
                TryTalkToTarget(said:true);
        }
        try
        {
            switch (cmd)
            {
                case "": Social(channel); break;
                case "/s": case "/say": Social(ChatKind.Say); break;
                case "/em": case "/me": case "/emote": Social(ChatKind.Emote); break;
                case "/sh": case "/shout": Social(ChatKind.Shout); break;
                case "/ooc": Social(ChatKind.Ooc); break;
                case "/auc": case "/auction": Social(ChatKind.Auction); break;
                case "/general": case "/gen": case "/zone": Social(ChatKind.General); break;
                case "/yell": case "/y": Yell(); break;
                case "/afk": case "/lfg": case "/anon": case "/anonymous": case "/role": case "/roleplay": MarkCommand(cmd,arg); break;
                case "/surname": case "/lastname": SurnameCommand(arg); break;
                case "/played": PlayedCommand(); break;
                case "/g": case "/gsay": case "/group": Social(ChatKind.Group); break;
                case "/gu": case "/guildsay": Social(ChatKind.Guild); break;
                case "/t": case "/tell": Social(ChatKind.Tell); break;
                case "/hail": case "/h": arg="Hail, "+targetName; Social(ChatKind.Say); break;
                case "/moblog": case "/logmob": ReportTarget(arg); break;
                case "/moblogclear": case "/clearmoblog":
                    if (arg.Length!=0) { Info("Use /moblogclear alone to archive the active reports."); break; }
                    var archived=_logs.Archive();
                    Say(ChatKind.Reports,archived==null ? "No active mob reports." : "Archived mob reports to "+archived);
                    break;
                case "/logs": case "/log":
                    Info("Chat logging is always on. "+(_chatId==null ? "No roster character." : _logs.CharacterFile(_chatId)));
                    Info("Mob reports: "+_logs.Reports); break;
                case "/newchat": Chat.NewWindow(arg); break;
                case "/kill":
                    if(!Escape.DebugEnabled) Info("Enable Debug Mode in the Escape menu to use /kill.");
                    else if(arg.Length!=0) Info("Usage: /kill with a mob targeted.");
                    else if(!Character.IsAlive) Info("You must be alive to use /kill.");
                    else if(Target is not {IsAlive:true} victim || !_combatMobs.TryGetValue(victim.Id,out var enemy) ||
                            !enemy.IsAlive || !enemy.IsAttackable) Info("Target a living, attackable mob first.");
                    else Combat.DebugKill(enemy);
                    break;
                case "/give": GiveCommand(arg); break;
                case "/summonmob": SummonCommand(arg); break;
                case "/bot": BotCommand(arg); break;
                case "/summongroup": SummonParty(false,arg); break;
                case "/summonraid": SummonParty(true,arg); break;
                case "/invite": case "/kick": case "/raidinvite": case "/raidkick": case "/groupleader":
                case "/groupcreate": case "/raidcreate": case "/raiddisband": case "/raidloot": case "/leave" when arg.Length==0:
                    PartyCommand(cmd,arg); break;
                case "/trade": if(!TradeWith(Target)) Info("Target another player to trade with them."); break;
                case "/trader": OpenBazaar(selling:true); break;
                case "/bazaar": OpenBazaar(selling:false); break;
                case "/duel": DuelWith(Target); break;
                case "/follow": case "/fol": FollowCommand(); break;
                case "/split": SplitCommand(arg); break;
                case "/inspect": case "/toggleinspect": InspectCommand(cmd,arg); break;
                case "/join": case "/leavechannel": case "/list": case "/chat": RoomCommand(cmd,arg); break;
                case "/leave" when arg.Length>0: RoomCommand("/leavechannel",arg); break;
                case "/tellsound": TellSoundCommand(arg); break;
                case "/hidecorpses": case "/hidecorpse": HideCorpsesCommand(arg); break;
                case "/friend": case "/friends": FriendCommand(arg); break;
                case "/ignore": IgnoreCommand(arg); break;
                case "/r": case "/reply":
                    if (_toldBy=="") { Info("Nobody has sent you a tell yet."); break; }
                    arg=arg.Length==0 ? "" : _toldBy+" "+arg; Social(ChatKind.Tell); break;
                case "/autorun": if(_world.Player is {} runner) { runner.Autorun=!runner.Autorun; StopFollowing(); } break;
                case "/turnradius": TurnRadiusCommand(arg); break;
                case "/pvp": TellKillingRules(); break;
                case "/surrender": if(Combat.Foe==null) Info("You are not in a duel."); else YieldDuel(); break;
                case "/guild": case "/guildcreate": case "/guildinvite": case "/guildremove": case "/guildleave": case "/guildpromote":
                case "/guilddemote": case "/guildleader": case "/guildmotd": case "/guilddelete": case "/guildstatus":
                case "/guildlist": case "/guildrank": case "/guildevents":
                    GuildCommand(cmd,arg); break;
                case "/raid": case "/rs": Social(ChatKind.Raid); break;
                case "/loot": LootPanel.Open(); break;
                case "/lootrules": LootPanel.Open(true); break;
                case "/macros": MacroEditor.Toggle(); break;
                case "/macro":
                    if(arg.Length==0) MacroEditor.Toggle();
                    else if(Character.IsAlive) Macros.Start(arg);
                    break;
                case "/stopmacro": Macros.Stop(); Info("Macro stopped."); break;
                case "/renamechat": if (arg.Length>0) Chat.Rename(arg); break;
                case "/clear": Chat.ClearView(); break;
                case "/tar": case "/target": FindChatTarget(arg); break;
                case "/con": case "/consider":
                    if (Target is {} n)
                    {
                        int diff=n.Def.Level-Character.Level;
                        Info(Consider(n));
                        Info($"{n.Name} · Level {n.Def.Level} · {(diff==0?"Even match":diff>0?$"{diff} levels higher":$"{-diff} levels lower")}");
                    }
                    else Info(TargetingSelf ? $"{Character.Name} · Level {Character.Level}" : "Select a target first.");
                    break;
                case "/faction": case "/factions": FactionCommand(arg); break;
                case "/assist": case "/ass":
                    if (TargetingSelf && Combat.Mobs.FirstOrDefault(m=>m.Aggroed && m.IsAlive && m.Holder==null && !m.AggroPet) is {} attacker)
                        SelectTarget(Content.FindNpc(attacker.DefId));
                    else if (Target!=null && _combatMobs.TryGetValue(Target.Id,out var enemy) && enemy.Aggroed && !enemy.AggroPet)
                    {
                        if (_bots.FirstOrDefault(b=>b.Engine==enemy.Holder) is {} fighter) SelectTarget(fighter.Actor);
                        else SelectTarget(null,self:true);
                    }
                    else Info("No available assist target.");
                    break;
                case "/pet": PetOrders(arg); break;
                case "/attack": case "/autoattack":
                    if (arg.Length>0 && arg.ToLowerInvariant() is not ("on" or "off")) Info("Usage: /attack [on|off]");
                    else if (arg.Length==0 || Combat.IsAutoAttacking!=arg.Equals("on",StringComparison.OrdinalIgnoreCase)) ToggleAutoAttack();
                    break;
                case "/cast": case "/doability":
                    var slots=ActionBar.Snapshot().FirstOrDefault()?.Slots;
                    var id=int.TryParse(arg,out int slot) && slot>0 && slots!=null && slot<=slots.Length ? slots[slot-1] :
                        AbilityDatabase.For(Character).FirstOrDefault(a=>Character.KnowsAbility(a.Id) && a.Name.Equals(arg,StringComparison.OrdinalIgnoreCase))?.Id;
                    if (string.IsNullOrEmpty(id)) Info("Use /cast with a first-bar slot number or learned ability name.");
                    else if (ActionBarUI.ItemOn(id) is {} item) Sheet.UseFromBar(item.Id);
                    else if (ActionBarUI.OrderOn(id) is {} order) Combat.OrderPet(order.Order);
                    else Combat.TryUseAbility(id);
                    break;
                case "/melody": Combat.ToggleMelody(); break;
                case "/stopsong": Combat.StopSong(); break;
                case "/corpse": CorpseCommand(); break;
                case "/consent": Consent(arg); break;
                case "/release": Release(); break;
                case "/sit": if (_world.Player?.IsSitting==false) ToggleSit(); break;
                case "/stand": if (_world.Player?.IsSitting==true || Combat.IsLying) ToggleSit(); break;
                case "/duck": ToggleCrouch(); break;
                case "/book": SpellBook.Toggle(); break;
                case "/camp": Escape.CampToRoster(); break;
                case "/inventory": Sheet.Toggle(); break;
                case "/map": _world.Hud.ToggleWorldMap(); break;
                case "/journal": Journal.Toggle(); break;
                case "/skills": Skills.Toggle(); break;
                case "/language": case "/lang": case "/languages": ChooseLanguage(arg); break;
                case "/aa": case "/alternateadv": Alternate.Toggle(); break;
                case "/flags": ShowFlags(arg); break;
                case "/boats": ListBoats(); break;
                case "/loc": case "/location":
                    var pos=_world.Player?.GlobalPosition ?? Vector3.Zero;
                    Info(_world.Meta.ZoneName+" · "+(Loc(pos) is {} loc ? $"Y X Z  {loc[0]:F1}, {loc[1]:F1}, {loc[2]:F1}" : $"World XYZ  {pos.X:F1}, {pos.Y:F1}, {pos.Z:F1}"));
                    break;
                case "/who" or "/w" when Online!=null: WhoCommand(arg); break;
                case "/who": case "/w": Info(WhoLine(LookNow(),_world.ZoneCode)+" (local)"); break;
                case "/time": TimeCommand(arg); break;
                case "/weather": WeatherCommand(arg); break;
                case "/random": case "/ran": case "/roll":
                    var bounds=arg.Split(' ',StringSplitOptions.RemoveEmptyEntries);
                    int min=0,max=100;
                    if (bounds.Length>2 || (bounds.Length==2 && !int.TryParse(bounds[0],out min)) ||
                        (bounds.Length>0 && !int.TryParse(bounds[^1],out max)) || min>max)
                    { Info("Usage: /random [minimum] [maximum]"); break; }
                    Info($"{Character.Name} rolled {Random.Shared.NextInt64(min,(long)max+1)} ({min}–{max}).");
                    break;
                case "/help": case "/?":
                    Info("/macros opens the editor · /macro name · /stopmacro · /1 through /12 cast first-bar abilities");
                    Info("/moblog [note] · /moblogclear archives reports · /logs shows files");
                    Info("/kill · Debug Mode only · defeat your targeted mob with normal kill rewards");
                    Info("/give item name [count] · Debug Mode only · puts any item in your inventory");
                    Info("/summonmob name [count] · Debug Mode only · brings up any creature of any zone, as it is in the wild");
                    Info("/time 9 pm · /weather rain, snow, clear or auto [1-3] · Debug Mode only · sets the hour or the weather");
                    Info("/bot [count] [gear] [level] [classes] · /bot list · /bot hold · /bot hunt · /bot clear · /bot group Kessa Orlen");
                    Info("/summongroup · /summonraid [basic, medium or best] [level] · test players with one free spot · /tell Kessa invite please asks to join");
                    Info("/invite · /kick · /leave · /raidinvite · /raidkick · /groupleader · /raidloot · /raiddisband · /trade · /duel · /surrender · /consent");
                    Info("/follow · /split platinum gold silver copper · /inspect · /friend [name] · /ignore [name] · /who [friends or a word] · /reply · /autorun");
                    Info("/afk [message] · /lfg · /anonymous · /roleplay · /surname name · /played · /yell calls for help nearby · /who lfg, 10 20 or a word");
                    Info("/join name[:password] opens or enters a channel · /1 message talks there · /list · /leave 1 · /chat invite, password, kick, owner · Alt-click links an item");
                    Info("/tellsound on, off · /hidecorpses all, allbutgroup, looted, none");
                    Info("Gestures such as /wave, /bow, /cheer, /laugh and /dance, at your target if you have one. Type / to see them all");
                    Info("/guild opens your guild · /guildlist · /guildevents · /guildrank name rank · /guildcreate · /guildinvite · /guildremove · /guildleave · /guildpromote · /guilddemote · /guildleader · /guildmotd · /guildstatus · /guilddelete · on a server");
                    Info("/newchat [name] · /renamechat name · /clear view · Right-click for filters");
                    Info("/say /em /shout /ooc /auction /general /g /gu /tell · %t inserts target");
                    Info("/pet attack, back off, follow, guard, sit, taunt, hold, feign, health, target, leader or get lost");
                    Info("/tar /con /assist /hail /attack /cast /doability /melody /stopsong /sit /stand /duck");
                    Info("/faction lists your standings · /faction Guards of Qeynos looks one up");
                    Info("/loc /who /time /random /book /inventory /skills /language /journal /aa /map /camp"); break;
                default: if (Emote(cmd[1..])) break; Info("Unknown command. Type /help for commands."); break;
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Text.Json.JsonException or NotSupportedException)
        { Info("Log operation failed: "+ex.Message); }
    }
}
