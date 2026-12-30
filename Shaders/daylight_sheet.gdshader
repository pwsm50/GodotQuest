shader_type spatial;
render_mode unshaded, blend_mul, cull_disabled, depth_draw_never, depth_test_disabled, shadows_disabled, fog_disabled;
stencil_mode read, compare_not_equal, 2; // not on what glows by itself, such as lava

// Takes the daylight away where none comes in: one sheet over the picture, drawn after all that is solid and before all that is
// see-through, so flames, names and spells keep their own light. docs/reference/daylight.md
uniform sampler2D depth_tex : hint_depth_texture, repeat_disable, filter_nearest;
#include "res://Shaders/inside.gdshaderinc"

void vertex() {
	POSITION = vec4(VERTEX.xy * 2.0, 1.0, 1.0);
}

void fragment() {
	vec3 left = inside_light(SCREEN_UV, 1.0 / VIEWPORT_SIZE, INV_PROJECTION_MATRIX, INV_VIEW_MATRIX);
	if (min(left.r, min(left.g, left.b)) > 0.996 && max(left.r, max(left.g, left.b)) < 1.004) discard;
	ALBEDO = left;
}
