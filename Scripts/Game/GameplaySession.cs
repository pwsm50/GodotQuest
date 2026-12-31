using System.Text;
using CampCheck.Diagnostics;
using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Player;
using CampCheck.Shared;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck;

/// <summary>
/// Connects the classic character, zone population, combat engine and every gameplay overlay into one
/// playable session. Created by WorldSession only when a character draft exists (benchmark mode and
/// the legacy self-test session stay camera/player only).
/// </summary>
public partial class GameplaySession : Node
{
    private readonly Node _host;
    private readonly WorldSession _world;
    internal WorldSession World => _world;
    private readonly CmdLineOptions _opts;
    private readonly CharacterDraft _draft;
    private readonly StartLocationDef _start;
    private readonly bool _startFallback;
    private readonly string _zoneNotice;
    private Vector3 _spawnPosition;
    /// <summary>Where the player stood when this began. The scene cannot be asked from another thread.</summary>
    private Vector3 _from;
    private readonly Dictionary<string, CombatMob> _combatMobs = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<int, SpawnedNpc> _candidateToNpc = new();
    private readonly Dictionary<string, int> _npcToCandidateId = new(StringComparer.OrdinalIgnoreCase);

    private const float AggroVerticalMeters = 2.5f;
    /// <summary>Between EverQuest's coordinates and this zone's. Null when the zone has no regions map.</summary>
    private EqZoneMapper? _mapper;

    private bool _initialized;
    private int _nextMobId = 1;
    private float _reviveTimer;
    private float _hudTimer;
    private readonly CampCheck.World.GhostLook _ghost = new();
    internal bool? GhostWetForTest { get; set; }
    private double _lastCombatAnim;
    private string _lastZoneMsg = "";

    public CharacterState Character { get; private set; } = null!;
    public ContentRuntime Content { get; private set; } = null!;
    public CombatFeedback Feedback { get; private set; } = null!;
    public ContentWorldRenderer Actors { get; private set; } = null!;
    public CombatEngine Combat { get; private set; } = null!;
    public PlayerEquipmentVisuals Equipment { get; private set; } = null!;
    public GameSettings Settings { get; private set; } = null!;
    public EscapeMenuUI Escape { get; private set; } = null!;
    public CharacterSheetUI Sheet { get; private set; } = null!;
    public ActionBarUI ActionBar { get; private set; } = null!;
    public DialogOverlay Dialog { get; private set; } = null!;
    public QuestJournalUI Journal { get; private set; } = null!;
    internal AlternateWindow Alternate { get; private set; } = null!;
    internal LootLedger Loot {get;private set;}=null!;
    internal LootWindow LootPanel {get;private set;}=null!;
    public SpellVendorUI Vendor { get; private set; } = null!;
    public SpellBookUI SpellBook { get; private set; } = null!;
    public UiEditController UiEdit { get; private set; } = null!;
    public double ActorSyncMs { get; private set; }
    public PerformanceTelemetry Telemetry { get; } = new();
    public SpawnedNpc? Target { get; private set; }
    public bool TargetingSelf { get; private set; }
    public string ZoneContentSummary { get; private set; } = "";
    public bool IsReviving => _reviveTimer > 0f;
    public bool IsModalOpen => UiEdit.IsEditing || Escape.IsOpen || Sheet.IsOpen || Book.IsOpen || Journal.IsOpen || Vendor.IsOpen || Dialog.IsShowing || _world.Hud.WorldMapVisible;

    private SpellBookUI Book => SpellBook;


    /// <summary>Questions that only come up online, or never on a server, are not in the scene then, so nothing else frees them.</summary>
    public override void _Notification(int what)
    {
        if (what != NotificationPredelete) return;
        foreach (var prompt in new[] { SpellPrompt, DuelPrompt, Invitation, GuildPrompt, RaisePrompt })
            if (IsInstanceValid(prompt) && prompt.GetParent() == null) prompt.Free();
    }

    public GameplaySession(Node host, WorldSession world, CmdLineOptions opts, CharacterDraft draft,
        StartLocationDef start, bool startFallback, string zoneNotice)
    {
        Name = "GameplaySession";
        _host = host;
        _world = world;
        _opts = opts;
        _draft = draft;
        _start = start;
        _startFallback = startFallback;
        _zoneNotice = zoneNotice ?? "";
        _spawnPosition = world.PlayerSpawn;
        _from = world.Player?.GlobalPosition ?? world.PlayerSpawn;
    }

    /// <summary>The player arrives somewhere else than this session was made for.</summary>
    internal void ComeFrom()
    {
        _spawnPosition = _world.PlayerSpawn;
        _from = _world.Player?.GlobalPosition ?? _spawnPosition;
        Combat.SetPlayerPosition(_from.X, _from.Y, _from.Z);
    }

    /// <summary>
    /// The first half of the start: loads and builds everything without touching the scene, and has to run on
    /// another thread than the main one, while the world may already be on screen. <see cref="Attach"/> does the rest.
    /// </summary>
    /// <param name="save">Who will be restored afterwards. What they carry is drawn ahead.</param>
    internal void Prepare(CharacterSave? save = null)
    {
        if (_initialized) return;
        _initialized = true;

        // ----- Character, auto-granted level 1 kit, starter gear and combat skills.
        Character = new CharacterState(_draft) { LearnsByDoing = !Training.FullKits };
        ProgressionHelper.LearnAutoAbilities(Character);
        StartingGear.Dress(Character);
        if (Character.LearnsByDoing) BeginLearning();
        else SkillDatabase.SetAllSkillsToCap(Character);

        Pace.Share("population", () => { PopulateZone(new CombatEngine(Character, 20261221) { NeedsReagents = true }); return true; });
        MakeOverlays(save);
    }

    /// <summary>The zone's creatures and their places in combat. A server needs nothing more.</summary>
    private void PopulateZone(CombatEngine combat)
    {
        ZoneContentDef? zoneDef = ClassicZoneContentDatabase.GetZone(_world.ZoneCode);
        ZoneContentDef def = ZonePopulation.Merge(_world.ZoneCode, _world.Meta.ZoneName, zoneDef);
        if (_world.Gate is { } gate) KeepBosses(def, gate);
        bool populated = _world.ZoneCode != "gfaydark" && def.Npcs.Any(n => n.Point != null);
        float ox = _world.Meta.Focus.X;
        float oz = _world.Meta.Focus.Z;
        var focus = new Vector3(ox, _world.Meta.Focus.Y, oz);
        string placementNote;
        _mapper = _world.Places;
        if (_mapper != null)
        {
            int placed = ZoneEqPlacement.Apply(def, _mapper, focus, out int unresolved);
            placementNote = $"eqPlaced={placed} fallbackOffsets={unresolved}";
            GD.Print($"EverQuest: EQ placement for {_world.ZoneCode} via {Path.GetFileName(_mapper.SourcePath)}: {placed} spawn/hall entries converted, {unresolved} kept at fallback offsets.");
        }
        else
        {
            placementNote = "eqRegions=missing";
            GD.Print($"EverQuest: no regions map for {_world.ZoneCode}; spawns use approximate offsets.");
        }
        ZoneContentSummary = $"zone={def.ZoneCode} npcs={def.Npcs.Count} mobs={def.Npcs.FindAll(n => n.IsAttackable).Count} " +
                             $"quests={def.Quests.Count} roam={def.RoamPaths.Count}" +
                             (placementNote.Length > 0 ? $" {placementNote}" : "");
        // Resolve saved occupants before building combat records and rendering any models.
        if (IsServer) _initialWorld = ReadWorld(_serverFolder!);
        else if ((def.ZoneCode == "gfaydark" || populated) && !_opts.SelfTest && !_opts.SkipMenu && !_opts.Benchmark)
            _initialWorld = ReadWorld(WorldSave.DirectoryPath);
        int? SavedType(string id) => _initialWorld != null && _initialWorld.Actors.TryGetValue(id, out var state)
            ? state.OccupantType : null;
        Factions = new FactionBook(Character, () => _draft, () => SeenRace);
        Content = new ContentRuntime(def, ox, oz, GroundHeight, _world.Meta.Focus.Y,
            epic: OS.GetEnvironment("CAMP_CHECK_EPIC_SPAWNS") == "1", savedType: SavedType,
            probe: new WorldProbe((x, z, y, reach) => _world.ClosestFloor(x, z, y, reach, float.NaN),
                (x, z) => _world.OpenGround(x, z, hills: true),
                p => _world.Water?.Contains(new Vector3(p.X, p.Y, p.Z)) == true,
                (p, way) => Blocked(new Vector3(p.X, p.Y, p.Z), new Vector3(way.X, way.Y, way.Z))) 
            {
                Ground = (x, z) => _world.OpenGround(x, z),
                Steep = _world.ClosestSlope,
                GroundOver = _world.GroundOver,
                Routes = _world.Routes,
                Way = (from, to, fish) => ZonePaths.IsOff ? null : _world.Paths?.Patrol(from, to, fish),
                OutOfTrunk = at => _world.OutOfTrunk(new Vector3(at.X, at.Y, at.Z)) is var beside ? new(beside.X, beside.Y, beside.Z) : at,
                InTrunk = at => _world.IsInTrunk(new Vector3(at.X, at.Y, at.Z)),
            },
            // Each player's own game knows who dislikes them. To the server everyone is a stranger.
            regard: IsServer ? null : def => Factions.Regard(def),
            saved: id => populated && _initialWorld is { } old && old.PopulationRevision >= ZonePopulation.Revision ? old.Actors.GetValueOrDefault(id) : null,
            copy: _world.Gate);

        Combat = combat;
        Combat.SetPlayerPosition(_from.X, _from.Y, _from.Z);
        _candidateToNpc.Clear();
        _npcToCandidateId.Clear();
        _combatMobs.Clear();
        foreach (var npc in Content.Npcs) RegisterActor(npc);
        Content.OccupantChanged += RefreshOccupant;
        Content.Vanished += OnVanished;
    }

    private void MakeOverlays(CharacterSave? save)
    {
        Actors = new ContentWorldRenderer(Content, _world.TakeModels(), _world.AssetsRoot) { Water = _world.Water, Sea = () => _world.Sea, DeckLift = LiftOnDeck, Surfaces = () => _world.Zone?.Walls,
            Sunlight = () => _world.Sun, Lamps = () => LightShadows.Casting, Walls = () => _world.Zone?.Culling,
            Ground = (x, z, y) => _world.ClosestFloor(x, z, y, ContentWorldRenderer.LegReachMeters, float.NaN) };
        // By far the most work, and nothing below needs it.
        var bodies = EngineWork.Run(() => Pace.Share("bodies", () => { Actors.SpawnAll(); return true; }));
        Content.PlayerName = Character.Name;
        Content.Followed += OnFollowed;

        // ----- UI overlays (children of this node so a zone change frees them together).
        Settings = GameSettings.Mine;
        Escape = new EscapeMenuUI(Character, Settings);
        Sheet = new CharacterSheetUI(Character, _world.AssetsRoot);
        ActionBar = new ActionBarUI(Character, Combat);
        Dialog = new DialogOverlay(Content);
        Journal = new QuestJournalUI(Content,Character);
        Vendor = new SpellVendorUI(Character, Combat);
        SpellBook = new SpellBookUI(Character);
        UiEdit = new UiEditController();
        Escape.DiagnosticsReportProvider = BuildDiagnosticsReport;
        _logs = new ChatLog(UserFolder.File("logs"));
        Escape.Chat = Chat = new ChatUI();
        MacroEditor = new MacroWindow(Macros, Character, () => _sure);
        Loot = new LootLedger(Character,Combat,Content.Zone.ZoneCode);
        LootPanel = new LootWindow(Loot);
        Alternate = new AlternateWindow(Character, () => Escape.DebugEnabled);
        MakeGuildWindow();
        MakeAwards();
        MakeSocial();
        Bank = new BankWindow(Sheet, () => Combat.CoinsCopper);
        Keys = new KeyringWindow(Sheet, Character, () => QuestRecord.Memory.Keys);
        Skills = new SkillsWindow(Character, () => Combat.CoinsCopper);
        PetItems = new UI.PetInventoryWindow(Sheet, () => Combat.Pet, GiveToPet);
        LoadFerries();
        LoadDoors();
        LoadQuests();
        if (save != null)
        {
            foreach (string id in save.Gear.Values.Concat(save.Pack?.AllIds() ?? []).Concat(save.Bag).Distinct())
                if (GameIcons.Item(id) is { } icon) Folio.Picture(icon);
            foreach (string id in save.Abilities.Keys)
                if (GameIcons.Spell(id) is { } icon) Folio.Picture(icon);
            if (save.DebugEnabled) MakeDebugTools();
        }
        bodies.GetAwaiter().GetResult();
        LoadDragons();
    }

