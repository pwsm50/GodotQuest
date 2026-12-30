shader_type spatial;
render_mode unshaded, blend_add, cull_disabled, depth_draw_never, shadows_disabled, fog_disabled;
// A ribbon of light along a path. NORMAL holds the way it runs, UV.x the side, UV.y how far along from 0 to 1.
#include "res://Shaders/ward.gdshaderinc"
#include "res://Shaders/ward_depth.gdshaderinc"
uniform vec3 color = vec3(0.35, 0.62, 1.0);
uniform float wide = 0.5;
uniform float sway = 0.35; // how far it strays from its path, in meters
uniform float speed = 0.10;
uniform float power = 1.0;
uniform float curls = 5.0;

varying vec2 along;
varying float seed;
varying float away;

void vertex() {
	seed = CUSTOM0.x;
	float t = UV.y;
	vec3 way = normalize(NORMAL);
	vec3 aside = normalize(cross(way, abs(way.y) > 0.9 ? vec3(1.0, 0.0, 0.0) : vec3(0.0, 1.0, 0.0)));
	vec3 over = cross(aside, way);
	float free = smoothstep(0.0, 0.12, t) * smoothstep(1.0, 0.88, t);
	float a = t * curls * 2.1 - TIME * 0.55 + seed * 6.3, b = t * curls * 3.4 - TIME * 0.38 + seed * 17.0;
	vec3 at = VERTEX + (aside * sin(a) + over * cos(b)) * sway * free;
	vec3 eye = (inverse(MODEL_MATRIX) * vec4(CAMERA_POSITION_WORLD, 1.0)).xyz;
	away = distance(eye, at);
	vec3 side = normalize(cross(way, eye - at) + vec3(1e-5));
	VERTEX = at + side * (UV.x * 2.0 - 1.0) * max(wide, away * 0.002);
	along = vec2(UV.x * 2.0 - 1.0, t);
}

void fragment() {
	float t = along.y, x = along.x;
	float smoke = noise(vec3(x * 0.10 + seed, t * curls * 0.16 - TIME * speed, seed * 3.0 + TIME * 0.02));
	float line = (smoke - 0.5) * 1.6;
	float core = exp(-pow((x - line) * 6.5, 2.0)) + 0.22 * exp(-x * x * 5.0);
	float flow = smoothstep(0.30, 0.80, noise(vec3(seed * 5.0, t * curls * 0.12 - TIME * speed * 1.4, 0.3)));
	float ends = smoothstep(0.0, 0.10, t) * smoothstep(1.0, 0.92, t) * (1.0 - x * x);
	float near = clamp((scene_distance(SCREEN_UV, INV_PROJECTION_MATRIX) - length(VERTEX)) / 0.4, 0.0, 1.0);
	ALBEDO = mix(color, vec3(0.85, 0.95, 1.0), core * 0.35) * core * flow * ends * near * power * (0.7 + 0.5 * breath) * exp(-away * zone_haze * 0.6);
}
