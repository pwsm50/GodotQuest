# Interface themes

Settings, Themes: twelve looks for all windows, menus and the HUD, next to the game's own. A click on a sample changes everything at once, without reloading.

The choice belongs to the computer (`settings.cfg`, `theme`), so the menus before the world have it too. A server knows nothing of it, and players in one world can each use another. The look of the bars is a [setting of its own](bars.md), and a theme never changes the colors of the chat or the con colors.

## The game's own look

`CampCheck` (`UiTheme.EverQuest` in the code and in `settings.cfg`) is the default and is drawn exactly as before the themes. `Skin.Current` is null then, `Skin.Ink`, `Ground`, `Lines` and `Face` return what they are given, and the `Dresser` listens to nothing. Keep it that way: a theme must never need a change to the default look.

The login, the list of servers and the first page are the one exception: their windows always look like Clean Slate, whichever theme is chosen (`TitleLook.cs`).

## How it works

Windows are written for the default look only.

| File in `Scripts/UI/Themes` | What it does |
| --- | --- |
| `Skin.All.cs` | The twelve themes: colors, fonts, shapes |
| `Skin.cs` | Turns a color of the default look into the theme's, by what the color is for. Holds the marks below |
| `Dresser.cs` | Dresses every control that enters the tree, and again whenever a window changes it. Going back to the default puts the window's own boxes, colors and fonts back |
| `SkinBox.cs` | A box that paints a frame, a button, a slot or a row of the theme in place of the window's `StyleBoxFlat` |
| `ThemeSample.cs` | The sample in the settings |

## New windows

A window made with `Folio` or `UiKit` needs nothing. Except:

- Text and lines that a control draws itself (`_Draw`): use `Skin.Ink("hex")` for text, `Skin.Lines("hex")` for lines, `Skin.RowMark(chosen)` behind a line of a list and `Skin.Face(bold)` for the font. `CreatureList` is an example.
- Measuring a text before it is shown: measure with `Skin.Face`, or it won't fit in another theme.
- `Skin.Meant(label)`: a color that means something, such as a con color. It stays, on a dark strip in light themes.
- `Skin.Feed(text)`: lines in colors that the player chose, such as the chat.
- `Skin.Colored(label)`: text on a colored ground that no theme changes, such as a bar.
- `Skin.Own(part)`: an ornament of the default look that themes leave out.
- `Skin.Dim` and `Skin.Alone`: see their comments.

Never compare a style box or a color with the one a window set, as a theme may have replaced it. `SkinBox.Plain` and `Dresser.OwnInk` give checks the original.

## Fonts and frames

`Textures/themes` is part of the program. All pictures are our own, none come from EverQuest. The fonts are changed copies of free ones, see [their licences](../../Textures/themes/fonts/LICENSES.txt). They are scaled to the width and line height of the default fonts, so nothing moves or gets cut off.

- `tools/build-theme-fonts.py` makes the fonts.
- `node tools/theme-frames/build.js [theme]` draws the frames.

## Checks

- `CAMP_CHECK_THEMES_ONLY=1` chooses every theme with real mouse clicks, opens 18 windows in it, looks for texts that are cut off or hard to read, takes pictures, and makes sure that the default look comes back whole. A list of names such as `Journal,Fear` checks only those, `own` only takes pictures of the default. `CAMP_CHECK_THEME_WINDOWS` limits the windows.
- `CAMP_CHECK_THEME=Journal` runs any other check in that theme. It reads the setting only in checks.
