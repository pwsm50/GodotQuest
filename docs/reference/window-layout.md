# Window layout on different screens

A layout made on one monitor holds on another. Every window keeps its distance to the nearest edge of the screen, or to the middle, and HUD windows that touch each other (stacked hotbars, chat windows side by side) move as one.

- **Each shape of screen has its own layout.** Moving or resizing a window on a laptop changes it only there. Back on the wide monitor everything is as it was.
- A window that was never moved on the laptop follows the wide layout.
- **UI Scale** enlarges or shrinks the HUD, which still has the whole screen: its root is 1/scale as large (`Hud.SetUiScale`). Positions in the HUD count in units of that root. `ScreenPlace.Whole` marks places from since then. Older ones stay where they were seen, only a window in a corner goes to the corner of the screen.
- Screens of about the same shape share one layout: 16:9 and 16:10, or full screen and a window with a title bar.
- The game draws all windows at one size and shrinks the picture to the screen, so on a small screen they are smaller, not fewer.
- Coming from a much wider screen, such as 5120x1440, a full layout may not fit. Windows can then overlap.
- **Reset Layout** in the interface editor (K) resets the windows for the current shape of screen only. On a laptop they follow the wide layout again.

The layout belongs to the character and stays on the player's own computer. Hotbars and bags are saved with the character, on a server too. On another computer a character starts with the default there.

## One for each character

`UiLooks` keeps a folder `ui/<character>` with the window places, what is hidden, the frames and what the player chose for the maps, beside the chat layout in `logs/layout`. `about.json` in it has the name for the list and the places of the hotbars, written whenever the character is saved.

- `/ui` or Character UI in the editor (K) opens `LookWindow`. A click copies another character's files over the own ones and every window reads its place again. The own ones wait in `ui/<character>/before` until Keep or Cancel, and come back if the game ends before that.
- `ui/default.txt` names the character whose UI new ones get. It follows what that character changes later. Without it the one played last counts.
- A character from before all this starts with `floating-panels.cfg`, `ui_layout.cfg` and `player-frame.cfg` from the folder above, which all characters had together.
- **A new choice about the interface goes into one of these files**, through `FloatingPanel.FileName` or `PlayerFrame.SavePreference`, and the node that holds it implements `ILook` to read it again.

`LookChecks` runs with `CAMP_CHECK_CONTROLS_ONLY=1` and `CAMP_CHECK_ONLINE_ONLY=chat`.

## Windows snapped together

`Scripts/UI/WindowSnap.cs`. With **Ctrl** held, a window dropped within 20 units of another window's edge lies against it. An outline shows where. All that hang together move as one.

- **Size:** the window takes the width or height of that edge. Chat, the bars, the target list and the width of the frames change only that side. Other scaled windows keep their proportions, and a frame that matches a height gets larger text. Hotbars wrap and change their icons a little. Bags keep the size of their slots: they take as many whole rows or columns as fit along the edge, and may end before it. The raid window only rearranges and may keep some room. Where the size is out of a window's limits, it snaps with the size it has.
- **Without Ctrl** nothing snaps, and a drag moves the whole group. **With Ctrl** a window leaves its group and can snap somewhere else in the same drag. Neighbors that still touch stay together. Pressing or releasing Ctrl counts at once, and what counts in the end is whether it is held when the mouse button is released.
- **Effects of a target** hang outside of its frame (`PlayerFrame.Outside`). A window snapped above or below leaves room for them. One row is always kept free, so the first effect moves nothing. Further rows push the group apart, and it closes again with the next target.
- **Resizing** one makes those that match it follow.
- **Lying down only** (`Flat`): compass, experience bar, cast bar and performance strip snap above and below, never to a side.
- A group with a locked hotbar, bag or chat window does not move. Ctrl still takes an unlocked one out.
- Chat windows: dropped on another chat window they become a tab. With Ctrl they snap near an edge and become a tab further in. The tab in front holds the group.
- The interface editor (K) follows the same rules. **Reset Layout** takes the HUD windows out of their groups.
- The Escape menu, its settings, the level-up text and the Character UI window do not snap.
- A group matches the edge of one window, not of two side by side. Only single windows snap, never a whole group.

Only the links are saved, under `snapped` in `floating-panels.cfg`, for each shape of screen, so `/ui` copies them. One window of a group is the anchor: its saved place says where the group is, and `Arrange` puts the others around it after each change of size or screen. Hotbars and chat windows have an `Id` for this, bags a random one. `ScreenPlace.Exact` marks a size that comes from a neighbor and is not rounded to the grid.

It all happens in the player's own game. A server only keeps hotbars and bags, as before.

## For new windows

`Scripts/UI/ScreenPlaces.cs` holds the rule and `Scripts/Game/ScreenPlace.cs` what is saved. Do not save or restore positions any other way.

- A window made with `Folio.Window`, `FloatingPanel` or `FloatingPanel.AttachHud` has it already.
- `free` (`FreeSize`) on `FloatingPanel` or `AttachHud` is for a window whose text keeps its size when the player pulls a side. Player, target and target's target: left and right side change the width, a corner scales. Extended Targets: every side and corner changes width and height, and without a chosen height it is as high as its rows, up to five. The settings window does the same, and only its list gets the height. `OneScale` there drops a scale saved when its corners still scaled it. `ScreenPlace.Width` and `Height` hold it in units of the panel, 0 for the usual one.
- `stretch` on `FloatingPanel` or `AttachHud` gives the smallest and largest size of a window whose width and height are free, such as the experience bar.
- A window with a layout of its own, such as chat with its panes, makes a `ScreenPlaces`. `ChatUI.Create` is the example. Read the size from `Current` and the position from `Position(size)`, again at each `Resized` of its root. After a drag, change what `Edit()` returns and call `MoveTo`.
- Such a window also registers with `WindowSnap.Add` and calls `WindowSnap.Touch` when it has laid itself out. `FloatingPanel` does both by itself.
- `together: true` is for the HUD, so that it moves as one with what it touches.
- Never copy a size back that was only squeezed to fit a small screen.

| Saved | Where |
| --- | --- |
| HUD and windows | `places` in `ui/<character>/floating-panels.cfg` |
| Hotbars, bags | `Places` in the character file |
| Chat windows | `Places` in `logs/layout/<character>.json` |

Older saves have no screen. They count as made on a maximized window of a 3440x1440 monitor (`ScreenPlaces.Usual`).

## The cast bar

`UI/CastBar.cs` shows the player's own cast from `CombatEngine`, so it is the same alone and on a server. It hides for the songs that Melody plays, and stays while the player holds it even if the cast ends. The interface editor shows a sample. It takes any size from 100 by 25 up.

`CAMP_CHECK_CAST_ONLY=1` with `--self-test` checks it as a bard, a class name instead of 1 as another class. `CAMP_CHECK_ONLINE_ONLY=cast` does it on a server.

## Check

`CAMP_CHECK_LAYOUT_ONLY=1` with `--self-test` takes a layout to seven screen sizes and back. `CAMP_CHECK_ONLINE_ONLY=layout` does it on a server. Both need a display, because they resize the game's window. With `snap` instead of `1` or `layout` they check the snapping (`SnapChecks`), with real drags, and with `options` the size of the settings window (`OptionsSizeChecks`).

Tabs, filters and sort orders are kept in the same file, see [settings](settings.md).
