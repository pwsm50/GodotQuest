using System.Globalization;
using System.Text.Json;

namespace CampCheck;

/// <param name="Icon">The picture that the player picked, as GameIcons.Picked reads it. Null for the book.</param>
internal sealed record GameMacro(string Id,string Name,string Script,string? Icon=null);

// Deliberately a finite sequence of game commands. No input events, scripting or recursion.
internal sealed class MacroBook
{
    private readonly List<GameMacro> _items=new();
    private readonly List<(string Name,double Remaining)> _timers=new();
    private readonly Queue<string> _steps=new();
    private double _wait;
    private string? _file;
    private bool _blocked;
    internal IReadOnlyList<GameMacro> Items=>_items;
    internal event Action? Changed;
    internal event Action<string>? Message;
    internal event Action<string>? Command;
    internal string? Running {get;private set;}
    internal string Status => (Running==null ? "Ready" : $"{Running} · {_steps.Count} left"+(_wait>0 ? $" · {_wait:0.0}s":""))
        + string.Concat(_timers.Take(3).Select(t=>$"   •   {t.Name} {t.Remaining:0.0}s"));
    internal GameMacro? Find(string? id)=>_items.FirstOrDefault(m=>m.Id==id);
    internal void Load(string file)
    {
        _file=file;
        _items.Clear();
        Stop();
        _timers.Clear();
        _blocked=false;
        try
        {
            if(File.Exists(file))
            {
                var items=JsonSerializer.Deserialize<List<GameMacro>>(File.ReadAllText(file));
                if(items==null || items.Any(m=>m==null || string.IsNullOrWhiteSpace(m.Name) ||
                    m.Id?.StartsWith("macro:",StringComparison.Ordinal)!=true || m.Script==null))
                    throw new InvalidDataException("Invalid macro library.");
                _items.AddRange(items);
            }
        }
        catch(Exception e) when(e is IOException or JsonException or UnauthorizedAccessException)
        {
            _blocked=true;
            Message?.Invoke("Macro library could not be loaded. Saving disabled. "+e.Message);
        }
        Changed?.Invoke();
    }

    private void Commit(List<GameMacro> items)
    {
        if(_blocked || _file==null) throw new InvalidOperationException("No writable character macro library.");
        Directory.CreateDirectory(Path.GetDirectoryName(_file)!);
        File.WriteAllText(_file+".tmp",JsonSerializer.Serialize(items));
        File.Move(_file+".tmp",_file,true);
        _items.Clear();
        _items.AddRange(items);
        Changed?.Invoke();
    }

    internal GameMacro Save(string? id,string name,string script,string? icon=null)
    {
        name=name.Trim();
        if(name.Length==0 || name.StartsWith('/')) throw new ArgumentException("Enter a name without a leading slash.");
        if(_items.Any(m=>m.Id!=id && m.Name.Equals(name,StringComparison.OrdinalIgnoreCase)))
            throw new ArgumentException("That name is already in use.");
        Validate(script);
        var entry=new GameMacro(id ?? "macro:"+Guid.NewGuid().ToString("N"),name,script.Trim(),icon);
        var items=_items.ToList();
        int index=items.FindIndex(m=>m.Id==id);
        if(index<0) items.Add(entry); else items[index]=entry;
        Commit(items);
        return entry;
    }

    internal const int LongestName=48;
    /// <summary>The name itself, or with "copy" and a number behind it while another macro has it.</summary>
    internal string FreeName(string name)
    {
        name=name.Trim();
        string free=name;
        for(int i=1;_items.Any(m=>m.Name.Equals(free,StringComparison.OrdinalIgnoreCase));i++)
        {
            string end=i==1 ? " copy" : $" copy {i}";
            // A copy of a copy counts on.
            string start=System.Text.RegularExpressions.Regex.Replace(name," copy( \\d+)?$","");
            free=start[..Math.Min(start.Length,LongestName-end.Length)].TrimEnd()+end;
        }
        return free;
    }

