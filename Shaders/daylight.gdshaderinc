// How much daylight reaches a place: 1 under the open sky, 0 deep in a tunnel or a closed house, smooth in between. The same as
// Daylight.At in the game's code, which sets all of this. Around the camera it comes from a grid, one cell for each meter.
// From 60 m to 76 m away (18 to 26 up or down) it goes over to a map of the highest surfaces: 1 above them, 0 well below them, 1
// again near an edge. Outside of the zone, and until the first grid is ready, it is 1. Tree crowns do not count as roofs.
global uniform sampler3D day_tex : filter_linear, repeat_disable;
global uniform vec3 day_from;
global uniform sampler2D day_roofs : filter_nearest, repeat_disable;
global uniform vec4 day_field; // where the map of roofs begins, and its size
global uniform float day_ready;
const vec3 DAY_CELLS = vec3(192.0, 64.0, 192.0);

// How open a place is, and whether the zone has anything there at all.
vec2 day_open(vec3 at) {
	vec2 spot = (at.xz - day_field.xy) / day_field.zw;
	if (any(lessThan(spot, vec2(0.0))) || any(greaterThan(spot, vec2(1.0)))) return vec2(0.0);
	float top = textureLod(day_roofs, spot, 0.0).r;
	return top < -1e8 ? vec2(0.0) : vec2(top < at.y + 0.2 ? 1.0 : 0.0, 1.0); // a bare ceiling, seen from 0.8 m below, is a roof too
}

float daylight(vec3 at) {
	if (day_ready <= 0.0) return 1.0;
	vec3 p = at - day_from;
	vec3 off = abs(p - DAY_CELLS * 0.5);
	float near = (1.0 - smoothstep(60.0, 76.0, max(off.x, off.z))) * (1.0 - smoothstep(18.0, 26.0, off.y));
	float light = 0.0;
	if (near > 0.0) {
		// Rock counts for nothing, instead of darkening the ground above it.
		vec2 cell = textureLod(day_tex, (p / DAY_CELLS).xzy, 0.0).rg;
		light = near * (cell.g > 0.003 ? cell.r / cell.g : 0.0);
	}
	if (near < 1.0) {
		// The place itself counts as much as what lies around it. Nothing at all is open sky, but not beside a tunnel.
		vec2 open = day_open(at) * 4.0 + day_open(at + vec3(6.0, 0.0, 0.0)) + day_open(at - vec3(6.0, 0.0, 0.0)) + day_open(at + vec3(0.0, 0.0, 6.0)) + day_open(at - vec3(0.0, 0.0, 6.0));
		light += (1.0 - near) * (open.y > 0.0 ? smoothstep(0.05, 0.5, open.x / open.y) : 1.0);
	}
	return mix(1.0, light, day_ready);
}
