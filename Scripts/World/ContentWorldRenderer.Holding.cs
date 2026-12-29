using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.UI;
using Godot;

namespace CampCheck.World;

// The things that a creature holds for a quest, as small pictures below its name. docs/reference/quests.md
public partial class ContentWorldRenderer
{
    private const float HeldMeters = .24f, HeldGap = .02f;
    private const int HeldInRow = 8, HeldRows = 3;

    /// <summary>The rows stand between the head and the name, which moves up for them, and a bit more for its bars.</summary>
    private static float HeldLift(SpawnedNpc npc) => Math.Clamp((npc.Holding.Count + HeldInRow - 1) / HeldInRow, 0, HeldRows) * (HeldMeters + HeldGap) is > 0 and var rows
        ? rows - .16f + (HasBars(npc) ? NameBars.Room : 0) : 0;

    private static void ShowHolding(Actor a)
    {
        var holding = a.Npc.Holding;
        if (holding.Count == a.Holding.Length && (holding.Count == 0 || a.HoldingIcons == GameIcons.Version && holding.SequenceEqual(a.Holding))) return;
        (a.Holding, a.HoldingIcons) = ([.. holding], GameIcons.Version);
        foreach (var old in a.Held) old.QueueFree();
        a.Held.Clear();
        var items = holding.Select(DroppedItems.FindId).OfType<string>().Select(ItemDatabase.Get).OfType<ItemDef>().Take(HeldInRow * HeldRows).ToList();
        int rows = (items.Count + HeldInRow - 1) / HeldInRow;
        Write(a.Label, a.Npc);
        for (int i = 0; i < items.Count; i++)
        {
            var (symbol, tone) = CharacterSheetUI.ItemSymbol(items[i]);
            var picture = Folio.Picture(symbol, tone);
            int row = i / HeldInRow, inRow = Math.Min(HeldInRow, items.Count - row * HeldInRow);
            float size = HeldMeters / Math.Max(1, picture.GetWidth()), step = HeldMeters + HeldGap;
            var sprite = new Sprite3D
            {
                Texture = picture, PixelSize = size, Shaded = false, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
                Billboard = BaseMaterial3D.BillboardModeEnum.Enabled, TextureFilter = BaseMaterial3D.TextureFilterEnum.LinearWithMipmaps,
                Offset = new Vector2((i % HeldInRow - (inRow - 1) / 2f) * step, (rows - 1 - row) * step - .22f + HeldMeters / 2) / size,
            };
            a.Label.AddChild(sprite);
            a.Held.Add(sprite);
        }
    }

    internal int HeldIconsForTest(string id) => _actors.TryGetValue(id, out var a) && a.Label.Visible ? a.Held.Count : 0;
}
