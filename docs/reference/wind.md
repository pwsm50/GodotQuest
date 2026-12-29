# Wind

`Wind.cs` is the one place that says how the wind blows. It follows from the clock and the weather, so everybody on a server has the same wind and nothing is sent.

- `Wind.At(zone)` runs from 0 to 1: 0.25 on a dry day, 0.4 and 0.6 in light and steady rain, 1 in a storm, 0.35 to 0.8 in snow, none indoors. It comes and goes with the rain itself, in about 20 seconds.
- `Wind.At(zone, minutes)` gives it for another time of the clock.
- `Wind.Way(zone)` is the direction, one for each zone.
- The [waves](waves.md) follow it with the mean of the last minute.
- `Wind.Clock` gives real seconds that are the same on all computers of a server. It begins anew every 600 seconds, so a movement has to fit into that a whole number of times.
