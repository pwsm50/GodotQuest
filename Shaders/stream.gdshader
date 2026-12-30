shader_type spatial;
render_mode cull_disabled, specular_schlick_ggx;
stencil_mode read, compare_not_equal, 1; // not inside a small boat, see BoatLid.cs

// Water that runs downhill: clear and shallow, drawn out into streaks along its way, white where it is steep and where it breaks at
// rocks and banks. Streams.cs stores in UV which way the water runs at each corner and how fast, in metres a second.

uniform sampler2D screen_tex : hint_screen_texture, repeat_disable, filter_linear_mipmap;
uniform sampler2D depth_tex : hint_depth_texture, repeat_disable, filter_nearest;
uniform sampler2D ripple_a : hint_normal, repeat_enable, filter_linear_mipmap_anisotropic;
uniform sampler2D ripple_b : hint_normal, repeat_enable, filter_linear_mipmap_anisotropic;
uniform sampler2D foam_tex : repeat_enable, filter_linear_mipmap_anisotropic;
global uniform vec3 zone_light;
#include "res://Shaders/inside.gdshaderinc"
uniform vec3 deep_color : source_color = vec3(0.02, 0.13, 0.17);
uniform vec3 absorption = vec3(0.42, 0.16, 0.12);

const vec3 FOAM = vec3(0.56, 0.60, 0.61);

varying vec3 world;
varying vec3 face;

void vertex() {
	world = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
	face = (MODEL_MATRIX * vec4(NORMAL, 0.0)).xyz;
}

vec3 bed_at(vec2 uv, mat4 inv_projection) {
	vec4 p = inv_projection * vec4(uv * 2.0 - 1.0, textureLod(depth_tex, uv, 0.0).r, 1.0);
	return p.xyz / p.w;
}

// Noise drawn out along the way of the water.
float streaks(vec2 at, vec2 reach) {
	return texture(foam_tex, at).r * 0.3 + (texture(foam_tex, at + reach).r + texture(foam_tex, at - reach).r) * 0.22 + (texture(foam_tex, at + reach * 2.0).r + texture(foam_tex, at - reach * 2.0).r) * 0.13;
}

void fragment() {
	vec3 up = normalize(face);
	float speed = max(length(UV), 0.01);
	vec2 way = UV / speed;
	float far = length(VERTEX);
	bool below = dot(up, CAMERA_POSITION_WORLD - world) < 0.0;

	// The pattern is carried along for a second and starts over. A second one, half a second off, hides that.
	float first = fract(TIME), second = fract(TIME + 0.5);
	float part = abs(first * 2.0 - 1.0);
	// Each time it starts over it is another piece of the pattern, or the same second would repeat for ever.
	vec2 a = world.xz - UV * (first - 0.5) + mod(floor(TIME), 61.0) * vec2(5.3, 2.9), b = world.xz - UV * (second - 0.5) + mod(floor(TIME + 0.5), 59.0) * vec2(3.1, 7.7) + vec2(3.7, 8.1);

	vec2 slope = mix(texture(ripple_a, a * 0.21).xy + texture(ripple_b, a * 0.63).xy, texture(ripple_a, b * 0.21).xy + texture(ripple_b, b * 0.63).xy, part) - 1.0;
	slope *= mix(0.22, 0.5, smoothstep(0.6, 3.0, speed)) * mix(1.0, 0.3, smoothstep(25.0, 250.0, far));
	vec3 bumpy = normalize(up + vec3(slope.x, 0.0, slope.y));
	if (below) bumpy = -bumpy;
	NORMAL = normalize((VIEW_MATRIX * vec4(bumpy, 0.0)).xyz);

	float straight = length(bed_at(SCREEN_UV, INV_PROJECTION_MATRIX)) - far;
	vec2 bent = SCREEN_UV + slope * 0.16 * clamp(straight, 0.0, 1.0) / max(1.0, far * 0.12);
	float through = length(bed_at(bent, INV_PROJECTION_MATRIX)) - far;
	if (through < 0.0) { bent = SCREEN_UV; through = straight; }
	through = max(through, 0.0);
	// How deep it is, whatever the angle one looks from.
	float depth = max(straight, 0.0) * abs(dot(normalize((VIEW_MATRIX * vec4(up, 0.0)).xyz), VIEW));

	// Under a roof there is less light on the water and on its bed.
	float sky = daylight(world + up * (below ? -0.7 : 0.7));
	vec3 left = inside_share(sky);
	vec3 deep = deep_color * zone_light * left;
	vec3 behind = textureLod(screen_tex, bent, 0.0).rgb * inside_light(bent, 1.0 / VIEWPORT_SIZE, INV_PROJECTION_MATRIX, INV_VIEW_MATRIX);
	float facing = clamp(dot(NORMAL, VIEW), 0.0, 1.0);
	float mirror = below ? 0.0 : 0.02 + 0.98 * pow(1.0 - facing, 5.0);
	// Stirred up, so less clear than a pool. It never hides its bed altogether.
	vec3 clear = exp(-absorption * 1.7 * min(through, 5.0));
	vec3 body = below ? mix(deep * 1.4, behind, 0.6) : behind * clear + deep * (1.0 - clear);

	float rapid = smoothstep(1.1, 3.6, speed), fast = smoothstep(0.6, 2.6, speed);
	vec2 reach = way * (0.12 + 0.13 * speed);
	float wide = mix(streaks(a * 0.045, reach * 0.09), streaks(b * 0.045, reach * 0.09), part);
	float fine = mix(streaks(a * 0.19, reach * 0.19), streaks(b * 0.19, reach * 0.19), part);
	// Bubbles break the streaks up, or they would look like the grain of wood from close by.
	float bubbles = mix(texture(foam_tex, a * 0.83).r * texture(foam_tex, a * 2.1 + 0.4).r, texture(foam_tex, b * 0.83).r * texture(foam_tex, b * 2.1 + 0.4).r, part) * 2.0;
	float lace = wide * 0.42 + fine * 0.38 + mix(0.5, bubbles, 1.0 - smoothstep(15.0, 80.0, far)) * 0.20;
	float worn = mix(0.56, 0.36, rapid);
	float foam = smoothstep(worn, worn + 0.34, lace) * mix(0.10, 0.72, rapid);
	// It breaks at rocks and banks, more the faster it is.
	float edge = smoothstep(0.0, 0.10, depth) * (1.0 - smoothstep(0.08, mix(0.16, 0.5, fast), depth));
	foam = max(foam, edge * smoothstep(0.34, 0.66, fine) * mix(0.12, 0.5, fast));
	if (below) foam *= 0.4;

	ALBEDO = FOAM * foam * left;
	EMISSION = body * (1.0 - mirror) * (1.0 - foam) + FOAM * foam * zone_light * left * 0.12;
	ROUGHNESS = mix(0.16, 0.8, foam);
	SPECULAR = below ? 0.0 : 0.32 * (1.0 - foam) * sky; // no sun gleams under a roof
	METALLIC = 0.0;
	ALPHA = smoothstep(0.0, 0.14, depth + foam * 0.03);
}
