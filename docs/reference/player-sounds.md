# Casting, walking and level sounds

Successful spells and bard songs play local effects. Ground travel alternates footsteps and a level gain plays the local levelup cue.

ClassicSounds reads snd*.pfs in Quarm first, then the manifest install and Legends. The first matching name wins. Verified all eleven cue names in Quarm. The five spell effects are assigned by school and instrument family as a design choice. There were no distinct bard instrument one-shots in the Quarm names. Songs play once at cast completion, without repeated pulses. No tracks or effects copied. No new engine events.

The local movement mix uses horizontal displacement, a 3.5 m/s run threshold, 1.1 and 1.75 m step intervals and ignores jumps over 3 m per frame. Footsteps use Environment and skip swimming, falling, flight, levitation and death. These values are tuning choices.

## Melody

Melody lets each of its songs be heard once. After that it goes on silently until it is stopped and started again. "Hear each Melody song only once" under Escape, Options, Audio switches this off (`GameSettings.MelodyHeardOnce`, on by default). A song started by hand is always heard.

Melody goes on in the next zone, whether you walk there, are teleported or use the debug teleport (`CombatEngine.SingOn`). Songs that were heard before stay silent there. It does not start by itself after a login.

Only the player's own songs have a sound. Those of other players and of test players are silent, alone and on a server. If they get one, it has to follow the same setting on the computer of whoever listens.

`CAMP_CHECK_MELODY_ONLY=1` with `--self-test` checks it, `CAMP_CHECK_ONLINE_ONLY=melody` on a server.

## Buttons

`Scripts/UI/ButtonSounds.cs` plays EverQuest's `button_1` when an enabled button is clicked, in the menus and in every window. Hotbar slots stay quiet, because what they start has its own sound. It follows the main volume, and only the player at this computer hears it.
