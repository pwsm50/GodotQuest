using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;
using CampCheck.Shared;

namespace CampCheck.Converter;

/// <summary>
/// Every other picture of the EverQuest windows that works as an icon, one file each, for players to choose from: portraits of
/// creatures, races and classes, places, guild crests, and the signs on buttons. The names of the files are what a macro keeps.
/// </summary>
internal static partial class IconExtractor
{
    private const string Ui2D = @"<Ui2DAnimation item\s*=\s*""([^""]+)"">(.*?)</Ui2DAnimation>";
    /// <summary>Parts of frames, bars, words and empty boxes in the sheets of the windows, which are no icons.</summary>
    private static readonly Regex NoIcon = new(@"Frame|Border|Highlight|Gauge|Slider|Gutter|Divider|Title|Filigree|Filgree|Tab(Left|Right|Bottom|Top)|StoneUI|Inset|Resize(Top|Left|Right|Bottom)|Thumb|ListHeader|VSB|HSB|Pixel|Blank|Compass|RecessedBox|SquareBtn|SmallBtn|SpellBookSlot|SpellGem|_Inv|Radio|CheckBox|_Chat|(Select|Hover|Race|Class|EQ)Icon$|Column$|Pressed(Flyby)?$|Disabled|^A_CharacterSelect", RegexOptions.IgnoreCase);

    /// <summary>Pictures that the descriptions of the windows leave out: sheet, first corner, size and columns, then what each one shows, "-" for an empty place.</summary>
    private static readonly (string File, int X, int Y, int Side, int Columns, string Names)[] Grids =
    [
        ("Spell_Icons.tga", 0, 0, 40, 6, "old poisoned sword|old boot|old eye|old red hand|old red mind|old plague|old water|old skull|old blue mind|old red strength|old blue hand|old shield|old spirit|old wind|-|old fire|old plant|old earth|old strength|old ice|old wolf|old magic|old glow"),
        ("faction_icons.tga", 0, 0, 128, 11, "silver crossed swords|silver sword|silver square|silver triangle|-|silver star 3|silver star 4|silver star 5|silver star 8|silver two swords|silver small sword"),
        ("TargetRole.tga", 0, 0, 16, 4, string.Join("|", Enumerable.Range(1, 30).Select(i => $"target role {i:00}"))),
        ("grouprole.tga", 0, 0, 20, 2, "tank|main assist puller|assist|mark target|tank assist|-|puller|-|tank puller|-|assist puller|-"),
        ("window_pieces06.tga", 200, 0, 40, 1, "red cross|purple skull|orange hourglass|blue circle|green circle"),
        ("window_pieces07.tga", 200, 0, 36, 1, "blue hand 1|blue hand 2|blue hand 3"),
        ("window_pieces11.tga", 0, 148, 36, 7, "gear pale|stop sign dark|question check pale|question dice pale|dice dark|cross pale|check pale|question dice|question check|stop sign|gear|question dice 2|question blue|question pale|question blue 2|check green|cross red|dice|question check 2|check green 2|cross red 2"),
        ("window_pieces11.tga", 216, 40, 36, 1, "gear 2|stop sign 2|dice 2"),
        ("window_pieces11b.tga", 0, 40, 40, 6, string.Join("|", new[] { "red", "bright red", "dark" }.SelectMany(c => new[] { "0", "1", "2", "3", "4", "5" }.Select(n => $"numeral {n} {c}")))),
        ("LON.tga", 0, 100, 64, 2, "sword and shield|sword and shield 2"), ("LON.tga", 0, 176, 64, 2, "door|door 2"), ("LON.tga", 0, 248, 64, 2, "tome|tome 2"),
        ("LON.tga", 0, 312, 74, 2, "cards|cards 2"), ("LON.tga", 0, 387, 74, 2, "round shield|round shield 2"), ("LON.tga", 128, 150, 128, 1, "golden orb"),
        ("LON.tga", 200, 96, 54, 1, "golden arrow"), ("map_icon.tga", 0, 0, 64, 1, "painted map"),
    ];
    /// <summary>Names of buttons that say nothing to a player.</summary>
    private static readonly Dictionary<string, string> Plainer = new() { ["SC"] = "Basket", ["SCGold"] = "Basket Bright", ["SCFlash Sale"] = "Basket 2", ["SCFlash Sale Gold"] = "Basket 2 Bright", ["IWNo Loadout Swap"] = "Loot Cross", ["LFG"] = "Magnifier", ["LFGGold"] = "Magnifier Gold" };

