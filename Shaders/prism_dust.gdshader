shader_type spatial;
render_mode unshaded, blend_add, cull_disabled, depth_draw_never, shadows_disabled, fog_disabled;
// Tiny ice crystals in the air around whoever is prismatic. Each one turns slowly and flashes in one color of the sunlight when it
// faces the eye. CUSTOM0 holds the four numbers of each, UV its corner.
#include "res://Shaders/prism.gdshaderinc"
uniform float amount = 1.0;
uniform float tall = 1.8; // of the body
uniform float sight = 60.0;
uniform float power = 1.0;

varying float shine;
varying vec3 color;

void vertex() {
	vec4 dice = CUSTOM0;
	// They sink slowly past the body and drift around it.
	float age = fract(dice.x - TIME * mix(0.012, 0.030, dice.w));
	float turn = dice.y * TAU + TIME * mix(-0.10, 0.14, dice.z);
	float wide = tall * mix(0.16, 0.62, sqrt(fract(dice.z * 7.31)));
	vec3 at = vec3(cos(turn) * wide, mix(-0.02, 1.22, age) * tall, sin(turn) * wide);
	at += vec3(sin(TIME * 0.31 + dice.x * 40.0), 0.6 * sin(TIME * 0.23 + dice.w * 40.0), cos(TIME * 0.27 + dice.y * 40.0)) * 0.045 * tall;
	vec3 eye = (inverse(MODEL_MATRIX) * vec4(CAMERA_POSITION_WORLD, 1.0)).xyz;
	float away = distance(eye, at);
	vec3 look = normalize(eye - at), side = normalize(cross(vec3(0.0, 1.0, 0.0), look) + vec3(1e-5)), up = cross(look, side);
	// The facet meets the light for a moment only. The color runs on while it does, as in a prism that is turned.
	float swing = sin(TIME * mix(0.5, 1.5, dice.y) + dice.x * 90.0 + dot(look, vec3(9.0, 5.0, 7.0)));
	float flash = pow(max(swing, 0.0), 22.0);
	float ends = smoothstep(0.0, 0.10, age) * smoothstep(1.0, 0.80, age);
	shine = (0.10 + 1.3 * flash) * ends * amount * smoothstep(sight, sight * 0.4, away) * smoothstep(0.3, 1.0, away);
	color = mix(spectrum(dice.w * 3.0 + swing * 1.2 + TIME * 0.05), vec3(1.0), 0.30 + 0.35 * flash);
	float big = tall * mix(0.010, 0.022, dice.w * dice.w) * (1.0 + 1.6 * flash) + away * 0.0007;
	vec2 corner = UV * 2.0 - 1.0;
	VERTEX = shine <= 0.002 ? vec3(0.0) : at + (side * corner.x + up * corner.y) * big;
}

void fragment() {
	vec2 q = UV * 2.0 - 1.0;
	float r = dot(q, q);
	float soft = max(1.0 - r, 0.0);
	// A bright grain with four fine points.
	float star = exp(-abs(q.x) * 26.0) * max(1.0 - abs(q.y), 0.0) + exp(-abs(q.y) * 26.0) * max(1.0 - abs(q.x), 0.0);
	ALBEDO = color * (exp(-r * 40.0) * 2.0 + pow(soft, 4.0) * 0.16 + star * star * 0.7) * shine * power;
}
