shader_type spatial;
render_mode unshaded, blend_mix, cull_disabled, depth_draw_never, shadows_disabled;

// The thin bars below the names of creatures. They face the camera as the names do. Scripts/World/NameBars.cs sets them up.
#define PER_BAR instance
#include "res://Shaders/bar.gdshaderinc"

uniform float unit = 0.005;             // Meters to a unit of the bar.
instance uniform float below = 0.1;     // How far under the middle of the name the top of the bar is, in meters.

varying vec2 px;

void vertex() {
	px = vec2(VERTEX.x + 0.5, 0.5 - VERTEX.y) * (size + 6.0) - 3.0;
	VERTEX = vec3((px.x - size.x * 0.5) * unit, -below - px.y * unit, 0.0);
	MODELVIEW_MATRIX = VIEW_MATRIX * mat4(INV_VIEW_MATRIX[0], INV_VIEW_MATRIX[1], INV_VIEW_MATRIX[2], MODEL_MATRIX[3]);
}

void fragment() {
	vec4 paint = bar(px, max(length(vec2(dFdx(px.y), dFdy(px.y))), 0.001), TIME);
	ALBEDO = mix(pow((paint.rgb + 0.055) / 1.055, vec3(2.4)), paint.rgb / 12.92, lessThan(paint.rgb, vec3(0.04045)));
	ALPHA = paint.a;
}
