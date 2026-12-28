using System.Buffers.Binary;
using System.IO.Compression;
using System.Text.Json;
using System.Text.RegularExpressions;
using CampCheck.Shared;

namespace CampCheck.Converter;

/// <summary>
/// Copies the spell, spell gem and item icon sheets out of an EverQuest install as PNG files.
/// The install is only read. Like every other EverQuest asset the result stays on this computer.
/// </summary>
internal static class IconExtractor
{
    private const string DefaultFolder = @"C:\Users\Public\Daybreak Game Company\Installed Games\EverQuest Legends", OlderFolder = @"C:\TAKPv22";

    public static int Run(string? eqFolder, string assetsRoot)
    {
        string ui = Path.Combine(FindEverQuest(eqFolder, assetsRoot), "uifiles", "default");
        if (!Directory.Exists(ui)) throw new DirectoryNotFoundException($"No EverQuest interface files at {ui}. Pass the install folder with --eq <dir>.");
        string target = Path.Combine(assetsRoot, IconSheets.Folder);
        Directory.CreateDirectory(target);
        string index = Path.Combine(target, IconSheets.IndexFile);
        // Written last, so an interrupted run is repeated instead of being taken for a finished one.
        File.Delete(index);

        var counts = new Dictionary<string, int>();
        foreach (var set in IconSheets.All)
        {
            var sheets = Directory.EnumerateFiles(ui)
                .Select(path => (path, match: Regex.Match(Path.GetFileName(path), $@"^{set.Source}0*(\d+)\.(tga|dds)$", RegexOptions.IgnoreCase)))
                .Where(x => x.match.Success)
                .Select(x => (x.path, number: int.Parse(x.match.Groups[1].Value)))
                .ToList();
            Parallel.ForEach(sheets, sheet =>
            {
                var (width, height, rgba) = Decode(File.ReadAllBytes(sheet.path), sheet.path);
                if (width != IconSheets.SheetSize || height != IconSheets.SheetSize)
                    throw new InvalidDataException($"{sheet.path} is {width}x{height}, expected {IconSheets.SheetSize}.");
                File.WriteAllBytes(Path.Combine(target, set.FileName(sheet.number)), EncodePng(width, height, rgba));
            });
            counts[set.Name] = sheets.Count;
            Console.WriteLine($"  {set.Name}: {sheets.Count} sheets, {sheets.Count * set.PerSheet} icon cells of {set.Cell}x{set.Cell}");
            if (sheets.Count == 0) throw new InvalidDataException($"No {set.Source} sheets in {ui}.");
        }
        File.WriteAllText(index, JsonSerializer.Serialize(new { source = ui, sheets = counts }, new JsonSerializerOptions { WriteIndented = true }));
        Console.WriteLine($"Icons written to {target}");
        return 0;
    }

    /// <summary>Joins the six login screen tiles (3 by 2, padded to 256 px) into the painting they were cut from.</summary>
    public static int RunLoadingArt(string? eqFolder, string assetsRoot)
    {
        const int tile = 256;
        string ui = Path.Combine(FindEverQuest(eqFolder, assetsRoot), "uifiles", "default");
        var art = new byte[LoadingArt.Width * LoadingArt.Height * 4];
        for (int i = 0; i < 6; i++)
        {
            string path = Path.Combine(ui, $"eqls_background_{i + 1:00}.tga");
            var (width, height, rgba) = Decode(File.ReadAllBytes(path), path);
            if (width != tile || height != tile) throw new InvalidDataException($"{path} is {width}x{height}, expected {tile}.");
            int left = i % 3 * tile, top = i / 3 * tile, row = Math.Min(tile, LoadingArt.Width - left) * 4;
            for (int y = 0; y < Math.Min(tile, LoadingArt.Height - top); y++)
                Array.Copy(rgba, y * tile * 4, art, ((top + y) * LoadingArt.Width + left) * 4, row);
        }
        string target = Path.Combine(assetsRoot, LoadingArt.Folder, LoadingArt.FileName);
        Directory.CreateDirectory(Path.GetDirectoryName(target)!);
        File.WriteAllBytes(target, EncodePng(LoadingArt.Width, LoadingArt.Height, art));
        Console.WriteLine($"Loading screen art written to {target}");
        return 0;
    }

