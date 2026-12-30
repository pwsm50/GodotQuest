using System.Text.Json;
using CampCheck.Game.Characters;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.World;
using CampCheck.Game.Combat;
using Godot;

namespace CampCheck.Game;

public enum HotbarView { Default, Compact, Comfortable }

public sealed class HotbarSave
{
    public float X {get;set;}=.5f;
    public float Y {get;set;}=.98f;
    public int Columns {get;set;}=12;
    public float Scale {get;set;}=1;
    public HotbarView View {get;set;}
    public bool Locked {get;set;}
    /// <summary>The keys work on this one. In a save from before it was kept there is none, then it is the first.</summary>
    public bool Main {get;set;}
    /// <summary>A number of its own among the hotbars of the character, for the windows that are snapped to it.</summary>
    public int Id {get;set;}
    public string[] Slots {get;set;}=new string[12];
    /// <summary>Position, columns and icon size for each shape of screen. The ones above are from before there were several.</summary>
    public List<ScreenPlace>? Places {get;set;}
}

public sealed partial class CharacterSave
{
    public sealed record ClassLoadout(Dictionary<EquipSlot,string> Gear, string[] Bag,
        Dictionary<string,int> Skills, Dictionary<string,string> Abilities, HotbarSave[] Hotbars, string[] Gems, Inventory? Pack=null,
        Dictionary<EquipSlot,int>? GearCounts=null, Dictionary<EquipSlot,int>? GearUsed=null, AlternateSave? Alternate=null);
    public Dictionary<ClassId,ClassLoadout> ClassLoadouts { get; set; } = new();

    // Switching back must recover the exact learned abilities, equipment and assignments.
    internal void ApplyDebugDraft(CharacterDraft next)
    {
        CharacterCreationRules.ValidateOrThrow(next);
        if (Draft.Class != next.Class)
        {
            Effects = [];
            DebugSkills = null;
            EffectTimer = 0;
            Pet = null;
            Cooldowns.Clear();
            CooldownLengths = null;
            // The class keeps its normal hotbars. The debug set moves along to the next class.
            if (DebugAbilities) (Hotbars,OtherHotbars) = (OtherHotbars,Hotbars);
            ClassLoadouts[Draft.Class] = new(Gear,Bag,Skills,Abilities,Hotbars,Gems,Pack,GearCounts,GearUsed,Alternate);
            Suspended = null;
            if (!ClassLoadouts.Remove(next.Class,out var loadout))
            {
                var fresh = new CharacterState(next);
                fresh.SetLevel(Level);
                StartingGear.Dress(fresh);
                SkillDatabase.SetAllSkillsToCap(fresh);
                ProgressionHelper.LearnAutoAbilities(fresh);
                loadout = new(new(fresh.EquippedItemIds),fresh.Inventory.AllIds().ToArray(),new(fresh.Skills),
                    new(fresh.KnownAbilitySources),[],[]);
            }
            (Gear,Bag,Skills,Abilities,Hotbars,Gems,Pack,GearCounts,GearUsed,Alternate) = loadout;
            if (DebugAbilities) (Hotbars,OtherHotbars) = (OtherHotbars,Hotbars);
            Hp = Mana = Endurance = int.MaxValue;
        }
        Draft = next.Clone();
    }

