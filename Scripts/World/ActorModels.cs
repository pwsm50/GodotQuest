using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Player;
using CampCheck.Shared;
using Godot;

namespace CampCheck.World;

/// <summary>
/// The creature models of one zone, each loaded once. Every actor is a copy of one. They can be loaded on another thread
/// before anyone needs them.
/// </summary>
/// <param name="fallback">Stands in for a missing model. MobManager owns it.</param>
internal sealed class ActorModels(string zone, NearMobTemplate fallback, string? assetsRoot)
{
    private readonly System.Collections.Concurrent.ConcurrentDictionary<string, NearMobTemplate> _templates = new(StringComparer.OrdinalIgnoreCase) { ["hum"] = fallback, [""] = fallback };
    private EqAssetsIndex? _index;
    private readonly Dictionary<string, Node3D?> _held = new();
    internal string Zone => zone;

    private static readonly Lazy<ShaderMaterial> Ghostly = new(() => new() { Shader = GD.Load<Shader>("res://Shaders/shadowman.gdshader") });

    /// <summary>A copy of something held, read from its file only once, or null when there is no such model.</summary>
    internal Node3D? Held(string code) => Held(new WeaponVisualDef { EqModelCode = code });

    internal Node3D? Held(WeaponVisualDef visual)
    {
        // Two items can share a model and yet look different, see WeaponLooks.
        string code = string.Join(' ', EqWeaponModels.Candidates(visual).Append(WeaponLooks.NameOf(visual.EqModelCode, visual.ModelKey)));
        if (!_held.TryGetValue(code, out var item))
        {
            item = EqWeaponModels.TryLoad(assetsRoot, visual, null, out _, out _, out string error);
            if (item == null) GD.PushWarning($"EverQuest: held item '{code}' has no model ({error}).");
            _held[code] = item;
        }
        return (Node3D?)item?.Duplicate();
    }

    /// <summary>Loads the models that the zone usually needs. Nothing else may use this object meanwhile.</summary>
    internal void Warm(IEnumerable<NpcDef> creatures, CancellationToken stop)
    {
        // Everybody in a robe or armor is dressed from the plain body of their race, and two codes can mean the same file, so each file stays with one thread.
        if (!string.IsNullOrWhiteSpace(assetsRoot)) _index ??= EqAssetsIndex.Load(assetsRoot);
        var races = creatures.GroupBy(d => FileOf(d.ModelCode.Trim().ToLowerInvariant())).OrderByDescending(r => r.Count()).ToArray();
        int next = -1;
        Parallel.Invoke([.. Enumerable.Repeat(() =>
        {
            while (!stop.IsCancellationRequested && Interlocked.Increment(ref next) is var i && i < races.Length)
                foreach (var def in races[i])
                {
                    if (stop.IsCancellationRequested) return;
                    var model = Get(def);
                    if (model != fallback) Pace.Share("standing", () => { model.FitStandingPose(null!, _ => { }); return true; });
                }
        }, Threads)]);
    }

    private string FileOf(string code) => code.Length > 0 && _index != null && ResolveActorModel(_index, code, false)?.FileFull is { Length: > 0 } file ? file : code;

    private static readonly int Threads = Math.Clamp(System.Environment.ProcessorCount / 2, 1, 4);

    /// <summary>What has to be freed, for whoever does it bit by bit.</summary>
    internal List<Node> Release()
    {
        var all = _templates.Values.Distinct().Where(m => m != fallback && GodotObject.IsInstanceValid(m.Template)).Select(m => (Node)m.Template).ToList();
        all.AddRange(_held.Values.OfType<Node>());
        _templates.Clear();
        _held.Clear();
        return all;
    }

    internal void Free()
    {
        foreach (var model in _templates.Values.Distinct())
            if (model != fallback && GodotObject.IsInstanceValid(model.Template))
                model.Template.Free();
        _templates.Clear();
        foreach (var item in _held.Values) item?.Free();
        _held.Clear();
    }

    internal static int RegionalSkin(string zone, string code, string name)
    {
        if (code=="orc" && zone is "gfaydark" or "crushbone" or "butcher") return 1;
        return code=="spi" && zone=="gfaydark" && name.Contains("widow",StringComparison.OrdinalIgnoreCase) ? 1 : 0;
    }

    /// <summary>The body texture and the head that a creature shows. The texture is also what armor a person wears.</summary>
    internal static (int Skin, int Head) LookOf(string zone, NpcDef def)
    {
        if (def.Look is { } known) return known;
        if (def.IsDisguised || def.Shape.Skin >= 0 || def.Shape.Head >= 0)
        {
            // Another body has none of the own one's colors, unless the script asks for one.
            int own = def.IsDisguised ? 0 : def.Creature?.Texture ?? 0;
            return (def.Shape.Skin >= 0 ? def.Shape.Skin : own, def.Shape.Head >= 0 ? def.Shape.Head : def.IsDisguised ? 0 : def.Creature?.Head ?? 0);
        }
        int skin = RegionalSkin(def.HomeZone ?? def.OldZone ?? Game.Content.JoinedContent.HomeOf(zone, def.NpcTypeId), def.ModelCode.Trim().ToLowerInvariant(), def.Name);
        return (skin != 0 ? skin : def.Creature?.Texture ?? 0, def.Creature?.Head ?? 0);
    }