    /// <summary>
    /// The second half of <see cref="Initialize"/>, in parts, so that a frame can be drawn between them. Each part names
    /// what it added.
    /// </summary>
    internal IEnumerable<string> Attach()
    {
        MobCatalog.Here = _world.ZoneCode;
        _world.WorldRoot.AddChild(Actors);
        PlaceEgg();
        WireCopies();
        yield return "creatures";
        foreach (var _ in Actors.AttachAll(_from, WindowsLater ? NearCreatures : float.MaxValue)) yield return "creatures";

        // ----- Player look: weapon mesh and armor tint from the equipped starter set.
        if (_world.Player != null)
        {
            // Character select has already dressed the player. The starter set would show for a moment.
            Equipment = _world.Equipment ?? new PlayerEquipmentVisuals(_world.Player, _world.AssetsRoot);
            // A new character stood there without a helmet, and maybe in gear that was only shown.
            if (_world.Equipment == null || Equipment.Bareheaded)
            {
                Equipment.Bareheaded = false;
                Equipment.Refresh(Character);
            }
            Character.EquipmentChanged += () => { Equipment.Refresh(Character); Actors.InvalidateMarker(); };
        }

        yield return "gear";
        AddWindow(Escape);
        yield return "menu";
        AddWindow(Sheet);
        yield return "sheet";
        AddChild(ActionBar);
        yield return "action bar";
        InitializeChat();
        yield return "chat";
        InitializeParties();
        yield return "groups";
        AddChild(LootPanel);
        AddGiving();
        LootPanel.Away = corpse => (_world.Player?.GlobalPosition ?? Vector3.Zero).DistanceTo(new(corpse.X, corpse.Y, corpse.Z));
        LootPanel.MarkedBody = () => Actors.MarkedCorpse;
        LootPanel.MarkBody = Actors.MarkCorpse;
        yield return "loot";
        WireDeath();
        Loot.Created+=Actors.ShowCorpse;
        Loot.Collected+=Actors.RemoveCorpse;
        WireBodies();
        Loot.Message+=text=>Say(ChatKind.Loot,text);
        Loot.Changed+=()=>{
            WorldChanged?.Invoke();
            Sheet.UpdateBag();
            if(LootPanel.Visible) LootPanel.RefreshList();
        };
        Content.NpcKilled+=(npc,_)=>{
            NoteWait(npc.Def.NpcTypeId);
            if(ArenaFight.Escapes(npc)) { Actors.FlyAway(npc); SayFarewell(npc); }
            if(!npc.KillCredited) { Actors.ShowUnclaimedCorpse(npc); return; }
            Factions.Kill(npc.Def.FactionGroup);
            NoteDragon(npc);
            if(npc.LootIsOthers) { Actors.ShowUnclaimedCorpse(npc); return; }
            Loot.Kill(npc);
            LootPanel.OpenForKill();
        };
        SetupCrafting();
        AddWindow(Alternate);
        AddWindow(GuildPanel);
        AddWindow(Awards);
        AddSocial();
        SetupGathering();
        WireClassSkills();
        Sheet.OpenLoot+=()=>LootPanel.Open();
        Sheet.InventoryChanged+=()=>{
            if(Vendor.IsOpen) Vendor.Refresh();
            WorldChanged?.Invoke();
        };
        Sheet.Notice+=text=>ShowMessage(text);
        WireDropping();
        bool hudVisible = true, barVisible = true, covered = false;
        void UpdateOverlays()
        {
            bool hide = Escape.Visible;
            if (hide == covered) return;
            covered = hide;
            if (hide)
            {
                hudVisible = _world.Hud.Visible;
                barVisible = ActionBar.Visible;
            }
            _world.Hud.Visible = !hide && hudVisible;
            ActionBar.Visible = !hide && barVisible;
            Chat.Visible = !hide;
            Actors.ShowNames = !hide;
        }
        Escape.VisibilityChanged += UpdateOverlays;
        Sheet.Coins = () => Combat.CoinsCopper;
        Sheet.OpenBook += () => SpellBook.Open();
        _world.Hud.Songs.Bind(Character, Combat, SpellBook);
        _world.Hud.Songs.Changed += () => WorldChanged?.Invoke();
        Sheet.OpenJournal += () => Journal.Open();
        AddWindow(SpellBook);
        yield return "spell book";
        AddChild(Dialog);
        AddWindow(Journal);
        yield return "journal";
        AddWindow(Vendor);
        AddChild(UiEdit);
        yield return "vendor";

        Feedback = new CombatFeedback(_world,this);
        AddChild(Feedback);
        AddChild(Sounds = new CombatSounds(_world, this));
        AddChild(new Missiles(_world, this));
        yield return "sounds";
        WireEvents();
        WireTracking();
        yield return "events";
        RegisterEditablePanels();
        _world.Hud.EnableWindowHandles();
        _world.Hud.Cast.Bind(Combat, () => UiEdit.IsEditing);
        _world.Hud.LevelUp.Bind(Character, () => UiEdit.IsEditing);
        AddWindow(PetItems);
        _world.Hud.Pet.ItemsAsked += PetItems.Toggle;
        _world.Hud.Pet.Ordered += order => Combat.OrderPet(order);
        _world.Hud.Options.Pressed += () =>
        {
            if (UiEdit.IsEditing || Escape.IsOpen) return;
            // An item on the pointer goes back first, as with the Escape key.
            Sheet.PutBack();
            Escape.Open();
        };
        _world.Hud.PetPicked += () => { if (Combat.Pet is { } pet && BodyOf(pet) is { } body) SelectTarget(body); };
        _world.Hud.ExtendedTargetSelected += id =>
        {
            if (Content.FindNpc(id) is { IsAlive:true } npc) SelectTarget(npc);
        };

        yield return "windows";

        // ----- Initial HUD state and graphics settings.
        _world.Hud.SetCharacter(Character, _world.AssetsRoot);
        _world.Hud.SetLocation(_world.Meta.ZoneName, _start.CityName, _startFallback ? "start zone not converted" : _start.GuildHallName);
        string notice = _zoneNotice;
        if (_startFallback)
            notice = $"Start zone {_start.ZoneName} ({_start.ZoneCode}) is not converted; spawned in {_world.Meta.ZoneName}. Bake {_start.ZoneCode} with the converter to start there.";
        _world.Hud.SetZoneNotice(notice);
        yield return "player frame";
        Escape.RefreshDebugLabels();
        // The zone before this one may still be on its way out.
        if (_followsSettings != null) Settings.Changed -= _followsSettings;
        Settings.Changed += _followsSettings = ApplySettings;
        TreeExiting += () => { Settings.Changed -= ApplySettings; KeepView(); };
        Settings.Apply();
        ApplySettings();
        RefreshHudNow();

        if (_world.Player != null) _world.Player.InputEnabled = true;
        GD.Print($"CAMP_CHECK_GAMEPLAY_READY name={Character.Name} race={Character.Race} class={Character.Class} level={Character.Level} " +
                 $"zone={_world.ZoneCode} content=[{ZoneContentSummary}] abilities={Character.KnownAbilityIds.Count} gear={Character.EquippedItemIds.Count} " +
                 $"startFallback={_startFallback} guildHall=\"{_start.GuildHallName}\"");
        if (_startFallback)
            GD.PushWarning("EverQuest: " + notice);
        ShowMessage($"Welcome to {_world.Meta.ZoneName}, {Character.Name}.");
    }

    private float GroundHeight(float x, float z, float hintY)
    {
        if (float.IsFinite(hintY) && _world.OldZoneAt(new Vector3(x, 0, z)) == "gfaydark")
            return _world.ClosestFloor(x, z, hintY, hintY > 14f ? 2.5f : 10f);
        float fallback = _world.Meta.Focus.Y;
        if (!_world.Map.Contains(x, z)) return fallback;
        if (!float.IsNaN(hintY))
        {
            // A building's own floor first. The wider search takes the highest surface, often the storey above.
            float close = _world.ClosestFloor(x, z, hintY, 1.2f, float.NaN);
            return float.IsNaN(close) ? _world.SampleFloorNear(x, z, hintY, 10f, 8f, fallback) : close;
        }
        return _world.Map.SampleHeight(x, z, fallback);
    }

    internal bool HasLineOfSight(SpawnedNpc npc, Vector3 playerPosition)
    {
        if (!IsInsideTree() || _world == null) return true;
        try
        {
            float height = EqModelSizes.Height(npc.Def.ModelCode, npc.Def.HeightFeet);
            Vector3 from = new(npc.WorldX, npc.WorldY + MathF.Min(1.4f, MathF.Max(0.5f, height * 0.65f)), npc.WorldZ);
            Vector3 to = new(playerPosition.X, playerPosition.Y + 1.0f, playerPosition.Z);
            if (from.DistanceSquaredTo(to) < 1e-4f) return true;
            if (_world.IsShell) return !_world.Solid(from, to);
            PhysicsDirectSpaceState3D space = _world.WorldRoot.GetWorld3D().DirectSpaceState;
            using PhysicsRayQueryParameters3D query = PhysicsRayQueryParameters3D.Create(from, to, 1);
            query.CollideWithAreas = false;
            query.CollideWithBodies = true;
            Godot.Collections.Dictionary hit = space.IntersectRay(query);
            return hit.Count == 0;
        }
        catch
        {
            return true;
        }
    }

    /// <summary>Whether a spell gets from a spot to a creature or a foe. It is enough that some part of the body shows.</summary>
    internal bool HasClearPath(Vector3 from, CombatMob mob)
    {
        var npc = Content.FindNpc(mob.DefId);
        return npc != null ? HasClearPath(from, new(npc.WorldX, npc.WorldY, npc.WorldZ), MathF.Max(.5f, EqModelSizes.Height(npc.Def.ModelCode, npc.Def.HeightFeet)))
            : HasClearPath(from, new(mob.X, mob.Y, mob.Z), PersonMeters);
    }

    private const float PersonMeters = 1.8f;

