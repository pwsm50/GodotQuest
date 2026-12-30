using CampCheck.Game;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using Godot;

namespace CampCheck.Net;

// Mythical items, of which this server has a single one each, see Relic. A game only asks for one. Here it is decided who may have it, which is
// whoever took part in the kill, written down before anything is given, and told to everybody, whose games then take away what still lies on
// corpses. docs/reference/mythical-items.md.
internal sealed partial class GameServer
{
    private Relic.Book _relic = new();
    internal Relic.Book RelicForTest => _relic;

    /// <summary>Reads who has what, and makes up for a server that stopped in between or whose folder comes from a backup.</summary>
    private void OpenRelic()
    {
        _relic = Relic.Open(_store.Folder, (UserFolder.File("once"), _store.Settings.World), out var lost);
        foreach (var loot in _relic.Looted.Where(l => !l.Given || lost.Contains(l)).ToList())
        {
            if (DroppedItems.FindId(loot.Item) is not { } id) continue;
            if (_store.HasRelic(loot.Item)) { _relic.NoteGiven(loot); continue; }
            // Only the second note knows of it, and here that character has never been.
            if (!_store.Knows(loot.Winner)) { _relic.Looted.Remove(loot); _relic.Keep(); continue; }
            _store.Owe(loot.Winner, RelicDeed(loot.Item));
            _relic.NoteGiven(loot);
            Log($"The one {NameOf(id)} goes to {loot.Called} once more, because nobody here has it.");
        }
    }

    private static string NameOf(string item) => ItemDatabase.Get(item)?.Name ?? item;
    private static string NameOf(int item) => DroppedItems.FindId(item) is { } id ? NameOf(id) : "item";
    private static byte[] RelicDeed(int item) => Wire.Pack(Msg.Deed, w => { w.Write((byte)Deed.Give); w.Write(item); w.Write(1); w.Write(0); });

    // ------------------------------------------------------------------------------------------------ who may loot it

    /// <summary>
    /// A creature with mythical items has died. Whoever took part may loot them, also if they died in the fight and are somewhere else by now.
    /// Whoever has lost the connection is for the game masters to decide about.
    /// </summary>
    private (IReadOnlyList<int> Items, bool Holds) Slain(SpawnedNpc npc, string zone, IReadOnlyCollection<ushort> fought, ushort most, IReadOnlyList<int> items, string corpse)
    {
        var left = items.Where(i => !_relic.Taken(i)).ToList();
        if (left.Count == 0) return (left, false);
        var kill = new Relic.Kill { Boss = npc.Name, Zone = zone, AtMs = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(), Items = left };
        foreach (ushort id in fought)
            if (GuestOf(id) is { Playing: true, Character: not "", Look: { } look } guest && !IsHidden(guest.Character)) kill.Fought[guest.Character] = look.Name;
        bool holds = GuestOf(most) is { } first && kill.Fought.ContainsKey(first.Character);
        if (holds) kill.Holder = GuestOf(most)!.Character;
        else kill.Corpse = corpse;
        _relic.Add(kill);
        Log($"{npc.Name} has died in {ZoneName(zone)} and leaves {string.Join(", ", left.Select(NameOf))}. These may loot it: {(kill.Fought.Count == 0 ? "nobody" : string.Join(", ", kill.Fought.Values))}.");
        return (left, holds);
    }

    /// <summary>A player's game gives a corpse up. Only what the server had let them have can lie on it.</summary>
    private bool LetsGo(ushort id, string item, string corpse)
    {
        int number = Relic.NumberOf(item);
        if (_relic.Taken(number) || GuestOf(id) is not { } guest || (_relic.Held(guest.Character, number) ?? _relic.On(corpse)) is not { } kill || kill.Corpse != corpse && kill.Holder != guest.Character) return false;
        (kill.Holder, kill.Corpse) = ("", corpse);
        _relic.Keep();
        return true;
    }

    private string? WhyNotLoot(ushort id, string corpse)
    {
        if (GuestOf(id) is not { } guest || _relic.On(corpse) is not { } kill) return "Nobody can take that any more.";
        if (!kill.Fought.ContainsKey(guest.Character)) return $"Only those who took part in the fight against {kill.Boss} can loot the {string.Join(" and the ", kill.Items.Select(NameOf))}. If you lost the connection in the fight, ask a game master with /petition.";
        (kill.Holder, kill.Corpse) = (guest.Character, "");
        _relic.Keep();
        return null;
    }

