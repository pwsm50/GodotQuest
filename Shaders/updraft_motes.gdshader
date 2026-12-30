shader_type spatial;
render_mode unshaded, blend_add, cull_disabled, depth_draw_never, shadows_disabled, fog_disabled;

// Drops and specks of light that the wind over the lone rock carries up. Each quad finds its own way from its number, kept in
// CUSTOM0: where around the middle, how far from it, when, and how large. UV holds the corner.
global uniform float zone_haze;
uniform float tall = 60.0;
uniform float wide = 7.0;
uniform vec3 hue = vec3(0.7, 0.88, 1.0);
uniform float glow = 1.0;
uniform float large = 1.0;
uniform float seen = 90.0; // how far away they are lost
uniform float middle = 0.35; // none are closer to the middle, as a part of the width
uniform float spread = 1.0; // how much the circle narrows and widens on the way up

varying float shine;

void vertex() {
	vec4 dice = CUSTOM0;
	float age = fract(TIME * mix(0.04, 0.08, dice.w) + dice.z);
	float up = pow(age, 1.35) * tall;
	float turn = dice.x * TAU + TIME * mix(0.25, 0.5, dice.w) + up * 0.05;
	float far = wide * mix(middle, 1.0, dice.y) * mix(1.0, 0.72 + 0.28 * exp(-up * 0.25) + 0.35 * age, spread);
	vec3 at = vec3(cos(turn) * far, up, sin(turn) * far);
	vec3 way = normalize(vec3(-sin(turn) * 0.35, 1.0, cos(turn) * 0.35));
	vec3 eye = (inverse(MODEL_MATRIX) * vec4(CAMERA_POSITION_WORLD, 1.0)).xyz;
	float away = distance(eye, at);
	vec3 side = normalize(cross(way, eye - at) + vec3(1e-5));
	float big = max(mix(0.015, 0.035, dice.w), away * 0.0008) * large;
	vec2 corner = UV * 2.0 - 1.0;
	VERTEX = at + side * corner.x * big + way * corner.y * big * mix(1.0, 2.0, dice.y);
	shine = smoothstep(0.0, 0.25, age) * smoothstep(1.0, 0.5, age) * (0.55 + 0.45 * sin(TIME * 1.7 + dice.x * 90.0)) * exp(-away * zone_haze * 0.5) * smoothstep(seen, seen * 0.45, away);
}

void fragment() {
	vec2 q = UV * 2.0 - 1.0;
	float soft = max(1.0 - dot(q, q), 0.0);
	ALBEDO = hue * soft * soft * shine * 0.4 * glow;
}
