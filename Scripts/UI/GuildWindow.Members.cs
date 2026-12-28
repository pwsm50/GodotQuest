using CampCheck.Net;
using CampCheck.World;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

// Who is in the guild, and what can be done with one of them.
internal sealed partial class GuildWindow
{
    private static readonly (string Name, int X, int Wide)[] Columns = [("Name", 18, 262), ("Rank", 284, 210), ("Level", 498, 76), ("Class", 582, 180), ("Where", 768, 290)];
    private const int CardLeft = 1158, CardWide = 554;
    private LineEdit _search = null!, _inviteField = null!;
    private Button _offline = null!, _invite = null!;
    private readonly Button[] _heads = new Button[Columns.Length];
    private ScrollContainer _memberScroll = null!;
    private VBoxContainer _memberList = null!;
    private Label _memberName = null!, _memberInfo = null!, _memberFacts = null!, _noteLabel = null!, _officerLabel = null!;
    private Draft _note = null!, _officerNote = null!;
    private Button _saveNote = null!, _saveOfficer = null!, _up = null!, _down = null!, _whisper = null!, _group = null!, _lead = null!, _remove = null!;
    private string _member = "";
    private bool _showOffline = true;
    private int _sort = -1;
    private bool _backwards;

    internal Button PromoteForTest => _up;
    internal Button DemoteForTest => _down;
    internal Button RemoveForTest => _remove;
    internal Button InviteForTest => _invite;
    internal LineEdit InviteFieldForTest => _inviteField;
    internal Button LeadForTest => _lead;
    internal LineEdit NoteForTest => _note.Field;
    internal Button SaveNoteForTest => _saveNote;
    internal bool OfficerNoteShownForTest => _officerNote.Field.Visible;

    private void BuildMembers(Control p)
    {
        Box(p, 48, 0, 1092, PageHigh);
        _search = At(p, new LineEdit { PlaceholderText = "Search", ClearButtonEnabled = true }, 64, 14, 380, 60);
        Field(_search, 21);
        _search.TextChanged += _ => Display();
        _offline = Btn(p, "", 456, 14, 220, 60, () => { _showOffline = !_showOffline; Display(); }, size: 20);
        _inviteField = At(p, new LineEdit { PlaceholderText = "Name of a player", MaxLength = 30 }, 714, 14, 266, 60);
        Field(_inviteField, 21);
        _inviteField.TextSubmitted += _ => Invite();
        _invite = Btn(p, "Invite", 990, 14, 134, 60, Invite, size: 21);
        for (int i = 0; i < Columns.Length; i++)
        {
            int at = i;
            _heads[i] = Btn(p, Columns[i].Name, 62 + Columns[i].X - 14, 84, Columns[i].Wide, 40, () =>
            {
                (_backwards, _sort) = (_sort == at && !_backwards, at);
                Display();
            }, size: 19);
            _heads[i].Alignment = HorizontalAlignment.Left;
        }
        _memberScroll = Scroll(p, 62, 130, 1068, PageHigh - 146, out _memberList, 2);

        Box(p, CardLeft, 0, CardWide, PageHigh);
        int x = CardLeft + 26, w = CardWide - 52;
        _memberName = Txt(p, "", x, 12, w, 52, 32, Gold, true);
        _memberInfo = Txt(p, "", x, 60, w, 40, 23, White);
        _memberFacts = Txt(p, "", x, 104, w, 130, 22, Muted, wrap: true);
        _memberFacts.VerticalAlignment = VerticalAlignment.Top;
        (_noteLabel, _note, _saveNote) = NoteField(p, "Note", x, 244, w, false);
        (_officerLabel, _officerNote, _saveOfficer) = NoteField(p, "Officer note", x, 356, w, true);
        _up = Btn(p, "", x, 486, w, 56, () => Ask(GuildAct.Promote, _member, null), size: 21);
        _down = Btn(p, "", x, 550, w, 56, () => Ask(GuildAct.Demote, _member, null), size: 21);
        int half = (w - 10) / 2;
        _whisper = Btn(p, "Send a tell", x, 622, half, 56, () => { string to = _member; Close(); Whisper(to); }, size: 21);
        _group = Btn(p, "Invite to group", x + half + 10, 622, half, 56, () => InviteToGroup(_member), size: 21);
        _lead = Btn(p, "Make leader", x, 716, half, 56, () => { string to = _member; AskFirst(Question.HandOverGuild, $"Hand the guild to {to}?", "You get the rank below.", "Hand over", () => Ask(GuildAct.Lead, to, null)); }, size: 21);
        _remove = Btn(p, "Remove", x + half + 10, 716, half, 56, () => AskRemove(_member), size: 21);
    }

    private (Label, Draft, Button) NoteField(Control p, string title, int x, int y, int w, bool officer)
    {
        var label = Txt(p, title, x, y, w, 34, 20, Muted);
        var draft = new Draft(At(p, new LineEdit { MaxLength = Guild.MostNote }, x, y + 36, w - 112, 56));
        Field(draft.Field, 21);
        void Save() => Ask(GuildAct.Note, _member, w => { w.Write(officer); w.Write(draft.Field.Text.Trim()); });
        draft.Field.TextSubmitted += _ => Save();
        draft.Field.TextChanged += _ => ShowSave();
        return (label, draft, Btn(p, "Save", x + w - 102, y + 36, 102, 56, Save, size: 20));
    }