    /// <summary>
    /// Puts the frames of each class picture from the character creation screen side by side, in the order and with the
    /// timing of the original animation.
    /// </summary>
    public static int RunClassArt(string? eqFolder, string assetsRoot)
    {
        string ui = Path.Combine(FindEverQuest(eqFolder, assetsRoot), "uifiles", "default");
        string target = Path.Combine(assetsRoot, ClassArt.Folder), index = Path.Combine(target, ClassArt.IndexFile);
        Directory.CreateDirectory(target);
        File.Delete(index);
        // The file is not valid XML, so a parser refuses it.
        string xml = File.ReadAllText(Path.Combine(ui, "EQUI_Animations.xml"), System.Text.Encoding.Latin1);
        var sheets = new Dictionary<string, (int Width, int Height, byte[] Rgba)>(StringComparer.OrdinalIgnoreCase);
        var times = new SortedDictionary<int, int[]>();
        const int w = ClassArt.FrameWidth, h = ClassArt.FrameHeight;
        for (int id = 1; id <= ClassArt.Count; id++)
        {
            var animation = Regex.Match(xml, $@"<Ui2DAnimation item\s*=\s*""A_ClassAnim{id:00}"">(.*?)</Ui2DAnimation>", RegexOptions.Singleline);
            var frames = Regex.Matches(animation.Value, @"<Texture>(.*?)</Texture>.*?<X>(\d+)</X>\s*<Y>(\d+)</Y>.*?<Duration>(\d+)</Duration>", RegexOptions.Singleline);
            if (frames.Count == 0) throw new InvalidDataException($"No picture for class {id} in {ui}.");
            var strip = new byte[frames.Count * w * h * 4];
            for (int i = 0; i < frames.Count; i++)
            {
                string file = frames[i].Groups[1].Value;
                if (!sheets.TryGetValue(file, out var sheet))
                    sheets[file] = sheet = Decode(File.ReadAllBytes(Path.Combine(ui, file)), file);
                int left = int.Parse(frames[i].Groups[2].Value), top = int.Parse(frames[i].Groups[3].Value);
                for (int y = 0; y < h; y++)
                    Array.Copy(sheet.Rgba, ((top + y) * sheet.Width + left) * 4, strip, (y * frames.Count + i) * w * 4, w * 4);
            }
            File.WriteAllBytes(Path.Combine(target, ClassArt.FileName(id)), EncodePng(frames.Count * w, h, strip));
            times[id] = frames.Select(f => int.Parse(f.Groups[4].Value)).ToArray();
        }
        File.WriteAllText(index, JsonSerializer.Serialize(times));
        Console.WriteLine($"{times.Count} class pictures written to {target}");
        return 0;
    }

