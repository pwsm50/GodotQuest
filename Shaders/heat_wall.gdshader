shader_type spatial;
render_mode unshaded, blend_mix, cull_front, depth_test_disabled, depth_draw_never, shadows_disabled, fog_disabled;

// Hot air along a ring of fire: what stands behind the nearest stretch of the ring shimmers.
#include "res://Shaders/fire.gdshaderinc"
#include "res://Shaders/inside.gdshaderinc"
uniform sampler2D screen_tex : hint_screen_texture, repeat_disable, filter_linear;

uniform vec3 center; // base of the ring
uniform float radius = 110.0;
uniform float height = 60.0;

varying vec3 world;

void vertex() {
	world = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
}

float strength(float y) {
	return smoothstep(0.0, 0.05, y / height) * smoothstep(1.0, 0.45, y / height);
}

void fragment() {
	vec3 eye = CAMERA_POSITION_WORLD - center;
	vec3 ray = normalize(world - CAMERA_POSITION_WORLD);
	float a = max(dot(ray.xz, ray.xz), 1e-7), b = dot(eye.xz, ray.xz), c = dot(eye.xz, eye.xz) - radius * radius;
	float s = b * b - a * c;
	if (s <= 0.0) discard;
	s = sqrt(s);
	float near = (-b - s) / a, away = (-b + s) / a;
	float heat = strength(eye.y + ray.y * away);
	if (near > 0.0 && strength(eye.y + ray.y * near) > 0.0) {
		away = near;
		heat = strength(eye.y + ray.y * near);
	}
	if (away <= 0.0) discard;
	float behind = scene_distance(SCREEN_UV, INV_PROJECTION_MATRIX) - away;
	heat *= smoothstep(2.0, 12.0, away) * smoothstep(0.0, 8.0, behind);
	if (heat < 0.01) discard;
	vec3 p = eye + ray * away;
	vec3 air = vec3(p.x, p.y * 0.6 - TIME * 7.0, p.z) * 0.11;
	vec2 bend = vec2(texture(noise_tex, air).r, texture(noise_tex, air.yzx + 0.61).r) - 0.5;
	bend *= smoothstep(0.0, 0.6, heat) * 0.015 * min(1.0, 50.0 / (away + 20.0));
	bend.y *= VIEWPORT_SIZE.x / VIEWPORT_SIZE.y;
	vec2 bent = clamp(SCREEN_UV + bend, vec2(0.001), vec2(0.999));
	if (scene_distance(bent, INV_PROJECTION_MATRIX) < away) discard; // something in front must not smear
	ALBEDO = textureLod(screen_tex, bent, 0.0).rgb * inside_light(bent, 1.0 / VIEWPORT_SIZE, INV_PROJECTION_MATRIX, INV_VIEW_MATRIX);
	ALPHA = smoothstep(0.0, 0.25, heat);
}
