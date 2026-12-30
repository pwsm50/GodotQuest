shader_type spatial;
render_mode unshaded, blend_add, cull_front, depth_test_disabled, depth_draw_never, shadows_disabled, fog_disabled;
// Lit air between the opening and the floor.
#include "res://Shaders/skylight.gdshaderinc"
uniform float strength = 1.0;

varying vec3 spot;
varying flat vec3 eye;

void vertex() {
	vec3 middle = vec3(0.0, -deep * 0.5, 0.0);
	spot = VERTEX + middle;
	eye = (inverse(MODEL_MATRIX) * vec4(CAMERA_POSITION_WORLD, 1.0)).xyz + middle;
}

// Keeps the part of a ray where a * t <= b.
void cut(float a, float b, inout vec2 part) {
	if (abs(a) < 1e-6) { if (b < 0.0) part.y = -1.0; }
	else if (a > 0.0) part.y = min(part.y, b / a);
	else part.x = max(part.x, b / a);
}

void fragment() {
	vec3 ray = normalize(spot - eye);
	vec2 part = vec2(0.0, scene_distance(SCREEN_UV, INV_PROJECTION_MATRIX));
	cut(ray.y, -eye.y, part);
	cut(-ray.y, deep + eye.y, part);
	cut(ray.x + spread * ray.y, wide - eye.x - spread * eye.y, part);
	cut(-ray.x + spread * ray.y, wide + eye.x - spread * eye.y, part);
	cut(ray.z + spread * ray.y, wide - eye.z - spread * eye.y, part);
	cut(-ray.z + spread * ray.y, wide + eye.z - spread * eye.y, part);
	if (part.y <= part.x) discard;

	const int STEPS = 18;
	float dt = (part.y - part.x) / float(STEPS);
	float t = part.x + dt * step_jitter(FRAGCOORD.xy);
	float lit = 0.0;
	for (int i = 0; i < STEPS; i++, t += dt) {
		vec3 p = eye + ray * t;
		float here = beam(p);
		if (here <= 0.0) continue;
		here *= reaches(p);
		float down = -p.y, thin = wide / (wide + down * spread);
		vec2 at = within(p);
		// Streaks that run down with the light, and dust that drifts through it.
		float streak = texture(noise_tex, vec3(at.x * 0.23, TIME * 0.006 + phase, at.y * 0.23)).r;
		float dust = texture(noise_tex, p * vec3(0.045, 0.03, 0.045) + vec3(0.004, 0.007, -0.003) * TIME).r;
		here *= mix(0.45, 1.5, smoothstep(0.25, 0.75, streak)) * mix(0.6, 1.4, smoothstep(0.2, 0.8, dust));
		// Strongest under the opening, as in EverQuest's painting.
		lit += here * thin * thin * (0.35 + 0.65 * exp(-down / 9.0) + 0.9 * exp(-down / (wide * 0.6)));
	}
	lit = 1.0 - exp(-lit * dt * 0.045 * strength);
	ALBEDO = SKY * lit * 0.8 * passing() * exp(-part.x * zone_haze);
}
