using System.Text.Encodings.Web;
using System.Text.Json;
using Godot;

namespace CampCheck.UI;

/// <summary>One icon picked by hand, such as "items/590". Name and Before are there for whoever reads the file.</summary>
internal sealed record IconChoice(string Name,string Icon,string Before,DateTime Chosen);

/// <summary>
/// The hand-picked icons, in a file outside the project so that no update or cleanup of the code can lose them.
/// They are read here until someone copies them into Icons.json. See docs/reference/icons.md.
/// </summary>
internal sealed class IconChoices
{
    private sealed record Saved(string About,Dictionary<string,IconChoice> Spells,Dictionary<string,IconChoice> Items);
    private const string About="Icons picked in the game's debug mode. Icon is <sheet family>/<icon number>, as in Scripts/Game/Content/Icons.json. Spells holds spells, songs and abilities by id.";
    private static readonly JsonSerializerOptions Format=new() {
        WriteIndented=true,PropertyNamingPolicy=JsonNamingPolicy.CamelCase,PropertyNameCaseInsensitive=true,
        Encoder=JavaScriptEncoder.UnsafeRelaxedJsonEscaping };
    private readonly Dictionary<string,IconChoice> _spells=new(),_items=new();

    internal string FilePath { get; }
    internal IReadOnlyDictionary<string,IconChoice> Spells=>_spells;
    internal IReadOnlyDictionary<string,IconChoice> Items=>_items;

    internal static string DefaultPath=>System.Environment.GetEnvironmentVariable("CAMPCHECK_ICON_CHOICES") is {Length:>0} path ? path :
        CampCheck.Game.UserFolder.Test!=null ? CampCheck.Game.UserFolder.File("icon-choices.json") :
        Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.ApplicationData),"CampCheck","icon-choices.json");

    internal IconChoices(string path)
    {
        FilePath=path;
        foreach(string file in new[]{path,path+".bak"})
        {
            if(!File.Exists(file)) continue;
            try
            {
                var saved=JsonSerializer.Deserialize<Saved>(File.ReadAllText(file),Format)!;
                foreach(var (id,choice) in saved.Spells) if(choice?.Icon!=null) _spells[id]=choice;
                foreach(var (id,choice) in saved.Items) if(choice?.Icon!=null) _items[id]=choice;
                return;
            }
            catch(Exception e) when(e is JsonException or IOException or UnauthorizedAccessException or NullReferenceException)
            {
                GD.PushWarning($"Could not read {file}: {e.Message}");
                // The next pick writes the file anew. Keep the damaged one for a look by hand.
                try { File.Copy(file,file+".damaged",true); } catch(Exception) { }
            }
        }
    }

    /// <summary>Records a pick for every id, or removes it when icon is null, and writes the file. Returns what went wrong, if anything.</summary>
    internal string? Set(bool items,IEnumerable<string> ids,string name,string? icon,string before)
    {
        var table=items ? _items : _spells;
        var old=new Dictionary<string,IconChoice>(table);
        foreach(string id in ids)
            if(icon==null) table.Remove(id);
            else table[id]=new(name,icon,table.TryGetValue(id,out var earlier) ? earlier.Before : before,DateTime.UtcNow);
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
            string temp=FilePath+".tmp";
            File.WriteAllText(temp,JsonSerializer.Serialize(new Saved(About,_spells,_items),Format));
            if(File.Exists(FilePath)) File.Replace(temp,FilePath,FilePath+".bak");
            else File.Move(temp,FilePath);
            return null;
        }
        catch(Exception e) when(e is IOException or UnauthorizedAccessException)
        {
            table.Clear();
            foreach(var (id,choice) in old) table[id]=choice;
            return e.Message;
        }
    }
}