    private bool HasClearPath(Vector3 from, Vector3 at, float height)
    {
        if (!IsInsideTree() || _world == null) return true;
        return IsOpenLine(from + Vector3.Up * EyeMeters, at, height, 1);
    }

    private const float EyeMeters = 1.5f;

    private bool IsOpenLine(Vector3 eyes, Vector3 at, float height, uint walls)
    {
        if (eyes.DistanceSquaredTo(at) < 1f) return true;
        var space = _world.IsShell ? null : _world.WorldRoot.GetWorld3D().DirectSpaceState;
        foreach (float part in (ReadOnlySpan<float>)[.6f, .95f, .2f])
        {
            if (space == null)
            {
                if (!_world.Solid(eyes, at + Vector3.Up * height * part)) return true;
                continue;
            }
            using var query = PhysicsRayQueryParameters3D.Create(eyes, at + Vector3.Up * height * part, walls);
            if (space.IntersectRay(query).Count == 0) return true;
        }
        return false;
    }

    private void WireEvents()
    {
        Character.LeveledUp += OnLeveledUp;
        Character.LevelChanged += OnLevelChanged;
        Expansions.Changed += OnExpansionsChanged;
        TreeExiting += () => Expansions.Changed -= OnExpansionsChanged;

        Escape.ResumeRequested += () => RefreshHudNow();
        Escape.SettingsChanged += () => RefreshHudNow();
        Escape.DebugModeChanged += SetDebugMode;
        Escape.WhyNoDebug = () => Online is { MayDebug: false } ? "The host of this server has not given you the debug tools." : null;
        Escape.DebugRefused += why => ShowMessage(why, 4.0);
        Escape.VisibilityChanged += () =>
        {
            if (DebugTools == null) return;
            if (Escape.Visible)
            {
                _resumeDebug = DebugTools.Visible;
                DebugTools.Hide();
            }
            else if (_resumeDebug && Escape.DebugEnabled) DebugTools.Show();
        };
        Escape.DebugLevelChanged += OnDebugLevelChanged;
        Escape.DebugGearChanged += OnDebugGearChanged;

        Combat.Message += text => Say(text.StartsWith("You loot ") ? ChatKind.Loot : ChatKind.Combat,text);
        Combat.BlowTold += (mob,line) => { if(mob==null || Combat.ShowsText(mob)) Say(ChatKind.Combat,line); };
        Content.DialogChanged += () =>
        {
            if (Content.DialogNpc is {} speaker && Content.DialogNode != null)
                if (Content.DialogText.Length>0 && !Content.DialogNode.Heard) Nearby(speaker,ChatKind.Say,$"{speaker.Name} says, “{Content.DialogText}”");
        };
        Content.DialogDeed += (npc, deed) =>
        {
            if (deed == DialogAction.Fight && _combatMobs.TryGetValue(npc.Id, out var angered)) Combat.Anger(angered);
        };
        Combat.MobKilled += OnMobKilled;
        WireMobAbilities();
        WireRaids();
        WireItemEffects();
        WireRaidGear();
        WireWorldSpells();
        WireSurvival();
        WireBank();
        WireTraining();
        WireFactions();
        WireSkyTravel();
        WireFerries();
        WireDoors();
        WireWards();
        WireQuests();
        Combat.PlayerDied += OnPlayerDied;
        Combat.NoRiding = () => !Mounts.Allows(_world.ZoneCode) ? "You can not summon a mount here." : _world.Player?.IsSwimming == true ? "You can summon a mount only on dry land." : null;
        Combat.StoodUp += () => _world.Player?.SetSitting(false);
        Combat.DamageDealt += OnDamageDealt;
        Combat.PlayerSwung += _ => _world.Player?.PlayOneShot(AvatarAnimState.Attack);
        Combat.AbilityCast += ability =>
        {
            if (ability.IsAttack || ability.IsShot) _world.Player?.PlayOneShot(ability.IsShot ? AvatarAnimState.Ranged : AvatarAnimState.Attack);
        };
        Combat.CombatText += (mob, kind, value) =>
        {
            if (mob is { IsAlive: true } && kind == "Damage" && value < 0) Actors.PlayOneShot(mob.DefId, AvatarAnimState.Damage);
        };
        Combat.DamageReceived += OnDamageReceived;
        Combat.AbilityLearned += _ => { ActionBar.Refresh(); Sheet.Refresh(); };
        Combat.SkillRaised += (skill, value) => ShowMessage($"{skill} raised to {value}.");

        Content.Message += text => ShowMessage(text);
        Content.QuestAccepted += quest => { Say(ChatKind.Quest,$"Quest accepted: {quest.Title}."); Journal.Refresh(); };
        Content.QuestProgress += (entry, step) =>
            Say(ChatKind.Quest,$"{entry.Def.Title}: {step.Def.Description} ({step.Current}/{Math.Max(1, step.Def.Count)})");
        Content.QuestCompleted += OnQuestCompleted;
        Content.VendorRequested += OnVendorRequested;

        _world.CameraRig.RightClicked += UseByRightClick;
        _world.CameraRig.ViewChanged += first =>
        {
            Settings.FirstPerson = first;
            Settings.SaveView();
        };
        _world.CameraRig.Zoomed += meters =>
        {
            Settings.CameraDistance = meters;
            // The wheel turns through many steps, and one file is enough for them.
            _viewSaves = 1;
        };
        Vendor.Message += text => ShowMessage(text);
        Vendor.ItemPurchased += (id, count) =>
        {
            Content.NotifyItemCollected(id, count);
            Sheet.UpdateBag();
            WorldChanged?.Invoke();
        };
        WireShops();
        Vendor.ItemSold += () =>
        {
            Sheet.UpdateBag();
            WorldChanged?.Invoke();
        };
        Vendor.ScrollPurchased += _ =>
        {
            Sheet.UpdateBag();
            WorldChanged?.Invoke();
        };

        ActionBar.HotkeysEnabled = true;
    }

    private void RegisterEditablePanels()
    {
        foreach ((string Id, string DisplayName, Control Control) panel in _world.Hud.GetEditablePanels())
            TryRegister(panel.Id, panel.DisplayName, panel.Control);
        TryRegister("actionbar", "Action Bar", ActionBar.GetNodeOrNull<Control>("ActionBarRoot"));
        TryRegister("dialog", "NPC Dialog", Dialog.FindChild("DialogBand", true, false) as Control);
        TryRegister("journal", "Quest Journal", Journal.GetNodeOrNull<Control>("QuestJournalRoot"));
        TryRegister("tracker", "Quest Tracker", Journal.TrackerPanel);
        TryRegister("sheet", "Character Sheet", Sheet.GetNodeOrNull<Control>("CharacterSheetRoot"));
        TryRegister("escape", "Escape Menu", Escape.GetNodeOrNull<Control>("EscapeRoot"));
        TryRegister("vendor", "Spell Vendor", Vendor.GetNodeOrNull<Control>("SpellVendorRoot"));
        TryRegister("spellbook", "Spell Book", SpellBook.GetNodeOrNull<Control>("SpellBookRoot"));
    }

    private void TryRegister(string id, string displayName, Control? control)
    {
        if (control == null) return;
        try { UiEdit.Register(id, displayName, control); }
        catch (Exception ex) { GD.PushWarning($"EverQuest UI edit: could not register '{id}': {ex.Message}"); }
    }

    // ------------------------------------------------------------------------------------------------ events

    private void OnLeveledUp(int level)
    {
        GrantPractice();
        LearnToTrack();
        ActionBar.Refresh();
        Sheet.Refresh();
        Escape.RefreshDebugLabels();
        RefreshHudNow();
        ShowMessage($"You have reached level {level}!");
        _world.Hud.LevelUp.Tell(LevelGain.Between(Character.BeforeLevel, LevelStats.Of(Character)));
    }

    private void OnLevelChanged(int level)
    {
        // New spells and songs go where scribed ones go, as far as there is room.
        foreach (string id in ProgressionHelper.LearnAutoAbilities(Character))
            if (AbilityDatabase.Get(id) is { HasVendorScroll: true }) ActionBar.Place(id);
        ActionBar.Refresh();
        Sheet.Refresh();
        Escape.RefreshDebugLabels();
        RefreshHudNow();
    }

    /// <summary>The host has opened or closed an expansion. Spells and the level cap follow at once, boats and doors in the next zone.</summary>
    private void OnExpansionsChanged()
    {
        bool IsFighting(SpawnedNpc npc) => npc.Busy || _combatMobs.TryGetValue(npc.Id, out var mob) && (mob.Aggroed || mob.IsCharmed);
        foreach (var guard in Content.RenewGuards(IsFighting))
            if (_combatMobs.TryGetValue(guard.Id, out var mob)) mob.Hp = guard.CurrentHp;
        OnLevelChanged(Character.Level);
    }

    private void OnDebugLevelChanged(int level)
    {
        Character.ResetDebugSkills();
        // Debug jumps should also have level-appropriate weapon/defense/casting skills.
        SkillDatabase.SetAllSkillsToCap(Character);
        ProgressionHelper.LearnAutoAbilities(Character);
        ActionBar.Refresh();
        Sheet.Refresh();
        Escape.RefreshDebugLabels();
        RefreshHudNow();
        ShowMessage($"Debug: level set to {level}. Skills trained to cap and auto abilities granted.");
    }

    private void OnDebugGearChanged(GearTier tier)
    {
        Sheet.Refresh();
        RefreshHudNow();
        ShowMessage($"Debug: equipped the {tier} gear set.");
    }

    private void OnDamageDealt(CombatMob mob, int amount)
    {
        _hudTimer = 1f;
    }

    private void OnDamageReceived(CombatMob mob, int amount)
    {
        // A flinch never cuts off a swing that is already under way.
        if (_world.Player is { InOneShot: false } player) player.PlayOneShot(AvatarAnimState.Damage);
        _hudTimer = 1f;
    }

    private void OnMobKilled(CombatMob mob)
    {
        SpawnedNpc? npc = Content.FindNpc(mob.DefId);
        if (npc != null)
        {
            if (Content.NotifyNpcKilled(npc.Def.Id, Character.Name, credited: mob.KillCredited)) WorldChanged?.Invoke();
            if (Target != null && string.Equals(Target.Def.Id, npc.Def.Id, StringComparison.OrdinalIgnoreCase))
                SelectTarget(null);
        }
        _hudTimer = 1f;
    }

    private void OnPlayerDied()
    {
        Macros.Stop();
        // An Alliance spell ends with its caster.
        Factions.Befriend(0, 0);
        _reviveTimer = DeathSeconds;
        TellSlayer();
        if (_world.Player != null)
        {
            _world.Player.InputEnabled = false;
        }
        if (Combat.IsAutoAttacking) Combat.StopAutoAttack();
        // The corpse goes on from the pose that the player still has.
        LeaveCorpse();
        _world.Player?.PlayOneShot(AvatarAnimState.Death);
        _hudTimer = 1f;
    }

