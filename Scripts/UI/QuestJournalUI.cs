using static CampCheck.UI.Folio;
using CampCheck.Game.Characters;
using System;
using System.Collections.Generic;
using System.Text;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using Godot;

namespace CampCheck.UI;

/// <summary>
/// Quest journal (toggled with J by the lead): lists ongoing quests accepted from NPC dialogs, shows each
/// objective's progress, whether it is ready to turn in, rewards, and a completed-quests section.
/// Mirrors the runtime QuestLog live while open.
/// </summary>
public partial class QuestJournalUI : CanvasLayer
{
    private readonly ContentRuntime _runtime;

    private Control _root = null!;
    private VBoxContainer _listBox = null!;
    private VBoxContainer _detailBox = null!;
    private Label _countLabel = null!;
    private string? _selectedQuestId;
    private bool _dirty = true;

    public QuestJournalUI(ContentRuntime runtime, CharacterState character)
    {
        _character = character;
        _runtime = runtime ?? throw new ArgumentNullException(nameof(runtime));
        Name = "QuestJournalUI";
        Layer = 22;
        BuildUi();
        _runtime.QuestAccepted += OnQuestAccepted;
        _runtime.QuestProgress += OnQuestProgress;
        _runtime.QuestCompleted += OnQuestCompleted;
        Refresh();
        SetProcess(true);
    }

    public bool IsOpen => _root.Visible;
    public int ActiveCount => _runtime.Quests.ActiveCount + _otherZones.Count + (Notes?.Invoke().Count(n => !n.Note.Done) ?? 0);
    /// <summary>EverQuest's own quests, from every zone.</summary>
    internal Func<IEnumerable<(Game.Quests.QuestNote Note, QuestEntry Entry)>>? Notes { get; set; }
    public string SelectedQuestId => _selectedQuestId ?? "";

    private readonly CharacterState _character;
    private LineEdit _search = null!;
    private OptionButton _zone = null!;
    private readonly Button[] _tabs = new Button[3];
    private int _status;
    private Label _badge = null!;
    private Button _track = null!, _copy = null!;
    private string? _tracked;
    private ScrollContainer _details = null!;
    private Label _tracker = null!;
    private record Entry(QuestDef Quest, ZoneContentDef Zone, QuestEntry? Active)
    {
        public string Giver => Zone.FindNpc(Quest.GiverNpcId)?.Name ?? Quest.GiverNpcId;
        public bool Ready => Active?.ReadyToTurnIn == true;
        public string State => Active == null ? "Done" : Ready ? "Ready" : $"{Active.Steps.Sum(s => s.Current)} / {Active.Steps.Sum(s => s.Def.Count)}";
        public (string, int) Symbol => Quest.Id switch
        {
            var id when id.Contains("spider") => ("spider", 5),
            var id when id.Contains("wolf") => ("paw", 6),
            var id when id.Contains("wasp") => ("wasp", 4),
            var id when id.Contains("skeleton") => ("bone", 3),
            _ => ("MainHand", 2)
        };
    }
    private void BuildUi()
    {
        _root = Root(this, "QuestJournalRoot");
        var p = Window(_root, 1920, 1600, "QUEST JOURNAL", "Deeds and errands from the roads of Norrath", "leaf", Close,
            out _badge, out _, "■   Active      ■   Ready to turn in      ▪   Completed       •      Select a quest to read its details");
        Box(p, 54, 196, 840, 1298);
        Box(p, 934, 196, 932, 1298);
        _search = At(p, new LineEdit { PlaceholderText = "Search quests, givers and zones", ClearButtonEnabled = true }, 84, 226, 466, 72);
        Field(_search, 21);
        _search.TextChanged += _ => Refresh();
        _zone = At(p, new OptionButton { FitToLongestItem = false, ClipText = true }, 568, 226, 296, 72);
        Field(_zone, 23);
        _zone.ItemSelected += _ => Refresh();
        int left = 86;
        for (int i = 0; i < 3; i++)
        {
            int index = i, w = new[] { 76, 112, 164 }[i];
            _tabs[i] = Btn(p, new[] { "All", "Active", "Completed" }[i], left, 320, w, 56, () => { _status = index; Refresh(); }, size: 22);
            left += w + 5;
        }
        _countLabel = Txt(p, "", 466, 318, 280, 60, 22, Muted, align: Right);
        Btn(p, "Reset", 770, 318, 94, 58, () => { _status = 0; _zone.Selected = 0; _search.Text = ""; Refresh(); }, size: 20);
        Rule(p, 84, 402, 780);
        Scroll(p, 86, 418, 786, 1052, out _listBox);
        _details = Scroll(p, 976, 230, 858, 1120, out _detailBox);
        Rule(p, 936, 1374, 926);
        _track = Btn(p, "Track quest", 976, 1398, 204, 68, () =>
        {
            _tracked = _tracked == _selectedQuestId ? null : _selectedQuestId;
            Refresh();
        });
        _copy = Btn(p, "Copy details", 1590, 1398, 232, 68, () =>
        {
            var entry = Entries().FirstOrDefault(e => e.Quest.Id == _selectedQuestId);
            if (entry == null) return;
            DisplayServer.ClipboardSet($"{entry.Quest.Title} · {entry.Zone.ZoneName} · {entry.Giver}\n{entry.Quest.Summary}\n{entry.State}");
            _copy.Text = "Copied";
        });
        _tracker = new Label { MouseFilter = Control.MouseFilterEnum.Ignore, Visible = false, HorizontalAlignment = Center };
        _tracker.AddThemeColorOverride("font_color", new Color(Gold));
        _tracker.AddThemeConstantOverride("outline_size", 6);
        _tracker.AddThemeFontSizeOverride("font_size", 25);
        AddChild(_tracker);
        UiKit.Place(_tracker, Control.LayoutPreset.CenterTop, -560, 84, 560, 172);
        _root.Hide();
    }

