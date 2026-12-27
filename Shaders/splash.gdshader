shader_type spatial;
render_mode unshaded, cull_disabled, depth_draw_never, shadows_disabled;

// Torn foam spreading over the water, with a faint ripple running ahead of it.
uniform sampler2D foam_tex : repeat_enable, filter_linear_mipmap;
global uniform vec3 zone_light;
uniform float age = 0.0;
uniform float own_light = 0.0;
uniform float strength = 0.7;
uniform float churn = 0.0;
uniform float seed = 0.0;
uniform float size = 1.0;
uniform vec3 color = vec3(0.84, 0.92, 0.96);

void fragment() {
	vec2 p = UV * 2.0 - 1.0;
	vec2 place = p * size;
	float coarse = texture(foam_tex, place * 0.16 + vec2(seed, seed * 0.7)).r;
	float fine = texture(foam_tex, place * 0.55 - vec2(seed * 0.4, seed) + age * 0.03).r;
	float r = length(p) + (coarse - 0.5) * 0.45;
	float spread = 1.0 - pow(1.0 - age, 2.0);
	float front = mix(0.1, 0.62, spread);
	float speckle = coarse * 0.45 + fine * 0.55;
	// The foam thins out into flecks as it ages.
	float body = smoothstep(front, front * 0.45, r) * churn;
	float rim = smoothstep(0.16, 0.0, abs(r - front));
	float cover = max(body * 0.9, rim * 0.8);
	float foam = smoothstep(0.62 - cover * 0.3 + age * 0.12, 0.74 + age * 0.08, speckle + cover * 0.12) * cover;
	float ripple = smoothstep(0.05, 0.0, abs(length(p) - mix(0.2, 0.92, spread))) * 0.15 * smoothstep(0.38, 0.62, coarse);
	ALBEDO = color * mix(zone_light, vec3(1.0), own_light);
	ALPHA = clamp(foam + ripple, 0.0, 1.0) * strength * pow(1.0 - age, 1.2) * smoothstep(1.0, 0.85, length(p));
}
