using System.Runtime.CompilerServices;
using CampCheck.Player;
using Godot;

namespace CampCheck.World;

/// <summary>
/// Draws EverQuest's pictures the way the player chose. A picture first shows as it is, blended by the graphics card.
/// Threads that give way to the game then enlarge it, and the result takes its place in the same texture, so whatever uses it
/// needs to do nothing. Loading never waits for this. docs/reference/texture-looks.md
/// </summary>
internal static class WorldTextures
{
    private sealed class Entry(ImageTexture texture, Func<Image?> source, bool body, bool fine)
    {
        internal readonly WeakReference<ImageTexture> Texture = new(texture);
        internal readonly Func<Image?> Source = source;
        internal readonly bool Body = body, Fine = fine;
        internal TextureLook Shown = TextureLook.Smooth;
        internal bool Waiting;
    }

    private static readonly object Gate = new();
    private static readonly ConditionalWeakTable<ImageTexture, Entry> Known = new();
    private static List<Entry> _all = [];
    private static int _tidyAt = 1000;
    // Bodies first: they are what the player looks at from close up.
    // What is on screen goes before both.
    private static readonly Queue<Entry> Bodies = new(), Places = new(), Seen = new();
    private static bool _onlySeen;
    private static readonly Dictionary<string, WeakReference<ImageTexture>> ByFile = new(StringComparer.OrdinalIgnoreCase);
    private static readonly ConditionalWeakTable<Texture2D, TextureJob> Jobs = new();
    private static readonly int MostWorkers = Math.Clamp(System.Environment.ProcessorCount / 4, 1, 3);
    private static int _workers;
    private static TextureLook _look = TextureLook.Redrawn;
    // A server draws nothing.
    private static readonly Lazy<bool> Drawn = new(() => DisplayServer.GetName() != "headless");
    private static readonly Lazy<bool> Packs = new(() => RenderingServer.HasOsFeature("s3tc"));

    /// <summary>Pictures that do not look as chosen yet.</summary>
    internal static int Pending { get { lock (Gate) return Seen.Count + Bodies.Count + Places.Count + _workers; } }

    /// <summary>What the player chose. Changing it changes every picture that is in use.</summary>
    internal static TextureLook Look
    {
        get { lock (Gate) return _look; }
        set
        {
            lock (Gate)
            {
                if (_look == value) return;
                _look = value;
                foreach (var entry in _all) Queue(entry);
            }
        }
    }

    /// <summary>Lets a texture follow the player's choice. It may be shown at once.</summary>
    /// <param name="source">Reads the picture anew, on any thread.</param>
    /// <param name="fine">Without the small losses of packing, for faces.</param>
    internal static void Follow(Texture2D? shown, Func<Image?> source, bool body = false, bool fine = false)
    {
        if (!Drawn.Value || shown is not ImageTexture texture) return;
        lock (Gate)
        {
            if (Known.TryGetValue(texture, out _)) return;
            var entry = new Entry(texture, source, body, fine);
            Known.Add(texture, entry);
            _all.Add(entry);
            if (_all.Count > _tidyAt)
            {
                _all = _all.Where(e => e.Texture.TryGetTarget(out _)).ToList();
                _tidyAt = Math.Max(1000, _all.Count * 2);
                foreach (string file in ByFile.Where(f => !f.Value.TryGetTarget(out _)).Select(f => f.Key).ToArray()) ByFile.Remove(file);
            }
            Queue(entry);
        }
    }

    /// <summary>Remembers where a picture of a zone came from, for the materials that show it as it is.</summary>
    internal static void Note(Texture2D texture, TextureJob job) => Jobs.AddOrUpdate(texture, job);

    internal static void FollowZone(Texture2D texture)
    {
        if (Jobs.TryGetValue(texture, out var job)) Follow(texture, () => TextureFactory.Read(job, out _));
    }

