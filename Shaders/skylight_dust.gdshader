shader_type spatial;
render_mode unshaded, blend_add, cull_disabled, depth_draw_never, shadows_disabled, fog_disabled;
// Specks of dust that float in the beam and catch its light. CUSTOM0 says where each one is, UV holds the corner.
#include "res://Shaders/skylight.gdshaderinc"

varying float shine;

void vertex() {
	vec4 dice = CUSTOM0;
	vec3 eye = (inverse(MODEL_MATRIX) * vec4(CAMERA_POSITION_WORLD, 1.0)).xyz;
	// They fill the 16 m of the beam around the camera, and the same specks come again above and below.
	const float SPAN = 16.0;
	float rest = -dice.y * SPAN - TIME * mix(0.02, 0.07, dice.w);
	float middle = clamp(eye.y, -deep, 0.0);
	float y = middle + mod(rest - middle + SPAN * 0.5, SPAN) - SPAN * 0.5;
	float half_side = wide - y * spread;
	vec3 at = vec3((dice.x * 2.0 - 1.0) * half_side, y, (dice.z * 2.0 - 1.0) * half_side);
	at += vec3(sin(TIME * 0.17 + dice.w * 40.0), 0.35 * sin(TIME * 0.23 + dice.x * 50.0), cos(TIME * 0.13 + dice.y * 60.0)) * 0.5;
	float away = distance(eye, at);
	vec3 way = normalize(eye - at + vec3(1e-4)), side = normalize(cross(vec3(0.0, 1.0, 0.0), way) + vec3(1e-5)), up = cross(way, side);
	float big = mix(0.006, 0.016, dice.w * dice.w) + away * 0.0007;
	vec2 corner = UV * 2.0 - 1.0;
	VERTEX = at + (side * corner.x + up * corner.y) * big;
	float ends = smoothstep(SPAN * 0.5, SPAN * 0.35, abs(y - middle));
	shine = y > -0.1 ? 0.0 : beam(at) * reaches(at) * ends * smoothstep(0.4, 1.5, away) * smoothstep(26.0, 12.0, away) * (0.5 + 0.5 * sin(TIME * mix(0.4, 1.3, dice.x) + dice.z * 70.0));
	if (shine <= 0.0) VERTEX = vec3(0.0);
}

void fragment() {
	vec2 q = UV * 2.0 - 1.0;
	float soft = max(1.0 - dot(q, q), 0.0);
	ALBEDO = vec3(0.75, 0.88, 1.0) * soft * soft * shine * 0.7;
}