    // Their numbered files hold robes and helmets instead.
    private static readonly HashSet<string> Playable = new(StringComparer.OrdinalIgnoreCase)
        { "hum", "huf", "bam", "baf", "erm", "erf", "elm", "elf", "him", "hif", "dam", "daf", "ham", "haf", "dwm", "dwf", "trm", "trf", "ogm", "ogf", "hom", "hof", "gnm", "gnf", "ikm", "ikf", "kem", "kef" };

    /// <summary>
    /// A person in the shape of a wolf, an imp or a spectre shows nothing of what they wear and hold. Skeletons keep their weapons,
    /// and have nothing that armor could go on.
    /// </summary>
    internal static bool HidesGear(string code) => code != "ske" && !Playable.Contains(code);

    /// <summary>
    /// The same creature with another head. EverQuest keeps each head as a mesh of its own, and the extractor wrote
    /// them as &lt;code&gt;_00 for head 1, _01 for head 2 and so on.
    /// </summary>
    internal static string HeadFile(string file, int head)
    {
        string code = Path.GetFileNameWithoutExtension(file);
        if (head <= 0 || Playable.Contains(code)) return file;
        string other = Path.Combine(Path.GetDirectoryName(file)!, $"{code}_{head - 1:00}.gltf");
        return File.Exists(other) ? other : file;
    }

    internal NearMobTemplate Get(NpcDef def)
    {
        string code = def.ModelCode.Trim().ToLowerInvariant();
        if (code.Length == 0) return fallback;
        var (skin, head) = LookOf(zone, def);
        int face=code=="hum" && def.Name=="Priest of Discord" ? 4 : def.Face;
        if (face>0) head=0;
        string key = (face>0 ? $"{code}:face{face}" : skin==0 ? code : $"{code}:skin{skin}") + (head==0 ? "" : $":head{head}");
        bool shadow = Shadowman.Is(def);
        // A robe, a color or mixed armor goes onto the plain body.
        if (!shadow && Playable.Contains(code) && CreatureGear.Of(def.GearType ?? CreatureGear.TypeOf(zone, def)) is { IsDressed: true } gear)
        {
            string worn = $"{code}:face{face}:{gear.Look}";
            if (_templates.TryGetValue(worn, out var known)) return known;
            var plain = Get(new NpcDef { Name = "", ModelCode = def.ModelCode, HeightFeet = def.HeightFeet, Face = face, Look = (0, 0), GearType = 0 });
            // The fallback is the human man himself. For anyone else it only stands in.
            if (plain == fallback && code != "hum") return fallback;
            return _templates[worn] = Pace.Share("dressing", () => plain.Dressed(body =>
            {
                var armor = new ArmorTextures();
                armor.Apply(body, gear.At, face);
                if (armor.Missing > 0) GD.PushWarning($"EverQuest: {armor.Missing} pieces of what {def.Name} wears are missing ({worn}).");
            }));
        }
        if (shadow) key += ":shadow";
        bool sleeper = SleeperLook.Is(def), asleep = sleeper && SleeperLook.IsAsleep(def);
        if (sleeper) key += asleep ? ":asleep" : ":awake";
        if (_templates.TryGetValue(key, out NearMobTemplate? cached)) return cached;
        NearMobTemplate result = fallback;
        try
        {
            if (string.IsNullOrWhiteSpace(assetsRoot)) { _templates[key] = result; return result; }
            _index ??= EqAssetsIndex.Load(assetsRoot!);
            EqMobRef? mob = ResolveActorModel(_index, code, shadow);
            if (mob != null && !string.IsNullOrWhiteSpace(mob.FileFull) && File.Exists(mob.FileFull))
            {
                string file = HeadFile(mob.FileFull, head);
                var fi = new FileInfo(file);
                var meta = new MobMeta
                {
                    Code = (mob.Code.Length > 0 ? mob.Code : code) + (file == mob.FileFull ? "" : "_head" + head),
                    Name = string.IsNullOrWhiteSpace(mob.Name) ? code : mob.Name,
                    SourceFullFile = fi.FullName,
                    SourceSize = fi.Length,
                    SourceMtimeUtcTicks = fi.LastWriteTimeUtc.Ticks,
                    HeightMeters = EqRaceHeights.HeightMetersForRace(mob.Code, mob.Name),
                };
                string? teacher = Teachers.TryGetValue(code, out string? other) && _index.Mobs.TryGetValue(other, out EqMobRef? moves) && File.Exists(moves.FileFull) ? moves.FileFull : null;
                result = Pace.Share("models", () => NearMobTemplate.Load(meta, assetsRoot!, _ => { },skin,face,teacher));
                if (shadow)
                    foreach (var part in NearMobTemplate.FindAll<MeshInstance3D>(result.Template))
                        (part.MaterialOverride, part.CastShadow) = (Ghostly.Value, GeometryInstance3D.ShadowCastingSetting.Off);
                if (sleeper) SleeperLook.Shine(result.Template, asleep);
                GD.Print($"EverQuest: actor model '{key}' -> '{mob.Code}' ({fi.Name})");
            }
            else
            {
                GD.PushWarning($"EverQuest: no EQ mob or race model matches '{code}'; using fallback {fallback.SourcePath}.");
            }
        }
        catch (Exception ex)
        {
            GD.PushWarning($"EverQuest: could not load model '{code}' for zone actors ({ex.Message}); using {fallback.SourcePath}.");
            result = fallback;
        }
        _templates[key] = result;
        return result;
    }