    private ZoneContentDef Area(string id) => _runtime.Zone.FindQuest(id) != null ? _runtime.Zone :
        ClassicZoneContentDatabase.Zones.Values.FirstOrDefault(z => z.FindQuest(id) != null) ?? _runtime.Zone;
    // Saved quests from other zones are read-only here. Only the local quest log receives gameplay events.
    private readonly List<Entry> _otherZones = new();
    internal void RestoreOtherZones(Dictionary<string, int[]> progress)
    {
        _otherZones.Clear();
        foreach (var (id, counts) in progress)
        {
            if (_runtime.Quests.IsActive(id) || _runtime.Quests.IsCompleted(id)) continue;
            var area = Area(id);
            if (area.FindQuest(id) is not { } quest) continue;
            var snapshot = new QuestEntry { Def = quest };
            for (int i = 0; i < quest.Steps.Count; i++)
                snapshot.Steps.Add(new QuestStepState { Def = quest.Steps[i], Current = i < counts.Length ? counts[i] : 0 });
            _otherZones.Add(new Entry(quest, area, snapshot));
        }
        Refresh();
    }
    private IEnumerable<Entry> Entries()
    {
        foreach (var entry in _runtime.Quests.ActiveEntries)
            yield return new Entry(entry.Def, Area(entry.Def.Id), entry);
        foreach (var e in _otherZones) yield return e;
        foreach (var (note, entry) in Notes?.Invoke() ?? [])
            yield return new Entry(entry.Def, new ZoneContentDef { ZoneName = note.ZoneName }, note.Done ? null : entry);
        foreach (var id in _runtime.Quests.CompletedQuestIds.Distinct())
        {
            var area = Area(id);
            if (!_runtime.Quests.IsActive(id) && area.FindQuest(id) is { } q) yield return new Entry(q, area, null);
        }
    }
    private void UpdateTracker()
    {
        var active = _tracked == null ? null : Entries().FirstOrDefault(e => e.Quest.Id == _tracked)?.Active;
        _tracker.Visible = active != null && !IsOpen;
        if (active == null) return;
        var step = active.Steps.FirstOrDefault(s => !s.Done);
        _tracker.Text = active.Def.Title + "   ·   " + (step == null ? "Ready to turn in" : $"{StepDescription(step.Def)}  {step.Current}/{step.Def.Count}");
    }