    private void MovedMythical(string from, string to)
    {
        if (_relic.On(from) is not { } kill) return;
        kill.Corpse = to;
        _relic.Keep();
    }

    /// <summary>A player takes one off a corpse that their game has.</summary>
    private void ClaimRelic(Guest guest, int item)
    {
        if (guest.Look == null || IsApart(guest)) return;
        if (_relic.Held(guest.Character, item) is not { } kill || !kill.Fought.ContainsKey(guest.Character) || !LootMythical(guest.Character, guest.Look.Name, item)) TellRelic(guest);
    }

    /// <summary>It is theirs, and nobody will ever get another. False if somebody was first.</summary>
    private bool LootMythical(string character, string name, int item)
    {
        if (_relic.Take(item, character, name) is not { } loot) return false;
        if (_guests.Values.FirstOrDefault(g => g.Playing && g.Character == character) is { } here) Owe(here, RelicDeed(item));
        else _store.Owe(character, RelicDeed(item));
        _relic.NoteGiven(loot);
        DropLots(item);
        if (DroppedItems.FindId(item) is { } id) foreach (var zone in _zones.Values) zone.StripMythical(id);
        Log($"{name} has the one {NameOf(item)} of this server.");
        var all = _guests.Values.Where(g => g.Playing).ToList();
        foreach (var other in all) TellRelic(other);
        Tell(all, $"{name} has taken the {NameOf(item)}. There will never be another in this world.");
        return true;
    }

    /// <summary>Only the breastplate makes anybody prismatic, so whoever says that they are must have it by their last save.</summary>
    private bool MayShine(Guest guest, string character, PlayerLook look) => (guest.Shines = look.Prismatic) && _store.RelicIsWith(character, Relic.Number);

    /// <summary>A save tells that they have it now, or no longer.</summary>
    private void Reshine(Guest guest)
    {
        if (guest.Look is not { } look || !guest.Shines && !look.Prismatic) return;
        bool now = guest.Shines && _store.RelicIsWith(guest.Character, Relic.Number);
        if (now == look.Prismatic) return;
        guest.Look = look with { Prismatic = now };
        foreach (var other in Near(guest)) Show(other, guest);
    }

    private void TellRelic(Guest guest) => Send(guest, Msg.Relic, w =>
    {
        w.Write((ushort)_relic.Looted.Count);
        foreach (var loot in _relic.Looted) { w.Write(loot.Item); w.Write(loot.TakenMs); w.Write(loot.Called); }
    });

    // ------------------------------------------------------------------------------------------------ for the staff

    /// <summary>Somebody lost the connection in the fight. A game master says that they took part.</summary>
    private void CountIn(Guest? by, Person person, Action<string> say)
    {
        if (person.Account == by?.Account) { say("You cannot do that for your own account."); return; }
        if (person.Character == "") { say("Use: gmfought <character>"); return; }
        if (_relic.Open is not { } kill) { say("No kill has left a mythical item that nobody has yet."); return; }
        string what = string.Join(" and ", kill.Items.Where(i => !_relic.Taken(i)).Select(NameOf));
        string where = $"{kill.Boss} in {ZoneName(kill.Zone)}, {DateTimeOffset.FromUnixTimeMilliseconds(kill.AtMs):yyyy-MM-dd HH:mm} UTC";
        if (!kill.Fought.TryAdd(person.Character, person.Name)) { say($"{person.Name} may loot it already: {what} of {where}."); return; }
        _relic.Keep();
        bool bids = AddToLots(kill, person.Character, person.Name);
        NoteDeed(by, "counts in for the kill", person.Account, person.Name, where);
        Inform(person, $"{Signed(by)} says that you took part in the fight against {kill.Boss}. You may loot the {what}.");
        say($"{person.Name} may loot the {what} of {where}.{(bids ? " A raid bids for it, and whoever decides there can give it to them." : kill.Corpse == "" ? kill.Holder == "" ? " It lies on no corpse any more, so give it with gmgive." : $" {kill.Fought.GetValueOrDefault(kill.Holder, "Somebody")} has the corpse now." : "")}");
    }

