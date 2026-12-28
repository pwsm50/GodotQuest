using System.Globalization;
using CampCheck.Game.Content;
using MoonSharp.Interpreter;
using MoonSharp.Interpreter.Interop;

namespace CampCheck.Game.Quests;

/// <summary>What a script passed to a command. Scripts mix numbers and text, and leave arguments out.</summary>
internal readonly struct LuaArgs(CallbackArguments from, int skip)
{
    public int Count => Math.Max(0, from.Count - skip);
    public DynValue this[int i] => i < Count ? from[i + skip] : DynValue.Nil;
    public bool Missing(int i) => this[i].IsNilOrNan();
    public double Number(int i, double otherwise = 0) => this[i] is { Type: DataType.Boolean } b ? b.Boolean ? 1 : 0 : this[i].CastToNumber() ?? otherwise;
    public float Float(int i, float otherwise = 0) => (float)Number(i, otherwise);
    public int Int(int i, int otherwise = 0) => (int)Math.Clamp(Number(i, otherwise), int.MinValue, int.MaxValue);
    public string Text(int i) => this[i].CastToString() ?? "";
    public bool Flag(int i, bool otherwise = false) => Missing(i) ? otherwise : this[i].CastToBool();
    public LuaThing? Thing(int i) => this[i].UserData?.Object as LuaThing;
    public Life? Creature(int i) => (Thing(i) as NpcThing)?.Life;
    public bool IsPlayer(int i) => Thing(i) is ClientThing;
    public Table? Table(int i) => this[i].Type == DataType.Table ? this[i].Table : null;
}

// The Lua side: loading scripts, and letting them call the game.
internal sealed partial class QuestEngine
{
    private const string BitName = "bit";

    private Script _lua = null!;
    private Table _eq = null!;
    private DynValue _player = null!, _nobody = null!;
    private Life? _current;
    private string? _encounter;
    private readonly Dictionary<string, Table?> _files = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, DynValue> _modules = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<(string Event, int Type), Dictionary<string, DynValue>> _registered = new();
    private readonly Dictionary<Life, DynValue> _things = new();

    internal Script Lua => _lua;

    private void BuildLua()
    {
        _lua = new Script(CoreModules.Preset_SoftSandbox | CoreModules.Coroutine);
        _lua.Options.DebugPrint = text => World.Log(text);
        var g = _lua.Globals;
        g["unpack"] = g.Get("table").Table.Get("unpack");
        var os = new Table(_lua);
        os["time"] = (Func<double>)(() => World.Date);
        os["clock"] = (Func<double>)(() => World.Now);
        g["os"] = os;
        g[BitName] = g.Get("bit32");

        // Script names for happenings are the names of their functions without "event_".
        var events = new Table(_lua);
        events.MetaTable = new Table(_lua) { ["__index"] = DynValue.NewCallback((_, a) => a[1]) };
        g["Event"] = events;
        foreach (string kind in new[] { "Mob", "NPC", "Client", "EntityList" }) g[kind] = new Table(_lua);
        g["ItemInst"] = Command((_, a) => Wrap(new ItemThing(this, a.Int(0))));
        g["Spell"] = Command((_, a) => Wrap(new SpellThing(this, a.Int(0))));

        _eq = new Table(_lua);
        _eq.MetaTable = new Table(_lua) { ["__index"] = DynValue.NewCallback((_, a) => EqCommand(a[1].CastToString() ?? "")) };
        g["eq"] = _eq;
        _player = Wrap(new ClientThing(this));
        _nobody = Wrap(new NoThing(this));
        g["require"] = Command((_, a) => Require(a.Text(0)));
        foreach (string module in new[] { "string_ext", "client_ext", "mob_ext", "npc_ext", "entity_list_ext", "general_ext", "directional" }) Require(module);
        WatchTrades();
        if (Rehearses) WatchTalk();
    }

    internal static DynValue Command(Func<ScriptExecutionContext, LuaArgs, DynValue> body, int skip = 0)
        => DynValue.NewCallback((context, args) => body(context, new LuaArgs(args, skip)));