    /// <summary>Changes only the picture, whatever else is being edited.</summary>
    internal void SetIcon(string id,string? icon)
    {
        int index=_items.FindIndex(m=>m.Id==id);
        if(index<0 || _items[index].Icon==icon) return;
        var items=_items.ToList();
        items[index]=items[index] with { Icon=icon };
        Commit(items);
    }

    internal void Delete(string id)
    {
        var old=Find(id);
        Commit(_items.Where(m=>m.Id!=id).ToList());
        if(old?.Name==Running) Stop();
    }

    private static (string Op,double Duration,string Label) Parse(string line)
    {
        string[] p=line.Split(' ',3,StringSplitOptions.RemoveEmptyEntries);
        if(!line.StartsWith('/') || p.Length==0) throw new ArgumentException("Start each step with /.");
        var op=p[0][1..].ToLowerInvariant();
        if(op is "pause" or "timer")
        {
            if(p.Length<2 || !double.TryParse(p[1],NumberStyles.AllowDecimalPoint,CultureInfo.InvariantCulture,out var seconds)
                || !double.IsFinite(seconds) || seconds<=0 || seconds>86400 || (op=="pause" && p.Length>2))
                throw new ArgumentException("Use /pause seconds or /timer seconds label (up to 86400s).");
            return (op,seconds,p.Length==3 ? p[2] : "Timer");
        }
        // Chat owns command lookup and permissions, including commands added after a macro was saved.
        if(op.Length==0) throw new ArgumentException("Enter a command after /.");
        if(op=="macro" && p.Length>1) throw new ArgumentException("Macros cannot run another macro.");
        if(op is "click" or "keypress" or "keydown" or "keyup" or "mousedown" or "mouseup")
            throw new ArgumentException("Macros cannot simulate mouse or keyboard input.");
        if(int.TryParse(op,out int slot) && slot is >=1 and <=12) op="cast";
        return (op,0,"");
    }

    private static string[] Validate(string script)
    {
        var lines=script.ReplaceLineEndings("\n").Split('\n',StringSplitOptions.RemoveEmptyEntries|StringSplitOptions.TrimEntries);
        if(lines.Length==0) throw new ArgumentException("Add at least one step.");
        for(int i=0;i<lines.Length;i++)
        {
            try { Parse(lines[i]); }
            catch(ArgumentException ex) { throw new ArgumentException($"Step {i+1} · {ex.Message}"); }
        }
        return lines;
    }
    internal bool Start(string nameOrId)
    {
        var item=Find(nameOrId) ?? _items.FirstOrDefault(m=>m.Name.Equals(nameOrId,StringComparison.OrdinalIgnoreCase));
        if(item==null) { Message?.Invoke("Macro not found. Open /macros to create one."); return false; }
        string[] lines;
        try { lines=Validate(item.Script); }
        catch(ArgumentException e) { Message?.Invoke(e.Message); return false; }
        Stop();
        Running=item.Name;
        foreach(var line in lines) _steps.Enqueue(line);
        return true;
    }

    internal void Stop()
    {
        Running=null;
        _wait=0;
        _steps.Clear();
    }

    internal void Tick(double dt,bool casting)
    {
        for(int i=_timers.Count-1;i>=0;i--)
        {
            var (name,left)=_timers[i];
            if(left>dt) _timers[i]=(name,left-dt);
            else { _timers.RemoveAt(i); Message?.Invoke(name+" · timer finished"); }
        }
        _wait=Math.Max(0,_wait-dt);
        if(Running==null || _wait>0) return;
        if(!_steps.TryPeek(out var line)) { Stop(); return; }
        var (op,seconds,label)=Parse(line);
        if(casting && op is "cast" or "doability") return;
        _steps.Dequeue();
        switch(op)
        {
            case "pause": _wait=seconds; break;
            case "timer":
                _timers.RemoveAll(t=>t.Name.Equals(label,StringComparison.OrdinalIgnoreCase));
                _timers.Add((label,seconds));
                Message?.Invoke($"{label} · {seconds:0.##}s timer started");
                break;
            default: Command?.Invoke(line); break;
        }
    }
}
