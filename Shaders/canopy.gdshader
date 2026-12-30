shader_type spatial;
render_mode unshaded, blend_mix, cull_disabled, depth_draw_never, depth_test_disabled, shadows_disabled, fog_disabled;

// The dark air among the crowns of giant trees: one screen-wide sheet, drawn before all that is see-through.
uniform sampler2D depth_tex : hint_depth_texture, repeat_disable, filter_nearest;
uniform sampler2D ground_tex : repeat_disable, filter_linear;
uniform sampler2D crown_noise : repeat_enable, filter_linear_mipmap;
uniform vec2 ground_from;
uniform vec2 ground_size = vec2(1.0);
uniform float ground_low = 0.0;
uniform float begins = 45.0;
uniform float closed = 85.0;
uniform vec3 haze_color = vec3(0.1); // the zone's own fog, linear
uniform vec3 dark_color = vec3(0.1); // the same, grayer, and never as good as black by day
uniform float haze = 0.003;
uniform float share = 1.0; // less near the edge of a forest
#include "res://Shaders/canopy.gdshaderinc"

void vertex() {
	POSITION = vec4(VERTEX.xy * 2.0, 1.0, 1.0);
}

void fragment() {
	float d = max(textureLod(depth_tex, SCREEN_UV, 0.0).r, 1e-6);
	vec4 v = INV_PROJECTION_MATRIX * vec4(SCREEN_UV * 2.0 - 1.0, d, 1.0);
	vec3 eye = INV_VIEW_MATRIX[3].xyz;
	vec3 ray = (INV_VIEW_MATRIX * vec4(v.xyz / v.w, 1.0)).xyz - eye;
	float reach = length(ray);
	vec4 air = crown_air(eye, normalize(ray), reach);
	if (air.a == 0.0) discard;
	ALBEDO = max(air.rgb + (fract(52.9829189 * fract(dot(FRAGCOORD.xy, vec2(0.06711056, 0.00583715)))) - 0.5) / 700.0, 0.0);
	ALPHA = air.a;
}
