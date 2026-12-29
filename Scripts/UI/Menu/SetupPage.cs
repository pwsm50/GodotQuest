using static CampCheck.UI.Folio;
using CampCheck.World;
using Godot;

namespace CampCheck.UI;

/// <summary>
/// The window that asks for the folder with the game's files: before anything else on the first launch, and later from "Game Files".
/// It says what the folder has and what it lacks, and gets an EverQuest installation ready.
/// </summary>
internal sealed partial class SetupPage : Control
{
    private const int W = 1180, H = 960;
    private const string Shop = "https://www.everquestlegends.com/";
    private readonly LineEdit _folder, _second;
    private readonly Label _has, _missing, _status;
    private readonly Gauge _bar;
    private readonly Button _start, _browse, _browseSecond, _compare, _report;
    private readonly Button? _get;
    private readonly TaskCompletionSource<(string Folder, string Assets)?> _finished = new();
    private readonly object _gate = new();
    private (string What, double Part)? _news;
    private FileDialog? _dialog;
    private AssetFolder.Finding? _found;
    private double _look;
    private bool _busy;

    /// <summary>The picked folder and the one with the prepared files, or null when the player quits or goes back.</summary>
    internal Task<(string Folder, string Assets)?> Finished => _finished.Task;
    internal string Status => _status.Text;
    internal AssetFolder.Finding? Found => _found;

    /// <param name="folder">What to begin with, or empty.</param>
    /// <param name="notice">Why it asks, when it is not the first launch.</param>
    /// <param name="first">The game cannot go on without a folder, so there is Quit instead of Back.</param>
    internal SetupPage(string folder, string? notice, bool first)
    {
        Name = "SetupPage";
        var back = new ColorRect { Color = new Color(first ? "05070b" : "05070be8") };
        AddChild(back);
        back.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        var box = Box(this, 0, 0, W, H, "101219", "433a2c", 16);
        Corners(box, W, H);
        Txt(box, "Game Files", 60, 36, 1000, 72, 48, Gold, true);
        Rule(box, 60, 116, W - 120);
        Txt(box, "Choose the folder that the game reads everything from: zones, creatures, animations, textures, icons, sounds and music. "
            + "It can hold files that are ready for this game, or an EverQuest installation. A second installation is optional.", 60, 134, W - 120, 112, 24, "d8d0c0", wrap: true);
        Txt(box, "Folder", 60, 262, W - 120, 36, 23, Gold, bold: true);
        _folder = At(box, new LineEdit { Name = "Folder", PlaceholderText = @"C:\...", MaxLength = 400, Text = folder }, 60, 302, W - 390, 62);
        Folio.Field(_folder, 23);
        _browse = Btn(box, "Choose Folder", W - 310, 302, 250, 62, () => Browse(_folder!), size: 25);
        Txt(box, "Second folder, optional: Project Quarm, for the later zones", 60, 376, W - 120, 36, 23, Gold, bold: true);
        _second = At(box, new LineEdit { Name = "Second", PlaceholderText = @"C:\...", MaxLength = 400 }, 60, 416, W - 390, 62);
        Folio.Field(_second, 23);
        _browseSecond = Btn(box, "Choose Folder", W - 310, 416, 250, 62, () => Browse(_second!), size: 25);
        _has = Txt(box, "", 60, 494, W - 120, 92, 23, "b9d59a", wrap: true);
        _missing = Txt(box, "", 60, 588, W - 120, 72, 23, "e8a27a", wrap: true);
        _status = Txt(box, "", 60, 666, W - 120, 104, 23, "e8cf97", align: Center, wrap: true);
        _bar = At(box, UiKit.Progress(GaugeKind.Progress, 24), 60, 786, W - 120, 24);
        _bar.Visible = false;
        _start = Btn(box, "Use This Folder", 60, H - 116, 330, 72, () => _ = BeginAsync(), true, 28);
        _start.Name = "UseFolder";
        _compare = Btn(box, "Check Every File", 410, H - 116, 280, 72, () => _ = CompareAsync(), size: 25);
        _report = Btn(box, "Open Report", 710, H - 116, 210, 72, () => OS.ShellOpen(ReportFile), size: 25);
        _report.Visible = false;
        if (first && folder.Length == 0) _get = Btn(box, "Get EverQuest Legends", 410, H - 116, 400, 72, () => OS.ShellOpen(Shop), size: 25);
        Btn(box, first ? "Quit" : "Back", W - 250, H - 116, 190, 72, () => { if (first || !_busy) _finished.TrySetResult(null); }, size: 25);
        _folder.TextChanged += _ => LookAgain();
        _second.TextChanged += _ => LookAgain();
        Fill(folder);
        void Arrange()
        {
            box.Scale = Vector2.One * Math.Min(1.3f, Math.Min((Size.X - 40) / W, (Size.Y - 40) / H));
            box.Position = (Size - box.Size * box.Scale) / 2;
        }
        Resized += Arrange;
        LookAgain();
        if (notice != null) _status.Text = notice;
    }

    private static string ReportFile => CampCheck.Game.UserFolder.File("file-check.txt");