    /// <summary>
    /// Copies the pictures of the empty equipment slots. Only the older client has them. EverQuest Legends has the slots' names
    /// in their place, which the character window already shows below each slot, so it is passed over.
    /// </summary>
    public static int RunSlotArt(string? eqFolder, string assetsRoot)
    {
        IEnumerable<string> folders = string.IsNullOrWhiteSpace(eqFolder) ? Sources(assetsRoot).Append(OlderFolder) : [Path.GetFullPath(eqFolder)];
        string? ui = folders.Select(f => Path.Combine(f, "uifiles", "default")).FirstOrDefault(f =>
            new[] { "EQUI_Inventory.xml", "EQUI_Animations.xml" }.All(name => File.Exists(Path.Combine(f, name))) && !File.Exists(Path.Combine(f, "EQUI_InventoryWindow.xml")));
        if (ui == null)
        {
            Console.WriteLine("No older EverQuest client with pictures of the empty slots.");
            return 1;
        }
        string xml = File.ReadAllText(Path.Combine(ui, "EQUI_Animations.xml"), System.Text.Encoding.Latin1);
        const int side = SlotArt.Side;
        int count = SlotArt.Names.Length;
        var sheets = new Dictionary<string, (int Width, int Height, byte[] Rgba)>(StringComparer.OrdinalIgnoreCase);
        var strip = new byte[count * side * side * 4];
        for (int i = 0; i < count; i++)
        {
            string name = "A_Inv" + SlotArt.Names[i].Eq;
            var animation = Regex.Match(xml, $@"<Ui2DAnimation item\s*=\s*""{name}""\s*>(.*?)</Ui2DAnimation>", RegexOptions.Singleline);
            var frame = Regex.Match(animation.Value, @"<Texture>(.*?)</Texture>.*?<X>(\d+)</X>\s*<Y>(\d+)</Y>", RegexOptions.Singleline);
            if (!frame.Success) throw new InvalidDataException($"No picture {name} in {ui}.");
            string file = frame.Groups[1].Value;
            if (!sheets.TryGetValue(file, out var sheet))
                sheets[file] = sheet = Decode(File.ReadAllBytes(Path.Combine(ui, file)), file);
            int left = int.Parse(frame.Groups[2].Value), top = int.Parse(frame.Groups[3].Value);
            for (int y = 0; y < side; y++)
                Array.Copy(sheet.Rgba, ((top + y) * sheet.Width + left) * 4, strip, (y * count + i) * side * 4, side * 4);
        }
        string target = Path.Combine(assetsRoot, IconSheets.Folder, SlotArt.FileName);
        Directory.CreateDirectory(Path.GetDirectoryName(target)!);
        File.WriteAllBytes(target, EncodePng(count * side, side, strip));
        Console.WriteLine($"{count} pictures of empty slots from {ui} written to {target}");
        return 0;
    }

    /// <summary>The descriptions of the spell effects as they are, and their pictures as PNG, in the same upside-down form as in EverQuest.</summary>
    public static int RunSpellArt(string? eqFolder, string assetsRoot)
    {
        string eq = FindEverQuest(eqFolder, assetsRoot);
        string target = Path.Combine(assetsRoot, "spells"), textures = Path.Combine(target, "textures");
        Directory.CreateDirectory(textures);
        var made = new HashSet<string>();
        // Effects also use pictures of the two other folders. A DDS goes before a TGA of the same name.
        foreach (string file in new[] { "SpellEffects", "ActorEffects", "EnvEmitterEffects" }.Select(f => Path.Combine(eq, f)).Where(Directory.Exists)
            .SelectMany(f => Directory.EnumerateFiles(f).Where(p => Path.GetExtension(p).ToLowerInvariant() is ".tga" or ".dds" or ".bmp").OrderBy(p => Path.GetExtension(p).ToLowerInvariant() != ".dds")))
        {
            string name = Path.GetFileNameWithoutExtension(file).ToLowerInvariant();
            if (made.Contains(name)) continue;
            try
            {
                byte[] data = File.ReadAllBytes(file);
                var (width, height, rgba) = Decode(data, file);
                // EverQuest keeps the DDS pictures of effects upside down, unlike those of its windows.
                if (data.AsSpan().StartsWith("DDS "u8)) rgba = Upturn(rgba, width, height);
                File.WriteAllBytes(Path.Combine(textures, name + ".png"), EncodePng(width, height, rgba));
                made.Add(name);
            }
            // One odd picture costs one effect.
            catch (Exception ex) when (ex is InvalidDataException or ArgumentException or IndexOutOfRangeException or NotSupportedException) { Console.WriteLine($"  {Path.GetFileName(file)}: {ex.Message}"); }
        }
        // The game looks for spellsnew.eff to know that this is done.
        foreach (string name in new[] { "spells_us.txt", "spellsnew.edd", "spellsnew.eff" }) File.Copy(Path.Combine(eq, name), Path.Combine(target, name), true);
        Console.WriteLine($"{made.Count} spell pictures written to {textures}");
        return made.Count > 0 ? 0 : 1;
    }

