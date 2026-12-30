shader_type spatial;
render_mode unshaded, blend_mix, cull_disabled, depth_draw_never, depth_test_disabled, shadows_disabled, fog_disabled;

// The banks of fog at the edges of the old zones: one screen-wide sheet over all that is solid. Water adds them by itself.
uniform sampler2D depth_tex : hint_depth_texture, repeat_disable, filter_nearest;
uniform vec3 bank_color = vec3(0.5); // the zone's own fog, linear
#include "res://Shaders/banks.gdshaderinc"

void vertex() {
	POSITION = vec4(VERTEX.xy * 2.0, 1.0, 1.0);
}

void fragment() {
	float d = max(textureLod(depth_tex, SCREEN_UV, 0.0).r, 1e-6);
	vec4 v = INV_PROJECTION_MATRIX * vec4(SCREEN_UV * 2.0 - 1.0, d, 1.0);
	vec3 eye = INV_VIEW_MATRIX[3].xyz;
	vec3 ray = (INV_VIEW_MATRIX * vec4(v.xyz / v.w, 1.0)).xyz - eye;
	float grain = fract(52.9829189 * fract(dot(FRAGCOORD.xy, vec2(0.06711056, 0.00583715))));
	float left = past_banks(eye, normalize(ray), length(ray), mix(0.35, 0.65, grain));
	if (left > 0.996) discard;
	ALBEDO = bank_color;
	ALPHA = 1.0 - left;
}
