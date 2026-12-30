// How much of the weather gets to a place: all of it outside, under trees and under a canopy with open sides, and none deep in a
// house or a tunnel. ZoneSky.Reach does the same in the game's code. Zones seen through a wormhole have no map of that.
#include "res://Shaders/daylight.gdshaderinc"
uniform float here = 1.0;

// The highest surface there, without crowns. Far below everything where nothing is known.
float roof_at(vec2 at) {
	vec2 spot = (at - day_field.xy) / day_field.zw;
	return here * day_ready <= 0.0 || any(lessThan(spot, vec2(0.0))) || any(greaterThan(spot, vec2(1.0))) ? -1e9 : textureLod(day_roofs, spot, 0.0).r;
}

float weather_in(vec3 at) {
	// Most places lie under the open sky, and one look tells.
	if (at.y > roof_at(at.xz) + 1.0) return 1.0;
	return smoothstep(0.15, 0.65, daylight(at));
}