    private void OnQuestCompleted(QuestDef quest, QuestReward reward)
    {
        Character.CompleteQuest(quest.Id);
        if (reward.Xp > 0) Character.AddExperience(Experience.Paced(Character.Level, reward.Xp));
        if (reward.CoinCopper > 0) Combat.AddCoins(reward.CoinCopper);
        var itemNames = new List<string>();
        foreach (string id in reward.ItemIds)
        {
            ItemDef? item = ItemDatabase.Get(id);
            if (item == null) continue;
            if (Character.Inventory.Grant(id)) itemNames.Add(item.Name);
            else ShowMessage(item.AlreadyOwned);
        }
        string extra = itemNames.Count > 0 ? $", items: {string.Join(", ", itemNames)}" : "";
        int c = reward.CoinCopper;
        Say(ChatKind.Quest,$"Quest complete: {quest.Title} — +{reward.Xp:N0} XP, +{Currency.Format(c)}{extra}.");
        Journal.Refresh();
        Sheet.Refresh();
        ActionBar.Refresh();
        RefreshHudNow();
    }

    private void OnVendorRequested(SpawnedNpc npc)
    {
        // A banker serves everyone, whatever they think of them.
        if (npc.Def.IsBanker && !npc.Def.IsMerchant) { OpenBank(npc); return; }
        if (RefusesTrade(npc)) return;
        string cls = npc.Def.SellsSpells ?? "";
        if (Vendor.IsOpen) Vendor.Close();
        EnterShop(npc);
        var stock = GoodsOf(npc);
        Vendor.PayCoins = Combat.TrySpendCoins;
        Vendor.OpenShop(cls, npc.Name, stock, MerchantStock.Greed(DataZone(npc.Def), npc.Def), Factions.Con(npc));
        if (Vendor.Items.Count == 0 && stock.Count == 0 && SpellVendorUI.ClassHasVendorScrolls(cls))
            ShowMessage($"{npc.Name} has no scrolls for your level yet.");
    }

    // ------------------------------------------------------------------------------------------------ targeting

    internal void SelectTarget(SpawnedNpc? npc, bool self = false)
    {
        if (npc != null && (!npc.IsAlive || npc.Unseen && !IsGroupMate(npc))) npc = null;
        if (ReferenceEquals(Target, npc) && TargetingSelf == self)
        {
            UpdateTargetFrame();
            return;
        }
        RememberTarget();
        Target = npc;
        TargetingSelf = self;
        CombatEngine? master = MasterOf(npc);
        Combat.AllyPet = master != null;
        Combat.AllyPetPlace = master != null ? () => (npc!.WorldX, npc.WorldY, npc.WorldZ) : null;
        Combat.AllyTarget = master ?? _bots.FirstOrDefault(b => b.Actor == npc)?.Engine ?? (PersonAt(npc) is { } person ? FriendOf(person) : null);
        if (Actors != null) Actors.SetTarget(npc, self ? _world.Player : null);
        if (npc != null && npc.Def.IsAttackable && MobAt(npc) is { IsAlive: true } mob)
        {
            Combat.SetTarget(mob);
        }
        else
        {
            Combat.SetTarget(null);
        }
        UpdateTargetFrame();
    }

    public void SelectTargetForTest(string npcId)
    {
        SpawnedNpc? npc = Content?.FindNpc(npcId);
        if (npc != null && npc.IsAlive) SelectTarget(npc);
    }

    public bool CycleTarget()
    {
        if (Content == null) return false;
        var candidates = new List<TargetCandidate>(Content.Npcs.Count);
        foreach (SpawnedNpc npc in Content.Npcs)
        {
            if (!npc.IsAlive || npc.Unseen) continue;
            if (!_npcToCandidateId.TryGetValue(npc.Def.Id, out int id)) continue;
            if (!IsInSight(npc, TabTargetSelector.TabRangeMeters)) continue;
            bool inCombat = npc.Def.IsAttackable && _combatMobs.TryGetValue(npc.Def.Id, out CombatMob? cm) && cm.Aggroed;
            candidates.Add(new TargetCandidate
            {
                Id = id, Name = npc.Name, X = npc.WorldX, Y = npc.WorldY, Z = npc.WorldZ,
                IsAlive = true, IsAttackable = npc.Def.IsAttackable, IsNpc = !npc.Def.IsAttackable || npc.Def.IsPeacefulGuard && !inCombat, InCombat = inCombat,
            });
        }
        int currentId = -1;
        if (Target != null && _npcToCandidateId.TryGetValue(Target.Def.Id, out int targetCid)) currentId = targetCid;
        Vector3 camPos = _world.CameraRig.Camera.GlobalPosition;
        float yaw = _world.CameraRig.Yaw;
        float fx = -MathF.Sin(yaw);
        float fz = -MathF.Cos(yaw);
        TargetCandidate? pick = TabTargetSelector.PickNext(candidates, currentId, camPos.X, camPos.Z, fx, fz, TabTargetSelector.TabRangeMeters);
        if (pick == null) return false;
        if (!_candidateToNpc.TryGetValue(pick.Id, out SpawnedNpc? next)) return false;
        SelectTarget(next);
        return true;
    }

    internal void TrySelectByClick(Vector2 screenPos)
    {
        if (Actors.PickVisible(_world.CameraRig.Camera, screenPos) is { } npc)
        {
            if (Sheet.IsCarrying && TradeWith(npc) || GiveToPet(npc) || HandOver(npc)) return;
            SelectTarget(npc);
        }
        else if (Sheet.DropOnGround()) return;
        else if (!ClickCorpse(screenPos) && !ClickChest(screenPos) && !ClickGround(screenPos) && !ClickEgg(screenPos) && !ClickCrystal(screenPos) && !ClickDoor(screenPos) && !ClickBoat(screenPos)) ClickPlatform(screenPos);
    }

    /// <summary>A right-click on a corpse opens what is on it. On a merchant or a guild master it goes straight to business, past any conversation.</summary>
    private void UseByRightClick(Vector2 screenPos)
    {
        if (!_initialized || !CanUseWorldInput() || FreeCamera != null) return;
        var npc = Actors.PickVisible(_world.CameraRig.Camera, screenPos, out float reach);
        if (Actors.PickCorpse(_world.CameraRig.Camera, screenPos, reach) is { } body) OpenCorpse(body);
        else if (npc != null) OpenShop(npc);
        else SteerByClick(screenPos);
    }

    private void OpenCorpse(string id)
    {
        if (Graves.All.Find(c => c.Id == id) is { } own) LootCorpse(own);
        else if (Loot.Pending.Concat(Loot.Free).Any(c => c.Id == id)) LootPanel.Open();
        else if (!_bodies.TryGetValue(id, out var theirs)) ShowMessage(Actors.IsChest(id) ? "The chest is empty." : "There is nothing left on this corpse.");
        else ShowMessage(theirs.Named ? "Only its owner can take what is on this corpse." : "This loot belongs to someone else for now.");
    }

    private void OpenShop(SpawnedNpc npc)
    {
        bool trains = Training.ClassTaughtBy(npc.Def) != null;
        if (!npc.Def.IsMerchant && !npc.Def.IsBanker && !npc.Trades && !trains) return;
        SelectTarget(npc);
        if (npc.Trades) Browse(npc);
        else if (!InTalkRange(npc)) ShowMessage($"Move closer to {npc.Name} to {(trains ? "train" : "trade")}.");
        else if (trains) OpenTraining(npc);
        else OnVendorRequested(npc);
    }

    private void UpdateTargetFrame()
    {
        CombatMob? mob = Target is { IsAlive:true } ? MobAt(Target) : null;
        var bot=_bots.FirstOrDefault(b=>b.Actor==Target);
        _world.Hud.UpdateTargets(Target,mob,Combat,Actors,TargetingSelf,bot?.State,PetAt(Target)?.Pet);
    }

    // ------------------------------------------------------------------------------------------------ input

    public override void _UnhandledInput(InputEvent @event)
    {
        if (!_initialized) return;
        if (@event is InputEventMouseButton mb && mb.Pressed && mb.ButtonIndex == MouseButton.Left)
        {
            // The main camera, from which a click aims, is not the one on the screen while another is detached.
            if (FreeCamera == null && !UiEdit.IsEditing && !Escape.IsOpen && !Input.IsMouseButtonPressed(MouseButton.Right)) TrySelectByClick(mb.Position);
            return;
        }
        if (UiEdit.IsEditing) return; // Its own key, Escape and edit input belong to UiEditController.
        if (GetViewport().GuiGetFocusOwner() is LineEdit or TextEdit) return;
        if (@event is InputEventKey { Pressed: true, Echo: false } key && (key.PhysicalKeycode == Key.Escape || key.Keycode == Key.Escape))
        {
            HandleEscape();
            GetViewport().SetInputAsHandled();
            return;
        }
        if (KeyBindings.Pressed(@event) is { } action && Do(action)) GetViewport().SetInputAsHandled();
    }

    /// <summary>Does what a key stands for. False when that is not possible now, or when it belongs to another part of the interface.</summary>
    private bool Do(GameAction action)
    {
        switch (action)
        {
            case GameAction.DebugWindow when Escape.DebugEnabled && !Escape.Visible && DebugTools != null: DebugTools.Visible = !DebugTools.Visible; return true;
            case GameAction.DetachCamera when Escape.DebugEnabled: DetachCamera(FreeCamera == null); return true;
            case GameAction.DetachedKeys when FreeCamera != null: FreeCamera.SwitchKeys(); return true;
            case GameAction.WorldMap: _world.Hud.ToggleWorldMap(); return true;
            case GameAction.CharacterSheet: Sheet.Toggle(); return true;
            case GameAction.Bags: Sheet.ToggleAllBags(); return true;
            case GameAction.SpellBook: SpellBook.Toggle(); return true;
            case GameAction.Journal: Journal.Toggle(); return true;
            case GameAction.Advancement: Alternate.Toggle(); return true;
            case GameAction.Guild: GuildPanel.Toggle(); return true;
            case GameAction.Friends: FriendPanel.Toggle(); return true;
            case GameAction.Help: HelpPanel.Toggle(); return true;
            case GameAction.Bestiary: Creatures.Toggle(); return true;
            case GameAction.Lockouts: Lockouts.Toggle(); return true;
            case GameAction.Factions: Standings.Toggle(); return true;
            case GameAction.Macros: MacroEditor.Toggle(); return true;
            case GameAction.PetInventory: PetItems.Toggle(); return true;
        }
        if (!CanUseWorldInput()) return false;
        switch (action)
        {
            case GameAction.Chat or GameAction.ChatCommand:
                Chat.Begin(action == GameAction.Chat ? "" : "/");
                UpdateInputState();
                return true;
            case GameAction.Reply:
                if (ToldBy == "") { Say(ChatKind.System, "Nobody has sent you a tell yet."); return true; }
                Chat.Begin($"/tell {ToldBy} ");
                UpdateInputState();
                return true;
            case GameAction.Crafting: _craft.Toggle(); return true;
            case GameAction.TargetSelf: SelectTarget(null, self: true); return true;
            case GameAction.NextTarget: return CycleTarget();
            case >= GameAction.TargetGroup1 and <= GameAction.TargetGroup5: return TargetGroup(action - GameAction.TargetGroup1);
            case GameAction.NearestPlayer: return TargetNearestPlayer();
            case GameAction.NearestVillager: return TargetNearestVillager();
            case GameAction.LastTarget: return TargetLast();
            case GameAction.Talk: TryTalkToTarget(); return true;
            case GameAction.Attack: ToggleAutoAttack(); return true;
            case GameAction.UseDoor: UseNearestDoor(); return true;
            case GameAction.FirstPerson: _world.CameraRig.SetFirstPerson(!_world.CameraRig.FirstPerson, true); return true;
            case GameAction.Sit: ToggleSit(); return true;
            case GameAction.Autorun when _world.Player is { } runner: runner.Autorun = !runner.Autorun; StopFollowing(); return true;
            case GameAction.Crouch: ToggleCrouch(); return true;
            default: return false;
        }
    }