    public int Version { get; set; } = 1;
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    /// <summary>The id of the server that made this character, the only one it can ever play on. Empty for the private world of this computer.</summary>
    public string World { get; set; } = "";
    public CharacterDraft Draft { get; set; } = new();
    public string Zone { get; set; } = "";
    public bool DebugEnabled { get; set; }
    public bool DebugPanelOpen { get; set; }
    public bool DebugFlying { get; set; }
    public bool DebugUnkillable { get; set; }
    public bool DebugUnkillableSpawns { get; set; }
    /// <summary>All abilities are allowed, in debug mode or after it. Hotbars and Melody then hold the debug set and the Other ones the normal set.</summary>
    public bool DebugAbilities { get; set; }
    public HotbarSave[] OtherHotbars { get; set; } = [];
    public string[] OtherMelody { get; set; } = [];
    public float DebugSpeed { get; set; } = 18f;
    public float[] Location { get; set; } = [];
    public int Level { get; set; }
    public long Xp { get; set; }
    /// <summary>Progress still earned at half the rate after deaths. Missing in older saves.</summary>
    public long? XpDebt { get; set; }
    public int Hp { get; set; }
    public int Mana { get; set; }
    public int Endurance { get; set; }
    public int Copper { get; set; }
    /// <summary>Seconds until hunger and thirst, and below zero since they began. Missing in older saves.</summary>
    public float? Food { get; set; }
    public float? Drink { get; set; }
    public Dictionary<EquipSlot,string> Gear { get; set; } = new();
    /// <summary>The helmet is worn but does not show. Missing in older saves.</summary>
    public bool HidesHelmet { get; set; }
    /// <summary>Worn stacks of two or more, such as arrows. Missing in older saves.</summary>
    public Dictionary<EquipSlot,int>? GearCounts { get; set; }
    /// <summary>Charges spent of worn items. Missing in older saves.</summary>
    public Dictionary<EquipSlot,int>? GearUsed { get; set; }
    public Dictionary<string,int> Skills { get; set; } = new();
    /// <summary>Skills set with the debug buttons, for this class only. They stay without debug mode. Missing in older saves.</summary>
    public Dictionary<string,int>? DebugSkills { get; set; }
    /// <summary>Lessons still to be had from guild masters, and the highest level that gave any. Missing in saves from before there was training.</summary>
    public int? PracticePoints { get; set; }
    public int? PracticedLevel { get; set; }
    /// <summary>Skill in each language, by EverQuest's numbers. Missing in older saves.</summary>
    public Dictionary<int,int>? Languages { get; set; }
    /// <summary>The language that the character talks in. Missing for Common.</summary>
    public int? Tongue { get; set; }
    public Dictionary<string,string> Abilities { get; set; } = new();
    public string[] Bag { get; set; } = [];
    public Inventory? Pack {get;set;}
    /// <summary>Missing in older saves.</summary>
    public Vault? Bank { get; set; }
    public Dictionary<string,List<Remains>> ZoneLoot {get;set;}=new();
    /// <summary>The character's corpses in every zone. Missing in older saves.</summary>
    public List<PlayerCorpse>? Corpses {get;set;}
    /// <summary>In a private world: until when the character waits before fighting a boss in a private copy again, by creature type. A server keeps this itself.</summary>
    public Dictionary<int,long>? RaidWaits {get;set;}
    /// <summary>In a private world: the last private copy of each raid, by the key of its entrance.</summary>
    public Dictionary<string,string>? RaidPlaces {get;set;}
    /// <summary>On a server: up to which number the character has what the server owed it, what it has given away since the server last said that it got it, and the number of the last of those.</summary>
    public int Settled {get;set;}
    public List<Handed>? Given {get;set;}
    public int GivenNumber {get;set;}
    public Dictionary<string,LootRule> LootRules {get;set;}=new();
    /// <summary>Kinds of items marked as not for sale. Missing in older saves.</summary>
    public string[]? NotForSale {get;set;}
    public HotbarSave[] Hotbars {get;set;}=[];
    public string[] Melody {get;set;}=[];
    // Version 1 saves may only have the old gem array.
    public string[] Gems { get; set; } = [];
    /// <summary>Earned standing by faction number, without race, class and deity. Missing in older saves.</summary>
    public Dictionary<int,int>? Factions { get; set; }
    /// <summary>The last change of each standing, for the window of factions.</summary>
    public Dictionary<int,StandingChange>? FactionChanges { get; set; }
    /// <summary>EverQuest's own quests: marks, keys and journal notes. Missing in older saves.</summary>
    public Quests.QuestRecord? QuestRecord { get; set; }
    public Dictionary<string,int[]> Quests { get; set; } = new();
    public string[] Completed { get; set; } = [];
    public ActiveEffect[] Effects { get; set; } = [];
    public float EffectTimer { get; set; }
    public PetState? Pet { get; set; }
    public Dictionary<string,float> Cooldowns { get; set; } = new();
    /// <summary>How long each of them was when it began. Missing in older saves.</summary>
    public Dictionary<string,float>? CooldownLengths { get; set; }
    /// <summary>When the cooldowns were noted, in seconds since 1970. They go on while nobody plays. Missing in older saves.</summary>
    public long? CooldownsAt { get; set; }
    /// <summary>No Rent items are gone when their owner has been away for longer than this, as in EverQuest.</summary>
    internal const int NoRentSeconds = 30 * 60;
    /// <summary>Alternate advancement. Missing in older saves.</summary>
    public AlternateSave? Alternate { get; set; }
    /// <summary>Names of other players. Missing in older saves.</summary>
    public string[]? Friends { get; set; }
    public string[]? Ignored { get; set; }
    /// <summary>Whether they follow Discord. Missing in older saves.</summary>
    public bool FollowsDiscord { get; set; }
    /// <summary>Their last name, marks such as LFG, and time played. Missing in older saves.</summary>
    public Social.Persona? Persona { get; set; }
    /// <summary>A pet that was sent away for a while. Missing in older saves.</summary>
    public PetState? Suspended { get; set; }

