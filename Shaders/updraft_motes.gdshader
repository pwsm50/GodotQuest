shader_type spatial;
render_mode unshaded, blend_add, cull_disabled, depth_draw_never, shadows_disabled, fog_disabled;

// Drops and specks of light that the wind over the lone rock carries up. Each quad finds its own way from its number, kept in
// CUSTOM0: where around the middle, how far from it, when, and how large. UV holds the corner.
global uniform float zone_haze;
uniform float tall = 60.0;
uniform float wide = 7.0;

varying float shine;

void vertex() {
	vec4 dice = CUSTOM0;
	float age = fract(TIME * mix(0.05, 0.11, dice.w) + dice.z);
	float up = pow(age, 1.35) * tall;
	float turn = dice.x * TAU + TIME * mix(0.5, 1.1, dice.w) + up * 0.05;
	float far = wide * mix(0.35, 1.0, dice.y) * (0.72 + 0.28 * exp(-up * 0.25) + 0.35 * age);
	vec3 at = vec3(cos(turn) * far, up, sin(turn) * far);
	vec3 way = normalize(vec3(-sin(turn) * 0.35, 1.0, cos(turn) * 0.35));
	vec3 eye = (inverse(MODEL_MATRIX) * vec4(CAMERA_POSITION_WORLD, 1.0)).xyz;
	float away = distance(eye, at);
	vec3 side = normalize(cross(way, eye - at) + vec3(1e-5));
	float big = max(mix(0.025, 0.07, dice.w), away * 0.0013);
	vec2 corner = UV * 2.0 - 1.0;
	VERTEX = at + side * corner.x * big + way * corner.y * big * mix(3.0, 9.0, dice.y);
	shine = smoothstep(0.0, 0.05, age) * smoothstep(1.0, 0.6, age) * (0.55 + 0.45 * sin(TIME * 5.0 + dice.x * 90.0)) * exp(-away * zone_haze * 0.5) * smoothstep(240.0, 120.0, away);
}

void fragment() {
	vec2 q = UV * 2.0 - 1.0;
	float soft = max(1.0 - dot(q, q), 0.0);
	ALBEDO = vec3(0.7, 0.88, 1.0) * soft * soft * shine * 1.1;
}
