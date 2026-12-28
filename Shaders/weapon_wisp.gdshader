shader_type spatial;
render_mode skip_vertex_transform, unshaded, blend_premul_alpha, cull_disabled, depth_test_disabled, depth_draw_never, shadows_disabled, fog_disabled;

// One small ball of glowing mist or smoke. The quad turns to the camera, and the light on the way through the ball is added up
// in a few steps of 3D noise, so it has depth, drifts within itself and fades softly where it meets something.
#include "res://Shaders/fire.gdshaderinc"

uniform float solid = 0.2;
uniform float heart = 1.0;  // a bright point in the middle
uniform float torn = 1.0;   // 0 for a smooth ball
uniform float streak = 1.0;

varying flat float seed;
varying flat vec3 middle;
varying flat vec2 half_size;

void vertex() {
	seed = INSTANCE_CUSTOM.x;
	float wide = length(MODEL_MATRIX[0].xyz), tall = length(MODEL_MATRIX[1].xyz);
	middle = (VIEW_MATRIX * MODEL_MATRIX[3]).xyz;
	vec2 way = vec2(0.0, 1.0);
	if (streak > 1.01) {
		vec3 axis = (VIEW_MATRIX * vec4(MODEL_MATRIX[1].xyz / tall, 0.0)).xyz;
		float seen = length(axis.xy);
		way = seen > 0.01 ? axis.xy / seen : way;
		tall = mix(wide, tall, seen);
	}
	half_size = vec2(wide, tall);
	vec2 corner = VERTEX.xy * half_size;
	VERTEX = middle + vec3(vec2(way.y, -way.x) * corner.x + way * corner.y, 0.0);
}

void fragment() {
	vec2 at = UV * 2.0 - 1.0;
	float r2 = dot(at, at);
	if (r2 >= 1.0) discard;
	float deep = sqrt(1.0 - r2);
	float behind = scene_distance(SCREEN_UV, INV_PROJECTION_MATRIX) - length(middle);
	float near = -deep, far = min(deep, behind / half_size.x);
	if (far <= near) discard;
	float thick = 0.0, bright = 0.0;
	const int STEPS = 4;
	float dt = (far - near) / float(STEPS);
	for (int i = 0; i < STEPS; i++) {
		vec3 p = vec3(at, near + dt * (float(i) + 0.5));
		float body = 1.0 - dot(p, p);
		float n = texture(noise_tex, p * 0.21 + vec3(seed * 7.0, seed * 3.0 - TIME * 0.09, seed)).r - 0.5;
		float d = max(body + n * 2.6 * torn - 0.35 * torn, 0.0) * body;
		thick += d * dt;
		bright += d * d * dt;
	}
	float spark = heart * exp(-r2 * 16.0);
	float shown = COLOR.a * exp(-length(middle) * zone_haze);
	float cover = 1.0 - exp(-thick * 1.7);
	vec3 pale = mix(COLOR.rgb, vec3(1.0), 0.45);
	ALBEDO = (COLOR.rgb * (cover * 0.8 + bright * 0.5) + pale * spark) * brightness * shown;
	ALPHA = clamp(cover * solid * shown, 0.0, 1.0);
}