    private DynValue Require(string name)
    {
        if (name == BitName) return _lua.Globals.Get(BitName);
        if (_modules.TryGetValue(name, out var done)) return done;
        string text = QuestScripts.Read("lua_modules/" + name) ?? throw new ScriptRuntimeException($"module '{name}' not found");
        var result = _lua.DoString(Readable(text), null, "lua_modules/" + name);
        return _modules[name] = result.IsNil() ? DynValue.True : result;
    }

    // Two things the original server's Lua lets pass and this one does not: empty statements and a semicolon after return.
    internal static string Readable(string text) => EmptyStatement().Replace(text.TrimStart('\uFEFF').Replace("ï»¿", ""), ";");

    [System.Text.RegularExpressions.GeneratedRegex(@";(?:[ \t]*;)+")]
    private static partial System.Text.RegularExpressions.Regex EmptyStatement();

    /// <summary>Reads a script into a table of its own, once for each key. Null when there is none or it does not work.</summary>
    private Table? Load(string path, string key)
    {
        if (_files.TryGetValue(key, out var known)) return known;
        if (QuestScripts.Read(path) is not { } text) return _files[key] = null;
        var own = new Table(_lua);
        own.MetaTable = new Table(_lua) { ["__index"] = _lua.Globals };
        _files[key] = own;
        try { _lua.DoString(Readable(text), own, path); }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            Errors++;
            Complain($"{path} does not load: {Describe(ex)}");
            return _files[key] = null;
        }
        return own;
    }

    private static string Describe(Exception ex) => ex is InterpreterException { DecoratedMessage: { Length: > 0 } message } ? message : ex.Message;

    private DynValue Call(DynValue function, Table e, Life? life, string where)
    {
        var (before, encounter) = (_current, _encounter);
        _current = life;
        try { return _lua.Call(function, e); }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            Errors++;
            Complain($"{where}: {Describe(ex)}");
            return DynValue.Nil;
        }
        finally { (_current, _encounter) = (before, encounter); }
    }

    internal void OpenEncounter(string name, DynValue? data = null)
    {
        string path = QuestScripts.Exists($"{World.Zone}/encounters/{name}") ? $"{World.Zone}/encounters/{name}" : $"global/encounters/{name}";
        if (_files.ContainsKey(path) || Load(path, path) is not { } file) return;
        string? before = _encounter;
        _encounter = path;
        if (file.Get("event_encounter_load") is { Type: DataType.Function } start)
        {
            var e = new Table(_lua);
            e["encounter"] = name;
            e["data"] = data ?? DynValue.NewString("");
            Call(start, e, null, path);
        }
        _encounter = before;
    }

    internal DynValue Wrap(LuaThing thing) => UserData.Create(thing, thing.Descriptor);
    internal DynValue Wrap(Life? life)
    {
        if (life == null) return _nobody;
        if (!_things.TryGetValue(life, out var made))
        {
            made = Wrap(new NpcThing(this, life));
            if (!life.Gone) _things[life] = made;
        }
        return made;
    }
    internal DynValue Wrap(SpawnedNpc? npc) => npc == null ? _nobody : Wrap(LifeOf(npc));
    internal DynValue Player => _player;
    internal DynValue Nobody => _nobody;
    internal DynValue ListOf(IEnumerable<DynValue> things) => Wrap(new ListThing(this, things.ToList()));
    internal DynValue ById(int id) => id == ClientThing.PlayerId ? _player : Wrap(_byId.GetValueOrDefault(id));

    /// <summary>Counts what scripts take and give back, so nothing a player hands over is lost.</summary>
    /// <summary>What still lies on the table of a trade.</summary>
    private static List<int> Laid(Table? trade)
        => trade == null ? [] : Enumerable.Range(1, 4).Select(i => trade.Get("item" + i).UserData?.Object as ItemThing).Where(i => i is { Exists: true }).Select(i => i!.Item).ToList();

    private void WatchTrades()
    {
        var items = Require("items").Table;
        foreach (string check in new[] { "check_turn_in", "count_handed_item" })
        {
            var original = items.Get(check);
            items[check] = Command((context, a) =>
            {
                _checks++;
                if (Rehearses) return Rehearsed(check, a);
                // The original sets items aside even when the set is not complete, and several tries in a row
                // would set the same item aside again.
                var kept = a.Creature(0)?.Kept;
                int before = kept?.Count ?? 0;
                var laid = check == "count_handed_item" ? Laid(a.Table(1)) : [];
                var result = context.Call(original, Rest(a));
                if (laid.Count > 0)
                {
                    var left = laid.ToList();
                    foreach (int item in Laid(a.Table(1)).Concat(kept?.Skip(before) ?? [])) left.Remove(item);
                    _counted.AddRange(left);
                }
                if (kept != null && check == "check_turn_in" && !result.CastToBool() && kept.Count > before) kept.RemoveRange(before, kept.Count - before);
                if (check == "check_turn_in" && result.CastToBool()) _accepted = true;
                return result;
            });
        }
        var give = items.Get("return_items");
        items["return_items"] = Command((context, a) =>
        {
            var result = context.Call(give, Rest(a));
            _returned = true;
            _refused |= result.CastToBool();
            return result;
        });
    }

    private static DynValue[] Rest(LuaArgs a) => Enumerable.Range(0, a.Count).Select(i => a[i]).ToArray();
}