    private bool CanUseWorldInput()
        => !UiEdit.IsEditing && !Escape.IsOpen && !Dialog.IsShowing;

    internal DebugWindow? DebugTools { get; private set; }
    internal event Action<CharacterDraft>? DebugCharacterRequested;
    internal event Action<EqZoneRef>? DebugTravelRequested;
    internal IconPickerUI? IconPicker { get; private set; }
    private bool _resumeDebug;
    // Escape temporarily hides the panel while the player chooses Exit to Character Select.
    internal bool DebugPanelOpen => Escape.Visible ? _resumeDebug : DebugTools?.Visible == true;

    // The hotbars and Melody slots that are not in use: the normal ones while all abilities are on, else the debug ones.
    internal HotbarSave[] OtherHotbars = [];
    internal string[] OtherMelody = [];

    /// <summary>Debug: gives every ability of every class for good, or goes back to what the character learned.</summary>
    internal void SetAllAbilities(bool on)
    {
        if (on == Character.AllAbilities || on && !Escape.DebugEnabled) return;
        var bars = ActionBar.Snapshot();
        var melody = Combat.MelodySlots.ToArray();
        // The first time, the debug set starts as a copy of the normal one.
        var nextBars = on && OtherHotbars.Length == 0 ? ActionBar.Snapshot() : OtherHotbars;
        var nextMelody = on && OtherMelody.Length == 0 ? melody : OtherMelody;
        // Only what is in the slots differs. A bar that was moved or resized stays that way.
        foreach (var (next, now) in nextBars.Zip(bars))
        {
            (next.X, next.Y, next.Scale, next.Columns, next.Locked, next.View) = (now.X, now.Y, now.Scale, now.Columns, now.Locked, now.View);
            next.Places = now.Places?.Select(p => p.Copy()).ToList();
        }
        Character.SetAllAbilities(on);
        if (!on) Combat.DropUnlearned();
        (OtherHotbars, OtherMelody) = (bars, melody);
        ActionBar.Restore(nextBars, []);
        for (int i = 0; i < CombatEngine.MelodySlotCount; i++) Combat.SetMelodySlot(i, nextMelody.ElementAtOrDefault(i));
        DebugTools?.ShowAllAbilities(on);
        SpellBook.Redraw();
        Sheet.Refresh();
        RefreshHudNow();
        ShowMessage(on ? "Debug: every spell, song and ability of every class is yours, also after debug mode."
            : "Debug: back to the abilities you have learned.");
        WorldChanged?.Invoke();
    }

    private void RefreshIcons()
    {
        ActionBar.Refresh();
        SpellBook.Redraw();
        Sheet.Refresh();
        foreach (var bag in Sheet.BagWindows) bag.UpdateCells();
        Journal.Refresh();
        if (LootPanel.Visible) LootPanel.RefreshList();
        RefreshHudNow();
    }

    private void SetDebugMode(bool enabled)
    {
        _world.Player?.SetDebugMovement(enabled, enabled);
        _resumeDebug = enabled;
        Character.PaysForAll = !enabled;
        if (enabled) MobCatalog.Warm();
        if (enabled)
        {
            if (DebugTools == null) MakeDebugTools();
            if (DebugTools!.GetParent() == null) AddChild(DebugTools);
        }
        if (!enabled)
        {
            // Abilities and skills that the player gave themselves stay.
            DetachCamera(false);
            IconPicker?.Close();
            SkillTuner?.Hide();
            _tracker.LookSoon();
            DebugTools?.SetProtection(false, false);
            foreach (var mob in _combatMobs.Values) mob.DebugUnkillable = false;
        }
        if (DebugTools != null) DebugTools.Visible = enabled && !Escape.Visible;
    }

    /// <summary>A camera that flies freely and shows what the main one skips. Debug mode only.</summary>
    internal DetachedCamera? FreeCamera { get; private set; }

    internal void DetachCamera(bool on)
    {
        if (on == (FreeCamera != null) || on && (!Escape.DebugEnabled || Entering)) return;
        if (on)
        {
            FreeCamera = new DetachedCamera(_world);
            FreeCamera.Done += () => DetachCamera(false);
            AddChild(FreeCamera);
        }
        else
        {
            var gone = FreeCamera!;
            FreeCamera = null;
            RemoveChild(gone);
            gone.QueueFree();
        }
        UpdateInputState();
    }

    private void MakeDebugTools()
    {
        var names = Content.PlaceholderLinks(false).Select(link => link.Name)
            .Distinct(StringComparer.OrdinalIgnoreCase).Order(StringComparer.OrdinalIgnoreCase).ToList();
        DebugTools = new DebugWindow(_world, _draft, names, DebugPlaceholders);
        DebugTools.PlayerProtectionChanged += on => Character.DebugUnkillable = on;
        DebugTools.Spawn += SpawnDebugMob;
        DebugTools.Summon += (mob, count) => Summon(mob, count);
        DebugTools.ChangeCharacter += next => DebugCharacterRequested?.Invoke(next);
        DebugTools.Travel += zone => DebugTravelRequested?.Invoke(zone);
        DebugTools.AllAbilitiesChanged += SetAllAbilities;
        DebugTools.Give += GiveItem;
        DebugTools.Endow += GiveEffect;
        DebugTools.EffectLevel = () => Character.Level;
        DebugTools.EndEffects += RemoveEffects;
        DebugTools.Look += item => ItemPanels.Open(new(Character, item, null, []));
        DebugTools.PickIcons += () =>
        {
            if (IconPicker == null)
            {
                IconPicker = new IconPickerUI();
                IconPicker.Changed += RefreshIcons;
                AddChild(IconPicker);
            }
            DebugTools.Hide();
            IconPicker.Open();
        };
        DebugTools.TuneSkills += OpenSkillTuner;
        DebugTools.Detach += () => { DebugTools.Hide(); DetachCamera(true); };
        DebugTools.ShowAllAbilities(Character.AllAbilities);
    }

    private void OnVanished(SpawnedNpc npc)
    {
        EndPursuit(npc);
        if (Target == npc) SelectTarget(null);
        if (!_combatMobs.TryGetValue(npc.Id, out var mob)) return;
        mob.Hp = 0;
        mob.Aggroed = mob.AggroPet = false;
        mob.PlayerDamage = 0;
        Combat.RemoveMob(mob.Id);
    }

    private void RefreshOccupant(SpawnedNpc npc)
    {
        // A point can hold a trader one hour and a monster the next.
        SyncFighter(npc);
        PrepareRaidBoss(npc);
        if (_combatMobs.TryGetValue(npc.Id, out var mob))
        {
            mob.Name = npc.Name;
            mob.Level = Math.Max(1, npc.Def.Level);
            mob.MaxHp = Math.Max(1, npc.MaxHp);
            mob.Ac = CombatEngine.MobMitigation(mob.Level);
            mob.DamageMin = Math.Max(1, npc.Def.DamageMin);
            mob.DamageMax = Math.Max(1, npc.Def.DamageMax);
            mob.AttackDelaySeconds = npc.Def.AttackDelaySeconds > .2f ? npc.Def.AttackDelaySeconds : 2.5f;
            mob.BodyRadius = BodyRadius(npc.Def);
            mob.AttacksOnSight = npc.Def.AttacksOnSight;
            mob.Wary = npc.Def.Wary;
            mob.AppliedHpBonus = 0;
            SetMobClass(mob, npc.Def);
            // The normal respawn sync reinstates this combat slot after death.
        }
        Actors?.ReplaceActor(npc);
        WorldChanged?.Invoke();
    }

    /// <summary>A creature changed its looks or size.</summary>
    private void ShowShape(SpawnedNpc npc)
    {
        if (_combatMobs.TryGetValue(npc.Id, out var mob)) mob.BodyRadius = BodyRadius(npc.Def);
        Actors?.ReplaceActor(npc);
    }

    private void RegisterActor(SpawnedNpc npc)
    {
        PrepareRaidBoss(npc);
        int candidateId;
        if (npc.Def.IsAttackable)
        {
            candidateId = _nextMobId++;
            var mob = new CombatMob
            {
                Id = candidateId,
                DefId = npc.Def.Id,
                Name = npc.Def.Name,
                Level = Math.Max(1, npc.Def.Level),
                Hp = Math.Max(1, npc.Def.MaxHp),
                MaxHp = Math.Max(1, npc.Def.MaxHp),
                Ac = CombatEngine.MobMitigation(npc.Def.Level),
                DamageMin = Math.Max(1, npc.Def.DamageMin),
                DamageMax = Math.Max(1, npc.Def.DamageMax),
                AttackDelaySeconds = npc.Def.AttackDelaySeconds > 0.2f ? npc.Def.AttackDelaySeconds : 2.5f,
                BodyRadius = BodyRadius(npc.Def),
                AttacksOnSight = npc.Def.AttacksOnSight,
                Wary = npc.Def.Wary,
                IsNpc = true,
                IsAttackable = true,
                CoinReward = npc.Def.CoinRewardCopper,
                X = npc.WorldX,
                Y = npc.WorldY,
                Z = npc.WorldZ,
                Yaw = npc.Yaw,
                Gifts = npc.Gifts,
            };
            SetMobClass(mob, npc.Def);
            _combatMobs[npc.Def.Id] = mob;
            // Empty points join the fight once something comes up there.
            if (npc.IsAlive) Combat.AddMob(mob);
            else mob.Hp = 0;
        }
        else
        {
            candidateId = _nextPeacefulId++;
        }
        _npcToCandidateId[npc.Def.Id] = candidateId;
        _candidateToNpc[candidateId] = npc;
    }

    internal int DebugPlaceholders(string name, bool kill)
    {
        if (!Escape.DebugEnabled || !Character.IsAlive) return 0;
        bool Matches(string value) => string.Equals(value, name, StringComparison.OrdinalIgnoreCase);
        // Snapshot once. Death events can replace occupants or spawn the requested mob mid-pass.
        var victims = Content.PlaceholderLinks(true)
            .Where(link => Matches(link.Name) && !Matches(link.Slot.Def.Name) && !Matches(link.Slot.Def.Creature?.Name ?? ""))
            .Select(link => link.Slot).Distinct().Select(slot => (slot, def: slot.Def))
            .Where(v => _combatMobs.GetValueOrDefault(v.def.Id) is { IsAlive: true, IsAttackable: true }).ToList();
        if (!kill) return victims.Count;
        int killed = 0;
        foreach (var (slot, def) in victims)
        {
            if (slot.Def != def || !slot.IsAlive || !_combatMobs.TryGetValue(def.Id, out var mob) || !mob.IsAlive) continue;
            Combat.DebugKill(mob);
            if (!mob.IsAlive) killed++;
        }
        return killed;
    }

