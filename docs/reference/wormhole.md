# Wormholes

Every teleport leads through a wormhole, and the destination loads behind it. There is no loading screen. Zone lines and boats [load the next zone ahead](zone-lines.md#loading-ahead) in the same way, without a wormhole.

## What the player sees

1. **The cast.** A small wormhole opens in front of the character and grows with the cast. At first it shows only torn light, then the destination, blurred, and sharp once the zone is complete.
2. **Through.** The windows fade, the character is drawn in, and the camera follows. While something still loads, it drifts slowly through the tunnel, which widens with every creature that arrives.
3. **Out.** The far end opens around the camera until nothing is bent any more. The camera is then where it always is, behind the character.

An interrupted cast, death or a change of mind makes the wormhole shrink into the distance. The player has control all the time and stays where they are. The destination stays loaded for 45 seconds, so a second try opens at once.

Teleports without a cast, such as clicked stones, open a wormhole at once. A teleport inside the zone takes the short way of about two seconds.

A zone that has never been visited must be converted first, which takes up to a minute. That begins with the cast. If it is not done when the spell is, the rest happens on a [loading screen](zone-lines.md#behind-the-loading-screen).

## How the light is bent

`WormholePaths` traces rays through the wormhole of "Interstellar", after James, von Tunzelmann, Franklin and Thorne, [Visualizing Interstellar's Wormhole](https://arxiv.org/abs/1502.03809): a tunnel of fixed width that widens into flat space at both ends. The answers go into one small picture, once for each start of the game. `wormhole.gdshader` looks up where each pixel leads. Rays close to the middle end in the destination, which six pictures show in all directions. The others bend around the wormhole and show the zone the player is in.

`DepthTap` hands the depth of the scene to the shader, so that walls and characters in front cover the wormhole and are not bent.

## How the destination loads

`WorldSession.MakeArrival` builds the surroundings of the landing spot on another thread, `CompleteAsync` adds the rest of the zone. Both happen in a 3D world of their own next to the one being played. `CampCheckApp.Wormhole.cs` decides what happens when. The old zone is emptied a little at a time while the camera is in the tunnel.

What other threads make for the graphics card and the physics engine is carried over by the main thread all at once. `Pace` therefore makes them stop when there is enough for one frame. The ground is split into squares for the same reason. `EffectShaders` prepares shaders and noise behind the first loading screen. While somebody waits in the tunnel (`Pace.Waiting`), each frame may take three times as much. Twice as much during the cast gained nothing on Neptune.

Creatures and windows are made ahead too, for a cast as for a [zone line](zone-lines.md#loading-ahead) (`WorldSession.FillAheadAsync`). In a crowded zone the creature models take the longest: the Plane of Knowledge has 260 people in 89 looks. `WarmUp` therefore starts as soon as the surroundings are there and runs beside the rest of the zone, on up to four threads, one model file to a thread (`ActorModels.Warm`). Someone in armor or a robe is a copy of the plain body and shares its animations (`NearMobTemplate.Dressed`).

The log line "`<zone>` made:" says what each kind of work took (`Pace.Share`). Kinds that run inside others or side by side count in full, so they add up to more than the whole.

## For other players

`GameplaySession.OpenPort`, `ClosePort` and `TakePort` take plain data: a zone, a place and the seconds until it is open. Whoever will be teleported, for whatever reason, calls them.

Online, a group spell such as Circle of Commons takes along everyone in the caster's group who is within reach, and each of them sees the wormhole from the start of the cast. The caster's game sends `AidKind.PortOpened`, `PortClosed` or `PortTaken` with the name of the spell. The spell itself says where it leads, never the sender. Bystanders do not see the wormhole of another player.

## Checks

`CAMP_CHECK_WORMHOLE` with `--self-test`, and `--zone` for where to start:

- `rules`: breaking off, casting again, death, the short way, there and back. Runs without a window.
- `pictures:commons`: a picture of each stage in `BenchmarkResults/visual`. `pictures:commons,0,now` does without the cast, so that the zone is finished only inside the tunnel.
- `ladders:permafrost,guktop`: whoever arrives can climb the ladders there. Runs without a window.
- `cancel:commons`: pictures of a wormhole that closes.
- `times:southkarana,qeynos2`: the longest frames, and what they were spent on.
- `stress:commons,freportw,gfaydark`: one teleport after another.

Other programs make frames slow as well, so `times` also names the work of the main thread.
