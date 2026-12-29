shader_type spatial;
render_mode unshaded, blend_premul_alpha, cull_front, depth_test_disabled, depth_draw_never, shadows_disabled, fog_disabled;

// The wind that carries people up to the Plane of Sky, marched through a box like the smoke: x and z run from -1 to 1, y from 0 at
// the water to 1 where it is lost in the sky. Bands of pale light wind upwards around an almost empty middle.
#include "res://Shaders/smoke.gdshaderinc"

varying flat vec3 eye;
varying flat vec3 size;
varying vec3 spot;

void vertex() {
	eye = (inverse(MODEL_MATRIX) * vec4(CAMERA_POSITION_WORLD, 1.0)).xyz;
	size = vec3(length(MODEL_MATRIX[0].xyz), length(MODEL_MATRIX[1].xyz), length(MODEL_MATRIX[2].xyz));
	spot = VERTEX;
}

void fragment() {
	vec3 ray = spot - eye;
	vec3 inv = 1.0 / (ray + vec3(1e-6));
	float y0 = -eye.y * inv.y, y1 = (1.0 - eye.y) * inv.y;
	float a = max(dot(ray.xz, ray.xz), 1e-7), b = dot(eye.xz, ray.xz), c = dot(eye.xz, eye.xz) - 1.0;
	float s = b * b - a * c;
	if (s <= 0.0) discard;
	s = sqrt(s);
	float reach = length(VERTEX);
	float from = max(max(min(y0, y1), (-b - s) / a), 0.0);
	float to = min(min(max(y0, y1), (-b + s) / a), scene_distance(SCREEN_UV, INV_PROJECTION_MATRIX) / reach);
	if (to <= from) discard;

	int steps = int(mix(30.0, 16.0, smoothstep(30.0, 200.0, from * reach)));
	float dt = (to - from) / float(steps);
	// Looking up along the wind must not turn it solid.
	float dl = min(dt * reach / size.x, 3.0 / float(steps));
	vec3 light = vec3(0.0);
	float clear = 1.0;
	float t = from + dt * step_jitter(FRAGCOORD.xy);
	for (int i = 0; i < steps; i++, t += dt) {
		vec3 p = eye + ray * t;
		float up = p.y * size.y;
		// It is widest at the water, narrows over the rock and opens again towards the sky.
		float wide = 0.6 + 0.4 * exp(-up * 0.3) + 0.3 * smoothstep(0.1, 1.0, p.y);
		float r = length(p.xz) / wide;
		if (r >= 1.0) continue;
		float turn = up * 0.1 - TIME * 0.8;
		vec2 q = mat2(vec2(cos(turn), sin(turn)), vec2(-sin(turn), cos(turn))) * p.xz;
		float climb = up * 0.021 - TIME * 0.26;
		float band = texture(noise_tex, vec3(q.x * 0.75, climb, q.y * 0.75)).r;
		float fine = texture(noise_tex, vec3(q.x * 1.9, climb * 1.7 + 0.31, q.y * 1.9)).r;
		float shell = smoothstep(0.12, 0.62, r) * smoothstep(1.0, 0.72, r);
		// Mist that the wind tears off the water.
		float spray = exp(-up * 0.55) * smoothstep(1.0, 0.7, r);
		float ends = smoothstep(1.0, 0.35, p.y);
		float strand = smoothstep(0.5, 0.82, band * 0.72 + fine * 0.42);
		float thick = (strand * 1.5 + 0.07) * (shell + 0.12) * ends + spray * (0.5 + 2.4 * strand);
		vec3 hue = mix(vec3(0.42, 0.66, 1.0), vec3(0.88, 0.97, 1.0), smoothstep(0.35, 0.9, fine + strand * 0.35));
		float stop = exp(-thick * dl * 0.85);
		// It has a little light of its own, so it is seen at night as well.
		light += clear * (1.0 - stop) * hue * (0.34 + 0.75 * zone_light);
		clear *= stop;
		if (clear < 0.05) break;
	}
	if (clear > 0.998) discard;
	// It shines through haze farther than smoke does, because people have to find it.
	float haze = exp(-reach * from * zone_haze * 0.5);
	ALBEDO = mix(zone_fog * (1.0 - clear), light, haze);
	ALPHA = 1.0 - clear;
}