    /// <summary>The ship they were on, and where on its deck. Missing on land and in older saves.</summary>
    public Aboard? Deck { get; set; }

    /// <summary>What the character has learned.</summary>
    internal void CaptureLearned(CharacterState c)
    {
        Level = c.Level;
        Skills = c.OwnSkills();
        DebugSkills = c.DebugSkills.Count > 0 ? c.DebugSkills.Keys.ToDictionary(id => id, c.GetSkill) : null; // practice may have raised them since
        if (c.LearnsByDoing) (PracticePoints, PracticedLevel) = (c.PracticePoints, c.PracticedLevel);
        Languages = new(c.Tongues);
        Tongue = c.Tongue == 0 ? null : c.Tongue;
        Abilities = new(c.KnownAbilitySources);
    }

    public void Capture(WorldSession world)
    {
        var game = world.Gameplay!;
        var c = game.Character;
        Draft = c.Draft.Clone();
        Zone = world.ZoneCode;
        var player = world.Player!;
        DebugEnabled = game.Escape.DebugEnabled;
        DebugPanelOpen = DebugEnabled && game.DebugPanelOpen;
        DebugFlying = DebugEnabled && player.Flying;
        DebugUnkillable = DebugEnabled && game.Character.DebugUnkillable;
        DebugUnkillableSpawns = DebugEnabled && game.DebugTools?.ProtectSpawns == true;
        DebugSpeed = player.DebugSpeed;
        if (player.IsGrounded || Location.Length == 0)
        {
            var p = player.GlobalPosition;
            Location = [p.X, p.Y, p.Z, player.FacingYaw];
        }
        // Whoever logs out in a private copy comes back in front of it.
        if (world.Copy != null && game.OutsideOf(world.Place) is { } outside) (Zone, Location) = (outside.Zone, [outside.At.X, outside.At.Y, outside.At.Z, outside.Yaw]);
        // A small boat may be somewhere else when the character comes back.
        Deck = c.IsAlive && game.Ferries?.Carrier is { Small: null } ? game.AboardNow : null;
        if (!c.IsAlive) Location = [];
        CaptureLearned(c);
        Xp = c.Experience;
        XpDebt = c.ExperienceDebt;
        // Nobody wakes up whole by leaving, so somebody unconscious keeps a last point. Zero stands for the dead.
        Hp = c.IsUnconscious ? 1 : c.Hp;
        Mana = c.Mana;
        Endurance = c.Endurance;
        Copper = game.Combat.CoinsCopper;
        (Food, Drink) = (c.Appetite.Food, c.Appetite.Drink);
        Effects = c.IsAlive ? c.ActiveEffects.Select(e=>e.Clone()).ToArray() : [];
        EffectTimer = c.EffectTimer;
        Pet = game.Combat.KeptPet is { IsAlive:true } pet ? pet : null;
        Cooldowns = game.Combat.SnapshotCooldowns();
        CooldownLengths = game.Combat.SnapshotCooldownLengths();
        CooldownsAt = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        Alternate = c.Alternate.Snapshot();
        Suspended = game.Combat.SuspendedPet;
        (Friends, Ignored) = (game.Social.Friends.ToArray(), game.Social.Ignored.ToArray());
        FollowsDiscord = c.FollowsDiscord;
        Persona = c.Persona with { };
        (Settled, Given, GivenNumber) = (game.Till.Settled, game.Given.Count > 0 ? game.Given.ToList() : null, game.GivenNumber);
        Pack = c.Inventory;
        Bag = Pack.AllIds().ToArray();
        Bank = c.Vault.Stamped();
        ZoneLoot[world.Place] = game.Loot.Pending;
        foreach (string old in ZoneLoot.Keys.Where(k => k != world.Place && ZoneCopy.Is(k) && DateTimeOffset.UtcNow - ZoneCopy.MadeAt(k) > TimeSpan.FromHours(Content.RaidCopies.MostWaitHours + 24)).ToList()) ZoneLoot.Remove(old);
        if (game.Online == null) (RaidWaits, RaidPlaces) = (game.RaidWaits.Count > 0 ? new(game.RaidWaits) : null, game.RaidPlaces.Count > 0 ? new(game.RaidPlaces) : null);
        LootRules = game.Loot.Rules;
        NotForSale = c.NotForSale.Count > 0 ? c.NotForSale.Order().ToArray() : null;
        Corpses = game.Graves.All;
        Gear = new(c.EquippedItemIds);
        HidesHelmet = c.HidesHelmet;
        GearCounts = new(c.EquippedCounts);
        GearUsed = new(c.SpentCharges);
        Factions = game.Factions.Snapshot();
        FactionChanges = new(game.Factions.Changes);
        QuestRecord = game.QuestRecord;
        Hotbars = game.ActionBar.Snapshot();
        Melody = game.Combat.MelodySlots.ToArray();
        DebugAbilities = c.AllAbilities;
        OtherHotbars = game.OtherHotbars;
        OtherMelody = game.OtherMelody;
        Completed = Completed.Union(game.Content.Quests.CompletedQuestIds).ToArray();
        foreach (string id in Completed) Quests.Remove(id);
        foreach (var q in game.Content.Quests.ActiveEntries)
            Quests[q.Def.Id] = q.Steps.Select(step => step.Current).ToArray();
    }