    private static void MoreIcons(string ui, string target, List<string> sheets)
    {
        string root = Path.Combine(target, MoreIconSet.Folder);
        if (Directory.Exists(root)) Directory.Delete(root, true);
        var seen = new HashSet<string>();
        var groups = MoreIconSet.Groups.ToDictionary(g => g, _ => new List<string>());
        var loaded = new Dictionary<string, (int Width, int Height, byte[] Rgba)?>(StringComparer.OrdinalIgnoreCase);

        (int Width, int Height, byte[] Rgba)? Sheet(string file)
        {
            if (loaded.TryGetValue(file, out var known)) return known;
            string path = Path.Combine(ui, file);
            try { return loaded[file] = File.Exists(path) ? Decode(File.ReadAllBytes(path), path) : null; }
            // One odd picture costs its own icons.
            catch (Exception ex) when (ex is InvalidDataException or ArgumentException or IndexOutOfRangeException) { Console.WriteLine($"  {file}: {ex.Message}"); return loaded[file] = null; }
        }
        // What is visible in a part of a sheet. Some pictures fill only a corner of their file.
        (int X, int Y, int W, int H) Filled((int Width, int Height, byte[] Rgba) sheet, int x, int y, int w, int h)
        {
            int left = x + w, top = y + h, right = -1, bottom = -1;
            for (int row = y; row < Math.Min(y + h, sheet.Height); row++)
                for (int column = x; column < Math.Min(x + w, sheet.Width); column++)
                    if (sheet.Rgba[(row * sheet.Width + column) * 4 + 3] > 24)
                        (left, top, right, bottom) = (Math.Min(left, column), Math.Min(top, row), Math.Max(right, column), Math.Max(bottom, row));
            return (left, top, right - left + 1, bottom - top + 1);
        }
        // The cut goes in the middle of a square, so that nothing is stretched later.
        void Add(string group, string name, string file, int x, int y, int w, int h)
        {
            if (Sheet(file) is not { } sheet) return;
            (x, y, w, h) = Filled(sheet, x, y, w, h);
            if (w < 8 || h < 8) return;
            int side = Math.Max(w, h), left = (side - w) / 2, top = (side - h) / 2, visible = 0;
            var cut = new byte[side * side * 4];
            for (int row = 0; row < h; row++) Array.Copy(sheet.Rgba, ((y + row) * sheet.Width + x) * 4, cut, ((top + row) * side + left) * 4, w * 4);
            for (int i = 3; i < cut.Length; i += 4) if (cut[i] > 24) visible++;
            if (visible < 30 || !seen.Add(Print(cut, side))) return;
            name = Regex.Replace(name.ToLowerInvariant(), "[^a-z0-9]+", "_").Trim('_');
            for (int n = 2; groups[group].Contains(name); n++) name = Regex.Replace(name, @"__\d+$", "") + "__" + n;
            string path = Path.Combine(root, group, name + ".png");
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllBytes(path, EncodePng(side, side, cut));
            groups[group].Add(name);
        }
        void Whole(string group, string name, string file)
        {
            if (Sheet(file) is { } sheet) Add(group, name, file, 0, 0, sheet.Width, sheet.Height);
            loaded.Remove(file);
        }

        string overseer = Path.Combine(ui, "overseer");
        if (Directory.Exists(overseer))
            foreach (string path in Directory.EnumerateFiles(overseer, "*.dds").Order(StringComparer.OrdinalIgnoreCase))
            {
                string name = Path.GetFileNameWithoutExtension(path).ToLowerInvariant(), file = Path.Combine("overseer", Path.GetFileName(path));
                if (Regex.Match(name, "^agent_(.+?)_*head_shot") is { Success: true } agent) Whole("creatures", agent.Groups[1].Value, file);
                else if (name.StartsWith("job_")) Whole("symbols", name, file);
                // The paintings are wide, with a light strip for the title. The middle below it shows what they are of.
                else if (Regex.Match(name, "^quest_(.+?)(_final)?$") is { Success: true } place)
                {
                    if (Sheet(file) is { } art && Filled(art, 0, 0, art.Width, art.Height) is { H: > 40 } f)
                    {
                        int strip = 30, side = f.H - strip;
                        Add("places", place.Groups[1].Value, file, f.X + (f.W - side) / 2, f.Y + strip, side, side);
                    }
                    loaded.Remove(file);
                }
            }
        foreach (string path in Directory.EnumerateFiles(ui, "gdb_logo_*.dds").Order(StringComparer.OrdinalIgnoreCase))
            Whole("crests", "crest_" + Path.GetFileNameWithoutExtension(path)[9..], Path.GetFileName(path));

        // The file is not valid XML, so a parser refuses it.
        string animations = Path.Combine(ui, "EQUI_Animations.xml"), xml = File.Exists(animations) ? File.ReadAllText(animations, System.Text.Encoding.Latin1) : "";
        foreach (Match part in Regex.Matches(xml, Ui2D, RegexOptions.Singleline))
        {
            string name = part.Groups[1].Value, body = part.Groups[2].Value, file = Regex.Match(body, "<Texture>(.*?)</Texture>").Groups[1].Value;
            int Number(string tag) => int.TryParse(Regex.Match(body, $@"<{tag}>(\d+)</{tag}>").Groups[1].Value, out int n) ? n : 0;
            var (x, y, w, h) = (Number("X"), Number("Y"), Number("CX"), Number("CY"));
            string sheet = file.ToLowerInvariant();
            if (sheet is "malerace.tga" or "femalerace.tga" or "class.tga")
            {
                if (w != 48 || name.StartsWith("RCW_") || !name.EndsWith("Icon") || Regex.IsMatch(name, "^(Select|Hover)|Disabled")) continue;
                bool man = name.EndsWith("MaleIcon"), person = man || sheet == "femalerace.tga";
                string who = Regex.Replace(name, "(Male)?Icon$", "");
                Add("people", person ? $"{who} {(man ? "male" : "female")}" : who, file, x, y, w, h);
            }
            else if (Regex.Match(name, @"^A_ClassAnim(\d+)$") is { Success: true } art && int.Parse(art.Groups[1].Value) is >= 1 and <= 16 and var id)
                Add("people", $"{ClassNames[id - 1]} emblem", file, x, y, w, h);
            else if ((sheet.StartsWith("window_pieces") || sheet is "re_icons.tga" or "guild_ranks.tga" or "anvil.tga" or "logo_gender.tga") && w is >= 18 and <= 64 && h is >= 18 and <= 64 && !NoIcon.IsMatch(name))
            {
                string plain = Regex.Replace(name, "^A_", "").Replace("Flyby", "Gold").Replace("Normal", "").Replace("Btn", "").Replace("Button", "").Replace("Icon", "");
                plain = Regex.Replace(plain, "(?<=[a-z])(?=[A-Z])", " ");
                Add("symbols", Plainer.GetValueOrDefault(plain, plain), file, x, y, w, h);
            }
        }
        foreach (var (file, left, top, side, columns, names) in Grids)
            foreach (var (name, i) in names.Split('|').Select((n, i) => (n, i)))
                if (name != "-") Add("symbols", name, file, left + i % columns * side, top + i / columns * side, side, side);

        // Which cells of the numbered sheets hold a picture that no earlier cell of the same sheets has.
        var cells = new SortedDictionary<string, List<int>>();
        var same = new Dictionary<string, Dictionary<int, int>>();
        foreach (var set in IconSheets.All)
        {
            var known = new Dictionary<string, int>();
            var again = same[set.Name] = [];
            var shown = cells[set.Name] = [];
            var prints = new SortedDictionary<int, string[]>();
            Parallel.ForEach(sheets.Select(p => (Path: p, Match: Regex.Match(Path.GetFileName(p), $@"^{set.Source}0*(\d+)\.", RegexOptions.IgnoreCase))).Where(s => s.Match.Success), sheet =>
            {
                var (width, _, rgba) = Decode(File.ReadAllBytes(sheet.Path), sheet.Path);
                var own = new string[set.PerSheet];
                for (int i = 0; i < own.Length; i++)
                {
                    var (_, x, y) = set.Locate(set.First + i);
                    var cut = new byte[set.Cell * set.Cell * 4];
                    for (int row = 0; row < set.Cell; row++) Array.Copy(rgba, ((y + row) * width + x) * 4, cut, row * set.Cell * 4, set.Cell * 4);
                    // Less than a few dots, or one color all over, is an empty cell.
                    int visible = 0;
                    bool plain = true;
                    for (int p = 0; p < cut.Length; p += 4)
                    {
                        if (cut[p + 3] > 24) visible++;
                        plain &= cut[p] == cut[0] && cut[p + 1] == cut[1] && cut[p + 2] == cut[2] && cut[p + 3] == cut[3];
                    }
                    own[i] = visible < 12 || plain ? "" : Print(cut, set.Cell);
                }
                lock (prints) prints[int.Parse(sheet.Match.Groups[1].Value)] = own;
            });
            foreach (var (number, own) in prints)
                for (int i = 0; i < own.Length; i++)
                {
                    if (own[i] == "") continue;
                    int icon = set.First + (number - 1) * set.PerSheet + i;
                    if (known.TryAdd(own[i], icon)) shown.Add(icon);
                    else again[icon] = known[own[i]];
                }
        }
        Directory.CreateDirectory(root);
        File.WriteAllText(Path.Combine(root, MoreIconSet.IndexFile), JsonSerializer.Serialize(new MoreIconSet { Pictures = groups, Cells = cells.ToDictionary(c => c.Key, c => c.Value), Same = same }));
        Console.WriteLine($"  more: {string.Join(", ", groups.Select(g => $"{g.Value.Count} {g.Key}"))}; different ones on the sheets: {string.Join(", ", cells.Select(c => $"{c.Value.Count} {c.Key}"))}");
    }

    private static readonly string[] ClassNames = ["Warrior", "Cleric", "Paladin", "Ranger", "Shadow Knight", "Druid", "Monk", "Bard", "Rogue", "Shaman", "Necromancer", "Wizard", "Magician", "Enchanter", "Beastlord", "Berserker"];

    /// <summary>The same for two pictures that look the same: what lies under a fully transparent dot doesn't count.</summary>
    private static string Print(byte[] rgba, int side)
    {
        var seen = (byte[])rgba.Clone();
        for (int i = 0; i < seen.Length; i += 4) if (seen[i + 3] == 0) seen[i] = seen[i + 1] = seen[i + 2] = 0;
        return side + Convert.ToHexString(SHA256.HashData(seen));
    }
}
