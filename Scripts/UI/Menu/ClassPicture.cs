using System.Collections.Concurrent;
using System.Text.Json;
using CampCheck.Game.Characters;
using CampCheck.Shared;
using Godot;

namespace CampCheck.UI;

/// <summary>
/// The picture of a class from EverQuest's own character creation screen. The chosen one moves as it did there.
/// The converter copies the frames out of the local install. Without them a drawn symbol stands in.
/// </summary>
internal sealed partial class ClassPicture : TextureRect
{
    private sealed record Strip(Texture2D Picture, int[] Times);
    private static readonly ConcurrentDictionary<(string Root, ClassId Class), Strip?> Strips = new();
    private static readonly string[] Symbols = ["sword", "cross", "shield", "bow", "Face", "leaf", "Hands", "note", "sword", "book", "moon", "star", "Finger", "eye", "paw"];

    private readonly AtlasTexture? _frame;
    private readonly int[] _times = [];
    private bool _moves;
    private int _index;
    private double _left;

    internal bool Original => _frame != null;

    internal ClassPicture(ClassId profession)
    {
        MouseFilter = MouseFilterEnum.Ignore;
        ExpandMode = ExpandModeEnum.IgnoreSize;
        StretchMode = StretchModeEnum.KeepAspectCentered;
        if (Load(profession) is { } strip)
        {
            Texture = _frame = new AtlasTexture { Atlas = strip.Picture };
            _times = strip.Times;
            Show(0);
        }
        else Texture = Folio.Picture(Symbols[(int)profession]);
        SetProcess(false);
    }

    private static Strip? Load(ClassId profession) => Strips.GetOrAdd((GameIcons.AssetsRoot, profession), key =>
    {
        string folder = Path.Combine(key.Root, ClassArt.Folder), index = Path.Combine(folder, ClassArt.IndexFile);
        int id = (int)key.Class + 1;
        try
        {
            if (!File.Exists(index) || !JsonSerializer.Deserialize<Dictionary<int, int[]>>(File.ReadAllText(index))!.TryGetValue(id, out var times)) return null;
            var image = Image.LoadFromFile(Path.Combine(folder, ClassArt.FileName(id)));
            if (image == null || image.GetWidth() != times.Length * ClassArt.FrameWidth) return null;
            return new Strip(ImageTexture.CreateFromImage(image), times);
        }
        catch (Exception ex) when (ex is IOException or JsonException)
        {
            GD.PushWarning($"No picture for {key.Class}: {ex.Message}");
            return null;
        }
    });

    internal bool Moves
    {
        set
        {
            if (_moves == value || _frame == null) return;
            _moves = value;
            Show(0);
            SetProcess(value);
        }
    }

    private void Show(int index)
    {
        _index = index;
        _left = _times[index] / 1000.0;
        // The stone behind each picture has a worn edge of one or two pixels.
        _frame!.Region = new Rect2(index * ClassArt.FrameWidth + 1, 1, ClassArt.FrameWidth - 3, ClassArt.FrameHeight - 3);
    }

    public override void _Process(double delta)
    {
        if (_frame != null && (_left -= delta) <= 0) Show((_index + 1) % _times.Length);
    }
}
