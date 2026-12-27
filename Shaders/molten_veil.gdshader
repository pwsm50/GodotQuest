shader_type spatial;
render_mode cull_disabled, specular_schlick_ggx, depth_draw_never;
// The same lava, thin enough to see a character in it on the select screen.
#include "res://Shaders/molten.gdshaderinc"
uniform float veil = 1.0;

void fragment() {
	vec2 slope;
	melt(CAMERA_POSITION_WORLD, ALBEDO, EMISSION, ROUGHNESS, slope);
	if (slope != vec2(0.0)) {
		vec3 up = normalize(vec3(-slope.x, 1.0, -slope.y));
		NORMAL = normalize((VIEW_MATRIX * vec4(up, 0.0)).xyz);
	}
	SPECULAR = 0.3;
	ALPHA = veil;
}
