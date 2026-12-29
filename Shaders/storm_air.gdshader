shader_type spatial;
render_mode unshaded, blend_mix, cull_disabled, depth_draw_never, depth_test_disabled, shadows_disabled, fog_disabled;

// The gusts of a great storm: one screen-wide sheet, drawn before all that is see-through, so that names and spells stay clear.
// The zone's own fog hides the distance. This only makes the air move, thicker here and thinner there.
uniform sampler2D depth_tex : hint_depth_texture, repeat_disable, filter_nearest;
uniform sampler2D noise_tex : repeat_enable, filter_linear_mipmap;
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

float gust(vec3 p) {
	vec2 at = vec2(dot(p.xz, way), dot(p.xz, vec2(-way.y, way.x)));
	// Every speed and size fits into 16000 m a whole number of times.
	float wide = textureLod(noise_tex, (vec2(at.x - drift, at.y * 2.2) + p.y * vec2(1.1, 2.6)) / 160.0, 0.0).r;
	float fine = textureLod(noise_tex, (vec2(at.x - drift * 1.25, at.y * 2.8) + p.y * vec2(-0.7, 3.2)) / 50.0 + 0.37, 0.0).r;
	return smoothstep(0.40, 0.78, wide * 0.6 + fine * 0.4);
}

float trail(vec2 p) {
	vec2 at = vec2(dot(p, way), dot(p, vec2(-way.y, way.x)));
	float n = textureLod(noise_tex, vec2(at.x - drift * 0.75, at.y * 3.0) / 40.0, 0.0).r;
	float torn = textureLod(noise_tex, vec2(at.x - drift * 0.9, at.y * 1.5) / 25.0 + 0.61, 0.0).r;
	return smoothstep(0.50, 0.78, n * 0.55 + torn * 0.45);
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
		vec3 p = eye + ray * (from + to) * 0.5;
		float len = min(to, reach) - from;
		vec2 spot = (p.xz - roof_from) / roof_size;
		bool known = all(greaterThan(spot, vec2(0.0))) && all(lessThan(spot, vec2(1.0)));
		float high = known ? p.y - textureLod(roof_tex, spot, 0.0).r : 100.0;
		// None in houses and caves.
		float open = smoothstep(-2.5, -0.5, high);
		float thick = gust(p) * open, dark = thick;
		if (ground_drift > 0.0 && high < 6.0) thick += ground_drift * trail(p.xz) * exp(-max(high, 0.0) * 1.1) * open;
		float stop = 1.0 - exp(-thick * thickness * rage * len);
		light += clear * stop * mix(1.12, shade, min(dark, 1.0));
		clear *= 1.0 - stop;
		from = to;
	}
	float solid = 1.0 - clear;
	if (solid < 0.004) discard;
	ALBEDO = air_color * light / solid + (dither - 0.5) / 400.0;
	ALPHA = solid;
}
