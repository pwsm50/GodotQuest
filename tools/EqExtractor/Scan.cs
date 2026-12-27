using System.Text.RegularExpressions;
using LanternExtractor;
using LanternExtractor.EQ.Archive;
using LanternExtractor.EQ.Wld;
using LanternExtractor.EQ.Wld.Fragments;
using LanternExtractor.Infrastructure.Logger;

// Lists, per character archive, which animation sets (e.g. "c01" for model "gnn") its WLD holds,
// and which skeletons (models) it defines.
static class Scan
{
    static readonly Regex AnimTrack = new(@"^([A-Z]\d\d)([A-Z]{3})", RegexOptions.Compiled);

    public static List<(string archive, List<string> skels, SortedDictionary<string, SortedSet<string>> anims)> Run(string eq, ILogger log, Settings s, TextWriter output)
    {
        var result = new List<(string, List<string>, SortedDictionary<string, SortedSet<string>>)>();
        foreach (var path in Directory.GetFiles(eq, "*_chr*.s3d").OrderBy(p => p))
        {
            try
            {
                var arc = ArchiveFactory.GetArchive(path, log);
                if (arc == null || !arc.Initialize()) continue;
                var wf = arc.GetAllFiles().FirstOrDefault(f => f.Name.EndsWith(".wld", StringComparison.OrdinalIgnoreCase));
                if (wf == null) continue;
                var wld = new WldFileCharacters(wf, Path.GetFileNameWithoutExtension(wf.Name), WldType.Characters, log, s, null);
                wld.Initialize(Path.GetTempPath(), false);
                var skel = wld.GetFragmentsOfType<SkeletonHierarchy>().Select(k => FragmentName(k.Name)).Distinct().ToList();
                var anims = new SortedDictionary<string, SortedSet<string>>();
                foreach (var t in wld.GetFragmentsOfType<TrackDefFragment>())
                {
                    var m = AnimTrack.Match(t.Name ?? "");
                    if (!m.Success) continue;
                    var model = m.Groups[2].Value.ToLowerInvariant();
                    if (!anims.TryGetValue(model, out var set)) anims[model] = set = new SortedSet<string>();
                    set.Add(m.Groups[1].Value.ToLowerInvariant());
                }
                result.Add((Path.GetFileName(path), skel, anims));
                output.WriteLine($"{Path.GetFileName(path)}\tskel={string.Join(",", skel)}\tanims={string.Join(";", anims.Select(kv => kv.Key + ":" + kv.Value.Count))}");
            }
            catch (Exception e) { output.WriteLine($"{Path.GetFileName(path)}\tERROR {e.Message}"); }
        }
        return result;
    }

    // Most player races have only a few movements of their own and use those of another race for the rest.
    // Without this a human stands still. The archives say nothing about it: the client has it built in.
    public static readonly string[] Races =
    [
        "hum,elm", "bam,elm", "erm,elm", "him,elm", "dam,elm", "ham,elm", "huf,elf", "baf,elf", "erf,elf", "hif,elf", "daf,elf", "haf,elf",
        "gnm,dwm", "hom,dwm", "gnf,dwf", "hof,dwf", "ogm,ogf", "trm,ogf", "trf,ogf", "ikf,ikm",
    ];

    // A model whose archive holds no animations of its own but holds another model's borrows those (e.g. bwd uses trk).
    public static List<string> AnimationSources(List<(string archive, List<string> skels, SortedDictionary<string, SortedSet<string>> anims)> scan)
    {
        var lines = new List<string>();
        foreach (var (archive, skels, anims) in scan)
            foreach (var sk in skels)
            {
                if (skels.Count != 1 || archive.StartsWith("global")) continue; // only unambiguous single-model archives
                if (anims.ContainsKey(sk) || anims.Count == 0) continue;
                var src = anims.OrderByDescending(kv => kv.Value.Count).First().Key;
                lines.Add(sk + "," + src);
            }
        return lines.Distinct().ToList();
    }

    static string FragmentName(string n) => (n ?? "").Replace("_HS_DEF", "").ToLowerInvariant();
}


