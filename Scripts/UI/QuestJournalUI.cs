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

    public QuestJournalUI(ContentRuntime runtime)
    {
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
    public int ActiveCount => _runtime.Quests.ActiveCount;
    public string SelectedQuestId => _selectedQuestId ?? "";

    private void BuildUi()
    {
        _root = new Control
        {
            Name = "QuestJournalRoot",
            MouseFilter = Control.MouseFilterEnum.Stop,
            Visible = false,
        };
        AddChild(_root);
        _root.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);

        var dim = new ColorRect
        {
            Name = "QuestJournalDim",
            Color = new Color(0f, 0f, 0f, 0.58f),
            MouseFilter = Control.MouseFilterEnum.Stop,
        };
        _root.AddChild(dim);
        dim.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);

        var panel = new PanelContainer
        {
            Name = "QuestJournalPanel",
            MouseFilter = Control.MouseFilterEnum.Stop,
        };
        _root.AddChild(panel);
        panel.AnchorLeft = 0.055f;
        panel.AnchorTop = 0.055f;
        panel.AnchorRight = 0.945f;
        panel.AnchorBottom = 0.945f;
        panel.OffsetLeft = 0f;
        panel.OffsetTop = 0f;
        panel.OffsetRight = 0f;
        panel.OffsetBottom = 0f;
        panel.AddThemeStyleboxOverride("panel",
            UiKit.PanelStyle(new Color(0.055f, 0.05f, 0.04f, 0.985f), UiKit.PanelBorder, 12, 3, 26));

        var layout = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        layout.AddThemeConstantOverride("separation", 14);
        panel.AddChild(layout);

        var header = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        header.AddThemeConstantOverride("separation", 16);
        layout.AddChild(header);

        var title = UiKit.Label("QUEST JOURNAL", 42, UiKit.Gold, true);
        header.AddChild(title);
        header.AddChild(UiKit.Spacer());

        _countLabel = UiKit.Label("0 active  -  0 completed", 22, UiKit.Muted, true);
        _countLabel.VerticalAlignment = VerticalAlignment.Center;
        header.AddChild(_countLabel);

        var closeHint = UiKit.Label("J to close", 18, UiKit.Muted, false);
        closeHint.VerticalAlignment = VerticalAlignment.Center;
        header.AddChild(closeHint);

        var rule = new ColorRect { Color = new Color(0.62f, 0.52f, 0.32f, 0.55f), CustomMinimumSize = new Vector2(0, 2), MouseFilter = Control.MouseFilterEnum.Ignore };
        layout.AddChild(rule);

        var body = new HBoxContainer
        {
            MouseFilter = Control.MouseFilterEnum.Ignore,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
        };
        body.AddThemeConstantOverride("separation", 22);
        layout.AddChild(body);

        // Left: active quest list + completed list.
        var leftPanel = new PanelContainer { MouseFilter = Control.MouseFilterEnum.Stop, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, SizeFlagsVertical = Control.SizeFlags.ExpandFill, SizeFlagsStretchRatio = 0.31f, CustomMinimumSize = new Vector2(620, 0) };
        leftPanel.AddThemeStyleboxOverride("panel", UiKit.PanelStyle(new Color(0.035f, 0.035f, 0.032f, 0.92f), new Color(0.30f, 0.27f, 0.20f, 0.85f), 8, 1, 16));
        body.AddChild(leftPanel);

        var leftScroll = new ScrollContainer
        {
            Name = "QuestListScroll",
            MouseFilter = Control.MouseFilterEnum.Pass,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
        };
        leftPanel.AddChild(leftScroll);

        _listBox = new VBoxContainer
        {
            Name = "QuestList",
            MouseFilter = Control.MouseFilterEnum.Ignore,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
        };
        _listBox.AddThemeConstantOverride("separation", 9);
        leftScroll.AddChild(_listBox);

        // Right: selected quest detail.
        var rightPanel = new PanelContainer { MouseFilter = Control.MouseFilterEnum.Stop, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, SizeFlagsVertical = Control.SizeFlags.ExpandFill, SizeFlagsStretchRatio = 0.69f };
        rightPanel.AddThemeStyleboxOverride("panel", UiKit.PanelStyle(new Color(0.045f, 0.042f, 0.035f, 0.92f), new Color(0.30f, 0.27f, 0.20f, 0.85f), 8, 1, 20));
        body.AddChild(rightPanel);

        var rightScroll = new ScrollContainer
        {
            Name = "QuestDetailScroll",
            MouseFilter = Control.MouseFilterEnum.Pass,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
        };
        rightPanel.AddChild(rightScroll);

        _detailBox = new VBoxContainer
        {
            Name = "QuestDetail",
            MouseFilter = Control.MouseFilterEnum.Ignore,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
        };
        _detailBox.AddThemeConstantOverride("separation", 10);
        rightScroll.AddChild(_detailBox);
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
        if (IsOpen) Refresh();
    }

    public override void _Process(double delta)
    {
        if (IsOpen && _dirty) Refresh();
    }

    private void ClearChildren(Container container)
    {
        foreach (Node child in container.GetChildren())
        {
            container.RemoveChild(child);
            child.QueueFree();
        }
    }

    private static Button MakeListButton(string text, bool selected, bool ready, string tooltip)
    {
        Color bg = selected ? new Color(0.24f, 0.19f, 0.08f, 0.96f) : new Color(0.055f, 0.055f, 0.05f, 0.90f);
        Color border = selected ? UiKit.Gold : (ready ? new Color(0.49f, 0.86f, 0.52f, 0.75f) : new Color(0.32f, 0.29f, 0.22f, 0.75f));
        StyleBoxFlat normal = UiKit.PanelStyle(bg, border, 6, selected ? 2 : 1, 12);
        StyleBoxFlat hover = UiKit.PanelStyle(new Color(0.16f, 0.13f, 0.07f, 0.95f), UiKit.Gold, 6, 2, 12);
        var button = new Button
        {
            Text = text,
            Alignment = HorizontalAlignment.Left,
            CustomMinimumSize = new Vector2(0, 54),
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            MouseFilter = Control.MouseFilterEnum.Stop,
            MouseDefaultCursorShape = Control.CursorShape.PointingHand,
            FocusMode = Control.FocusModeEnum.None,
            ClipText = true,
            TooltipText = tooltip,
        };
        button.AddThemeStyleboxOverride("normal", normal);
        button.AddThemeStyleboxOverride("hover", hover);
        button.AddThemeStyleboxOverride("pressed", hover);
        button.AddThemeStyleboxOverride("focus", hover);
        button.AddThemeColorOverride("font_color", selected ? UiKit.Gold : UiKit.Text);
        button.AddThemeColorOverride("font_hover_color", UiKit.Gold);
        button.AddThemeColorOverride("font_pressed_color", UiKit.Gold);
        button.AddThemeFontSizeOverride("font_size", 22);
        return button;
    }

    private static Label Paragraph(string text, int fontSize, Color color, bool outline = true)
    {
        Label label = UiKit.Label(text, fontSize, color, outline);
        label.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        label.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        return label;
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

    private static string FormatCopper(int copper)
    {
        if (copper <= 0) return "0 copper";
        int platinum = copper / 1000;
        copper %= 1000;
        int gold = copper / 100;
        copper %= 100;
        int silver = copper / 10;
        int left = copper % 10;
        var parts = new List<string>();
        if (platinum > 0) parts.Add($"{platinum} platinum");
        if (gold > 0) parts.Add($"{gold} gold");
        if (silver > 0) parts.Add($"{silver} silver");
        if (left > 0) parts.Add($"{left} copper");
        return string.Join(" ", parts);
    }

    public void Refresh()
    {
        _dirty = false;
        IReadOnlyList<QuestEntry> entries = _runtime.Quests.ActiveEntries;
        IReadOnlyList<string> completed = _runtime.Quests.CompletedQuestIds;

        if (!string.IsNullOrEmpty(_selectedQuestId))
        {
            bool stillActive = false;
            foreach (QuestEntry entry in entries)
                if (string.Equals(entry.Def.Id, _selectedQuestId, StringComparison.OrdinalIgnoreCase)) { stillActive = true; break; }
            if (!stillActive) _selectedQuestId = null;
        }
        if (string.IsNullOrEmpty(_selectedQuestId) && entries.Count > 0)
            _selectedQuestId = entries[0].Def.Id;

        _countLabel.Text = $"{entries.Count} active  -  {completed.Count} completed";

        ClearChildren(_listBox);
        _listBox.AddChild(UiKit.Label("ACTIVE QUESTS", 20, UiKit.Gold, true));
        if (entries.Count == 0)
        {
            _listBox.AddChild(Paragraph("No active quests. Press H on a targeted NPC to talk, then accept a task.", 20, UiKit.Muted, false));
        }
        else
        {
            foreach (QuestEntry entry in entries)
            {
                bool selected = string.Equals(entry.Def.Id, _selectedQuestId, StringComparison.OrdinalIgnoreCase);
                string suffix = entry.ReadyToTurnIn ? "  [READY]" : "";
                string giver = NpcName(entry.Def.GiverNpcId);
                Button button = MakeListButton($"{entry.Def.Title}{suffix}", selected, entry.ReadyToTurnIn,
                    $"{entry.Def.Title} - {giver}");
                string questId = entry.Def.Id;
                button.Pressed += () =>
                {
                    _selectedQuestId = questId;
                    Refresh();
                };
                _listBox.AddChild(button);
                _listBox.AddChild(Paragraph($"   {giver}", 17, UiKit.Muted, false));
            }
        }

        _listBox.AddChild(new Control { CustomMinimumSize = new Vector2(1, 10), MouseFilter = Control.MouseFilterEnum.Ignore });
        _listBox.AddChild(UiKit.Label($"COMPLETED ({completed.Count})", 20, UiKit.Gold, true));
        if (completed.Count == 0)
        {
            _listBox.AddChild(Paragraph("No completed quests yet.", 18, UiKit.Muted, false));
        }
        else
        {
            foreach (string questId in completed)
                _listBox.AddChild(Paragraph($"[x] {QuestTitle(questId)}", 20, UiKit.Muted, false));
        }

        RefreshDetail(entries);
    }

    private void RefreshDetail(IReadOnlyList<QuestEntry> entries)
    {
        ClearChildren(_detailBox);
        QuestEntry? selected = null;
        if (!string.IsNullOrEmpty(_selectedQuestId))
        {
            foreach (QuestEntry entry in entries)
                if (string.Equals(entry.Def.Id, _selectedQuestId, StringComparison.OrdinalIgnoreCase)) { selected = entry; break; }
        }

        if (selected == null)
        {
            _detailBox.AddChild(Paragraph("QUEST DETAILS", 22, UiKit.Gold, true));
            _detailBox.AddChild(Paragraph(
                entries.Count == 0
                    ? "Your journal is empty. Talk to guild masters and townsfolk with H, then accept a task from their dialog options."
                    : "Select a quest on the left to see its objectives and rewards.",
                24, UiKit.Text, true));
            if (_runtime.Quests.CompletedQuestIds.Count > 0)
            {
                _detailBox.AddChild(Paragraph(
                    $"You have completed {_runtime.Quests.CompletedQuestIds.Count} quest(s). See the completed list on the left.",
                    20, UiKit.Muted, false));
            }
            return;
        }

        QuestDef quest = selected.Def;
        _detailBox.AddChild(Paragraph(quest.Title, 36, UiKit.Gold, true));

        Color statusColor = selected.ReadyToTurnIn ? UiKit.Good : UiKit.Muted;
        string status = selected.ReadyToTurnIn ? "READY TO TURN IN - return to the quest giver" : "IN PROGRESS";
        _detailBox.AddChild(Paragraph(status, 21, statusColor, true));

        _detailBox.AddChild(Paragraph($"Giver: {NpcName(quest.GiverNpcId)}", 22, UiKit.Text, true));
        if (!string.IsNullOrWhiteSpace(quest.Summary))
            _detailBox.AddChild(Paragraph(quest.Summary, 23, UiKit.Text, true));

        _detailBox.AddChild(new Control { CustomMinimumSize = new Vector2(1, 6), MouseFilter = Control.MouseFilterEnum.Ignore });
        _detailBox.AddChild(Paragraph("OBJECTIVES", 22, UiKit.Gold, true));
        for (int i = 0; i < selected.Steps.Count; i++)
        {
            QuestStepState step = selected.Steps[i];
            int needed = Math.Max(1, step.Def.Count);
            string mark = step.Done ? "[x]" : "[ ]";
            string description = StepDescription(step.Def);
            string progress = needed > 1 ? $"  ({step.Current}/{needed})" : (step.Done ? "  (done)" : "  (0/1)");
            _detailBox.AddChild(Paragraph($"{mark} {description}{progress}", 23, step.Done ? UiKit.Good : UiKit.Text, true));
        }
        if (selected.Steps.Count == 0)
            _detailBox.AddChild(Paragraph("No objectives listed.", 21, UiKit.Muted, false));

        _detailBox.AddChild(new Control { CustomMinimumSize = new Vector2(1, 6), MouseFilter = Control.MouseFilterEnum.Ignore });
        _detailBox.AddChild(Paragraph("REWARDS", 22, UiKit.Gold, true));
        _detailBox.AddChild(Paragraph($"{quest.XpReward} experience", 23, UiKit.Text, true));
        if (quest.CoinRewardCopper > 0)
            _detailBox.AddChild(Paragraph(FormatCopper(quest.CoinRewardCopper), 23, UiKit.Text, true));
        if (quest.ItemRewards.Count > 0)
        {
            foreach (string itemId in quest.ItemRewards)
                _detailBox.AddChild(Paragraph($"Item: {ItemName(itemId)}", 23, UiKit.Text, true));
        }
        if (quest.XpReward <= 0 && quest.CoinRewardCopper <= 0 && quest.ItemRewards.Count == 0)
            _detailBox.AddChild(Paragraph("None", 21, UiKit.Muted, false));

        if (selected.ReadyToTurnIn)
        {
            _detailBox.AddChild(new Control { CustomMinimumSize = new Vector2(1, 6), MouseFilter = Control.MouseFilterEnum.Ignore });
            _detailBox.AddChild(Paragraph($"Return to {NpcName(quest.GiverNpcId)} and press H to turn in this quest.", 21, UiKit.Good, true));
        }
    }

    /// <summary>Plain-text dump of the journal for headless tests/logs.</summary>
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
