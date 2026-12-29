shader_type spatial;
render_mode unshaded, blend_add, cull_disabled, depth_draw_never, depth_test_disabled, shadows_disabled, fog_disabled;

// Rays of the sun or the moon past whatever stands in front of the sky. Each pixel looks along the way to the sun on the
// screen and gathers the open sky it finds there. With the sun behind the camera or behind a cloud, nothing is drawn.
#include "res://Shaders/clouds.gdshaderinc"
global uniform float sky_time;

uniform sampler2D depth_tex : hint_depth_texture, repeat_disable, filter_nearest;
uniform sampler2D noise_tex : repeat_enable, filter_linear_mipmap;
uniform vec3 from_dir = vec3(0.0, 1.0, 0.0);
uniform vec3 tint : source_color = vec3(1.0, 0.9, 0.7);
uniform float strength = 0.0;
uniform float cover = 0.45;
uniform vec2 stretch = vec2(1.0);

const int STEPS = 32;

varying flat vec2 source;
varying flat float power;

void vertex() {
	vec4 clip = PROJECTION_MATRIX * vec4(mat3(VIEW_MATRIX) * from_dir, 0.0);
	source = clip.xy / max(clip.w, 0.0001) * 0.5 + 0.5;
	// How far the sun is outside the picture.
	float outside = length(max(abs(source - 0.5) - 0.5, vec2(0.0)));
	power = clip.w > 0.0 ? strength * (1.0 - smoothstep(0.05, 0.45, outside)) * smoothstep(-0.02, 0.06, from_dir.y) : 0.0;
	if (power > 0.0) power *= 1.0 - 0.6 * cloud_solid(cloud_at(noise_tex, from_dir, stretch, sky_time), cloud_edge(cover), from_dir.y);
	POSITION = power > 0.001 ? vec4(VERTEX.xy * 2.0, 0.5, 1.0) : vec4(2.0, 2.0, 0.5, 1.0);
}

void fragment() {
	vec2 shape = vec2(VIEWPORT_SIZE.x / VIEWPORT_SIZE.y, 1.0);
	vec2 way = source - SCREEN_UV;
	float apart = length(way * shape);
	float near = 1.0 - smoothstep(0.1, 1.0, apart);
	if (near <= 0.0) discard;
	// Every pixel starts a little elsewhere, or the steps would show as copies of the edges.
	float start = fract(52.9829189 * fract(dot(FRAGCOORD.xy, vec2(0.06711056, 0.00583715))));
	float light = 0.0;
	for (int i = 0; i < STEPS; i++) {
		float part = (float(i) + start) / float(STEPS);
		float open = step(textureLod(depth_tex, SCREEN_UV + way * part, 0.0).r, 0.0);
		// Sky near the sun gives the most.
		light += open * exp(-20.0 * pow(apart * (1.0 - part), 2.0)) * (0.35 + 0.65 * part);
	}
	light /= float(STEPS);
	// Lit air lies between the eye and far things only. Something close by has none before it, and the open sky is bright already.
	float here = textureLod(depth_tex, SCREEN_UV, 0.0).r;
	float air = 0.55;
	if (here > 0.0) {
		vec4 at = INV_PROJECTION_MATRIX * vec4(SCREEN_UV * 2.0 - 1.0, here, 1.0);
		air = 1.0 - exp(length(at.xyz / at.w) / -35.0);
	}
	// Where little of the way is open the light falls off faster, which sets the rays apart from the haze around them.
	light *= smoothstep(0.0, 0.42, light) * 2.1;
	ALBEDO = tint * light * near * near * power * air;
}
