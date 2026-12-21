using Godot;

namespace CampCheck.UI;

/// <summary>Faint snap-grid overlay shown while UI edit mode is active (drawn at 5 px intervals).</summary>
public partial class UiEditGridOverlay : Control
{
    public const float GridSize = 5f;

    public UiEditGridOverlay()
    {
        Name = "UiEditGridOverlay";
        MouseFilter = MouseFilterEnum.Ignore;
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
    }

    public override void _Draw()
    {
        float width = Size.X;
        float height = Size.Y;
        if (width <= 1f || height <= 1f) return;

        Color minor = new(0.90f, 0.78f, 0.47f, 0.022f);
        Color mid = new(0.90f, 0.78f, 0.47f, 0.055f);
        Color major = new(0.90f, 0.78f, 0.47f, 0.110f);

        int vertical = (int)(width / GridSize) + 1;
        for (int i = 0; i <= vertical; i++)
        {
            float x = i * GridSize;
            bool isMajor = i % 10 == 0; // 50 px
            bool isMid = i % 5 == 0;    // 25 px
            DrawLine(new Vector2(x, 0f), new Vector2(x, height), isMajor ? major : (isMid ? mid : minor), 1f);
        }
        int horizontal = (int)(height / GridSize) + 1;
        for (int i = 0; i <= horizontal; i++)
        {
            float y = i * GridSize;
            bool isMajor = i % 10 == 0;
            bool isMid = i % 5 == 0;
            DrawLine(new Vector2(0f, y), new Vector2(width, y), isMajor ? major : (isMid ? mid : minor), 1f);
        }

        // Center cross helps align full-screen panels.
        Color cross = new(0.40f, 0.64f, 0.90f, 0.16f);
        DrawLine(new Vector2(width * 0.5f, 0f), new Vector2(width * 0.5f, height), cross, 1f);
        DrawLine(new Vector2(0f, height * 0.5f), new Vector2(width, height * 0.5f), cross, 1f);
    }
}

/// <summary>Gold selection outline and bottom-right resize grip for the selected UI panel.</summary>
public partial class UiEditSelectionOverlay : Control
{
    public bool ShowSelection { get; set; }
    public bool Locked { get; set; }
    public Rect2 TargetRect { get; set; }
    public float GripSize { get; set; } = 22f;

    public UiEditSelectionOverlay()
    {
        Name = "UiEditSelectionOverlay";
        MouseFilter = MouseFilterEnum.Ignore;
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
    }

    public override void _Draw()
    {
        if (!ShowSelection) return;

        Rect2 rect = TargetRect;
        Color border = Locked ? new Color(0.95f, 0.43f, 0.39f, 0.95f) : new Color(0.95f, 0.82f, 0.45f, 0.98f);
        Color fill = Locked ? new Color(0.95f, 0.43f, 0.39f, 0.06f) : new Color(0.95f, 0.82f, 0.45f, 0.07f);

        DrawRect(rect, fill, true);
        DrawRect(rect, border, false, 2.5f);

        // Small corner ticks.
        const float tick = 14f;
        Color tickColor = new(border.R, border.G, border.B, 0.95f);
        DrawLine(rect.Position, rect.Position + new Vector2(tick, 0f), tickColor, 2.5f);
        DrawLine(rect.Position, rect.Position + new Vector2(0f, tick), tickColor, 2.5f);

        if (!Locked)
        {
            Rect2 grip = new(rect.End - new Vector2(GripSize, GripSize), new Vector2(GripSize, GripSize));
            DrawRect(grip, new Color(0.91f, 0.78f, 0.47f, 0.90f), true);
            DrawRect(grip, new Color(0.10f, 0.09f, 0.06f, 0.90f), false, 1.5f);
            Color mark = new(0.10f, 0.09f, 0.06f, 0.85f);
            for (int i = 0; i < 3; i++)
            {
                float off = 6f + i * 5f;
                DrawLine(grip.Position + new Vector2(off, GripSize - 4f),
                    grip.Position + new Vector2(GripSize - 4f, off), mark, 1.5f);
            }
        }
        else
        {
            // Locked badge in the top-right corner.
            Vector2 badge = rect.Position + new Vector2(rect.Size.X - 58f, 6f);
            DrawRect(new Rect2(badge, new Vector2(52f, 22f)), new Color(0.18f, 0.07f, 0.07f, 0.88f), true);
            DrawString(ThemeDB.FallbackFont, badge + new Vector2(8f, 16f), "LOCKED",
                HorizontalAlignment.Left, -1, 13, new Color(0.95f, 0.56f, 0.50f, 1f));
        }
    }
}
