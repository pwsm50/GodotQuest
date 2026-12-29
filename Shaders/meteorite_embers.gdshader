shader_type spatial;
render_mode unshaded, blend_add, cull_disabled, depth_draw_never, shadows_disabled, fog_disabled;
// Embers that the hot air tears off the meteorite. Each quad starts at its own place on the rock and finds its way from its
// numbers in CUSTOM0: when, how fast, how large, which way. UV holds the corner.
global uniform float zone_haze;

varying float heat;
varying float shine;

vec3 path(vec3 from, vec4 dice, float age) {
	float up = pow(age, 0.85) * mix(9.0, 27.0, dice.y);
	float loose = smoothstep(0.0, 6.0, up);
	vec3 curl = vec3(sin(up * 0.42 + dice.x * TAU), 0.0, cos(up * 0.35 + dice.w * TAU)) * mix(0.6, 2.2, dice.z) * loose;
	// The rising air draws in from the sides.
	return vec3(from.x * (1.0 - 0.28 * age), from.y + up, from.z * (1.0 - 0.28 * age)) + curl + vec3(1.4, 0.0, 0.8) * age * age * 3.0;
}

void vertex() {
	vec4 dice = CUSTOM0;
	float age = fract(TIME * mix(0.085, 0.19, dice.w) + dice.x);
	vec3 at = path(VERTEX, dice, age), next = path(VERTEX, dice, age + 0.012);
	vec3 way = normalize(next - at + vec3(0.0, 1e-4, 0.0));
	vec3 eye = (inverse(MODEL_MATRIX) * vec4(CAMERA_POSITION_WORLD, 1.0)).xyz;
	float away = distance(eye, at);
	vec3 side = normalize(cross(way, eye - at) + vec3(1e-5));
	float big = max(mix(0.05, 0.14, dice.z * dice.z), away * 0.0014) * (1.0 - 0.6 * age);
	vec2 corner = UV * 2.0 - 1.0;
	VERTEX = at + side * corner.x * big + way * corner.y * big * 1.9;
	heat = 1.0 - age;
	shine = smoothstep(0.0, 0.04, age) * smoothstep(1.0, 0.55, age) * (0.65 + 0.35 * sin(TIME * mix(5.0, 11.0, dice.y) + dice.x * 90.0)) * exp(-away * zone_haze * 0.6) * smoothstep(170.0, 90.0, away);
}

void fragment() {
	vec2 q = UV * 2.0 - 1.0;
	float soft = max(1.0 - dot(q, q), 0.0);
	ALBEDO = mix(vec3(1.0, 0.10, 0.01), vec3(2.6, 1.05, 0.25), heat) * soft * soft * shine * 1.6;
}
