using System.Text.Json;
using CampCheck.Game;
using Godot;

namespace CampCheck.UI;

/// <summary>A part of the interface that keeps a choice of the player beside the window places, and reads it again for another character.</summary>
internal interface ILook
{
    void ReadLook();
}

/// <summary>Whose interface this is. The hotbars are only here for where they are and how they look.</summary>
internal sealed class UiLook
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string Class { get; set; } = "";
    public int Level { get; set; } = 1;
    /// <summary>The server the character plays on, or nothing in a private world.</summary>
    public string Server { get; set; } = "";
    public HotbarSave[] Bars { get; set; } = [];
    public DateTime Played { get; set; }
}

/// <summary>
/// The interface of each character on this computer: window places, what is hidden, frames, maps, chat windows and hotbar places.
/// One may be marked as the default, which new characters start with. Without one they start like the character played last.
/// docs/reference/window-layout.md
/// </summary>
internal static class UiLooks
{
    private const string Panels="floating-panels.cfg",Editor="ui_layout.cfg",Frames="player-frame.cfg",ChatName="chat.json",AboutName="about.json",Before="before";
    private static readonly string[] Files=[Panels,Editor,Frames];
    private static string? _open;

    /// <summary>Everything was in here for all characters together, before each had an interface of their own.</summary>
    private static string Shared=>FloatingPanel.TestFolder ?? UserFolder.Root;
    private static string Root=>Path.Combine(Shared,"ui");
    private static string Folder(string id)=>Path.Combine(Root,id);
    /// <summary>Where the chat windows of all characters are.</summary>
    internal static string ChatFolder { get; set; }=UserFolder.File(Path.Combine("logs","layout"));
    internal static string ChatFile(string id)=>Path.Combine(ChatFolder,id+".json");
    private static string DefaultFile=>Path.Combine(Root,"default.txt");

    internal static string PanelFile=>Mine(Panels);
    internal static string EditorFile=>Mine(Editor);
    internal static string FrameFile=>Mine(Frames);

    private static string Mine(string name)
    {
        if (_open==null) return Path.Combine(Shared,name);
        Directory.CreateDirectory(Folder(_open));
        return Path.Combine(Folder(_open),name);
    }

    /// <summary>The character whose interface new ones get, if the player chose one.</summary>
    internal static string? Default
    {
        get { try { return File.Exists(DefaultFile) ? File.ReadAllText(DefaultFile).Trim() : null; } catch (IOException) { return null; } }
    }

    internal static void SetDefault(UiLook? look)
    {
        Directory.CreateDirectory(Root);
        if (look==null) { File.Delete(DefaultFile); return; }
        // One that was not played since then has nothing of its own yet.
        if (!Directory.Exists(Folder(look.Id))) { Copy(look.Id,look.Id,chat:false); Write(Folder(look.Id),look); }
        File.WriteAllText(DefaultFile,look.Id);
    }