    /// <summary>The corpse is gone, or its keeper does not come back. This counts as looting it, so there is still only one.</summary>
    private void GiveMythical(Guest? by, Person person, ItemDef item, Action<string> say)
    {
        int number = Relic.NumberOf(item.Id);
        if (_relic.Of(number) is { } loot) { say($"{loot.Called} has looted the {item.Name}. There is only one on this server."); return; }
        if (_relic.Kills.FindLast(k => k.Items.Contains(number)) is not { } kill) { say($"No kill has left the {item.Name} yet."); return; }
        if (!kill.Fought.ContainsKey(person.Character)) { say($"{person.Name} did not take part in the fight against {kill.Boss}. If they lost the connection, use gmfought {person.Name} first."); return; }
        if (!LootMythical(person.Character, person.Name, number)) { say("The server could not write that down."); return; }
        NoteDeed(by, "gives to", person.Account, person.Name, item.Name);
        say($"{person.Name} gets the {item.Name}{(person.Here == null ? " when they come back" : "")}.");
    }

    // ------------------------------------------------------------------------------------------------ undone characters

    private IEnumerable<(int Number, string Id)> Mythical => _relic.Looted.Select(l => (l.Item, DroppedItems.FindId(l.Item)!)).Where(i => i.Item2 != null);
    private List<int> MythicalOf(string character) => Mythical.Where(i => _store.RelicIsWith(character, i.Number)).Select(i => i.Number).ToList();

    /// <summary>An older state of a character is about to come back. What it still has of what they have given away since stays with the others.</summary>
    private string BeforeRestore(string text, List<int> had)
        => Mythical.Where(i => !had.Contains(i.Number)).Aggregate(text, (now, i) => Relic.Without(now, i.Id));

    /// <summary>The older state is from before they took it, and nobody else has it.</summary>
    private void AfterRestore(string character, List<int> had)
    {
        foreach (var (number, id) in Mythical.Where(i => had.Contains(i.Number)).ToList())
            if (!_store.HasRelic(number) && !_zones.Values.Any(z => z.HasOnGround(id))) _store.Owe(character, RelicDeed(number));
    }
}

internal sealed partial class ServerStore
{
    internal bool Knows(string character) => _characters.ContainsKey(character);

    /// <summary>Whether that character has it, by the last save.</summary>
    internal bool RelicIsWith(string character, int item) => Holds(Path.Combine(CharacterFolder, character + ".json"), item) || IsOwed(Path.Combine(LedgerFolder, character + ".json"), item);

    /// <summary>Whether anybody here has it, it lies on the ground, a merchant has it or it is on its way to somebody.</summary>
    internal bool HasRelic(int item)
    {
        static IEnumerable<string> All(string folder) => Directory.Exists(folder) ? Directory.EnumerateFiles(folder, "*.json", SearchOption.AllDirectories) : [];
        return All(CharacterFolder).Any(f => Holds(f, item)) || All(Path.Combine(Folder, "zones")).Any(f => Holds(f, item)) || All(LedgerFolder).Any(f => IsOwed(f, item));
    }

    private static bool Holds(string path, int item)
    {
        try { return File.Exists(path) && DroppedItems.FindId(item) is { } id && Relic.IsIn(File.ReadAllText(path), id); }
        // Rather none than two.
        catch (IOException ex) { GD.PushError($"{path} cannot be read: {ex.Message}"); return true; }
    }

    private static bool IsOwed(string path, int item)
    {
        if (!File.Exists(path)) return false;
        try { return System.Text.Json.JsonSerializer.Deserialize<Ledger>(File.ReadAllText(path))?.Dues.Any(d => Brings(d.Data)) == true; }
        catch (Exception ex) when (ex is IOException or System.Text.Json.JsonException) { GD.PushError($"{path} cannot be read: {ex.Message}"); return true; }
        // A thing goes by its number or by its name.
        bool Brings(byte[] data) => data.AsSpan().IndexOf(BitConverter.GetBytes(item)) >= 0 || DroppedItems.FindId(item) is { } id && data.AsSpan().IndexOf(System.Text.Encoding.UTF8.GetBytes(id)) >= 0;
    }
}
