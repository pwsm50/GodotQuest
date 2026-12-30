shader_type spatial;
render_mode unshaded, blend_mix, cull_front, depth_test_disabled, depth_draw_never, shadows_disabled, fog_disabled;

// Hot air in and around a flame or a plume of steam or smoke: what stands behind it shimmers.
// x and z run from -1 to 1, y from 0 at the base to 1 at the top.
#include "res://Shaders/fire.gdshaderinc"
uniform sampler2D screen_tex : hint_screen_texture, repeat_disable, filter_linear;

// The dark air of a giant forest is not in that copy of the screen, so it is laid over what this shows of it.
global uniform sampler2D crown_ground : repeat_disable, filter_linear;
global uniform sampler2D crown_swell : repeat_enable, filter_linear_mipmap;
global uniform vec4 crown_field; // where the map of the ground begins, and how large it is
global uniform vec4 crown_layer; // lowest ground, where the layer begins and closes, haze. All 0 without one
global uniform vec3 crown_haze;
global uniform vec3 crown_dark;
global uniform float crown_share;
#define ground_tex crown_ground
#define crown_noise crown_swell
#define ground_from crown_field.xy
#define ground_size crown_field.zw
#define ground_low crown_layer.x
#define begins crown_layer.y
#define closed crown_layer.z
#define haze crown_layer.w
#define haze_color crown_haze
#define dark_color crown_dark
#define share crown_share
#include "res://Shaders/canopy.gdshaderinc"

#include "res://Shaders/inside.gdshaderinc"

global uniform float storm_rage;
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
	ALBEDO = textureLod(screen_tex, bent, 0.0).rgb * inside_light(bent, 1.0 / VIEWPORT_SIZE, INV_PROJECTION_MATRIX, INV_VIEW_MATRIX);
	if (crown_layer.z > 0.0) {
		vec4 to = INV_PROJECTION_MATRIX * vec4(bent * 2.0 - 1.0, max(texture(depth_tex, bent).r, 1e-6), 1.0);
		vec3 way = (INV_VIEW_MATRIX * vec4(to.xyz / to.w, 1.0)).xyz - CAMERA_POSITION_WORLD;
		vec4 air = crown_air(CAMERA_POSITION_WORLD, normalize(way), length(way));
		ALBEDO = mix(ALBEDO, air.rgb, air.a);
	}
	// The gusts of a storm are not in that copy either. Its wind tears the hot air apart.
	ALPHA = smoothstep(0.0, 0.25, heat) * (1.0 - storm_rage * smoothstep(6.0, 20.0, away));
}
