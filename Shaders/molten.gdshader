shader_type spatial;
render_mode cull_disabled, specular_schlick_ggx;
stencil_mode write, compare_always, 2; // glows by itself, so daylight_sheet.gdshader leaves it as it is
#include "res://Shaders/molten.gdshaderinc"

void fragment() {
	vec2 slope;
	melt(CAMERA_POSITION_WORLD, ALBEDO, EMISSION, ROUGHNESS, slope);
	if (slope != vec2(0.0)) {
		vec3 up = normalize(vec3(-slope.x, 1.0, -slope.y));
		NORMAL = normalize((VIEW_MATRIX * vec4(up, 0.0)).xyz);
	}
	SPECULAR = 0.3;
}