    /// <summary>From now on windows belong to this character.</summary>
    /// <param name="fresh">Just created.</param>
    /// <param name="bars">Where its hotbars have to go, if that is not where they are.</param>
    /// <returns>Whether the windows have to read their places again.</returns>
    internal static bool Open(string id,bool fresh,out HotbarSave[]? bars)
    {
        bars=null;
        bool changed=_open!=id;
        try { changed|=Prepare(id,fresh,out bars); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { GD.PushWarning("The interface of this character could not be read: "+ex.Message); }
        _open=id;
        return changed;
    }

    private static bool Prepare(string id,bool fresh,out HotbarSave[]? bars)
    {
        bars=null;
        string before=Path.Combine(Folder(id),Before);
        // The game ended while the player only looked at another interface.
        if (Directory.Exists(before)) { bars=Read(before)?.Bars; End(id,false); return true; }
        if (!Directory.Exists(Folder(id)))
        {
            var from=fresh || !File.Exists(Path.Combine(Shared,Panels)) ? Model(id) : null;
            Copy(from?.Id ?? id,id,chat:from!=null && !File.Exists(ChatFile(id)));
            if (fresh) bars=from?.Bars;
        }
        return false;
    }

    private static UiLook? Model(string but)
    {
        var all=List().Where(l=>l.Id!=but).ToList();
        string? chosen=Default;
        return all.Find(l=>l.Id==chosen) ?? all.MaxBy(l=>l.Played);
    }

    /// <summary>Every character of this computer.</summary>
    internal static List<UiLook> List()
    {
        var all=Directory.Exists(Root) ? Directory.GetDirectories(Root).Select(Read).OfType<UiLook>().ToList() : [];
        foreach (var save in CharacterSave.Read(CharacterSave.DirectoryPath))
            if (all.TrueForAll(l=>l.Id!=save.Id)) all.Add(Of(save,"",File.GetLastWriteTimeUtc(Path.Combine(CharacterSave.DirectoryPath,save.Id+".json"))));
        return all.OrderByDescending(l=>l.Played).ToList();
    }

    private static UiLook Of(CharacterSave save,string server,DateTime played)=>new()
    {
        Id=save.Id, Name=save.Draft.Name, Class=Game.Characters.ClassicCharacterData.GetClass(save.Draft.Class).Name, Level=save.Level, Server=server, Bars=save.Hotbars, Played=played
    };

    /// <summary>Keeps up with a character that is saved.</summary>
    internal static void Note(CharacterSave save,string server)
    {
        if (_open!=save.Id || Directory.Exists(Path.Combine(Folder(save.Id),Before))) return;
        // The character itself is worth more than this, so its save goes on.
        try { Write(Folder(save.Id),Of(save,server,DateTime.UtcNow)); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { GD.PushWarning("The interface could not be saved: "+ex.Message); }
    }

    /// <summary>A deleted character. The default stays.</summary>
    internal static void Forget(string id)
    {
        try { if (id!=Default && Directory.Exists(Folder(id))) Directory.Delete(Folder(id),true); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { GD.PushWarning("The interface of a deleted character stays: "+ex.Message); }
    }

    /// <summary>Puts on the interface of another character, or its own again. Until the end the own one can come back.</summary>
    internal static void Try(string id,UiLook look,HotbarSave[] bars)
    {
        string before=Path.Combine(Folder(id),Before);
        if (!Directory.Exists(before))
        {
            string part=before+".new";
            Directory.CreateDirectory(part);
            foreach (string name in Files) Put(Path.Combine(Folder(id),name),Path.Combine(part,name));
            Put(ChatFile(id),Path.Combine(part,ChatName));
            Write(part,new UiLook { Id=id, Bars=bars });
            Directory.Move(part,before);
        }
        if (look.Id==id) Restore(id,before);
        else Copy(look.Id,id,chat:true);
    }

    /// <summary>The hotbars as they were before the player looked at another interface.</summary>
    internal static HotbarSave[]? BarsBefore(string id)=>Read(Path.Combine(Folder(id),Before))?.Bars;

    internal static void End(string id,bool keep)
    {
        string before=Path.Combine(Folder(id),Before);
        if (!Directory.Exists(before)) return;
        if (!keep) Restore(id,before);
        Directory.Delete(before,true);
    }

    private static void Restore(string id,string before)
    {
        foreach (string name in Files) Put(Path.Combine(before,name),Path.Combine(Folder(id),name));
        Put(Path.Combine(before,ChatName),ChatFile(id));
    }

    private static void Copy(string from,string to,bool chat)
    {
        string source=from!=to && Directory.Exists(Folder(from)) ? Folder(from) : Shared;
        Directory.CreateDirectory(Folder(to));
        foreach (string name in Files) Put(Path.Combine(source,name),Path.Combine(Folder(to),name));
        if (chat && from!=to) Put(ChatFile(from),ChatFile(to));
    }

    /// <summary>A copy. Where there is nothing to copy, nothing is left either: that is how the code puts it.</summary>
    private static void Put(string from,string to)
    {
        if (!File.Exists(from)) { File.Delete(to); return; }
        Directory.CreateDirectory(Path.GetDirectoryName(to)!);
        File.Copy(from,to,true);
    }

    private static UiLook? Read(string folder)
    {
        try
        {
            string file=Path.Combine(folder,AboutName);
            return File.Exists(file) && JsonSerializer.Deserialize<UiLook>(File.ReadAllText(file)) is { Id: { Length: >0 }, Bars: not null } look ? look : null;
        }
        catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException) { return null; }
    }

    private static void Write(string folder,UiLook look)
    {
        Directory.CreateDirectory(folder);
        File.WriteAllText(Path.Combine(folder,AboutName),JsonSerializer.Serialize(look));
    }
}
