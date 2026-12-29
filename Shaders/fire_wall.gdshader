shader_type spatial;
render_mode unshaded, blend_premul_alpha, cull_front, depth_test_disabled, depth_draw_never, shadows_disabled, fog_disabled;

// A standing ring of fire, marched only between its inner and outer cylinders.
#include "res://Shaders/fire.gdshaderinc"

uniform vec3 center; // base of the ring
uniform float inner_radius = 100.0;
uniform float outer_radius = 120.0;
uniform float height = 40.0;
uniform vec3 hue = vec3(1.0, 0.4, 0.07);

// The flames sway a little out of the ring and leap over its height. They have thinned out to nothing before they reach
// these bounds, or the bounds would show as a straight cut. FireVolumes.RingTop and RingSway draw a box of the same size.
const float TOP = 1.5; // of the height
const float SWAY = 1.5; // of half the width of the ring

varying vec3 world;

void vertex() {
	world = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
}

// Where a ray enters and leaves an upright cylinder; empty when x > y.
vec2 cylinder(vec2 o, vec2 d, float radius) {
	float a = max(dot(d, d), 1e-7), b = dot(o, d), c = dot(o, o) - radius * radius;
	float s = b * b - a * c;
	if (s < 0.0) return vec2(1e9, -1e9);
	s = sqrt(s);
	return vec2(-b - s, -b + s) / a;
}

void march(vec3 eye, vec3 ray, float from, float to, float jitter, inout vec3 glow, inout float clear) {
	if (to <= from || clear < 0.03) return;
	int steps = int(clamp((to - from) / 1.1, 8.0, 36.0));
	float dt = (to - from) / float(steps);
	float mid = (inner_radius + outer_radius) * 0.5, half_width = (outer_radius - inner_radius) * 0.5;
	float t = from + dt * jitter;
	for (int i = 0; i < steps; i++, t += dt) {
		vec3 p = eye + ray * t;
		float h = p.y / height;
		float across = (length(p.xz) - mid) / half_width;
		// Tall tongues that come and go around the ring, each with its own height.
		float tongue = texture(noise_tex, vec3(p.x * 0.014, TIME * 0.09 - h * 0.05, p.z * 0.014)).r;
		float u = h / (0.4 + 0.9 * smoothstep(0.22, 0.8, tongue));
		// The higher, the more the noise tears the flame apart, but it must not outgrow the thinning.
		float torn = min(h, 0.9), slim = 0.75 + 0.9 * torn;
		float d = 1.0 - u * (0.7 + 0.3 * u);
		float most = 0.55 + 1.4 * torn; // of the small noise, which is seldom beyond 0.4
		if (d + 0.4 * (0.5 + 1.5 * torn + most) < 0.0) continue;
		float roll = texture(noise_tex, vec3(p.x, p.y * 0.5 - TIME * 8.5, p.z) * 0.024).r - 0.5;
		d += roll * (0.5 + 1.5 * torn) - abs(across + roll * (0.7 + 1.2 * torn)) * slim;
		if (d + 0.4 * most < 0.0) continue;
		float lick = texture(noise_tex, vec3(p.x, p.y * 0.42 - TIME * 12.0, p.z) * 0.071 + roll * 0.25).r - 0.5;
		d += lick * most;
		if (d <= 0.0) continue;
		// Tips and edges turn see-through instead of ending.
		float airy = smoothstep(TOP, TOP * 0.65, h) * smoothstep(SWAY, SWAY * 0.7, abs(across));
		// Someone standing in the fire can still see out of it.
		float thick = smoothstep(0.0, 0.6 + 0.5 * torn, d) * smoothstep(1.0, 9.0, t) * airy;
		float heat = clamp(d * 0.62 + lick * 0.9 + roll * 0.5 + 0.1 - h * 0.25, 0.0, 1.0);
		float stop = exp(-thick * dt * 0.3);
		glow += clear * (1.0 - stop) * fire_color(hue, heat);
		clear *= stop;
		if (clear < 0.03) return;
	}
}

void fragment() {
	vec3 eye = CAMERA_POSITION_WORLD - center;
	vec3 ray = normalize(world - CAMERA_POSITION_WORLD);
	float limit = scene_distance(SCREEN_UV, INV_PROJECTION_MATRIX);
	float lift = abs(ray.y) < 1e-5 ? 1e-5 : ray.y;
	vec2 slab = vec2(-eye.y, height * TOP - eye.y) / lift;
	float mid = (inner_radius + outer_radius) * 0.5, reach = (outer_radius - inner_radius) * 0.5 * SWAY;
	vec2 outer = cylinder(eye.xz, ray.xz, mid + reach), hole = cylinder(eye.xz, ray.xz, mid - reach);
	float from = max(max(min(slab.x, slab.y), outer.x), 0.0);
	float to = min(min(max(slab.x, slab.y), outer.y), limit);
	if (to <= from) discard;
	float jitter = step_jitter(FRAGCOORD.xy);
	vec3 glow = vec3(0.0);
	float clear = 1.0;
	if (hole.x > hole.y) march(eye, ray, from, to, jitter, glow, clear);
	else {
		march(eye, ray, from, min(to, hole.x), jitter, glow, clear);
		march(eye, ray, max(from, hole.y), to, jitter, glow, clear);
	}
	if (clear > 0.995) discard;
	ALBEDO = glow * brightness * exp(-min(from, 2000.0) * zone_haze);
	ALPHA = (1.0 - clear * clear) * 0.95; // thin flame still hides the sky's blue
}