    private void ShowSave()
    {
        _saveNote.Disabled = !_note.Changed;
        _saveOfficer.Disabled = !_officerNote.Changed;
    }

    private void Invite()
    {
        if (_inviteField.Text.Trim() is not { Length: > 0 } name) return;
        Ask(GuildAct.Invite, name, null);
        _inviteField.Clear();
    }

    internal void ChooseMember(string name) { _member = name; Display(); }

    private IEnumerable<GuildView.Person> Sorted(GuildView view)
    {
        string find = _search.Text.Trim();
        var all = view.Members.Where(m => (_showOffline || m.Online)
            && $"{m.Name} {view.Ranks[m.Rank].Name} {ClassOf(m)} {m.Note}".Contains(find, StringComparison.OrdinalIgnoreCase));
        IEnumerable<GuildView.Person> sorted = _sort switch
        {
            0 => all.OrderBy(m => m.Name),
            1 => all.OrderBy(m => m.Rank).ThenBy(m => m.Name),
            2 => all.OrderByDescending(m => m.Level).ThenBy(m => m.Name),
            3 => all.OrderBy(ClassOf).ThenBy(m => m.Name),
            4 => all.OrderBy(m => !m.Online).ThenBy(m => m.Online ? ZoneNames.Of(m.Zone) : "").ThenByDescending(m => m.Seen),
            _ => all.OrderBy(m => !m.Online).ThenBy(m => m.Rank).ThenBy(m => m.Name),
        };
        return _backwards ? sorted.Reverse() : sorted;
    }

    private void ShowMembers(GuildView view)
    {
        _offline.Text = _showOffline ? "Hide offline" : "Show offline";
        _invite.Visible = _inviteField.Visible = May(GuildMay.Invite);
        for (int i = 0; i < _heads.Length; i++)
        {
            Mark(_heads[i], i == _sort);
            _heads[i].Text = $"  {Columns[i].Name}{(i != _sort ? "" : _backwards ? "  ▴" : "  ▾")}";
        }
        var chosen = view.Members.FirstOrDefault(m => m.Name == _member) ?? view.Members.FirstOrDefault(m => m.Name == Me()) ?? view.Members[0];
        _member = chosen.Name;
        Refill(_memberScroll, _memberList, () =>
        {
            foreach (var m in Sorted(view))
            {
                var row = Row(_memberList, 50, () => ChooseMember(m.Name), m == chosen);
                string color = m.Online ? White : Muted;
                string[] cells = [m.Name, view.Ranks[m.Rank].Name, m.Level.ToString(), ClassOf(m), m.Online ? ZoneNames.Of(m.Zone) : Ago(m.Seen)];
                for (int i = 0; i < cells.Length; i++) Txt(row, cells[i], Columns[i].X, 0, Columns[i].Wide - 8, 50, 22, i == 0 && m.Online ? Gold : color, i == 0);
            }
        });
        ShowMember(view, chosen);
    }

    private void ShowMember(GuildView view, GuildView.Person m)
    {
        bool self = m.Name == Me(), below = m.Rank > _rank;
        _memberName.Text = m.Name;
        _memberInfo.Text = $"Level {m.Level} {ClassOf(m)}   •   {view.Ranks[m.Rank].Name}";
        _memberFacts.Text = $"{(m.Online ? "In " + ZoneNames.Of(m.Zone) : "Last seen " + Ago(m.Seen))}\n{(m.Joined == 0 ? "" : $"Joined {Clock(m.Joined).ToString("MMMM d, yyyy", Plain)}")}";
        bool mayNote = self || May(GuildMay.Notes), officer = May(GuildMay.OfficerNotes);
        _noteLabel.Text = self ? "Your note, for everyone to see" : "Note";
        _note.Load(m.Name, m.Note);
        _note.Field.Editable = mayNote;
        _note.Field.PlaceholderText = mayNote ? "Such as other characters, or tradeskills" : "None";
        _saveNote.Visible = mayNote;
        _officerNote.Load(m.Name, m.OfficerNote);
        _officerLabel.Text = "Officer note, for ranks with that permission";
        _officerLabel.Visible = _officerNote.Field.Visible = _saveOfficer.Visible = officer;
        ShowSave();
        // Nobody reaches their own rank or a higher one.
        _up.Visible = _down.Visible = May(GuildMay.Promote) && !self && below;
        bool up = m.Rank - 1 > _rank, down = m.Rank + 1 < view.Ranks.Count;
        _up.Text = up ? $"Promote to {view.Ranks[m.Rank - 1].Name}" : "No higher rank below yours";
        _down.Text = down ? $"Demote to {view.Ranks[m.Rank + 1].Name}" : "Has the lowest rank";
        (_up.Disabled, _down.Disabled) = (!up, !down);
        _whisper.Visible = !self && m.Online;
        _group.Visible = !self && m.Online && Nearby(m.Name);
        _lead.Visible = !self && _rank == 0;
        _remove.Visible = !self && below && May(GuildMay.Remove);
    }
}
