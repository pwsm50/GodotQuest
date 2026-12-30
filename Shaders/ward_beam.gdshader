shader_type spatial;
render_mode unshaded, blend_add, cull_back, depth_draw_never, shadows_disabled, fog_disabled;
// Soft light that falls from a crystal. A cone without lids, hanging from its origin. UV.y runs from the crystal (0) to the ground (1).
#include "res://Shaders/ward.gdshaderinc"
#include "res://Shaders/ward_depth.gdshaderinc"
uniform vec3 color = vec3(0.4, 0.8, 1.0);
uniform float power = 1.0;

varying vec3 spot;

void vertex() { spot = VERTEX; }

void fragment() {
	float square = clamp(dot(normalize(NORMAL), normalize(VIEW)), 0.0, 1.0);
	float angle = atan(spot.z, spot.x);
	float streak = noise(vec3(cos(angle) * 0.35, UV.y * 0.05 + TIME * 0.008, sin(angle) * 0.35));
	float dust = noise(spot * vec3(0.05, 0.02, 0.05) + vec3(0.0, TIME * 0.02, 0.0));
	float near = clamp((scene_distance(SCREEN_UV, INV_PROJECTION_MATRIX) - length(VERTEX)) / 3.0, 0.0, 1.0);
	float away = length(VERTEX);
	float strong = pow(square, 2.4) * smoothstep(1.0, 0.55, UV.y) * (0.35 + 0.65 * exp(-UV.y * 2.6)) * mix(0.35, 1.3, smoothstep(0.3, 0.75, streak)) * mix(0.7, 1.2, dust);
	ALBEDO = color * strong * near * power * 0.30 * (0.75 + 0.4 * breath) * smoothstep(1.0, 9.0, away) * exp(-away * zone_haze);
}