    private void SpawnDebugMob(NpcDef spec)
    {
        if (!Escape.DebugEnabled || _world.Player is not { } player) return;
        var point = player.GlobalPosition + player.VisualForward * 5;
        if (!_world.Map.Contains(point.X, point.Z))
        {
            DebugTools?.Report("Face toward the interior of the zone.");
            return;
        }
        var npc = Content.AddDebugMob(new NpcDef
        {
            Id = $"debug_{Guid.NewGuid():N}", Name = spec.Name, Kind = NpcKind.Mob,
            IsAttackable = true, ModelCode = spec.ModelCode, Level = spec.Level,
            HeightFeet = spec.HeightFeet, MaxHp = spec.MaxHp, DamageMin = spec.DamageMin,
            DamageMax = spec.DamageMax, AttackDelaySeconds = spec.AttackDelaySeconds,
            AggroRangeMeters = spec.AggroRangeMeters, RespawnSeconds = float.PositiveInfinity,
            OffsetX = point.X - Content.OriginX, OffsetZ = point.Z - Content.OriginZ, GroundHintY = point.Y
        });
        PlaceCreated(npc);
        _combatMobs[npc.Id].DebugUnkillable = DebugTools?.ProtectSpawns == true;
        SelectTarget(npc);
        DebugTools?.Report($"Spawned {npc.Name}.");
        WorldChanged?.Invoke();
    }

    private void PlaceCreated(SpawnedNpc npc)
    {
        RegisterActor(npc);
        Actors?.SpawnActor(npc);
    }

    internal SpawnedNpc SpawnForTest(NpcDef def)
    {
        SpawnedNpc npc = Content.AddDebugMob(def);
        PlaceCreated(npc);
        return npc;
    }

    private void HandleEscape()
    {
        if (Escape.IsOpen)
        {
            if (Escape.IsOptionsOpen) Escape.CloseOptions();
            else Escape.Close();
        }
        else if (!Sheet.PutBack())
        {
            var windows = new (bool Open,int Layer,Action Close)[] {
                (_craft.Visible,_craft.Layer,_craft.Close),
                (Skills.Visible,Skills.Layer,Skills.Close),
                (Alternate.Visible,Alternate.Layer,Alternate.Close),
                (Awards.Visible,Awards.Layer,Awards.Close),
                (GuildPanel.Visible,GuildPanel.Layer,GuildPanel.Close),
                (FriendPanel.Visible,FriendPanel.Layer,FriendPanel.Close),
                (Looks.Visible,Looks.Layer,()=>Looks.Close(false)),
                (HelpPanel.Visible,HelpPanel.Layer,HelpPanel.Hide),
                (Creatures.Visible,Creatures.Layer,Creatures.Close),
                (Lockouts.Visible,Lockouts.Layer,Lockouts.Hide),
                (Petitions.Visible,Petitions.Layer,Petitions.Close),
                (Sharing.Visible,Sharing.Layer,Sharing.Close),
                (Standings.Visible,Standings.Layer,Standings.Hide),
                (PetItems.Visible,PetItems.Layer,PetItems.Hide),
                (InspectPanel.Visible,InspectPanel.Layer,InspectPanel.Hide),
                (Reading.Visible,Reading.Layer,Reading.Hide),
                (Trading?.Visible==true,25,LeaveTrade),
                (Giving.Visible,Giving.Layer,CancelGiving),
                (Market?.Visible==true,24,()=>Market?.Close()),
                (Bank.Visible,Bank.Layer,CloseBank),
                (LootPanel.Visible,LootPanel.Layer,LootPanel.Close),
                (MacroEditor.Picker?.Visible==true,MacroIconPicker.WindowLayer,()=>MacroEditor.Picker?.Close()),
                (MacroEditor.Visible,MacroEditor.Layer,MacroEditor.Close),
                (IconPicker?.Visible == true, IconPickerUI.WindowLayer, () => IconPicker?.Close()),
                (SkillTuner?.Visible == true, SkillTunerUI.WindowLayer, () => SkillTuner?.Hide()),
                (DebugTools?.Visible == true, 23, () => DebugTools?.Hide()),
                (Vendor.IsOpen,Vendor.Layer,Vendor.Close),
                (Sheet.IsOpen,Sheet.Layer,Sheet.Close),
                (SpellBook.IsOpen,SpellBook.Layer,SpellBook.Close),
                (Journal.IsOpen,Journal.Layer,Journal.Close),
                (Dialog.IsShowing,Dialog.Layer,Dialog.CloseDialog),
                (_world.Hud.WorldMapVisible,_world.Hud.WorldMapOverlay.GetCanvasLayerNode().Layer,()=>_world.Hud.ToggleWorldMap())
            };
            var top = windows.Concat(Sheet.BagWindows.Select(b=>(Open:true,b.Layer,Close:(Action)b.Close)))
                .Concat(ItemPanels.All.Reverse().Select(w=>(Open:true,w.Layer,Close:(Action)w.Close))).Where(w=>w.Open).OrderByDescending(w=>w.Layer).FirstOrDefault();
            if (top.Close != null) top.Close();
            else if (Target != null || TargetingSelf) SelectTarget(null);
            else Escape.Open();
        }
    }

    public void ToggleAutoAttack()
    {
        if (Combat.IsAutoAttacking)
        {
            Combat.StopAutoAttack();
            _world.Player?.SetCombat(false);
            ShowMessage("Auto-attack off.");
            return;
        }
        if (!Character.IsAlive) return;
        if (Target == null)
        {
            ShowMessage("You have no target.");
            return;
        }
        if (!Target.Def.IsAttackable && !TurnOn(Target)) return;
        if (MobAt(Target) is not { IsAlive: true } mob)
        {
            ShowMessage("Your target is already dead.");
            return;
        }
        if (Combat.StartAutoAttack())
        {
            _world.Player?.SetCombat(true);
            ShowMessage($"Attacking {mob.Name}!");
        }
        _hudTimer = 1f;
    }

    /// <param name="said">The hail was typed, so it has been heard already.</param>
    private void TryTalkToTarget(bool said = false)
    {
        if (Target == null) { ShowMessage("You have no target."); return; }
        if (!said && (Quests?.Handles(Target, "say") == true || Quests?.Handles(Target, "trade") == true) && !Aggressive(Target))
        {
            if (!InTalkRange(Target)) { ShowMessage($"Move closer to {Target.Name} to talk."); return; }
            var npc = Target;
            string hail = "Hail, " + npc.Name;
            Say(ChatKind.Say, $"{Character.Name} says, “{hail}”");
            if (Converse(npc, hail, Greet) || !npc.IsAlive) return;
        }
        Greet();
    }

    /// <summary>Hails someone the scripts know nothing of.</summary>
    private void Greet()
    {
        if (Target == null) return;
        if (Target.Def.IsAttackable && (Target.Def.DialogId == null && Target.Def.Kind == NpcKind.Mob && !Target.Def.IsBanker || _combatMobs.TryGetValue(Target.Def.Id, out var foe) && foe.Aggroed)) { ShowMessage("You cannot talk to a hostile mob."); return; }
        bool silent = string.IsNullOrWhiteSpace(Target.Def.DialogId);
        bool trains = Training.ClassTaughtBy(Target.Def) != null;
        if (silent && !Target.Def.IsMerchant && !Target.Def.IsBanker && !trains) { ShowMessage($"{Target.Name} has nothing to say."); return; }
        if (!InTalkRange(Target)) { ShowMessage($"Move closer to {Target.Name} to talk."); return; }
        // Most merchants and bankers have no lines of their own and go straight to business.
        if (silent) { if (trains) OpenTraining(Target); else OnVendorRequested(Target); return; }
        IReadOnlyList<DialogOptionView>? options = Content.StartDialog(Target.Def.Id);
        if (options == null) ShowMessage($"{Target.Name} has nothing to say.");
        _hudTimer = 1f;
    }

    private bool InTalkRange(SpawnedNpc npc)
    {
        if (_world.Player is not { } player) return true;
        float dx = npc.WorldX - player.GlobalPosition.X, dz = npc.WorldZ - player.GlobalPosition.Z;
        return dx * dx + dz * dz <= 14f * 14f && StaysWith(npc);
    }

    /// <summary>How far away the player may get from someone before their windows close.</summary>
    internal const float LeaveMeters = 15f;

    private bool StaysWith(SpawnedNpc npc)
        => npc.IsAlive && (_world.Player is not { } player || At(npc).DistanceTo(player.GlobalPosition) < LeaveMeters);

    /// <summary>Closes the conversation, shop, bank and lessons of someone the player has walked away from.</summary>
    private void LeaveBusiness()
    {
        bool talks = Content.DialogNpc is { } speaker && !StaysWith(speaker), buys = _shop is { } merchant && !StaysWith(merchant),
            banks = _banker is { } banker && !StaysWith(banker), learns = _teacher is { } teacher && !StaysWith(teacher);
        if (!talks && !buys && !banks && !learns) return;
        // What is on the pointer goes back to its place.
        Sheet.StopCarrying();
        if (talks) Content.EndDialog();
        if (buys) Vendor.Close();
        if (banks) CloseBank();
        if (learns) Skills.Close();
    }

    /// <summary>Speaks to the target. A creature that knows the words answers; a fighting one does not listen.</summary>
    internal bool SpeakToTarget(string words)
        => Target is { } npc && InTalkRange(npc) && !(_combatMobs.TryGetValue(npc.Def.Id, out var mob) && mob.Aggroed)
            && (Content.Hear(npc, words) || Converse(npc, words, () => { if (words.StartsWith("hail", StringComparison.OrdinalIgnoreCase)) Greet(); }));

    private void ToggleSit()
    {
        if (_world.Player == null || !Character.IsAlive) return;
        if (Character.IsUnconscious) { ShowMessage("You are unconscious."); return; }
        if (Combat.IsLying) { Combat.StopFeigning(); ShowMessage("You stand up."); return; }
        if (Character.Mount != null) { ShowMessage(InTheSaddle); return; }
        bool sit = !_world.Player.IsSitting;
        _world.Player.SetSitting(sit);
        ShowMessage(sit ? "You sit down and rest." : "You stand up.");
    }

    private void ToggleCrouch()
    {
        if (_world.Player == null || !Character.IsAlive) return;
        if (Character.Mount != null) { ShowMessage(InTheSaddle); return; }
        bool crouch = !_world.Player.IsCrouching;
        _world.Player.SetCrouching(crouch);
        ShowMessage(crouch ? "You crouch." : "You stand up.");
    }

    public bool TryCastForTest(string abilityId)
    {
        bool ok = Combat.TryUseAbility(abilityId);
        _hudTimer = 1f;
        return ok;
    }

    public bool TryTalkForTest()
    {
        TryTalkToTarget();
        return Dialog.IsShowing;
    }

    public void TickForTest(float seconds, int steps = 10)
    {
        if (_world.Paths is { } paths) paths.Immediate = true;
        for (int i = 0; i < steps; i++) Tick(seconds / Math.Max(1, steps));
    }

    // ------------------------------------------------------------------------------------------------ tick

