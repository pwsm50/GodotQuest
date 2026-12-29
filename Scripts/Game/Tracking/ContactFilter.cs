namespace CampCheck.Game.Tracking;

internal enum ContactOrder : byte { Distance, Name, Level }

/// <summary>
/// How one character wants the tracking list: a text, the kinds to show and the order. Each part works only from a certain skill
/// on (<see cref="TrackingRules"/>). What was set stays, and works again once the skill is back.
/// </summary>
internal sealed class ContactFilter : IComparer<Contact>
{
    private const int AllKinds = 0b1111;
    private int _kinds = AllKinds;
    private ContactOrder _by;
    private bool _down;

    internal string Text { get; set; } = "";
    internal ContactOrder Order { get; private set; }
    internal bool Reversed { get; private set; }

    internal bool Shows(ContactKind kind) => (_kinds >> (int)kind & 1) != 0;
    internal void Toggle(ContactKind kind) => _kinds ^= 1 << (int)kind;

    internal void Show(ContactKind kind, bool shown) { if (Shows(kind) != shown) Toggle(kind); }
    internal void SortBy(ContactOrder order, bool reversed) => (Order, Reversed) = (order, reversed);

    /// <summary>Sorts by this. A second time turns the order around.</summary>
    internal void SortBy(ContactOrder order)
    {
        Reversed = order == Order && !Reversed;
        Order = order;
    }

    /// <summary>Fills a list with what the filters let through. The contacts come nearest first.</summary>
    internal void Apply(IReadOnlyList<Contact> found, int skill, List<Contact> into)
    {
        into.Clear();
        string text = skill >= TrackingRules.SearchSkill ? Text.Trim() : "";
        int kinds = skill >= TrackingRules.KindSkill ? _kinds : AllKinds;
        for (int i = 0; i < found.Count; i++)
        {
            var c = found[i];
            if ((kinds >> (int)c.Kind & 1) == 0 || text.Length > 0 && !c.Name.Contains(text, StringComparison.OrdinalIgnoreCase)) continue;
            into.Add(c);
        }
        if (skill < TrackingRules.SortSkill || Order == ContactOrder.Distance && !Reversed) return;
        (_by, _down) = (Order, Reversed);
        into.Sort(this);
    }

    public int Compare(Contact a, Contact b)
    {
        int order = _by switch
        {
            ContactOrder.Name => string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase),
            ContactOrder.Level => a.Level.CompareTo(b.Level),
            _ => a.Distance.CompareTo(b.Distance)
        };
        if (_down) order = -order;
        if (order == 0) order = a.Distance.CompareTo(b.Distance);
        return order != 0 ? order : string.CompareOrdinal(a.Id, b.Id);
    }
}
