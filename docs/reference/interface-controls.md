# Dropdowns, toggles, sliders and scroll bars

All of this is drawn by each player's own game. The server knows nothing about it.

- `Scripts/UI/BaseTheme.cs` replaces Godot's own look for the whole game at the start: `CheckButton`, `CheckBox`, `HSlider`, `VSlider`, scroll bars, the arrows of `SpinBox`, and every `PopupMenu`, also the one Godot opens in text fields.
- `Scripts/UI/Dropdown.cs` is the one list to pick from. The chosen entry has a gold gem.

## Rules for new code

- Use the plain Godot controls for toggles, check boxes and sliders. They need no overrides of their own.
- Use `Dropdown`, never `OptionButton`. `Folio.Field` sets its text size, and the open list follows it. Godot scales the list with the window.
- Use `Dropdown.Dress` for a `PopupMenu` with another text size.
- `Folio.Scroll` makes a list as wide as asked for and puts the scroll bar beside it, `Folio.BarWide` wide. Code that resizes it has to add `BarWide`.

Check: `CAMP_CHECK_DROPDOWNS_ONLY=1` with `--self-test`. It opens every dropdown with the mouse and picks an entry. With a display it takes pictures. The guild events and the Bazaar need a server, so there it only checks that they use `Dropdown`.
