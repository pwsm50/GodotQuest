shader_type spatial;
render_mode unshaded, blend_premul_alpha, cull_front, depth_test_disabled, depth_draw_never, shadows_disabled, fog_disabled;

// A box of drifting mist, thinner towards every side. For layers and curtains that are too wide for a plume.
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
	vec3 t0 = (vec3(-1.0, 0.0, -1.0) - eye) * inv, t1 = (vec3(1.0) - eye) * inv;
	vec3 lo = min(t0, t1), hi = max(t0, t1);
	float reach = length(VERTEX);
	float behind = scene_distance(SCREEN_UV, INV_PROJECTION_MATRIX) / reach;
	float from = max(max(lo.x, max(lo.y, lo.z)), 0.0);
	float to = min(min(hi.x, min(hi.y, hi.z)), behind);
	if (to <= from) discard;

	const int STEPS = 14;
	float dt = (to - from) / float(STEPS);
	float thin = min(min(size.x * 2.0, size.z * 2.0), size.y);
	float dl = min(dt * reach / thin, 2.0 / float(STEPS)); // looking along a thin layer must not turn solid
	vec3 light = vec3(0.0);
	float clear = 1.0;
	float t = from + dt * step_jitter(FRAGCOORD.xy);
	for (int i = 0; i < STEPS; i++, t += dt) {
		vec3 p = eye + ray * t;
		vec3 q = p * size;
		vec3 edge = vec3(1.0 - p.x * p.x, 4.0 * p.y * (1.0 - p.y), 1.0 - p.z * p.z);
		vec3 at = q * 0.035 + vec3(0.012, -0.008, 0.009) * TIME;
		float n = texture(noise_tex, at).r;
		float thick = smoothstep(0.1, 0.9, n) * edge.x * edge.y * edge.z;
		float lit = clamp(0.6 + (n - texture(noise_tex, at + TO_SUN * 0.05).r) * 2.2, 0.0, 1.0);
		float stop = exp(-thick * dl * 0.55);
		light += clear * (1.0 - stop) * mix(shade_color, lit_color, lit) * zone_light;
		clear *= stop;
	}
	if (clear > 0.997) discard;
	float haze = exp(-reach * from * zone_haze);
	light = mix(zone_fog * (1.0 - clear), light, haze);
	ALBEDO = light;
	ALPHA = 1.0 - clear;
}
