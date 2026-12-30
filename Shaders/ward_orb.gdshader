shader_type spatial;
render_mode cull_back, diffuse_lambert, specular_schlick_ggx;
stencil_mode write, compare_always, 2; // glows by itself, so daylight_sheet.gdshader leaves it as it is
// The orb over the shrine in the Eastern Wastes: a round window into a deep violet night in which something old breathes. Solid,
// so nothing shows through. All that happens in it is marched inside a ball of radius 1.
#include "res://Shaders/ward.gdshaderinc"
uniform vec3 deep_color = vec3(0.045, 0.02, 0.16);
uniform vec3 cloud_color = vec3(0.13, 0.13, 0.80);
uniform vec3 thread_color = vec3(0.50, 0.80, 1.0);
uniform vec3 heart_color = vec3(0.80, 0.72, 1.0);
uniform float power = 1.0;

varying vec3 on;
varying flat vec3 eye;

void vertex() {
	on = VERTEX;
	eye = (inverse(MODEL_MATRIX) * vec4(CAMERA_POSITION_WORLD, 1.0)).xyz;
}

void fragment() {
	vec3 ray = normalize(on - eye), face = normalize(on);
	float square = clamp(dot(-ray, face), 0.0, 1.0);
	// Bent a little where it enters, which makes the ball look full.
	vec3 way = refract(ray, face, 0.78);
	float through = max(-2.0 * dot(face, way), 0.02);
	const int STEPS = 18;
	float dt = through / float(STEPS), t = dt * fract(52.9829189 * fract(dot(FRAGCOORD.xy, vec2(0.06711056, 0.00583715))));
	vec3 light = vec3(0.0);
	float clear = 1.0;
	for (int i = 0; i < STEPS; i++, t += dt) {
		vec3 p = face + way * t;
		float r = length(p);
		// The clouds turn around the upright axis, slower farther out, so they wind up into arms.
		float turn = TIME * 0.045 + (1.0 - r) * 2.2;
		vec3 q = vec3(p.x * cos(turn) - p.z * sin(turn), p.y, p.x * sin(turn) + p.z * cos(turn));
		vec3 drift = vec3(0.0, -0.012, 0.0) * TIME;
		float fold = noise(q * 0.31 + drift) - 0.5;
		vec3 at = q * 0.42 + fold * 0.38 + drift;
		float cloud = smoothstep(0.44, 0.82, noise(at));
		float thread = threads(at * 0.95 + 0.2, 13.0);
		float heart = exp(-r * r * 11.0);
		vec3 glow = mix(deep_color, cloud_color, cloud) * (0.25 + 1.0 * cloud);
		glow += thread_color * thread * (0.35 + 1.25 * smoothstep(0.95, 0.15, r)) * (0.65 + 0.5 * breath);
		glow += heart_color * heart * (0.5 + 1.9 * breath * breath);
		float thick = 0.5 + 1.9 * cloud + 2.0 * heart;
		float stop = exp(-thick * dt * 1.1);
		light += clear * (1.0 - stop) * glow;
		clear *= stop;
	}
	light += deep_color * clear;
	// Lightning that crawls over the skin, never all of it at once.
	float where = smoothstep(0.52, 0.72, noise(face * 0.23 + vec3(0.0, TIME * 0.021, 0.0)));
	light += thread_color * threads(face * 0.62 + vec3(0.017, -0.026, 0.011) * TIME, 26.0) * where * 0.8;
	float slant = 1.0 - square;
	light += mix(cloud_color, thread_color, 0.55) * (pow(slant, 3.4) * (0.65 + 0.35 * breath) + slant * 0.04);
	ALBEDO = vec3(0.02, 0.02, 0.05);
	EMISSION = light * power;
	ROUGHNESS = 0.12;
	SPECULAR = 0.6;
}
