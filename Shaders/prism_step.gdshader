shader_type spatial;
render_mode unshaded, blend_premul_alpha, cull_disabled, depth_draw_never, shadows_disabled, fog_disabled;
// A footprint of frost that catches every color. It shoots out from the sole, stays a while and melts. A quad from -1 to 1, toes at +Y.
#include "res://Shaders/prism.gdshaderinc"
instance uniform float age = 0.0; // seconds
instance uniform float dice = 0.0;
uniform float lasting = 6.0;
varying vec2 at;

void vertex() { at = VERTEX.xz * vec2(1.0, -1.0); }

float sole(vec2 p) {
	p.x -= 0.06 * p.y;
	float ball = length((p - vec2(0.0, 0.20)) / vec2(0.21, 0.30)), heel = length((p - vec2(0.0, -0.32)) / vec2(0.15, 0.19));
	float bridge = max(abs(p.x) / 0.13, abs(p.y + 0.08) / 0.26);
	return min(min(ball, heel), bridge);
}

void fragment() {
	float grow = 1.0 - exp(-age * 5.0), melt = 1.0 - smoothstep(lasting * 0.35, lasting, age);
	float foot = 1.0 - smoothstep(0.82, 1.02, sole(at));
	// Needles of ice around it, each as long as chance made it.
	float way = atan(at.y, at.x) + dice * 9.0, r = length(at * vec2(1.35, 0.95));
	float needles = 0.0;
	for (float k = 0.0; k < 2.0; k += 1.0) {
		float many = 13.0 + 10.0 * k, cell = floor(way / TAU * many), own = fract(way / TAU * many) - 0.5;
		float h = hash2(vec2(cell + 60.0, dice * 50.0 + k * 7.0)).x;
		float long_way = (0.45 + 0.50 * h * h) * grow;
		float side = abs(own + (h - 0.5) * 0.4) * r * TAU / many;
		needles += (1.0 - smoothstep(0.004, 0.022, side)) * smoothstep(long_way, long_way * 0.5, r) * smoothstep(0.25, 0.5, r);
	}
	float veins = threads(vec3(at * 0.42 + dice * 3.0, dice), 16.0);
	float glint = pow(0.5 + 0.5 * sin(TIME * 2.3 + at.x * 11.0 + at.y * 7.0 + dice * 40.0), 10.0);
	vec3 color = mix(spectrum(at.y * 0.55 + at.x * 0.35 + dice * 2.0 + TIME * 0.06), vec3(1.0), 0.25);
	float flash = exp(-age * 5.0);
	float halo = exp(-dot(at * vec2(2.4, 1.7), at * vec2(2.4, 1.7)) * 2.0);
	vec3 light = color * (foot * (0.30 + 0.50 * veins + 0.45 * glint) + needles * 0.35 + halo * 0.10) + vec3(1.0) * foot * flash * 0.18;
	float edge = smoothstep(1.0, 0.75, max(abs(at.x), abs(at.y)));
	ALBEDO = light * melt * edge;
	ALPHA = foot * 0.25 * melt;
}
