using System.Text;
using CampCheck.Diagnostics;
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
    private readonly CmdLineOptions _opts;
    private readonly CharacterDraft _draft;
    private readonly StartLocationDef _start;
    private readonly bool _startFallback;
    private readonly string _zoneNotice;
    private readonly Vector3 _spawnPosition;
    private readonly Dictionary<string, CombatMob> _combatMobs = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<int, SpawnedNpc> _candidateToNpc = new();
    private readonly Dictionary<string, int> _npcToCandidateId = new(StringComparer.OrdinalIgnoreCase);

    private const float AggroVerticalMeters = 2.5f;
    private const float ChaseSpeedMetersPerSecond = 1.8f;

    private bool _initialized;
    private int _nextMobId = 1;
    private float _reviveTimer;
    private float _hudTimer;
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

    public event Action<ZoneLineDef>? ZoneChangeRequested;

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
    }

    public void Initialize()
    {
        if (_initialized) return;
        _initialized = true;

        // ----- Character, auto-granted level 1 kit, starter gear and combat skills.
        Character = new CharacterState(_draft);
        ProgressionHelper.LearnAutoAbilities(Character);
        Character.SetEquipmentSet(GearTier.Starter);
        SkillDatabase.SetAllSkillsToCap(Character);

        // ----- Zone content and combat mobs.
        ZoneContentDef? zoneDef = ClassicZoneContentDatabase.GetZone(_world.ZoneCode);
        bool fallbackZone = zoneDef == null;
        ZoneContentDef def = zoneDef ?? BuildFallbackZone();
        float ox = _world.Meta.Focus.X;
        float oz = _world.Meta.Focus.Z;
        var focus = new Vector3(ox, _world.Meta.Focus.Y, oz);
        string placementNote = "";
        if (!fallbackZone)
        {
            EqZoneMapper? mapper = EqZoneMapper.TryLoad(_world.AssetsRoot, _world.ZoneCode, _world.Meta.UnitScale);
            if (mapper != null)
            {
                int placed = ZoneEqPlacement.Apply(def, mapper, focus, out int unresolved);
                placementNote = $"eqPlaced={placed} fallbackOffsets={unresolved}";
                GD.Print($"Camp Check: EQ placement for {_world.ZoneCode} via {Path.GetFileName(mapper.SourcePath)}: {placed} spawn/line/hall entries converted, {unresolved} kept at fallback offsets.");
            }
            else
            {
                placementNote = "eqRegions=missing";
                GD.Print($"Camp Check: no regions map for {_world.ZoneCode}; spawns use approximate offsets.");
            }
        }
        ZoneContentSummary = $"zone={def.ZoneCode} npcs={def.Npcs.Count} mobs={def.Npcs.FindAll(n => n.IsAttackable).Count} " +
                             $"quests={def.Quests.Count} roam={def.RoamPaths.Count} lines={def.ZoneLines.Count}" +
                             (placementNote.Length > 0 ? $" {placementNote}" : "");
        // Resolve saved occupants before building combat records and rendering any models.
        if (def.ZoneCode == "gfaydark" && !_opts.SelfTest && !_opts.SkipMenu && !_opts.Benchmark)
            _initialWorld = ReadWorld(WorldSave.DirectoryPath);
        int? SavedType(string id) => _initialWorld != null && _initialWorld.Actors.TryGetValue(id, out var state)
            ? state.OccupantType : null;
        Content = new ContentRuntime(def, ox, oz, GroundHeight, _world.Meta.Focus.Y,
            epic: OS.GetEnvironment("CAMP_CHECK_EPIC_SPAWNS") == "1", savedType: SavedType);

        Combat = new CombatEngine(Character, 20261221);
        if (_world.Player != null)
        {
            Vector3 p = _world.Player.GlobalPosition;
            Combat.SetPlayerPosition(p.X, p.Y, p.Z);
        }
        _candidateToNpc.Clear();
        _npcToCandidateId.Clear();
        _combatMobs.Clear();
        int index = 0;
        foreach (var npc in Content.Npcs) RegisterActor(npc, index++);

        Actors = new ContentWorldRenderer(Content, _world.NearTemplate, _world.AssetsRoot);
        Content.OccupantChanged += RefreshOccupant;
        _world.WorldRoot.AddChild(Actors);

        // ----- Player look: weapon mesh and armor tint from the equipped starter set.
        if (_world.Player != null)
        {
            Equipment = new PlayerEquipmentVisuals(_world.Player, _world.AssetsRoot);
            Equipment.Refresh(Character);
            Character.EquipmentChanged += () => { Equipment.Refresh(Character); Actors.InvalidateMarker(); };
        }

        // ----- UI overlays (children of this node so a zone change frees them together).
        Settings = new GameSettings();
        Escape = new EscapeMenuUI(Character, Settings);
        Sheet = new CharacterSheetUI(Character, _world.AssetsRoot);
        ActionBar = new ActionBarUI(Character, Combat);
        Dialog = new DialogOverlay(Content);
        Journal = new QuestJournalUI(Content,Character);
        Vendor = new SpellVendorUI(Character, Combat);
        SpellBook = new SpellBookUI(Character);
        UiEdit = new UiEditController();
        Escape.DiagnosticsReportProvider = BuildDiagnosticsReport;
        AddChild(Escape);
        AddChild(Sheet);
        AddChild(ActionBar);
        InitializeChat();
        Loot=new LootLedger(Character,Combat);
        LootPanel=new LootWindow(Loot);
        AddChild(LootPanel);
        Loot.Created+=Actors.ShowCorpse;
        Loot.Collected+=Actors.RemoveCorpse;
        Loot.Message+=text=>Say(ChatKind.Loot,text);
        Loot.Changed+=()=>{
            WorldChanged?.Invoke();
            Sheet.UpdateBag();
            if(LootPanel.Visible) LootPanel.RefreshList();
        };
        Content.NpcKilled+=(npc,_)=>{
            Loot.Kill(npc,npc.Def.CoinRewardCopper);
            LootPanel.Open();
        };
        Sheet.OpenLoot+=()=>LootPanel.Open();
        Sheet.InventoryChanged+=()=>WorldChanged?.Invoke();
        Sheet.CreditSale=value=>{
            if(value<=0 || value>int.MaxValue-Combat.CoinsCopper) return false;
            Combat.AddCoins(value);
            Say(ChatKind.Loot,$"Sold for {Currency.Format(value)}.");
            return true;
        };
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
        Sheet.OpenJournal += () => Journal.Open();
        AddChild(SpellBook);
        AddChild(Dialog);
        AddChild(Journal);
        AddChild(Vendor);
        AddChild(UiEdit);

        Feedback = new CombatFeedback(_world,this);
        AddChild(Feedback);
        WireEvents();
        RegisterEditablePanels();
        _world.Hud.EnableWindowHandles();
        _world.Hud.ExtendedTargetSelected += id =>
        {
            if (Content.FindNpc(id) is { IsAlive:true } npc) SelectTarget(npc);
        };

        // ----- Initial HUD state and graphics settings.
        _world.Hud.SetCharacter(Character, _world.AssetsRoot);
        _world.Hud.SetLocation(_world.Meta.ZoneName, _start.CityName, _startFallback ? "start zone not converted" : _start.GuildHallName);
        string notice = _zoneNotice;
        if (_startFallback)
            notice = $"Start zone {_start.ZoneName} ({_start.ZoneCode}) is not converted; spawned in {_world.Meta.ZoneName}. Bake {_start.ZoneCode} with the converter to start there.";
        _world.Hud.SetZoneNotice(notice);
        Escape.RefreshDebugLabels();
        Settings.Changed += ApplySettings;
        Settings.Apply();
        ApplySettings();
        RefreshHudNow();

        if (_world.Player != null) _world.Player.InputEnabled = true;
        GD.Print($"CAMP_CHECK_GAMEPLAY_READY name={Character.Name} race={Character.Race} class={Character.Class} level={Character.Level} " +
                 $"zone={_world.ZoneCode} content=[{ZoneContentSummary}] abilities={Character.KnownAbilityIds.Count} gear={Character.EquippedItemIds.Count} " +
                 $"startFallback={_startFallback} guildHall=\"{_start.GuildHallName}\"");
        if (_startFallback)
            GD.PushWarning("Camp Check: " + notice);
        ShowMessage($"Welcome to {_world.Meta.ZoneName}, {Character.Name}. Press H at your guild master, Tab to target, Q to attack.");
    }

    private float GroundHeight(float x, float z, float hintY)
    {
        if (_world.ZoneCode == "gfaydark" && float.IsFinite(hintY))
            return _world.ClosestFloor(x, z, hintY, hintY > 14f ? 2.5f : 10f);
        float fallback = _world.Meta.Focus.Y;
        if (!_world.Map.Contains(x, z)) return fallback;
        if (!float.IsNaN(hintY))
            return _world.SampleFloorNear(x, z, hintY, 10f, 8f, fallback);
        return _world.Map.SampleHeight(x, z, fallback);
    }

    private bool HasLineOfSight(SpawnedNpc npc, Vector3 playerPosition)
    {
        if (!IsInsideTree() || _world == null) return true;
        try
        {
            PhysicsDirectSpaceState3D space = _world.WorldRoot.GetWorld3D().DirectSpaceState;
            float height = npc.Def.HeightFeet > 0.25f ? npc.Def.HeightFeet * EqRaceHeights.CharacterMetersPerFoot : 1.8f;
            Vector3 from = new(npc.WorldX, npc.WorldY + MathF.Min(1.4f, MathF.Max(0.5f, height * 0.65f)), npc.WorldZ);
            Vector3 to = new(playerPosition.X, playerPosition.Y + 1.0f, playerPosition.Z);
            if (from.DistanceSquaredTo(to) < 1e-4f) return true;
            PhysicsRayQueryParameters3D query = PhysicsRayQueryParameters3D.Create(from, to, 1);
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

    /// <summary>Moves an aggroed mob toward the player on the same walkable surface (never off a platform edge).</summary>
    private void ChaseMob(SpawnedNpc npc, CombatMob mob, Vector3 playerPosition, float step)
    {
        float dx = playerPosition.X - npc.WorldX;
        float dz = playerPosition.Z - npc.WorldZ;
        float dy = playerPosition.Y - npc.WorldY;
        float planar = MathF.Sqrt(dx * dx + dz * dz);
        if (planar < 1.6f || MathF.Abs(dy) > AggroVerticalMeters) return;
        float move = MathF.Min(ChaseSpeedMetersPerSecond * step, planar - 1.4f);
        if (move <= 0f) return;
        float nx = npc.WorldX + dx / planar * move;
        float nz = npc.WorldZ + dz / planar * move;
        float ny = GroundHeight(nx, nz, npc.WorldY);
        if (MathF.Abs(ny - npc.WorldY) > 1.2f) return;
        npc.WorldX = nx; npc.WorldZ = nz; npc.WorldY = ny;
        npc.OffsetX = nx - Content.OriginX; npc.OffsetZ = nz - Content.OriginZ;
        npc.Yaw = MathF.Atan2(dx, dz);
        mob.X = nx; mob.Y = ny; mob.Z = nz; mob.Yaw = npc.Yaw;
    }

    private ZoneContentDef BuildFallbackZone()
    {
        string code = _world.ZoneCode;
        string cls = _draft.Class.ToString();
        string race = ClassicCharacterData.GetRace(_draft.Race).Name;
        float gx = _start.GuildHallOffsetX;
        float gz = _start.GuildHallOffsetZ;
        const string gmId = "npc_fallback_guildmaster";
        const string gmDialog = "dialog_fallback_gm";
        const string merchantId = "npc_fallback_merchant";
        const string merchantDialog = "dialog_fallback_merchant";
        const string mobA = "mob_fallback_a";
        const string mobB = "mob_fallback_b";
        const string questId = "quest_fallback_camp";
        const string roamId = "roam_fallback_a";

        var def = new ZoneContentDef
        {
            ZoneCode = code,
            ZoneName = _world.Meta.ZoneName,
            LevelRange = "1-5",
            CoverageNote = "No researched classic population exists for this zone code yet; using a generic starter camp with a class guild master, scroll merchant, quest and roaming mobs.",
            RoamPaths =
            {
                new RoamPathDef
                {
                    Id = roamId,
                    SpeedMetersPerSecond = 1.5f,
                    LoopMode = RoamLoopMode.Loop,
                    Points =
                    {
                        new PathPointDef { OffsetX = 26f, OffsetZ = 16f, WaitSeconds = 2f },
                        new PathPointDef { OffsetX = 38f, OffsetZ = 22f, WaitSeconds = 1f },
                        new PathPointDef { OffsetX = 34f, OffsetZ = 34f, WaitSeconds = 2f },
                        new PathPointDef { OffsetX = 22f, OffsetZ = 26f, WaitSeconds = 1f },
                    },
                },
            },
            Npcs =
            {
                new NpcDef
                {
                    Id = gmId, Name = $"{ClassicCharacterData.GetClass(_draft.Class).Name} Guild Master", Kind = NpcKind.GuildMaster,
                    Level = 10, MaxHp = 250, ModelCode = ClassicCharacterData.GetRace(_draft.Race).ModelCode(_draft.Gender), HeightFeet = ClassicCharacterData.GetRace(_draft.Race).HeightFeet,
                    IsGuildMaster = true, GuildClass = cls, DialogId = gmDialog, IsAttackable = false,
                    OffsetX = gx, OffsetZ = gz + 5.5f, QuestIds = { questId },
                },
                new NpcDef
                {
                    Id = merchantId, Name = "Guild Spell Merchant", Kind = NpcKind.Merchant, Level = 10, MaxHp = 150,
                    ModelCode = "hum", HeightFeet = 6f, DialogId = merchantDialog, SellsSpells = cls, IsAttackable = false,
                    OffsetX = gx + 5.5f, OffsetZ = gz + 1.5f,
                },
                new NpcDef
                {
                    Id = mobA, Name = "a stray orc pawn", Kind = NpcKind.Mob, Level = 1, MaxHp = 18, DamageMin = 1, DamageMax = 3,
                    AttackDelaySeconds = 2.4f, ModelCode = "orc", HeightFeet = 4.5f, IsAttackable = true, AggroRangeMeters = 8f,
                    XpReward = 10, CoinRewardCopper = 2, RoamPathId = roamId, OffsetX = 26f, OffsetZ = 16f,
                },
                new NpcDef
                {
                    Id = mobB, Name = "a forest rat", Kind = NpcKind.Mob, Level = 1, MaxHp = 14, DamageMin = 1, DamageMax = 2,
                    AttackDelaySeconds = 2.6f, ModelCode = "rat", HeightFeet = 1.5f, IsAttackable = true, AggroRangeMeters = 6f,
                    XpReward = 8, CoinRewardCopper = 1, OffsetX = 22f, OffsetZ = 40f,
                },
            },
            Dialogs =
            {
                new DialogNodeDef
                {
                    Id = gmDialog,
                    NpcText = $"Welcome, young {ClassicCharacterData.GetClass(_draft.Class).Name}. I am the {race} guild master here. The roads are not safe; prove yourself against the creatures outside the hall.",
                    Options =
                    {
                        new DialogOptionDef { Text = "I will clear the camp.", Action = DialogAction.AcceptQuest, QuestId = questId, NextNodeId = gmDialog },
                        new DialogOptionDef { Text = "I have cleared the camp.", Action = DialogAction.CompleteQuest, QuestId = questId, NextNodeId = gmDialog },
                        new DialogOptionDef { Text = "Farewell.", Action = DialogAction.End, NextNodeId = "" },
                    },
                },
                new DialogNodeDef
                {
                    Id = merchantDialog,
                    NpcText = "I keep the guild's spell and song scrolls. Show me your coin.",
                    Options =
                    {
                        new DialogOptionDef { Text = "Show me your scrolls.", Action = DialogAction.OpenVendor, NextNodeId = "" },
                        new DialogOptionDef { Text = "Maybe later.", Action = DialogAction.End, NextNodeId = "" },
                    },
                },
            },
            Quests =
            {
                new QuestDef
                {
                    Id = questId, Title = "Clear the Camp", GiverNpcId = gmId,
                    Summary = "Slay two creatures near the guild hall and report back to your guild master.",
                    Steps = { new QuestStepDef { Kind = QuestStepKind.KillMob, TargetId = mobA, Count = 1, Description = "Slay a stray orc pawn" },
                              new QuestStepDef { Kind = QuestStepKind.KillMob, TargetId = mobB, Count = 1, Description = "Slay a forest rat" } },
                    XpReward = 120, CoinRewardCopper = 25, MinLevel = 1,
                },
            },
        };
        return def;
    }

    private void WireEvents()
    {
        Character.LeveledUp += OnLeveledUp;
        Character.LevelChanged += OnLevelChanged;

        Escape.ResumeRequested += () => RefreshHudNow();
        Escape.SettingsChanged += () => RefreshHudNow();
        Escape.DebugModeChanged += SetDebugMode;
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
        Combat.CombatText += (mob,kind,value) =>
        {
            string subject=mob?.Name ?? (kind=="Pet" ? "Your pet" : Character.Name);
            Say(ChatKind.Combat,kind=="Miss" ? $"Attack missed {subject}." : $"{subject} · {kind} {value:+#;-#;0}");
        };
        Content.DialogChanged += () =>
        {
            if (Content.DialogNpc is {} speaker && Content.DialogNode is {} node)
                Say(ChatKind.Say,$"{speaker.Name} says, “{node.NpcText}”");
        };
        Combat.MobKilled += OnMobKilled;
        Combat.PlayerDied += OnPlayerDied;
        Combat.DamageDealt += OnDamageDealt;
        Combat.MobSwung += mob => Actors.PlayOneShot(mob.DefId, AvatarAnimState.Attack);
        Combat.DamageReceived += OnDamageReceived;
        Combat.AbilityLearned += _ => { ActionBar.Refresh(); Sheet.Refresh(); };
        Combat.SkillRaised += (skill, value) => ShowMessage($"{skill} raised to {value}.");

        Content.Message += text => ShowMessage(text);
        Content.QuestAccepted += quest => { Say(ChatKind.Quest,$"Quest accepted: {quest.Title}. Press J to open your journal."); Journal.Refresh(); };
        Content.QuestProgress += (entry, step) =>
            Say(ChatKind.Quest,$"{entry.Def.Title}: {step.Def.Description} ({step.Current}/{Math.Max(1, step.Def.Count)})");
        Content.QuestCompleted += OnQuestCompleted;
        Content.VendorRequested += OnVendorRequested;

        Vendor.Message += text => ShowMessage(text);
        Vendor.ScrollPurchased += abilityId =>
        {
            AbilityDef? ability = AbilityDatabase.Get(abilityId);
            ActionBar.Refresh();
            ShowMessage($"You purchased the scroll of {ability?.Name ?? abilityId}.");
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
        TryRegister("sheet", "Character Sheet", Sheet.GetNodeOrNull<Control>("CharacterSheetRoot"));
        TryRegister("escape", "Escape Menu", Escape.GetNodeOrNull<Control>("EscapeRoot"));
        TryRegister("vendor", "Spell Vendor", Vendor.GetNodeOrNull<Control>("SpellVendorRoot"));
        TryRegister("spellbook", "Spell Book", SpellBook.GetNodeOrNull<Control>("SpellBookRoot"));
    }

    private void TryRegister(string id, string displayName, Control? control)
    {
        if (control == null) return;
        try { UiEdit.Register(id, displayName, control); }
        catch (Exception ex) { GD.PushWarning($"Camp Check UI edit: could not register '{id}': {ex.Message}"); }
    }

    // ------------------------------------------------------------------------------------------------ events

    private void OnLeveledUp(int level)
    {
        ProgressionHelper.LearnAutoAbilities(Character);
        ActionBar.Refresh();
        Sheet.Refresh();
        Escape.RefreshDebugLabels();
        RefreshHudNow();
        ShowMessage($"You have reached level {level}! Open your spell book (V) to assign new abilities.");
    }

    private void OnLevelChanged(int level)
    {
        ProgressionHelper.LearnAutoAbilities(Character);
        ActionBar.Refresh();
        Sheet.Refresh();
        Escape.RefreshDebugLabels();
        RefreshHudNow();
    }

    private void OnDebugLevelChanged(int level)
    {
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
        if (_world.Player != null && Combat.IsAutoAttacking && Time.GetTicksMsec() / 1000.0 - _lastCombatAnim > 0.25)
        {
            _lastCombatAnim = Time.GetTicksMsec() / 1000.0;
            _world.Player.PlayOneShot(AvatarAnimState.Attack);
        }
        _hudTimer = 1f;
    }

    private void OnDamageReceived(CombatMob mob, int amount)
    {
        _world.Player?.PlayOneShot(AvatarAnimState.Damage);
        _hudTimer = 1f;
    }

    private void OnMobKilled(CombatMob mob)
    {
        SpawnedNpc? npc = Content.FindNpc(mob.DefId);
        if (npc != null)
        {
            if (Content.NotifyNpcKilled(npc.Def.Id, Character.Name)) WorldChanged?.Invoke();
            if (Target != null && string.Equals(Target.Def.Id, npc.Def.Id, StringComparison.OrdinalIgnoreCase))
                SelectTarget(null, announce: false);
        }
        _hudTimer = 1f;
    }

    private void OnPlayerDied()
    {
        Macros.Stop();
        _reviveTimer = 2.5f;
        if (_world.Player != null)
        {
            _world.Player.InputEnabled = false;
            _world.Player.PlayOneShot(AvatarAnimState.Death);
        }
        if (Combat.IsAutoAttacking) Combat.StopAutoAttack();
        ShowMessage("You have been slain! Returning to your guild hall...", 4.0);
        _hudTimer = 1f;
    }

    private void OnQuestCompleted(QuestDef quest, QuestReward reward)
    {
        Character.CompleteQuest(quest.Id);
        if (reward.Xp > 0) Character.AddExperience(reward.Xp);
        if (reward.CoinCopper > 0) Combat.AddCoins(reward.CoinCopper);
        var itemNames = new List<string>();
        foreach (string id in reward.ItemIds)
        {
            ItemDef? item = ItemDatabase.Get(id);
            if (item != null) { Character.Inventory.Grant(id); itemNames.Add(item.Name); }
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
        string cls = npc.Def.SellsSpells ?? "";
        if (string.IsNullOrWhiteSpace(cls))
        {
            ShowMessage($"{npc.Name} has nothing to sell.");
            return;
        }
        if (!SpellVendorUI.ClassHasVendorScrolls(cls))
        {
            ShowMessage($"{npc.Name} sells spells, but {Character.ClassName}s have no vendor scrolls.");
            return;
        }
        Vendor.PayCoins = Combat.TrySpendCoins;
        Vendor.Open(cls, npc.Name);
        if (Vendor.Items.Count == 0)
            ShowMessage($"{npc.Name} has no scrolls for your level yet (vendor scrolls start above level {ClassicLeveling.AutoGrantMaxLevel}).");
    }

    // ------------------------------------------------------------------------------------------------ targeting

    private void SelectTarget(SpawnedNpc? npc, bool announce = true, bool self = false)
    {
        if (npc != null && !npc.IsAlive) npc = null;
        if (ReferenceEquals(Target, npc) && TargetingSelf == self)
        {
            UpdateTargetFrame();
            return;
        }
        Target = npc;
        TargetingSelf = self;
        if (Actors != null) Actors.SetTarget(npc, self ? _world.Player : null);
        if (npc != null && npc.Def.IsAttackable && _combatMobs.TryGetValue(npc.Def.Id, out CombatMob? mob) && mob.IsAlive)
        {
            Combat.SetTarget(mob);
        }
        else
        {
            Combat.SetTarget(null);
        }
        UpdateTargetFrame();
        if (announce && npc != null)
            ShowMessage(npc.Def.IsAttackable ? $"Target: {npc.Name} (Lv {npc.Def.Level})" : $"Target: {npc.Name}");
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
            if (!npc.IsAlive) continue;
            if (!_npcToCandidateId.TryGetValue(npc.Def.Id, out int id)) continue;
            bool inCombat = npc.Def.IsAttackable && _combatMobs.TryGetValue(npc.Def.Id, out CombatMob? cm) && cm.Aggroed;
            candidates.Add(new TargetCandidate
            {
                Id = id, Name = npc.Name, X = npc.WorldX, Y = npc.WorldY, Z = npc.WorldZ,
                IsAlive = true, IsAttackable = npc.Def.IsAttackable, IsNpc = !npc.Def.IsAttackable, InCombat = inCombat,
            });
        }
        int currentId = -1;
        if (Target != null && _npcToCandidateId.TryGetValue(Target.Def.Id, out int targetCid)) currentId = targetCid;
        Vector3 camPos = _world.CameraRig.Camera.GlobalPosition;
        float yaw = _world.CameraRig.Yaw;
        float fx = -MathF.Sin(yaw);
        float fz = -MathF.Cos(yaw);
        TargetCandidate? pick = TabTargetSelector.PickNext(candidates, currentId, camPos.X, camPos.Z, fx, fz, 70f);
        if (pick == null)
        {
            ShowMessage("No targets within range.");
            return false;
        }
        if (!_candidateToNpc.TryGetValue(pick.Id, out SpawnedNpc? next)) return false;
        SelectTarget(next);
        return true;
    }

    private void TrySelectByClick(Vector2 screenPos)
    {
        if (Actors.PickVisible(_world.CameraRig.Camera, screenPos) is { } npc)
            SelectTarget(npc);
    }

    private void UpdateTargetFrame()
    {
        CombatMob? mob = null;
        if (Target is { IsAlive:true }) _combatMobs.TryGetValue(Target.Id,out mob);
        _world.Hud.UpdateTargets(Target,mob,Combat,Actors,TargetingSelf);
    }

    // ------------------------------------------------------------------------------------------------ input

    public override void _UnhandledInput(InputEvent @event)
    {
        if (!_initialized) return;
        if (@event is InputEventMouseButton mb && mb.Pressed && mb.ButtonIndex == MouseButton.Left)
        {
            if (!UiEdit.IsEditing && !Escape.IsOpen && !Input.IsMouseButtonPressed(MouseButton.Right)) TrySelectByClick(mb.Position);
            return;
        }
        if (@event is not InputEventKey key || !key.Pressed || key.Echo) return;
        if (UiEdit.IsEditing) return; // K/Esc and edit input belong to UiEditController.
        Key code = key.PhysicalKeycode != Key.None ? key.PhysicalKeycode : key.Keycode;
        if (code == Key.None) code = key.Keycode;
        if (GetViewport().GuiGetFocusOwner() is LineEdit or TextEdit) return;
        if (CanUseWorldInput() && !key.CtrlPressed && !key.AltPressed &&
            (code is Key.Enter or Key.KpEnter or Key.Slash || key.Unicode == '/'))
        {
            Chat.Begin(code is Key.Enter or Key.KpEnter ? "" : "/");
            UpdateInputState();
            GetViewport().SetInputAsHandled();
            return;
        }

        if (code == Key.F8 && Escape.DebugEnabled && !Escape.Visible && DebugTools != null)
        {
            DebugTools.Visible = !DebugTools.Visible;
            GetViewport().SetInputAsHandled();
            return;
        }
        if (code == Key.Escape)
        {
            HandleEscape();
            GetViewport().SetInputAsHandled();
            return;
        }
        if (code is Key.M or Key.E or Key.V or Key.J)
        {
            switch (code)
            {
                case Key.M: _world.Hud.ToggleWorldMap(); break;
                case Key.E: Sheet.Toggle(); break;
                case Key.V: SpellBook.Toggle(); break;
                case Key.J: Journal.Toggle(); break;
            }
            GetViewport().SetInputAsHandled();
            return;
        }
        if (!CanUseWorldInput()) return;

        switch (code)
        {
            case Key.F1:
                SelectTarget(null, self: true);
                GetViewport().SetInputAsHandled();
                break;
            case Key.Tab:
                if (CycleTarget()) GetViewport().SetInputAsHandled();
                break;
            case Key.H:
                TryTalkToTarget();
                GetViewport().SetInputAsHandled();
                break;
            case Key.Q:
            case Key.F:
                ToggleAutoAttack();
                GetViewport().SetInputAsHandled();
                break;
            case Key.X:
                ToggleSit();
                GetViewport().SetInputAsHandled();
                break;
            case Key.Z:
                ToggleCrouch();
                GetViewport().SetInputAsHandled();
                break;
        }
    }

    private bool CanUseWorldInput()
        => !UiEdit.IsEditing && !Escape.IsOpen && !Dialog.IsShowing;

    internal DebugWindow? DebugTools { get; private set; }
    internal event Action<CharacterDraft>? DebugCharacterRequested;
    internal event Action<EqZoneRef>? DebugTravelRequested;
    private bool _resumeDebug;
    // Escape temporarily hides the panel while the player chooses Exit to Character Select.
    internal bool DebugPanelOpen => Escape.Visible ? _resumeDebug : DebugTools?.Visible == true;

    private void SetDebugMode(bool enabled)
    {
        _world.Player?.SetDebugMovement(enabled, enabled);
        _resumeDebug = enabled;
        if (enabled && DebugTools == null)
        {
            DebugTools = new DebugWindow(_world, _draft);
            DebugTools.PlayerProtectionChanged += on => Character.DebugUnkillable = on;
            DebugTools.Spawn += SpawnDebugMob;
            DebugTools.ChangeCharacter += next => DebugCharacterRequested?.Invoke(next);
            DebugTools.Travel += zone => DebugTravelRequested?.Invoke(zone);
            AddChild(DebugTools);
        }
        if (!enabled)
        {
            DebugTools?.SetProtection(false, false);
            foreach (var mob in _combatMobs.Values) mob.DebugUnkillable = false;
        }
        if (DebugTools != null) DebugTools.Visible = enabled && !Escape.Visible;
    }

    private void RefreshOccupant(SpawnedNpc npc)
    {
        if (_combatMobs.TryGetValue(npc.Id, out var mob))
        {
            mob.Name = npc.Name;
            mob.Level = Math.Max(1, npc.Def.Level);
            mob.MaxHp = Math.Max(1, npc.MaxHp);
            mob.Ac = 8 + mob.Level * 8;
            mob.DamageMin = Math.Max(1, npc.Def.DamageMin);
            mob.DamageMax = Math.Max(1, npc.Def.DamageMax);
            mob.AttackDelaySeconds = npc.Def.AttackDelaySeconds > .2f ? npc.Def.AttackDelaySeconds : 2.5f;
            // The normal respawn sync reinstates this combat slot after death.
        }
        Actors.ReplaceActor(npc);
        WorldChanged?.Invoke();
    }

    private void RegisterActor(SpawnedNpc npc, int index)
    {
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
                Ac = 8 + Math.Max(1, npc.Def.Level) * 8,
                DamageMin = Math.Max(1, npc.Def.DamageMin),
                DamageMax = Math.Max(1, npc.Def.DamageMax),
                AttackDelaySeconds = npc.Def.AttackDelaySeconds > 0.2f ? npc.Def.AttackDelaySeconds : 2.5f,
                IsNpc = true,
                IsAttackable = true,
                XpReward = npc.Def.XpReward,
                CoinReward = npc.Def.CoinRewardCopper,
                X = npc.WorldX,
                Y = npc.WorldY,
                Z = npc.WorldZ,
                Yaw = npc.Yaw,
            };
            _combatMobs[npc.Def.Id] = mob;
            Combat.AddMob(mob);
        }
        else
        {
            candidateId = 100000 + index;
        }
        _npcToCandidateId[npc.Def.Id] = candidateId;
        _candidateToNpc[candidateId] = npc;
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
        RegisterActor(npc, Content.Npcs.Count - 1);
        _combatMobs[npc.Id].DebugUnkillable = DebugTools?.ProtectSpawns == true;
        Actors.SpawnActor(npc);
        SelectTarget(npc, false);
        DebugTools?.Report($"Spawned {npc.Name}.");
        WorldChanged?.Invoke();
    }

    private void HandleEscape()
    {
        if (Escape.IsOpen)
        {
            if (Escape.IsOptionsOpen) Escape.CloseOptions();
            else Escape.Close();
        }
        else
        {
            var windows = new (bool Open,int Layer,Action Close)[] {
                (LootPanel.Visible,LootPanel.Layer,LootPanel.Close),
                (MacroEditor.Visible,MacroEditor.Layer,MacroEditor.Close),
                (DebugTools?.Visible == true, 23, () => DebugTools?.Hide()),
                (Vendor.IsOpen,Vendor.Layer,Vendor.Close),
                (Sheet.IsOpen,Sheet.Layer,Sheet.Close),
                (SpellBook.IsOpen,SpellBook.Layer,SpellBook.Close),
                (Journal.IsOpen,Journal.Layer,Journal.Close),
                (Dialog.IsShowing,Dialog.Layer,Dialog.CloseDialog),
                (_world.Hud.WorldMapVisible,_world.Hud.WorldMapOverlay.GetCanvasLayerNode().Layer,()=>_world.Hud.ToggleWorldMap())
            };
            var top = windows.Where(w=>w.Open).OrderByDescending(w=>w.Layer).FirstOrDefault();
            if (top.Close != null) top.Close();
            else if (Target != null || TargetingSelf) SelectTarget(null, announce: false);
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
            ShowMessage("You have no target. Press Tab or click a mob first.");
            return;
        }
        if (!Target.Def.IsAttackable)
        {
            ShowMessage($"{Target.Name} is not an attackable enemy.");
            return;
        }
        if (!_combatMobs.TryGetValue(Target.Def.Id, out CombatMob? mob) || !mob.IsAlive)
        {
            ShowMessage("Your target is already dead.");
            return;
        }
        if (_world.Player != null)
        {
            Vector3 pp = _world.Player.GlobalPosition;
            _world.Player.FaceDirection(new Vector3(Target.WorldX - pp.X, 0f, Target.WorldZ - pp.Z));
        }
        if (Combat.StartAutoAttack())
        {
            _world.Player?.SetCombat(true);
            ShowMessage($"Attacking {mob.Name}!");
        }
        _hudTimer = 1f;
    }

    private void TryTalkToTarget()
    {
        if (Target == null) { ShowMessage("Target an NPC first (Tab or click), then press H."); return; }
        if (Target.Def.IsAttackable) { ShowMessage("You cannot talk to a hostile mob."); return; }
        if (string.IsNullOrWhiteSpace(Target.Def.DialogId)) { ShowMessage($"{Target.Name} has nothing to say."); return; }
        if (_world.Player != null)
        {
            Vector3 pp = _world.Player.GlobalPosition;
            float dx = Target.WorldX - pp.X;
            float dz = Target.WorldZ - pp.Z;
            if (dx * dx + dz * dz > 14f * 14f) { ShowMessage($"Move closer to {Target.Name} to talk."); return; }
        }
        IReadOnlyList<DialogOptionView>? options = Content.StartDialog(Target.Def.Id);
        if (options == null) ShowMessage($"{Target.Name} has nothing to say.");
        _hudTimer = 1f;
    }

    private void ToggleSit()
    {
        if (_world.Player == null || !Character.IsAlive) return;
        bool sit = !_world.Player.IsSitting;
        _world.Player.SetSitting(sit);
        ShowMessage(sit ? "You sit down and rest." : "You stand up.");
    }

    private void ToggleCrouch()
    {
        if (_world.Player == null || !Character.IsAlive) return;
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
        for (int i = 0; i < steps; i++) Tick(seconds / Math.Max(1, steps));
    }

    // ------------------------------------------------------------------------------------------------ tick

    public void Tick(double delta)
    {
        if (!_initialized) return;
        float step = (float)Math.Min(delta, 0.25);
        if (step <= 0f) return;
        PlayerController? player = _world.Player;
        Content.Tick(step);
        if (Character.IsAlive) Macros.Tick(delta,Combat.IsCasting);
        else Macros.Stop();

        Vector3 pp = player != null ? player.GlobalPosition : new Vector3(_world.Meta.Focus.X, _world.Meta.Focus.Y, _world.Meta.Focus.Z);
        Combat.SetPlayerPosition(pp.X, pp.Y, pp.Z);
        if (player != null)
        {
            Vector3 planarVel = new(player.Velocity.X, 0f, player.Velocity.Z);
            Combat.PlayerMoving = planarVel.LengthSquared() > 0.09f;
            player.MoveSpeedMetersPerSecond = Character.RunSpeedMetersPerSecond;
        }

        // Keep the combat mobs and runtime spawns in sync (health, position, respawn, proximity aggro).
        foreach (KeyValuePair<string, CombatMob> pair in _combatMobs)
        {
            SpawnedNpc? npc = Content.FindNpc(pair.Key);
            CombatMob mob = pair.Value;
            if (npc == null) continue;
            mob.X = npc.WorldX; mob.Y = npc.WorldY; mob.Z = npc.WorldZ; mob.Yaw = npc.Yaw;
            if (npc.IsAlive && mob.Hp <= 0)
            {
                mob.Hp = Math.Max(1, npc.Def.MaxHp);
                mob.Effects.Clear();
                mob.Aggroed = false;
                mob.AggroPet = false;
                mob.AttackTimer = 0.8f;
                Combat.AddMob(mob);
            }
            if (npc.IsAlive && mob.IsAlive) npc.CurrentHp = mob.Hp;
            if (!npc.IsAlive || !mob.IsAlive || !Character.IsAlive || Combat.IsFeigned || _reviveTimer > 0f)
            {
                if (mob.Aggroed) { mob.Aggroed = false; mob.AttackTimer = 0.8f; }
                continue;
            }
            if (npc.IsAlive && mob.IsAlive && Character.IsAlive && !Combat.IsFeigned && _reviveTimer <= 0f)
            {
                float aggro = npc.Def.AggroRangeMeters > 0.1f ? npc.Def.AggroRangeMeters : 8f;
                float dx = npc.WorldX - pp.X;
                float dz = npc.WorldZ - pp.Z;
                float dy = npc.WorldY - pp.Y;
                float planar = MathF.Sqrt(dx * dx + dz * dz);
                if (!mob.Aggroed)
                {
                    // 3D aggro: inside the aggro radius, close in height, and an unobstructed line of sight
                    // (zone collision on layer 1 blocks trees, platforms and walls).
                    if (mob.AggroTargetId != -1 && planar <= aggro && MathF.Abs(dy) <= AggroVerticalMeters && HasLineOfSight(npc, pp))
                    {
                        mob.Aggroed = true;
                        mob.AttackTimer = MathF.Max(mob.AttackTimer, 1.0f);
                        ShowMessage($"{npc.Name} attacks you!", 4.0);
                    }
                }
                else if (planar > aggro * 2.5f + 8f || MathF.Abs(dy) > AggroVerticalMeters + 2.5f)
                {
                    // Leash: drop aggro once the player is far away or on another level (for example a platform above).
                    mob.Aggroed = false;
                    mob.AttackTimer = 0.8f;
                }
                else
                {
                    ChaseMob(npc, mob, pp, step);
                }
            }
        }

        if (Character.IsAlive && _reviveTimer <= 0f)
        {
            Combat.Tick(step);
            if (player != null) UpdateCastAnimation(player);
            CheckZoneLines(pp);
        }
        else
        {
            HandleRevive(step);
        }

        if (Target != null && !Target.IsAlive)
        {
            string deadName = Target.Name;
            SelectTarget(null, announce: false);
            ShowMessage($"{deadName} is dead.");
        }

        _world.Hud.SetAutoAttack(Combat.IsAutoAttacking);
        player?.SetCombat(Combat.IsAutoAttacking);
        ulong actorStart = Time.GetTicksUsec();
        if (Actors != null) Actors.Sync(step, _world.CameraRig.Camera.GlobalPosition);
        ActorSyncMs = (Time.GetTicksUsec() - actorStart) / 1000.0;
        UpdateInputState();
        Equipment?.SyncPivot();

        _hudTimer += step;
        if (_hudTimer >= 0.1f) RefreshHudNow();
    }

    private void UpdateCastAnimation(PlayerController player)
    {
        if (Combat.IsCasting && Combat.ActiveCast != null && Character.IsAlive)
        {
            AbilityDef cast = Combat.ActiveCast;
            bool movingSong = cast.Kind == AbilityKind.Song && Combat.PlayerMoving;
            if (movingSong)
            {
                if (player.CurrentState is AvatarAnimState.Cast or AvatarAnimState.InstrumentPercussion or AvatarAnimState.InstrumentStrings or AvatarAnimState.InstrumentBrass)
                    player.ClearForcedState();
                return;
            }
            AvatarAnimState want = AvatarAnimState.Cast;
            if (cast.Kind == AbilityKind.Song)
            {
                want = cast.InstrumentType switch
                {
                    BardInstrument.Percussion => AvatarAnimState.InstrumentPercussion,
                    BardInstrument.Stringed => AvatarAnimState.InstrumentStrings,
                    BardInstrument.Brass => AvatarAnimState.InstrumentBrass,
                    _ => AvatarAnimState.Cast,
                };
            }
            if (player.CurrentState != want) player.PlayState(want);
        }
        else if (player.CurrentState is AvatarAnimState.Cast or AvatarAnimState.InstrumentPercussion or AvatarAnimState.InstrumentStrings or AvatarAnimState.InstrumentBrass)
        {
            player.ClearForcedState();
        }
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
        if (_reviveTimer > 0f) return;
        _reviveTimer = 0f;
        Character.RestoreAll();
        if (player != null)
        {
            player.TeleportTo(_spawnPosition);
            player.Revive();
        }
        Combat.NotifyPlayerRevived();
        ResetAfterRevive();
        SelectTarget(null, announce: false);
        ShowMessage("You awaken at your guild hall, alive again.", 4.0);
        RefreshHudNow();
    }

    private void ResetAfterRevive()
    {
        Combat.NotifyPlayerRevived();
        foreach (KeyValuePair<string, CombatMob> pair in _combatMobs)
        {
            SpawnedNpc? npc = Content.FindNpc(pair.Key);
            CombatMob mob = pair.Value;
            mob.Effects.Clear();
            mob.Aggroed = false;
            mob.AggroPet = false;
            if (npc == null || !npc.IsAlive) { mob.Hp = 0; continue; }
            mob.Hp = Math.Max(1, npc.Def.MaxHp);
            npc.CurrentHp = mob.Hp;
            Combat.AddMob(mob);
        }
        _world.Player?.SetCombat(false);
    }

    private void CheckZoneLines(Vector3 pp)
    {
        ZoneLineDef? line = Content.CheckZoneLines(pp.X, pp.Z);
        if (line == null) return;
        string to = EqAssetsIndex.CleanKey(line.ToZone);
        if (!CacheLayout.IsCacheCurrent(_world.CacheRoot, to))
        {
            string msg = $"Zone line to {line.ToZoneName} ({to}) — that zone is not converted yet.";
            if (msg != _lastZoneMsg)
            {
                _lastZoneMsg = msg;
                ShowMessage(msg, 5.0);
            }
            GD.Print($"Camp Check: zone line {line.Id} -> {to} (not converted)");
            return;
        }
        ShowMessage($"Crossing into {line.ToZoneName}...", 3.0);
        GD.Print($"Camp Check: zone line {line.Id} -> {to}");
        ZoneChangeRequested?.Invoke(line);
    }

    private void UpdateInputState()
    {
        var focus=GetViewport().GuiGetFocusOwner();
        bool typing = focus is LineEdit or TextEdit && focus.IsVisibleInTree();
        if (_world.Player != null)
        {
            bool canMove = !typing && Character.IsAlive && _reviveTimer <= 0f &&
                           !Character.IsStunned && !Character.IsMezzed && !Character.IsRooted && !Character.IsFeared;
            _world.Player.InputEnabled = canMove;
            if (!canMove && !typing) _world.CameraRig.ReleaseDrag();
        }
        if (ActionBar != null) ActionBar.HotkeysEnabled = !typing && !Escape.IsOpen && !UiEdit.IsEditing && !Dialog.IsShowing && Character.IsAlive && _reviveTimer <= 0f;
    }

    private void ApplySettings()
    {
        if (Settings == null || _world == null) return;
        _world.CameraRig.RecenterOnForward = Settings.RecenterOnForward;
        _world.Sun.ShadowEnabled = Settings.Shadows;
        Camera3D cam = _world.CameraRig.Camera;
        cam.Fov = Settings.FovDegrees;
        cam.Far = Settings.ViewDistanceMeters;
        _world.Hud.SetShowFps(Settings.ShowFps);
        _world.Hud.SetUiScale(Settings.UiScalePercent);
        if (_world.Player != null) _world.Player.AnimationSpeedMultiplier = Settings.AnimationSpeedScale;
        if (Actors != null)
        {
            Actors.AnimationSpeedMultiplier = Settings.AnimationSpeedScale;
            Actors.ConfigureMarker(Settings, Character);
        }
    }

    /// <summary>Full text report copied to the clipboard by the Escape menu diagnostics button.</summary>
    private string BuildDiagnosticsReport()
    {
        var sb = new StringBuilder();
        sb.AppendLine("CAMP CHECK DIAGNOSTICS + TELEMETRY REPORT");
        sb.AppendLine($"Generated (UTC): {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}");
        sb.AppendLine();
        sb.AppendLine("=== ANIMATION SPEED ===");
        sb.AppendLine($"AnimationSpeedScale={Settings.AnimationSpeedScale:0.00}");
        sb.AppendLine($"AnimationSpeedScale raw = {Settings.AnimationSpeedScale:R}");
        sb.AppendLine($"Code default = {PlayerController.DefaultAnimationSpeedMultiplier:0.00}, range {GameSettings.MinAnimationSpeedScale:0.00}..{GameSettings.MaxAnimationSpeedScale:0.00}");
        PlayerController? player = _world.Player;
        if (player != null)
        {
            sb.AppendLine($"Player: state={player.CurrentState} clip='{player.CurrentClip}' speedScale={player.CurrentAnimationSpeedScale:0.000} multiplier={player.AnimationSpeedMultiplier:0.00}");
            sb.AppendLine($"Player: facingYaw={player.FacingYaw:0.000} speed={player.MoveSpeedMetersPerSecond:0.0} m/s grounded={player.IsGrounded} dead={player.IsDead}");
            sb.AppendLine($"Player: height={player.VisualHeightMeters:0.00}m modelScale={player.ModelScale:0.0000} clips idle='{player.IdleClip}' walk='{player.WalkClip}' run='{player.RunClip}'");
        }
        if (Actors != null) sb.AppendLine($"Actor animation multiplier = {Actors.AnimationSpeedMultiplier:0.00}, actors alive {Actors.AliveActorCount}/{Actors.ActorCount}");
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
        sb.AppendLine($"Fullscreen={Settings.Fullscreen} VSync={Settings.VSync} Shadows={Settings.Shadows} RenderScale={Settings.RenderScalePercent}%");
        sb.AppendLine($"FOV={Settings.FovDegrees:0} ViewDistance={Settings.ViewDistanceMeters:0}m MaxFps={Settings.MaxFps} ShowFps={Settings.ShowFps} MasterVolume={Settings.MasterVolumePercent}%");
        sb.AppendLine($"RecenterOnForward={Settings.RecenterOnForward}");
        sb.AppendLine($"AnimationSpeedScale={Settings.AnimationSpeedScale:0.00} UI scale={Settings.UiScalePercent}%");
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
            $"cells={zmeta.Cells.Count} lodNodes={_world.Zone.LodNodeCount} oversizedCells={_world.Zone.OversizedCellCount} " +
            $"tierNodes={_world.Zone.TierNodeCounts[0]}/{_world.Zone.TierNodeCounts[1]}/{_world.Zone.TierNodeCounts[2]}");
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
            var tiers = new List<string>();
            foreach (LodMeta lod in c.Lods)
            {
                var node = _world.Zone.GetNodeOrNull<MeshInstance3D>($"Cell_{c.X}_{c.Z}_T{lod.Tier}");
                if (node?.Mesh == null) { tiers.Add($"T{lod.Tier}=missing-node"); continue; }
                Aabb box = node.Mesh.GetAabb();
                Vector3 center = node.GlobalTransform * box.GetCenter();
                float dist = camPos.DistanceTo(center);
                bool hidden = (node.VisibilityRangeBegin > 0f && dist < node.VisibilityRangeBegin) ||
                              (node.VisibilityRangeEnd > 0f && dist > node.VisibilityRangeEnd);
                tiers.Add($"T{lod.Tier} size=({box.Size.X:0}x{box.Size.Y:0}x{box.Size.Z:0}) cy={center.Y:0} dist={dist:0} " +
                          $"range={node.VisibilityRangeBegin:0}..{node.VisibilityRangeEnd:0} hidden={hidden}");
            }
            sb.AppendLine($"Cell ({c.X},{c.Z}) bounds y={c.Bounds.MinY:0}..{c.Bounds.MaxY:0}: {string.Join(" | ", tiers)}");
        }
        return sb.ToString();
    }

    private void RefreshHudNow()
    {
        _hudTimer = 0f;
        _world.Hud.RefreshVitals();
        UpdateTargetFrame();
    }

    private void ShowMessage(string text, double seconds = 5.0)
    {
        if (string.IsNullOrWhiteSpace(text)) return;
        System.Diagnostics.Debug.WriteLine(text);
        Say(ChatKind.System,text);
    }
}
