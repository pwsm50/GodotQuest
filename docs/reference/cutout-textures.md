# Pictures that lost their transparency

Code: `Scripts/World/LostMasks.cs`, called from `TextureFactory` while a zone loads.

EverQuest draws ropes, rugs, flags and bones as flat cards whose background is see-through. In some archives the copy of such a picture is solid, so the background showed as a colored sheet. The ropes over the cooking pots of Crushbone (`cazfrope`) stood on an orange one. The same picture in Cazic-Thule is fine.

- The game cuts the background out by its color when the zone loads. No new conversion is needed, and the prepared files stay as they are.
- `Backgrounds` lists the pictures by name with the color to cut. A copy that already has transparent pixels is left alone.
- Patches count when they reach the edge of the picture or are large enough, so dark specks inside a rug or bone stay.
- All 24,432 materials of the 176 prepared zones were searched for solid cutouts on 2026-12-27. Not mended, because it is unclear whether they are wrong: the pale strips under the fringes of `vsrndrugs304`, `vslpillow306`, `vstable304` and `vsbed304`, the grey boxes around `katglyph301` and `katglyph302`, and the brown between the links of `frnchain1`.
- `CAMP_CHECK_FEEL_ONLY=looks` checks the rule.