    /// <summary>
    /// The Vah Shir model only names its fur, so the extractor leaves their armor behind. This writes it next to the fur,
    /// under the names of the archive.
    /// </summary>
    public static int RunFurArmor(string? eqFolder, string assetsRoot)
    {
        string archive = Path.Combine(FindEverQuest(eqFolder, assetsRoot), "global7_chr.s3d");
        var races = EqAssetsIndex.Load(assetsRoot).Races;
        int written = 0;
        foreach (var (name, data) in ReadArchive(archive))
        {
            if (Regex.Match(name, @"^(ke[mf])(ch|ua|fa|hn|lg|ft)\d{4}\.(dds|bmp)$", RegexOptions.IgnoreCase) is not { Success: true } match) continue;
            if (!races.TryGetValue(match.Groups[1].Value, out var race) || race.FileFull == "") continue;
            var (width, height, rgba) = Decode(data, name);
            string target = Path.Combine(Path.GetDirectoryName(race.FileFull)!, "Textures");
            Directory.CreateDirectory(target);
            File.WriteAllBytes(Path.Combine(target, Path.GetFileNameWithoutExtension(name).ToLowerInvariant() + ".png"), EncodePng(width, height, Upturn(rgba, width, height)));
            written++;
        }
        Console.WriteLine($"{written} pieces of Vah Shir armor written");
        return written > 0 ? 0 : 1;
    }

    /// <summary>The files of an EverQuest archive (.s3d): packed blocks, a directory, and the names in the order of the files' places.</summary>
    private static List<(string Name, byte[] Data)> ReadArchive(string path)
    {
        const uint nameList = 0x61580ac9;
        byte[] archive = File.ReadAllBytes(path);
        int Int(int at) => BinaryPrimitives.ReadInt32LittleEndian(archive.AsSpan(at));
        byte[] Unpack(int at, int size)
        {
            var data = new byte[size];
            for (int done = 0; done < size;)
            {
                int packed = Int(at), plain = Int(at + 4);
                if (plain <= 0) throw new InvalidDataException($"{path} is damaged.");
                using var block = new ZLibStream(new MemoryStream(archive, at + 8, packed), CompressionMode.Decompress);
                block.ReadExactly(data, done, plain);
                done += plain;
                at += 8 + packed;
            }
            return data;
        }
        int directory = Int(0);
        var entries = Enumerable.Range(0, Int(directory)).Select(i => directory + 4 + i * 12).Select(at => (Crc: (uint)Int(at), Place: Int(at + 4), Size: Int(at + 8))).ToList();
        var list = entries.Single(e => e.Crc == nameList);
        byte[] names = Unpack(list.Place, list.Size);
        var files = entries.Where(e => e.Crc != nameList).OrderBy(e => e.Place).ToList();
        var result = new List<(string, byte[])>();
        for (int i = 0, at = 4; i < files.Count; i++)
        {
            int length = BinaryPrimitives.ReadInt32LittleEndian(names.AsSpan(at));
            string name = System.Text.Encoding.Latin1.GetString(names, at + 4, length).TrimEnd('\0');
            at += 4 + length;
            // Only what is wanted here is unpacked.
            if (name.StartsWith("ke", StringComparison.OrdinalIgnoreCase)) result.Add((name, Unpack(files[i].Place, files[i].Size)));
        }
        return result;
    }

    /// <summary>The installs that the prepared zones came from. Some may be gone.</summary>
    private static List<string> Sources(string assetsRoot)
    {
        string manifest = Path.Combine(assetsRoot, "manifest.json");
        if (!File.Exists(manifest)) return [];
        using var doc = JsonDocument.Parse(File.ReadAllBytes(manifest));
        var from = new List<JsonElement> { doc.RootElement };
        if (doc.RootElement.TryGetProperty("zones", out var zones) && zones.ValueKind == JsonValueKind.Object) from.AddRange(zones.EnumerateObject().Select(z => z.Value));
        return from.Select(e => e.ValueKind == JsonValueKind.Object && e.TryGetProperty("source", out var source) && source.ValueKind == JsonValueKind.String ? source.GetString() : null)
            .OfType<string>().Distinct(StringComparer.OrdinalIgnoreCase).ToList();
    }

