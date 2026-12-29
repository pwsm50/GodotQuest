# The portal to the Plane of Fear

The portal in the Feerrott bleeds. Code: `FearPortal.cs`, `Shaders/blood_portal.gdshader` (the curtain), `blood_spill.gdshader` (blood on the stones and the ground), `blood_eye.gdshader` (the eye above it), `blood.gdshaderinc` (shared).

- `FearPortal` takes the materials `r1` (the painted red haze) and `porteye` out of the zone when it loads, only in `feerrott`, and hangs its own node into the `ZoneRenderer`. So it works for the whole zone and for the piece of it at character select, and no new bake is needed.
- **Curtain:** thick blood falls before a black depth. Holes tear open and close. In a grid of 3 by 3 places something presses through from behind for about 9 seconds: a screaming face, a hand, or nothing. It has a light of its own in the shader, because the Feerrott is dim and evenly lit.
- **Spill:** a copy of the zone's own triangles around the foot of the portal, up to 11 m away, drawn with blood a centimeter above them. It runs in streaks down steep faces and lies in pools on flat ones. The braziers are left out by their place beside the steps. It makes its own reflection of the sky, because with a plain one it looked like stone.
- **Eye:** EverQuest's painting, with bloody whites. It looks about, and its slit narrows with the heartbeat.
- **Heartbeat:** `FearPortal.Heart` drives the glow in the curtain, the eye and two red lights, one on each side of the portal.
- **Online:** only a picture, so the server has no part in it. Each player's game draws its own, and the faces do not appear at the same moment for everybody. The zone line behind it is untouched.
- `CAMP_CHECK_FEEL_ONLY=fearportal` with `--self-test` checks it, takes pictures and prints the GPU time. It needs the real `feerrott`; in any other `--zone` it checks that there is none. `CAMP_CHECK_HOUR=0` does it at midnight, `CAMP_CHECK_VIEWS=front,ground` picks views (`front`, `back`, `near`, `ground`, `far`, `eye`), `CAMP_CHECK_NO_TIMING=1` skips the timing. `CAMP_CHECK_PORTAL_CLIP=72` with `--fixed-fps 12` saves that many frames for a clip. `CAMP_CHECK_SELECT_ONLY=portal` checks it at character select and after entering.
