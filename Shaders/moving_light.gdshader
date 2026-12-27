shader_type spatial;
render_mode unshaded, blend_add, cull_disabled, depth_draw_never, shadows_disabled;
// A picture EverQuest adds to whatever is behind it.
#include "res://Shaders/moving.gdshaderinc"
uniform float strength = 1.0;

void fragment() {
	ALBEDO = moving(UV).rgb * strength;
}
