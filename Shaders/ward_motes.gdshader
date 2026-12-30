shader_type spatial;
render_mode unshaded, blend_add, cull_disabled, depth_draw_never, shadows_disabled, fog_disabled;
// Specks of light that rise or sink around an upright axis. CUSTOM0 holds the four numbers of each, UV its corner.
#include "res://Shaders/ward.gdshaderinc"
uniform vec3 color = vec3(0.45, 0.68, 1.0);
uniform vec3 other = vec3(0.72, 0.52, 1.0);
uniform float low_wide = 9.0; // how far from the axis they are at the foot
uniform float high_wide = 4.0; // and at the top
uniform float tall = 16.0;
uniform float pace = 0.05; // ways a second. Below 0 they sink
uniform float grain = 0.05;
uniform float round_top = 0.0; // 1 keeps them inside a dome
uniform float power = 1.0;
uniform float sight = 140.0;

varying float shine;
varying float hue;

void vertex() {
	vec4 dice = CUSTOM0;
	float age = fract(TIME * pace * mix(0.6, 1.4, dice.w) + dice.x);
	float h = age;
	float turn = dice.y * TAU + TIME * mix(0.02, 0.09, dice.z) + h * 1.6;
	float wide = mix(low_wide, high_wide, h) * sqrt(mix(0.03, 1.0, fract(dice.z * 7.31)));
	wide *= mix(1.0, sqrt(max(1.0 - h * h, 0.0)), round_top);
	vec3 at = vec3(cos(turn) * wide, h * tall * mix(1.0, 0.92, round_top), sin(turn) * wide);
	at += vec3(sin(TIME * 0.31 + dice.x * 40.0), 0.5 * sin(TIME * 0.23 + dice.w * 40.0), cos(TIME * 0.27 + dice.y * 40.0)) * mix(0.15, 0.55, dice.w);
	vec3 eye = (inverse(MODEL_MATRIX) * vec4(CAMERA_POSITION_WORLD, 1.0)).xyz;
	float away = distance(eye, at);
	vec3 look = normalize(eye - at), side = normalize(cross(vec3(0.0, 1.0, 0.0), look) + vec3(1e-5)), up = cross(look, side);
	float big = max(grain * mix(0.6, 1.8, dice.w * dice.w), away * 0.0013);
	vec2 corner = UV * 2.0 - 1.0;
	VERTEX = at + (side * corner.x + up * corner.y) * big;
	hue = fract(dice.z * 3.7);
	shine = smoothstep(0.0, 0.12, age) * smoothstep(1.0, 0.75, age) * (0.45 + 0.55 * sin(TIME * mix(0.7, 2.1, dice.y) + dice.x * 90.0)) * smoothstep(sight, sight * 0.6, away) * smoothstep(0.6, 2.0, away) * exp(-away * zone_haze * 0.6);
}

void fragment() {
	vec2 q = UV * 2.0 - 1.0;
	float soft = max(1.0 - dot(q, q), 0.0);
	ALBEDO = mix(color, other, hue) * (soft * soft * soft * 1.3 + pow(soft, 12.0) * 1.5) * max(shine, 0.0) * power;
}
