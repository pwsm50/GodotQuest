# Pictures that lost their transparency

Code: `Scripts/World/LostMasks.cs`, called from `TextureFactory` while a zone loads.

EverQuest draws ropes, rugs, flags and bones as flat cards whose background is see-through. In some archives the copy of such a picture is solid, so the background showed as a colored sheet. The ropes over the cooking pots of Crushbone (`cazfrope`) stood on an orange one. The same picture in Cazic-Thule is fine.

- The game cuts the background out by its color when the zone loads. No new conversion is needed, and the prepared files stay as they are.
- `Backgrounds` lists the pictures by name with the color to cut, how far a pixel may be off, and whether large patches inside the picture count too. The values were tried on the real pictures one by one. A wider range eats dark cloth and bones. A copy that already has transparent pixels is left alone.
- All 24,432 materials of the 176 prepared zones were searched for solid cutouts on 2026-12-27. Not mended, because it is unclear whether they are wrong: the pale strips under the fringes of `vsrndrugs304`, `vslpillow306`, `vstable304` and `vsbed304`. The grey boxes of `katglyph301` and `katglyph302` are stone plates and belong there.
- `CAMP_CHECK_FEEL_ONLY=looks` checks the rule.

## Stand-in pictures

Two surfaces carry a picture that was only a mark for "see-through". `TextureFactory.IsStandIn` names them, and they are not drawn.

- `translayer`, solid magenta, in the Temple of Cazic-Thule: one octagon of 8 EverQuest units at 951.6, -279.9, -70 in zone file units. It floats under the point of the bone fountain, just above the water maze. It has no walls, no region of its own (no teleport, no zone line) and no door or trigger. Whether the client of 1999 showed it is not known.
- `1transp`, the word TRANSPARENT on blue, in the Tower of Frozen Shadow: a strip in the same plane as the marble floor, so the floor shows instead.
- Found by looking through the plain pictures (by file size) and suspicious names of all extracted zones on 2026-12-29. Others of that kind, such as `collide`, `invis01`, `vacuum` and `nodraw`, are on no surface.
- `CAMP_CHECK_FEEL_ONLY=looks` checks the rule. It is only a look, so every player's own game does it and nothing is sent.