    public void Refresh()
    {
        _dirty = false;
        UpdateTracker();
        _badge.Text = $"{_character.Name}   •   {_character.ClassName}   •   Level {_character.Level}";
        var all = Entries().ToList();
        var old = _zone.Selected <= 0 ? "All zones" : _zone.Text;
        _zone.Clear();
        _zone.AddItem("All zones");
        foreach (string area in all.Select(e => e.Zone.ZoneName).Distinct().Order())
        {
            _zone.AddItem(area);
            if (area == old) _zone.Selected = _zone.ItemCount - 1;
        }
        for (int i = 0; i < 3; i++) Mark(_tabs[i], _status == i);
        var visible = all.Where(e => (_zone.Selected <= 0 || e.Zone.ZoneName == _zone.Text)
            && (_status == 0 || (_status == 1) == (e.Active != null))
            && $"{e.Quest.Title} {e.Giver} {e.Zone.ZoneName}".Contains(_search.Text.Trim(), StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(e => e.Ready).ThenBy(e => e.Active == null).ToList();
        _countLabel.Text = $"{visible.Count} quests";
        var chosen = visible.FirstOrDefault(e => e.Quest.Id == _selectedQuestId) ?? visible.FirstOrDefault();
        _selectedQuestId = chosen?.Quest.Id;
        Clear(_listBox);
        foreach (var group in visible.GroupBy(e => e.Zone.ZoneName))
        {
            var head = new Control { CustomMinimumSize = new(740, 44) };
            _listBox.AddChild(head);
            Section(head, group.Key, 10, 4, 700);
            Txt(head, group.Count().ToString(), 712, 0, 48, 44, 21, Muted, align: Right);
            foreach (var e in group)
            {
                var row = Row(_listBox, 108, () => { _selectedQuestId = e.Quest.Id; Refresh(); }, e == chosen);
                var (icon, tone) = e.Symbol;
                Icon(row, icon, 20, 14, 80, tone);
                Txt(row, e.Quest.Title, 122, 8, 496, 52, e.Quest.Title.Length > 25 ? 24 : 29, Gold, true);
                Txt(row, e.Giver, 122, 56, 496, 44, 22, Muted);
                Box(row, 626, 30, 118, 48, e.Ready ? "19281e" : "211f1f", e.Ready ? "466945" : "614f30", 12);
                Txt(row, (_tracked == e.Quest.Id ? "● " : "") + e.State, 626, 30, 118, 48, 21, e.Ready ? Green : Gold, align: Center, bold: true);
            }
        }
        Clear(_detailBox);
        _details.ScrollVertical = 0;
        _track.Visible = chosen?.Active != null;
        _track.Text = _tracked == _selectedQuestId ? "Tracking" : "Track quest";
        _copy.Visible = chosen != null;
        _copy.Text = "Copy details";
        if (chosen == null)
        {
            Txt(_listBox, all.Count == 0 ? "No quests yet" : "No matching quests", 0, 0, 740, 66, 30, Gold, true);
            Txt(_detailBox, all.Count == 0 ? "Hail the people of Norrath. What they ask for is noted here." : "Try resetting your filters.", 0, 0, 750, 64, 25, Muted);
            return;
        }
        var q = chosen.Quest;
        var canvas = new Control { CustomMinimumSize = new(820, 1080) };
        _detailBox.AddChild(canvas);
        var (glyph, tint) = chosen.Symbol;
        Icon(canvas, glyph, 0, 0, 108, tint);
        Txt(canvas, q.Title, 136, 0, 694, 72, q.Title.Length > 24 ? 32 : 44, Gold, true, wrap: true);
        Txt(canvas, chosen.Zone.ZoneName, 136, 68, 690, 46, 25, "d0c4b2");
        Txt(canvas, "●  " + (chosen.Ready ? "Ready to turn in" : chosen.Active == null ? "Completed" : "In progress"), 136, 112, 680, 48, 23, chosen.Ready ? Green : Gold);
        int y = 178;
        void Fact(string key, string value)
        {
            Txt(canvas, key, 0, y, 220, 46, 24, White, bold: true);
            Txt(canvas, value, 220, y, 608, 46, 24, "ffffff", bold: true);
            y += 46;
        }
        void Heading(string title)
        {
            Rule(canvas, 0, y + 18, 832);
            Section(canvas, title, 0, y + 38, 830);
            y += 86;
        }
        Fact("Quest Giver", chosen.Giver);
        Fact("Location", chosen.Zone.ZoneName);
        if (q.MinLevel > 0) Fact("Suggested Level", q.MinLevel.ToString());
        Heading("Description");
        var description = Txt(canvas, q.Summary, 0, y, 826, 78, 26, "d6cfc2", wrap: true);
        y += Math.Max(88, (int)description.GetMinimumSize().Y) + 14;
        Heading("Objectives");
        for (int i = 0; i < q.Steps.Count; i++)
        {
            var step = q.Steps[i];
            int current = chosen.Active?.Steps[i].Current ?? step.Count;
            bool done = current >= step.Count;
            Txt(canvas, done ? "✓" : "□", 0, y, 44, 60, 28, done ? Green : Muted);
            Txt(canvas, StepDescription(step), 54, y, 655, 70, 24, "d0c6b4", bold: true, wrap: true);
            Txt(canvas, $"{current} / {step.Count}", 712, y, 116, 62, 24, done ? Green : Gold, align: Right);
            y += 78;
        }
        if (q.XpReward > 0 || q.CoinRewardCopper > 0 || q.ItemRewards.Count > 0) Heading("Rewards");
        if (q.XpReward > 0) Fact("Experience", $"{q.XpReward:N0} XP");
        if (q.CoinRewardCopper > 0) Fact("Coin", FormatCopper(q.CoinRewardCopper));
        foreach (string item in q.ItemRewards)
        {
            Box(canvas, 0, y + 10, 824, 102, "111318");
            var (symbol, tone) = ItemDatabase.Get(item) is { } reward ? CharacterSheetUI.ItemSymbol(reward) : ("MainHand", 1);
            Icon(canvas, symbol, 22, y + 24, 74, tone);
            Txt(canvas, ItemName(item), 114, y + 12, 690, 56, 28, Gold, true);
            Txt(canvas, ItemDatabase.Get(item)?.ItemType ?? "Item", 114, y + 64, 690, 40, 22, Muted);
            y += 120;
        }
        canvas.CustomMinimumSize = new(820, y + 16);
    }

    public void Open()
    {
        _root.Visible = true;
        _dirty = true;
        Refresh();
    }

    public void Close()
    {
        _root.Visible = false;
        UpdateTracker();
    }

    public void Toggle()
    {
        if (IsOpen) Close();
        else Open();
    }

    private void OnQuestAccepted(QuestDef quest) => MarkDirty();
    private void OnQuestProgress(QuestEntry entry, QuestStepState step) => MarkDirty();
    private void OnQuestCompleted(QuestDef quest, QuestReward reward) => MarkDirty();

    private void MarkDirty()
    {
        _dirty = true;
        if (IsOpen) Refresh(); else UpdateTracker();
    }

    public override void _Process(double delta)
    {
        if (IsOpen && _dirty) Refresh();
    }

    private string NpcName(string npcId)
    {
        if (string.IsNullOrWhiteSpace(npcId)) return "Unknown";
        NpcDef? def = _runtime.Zone.FindNpc(npcId);
        if (def != null) return def.Name;
        SpawnedNpc? spawned = _runtime.FindNpc(npcId);
        return spawned?.Name ?? npcId;
    }

    private string QuestTitle(string questId)
    {
        QuestDef? def = _runtime.Zone.FindQuest(questId);
        return def?.Title ?? questId;
    }

    private string StepDescription(QuestStepDef step)
    {
        if (!string.IsNullOrWhiteSpace(step.Description)) return step.Description;
        return step.Kind switch
        {
            QuestStepKind.KillMob => $"Slay {NpcName(step.TargetId)}",
            QuestStepKind.TalkTo => $"Speak with {NpcName(step.TargetId)}",
            QuestStepKind.CollectItem => $"Collect {ItemName(step.TargetId)}",
            _ => step.TargetId,
        };
    }

    private static string ItemName(string itemId)
    {
        if (string.IsNullOrWhiteSpace(itemId)) return "";
        ItemDef? item = ItemDatabase.Get(itemId);
        return item?.Name ?? itemId;
    }

    private static string FormatCopper(int copper) => CampCheck.Game.Items.Currency.Format(copper);

    public string GetJournalText()
    {
        var sb = new StringBuilder();
        IReadOnlyList<QuestEntry> entries = _runtime.Quests.ActiveEntries;
        IReadOnlyList<string> completed = _runtime.Quests.CompletedQuestIds;
        sb.AppendLine($"Quest Journal - {entries.Count} active, {completed.Count} completed");
        if (entries.Count == 0)
        {
            sb.AppendLine("No active quests.");
        }
        else
        {
            foreach (QuestEntry entry in entries)
            {
                QuestDef quest = entry.Def;
                sb.AppendLine($"Active: {quest.Title} (giver: {NpcName(quest.GiverNpcId)}) - {(entry.ReadyToTurnIn ? "READY TO TURN IN" : "IN PROGRESS")}");
                if (!string.IsNullOrWhiteSpace(quest.Summary)) sb.AppendLine($"  {quest.Summary}");
                foreach (QuestStepState step in entry.Steps)
                {
                    int needed = Math.Max(1, step.Def.Count);
                    sb.AppendLine($"  [{(step.Done ? "x" : " ")}] {StepDescription(step.Def)} ({step.Current}/{needed})");
                }
                sb.AppendLine($"  Rewards: {quest.XpReward} XP, {FormatCopper(quest.CoinRewardCopper)}" +
                              (quest.ItemRewards.Count > 0 ? ", items: " + string.Join(", ", quest.ItemRewards.ConvertAll(ItemName)) : ""));
            }
        }
        if (completed.Count > 0)
        {
            sb.AppendLine("Completed:");
            foreach (string questId in completed)
                sb.AppendLine($"  [x] {QuestTitle(questId)}");
        }
        return sb.ToString();
    }

    public override void _ExitTree()
    {
        _runtime.QuestAccepted -= OnQuestAccepted;
        _runtime.QuestProgress -= OnQuestProgress;
        _runtime.QuestCompleted -= OnQuestCompleted;
    }
}