    /// <summary>
    /// The materials of an EverQuest model. Models with the same picture share it from now on. Call this after a model was
    /// saved, or the enlarged pictures are saved with it.
    /// </summary>
    internal static void FollowModel(Node root)
    {
        foreach (var (material, file) in Materials(root))
        {
            material.TextureFilter = BaseMaterial3D.TextureFilterEnum.LinearWithMipmapsAnisotropic;
            if (!Drawn.Value || file == "" || material.AlbedoTexture is not ImageTexture own) continue;
            ImageTexture? shared;
            lock (Gate)
                if (!ByFile.TryGetValue(file, out var known) || !known.TryGetTarget(out shared) || !GodotObject.IsInstanceValid(shared))
                    ByFile[file] = new(shared = own);
            if (shared != own) material.AlbedoTexture = shared;
            Follow(shared, () => Load(file), body: true, fine: EqGltfLoader.IsHeadTexture(Path.GetFileName(file)));
        }
    }

    /// <summary>The same for a model that is only photographed: at once, and shared with nobody.</summary>
    internal static void Finish(Node root)
    {
        var look = Look;
        var faces = Materials(root).Where(m => EqGltfLoader.IsHeadTexture(Path.GetFileName(m.File))).ToArray();
        var made = new Image?[faces.Length];
        // Half the size is enough for a small portrait, and four times as fast.
        Parallel.For(0, faces.Length, i => { if (Load(faces[i].File) is { } picture) made[i] = Make(picture, look, true, 4); });
        for (int i = 0; i < faces.Length; i++)
        {
            faces[i].Material.TextureFilter = BaseMaterial3D.TextureFilterEnum.LinearWithMipmapsAnisotropic;
            if (made[i] is { } image) faces[i].Material.AlbedoTexture = EngineWork.Texture(image);
        }
    }

    /// <summary>One picture of a model that is only photographed.</summary>
    internal static ImageTexture? Portrait(string file)
    {
        if (Load(file) is not { } picture) return null;
        if (EqGltfLoader.IsHeadTexture(Path.GetFileName(file)) && Make(picture, Look, true, 4) is { } made) picture = made;
        else picture.GenerateMipmaps();
        return EngineWork.Texture(picture);
    }

    internal static IEnumerable<(BaseMaterial3D Material, string File)> Materials(Node root)
    {
        foreach (var mesh in NearMobTemplate.FindAll<MeshInstance3D>(root))
            for (int i = 0; mesh.Mesh != null && i < mesh.Mesh.GetSurfaceCount(); i++)
                foreach (var material in new[] { mesh.GetSurfaceOverrideMaterial(i), mesh.Mesh.SurfaceGetMaterial(i) })
                    if (material is BaseMaterial3D shown) yield return (shown, shown.HasMeta("body_image") ? shown.GetMeta("body_image").AsString() : "");
    }

    internal static Vector2I[] SizesForTest(Node root)
        => Materials(root).Select(m => m.Material.AlbedoTexture).OfType<ImageTexture>().Distinct().Select(t => new Vector2I(t.GetWidth(), t.GetHeight())).ToArray();

    internal static Image? Load(string file)
    {
        var image = File.Exists(file) ? Image.LoadFromFile(file) : null;
        return image == null || image.IsEmpty() ? null : image;
    }

    /// <summary>
    /// While this is true, only pictures from <see cref="Prefer"/> are enlarged. The create screen makes many characters ahead,
    /// and enlarging the pictures of all of them would take the processor away from that.
    /// </summary>
    internal static bool OnlySeen
    {
        set
        {
            lock (Gate)
            {
                if (_onlySeen == value) return;
                _onlySeen = value;
                if (value) return;
                for (int i = Math.Min(MostWorkers, Bodies.Count + Places.Count); i > 0; i--) StartWorker();
            }
        }
    }

