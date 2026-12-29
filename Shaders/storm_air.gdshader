shader_type spatial;
render_mode unshaded, blend_mix, cull_disabled, depth_draw_never, depth_test_disabled, shadows_disabled, fog_disabled;

// The gusts of a great storm: one screen-wide sheet, drawn before all that is see-through, so that names and spells stay clear.
// The zone's own fog hides the distance. This only makes the air move, thicker here and thinner there.
uniform sampler2D depth_tex : hint_depth_texture, repeat_disable, filter_nearest;
uniform sampler3D room_noise : repeat_enable, filter_linear, hint_default_black;
uniform sampler2D roof_tex : filter_linear, repeat_disable;
uniform vec2 roof_from = vec2(0.0);
uniform vec2 roof_size = vec2(1.0);
uniform vec2 way = vec2(1.0, 0.0); // the wind's
uniform float drift = 0.0; // how many meters it has blown, begun anew after 16000
uniform vec3 air_color = vec3(0.5); // the zone's fog, linear
uniform float rage = 0.0;
uniform float thickness = 0.02;
uniform float ground_drift = 0.0; // snow or sand running over the ground
uniform float shade = 0.86; // the thickest parts let less light through
uniform int steps = 7;
const float FIRST = 2.5; // nothing hangs right before the eye
const float LAST = 150.0;

// The noise fills the room. A flat picture laid through it would fold over in the round shells of the steps below, and the
// sky would look like the inside of a tunnel.
float gust(vec3 p) {
	vec3 at = vec3(dot(p.xz, way), p.y * 2.4, dot(p.xz, vec2(-way.y, way.x)) * 2.4);
	// Every speed and size fits into 16000 m a whole number of times.
	float wide = textureLod(room_noise, (at - vec3(drift, 0.0, 0.0)) / 320.0, 0.0).r;
	float fine = textureLod(room_noise, (at - vec3(drift * 1.25, 0.0, 0.0)) / 100.0 + 0.37, 0.0).r;
	return smoothstep(0.40, 0.78, wide * 0.6 + fine * 0.4);
}

float trail(vec2 p) {
	vec3 at = vec3(dot(p, way), 0.0, dot(p, vec2(-way.y, way.x)) * 3.0);
	float n = textureLod(room_noise, (at - vec3(drift * 0.75, 0.0, 0.0)) / 80.0, 0.0).r;
	float torn = textureLod(room_noise, (at - vec3(drift * 0.9, 0.0, 0.0)) / 50.0 + 0.61, 0.0).r;
	return smoothstep(0.48, 0.76, n * 0.55 + torn * 0.45);
}

// How far above the highest surface.
float above(vec3 p) {
	vec2 spot = (p.xz - roof_from) / roof_size;
	bool known = all(greaterThan(spot, vec2(0.0))) && all(lessThan(spot, vec2(1.0)));
	return known ? p.y - textureLod(roof_tex, spot, 0.0).r : 100.0;
}

void vertex() {
	POSITION = vec4(VERTEX.xy * 2.0, 1.0, 1.0);
}

void fragment() {
	float d = max(textureLod(depth_tex, SCREEN_UV, 0.0).r, 1e-6);
	vec4 v = INV_PROJECTION_MATRIX * vec4(SCREEN_UV * 2.0 - 1.0, d, 1.0);
	vec3 eye = INV_VIEW_MATRIX[3].xyz;
	vec3 ray = (INV_VIEW_MATRIX * vec4(v.xyz / v.w, 1.0)).xyz - eye;
	float reach = min(length(ray), LAST);
	ray = normalize(ray);
	float dither = fract(52.9829189 * fract(dot(FRAGCOORD.xy, vec2(0.06711056, 0.00583715))));
	float clear = 1.0, light = 0.0, from = FIRST;
	for (int i = 0; i < steps && from < reach; i++) {
		// Longer steps farther away, and the same ones for whatever ends the ray.
		float to = FIRST * pow(LAST / FIRST, float(i + 1) / float(steps));
		float end = min(to, reach), len = end - from;
		// Never behind what ends the ray, or the storm over a hill would show on the walls of the tunnel in it.
		vec3 p = eye + ray * (from + end) * 0.5;
		// None in houses and caves.
		float thick = gust(p) * smoothstep(-2.5, -0.5, above(p));
		float stop = 1.0 - exp(-thick * thickness * rage * len);
		light += clear * stop * mix(1.12, shade, min(thick, 1.0));
		clear *= 1.0 - stop;
		from = to;
	}
	// Snow or sand that runs over the ground, a layer of about a meter before the end of the ray.
	if (ground_drift > 0.0 && reach < LAST && reach > FIRST) {
		vec3 p = eye + ray * reach;
		float high = above(p);
		float thick = ground_drift * trail(p.xz) * exp(-max(high, 0.0) * 1.1) * smoothstep(-2.5, -0.5, high);
		float stop = (1.0 - exp(-thick * thickness * rage * min(1.0 / max(abs(ray.y), 0.05), reach - FIRST))) * smoothstep(LAST, LAST * 0.5, reach);
		light += clear * stop * 1.12;
		clear *= 1.0 - stop;
	}
	float solid = 1.0 - clear;
	if (solid < 0.004) discard;
	ALBEDO = air_color * light / solid + (dither - 0.5) / 400.0;
	ALPHA = solid;
}