    public void Tick(double delta)
    {
        if (_viewSaves > 0 && _viewSaves <= delta) KeepView();
        else if (_viewSaves > 0) _viewSaves -= delta;
        if (!_initialized) return;
        float step = (float)Math.Min(delta, 0.25);
        if (step <= 0f) return;
        AddWaiting();
        Pace.Lap("windows");
        SettleFactions();
        Pace.Lap("factions");
        PlayerController? player = _world.Player;
        if (player != null) Content.Viewer = new(player.GlobalPosition.X, player.GlobalPosition.Y, player.GlobalPosition.Z);
        Content.Tick(step);
        Pace.Lap("content");
        TickShared(step);
        Pace.Lap("shared");
        TickQuests(step);
        Pace.Lap("quests");
        TickDropped(step);
        TickFight(step);
        Pace.Lap("fight");
        TickCopies(step);
        TickFarewell(step);
        if (Character.IsAlive) Macros.Tick(delta,Combat.IsCasting);
        else Macros.Stop();

        Vector3 pp = player != null ? player.GlobalPosition : new Vector3(_world.Meta.Focus.X, _world.Meta.Focus.Y, _world.Meta.Focus.Z);
        Combat.SetPlayerPosition(pp.X, pp.Y, pp.Z);
        Combat.SetPlayerFacing(player?.FacingYaw);
        RecordTrail(player);
        if (player != null)
        {
            Vector3 planarVel = new(player.Velocity.X, 0f, player.Velocity.Z);
            Combat.PlayerMoving = planarVel.LengthSquared() > 0.09f;
            Combat.PlayerSitting = player.IsSitting;
            player.MoveSpeedMetersPerSecond = Character.RunSpeedMetersPerSecond;
            player.SetLying(Combat.IsLying);
            ShowEffectsOnPlayer();
        }

        SyncMobs(step);
        Pace.Lap("combat mobs");
        TickGuards(step);
        Pace.Lap("guards");
        CarryRiders();
        LandBlows();
        TickBots(step);
        TickMobPets(step);
        TickPets(step);
        Pace.Lap("blows and pets");
        TickDoors(step);
        TickTraps(step);
        TickShips(step);
        Pace.Lap("doors, traps, ships");
        // What shines may have come into the pack or left it.
        if (_world.Player is { } bearer) CarriedLight.On(bearer, bearer.IsDead ? 0 : ItemLight.Of(Character), bearer.VisualHeightMeters);
        _ghost.Step(player, Combat.IsGhostly, GhostWetForTest ?? player?.Water?.Contains(player.GlobalPosition + Vector3.Up * .1f) == true, step);
        TickOnline(step);
        TickHall(step);
        TickRelic(step);
        Pace.Lap("light, ghost, online");
        TickFollowing(step);
        TickCorpseView(step);
        TickSocial(step);
        TickGiving();
        TickPersona(step);
        TickRaidGear(step);
        TickWorldSpells(step);
        ShowBlindness();
        Pace.Lap("social to spells");

        if (Character.IsAlive && _reviveTimer <= 0f)
        {
            if (Combat.TickLava(player?.IsBurning == true, CombatEngine.LavaDamageMost(_world.ZoneCode), step, _world.Water == null || player?.Water?.IsLava(player.GlobalPosition + Vector3.Up * .2f) != true ? "fire" : "lava") > 0)
            {
                _hudTimer = 1f;
                if (Character.IsAlive && player is { InOneShot: false }) player.PlayOneShot(AvatarAnimState.Damage);
            }
            Graves.Tick(step);
            TickSurvival(player, step);
            Pace.Lap("survival");
            LeaveBusiness();
            TickExhaustion();
            NoteGround();
            Combat.Tick(step);
            Pace.Lap("combat");
            WatchPorts();
            if (player != null) UpdateCastAnimation(player, step);
            CheckZoneLines(pp);
            Pace.Lap("ports and zone lines");
        }
        else
        {
            WatchPorts();
            Combat.PassTime(step);
            HandleRevive(step);
        }

        if (Target != null && !Target.IsAlive)
        {
            string deadName = Target.Name;
            SelectTarget(null);
            ShowMessage($"{deadName} is dead.");
        }

        _world.Hud.SetAutoAttack(Combat.IsAutoAttacking);
        player?.SetCombat(Combat.IsAutoAttacking);
        ulong actorStart = Time.GetTicksUsec();
        ShowClimbers();
        if (Actors != null) Actors.Sync(step, _world.CameraRig.Camera.GlobalPosition);
        TickPrismatic(step);
        Pace.Lap("actors");
        ActorSyncMs = (Time.GetTicksUsec() - actorStart) / 1000.0;
        TickTracking(step, pp);
        Pace.Lap("tracking");
        UpdateInputState();
        Equipment?.SyncPivot();

        _hudTimer += step;
        if (_hudTimer >= 0.1f) RefreshHudNow();
    }

    /// <summary>Keeps combat and the runtime spawns in step: health, position, respawns and who attacks on sight.</summary>
    private void SyncMobs(float step)
    {
        foreach (KeyValuePair<string, CombatMob> pair in _combatMobs)
        {
            SpawnedNpc? npc = Content.FindNpc(pair.Key);
            CombatMob mob = pair.Value;
            if (npc == null) continue;
            mob.X = npc.WorldX; mob.Y = npc.WorldY; mob.Z = npc.WorldZ; mob.Yaw = npc.Yaw;
            if (npc.IsAlive) npc.Disarmed = mob.Effects.Any(e => e.Id == ClassSkills.DisarmEffect);
            if (npc.IsAlive && mob.Hp <= 0)
            {
                mob.Hp = Math.Max(1, npc.Def.MaxHp);
                mob.Effects.Clear();
                mob.Aggroed = false;
                mob.AggroPet = false;
                mob.PlayerDamage = 0;
                mob.AttackTimer = 0.8f;
                mob.ResetAbilities();
                Combat.AddMob(mob);
            }
            if (npc.IsAlive && mob.IsAlive) (npc.CurrentHp, npc.ManaPart) = (mob.Hp, mob.MaxMana > 0 ? (float)mob.Mana / mob.MaxMana : -1f);
            if (npc.IsRemote) TickRemote(npc, mob, step);
            else
            {
                if (Pace.Counts) Pace.Lap("combat mobs");
                TickPursuit(npc, mob, step);
                if (Pace.Counts) Pace.Lap(mob.Aggroed ? "combat mobs: after a player" : RivalOf(npc) != null ? "combat mobs: in a quarrel" : npc.Busy ? "combat mobs: on the way home" : npc.Def.Quarrels ? "combat mobs: looking for a quarrel" : "combat mobs: at peace");
            }
            NoteBearings(npc, mob);
        }
        MendTownspeople(step);
    }

    // Melody leaves a short gap between songs; the hands keep playing through it.
    private const float SongPoseHoldSeconds = .4f;
    private float _songPoseHold;
    private AvatarAnimState _castPose = AvatarAnimState.Cast;

    private void UpdateCastAnimation(PlayerController player, float step)
    {
        AbilityDef? cast = Combat.IsCasting && Character.IsAlive ? Combat.ActiveCast : null;
        if (cast is { Kind: AbilityKind.Song })
        {
            // Sung songs have no instrument, so their gesture only shows while standing.
            AvatarAnimState? pose = cast.InstrumentType switch
            {
                BardInstrument.Percussion => AvatarAnimState.InstrumentPercussion,
                BardInstrument.Stringed => AvatarAnimState.InstrumentStrings,
                BardInstrument.Brass or BardInstrument.Wind => AvatarAnimState.InstrumentBrass, // T03 is the wind instrument clip
                _ => Combat.PlayerMoving ? null : AvatarAnimState.Cast,
            };
            player.SetInstrument(pose);
            _songPoseHold = SongPoseHoldSeconds;
        }
        else if ((_songPoseHold -= step) <= 0f || cast != null || !Character.IsAlive) player.SetInstrument(null);

        if (cast != null && cast.Kind != AbilityKind.Song)
        {
            _castPose = Combat.IsBandaging ? AvatarAnimState.Kneel : AvatarAnimState.Cast;
            // In the saddle only the arms are free for it.
            if (player.Mount != null) { player.ClearForcedState(); player.SetInstrument(_castPose); }
            else if (player.CurrentState != _castPose) player.PlayState(_castPose);
        }
        else if (player.CurrentState == _castPose) player.ClearForcedState();
    }

    private void HandleRevive(float step)
    {
        PlayerController? player = _world.Player;
        if (Character.IsAlive)
        {
            if (player != null && player.IsDead)
            {
                player.Revive();
                ResetAfterRevive();
            }
            _reviveTimer = 0f;
            return;
        }
        if (_reviveTimer > 0f) _reviveTimer -= step;
        if (_reviveTimer > 0f || AwaitsResurrection(step)) return;
        _reviveTimer = 0f;
        Character.RestoreAll();
        player?.Revive();
        Combat.NotifyPlayerRevived();
        ResetAfterRevive();
        SelectTarget(null);
        ReturnToLife();
        RefreshHudNow();
    }

    private void ResetAfterRevive()
    {
        Combat.NotifyPlayerRevived();
        _trail.Clear();
        foreach (KeyValuePair<string, CombatMob> pair in _combatMobs)
        {
            SpawnedNpc? npc = Content.FindNpc(pair.Key);
            CombatMob mob = pair.Value;
            // Test players may still be fighting it, and the server knows its own creatures.
            if (mob.Holder != null || mob.IsRemote) { Combat.AddMob(mob); continue; }
            mob.Effects.Clear();
            mob.Aggroed = false;
            mob.AggroPet = false;
            mob.PlayerDamage = 0;
            mob.ResetAbilities();
            if (npc == null || !npc.IsAlive) { mob.Hp = 0; continue; }
            mob.Hp = Math.Max(1, npc.Def.MaxHp);
            npc.CurrentHp = mob.Hp;
            Combat.AddMob(mob);
        }
        foreach (var rival in _rivals.Values.Concat(_rivalPets.Values)) Combat.AddMob(rival);
        _world.Player?.SetCombat(false);
    }

    /// <summary>The camera is still in front of the character, so they stand still.</summary>
    internal bool Entering { get; set; }

    private void UpdateInputState()
    {
        var focus=GetViewport().GuiGetFocusOwner();
        bool typing = focus is LineEdit or TextEdit && focus.IsVisibleInTree();
        if (_world.Player != null)
        {
            bool canMove = !Entering && !typing && !IsFrozen && Character.IsAlive && _reviveTimer <= 0f &&
                           !Character.IsHelpless && !Character.IsRooted && !_fliesEye && FreeCamera is not { Flies: true };
            _world.Player.InputEnabled = canMove;
            _world.Player.GoesOn = canMove || (typing || FreeCamera is { Flies: true }) && !Entering && !IsFrozen && Character.IsAlive && _reviveTimer <= 0f && !Character.IsHelpless && !Character.IsRooted && !_fliesEye;
            if (!canMove && !typing && !_fliesEye) _world.CameraRig.ReleaseDrag();
            RunInFear();
        }
        if (ActionBar != null) ActionBar.HotkeysEnabled = !typing && !Escape.IsOpen && !UiEdit.IsEditing && !Dialog.IsShowing && !IsFrozen && Character.IsAlive && _reviveTimer <= 0f;
    }

    private static Action? _followsSettings;
    private double _viewSaves;

    private void KeepView()
    {
        if (_viewSaves > 0) Settings.SaveView();
        _viewSaves = 0;
    }

    private void ApplySettings()
    {
        if (Settings == null || _world == null) return;
        _world.CameraRig.RecenterOnForward = Settings.RecenterOnForward;
        _world.CameraRig.SetFirstPerson(Settings.FirstPerson);
        _world.CameraRig.SetDistance(Settings.CameraDistance);
        WorldEffects.Shade(_world.Sun, Settings.SunShadows);
        Camera3D cam = _world.CameraRig.Camera;
        cam.Far = ZoneRenderer.Reach = Settings.ViewDistanceMeters;
        _world.Sky.Brightness = Settings.BrightnessPercent;
        if (Chat != null) Chat.TextSize = Settings.ChatTextSize;
        _world.Hud.SetShowFps(Settings.ShowFps);
        _world.Hud.SetUiScale(Settings.UiScalePercent);
        if (_world.Player != null) _world.Player.TurnRadius = Settings.TurnRadius;
        if (Actors != null) Actors.AnimationMeters = Settings.AnimationDistanceMeters;
        Actors?.ConfigureMarker(Settings, Character);
    }