    /// <summary>Enlarges the pictures of what is on screen before all others.</summary>
    internal static void Prefer(Node root)
    {
        if (!Drawn.Value) return;
        var shown = new HashSet<ImageTexture>();
        foreach (var mesh in NearMobTemplate.FindAll<MeshInstance3D>(root))
            for (int i = 0; mesh.Mesh != null && i < mesh.Mesh.GetSurfaceCount(); i++)
                if (mesh.GetActiveMaterial(i) is BaseMaterial3D { AlbedoTexture: ImageTexture picture }) shown.Add(picture);
        lock (Gate)
            foreach (var texture in shown)
                if (Known.TryGetValue(texture, out var entry) && entry.Waiting)
                {
                    Seen.Enqueue(entry);
                    StartWorker();
                }
    }

    private static void Queue(Entry entry)
    {
        if (entry.Waiting || entry.Shown == _look) return;
        entry.Waiting = true;
        (entry.Body ? Bodies : Places).Enqueue(entry);
        if (!_onlySeen) StartWorker();
    }

    private static void StartWorker()
    {
        if (_workers >= MostWorkers || EngineWork.Closing.IsCancellationRequested) return;
        _workers++;
        _ = EngineWork.RunQuietly(Work);
    }

    private static bool Work()
    {
        while (true)
        {
            Entry? entry;
            TextureLook look;
            lock (Gate)
            {
                if (EngineWork.Closing.IsCancellationRequested || !Seen.TryDequeue(out entry) && (_onlySeen || !Bodies.TryDequeue(out entry) && !Places.TryDequeue(out entry)))
                {
                    _workers--;
                    return true;
                }
                // It stands in two rows when it came on screen.
                if (!entry.Waiting) continue;
                entry.Waiting = false;
                look = _look;
                if (entry.Shown == look || !entry.Texture.TryGetTarget(out _)) continue;
            }
            try
            {
                if (entry.Source() is not { } source || Make(source, look, entry.Fine) is not { } picture) { entry.Shown = look; continue; }
                Show(entry, picture, look);
            }
            catch (Exception ex)
            {
                GD.PushWarning("EverQuest: a texture stays as it is: " + ex.Message);
                entry.Shown = look;
            }
        }
    }

    /// <summary>Puts the picture into the texture, on the main thread. Waiting for that keeps it to one per worker and frame.</summary>
    private static void Show(Entry entry, Image picture, TextureLook look)
    {
        // Never disposed: when the game closes, the main thread may come to it after nobody waits any more.
        var shown = new ManualResetEventSlim();
        Callable.From(() =>
        {
            if (entry.Texture.TryGetTarget(out var texture) && GodotObject.IsInstanceValid(texture)) texture.SetImage(picture);
            picture.Dispose();
            lock (Gate)
            {
                entry.Shown = look;
                Queue(entry); // The player may have chosen again meanwhile.
            }
            shown.Set();
        }).CallDeferred();
        try { shown.Wait(EngineWork.Closing); }
        catch (OperationCanceledException) { }
    }

    /// <summary>The picture in a look, with its smaller copies for the distance.</summary>
    private static Image? Make(Image source, TextureLook look, bool fine, int most = 8)
    {
        if (source.IsCompressed() && source.Decompress() != Error.Ok) return null;
        if (source.HasMipmaps()) source.ClearMipmaps();
        if (source.GetFormat() != Image.Format.Rgba8) source.Convert(Image.Format.Rgba8);
        int w = source.GetWidth(), h = source.GetHeight(), k = Math.Min(most, TextureScaler.Factor(w, h, look));
        if (k == 1)
        {
            source.GenerateMipmaps();
            return source;
        }
        byte[] rgba = TextureScaler.Enlarge(source.GetData(), w, h, k, look);
        bool solid = true;
        for (int i = 3; i < rgba.Length && solid; i += 4) solid = rgba[i] == 255;
        var image = Image.CreateFromData(w * k, h * k, false, Image.Format.Rgba8, rgba);
        image.GenerateMipmaps();
        // An eighth of the memory, a quarter with transparency.
        if (!fine && Packs.Value && w * k % 4 == 0 && h * k % 4 == 0)
        {
            if (solid) image.Convert(Image.Format.Rgb8);
            image.Compress(Image.CompressMode.S3Tc);
        }
        return image;
    }
}
