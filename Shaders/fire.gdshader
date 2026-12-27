shader_type spatial;
render_mode unshaded, blend_premul_alpha, cull_front, depth_test_disabled, depth_draw_never, shadows_disabled, fog_disabled;

// One flame marched through a box: x and z run from -1 to 1, y from 0 at the base to 1 at the tip.
// Back faces are drawn, so it still works with the camera inside.
#include "res://Shaders/fire.gdshaderinc"

varying flat vec3 eye;
varying flat vec3 size;
varying flat float seed;
varying flat vec3 hue;
varying vec3 spot;

void vertex() {
	eye = (inverse(MODEL_MATRIX) * vec4(CAMERA_POSITION_WORLD, 1.0)).xyz;
	size = vec3(length(MODEL_MATRIX[0].xyz), length(MODEL_MATRIX[1].xyz), length(MODEL_MATRIX[2].xyz));
	seed = INSTANCE_CUSTOM.x;
	hue = COLOR.rgb;
	spot = VERTEX;
}

void fragment() {
	vec3 ray = spot - eye;
	vec3 inv = 1.0 / (ray + vec3(1e-6));
	vec3 t0 = (vec3(-1.0, 0.0, -1.0) - eye) * inv, t1 = (vec3(1.0) - eye) * inv;
	vec3 lo = min(t0, t1), hi = max(t0, t1);
	float reach = length(VERTEX);
	float from = max(max(lo.x, max(lo.y, lo.z)), 0.0);
	float to = min(min(hi.x, min(hi.y, hi.z)), scene_distance(SCREEN_UV, INV_PROJECTION_MATRIX) / reach);
	if (to <= from) discard;

	int steps = int(mix(26.0, 9.0, smoothstep(8.0, 90.0, reach / max(size.y, 0.3))));
	float dt = (to - from) / float(steps);
	float dl = dt * reach / size.y;
	// Big fires roll, small ones flicker.
	float rise = TIME * 1.15 / sqrt(max(size.y, 0.15));
	vec3 glow = vec3(0.0);
	float clear = 1.0;
	float t = from + dt * step_jitter(FRAGCOORD.xy);
	for (int i = 0; i < steps; i++, t += dt) {
		vec3 p = eye + ray * t;
		float h = p.y;
		vec3 q = p * size / size.y;
		vec3 drift = vec3(q.x, q.y * 0.55 - rise * 0.62, q.z) * 0.8 + seed * vec3(3.7, 1.9, 5.3);
		vec2 sway = vec2(texture(noise_tex, drift).r, texture(noise_tex, drift + vec3(0.41, 0.17, 0.63)).r) - 0.5;
		vec2 c = p.xz + sway * (0.25 + 2.1 * h);
		float wide = mix(0.6, 0.78, smoothstep(0.0, 0.18, h)) * pow(max(1.0 - h, 0.0), 0.62) + 0.02;
		float lick = texture(noise_tex, vec3(q.x, q.y * 0.45 - rise, q.z) * 1.55 + seed * 7.1).r - 0.5;
		float d = 1.0 - length(c) / wide + lick * (0.7 + 2.6 * h) - 0.25 * h;
		if (d <= 0.0) continue;
		float thick = smoothstep(0.0, 0.55, d) * smoothstep(0.0, 0.07, h);
		float heat = clamp(d * 0.95 + 0.12 + lick * 0.5 - h * 0.35, 0.0, 1.0);
		float stop = exp(-thick * dl * 9.0);
		glow += clear * (1.0 - stop) * fire_color(hue, heat);
		clear *= stop;
		if (clear < 0.03) break;
	}
	float haze = exp(-reach * fog_density);
	ALBEDO = glow * brightness * haze;
	ALPHA = (1.0 - clear * clear) * 0.95; // thin flame still hides the sky's blue
}
