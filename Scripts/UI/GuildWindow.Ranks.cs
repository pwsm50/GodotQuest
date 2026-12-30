using CampCheck.Net;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

// The ranks of the guild and what each of them may do.
internal sealed partial class GuildWindow
{
    private static readonly (GuildMay May, string Text)[] Permissions =
    [
        (GuildMay.Hear, "Read the guild's chat"),
        (GuildMay.Speak, "Talk in the guild's chat"),
        (GuildMay.Invite, "Invite players"),
        (GuildMay.Remove, "Remove members of lower ranks"),
        (GuildMay.Promote, "Promote and demote members of lower ranks"),
        (GuildMay.Ranks, "Change lower ranks and their permissions"),
        (GuildMay.Motto, "Change the message of the day"),
        (GuildMay.Notes, "Change the notes of others"),
        (GuildMay.OfficerNotes, "Read and write officer notes"),
        (GuildMay.Events, "Add events, and change their own"),
        (GuildMay.AllEvents, "Change and cancel everyone's events"),
        (GuildMay.Raids, "Open private raids for the guild"),
        (GuildMay.Dkp, "Keep the DKP: awards, bids and who gets loot"),
        (GuildMay.DkpRules, "Change the rules for DKP and choose trackers"),
    ];
    private VBoxContainer _rankList = null!;
    private Draft _rankName = null!;
    private Label _rankInfo = null!;
    private readonly Button[] _permissions = new Button[Permissions.Length];
    private readonly Label[] _ticks = new Label[Permissions.Length], _permissionTexts = new Label[Permissions.Length];
    private Button _saveRank = null!, _addRank = null!, _dropRank = null!;
    private int _rankId;
    private GuildMay _rankWas, _rankMay;

    internal Button PermissionForTest(GuildMay may) => _permissions[Array.FindIndex(Permissions, p => p.May == may)];
    internal LineEdit RankNameForTest => _rankName.Field;
    internal Button SaveRankForTest => _saveRank;
    internal Button AddRankForTest => _addRank;
    internal Button DropRankForTest => _dropRank;

    private void BuildRanks(Control p)
    {
        Box(p, 48, 0, 600, PageHigh);
        Scroll(p, 62, 14, 572, PageHigh - 28, out _rankList, 4);
        Box(p, 666, 0, 1046, PageHigh);
        _rankName = new Draft(At(p, new LineEdit { MaxLength = 20 }, 692, 20, 480, 64));
        Field(_rankName.Field, 26);
        _rankName.Field.TextChanged += _ => ShowRankButtons();
        _rankInfo = Txt(p, "", 1190, 20, 496, 64, 21, Muted, wrap: true);
        for (int i = 0; i < Permissions.Length; i++)
        {
            var (may, text) = Permissions[i];
            var b = _permissions[i] = Btn(p, "", 692, 98 + i * 43, 994, 40, () => { _rankMay ^= may; ShowRankButtons(); });
            b.AddThemeStyleboxOverride("normal", Style("ffffff06", "ffffff00"));
            b.AddThemeStyleboxOverride("disabled", Style("ffffff02", "ffffff00"));
            b.AddThemeStyleboxOverride("hover", Highlight());
            _permissionTexts[i] = Txt(b, text, 64, 0, 900, 40, 22);
            _ticks[i] = Txt(b, "", 12, 0, 44, 40, 24, Green, align: Center, bold: true);
        }
        _saveRank = Btn(p, "Save changes", 692, 712, 320, 62, SaveRank, true, 22);
        _addRank = Btn(p, "Add a rank below", 1030, 712, 320, 62, () =>
        {
            int n = 1;
            while (_view!.Ranks.Any(k => k.Name == NewName(n))) n++;
            int below = _rankId;
            Ask(GuildAct.AddRank, NewName(n), w => w.Write(below));
        }, size: 22);
        _dropRank = Btn(p, "Remove rank", 1368, 712, 318, 62, () =>
        {
            int id = _rankId;
            AskFirst(Question.RemoveRank, $"Remove the rank {_view!.Ranks.First(k => k.Id == id).Name}?", "Its members get the next one down, or the one above if it is the lowest.", "Remove rank", () => Ask(GuildAct.DropRank, "", w => w.Write(id)));
        }, size: 22);
    }

    private static string NewName(int n) => n == 1 ? "New Rank" : $"New Rank {(char)('A' + n - 1)}";

    internal void ChooseRank(int id) { _rankId = id; Display(); }

    private void SaveRank()
    {
        (int id, uint may) = (_rankId, (uint)_rankMay);
        // What comes back from the server is the rank as it is then.
        _rankWas = _rankMay;
        Ask(GuildAct.EditRank, _rankName.Field.Text.Trim(), w => { w.Write(id); w.Write(may); });
    }

    private void ShowRanks(GuildView view)
    {
        var chosen = view.Ranks.FirstOrDefault(k => k.Id == _rankId) ?? view.Ranks[^1];
        Clear(_rankList);
        for (int i = 0; i < view.Ranks.Count; i++)
        {
            var k = view.Ranks[i];
            var row = Row(_rankList, 62, () => ChooseRank(k.Id), k == chosen);
            Txt(row, k.Name, 20, 0, 350, 62, 25, i == _rank ? Gold : White, true);
            Txt(row, Count(view.Members.Count(m => m.Rank == i), "member"), 380, 0, 170, 62, 21, Muted, align: Right);
        }
        // Another rank, or the same one without changes of the player's own.
        if (chosen.Id != _shownRank || _rankMay == _rankWas) _rankMay = chosen.May;
        (_rankWas, _shownRank, _rankId) = (chosen.May, chosen.Id, chosen.Id);
        _rankName.Load(chosen.Id.ToString(), chosen.Name);
        ShowRankButtons();
    }

    private int _shownRank;

    private void ShowRankButtons()
    {
        if (_view is not { } view) return;
        int at = view.Ranks.ToList().FindIndex(k => k.Id == _rankId);
        bool may = May(GuildMay.Ranks), below = at > _rank, leader = at == 0;
        for (int i = 0; i < Permissions.Length; i++)
        {
            var what = Permissions[i].May;
            bool on = _rankMay.HasFlag(what);
            _permissions[i].Disabled = !may || !below || !May(what);
            _ticks[i].Text = on ? "✓" : "–";
            _ticks[i].AddThemeColorOverride("font_color", new Color(on ? Green : "625e56"));
            _permissionTexts[i].AddThemeColorOverride("font_color", new Color(on ? White : Muted));
        }
        _rankName.Field.Editable = may && (below || leader && _rank == 0);
        _rankInfo.Text = leader ? "The leader may do everything." : !may ? "Your rank may not change ranks." : below ? "New members get the lowest rank." : "You can only change ranks below your own.";
        _saveRank.Visible = _rankName.Field.Editable;
        _saveRank.Disabled = _rankMay == _rankWas && !_rankName.Changed;
        _addRank.Visible = may && at >= _rank;
        _addRank.Disabled = view.Ranks.Count >= Guild.MostRanks;
        _dropRank.Visible = may && below;
        _dropRank.Disabled = view.Ranks.Count <= 2;
    }
}