    private static string FindEverQuest(string? requested, string assetsRoot)
    {
        if (!string.IsNullOrWhiteSpace(requested)) return Path.GetFullPath(requested);
        // The model extractor recorded which install it read.
        string manifest = Path.Combine(assetsRoot, "manifest.json");
        if (File.Exists(manifest))
        {
            using var doc = JsonDocument.Parse(File.ReadAllBytes(manifest));
            if (doc.RootElement.TryGetProperty("source", out var source) && source.GetString() is { } folder && Directory.Exists(folder)) return folder;
        }
        return DefaultFolder;
    }

    private static (int Width, int Height, byte[] Rgba) Decode(byte[] data, string path)
        => data.AsSpan().StartsWith("DDS "u8) ? DecodeDds(data, path) : DecodeTga(data, path);

    private static (int, int, byte[]) DecodeTga(byte[] data, string path)
    {
        int type = data[2], width = BitConverter.ToUInt16(data, 12), height = BitConverter.ToUInt16(data, 14);
        if (type == 2 && data[16] == 24) return (width, height, DecodeTga24(data, width, height));
        if (type is not (2 or 10) || data[16] != 32) throw new InvalidDataException($"{path}: unsupported TGA type {type}, {data[16]} bits.");
        var pixels = new byte[width * height * 4];
        int read = 18 + data[0];
        if (type == 2) Array.Copy(data, read, pixels, 0, pixels.Length);
        else
            for (int write = 0; write < pixels.Length;)
            {
                int head = data[read++], count = ((head & 127) + 1) * 4;
                if ((head & 128) == 0)
                {
                    Array.Copy(data, read, pixels, write, count);
                    read += count;
                }
                else
                {
                    for (int i = 0; i < count; i += 4) Array.Copy(data, read, pixels, write + i, 4);
                    read += 4;
                }
                write += count;
            }
        SwapRedBlue(pixels);
        if ((data[17] & 0x20) != 0) return (width, height, pixels);
        return (width, height, Upturn(pixels, width, height));
    }

    private static byte[] Upturn(byte[] pixels, int width, int height)
    {
        var turned = new byte[pixels.Length];
        for (int y = 0; y < height; y++) Array.Copy(pixels, y * width * 4, turned, (height - 1 - y) * width * 4, width * 4);
        return turned;
    }

    private static byte[] DecodeTga24(byte[] data, int width, int height)
    {
        var pixels = new byte[width * height * 4];
        bool topDown = (data[17] & 0x20) != 0;
        int read = 18 + data[0];
        for (int y = 0; y < height; y++)
        {
            int write = (topDown ? y : height - 1 - y) * width * 4;
            for (int x = 0; x < width; x++, read += 3, write += 4)
                (pixels[write], pixels[write + 1], pixels[write + 2], pixels[write + 3]) = (data[read + 2], data[read + 1], data[read], 255);
        }
        return pixels;
    }

