namespace CampCheck.Shared;

/// <summary>One numbered family of EverQuest icon sheets and how its icons are laid out.</summary>
/// <param name="Source">File name in the EverQuest interface folder, without its number.</param>
/// <param name="First">Icon number of the first cell on sheet 1.</param>
/// <param name="ByColumn">True when icons run down each column, false when they run along each row.</param>
public sealed record IconSet(string Name, string Source, int Cell, int First, bool ByColumn)
{
    public int PerRow => IconSheets.SheetSize / Cell;
    public int PerSheet => PerRow * PerRow;
    public string FileName(int sheet) => $"{Name}{sheet:000}.png";

    /// <summary>The sheet number, counting from 1, and the top left pixel of an icon.</summary>
    public (int Sheet, int X, int Y) Locate(int icon)
    {
        int index = icon - First, cell = index % PerSheet;
        int major = cell / PerRow * Cell, minor = cell % PerRow * Cell;
        return ByColumn ? (index / PerSheet + 1, major, minor) : (index / PerSheet + 1, minor, major);
    }
}

/// <summary>The painting behind the loading screen, put together from the EverQuest login screen tiles.</summary>
public static class LoadingArt
{
    public const string Folder = "screens", FileName = "loading.png";
    public const int Width = 640, Height = 480;
}

/// <summary>Icon sheets that the converter copies to the local asset folder and the game reads.</summary>
public static class IconSheets
{
    public const string Folder = "icons", IndexFile = "icons.json";
    public const int SheetSize = 256;
    public static readonly IconSet Spells = new("spells", "Spells", 40, 0, false);
    public static readonly IconSet Items = new("items", "dragitem", 40, 500, true);
    public static readonly IconSet Gems = new("gems", "gemicons", 24, 0, false);
    public static readonly IconSet[] All = [Spells, Items, Gems];
}