    public void Restore(WorldSession world, bool travel = false)
    {
        foreach (var _ in RestoreParts(world, travel)) { }
    }

    /// <summary><see cref="Restore"/> in parts, so that a frame can be drawn between them.</summary>
    internal IEnumerable<string> RestoreParts(WorldSession world, bool travel = false)
    {
        var g = world.Gameplay!;
        g.Character.RestoreSave(this);
        // Only now, because the game starts with a character that has neither its spells nor its gear.
        world.SeeAs(g.Character, g.Settings);
        yield return "character";
        g.DropSkyKeys();
        g.Character.SetAllAbilities(DebugAbilities);
        g.Character.PaysForAll = !DebugEnabled;
        (g.OtherHotbars,g.OtherMelody) = (OtherHotbars ?? [],OtherMelody ?? []);
        g.Factions.Restore(Factions, FactionChanges);
        g.RestoreQuests(QuestRecord);
        g.Social.Restore(Friends, Ignored);
        g.Character.FollowsDiscord = FollowsDiscord;
        g.Character.Persona = Persona is { } known ? known with { } : new();
        if (!travel) g.Character.Persona.Arrive();
        g.Combat.AddCoins(Copper);
        g.RestoreLedger(Settled, GivenNumber, Given);
        // What lay in the window for a creature never left the player.
        g.Character.Inventory.ReturnHanding();
        // On a server they may have changed hands in the meantime. It says so when the player is back in the world.
        if (World == "")
        {
            g.Combat.AddCoins(g.Character.Inventory.ReturnOffer());
            g.Combat.AddCoins(g.Character.Inventory.ReturnPledge());
        }
        yield return "quests";
        g.Loot.Restore(ZoneLoot.GetValueOrDefault(world.Place)??[],LootRules);
        foreach (var corpse in Corpses ?? []) if (g.IsHere(corpse)) corpse.Y = world.AboveNewGround(new Vector3(corpse.X, corpse.Y, corpse.Z)).Y;
        g.Graves.Restore(Corpses);
        g.RestoreWaits(RaidWaits, RaidPlaces);
        yield return "corpses";
        long passed = CooldownsAt is { } noted ? Math.Max(0, DateTimeOffset.UtcNow.ToUnixTimeSeconds() - noted) : 0;
        if (passed > NoRentSeconds) g.Character.Expire();
        g.Combat.RestoreCompanionAndCooldowns(Pet,Cooldowns.ToDictionary(c=>c.Key,c=>c.Value - passed),CooldownLengths);
        g.Combat.SuspendedPet = Suspended;
        g.Content.Quests.Restore(g.Content.Zone, this);
        g.ActionBar.Restore(Hotbars,Gems);
        yield return "hotbars";
        for (int i = 0; i < Melody?.Length; i++) g.Combat.SetMelodySlot(i,Melody[i]);
        g.Journal.RestoreOtherZones(Quests);
        yield return "journal";
        g.Sheet.Refresh();
        yield return "gear";
        if (DebugEnabled && world.Player is {} debugPlayer)
        {
            debugPlayer.DebugSpeed = Math.Clamp(DebugSpeed,1f,150f);
            g.Escape.SetDebugEnabled(true);
            debugPlayer.SetDebugMovement(true,DebugFlying);
            g.DebugTools!.Visible = DebugPanelOpen;
            g.DebugTools.SetProtection(DebugUnkillable,DebugUnkillableSpawns);
        }
        else if (g.Escape.DebugEnabled) g.Escape.SetDebugEnabled(false);
        yield return "debug tools";
        if (!travel) Place(world);
        if (travel || Zone != world.ZoneCode) Location = [];
    }