    /// <summary>
    /// Models whose files hold no movements, or no fighting ones, and the model with the same bones that EverQuest or a
    /// comparison of the skeletons gives for them: the Coldain, sirens, dragons of Aerin`Dar's kind, dryads and others.
    /// </summary>
    private static readonly Dictionary<string, string> Teachers = new(StringComparer.OrdinalIgnoreCase)
    {
        ["com"] = "cok", ["cof"] = "cok", ["sir"] = "hag", ["pri"] = "dr2", ["nyd"] = "nym", ["fmo"] = "drk", ["sdf"] = "sdm", ["kes"] = "vsg",
    };

    private static readonly Dictionary<string, string[]> ActorModelAliases = new(StringComparer.OrdinalIgnoreCase)
    {
        ["fairy"] = new[] { "pixie", "faerie", "fae", "fairy" },
        ["wisp"] = new[] { "will_o_wisp", "will-o-wisp", "wisp" },
        ["gfm"] = new[] { "guard", "guardian", "gfm" },
        ["hie"] = new[] { "him", "hie" },
        ["elf"] = new[] { "elf", "elm" },
        ["hum"] = new[] { "hum", "human" },
        ["drake"] = new[] { "drake", "hatchling" },
    };

    private static EqMobRef? ResolveActorModel(EqAssetsIndex index, string code, bool shadow)
    {
        code = EqModelSizes.CodeOf(code);
        if (index.Mobs.TryGetValue(code, out EqMobRef? exactMob))
        {
            // Some archives hold a second copy of a model that cannot stand, walk or fight. The Iksar skeleton is one.
            bool still = !exactMob.Animations.Contains("p01") && !exactMob.Animations.Contains("o01")
                || code == "iks";
            // The invisible man has a body only in his second copy. Whoever is meant to stay unseen keeps the first.
            return still && exactMob.Animations.Count < 8 && index.Mobs.TryGetValue(code + "." + code, out EqMobRef? moving)
                && moving.Animations.Contains("p01") && (code != Shadowman.Model || shadow) ? moving : exactMob;
        }
        if (index.Races.TryGetValue(code, out EqMobRef? exactRace)) return exactRace;
        var words = new List<string> { code };
        if (ActorModelAliases.TryGetValue(code, out string[]? alias)) words.AddRange(alias);
        foreach (string word in words)
        {
            if (index.Mobs.TryGetValue(word, out EqMobRef? m)) return m;
            if (index.Races.TryGetValue(word, out EqMobRef? r)) return r;
        }
        var mobs = new List<EqMobRef>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (EqMobRef m in index.Mobs.Values)
            if (!string.IsNullOrWhiteSpace(m.FileFull) && seen.Add(m.FileFull)) mobs.Add(m);
        // Exact code base first, then code prefix or a name word, then (4+ letters) a substring.
        foreach (string word in words)
            foreach (EqMobRef m in mobs)
            {
                string mc = EqAssetsIndex.CleanKey(m.Code);
                string baseCode = mc.Contains('.') ? mc[..mc.IndexOf('.')] : mc;
                if (baseCode == word) return m;
            }
        foreach (string word in words)
            foreach (EqMobRef m in mobs)
            {
                string mc = EqAssetsIndex.CleanKey(m.Code);
                string name = (m.Name ?? "").ToLowerInvariant();
                if (mc.StartsWith(word + ".") || mc.StartsWith(word + "_") || mc == word ||
                    name == word || name.StartsWith(word + " ") || name.Contains(" " + word))
                    return m;
            }
        foreach (string word in words)
        {
            if (word.Length < 4) continue;
            foreach (EqMobRef m in mobs)
            {
                string hay = EqAssetsIndex.CleanKey(m.Code) + " " + (m.Name ?? "").ToLowerInvariant();
                if (hay.Contains(word)) return m;
            }
        }
        return null;
    }
}