/// <summary>A thing in the world as a script sees it.</summary>
internal abstract class LuaThing(QuestEngine engine)
{
    protected QuestEngine Engine { get; } = engine;
    protected QuestWorld World => Engine.World;
    /// <summary>The scripts' own additions live in the global table of this name.</summary>
    protected abstract string Kind { get; }
    public virtual bool Exists => true;
    internal IUserDataDescriptor Descriptor => ThingDescriptor.For(Kind);

    /// <summary>Null when there is no such command.</summary>
    protected internal abstract DynValue? Do(string command, LuaArgs a);
    protected internal virtual DynValue? Field(string name) => null;

    protected static DynValue Of(double value) => DynValue.NewNumber(value);
    protected static DynValue Of(bool value) => DynValue.NewBoolean(value);
    protected static DynValue Of(string value) => DynValue.NewString(value);
    protected static DynValue Done => DynValue.Nil;

    /// <summary>What a command answers when it cannot be carried out.</summary>
    internal static DynValue Blank(QuestEngine engine, string command)
        => command.StartsWith("CastTo", StringComparison.Ordinal) || command is "GetMob" or "GetTarget" or "GetPet" or "GetOwner" or "GetGroup" or "GetRaid" or "GetHateTop" or "GetHateRandom" or "GetItem" or "GetNPC" or "GetHateRandomClient" ? engine.Nobody
            : command.EndsWith("Name", StringComparison.Ordinal) || command is "Race" or "Class" ? DynValue.NewString("")
            : command.EndsWith("List", StringComparison.Ordinal) ? engine.ListOf([])
            : command.StartsWith("Get", StringComparison.Ordinal) || command.StartsWith("Count", StringComparison.Ordinal) || command.StartsWith("Calculate", StringComparison.Ordinal) || command.EndsWith("Count", StringComparison.Ordinal) ? DynValue.NewNumber(0)
            : command.StartsWith("Is", StringComparison.Ordinal) || command.StartsWith("Has", StringComparison.Ordinal) || command.StartsWith("Check", StringComparison.Ordinal) || command.StartsWith("Find", StringComparison.Ordinal) ? DynValue.False
            : DynValue.Nil;

    private DynValue Run(string command, LuaArgs a)
    {
        if (!Exists && this is not (NoThing or NpcThing)) return Blank(Engine, command);
        if (command is "CastSpell" or "SpellFinished" or "MovePC" or "GMMove" or "AddToHateList" or "SetZoneFlag" or "KeyRingAdd" or "SetBindPoint" or "MoveTo" or "Signal") Engine.WouldAct = true;
        if (command is "Say" or "Sayy" or "Shout" or "Emote" or "Message" or "Faction" || command.StartsWith("Set", StringComparison.Ordinal)) Engine.Answered = true;
        if (Do(command, a) is { } answer) return answer;
        Engine.Complain($"{Kind}:{command} is not built");
        return Blank(Engine, command);
    }

