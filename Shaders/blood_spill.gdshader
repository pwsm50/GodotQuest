shader_type spatial;
render_mode cull_disabled, blend_mix, depth_draw_never, specular_schlick_ggx, ambient_light_disabled;
// Blood that ran out of the portal: down the stones of its sill and out over the ground, on a copy of what lies there.
#include "res://Shaders/blood.gdshaderinc"
global uniform vec3 zone_light;
uniform vec3 center; // the foot of the portal
uniform vec3 aside; // the way along it
uniform float half_width = 8.0;
uniform float reach = 11.0;

varying vec3 world;
varying vec3 face;

void vertex() {
	face = normalize((MODEL_MATRIX * vec4(NORMAL, 0.0)).xyz);
	world = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
	// Clear of the stone, more so from afar, where depth is coarse.
	vec3 to = CAMERA_POSITION_WORLD - world;
	VERTEX += NORMAL * 0.012 + normalize(to) * min(0.10, length(to) * 0.0008);
}

float level(vec2 out_at, vec3 at, float flat_here) {
	float edge = noise(vec3(at.xz * 0.045, 0.2)) - 0.5;
	float fine = noise(vec3(at.xz * 0.17, 0.6)) - 0.5;
	float pool = 1.0 - (out_at.x + max(0.0, out_at.y - half_width * 0.8) * 4.0) / reach;
	pool += edge * 1.25 + fine * 0.35 + 0.03 * beat;
	// Down a wall it runs in streaks.
	float streak = noise(vec3(dot(at, aside) * 0.30, at.y * 0.02 + TIME * 0.07, 0.4));
	float wall = pool + (streak - 0.5) * 1.6;
	return mix(wall, pool, flat_here);
}

void fragment() {
	vec3 from = world - center;
	vec3 ahead = vec3(aside.z, 0.0, -aside.x);
	vec2 out_at = vec2(abs(dot(from, ahead)), abs(dot(from, aside)));
	float flat_here = smoothstep(0.5, 0.8, abs(face.y));
	float full = level(out_at, world, flat_here);
	full -= smoothstep(0.7, 1.5, from.y) * 2.0 + smoothstep(half_width * 0.95, half_width * 1.2, out_at.y) * 2.0;
	// Not over the braziers that stand beside the steps.
	full -= smoothstep(half_width * 0.62, half_width * 0.85, out_at.y) * smoothstep(reach * 0.55, reach * 0.75, out_at.x) * 2.0;
	float cover = smoothstep(0.02, 0.09, full);
	if (cover < 0.01) discard;
	float thick = smoothstep(0.05, 0.55, full);

	// Slow rings and swells that move away from the portal.
	vec3 q = vec3(world.xz * 0.12 - ahead.xz * sign(dot(from, ahead)) * TIME * 0.012, TIME * 0.02);
	float here = noise(q);
	vec2 slope = vec2(noise(q + vec3(0.03, 0.0, 0.0)), noise(q + vec3(0.0, 0.03, 0.0))) - here;
	vec3 swell = vec3(-slope.x, 0.0, -slope.y) * 1.3 * flat_here;
	vec3 n = normalize(face * (dot(face, CAMERA_POSITION_WORLD - world) < 0.0 ? -1.0 : 1.0) + swell);
	NORMAL = normalize((VIEW_MATRIX * vec4(n, 0.0)).xyz);
	ALBEDO = blood_color(0.45 + 0.55 * thick) * 0.8;
	// Its own reflection of the sky: a plain one is as brown as the zone's haze, and the blood looked like stone.
	float slant = pow(1.0 - clamp(dot(NORMAL, VIEW), 0.0, 1.0), 4.0);
	vec3 sky = zone_light * (ALBEDO * 0.35 + vec3(0.09, 0.006, 0.005) * (0.04 + slant));
	EMISSION = sky + vec3(0.10, 0.001, 0.001) * (0.10 + 0.10 * beat) * (1.0 - 0.6 * thick);
	ROUGHNESS = 0.14;
	SPECULAR = 0.35;
	ALPHA = cover * mix(0.80, 0.97, thick);
}