    public override void _Ready() => SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);

    internal void Use(string folder)
    {
        Fill(folder);
        LookAgain();
    }

    /// <summary>A choice of two folders goes into both fields.</summary>
    private void Fill(string choice)
    {
        var folders = EqObjectModels.Folders(choice);
        _folder.Text = folders.Count > 0 ? folders[0] : "";
        _second.Text = folders.Count > 1 ? folders[1] : "";
    }

    private string Choice => string.Join(";", new[] { _folder.Text, _second.Text }.Select(f => f.Trim().Trim('"')).Where(f => f.Length > 0));

    private void LookAgain()
    {
        var found = _found = AssetFolder.Look(Choice);
        // One good folder must not hide that the other one has nothing in it.
        var folders = EqObjectModels.Folders(Choice);
        string? useless = folders.Count > 1 && found.Usable ? folders.FirstOrDefault(f => !AssetFolder.Look(f).Usable) : null;
        _has.Text = found.Has.Count > 0 ? "Found: " + string.Join(", ", found.Has) : "";
        _missing.Text = found.Missing.Count > 0 ? "Missing: " + string.Join(", ", found.Missing) : "";
        _start.Disabled = _busy || !found.Usable || useless != null;
        _compare.Visible = found.Usable && AssetList.Exists;
        _report.Visible = false;
        if (_get != null) _get.Visible = !found.Usable;
        _status.Text = folders.Count == 0 ? ""
            : folders.FirstOrDefault(f => !Directory.Exists(f)) is { } gone ? $"This folder does not exist: {gone}"
            : useless != null ? $"The game finds nothing it can use in this folder: {useless}"
            : found.Ready != null ? "These files are ready to use."
            : found.Usable ? $"{(found.Installations.Count > 1 ? $"{found.Installations.Count} EverQuest installations. They" : "An EverQuest installation. It")} will be made ready first, which takes from ten minutes to an hour and changes nothing there."
            : "The game cannot use this folder. It needs an EverQuest installation (with global_chr.s3d), or prepared files (with manifest.json), in the folder or directly below it.";
    }

    public override void _Process(double delta)
    {
        // Notices when EverQuest has been installed meanwhile.
        if (_get is { Visible: true } && Choice.Length == 0 && (_look += delta) > 3)
        {
            _look = 0;
            if (EqSetup.HasLegends) Use(EqSetup.Suggested());
        }
        lock (_gate)
        {
            if (_news is not { } news) return;
            _status.Text = news.What;
            _bar.Value = news.Part * 100;
            _news = null;
        }
    }

    private void Tell(string what, double part) { lock (_gate) _news = (what, part); }

    private void Browse(LineEdit field)
    {
        _dialog?.QueueFree();
        AddChild(_dialog = new FileDialog { FileMode = FileDialog.FileModeEnum.OpenDir, Access = FileDialog.AccessEnum.Filesystem, UseNativeDialog = true, Title = "Choose the folder with the game's files" });
        if (Directory.Exists(field.Text)) _dialog.CurrentDir = field.Text;
        _dialog.DirSelected += folder => { field.Text = folder; LookAgain(); };
        _dialog.PopupCentered(new Vector2I(1000, 700));
    }

    internal async Task BeginAsync()
    {
        if (_busy || _start.Disabled || _found is not { Usable: true } found) return;
        if (found.Ready != null) { _finished.TrySetResult((found.Folder, found.Ready)); return; }
        string assets = AssetFolder.PlaceFor(found.Installations);
        var setup = new EqSetup(assets);
        if (setup.Needed)
        {
            if (setup.Problem(found.Installations) is { } problem) { _status.Text = problem; return; }
            Busy(true);
            setup.Progress += Tell;
            // The reading itself runs in other programs, which the window only follows.
            problem = await Task.Run(() => setup.RunAsync(found.Installations));
            if (problem != null)
            {
                GD.PrintErr("Setup: " + problem);
                await Settle();
                _status.Text = problem;
                return;
            }
        }
        _finished.TrySetResult((found.Folder, assets));
    }

    internal async Task CompareAsync()
    {
        if (_busy || _found is not { Usable: true } found) return;
        Busy(true);
        string text;
        bool written = false;
        try
        {
            var result = await Task.Run(() => AssetList.Compare(found, true, part => Tell("Reading every file and comparing it with the list", part)));
            File.WriteAllLines(ReportFile, result.Lines);
            written = true;
            text = result.Summary;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException or AggregateException) { text = "The files could not be compared. " + ex.Message; }
        await Settle();
        _status.Text = text;
        _report.Visible = written;
    }

    /// <summary>Lets the last news pass, so that they do not cover the result.</summary>
    private async Task Settle()
    {
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        lock (_gate) _news = null;
        Busy(false);
    }

    private void Busy(bool busy)
    {
        _busy = busy;
        _bar.Visible = busy;
        _bar.Value = 0;
        _start.Disabled = _browse.Disabled = _browseSecond.Disabled = _compare.Disabled = busy;
        _folder.Editable = _second.Editable = !busy;
    }
}
