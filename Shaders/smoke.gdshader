shader_type spatial;
render_mode unshaded, blend_premul_alpha, cull_front, depth_test_disabled, depth_draw_never, shadows_disabled, fog_disabled;

// A plume of steam or smoke marched through a box: x and z run from -1 to 1, y from 0 at the base to 1 at the top.
// Back faces are drawn, so it still works with the camera inside.
#include "res://Shaders/smoke.gdshaderinc"

uniform float even = 0.0; // 1 for a column that fills its height from floor to ceiling
uniform vec3 under_glow = vec3(0.0); // light from what glows below it, whatever the hour

varying flat vec3 eye;
varying flat vec3 size;
varying flat vec3 seed;
varying vec3 spot;

void vertex() {
	eye = (inverse(MODEL_MATRIX) * vec4(CAMERA_POSITION_WORLD, 1.0)).xyz;
	size = vec3(length(MODEL_MATRIX[0].xyz), length(MODEL_MATRIX[1].xyz), length(MODEL_MATRIX[2].xyz));
	seed = fract(MODEL_MATRIX[3].xyz * vec3(0.731, 0.377, 0.519));
	spot = VERTEX;
}

// The plume leans slowly as it rises.
vec2 lean(vec3 p, float wide, float rise) {
	vec3 slow = vec3(p.x * size.x * 0.2 / wide, p.y * size.y * 0.22 / wide - rise * 0.5, p.z * size.z * 0.2 / wide) + seed;
	return (vec2(texture(noise_tex, slow).r, texture(noise_tex, slow.zxy + 0.37).r) - 0.5) * mix(1.5 * smoothstep(0.0, 0.7, p.y), 0.4, even);
}

void fragment() {
	vec3 ray = spot - eye;
	vec3 inv = 1.0 / (ray + vec3(1e-6));
	vec3 t0 = (vec3(-1.0, 0.0, -1.0) - eye) * inv, t1 = (vec3(1.0) - eye) * inv;
	vec3 lo = min(t0, t1), hi = max(t0, t1);
	// The corners of the box are always empty.
	float a = max(dot(ray.xz, ray.xz), 1e-7), b = dot(eye.xz, ray.xz), c = dot(eye.xz, eye.xz) - 1.0;
	float s = b * b - a * c;
	if (s <= 0.0) discard;
	s = sqrt(s);
	float reach = length(VERTEX);
	float behind = scene_distance(SCREEN_UV, INV_PROJECTION_MATRIX) / reach;
	float from = max(max(lo.y, (-b - s) / a), 0.0);
	float to = min(min(hi.y, (-b + s) / a), behind);
	if (to <= from) discard;

	float wide = max(size.x, size.z);
	int steps = int(mix(13.0, 6.0, smoothstep(2.0, 14.0, from * reach / wide)));
	float dt = (to - from) / float(steps);
	float dl = dt * reach / wide;
	float rise = TIME * 0.34 / sqrt(max(wide, 0.3)); // small wisps climb quicker for their size
	vec3 light = vec3(0.0);
	float clear = 1.0;
	// Looked up at both ends of the ray only, which is enough for so slow a movement and much cheaper.
	vec2 lean_from = lean(eye + ray * from, wide, rise), lean_to = lean(eye + ray * to, wide, rise);
	float t = from + dt * step_jitter(FRAGCOORD.xy);
	for (int i = 0; i < steps; i++, t += dt) {
		vec3 p = eye + ray * t;
		float h = p.y;
		vec3 q = p * size / wide;
		vec2 mid = p.xz + mix(lean_from, lean_to, (t - from) / (to - from));
		float r = mix(mix(0.34, 0.8, pow(h, 0.7)), 0.88, even);
		float body = 1.0 - dot(mid, mid) / (r * r);
		if (body <= 0.0) continue;
		float ends = smoothstep(0.0, 0.08, h) * smoothstep(1.0, mix(0.3, 0.92, even), h);
		vec3 at = vec3(q.x, q.y * 0.3 - rise, q.z) * 0.8 + seed.zxy;
		float n = texture(noise_tex, at).r;
		float thick = smoothstep(0.48, 1.05, n + body * 0.4) * smoothstep(0.0, 0.4, body) * ends;
		if (thick <= 0.002) continue;
		float sunward = texture(noise_tex, at + TO_SUN * 0.05).r;
		float lit = clamp(0.55 + (n - sunward) * 2.6, 0.0, 1.0);
		float stop = exp(-thick * dl * 2.1);
		light += clear * (1.0 - stop) * (mix(shade_color, lit_color, lit) * zone_light + under_glow * exp(-h * 9.0) * (1.25 - lit));
		clear *= stop;
		if (clear < 0.04) break;
	}
	if (clear > 0.997) discard;

	float haze = exp(-reach * from * zone_haze);
	light = mix(zone_fog * (1.0 - clear), light, haze);
	ALBEDO = light;
	ALPHA = 1.0 - clear;
}
