shader_type spatial;
render_mode unshaded, blend_mix, cull_front, depth_test_disabled, depth_draw_never, shadows_disabled, fog_disabled;

// Hot air in and around a flame or a plume of steam or smoke: what stands behind it shimmers.
// x and z run from -1 to 1, y from 0 at the base to 1 at the top.
#include "res://Shaders/fire.gdshaderinc"
uniform sampler2D screen_tex : hint_screen_texture, repeat_disable, filter_linear;

uniform float rooted = 1.0; // 0 for a fire that is carried, or the ripples would race as it moves

varying flat vec3 eye;
varying flat vec3 size;
varying flat vec3 seed;
varying vec3 spot;

void vertex() {
	eye = (inverse(MODEL_MATRIX) * vec4(CAMERA_POSITION_WORLD, 1.0)).xyz;
	size = vec3(length(MODEL_MATRIX[0].xyz), length(MODEL_MATRIX[1].xyz), length(MODEL_MATRIX[2].xyz));
	seed = fract(MODEL_MATRIX[3].xyz * vec3(0.731, 0.377, 0.519)) * rooted;
	spot = VERTEX;
}

void fragment() {
	vec3 ray = spot - eye;
	// Where the ray passes closest to the middle of the plume.
	float t = max(-dot(eye.xz, ray.xz) / max(dot(ray.xz, ray.xz), 1e-7), 0.0);
	vec3 p = eye + ray * t;
	float heat = max(1.0 - dot(p.xz, p.xz), 0.0) * smoothstep(0.0, 0.05, p.y) * smoothstep(1.0, 0.5, p.y);
	float reach = length(VERTEX), wide = max(size.x, size.z), away = t * reach;
	float behind = scene_distance(SCREEN_UV, INV_PROJECTION_MATRIX) - away;
	// From inside there is only haze, and what stands in the plume itself hardly bends.
	heat *= smoothstep(0.0, wide, away) * smoothstep(0.0, wide, behind);
	if (heat < 0.01) discard;

	float rise = TIME * 1.1 / sqrt(max(wide, 0.3));
	vec3 q = p * size / max(wide, 0.3); // over a candle, finer ripples would only look like noise
	vec3 air = vec3(q.x, q.y * 0.6 - rise, q.z) * 2.4 + seed;
	vec2 bend = vec2(texture(noise_tex, air).r, texture(noise_tex, air.yzx + 0.61).r) - 0.5;
	bend *= smoothstep(0.0, 0.6, heat) * 0.015 * min(1.0, 2.5 * wide / (away + wide));
	bend.y *= VIEWPORT_SIZE.x / VIEWPORT_SIZE.y;
	vec2 bent = clamp(SCREEN_UV + bend, vec2(0.001), vec2(0.999));
	if (scene_distance(bent, INV_PROJECTION_MATRIX) < away) discard; // something in front must not smear
	ALBEDO = textureLod(screen_tex, bent, 0.0).rgb;
	ALPHA = smoothstep(0.0, 0.25, heat);
}
