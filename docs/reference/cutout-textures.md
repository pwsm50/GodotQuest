# Pictures that lost their transparency

Code: `Scripts/World/LostMasks.cs`, called from `TextureFactory` while a zone loads.

EverQuest draws ropes, rugs, flags and bones as flat cards whose background is see-through. In some archives the copy of such a picture is solid, so the background showed as a colored sheet. The ropes over the cooking pots of Crushbone (`cazfrope`) stood on an orange one. The same picture in Cazic-Thule is fine.

- The game cuts the background out by its color when the zone loads. No new conversion is needed, and the prepared files stay as they are.
- `Backgrounds` lists the pictures by name with the color to cut, how far a pixel may be off, and whether large patches inside the picture count too. The values were tried on the real pictures one by one. A wider range eats dark cloth and bones. A copy that already has transparent pixels is left alone.
- All 24,432 materials of the 176 prepared zones were searched for solid cutouts on 2026-12-27. Not mended, because it is unclear whether they are wrong: the pale strips under the fringes of `vsrndrugs304`, `vslpillow306`, `vstable304` and `vsbed304`. The grey boxes of `katglyph301` and `katglyph302` are stone plates and belong there.
- `CAMP_CHECK_FEEL_ONLY=looks` checks the rule.
