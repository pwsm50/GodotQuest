shader_type spatial;
render_mode unshaded, cull_disabled, depth_draw_never, shadows_disabled;

// Rain, snow or dust in a box that travels with the camera. Every drop is a thin card whose place follows from its number and
// the time, so only that way is computed on the processor. A map of the highest surfaces keeps it out of houses and caves.
global uniform vec3 zone_light;
uniform sampler2D roof_tex : filter_nearest, repeat_disable;
uniform sampler2D water_tex : filter_nearest, repeat_disable, hint_default_black;
uniform vec2 roof_from = vec2(0.0);
uniform vec2 roof_size = vec2(1.0);
#include "res://Shaders/weather_in.gdshaderinc"
uniform vec3 box = vec3(30.0, 18.0, 30.0);
uniform vec3 fall = vec3(1.5, -19.0, 0.8);
uniform vec3 drift = vec3(0.0); // how far they have fallen, begun anew after 20 boxes
uniform float amount = 0.0; // the share of the drops that is shown
uniform float snow = 0.0;
uniform float dust = 0.0;
uniform float rage = 0.0; // of a great storm
uniform vec3 air : source_color = vec3(0.6, 0.45, 0.3);
uniform vec3 rain_color = vec3(0.62, 0.70, 0.80);

varying float fade;

void vertex() {
	vec3 seed = VERTEX;
	float own = fract(seed.x * 91.7 + seed.z * 37.3);
	// Twentieths, so that nothing jumps when the way begins anew.
	float pace = 0.85 + 0.05 * floor(own * 6.999);
	vec3 way = fall * pace;
	vec3 at = seed * box + drift * pace;
	if (snow + dust > 0.5) at.xz += vec2(sin(TIME * (0.6 + own) + own * 40.0), cos(TIME * (0.5 + own) + own * 70.0)) * 0.5;
	vec3 eye = CAMERA_POSITION_WORLD;
	at = eye + mod(at - eye, box) - box * 0.5;
	vec2 spot = (at.xz - roof_from) / roof_size;
	bool outside = any(lessThan(spot, vec2(0.0))) || any(greaterThan(spot, vec2(1.0)));
	// What falls is stopped by any roof, though not by crowns. A storm's snow and dust fly in wherever there is no wall.
	float roof = here * day_ready > 0.0 ? roof_at(at.xz) : outside ? -1e9 : textureLod(roof_tex, spot, 0.0).r;
	bool gone = at.y < roof;
	if (here * day_ready > 0.0) {
		// A little stricter than weather_in: next to a thin wall some of the daylight of its other side counts.
		bool inside = own * 0.98 + 0.01 > smoothstep(0.35, 0.8, daylight(at));
		gone = inside || gone && rage * max(snow, dust) < 0.5;
	}
	// Drawn after the water, which would hide those before it, so they end at its surface. The sea goes on past the map's edge.
	gone = gone || at.y < textureLod(water_tex, clamp(spot, vec2(0.001), vec2(0.999)), 0.0).r;
	vec3 off = abs(at - eye) / (box * 0.5);
	float reach = distance(at, eye);
	fade = smoothstep(1.0, 0.75, max(off.x, max(off.y, off.z))) * smoothstep(0.5, 1.6 + 1.6 * rage * (snow + dust), reach);
	if (UV2.x > amount || gone || fade <= 0.0) {
		POSITION = vec4(2.0, 2.0, 2.0, 1.0);
	} else {
		vec3 gaze = normalize(at - eye);
		if (snow + dust > 0.5 && rage > 0.0) {
			// Torn into streaks by the wind, and no two of the same size.
			float size = mix(0.022, mix(0.010, 0.026, seed.y), rage) * mix(1.0, 0.7, dust);
			vec3 streak = normalize(way) * size * mix(1.0, 4.5, rage), flat_way = normalize(cross(streak, gaze) + vec3(1e-5)) * size;
			vec2 place = UV * 2.0 - 1.0;
			POSITION = PROJECTION_MATRIX * (VIEW_MATRIX * vec4(at + flat_way * place.x + streak * place.y, 1.0));
		} else {
		vec3 along = snow > 0.5 ? INV_VIEW_MATRIX[1].xyz * 0.022 : normalize(way) * mix(0.32, 0.55, rage);
		vec3 across = snow > 0.5 ? INV_VIEW_MATRIX[0].xyz * 0.022 : normalize(cross(along, gaze)) * max(0.004, reach * 0.0007) * mix(1.0, 1.5, rage);
		vec2 corner = UV * 2.0 - 1.0;
		POSITION = PROJECTION_MATRIX * (VIEW_MATRIX * vec4(at + across * corner.x + along * corner.y, 1.0));
		}
	}
}

void fragment() {
	vec2 p = UV * 2.0 - 1.0;
	vec3 lit = mix(rain_color, vec3(0.95, 0.97, 1.0), snow) * (zone_light * 0.9 + 0.06 + 0.16 * rage);
	// Flakes stay lighter than the snowy air around them, by night too.
	lit = max(lit, min(air * 2.4 + 0.05, vec3(0.97)) * snow * rage);
	ALBEDO = mix(lit, air * 0.6 + 0.09, dust);
	ALPHA = fade * mix((1.0 - p.y * p.y) * (1.0 - p.x * p.x) * mix(0.30, 0.55, rage), smoothstep(1.0, 0.3, length(p)) * mix(0.9, mix(0.75, 0.6, dust), rage), max(snow, dust));
}