    private sealed class ThingDescriptor(string kind) : IUserDataDescriptor
    {
        private static readonly Dictionary<string, ThingDescriptor> Known = new();
        private readonly Dictionary<string, DynValue> _commands = new();

        internal static ThingDescriptor For(string kind)
        {
            lock (Known) return Known.TryGetValue(kind, out var d) ? d : Known[kind] = new ThingDescriptor(kind);
        }

        public string Name => kind;
        public Type Type => typeof(LuaThing);

        public DynValue Index(Script script, object obj, DynValue index, bool isDirectIndexing)
        {
            var thing = (LuaThing)obj;
            string name = index.CastToString() ?? "";
            if (name == "valid") return DynValue.NewBoolean(thing.Exists);
            if (name == "null") return DynValue.NewBoolean(!thing.Exists);
            if (thing.Field(name) is { } field) return field;
            // The library looks for items slot by slot, which is not how bags work here.
            if (name != "HasItem" && script.Globals.Get(kind).Table?.Get(name) is { Type: DataType.Function } added) return added;
            if (kind is "NPC" or "Client" && script.Globals.Get("Mob").Table.Get(name) is { Type: DataType.Function } shared) return shared;
            lock (_commands)
                return _commands.TryGetValue(name, out var command) ? command
                    : _commands[name] = DynValue.NewCallback((_, args) => args.Count > 0 && args[0].UserData?.Object is LuaThing self ? self.Run(name, new LuaArgs(args, 1)) : DynValue.Nil, name);
        }

        public bool SetIndex(Script script, object obj, DynValue index, DynValue value, bool isDirectIndexing) => false;
        public string AsString(object obj) => kind;
        public DynValue? MetaIndex(Script script, object obj, string metaname) => null;
        public bool IsTypeCompatible(Type type, object obj) => type.IsInstanceOfType(obj);
    }
}

/// <summary>Stands for someone who is not there. Everything asked of it comes to nothing.</summary>
internal sealed class NoThing(QuestEngine engine) : LuaThing(engine)
{
    protected override string Kind => "Nobody";
    public override bool Exists => false;
    protected internal override DynValue? Do(string command, LuaArgs a) => Blank(Engine, command);
}

internal sealed class ListThing(QuestEngine engine, List<DynValue> things) : LuaThing(engine)
{
    protected override string Kind => "List";
    protected internal override DynValue? Do(string command, LuaArgs a) => null;
    protected internal override DynValue? Field(string name)
    {
        if (name != "entries") return null;
        int next = 0;
        return DynValue.NewCallback((_, _) => next < things.Count ? things[next++] : DynValue.Nil);
    }
}

internal sealed class HateThing(QuestEngine engine, DynValue who) : LuaThing(engine)
{
    protected override string Kind => "Hate";
    protected internal override DynValue? Do(string command, LuaArgs a) => null;
    protected internal override DynValue? Field(string name) => name switch { "ent" => who, "hate" or "damage" => Of(1), "frenzy" => Of(false), _ => null };
}

internal sealed class ItemThing(QuestEngine engine, int item) : LuaThing(engine)
{
    public int Item => item;
    protected override string Kind => "Item";
    public override bool Exists => item > 0;
    protected internal override DynValue? Do(string command, LuaArgs a) => command switch
    {
        "GetID" or "GetItemID" => Of(item),
        "GetCharges" => Of(1),
        "GetName" => Of(Items.DroppedItems.FindId(item) is { } id ? Items.ItemDatabase.Get(id)?.Name ?? "" : ""),
        "GetItem" => Engine.Wrap(this),
        "NoDrop" => Of(true),
        _ => null,
    };
}

internal sealed class SpellThing(QuestEngine engine, int spell) : LuaThing(engine)
{
    protected override string Kind => "Spell";
    public override bool Exists => spell > 0;
    protected internal override DynValue? Do(string command, LuaArgs a) => command switch { "ID" or "GetID" => Of(spell), "ResistDiff" => Of(0), _ => null };
}
