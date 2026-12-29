namespace CampCheck.UI;

// The themes. Colors are what the player sees; Skin.cs says what each is for.
internal sealed partial class Skin
{
    internal static readonly Skin[] All =
    [
        new()
        {
            Id = UiTheme.OldNorrath, Name = "Old Norrath", Key = "stone",
            Tones = new("ffffff", "ffffff", "d6d2c8", "ffe9a8", "3a3a3c", "8dff8d", "ff9a8d"),
            Solid = "57575a", Inset = "2b2b2ee6", Slot = "3b3b3e", Edge = "29292b", Button = "77756f", ButtonEdge = "29292b", ButtonInk = "ffffff",
            Chosen = "454549", Accent = "d9cfa8", ChosenInk = "ffe48a", Bevel = ("c4c0b6", "2e2d30"), Well = "1c1c1e",
            Fixed = 16, Room = 12,
        },
        new()
        {
            Id = UiTheme.Journal, Name = "Adventurer's Journal", Key = "journal",
            Tones = new("33200f", "5a1a10", "6b4e30", "7a2a16", "8d6a42", "1f6b2c", "a81f16") { Light = true },
            Dark = new("f3e6c8", "f0cf8a", "c9b48c", "e0b070", "8d6a42", "8fdc8f", "ff8d7d"),
            Solid = "e3cf9c", Inset = "ffffff33", Slot = "c9a870", Edge = "7b5630", Button = "ead6a6", ButtonEdge = "7b5630", ButtonInk = "4b2d15",
            Chosen = "6b2415", Accent = "8b3a1e", ChosenInk = "fbeccb", Well = "261a10",
            ButtonRound = [3, 3, 3, 3], SlotRound = [3, 3, 3, 3], InsetRound = 3,
            Fixed = 40, Room = 12, Corner = (44, 22, 3), Crest = (52, 62, 30),
        },
        new()
        {
            Id = UiTheme.Kelethin, Name = "Kelethin", Key = "kelethin",
            Tones = new("f0f2dc", "d3ea8a", "b3b792", "a9d05c", "5b6b34", "9be05c", "ff8d6b"),
            Solid = "16260e", Inset = "11200fe0", Slot = "1b2c14", Edge = "6b4a22", Button = "3a2712", ButtonEdge = "8a6231", ButtonInk = "e8dcb8",
            Chosen = "3f6a24", Accent = "a4cf57", ChosenInk = "f4ffd2", Well = "0b140a",
            ButtonRound = [3, 13, 3, 13], SlotRound = [4, 16, 4, 16], InsetRound = 6,
            Fixed = 22, Room = 12, Corner = (66, 42, -14),
        },
        new()
        {
            Id = UiTheme.Neriak, Name = "Neriak", Key = "neriak",
            Tones = new("ece4f7", "dcb8ff", "a293ba", "b57bff", "5b2f94", "6fe3a8", "ff6d96"),
            Solid = "0b0613", Inset = "05020be6", Slot = "140a24", Edge = "53308a", Button = "150a26", ButtonEdge = "53308a", ButtonInk = "cdb9e8",
            Chosen = "3f1a73", Accent = "b57bff", ChosenInk = "ffffff", Well = "05020b",
            ButtonRound = [8, 0, 8, 0], SlotRound = [8, 0, 8, 0], InsetRound = 0, Cut = true,
            Fixed = 40, Room = 22, Corner = (66, 38, -14), Crest = (150, 46, 22),
        },
        new()
        {
            Id = UiTheme.Kaladim, Name = "Kaladim", Key = "kaladim",
            Tones = new("ece8e1", "ffb159", "b5b0a7", "f08a34", "5e5148", "9ede67", "ff7f66"),
            Solid = "2f3033", Inset = "141416eb", Slot = "18181a", Edge = "5c5d61", Button = "3b3c40", ButtonEdge = "77787c", ButtonInk = "e4dfd6",
            Chosen = "a4470f", Accent = "ff9c43", ChosenInk = "fff1dc", Bevel = ("7d7e82", "2a2b2e"), Well = "111113",
            Fixed = 24, Room = 12, Wash = ("00000000", "c4571a38"), Corner = (52, 34, -6), Crest = (112, 50, 22),
        },
        new()
        {
            Id = UiTheme.Felwithe, Name = "Felwithe", Key = "felwithe",
            Tones = new("2a2b36", "80570f", "605c57", "87590c", "cda552", "1d6f3a", "ad2323") { Light = true },
            Dark = new("f4f1ea", "f3d48a", "c2c4cc", "e3bd68", "cda552", "8fe0a5", "ff8f86"),
            Solid = "f4f1ea", Inset = "ffffffa8", Slot = "dcd6cb", Edge = "b98d38", Button = "fbf8f1", ButtonEdge = "b98d38", ButtonInk = "5b4210",
            Chosen = "2f5f9e", Accent = "b98d38", ChosenInk = "ffffff", Well = "1b2233",
            ButtonRound = [14, 14, 14, 14], SlotRound = [20, 20, 5, 5], InsetRound = 16,
            Fixed = 34, Room = 14, Corner = (56, 36, -3), Crest = (140, 60, 32),
        },
        new()
        {
            Id = UiTheme.Cabilis, Name = "Cabilis", Key = "cabilis",
            Tones = new("ecf0dc", "e8d9a6", "b0bd9f", "4fd0a0", "3b6a55", "7be88a", "ff8f63"),
            Solid = "12281f", Inset = "071512e8", Slot = "0c211b", Edge = "7c6b42", Button = "17382d", ButtonEdge = "7c6b42", ButtonInk = "e2dab8",
            Chosen = "187a5a", Accent = "e0cc93", ChosenInk = "fffbe6", Well = "06110e",
            ButtonRound = [12, 3, 12, 3], SlotRound = [18, 9, 18, 9], InsetRound = 5,
            Fixed = 34, Room = 14, Wash = ("00000000", "00000070"), Corner = (66, 42, -14),
        },
        new()
        {
            Id = UiTheme.Akanon, Name = "Ak'Anon", Key = "akanon",
            Tones = new("fff0d2", "ffe1a0", "e6c69a", "ffd27a", "c98a45", "8dffa6", "ff9b7a"),
            Solid = "4a2c14", Inset = "0b1f14", Slot = "0f2418", Edge = "d59a52", Button = "5a3214", ButtonEdge = "d59a52", ButtonInk = "ffe8c0",
            Chosen = "1d6b3f", Accent = "7dffa8", ChosenInk = "d9ffe4", Well = "0a1a11",
            ButtonRound = [14, 14, 14, 14], SlotRound = [50, 50, 50, 50], InsetRound = 8, Scanlines = true,
            Fixed = 26, Room = 12, Corner = (60, 36, -18),
        },
        new()
        {
            Id = UiTheme.Velious, Name = "Velious", Key = "velious",
            Tones = new("f4fbff", "ffffff", "c3dfee", "bdeaff", "8fc9e6", "9dffb5", "ffb0a8"),
            Solid = "17486b", Inset = "0a2a44a8", Slot = "103a5a99", Edge = "9fd6f0", Button = "1f567d", ButtonEdge = "9fd6f0", ButtonInk = "eaf8ff",
            Chosen = "d9f4ff", Accent = "ffffff", ChosenInk = "0d3a59", Well = "0a2a44",
            ButtonRound = [3, 3, 3, 3], SlotRound = [4, 4, 4, 4], InsetRound = 3,
            Fixed = 34, Room = 20, Corner = (58, 38, -10),
        },
        new()
        {
            Id = UiTheme.Fear, Name = "Plane of Fear", Key = "fear",
            Tones = new("f3e3d3", "ff5a44", "c39a8a", "ff6a4d", "7d1518", "b8d94f", "ff6d5f"),
            Solid = "2a0608", Inset = "0d0203d9", Slot = "1c0406", Edge = "7d1518", Button = "33080b", ButtonEdge = "8c2222", ButtonInk = "f0cdb8",
            Chosen = "96130f", Accent = "ff6a4d", ChosenInk = "fff0dc", Well = "0d0203",
            ButtonRound = [6, 3, 8, 3], SlotRound = [7, 3, 9, 4], InsetRound = 3,
            Fixed = 40, Room = 12, Corner = (60, 40, -11), Crest = (118, 56, 30),
        },
        new()
        {
            Id = UiTheme.EightBit, Name = "8-Bit Quest", Key = "pixel",
            Tones = new("ffffff", "ffffff", "b8c4ff", "ffd83d", "6f86ff", "5dff6b", "ff7a7a"),
            Solid = "1826a8", Inset = "0a1370", Slot = "0a1370", Edge = "8fa2ff", Button = "1c2cb0", ButtonEdge = "ffffff", ButtonInk = "ffffff",
            Chosen = "ffffff", Accent = "ffd83d", ChosenInk = "1622a0", Wash = ("2436d8", "0b1478"), Well = "070d50",
        },
        new()
        {
            Id = UiTheme.Clean, Name = "Clean Slate", Key = "clean",
            Tones = new("f2f4f5", "ffffff", "c6cdd1", "a3abb0", "ffffff24", "6fdc9a", "ff7d7d"),
            Solid = "161b20", Inset = "ffffff0a", Slot = "ffffff12", Edge = "ffffff1f", Button = "ffffff14", ButtonEdge = "ffffff00", ButtonInk = "e3e7e9",
            Chosen = "f2f4f5", Accent = "f2f4f5", ChosenInk = "11161a",
            ButtonRound = [2, 2, 2, 2], SlotRound = [2, 2, 2, 2], InsetRound = 2,
        },
    ];
}
