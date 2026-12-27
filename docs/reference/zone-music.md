# Local zone music and fades

The client plays local zone music with fades and Environment volume. No audio assets are bundled.

ZoneMusic checks C:\TAKPv22, the manifest source, extracted music and then Legends. Quarm wins for its older zone set. It checks the local .emt for an always-active MP3, then the zone short name with .mp3, 1.mp3 or .xmi. For XMIDI the widest always-active region selects the cue, otherwise sequence zero. Missing tracks stay silent. MP3 loops on the Environment bus. Classic XMI uses the Windows MIDI mapper at 120 ticks per second with Master and Environment gain mirrored per channel. This needs a working Windows synth and may sound different from original hardware. The client uses a 25% peak and about 1.6 seconds per fade as mix choices. Headless sessions skip playback.

Validation decoded the first sequence from each of 83 Quarm XMI files without opening a sound device. No listening test.
