# Sounds of a zone

Code: `ZoneEmitters.cs` reads what a zone sounds like, `ZoneAmbience.cs` plays it. Music is `ZoneMusic.cs`, rain and thunder are in `ZoneSky.cs`.

- EverQuest lists the sounds of every zone with place, reach, loudness and pauses, often different by day and by night: birds, crickets, brooks, taverns, forges, caves. The lists and the sounds are read from the player's own installation while the zone loads. Nothing is copied.
- The older zones have `<zone>_sounds.eff` (84 bytes per sound) with the names in `<zone>_sndbnk.eff`, the newer ones `<zone>.emt` (text). The first installation that has a list for the zone counts, in the order of `EqObjectModels.SoundFolders`.
- Both kinds name Y before X. Read that way, the fire sounds of six zones lie 1 to 7 m from a fire, and any other way far off.
- A sound without a pause is a loop, which fades in and out. The ten nearest loops play. The others play once and wait for their pause, with some chance in it.
- Day is from 6 AM to 8 PM. Birds and insects keep quiet in the rain.
- Outdoors there is also a quiet wind (`wind_lp1`), which rises with the weather. The three nearest fires crackle within 14 m (`torch_lp`), unless the zone has a fire sound of its own there.
- Under water everything is faint.
- The loudness is the slider "Environment Volume".
- A server makes no sounds and reads none of this. Each player's game does it for itself, from the shared clock and weather.

Estimates: EverQuest's own curve from loud to silent is unknown, so a placed sound falls with the square of the distance. The loudness of the wind and of the crackling is a guess.

`CAMP_CHECK_FEEL_ONLY=ambience` with `--self-test` and `--zone` checks it. With an installation it also lists what every zone has, names without a sound file, and how far the zone's fire sounds lie from its fires.