    private static (int, int, byte[]) DecodeDds(byte[] data, string path)
    {
        int height = BitConverter.ToInt32(data, 12), width = BitConverter.ToInt32(data, 16);
        var pixels = new byte[width * height * 4];
        bool compressed = (BitConverter.ToInt32(data, 80) & 4) != 0;
        if (!compressed)
        {
            if (BitConverter.ToInt32(data, 88) != 32 || BitConverter.ToUInt32(data, 92) != 0xff0000) throw new InvalidDataException($"{path}: unsupported DDS layout.");
            Array.Copy(data, 128, pixels, 0, pixels.Length);
            SwapRedBlue(pixels);
            return (width, height, pixels);
        }
        int format = data[87] - '0';
        if (format is not (1 or 3 or 5)) throw new InvalidDataException($"{path}: unsupported DDS format DXT{format}.");
        int read = 128;
        Span<byte> alpha = stackalloc byte[16];
        Span<byte> steps = stackalloc byte[8];
        Span<byte> colors = stackalloc byte[16];
        for (int by = 0; by < height; by += 4)
        for (int bx = 0; bx < width; bx += 4)
        {
            alpha.Fill(255);
            if (format == 3)
                for (int i = 0; i < 16; i++) alpha[i] = (byte)((data[read + i / 2] >> (i % 2 * 4) & 15) * 17);
            else if (format == 5)
            {
                int a = data[read], b = data[read + 1];
                steps[0] = (byte)a;
                steps[1] = (byte)b;
                for (int i = 1; i < 7; i++)
                    steps[i + 1] = (byte)(a > b ? ((7 - i) * a + i * b) / 7 : i < 5 ? ((5 - i) * a + i * b) / 5 : i == 5 ? 0 : 255);
                ulong bits = BitConverter.ToUInt64(data, read) >> 16;
                for (int i = 0; i < 16; i++) alpha[i] = steps[(int)(bits >> (i * 3) & 7)];
            }
            if (format != 1) read += 8;
            int c0 = BitConverter.ToUInt16(data, read), c1 = BitConverter.ToUInt16(data, read + 2);
            Unpack(c0, colors);
            Unpack(c1, colors[4..]);
            bool four = format != 1 || c0 > c1;
            for (int i = 0; i < 3; i++)
            {
                int p = colors[i], q = colors[4 + i];
                colors[8 + i] = (byte)(four ? (2 * p + q) / 3 : (p + q) / 2);
                colors[12 + i] = (byte)(four ? (p + 2 * q) / 3 : 0);
            }
            uint picks = BitConverter.ToUInt32(data, read + 4);
            for (int i = 0; i < 16; i++)
            {
                int pick = (int)(picks >> (i * 2) & 3), at = ((by + i / 4) * width + bx + i % 4) * 4;
                colors.Slice(pick * 4, 3).CopyTo(pixels.AsSpan(at));
                pixels[at + 3] = !four && pick == 3 ? (byte)0 : alpha[i];
            }
            read += 8;
        }
        return (width, height, pixels);
    }

    private static void Unpack(int c, Span<byte> rgb)
    {
        rgb[0] = (byte)((c >> 11) * 255 / 31);
        rgb[1] = (byte)((c >> 5 & 63) * 255 / 63);
        rgb[2] = (byte)((c & 31) * 255 / 31);
    }

    private static void SwapRedBlue(byte[] pixels)
    {
        for (int i = 0; i < pixels.Length; i += 4) (pixels[i], pixels[i + 2]) = (pixels[i + 2], pixels[i]);
    }

    private static byte[] EncodePng(int width, int height, byte[] rgba)
    {
        var png = new MemoryStream();
        png.Write([137, 80, 78, 71, 13, 10, 26, 10]);
        var header = new byte[13];
        BinaryPrimitives.WriteInt32BigEndian(header, width);
        BinaryPrimitives.WriteInt32BigEndian(header.AsSpan(4), height);
        header[8] = 8;
        header[9] = 6;
        Chunk("IHDR"u8, header);
        var packed = new MemoryStream();
        using (var zip = new ZLibStream(packed, CompressionLevel.Optimal, true))
            for (int y = 0; y < height; y++)
            {
                zip.WriteByte(0);
                zip.Write(rgba, y * width * 4, width * 4);
            }
        Chunk("IDAT"u8, packed.ToArray());
        Chunk("IEND"u8, []);
        return png.ToArray();

        void Chunk(ReadOnlySpan<byte> name, byte[] body)
        {
            Span<byte> number = stackalloc byte[4];
            BinaryPrimitives.WriteInt32BigEndian(number, body.Length);
            png.Write(number);
            png.Write(name);
            png.Write(body);
            uint crc = 0xffffffff;
            foreach (byte b in name) crc = Step(crc, b);
            foreach (byte b in body) crc = Step(crc, b);
            BinaryPrimitives.WriteUInt32BigEndian(number, ~crc);
            png.Write(number);
        }

        static uint Step(uint crc, byte b)
        {
            crc ^= b;
            for (int i = 0; i < 8; i++) crc = (crc & 1) != 0 ? crc >> 1 ^ 0xedb88320 : crc >> 1;
            return crc;
        }
    }
}