    /// <summary>Stands the player where this character logged out. Without a usable place they stay at the zone's arrival point.</summary>
    internal void Place(WorldSession world)
    {
        if (Zone != world.ZoneCode || Location.Length != 4 || !Location.All(float.IsFinite)
            || !world.Map.Contains(Location[0], Location[2]) || world.Player is not { } player) return;
        if (Deck != null && world.Gameplay is { } game && (game.StepAboard(Deck) || game.LandBeside(Deck))) return;
        player.TeleportTo(world.OutOfTrunk(world.AboveNewGround(new Vector3(Location[0], Location[1], Location[2]))) + Vector3.Up * .05f);
        player.SetFacingYaw(Location[3]);
        world.CameraRig.AddYaw(Location[3] - Mathf.Pi - world.CameraRig.Yaw);
    }

    /// <summary>Checks keep their characters and worlds here, away from the player's own.</summary>
    internal static string? TestFolder { get => _testFolder ?? UserFolder.Test; set => _testFolder = value; }
    private static string? _testFolder;
    public static string DirectoryPath => TestFolder is { } test ? Path.Combine(test, "characters") : UserFolder.File("characters");
    /// <summary>A separate copy. Restoring a character shares its bags with the save.</summary>
    internal CharacterSave Copy() => JsonSerializer.Deserialize<CharacterSave>(JsonSerializer.Serialize(this))!;

    public void Write(string folder) => Writer(folder)();

    /// <summary>Notes the character as it is now. The returned step puts that on the disk and may run on another thread.</summary>
    internal Action Writer(string folder)
    {
        string text = JsonSerializer.Serialize(this);
        return () => WorldSave.Store(folder, Id, text);
    }

    /// <summary>Reads one character and checks that nothing the game relies on is missing.</summary>
    internal static CharacterSave Parse(string text, string id)
    {
        var save = JsonSerializer.Deserialize<CharacterSave>(text);
        if (save == null || save.Version != 1 || !Guid.TryParseExact(save.Id, "N", out _)
            || save.Id != id || save.Level is < 1 or > ClassicLeveling.LastLevel
            || save.World == null || save.Draft == null || string.IsNullOrWhiteSpace(save.Draft.Name)
            || save.Bag == null || save.Gear == null || save.Skills == null || save.Abilities == null
            || save.Gems == null || save.Quests == null || save.Completed == null || save.Location == null
            || save.Cooldowns == null || save.Effects == null || save.Effects.Any(e=>e==null))
            throw new InvalidDataException("Invalid character record");
        save.LeaveOldZones();
        return save;
    }

    /// <summary>Deletes a character for good, with the copy kept of the save before.</summary>
    internal static void Delete(string folder, string id)
    {
        if (!Guid.TryParseExact(id, "N", out _)) throw new ArgumentException("Not a character", nameof(id));
        // The copy goes first. Without the file itself, nobody would find it any more.
        string path = Path.Combine(folder, id + ".json");
        File.Delete(path + ".bak");
        File.Delete(path);
    }

    /// <summary>The server sends players the file itself, so the copy takes its place. The damaged one keeps another name.</summary>
    private static void Restore(string copy, string path)
    {
        try
        {
            if (File.Exists(path)) File.Move(path, path + ".damaged", true);
            File.Copy(copy, path);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { GD.PushWarning($"{path} could not be restored: {ex.Message}"); }
    }

    public static List<CharacterSave> Read(string folder)
    {
        var saves = new List<CharacterSave>();
        if (!Directory.Exists(folder)) return saves;
        // A copy without its file is left when the computer goes off between two steps of replacing it.
        var paths = Directory.GetFiles(folder, "*.json").Concat(Directory.GetFiles(folder, "*.json.bak").Select(b => b[..^4])).Distinct();
        foreach (var path in paths.OrderByDescending(File.GetLastWriteTimeUtc))
        {
            foreach (var candidate in new[] { path, path + ".bak" })
            {
                if (!File.Exists(candidate)) continue;
                try
                {
                    var save = Parse(File.ReadAllText(candidate), Path.GetFileNameWithoutExtension(path));
                    saves.Add(save);
                    if (candidate != path) Restore(candidate, path);
                    break;
                }
                catch (Exception ex) { GD.PushWarning($"Unable to load {candidate}: {ex.Message}"); }
            }
        }
        return saves;
    }
}