    /// <summary>Full text report copied to the clipboard by the Escape menu diagnostics button.</summary>
    private string BuildDiagnosticsReport()
    {
        var sb = new StringBuilder();
        sb.AppendLine("CAMPCHECK DIAGNOSTICS + TELEMETRY REPORT");
        sb.AppendLine($"Generated (UTC): {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}");
        sb.AppendLine();
        sb.AppendLine("=== ANIMATION ===");
        PlayerController? player = _world.Player;
        if (player != null)
        {
            sb.AppendLine($"Player: state={player.CurrentState} clip='{player.CurrentClip}' speedScale={player.CurrentAnimationSpeedScale:0.000}");
            sb.AppendLine($"Player: facingYaw={player.FacingYaw:0.000} speed={player.MoveSpeedMetersPerSecond:0.0} m/s grounded={player.IsGrounded} dead={player.IsDead}");
            sb.AppendLine($"Player: height={player.VisualHeightMeters:0.00}m modelScale={player.ModelScale:0.0000} clips idle='{player.IdleClip}' walk='{player.WalkClip}' run='{player.RunClip}'");
        }
        if (Actors != null) sb.AppendLine($"Actors alive {Actors.AliveActorCount}/{Actors.ActorCount}");
        sb.AppendLine();
        sb.AppendLine("=== PERFORMANCE TELEMETRY ===");
        sb.AppendLine($"Engine FPS now: {Engine.GetFramesPerSecond():0.0}");
        sb.AppendLine(Telemetry.FormatLines());
        sb.AppendLine($"Draw calls / frame: {Performance.GetMonitor(Performance.Monitor.RenderTotalDrawCallsInFrame)}");
        sb.AppendLine($"Primitives / frame: {Performance.GetMonitor(Performance.Monitor.RenderTotalPrimitivesInFrame)}");
        sb.AppendLine($"Objects / frame: {Performance.GetMonitor(Performance.Monitor.RenderTotalObjectsInFrame)}");
        sb.AppendLine($"Video memory used: {Performance.GetMonitor(Performance.Monitor.RenderVideoMemUsed) / (1024.0 * 1024.0):0.0} MB");
        sb.AppendLine($"Texture memory used: {Performance.GetMonitor(Performance.Monitor.RenderTextureMemUsed) / (1024.0 * 1024.0):0.0} MB");
        sb.AppendLine($"Process time: {Performance.GetMonitor(Performance.Monitor.TimeProcess) * 1000.0:0.00} ms");
        sb.AppendLine($"Physics process time: {Performance.GetMonitor(Performance.Monitor.TimePhysicsProcess) * 1000.0:0.00} ms");
        if (Actors != null) sb.AppendLine($"World actors: {Actors.ActorCount}, distant/dead animation paused: {Actors.SleepingCount}. Attacks clip / procedural: {Actors.NativeAttacks} / {Actors.FallbackAttacks}, arm poses: {Actors.SwingPoses}");
        sb.AppendLine($"Spell effects: {Feedback.Matches} names matched, {Feedback.ParticlesStarted} emitters played");
        sb.AppendLine($"Floor queries: {_world.FloorSamples}, avg triangles tested: {_world.FloorCandidates / Math.Max(1.0, _world.FloorSamples):0.0} of {_world.CollisionFaceCount}");
        sb.AppendLine($"Benchmark mobs: near={_world.Mobs.NearCount} far={_world.Mobs.FarCount} nearAnimating={_world.Mobs.NearAnimationCount}");
        sb.AppendLine($"Window size: {DisplayServer.WindowGetSize()}  Screen: {DisplayServer.ScreenGetSize()}  UI scale: {Settings.UiScalePercent}%");
        sb.AppendLine();
        sb.AppendLine("=== SETTINGS ===");
        sb.AppendLine($"Fullscreen={Settings.Fullscreen} VSync={Settings.VSync} Shadows={Settings.SunShadows} Preset={GraphicsPreset.Of(Settings)?.Name ?? "Custom"} EdgeSmoothing={Settings.EdgeSmoothing} {Settings.Effects} RenderScale={Settings.RenderScalePercent}%");
        sb.AppendLine($"FOV={Settings.FovDegrees:0} ViewDistance={Settings.ViewDistanceMeters:0}m AnimationDistance={Settings.AnimationDistanceMeters:0}m MaxFps={Settings.MaxFps} ShowFps={Settings.ShowFps} MasterVolume={Settings.MasterVolumePercent}%");
        sb.AppendLine($"RecenterOnForward={Settings.RecenterOnForward}");
        sb.AppendLine($"UI scale={Settings.UiScalePercent}%");
        sb.AppendLine($"Command line: shadows={_opts.Shadows} vsync={_opts.Vsync} near={_opts.NearLimit} mobs={_opts.Mobs} zone={_opts.Zone ?? "(default)"}");
        sb.AppendLine();
        sb.AppendLine("=== MACHINE ===");
        sb.AppendLine($"OS: {OS.GetName()} {OS.GetVersion()}");
        sb.AppendLine($"CPU: {OS.GetProcessorName()} ({OS.GetProcessorCount()} threads)");
        sb.AppendLine($"GPU: {RenderingServer.GetVideoAdapterVendor()} {RenderingServer.GetVideoAdapterName()}");
        sb.AppendLine($"Render method: {ProjectSettings.GetSetting("rendering/renderer/rendering_method")}  Display server: {DisplayServer.GetName()}");
        sb.AppendLine($"Engine: {Engine.GetVersionInfo()["string"]}  .NET: {System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription}");
        sb.AppendLine();
        sb.AppendLine("=== GAMEPLAY / WORLD ===");
        sb.AppendLine($"Character: {Character.Name} Lv {Character.Level} {Character.Race} {Character.Class}  zone={_world.ZoneCode} ({_world.Meta.ZoneName})");
        if (player != null) sb.AppendLine($"Player position: ({player.GlobalPosition.X:0.00}, {player.GlobalPosition.Y:0.00}, {player.GlobalPosition.Z:0.00})");
        sb.AppendLine($"Target: {(TargetingSelf ? Character.Name : Target?.Name ?? "(none)")}  autoAttack={Combat.IsAutoAttacking}  casting={Combat.ActiveCast?.Name ?? "(none)"}");
        sb.AppendLine($"Known abilities: {Character.KnownAbilityIds.Count}  spellbook open={SpellBook.IsOpen}  sheet open={Sheet.IsOpen}");
        sb.AppendLine($"Weapon: key='{Equipment.WeaponKey}' style='{Equipment.WeaponStyle}' eqModel='{Equipment.ResolvedWeaponModel}' usingEq={Equipment.WeaponUsingEqModel} hasMesh={Equipment.HasWeaponMesh}");
        sb.AppendLine($"Armor texture overrides={Equipment.ArmorTextureCount} missing={Equipment.MissingArmorTextures} texture key: '{Equipment.ArmorTextureKey}' tint='{Equipment.ArmorTintHex}'");
        sb.AppendLine($"Zone content: {ZoneContentSummary}");
        sb.AppendLine($"Near mob template: {_world.NearTemplate.SourcePath}");
        sb.AppendLine($"Assets root: {_world.AssetsRoot ?? "(none)"}  Cache root: {_world.CacheRoot}");
        sb.AppendLine($"HUD: infoPanelVisible={_world.Hud.InfoPanel.Visible}  targetHintVisible={false}");
        sb.AppendLine();
        sb.AppendLine("=== ZONE RENDERING ===");
        ZoneCacheMeta zmeta = _world.Meta;
        int zmOpaque = 0, zmCutout = 0, zmBlend = 0, zmNoTexture = 0;
        var oddMaterials = new List<string>();
        foreach (MaterialMeta m in zmeta.Materials)
        {
            if (m.AlphaMode == MaterialAlphaModes.Cutout) zmCutout++;
            else if (m.AlphaMode == MaterialAlphaModes.Blend) zmBlend++;
            else zmOpaque++;
            bool hasTexture = !string.IsNullOrWhiteSpace(m.TextureFile) || !string.IsNullOrWhiteSpace(m.OriginalTexturePath);
            if (!hasTexture) zmNoTexture++;
            if (!hasTexture || m.AlphaMode != MaterialAlphaModes.Opaque)
            {
                string mode = m.AlphaMode == MaterialAlphaModes.Cutout ? "cutout" : m.AlphaMode == MaterialAlphaModes.Blend ? "blend" : "opaque";
                oddMaterials.Add($"#{m.Id} '{m.Name}' {mode}{(hasTexture ? "" : " NO-TEXTURE")}");
            }
        }
        sb.AppendLine($"Zone bounds: {zmeta.Bounds.MaxX - zmeta.Bounds.MinX:0} x {zmeta.Bounds.MaxY - zmeta.Bounds.MinY:0} x {zmeta.Bounds.MaxZ - zmeta.Bounds.MinZ:0} m; " +
            $"cells={zmeta.Cells.Count} blocks={_world.Zone.BlockCount} pieces={_world.Zone.DrawCount} triangles={_world.Zone.Triangles}");
        sb.AppendLine($"Zone materials: {zmeta.Materials.Count} (opaque {zmOpaque}, cutout {zmCutout}, blend {zmBlend}, no-texture {zmNoTexture}); " +
            $"runtime textures={_world.TextureCount} fallbacks={_world.TextureFallbackCount}");
        if (oddMaterials.Count > 0)
            sb.AppendLine($"Non-opaque or textureless materials: {string.Join(", ", oddMaterials.Take(16))}{(oddMaterials.Count > 16 ? $" (+{oddMaterials.Count - 16} more)" : "")}");
        Vector3 camPos = _world.CameraRig.Camera.GlobalPosition;
        Vector3 focusPos = player != null ? player.GlobalPosition : camPos;
        int pCellX = (int)MathF.Floor(focusPos.X / zmeta.CellSize);
        int pCellZ = (int)MathF.Floor(focusPos.Z / zmeta.CellSize);
        var nearCells = new List<CellMeta>();
        foreach (CellMeta c in zmeta.Cells)
            if (System.Math.Abs(c.X - pCellX) <= 1 && System.Math.Abs(c.Z - pCellZ) <= 1) nearCells.Add(c);
        sb.AppendLine($"Camera ({camPos.X:0.0}, {camPos.Y:0.0}, {camPos.Z:0.0}); player cell ({pCellX},{pCellZ}); nearby cells: {nearCells.Count}");
        foreach (CellMeta c in nearCells.Take(9))
        {
            sb.AppendLine($"Cell ({c.X},{c.Z}) bounds y={c.Bounds.MinY:0}..{c.Bounds.MaxY:0}, {c.Lods.FirstOrDefault(l => l.Tier == 0)?.Triangles} triangles");
        }
        return sb.ToString();
    }

    private void RefreshHudNow()
    {
        _hudTimer = 0f;
        _world.Hud.RefreshVitals();
        _world.Hud.UpdateSongs(Combat.GetSongRow());
        UpdateTargetFrame();
    }

    internal void ShowMessage(string text, double seconds = 5.0)
    {
        if (string.IsNullOrWhiteSpace(text)) return;
        Say(ChatKind.System,text);
    }
}
