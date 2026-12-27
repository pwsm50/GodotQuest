shader_type spatial;
render_mode unshaded, blend_premul_alpha, cull_front, depth_test_disabled, depth_draw_never, shadows_disabled, fog_disabled;

// A soft band of light marched through a box: x runs from -1 to 1 along the picture, y from 0 to 1 up it, z from -1 to 1 through it.
// Back faces are drawn, so it still works with the camera inside.
#include "res://Shaders/fire.gdshaderinc"
global uniform vec3 zone_fog;
global uniform vec3 zone_light;
uniform sampler2D field : repeat_disable, filter_linear; // where a point lies across the band, 0 inner edge to 1 outer, and the band's strength there
uniform sampler2D ramp : repeat_disable, filter_linear;  // the colours of the picture across the band
uniform float band = 1.0; // width of the band in metres
uniform float density = 6.0;
const float SPILL = 0.3;  // as in RainbowVolumes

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
	float from = max(max(lo.x, max(lo.y, lo.z)), 0.0);
	float to = min(min(hi.x, min(hi.y, hi.z)), scene_distance(SCREEN_UV, INV_PROJECTION_MATRIX) / reach);
	if (to <= from) discard;

	// Most of the box is the open arch and the corners. A ray that cannot come near the band ends here.
	vec3 halfway = eye + ray * (from + to) * 0.5;
	float across = textureLod(field, vec2(halfway.x * 0.5 + 0.5, 1.0 - halfway.y), 0.0).r;
	float sideways = length(ray.xy * size.xy) * (to - from) * 0.5 / band;
	if (max(-across, across - 1.0) - SPILL > sideways * 1.3) discard;

	float path = reach * (to - from) / band;
	int steps = clamp(int(ceil(path * 6.0)), 4, 18);
	float dt = (to - from) / float(steps), dl = path / float(steps);
	vec3 light = vec3(0.0);
	float clear = 1.0;
	// Slow veils of brighter and fainter light. Looked up at both ends of the ray only, which is enough for so slow a change and much cheaper.
	vec3 drift = vec3(TIME * 0.011, -TIME * 0.007, TIME * 0.005), grain = size / band * vec3(0.16, 0.16, 0.3);
	float veil_from = textureLod(noise_tex, (eye + ray * from) * grain + drift, 0.0).r;
	float veil_to = textureLod(noise_tex, (eye + ray * to) * grain + drift, 0.0).r;
	float t = from + dt * step_jitter(FRAGCOORD.xy);
	for (int i = 0; i < steps; i++, t += dt) {
		vec3 p = eye + ray * t;
		vec2 at = textureLod(field, vec2(p.x * 0.5 + 0.5, 1.0 - p.y), 0.0).rg;
		if (at.x < -SPILL || at.x > 1.0 + SPILL) continue;
		float veil = mix(veil_from, veil_to, (t - from) / (to - from));
		// The edges breathe a little.
		vec4 paint = textureLod(ramp, vec2((at.x + (veil - 0.5) * 0.05 + SPILL) / (1.0 + 2.0 * SPILL), 0.5), 0.0);
		float thick = paint.a * at.y * exp(-5.0 * p.z * p.z) * mix(0.6, 1.4, smoothstep(0.25, 0.75, veil));
		// Thinner right around the camera, so that nobody inside is blinded.
		float stop = exp(-thick * dl * density * smoothstep(-0.15, 0.6, t * reach / band));
		light += clear * (1.0 - stop) * paint.rgb;
		clear *= stop;
		if (clear < 0.03) break;
	}
	if (clear > 0.997) discard;

	// Never quite solid, not even when looking along it.
	float cover = (1.0 - clear) * 0.85;
	light *= 0.85 * mix(vec3(0.2), vec3(1.0), clamp(zone_light, 0.0, 1.0));
	float haze = exp(-reach * from * zone_haze);
	ALBEDO = mix(zone_fog * cover, light, haze);
	ALPHA = cover;
}
