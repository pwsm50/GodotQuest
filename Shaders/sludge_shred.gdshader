shader_type spatial;
render_mode cull_disabled, depth_draw_never, shadows_disabled, unshaded;
#include "res://Shaders/sludge.gdshaderinc"

// Shreds of filth hanging in the sludge around a diver. Each turns to the camera and has its own ragged shape.
varying flat vec2 own;

void vertex() {
	float size = length(MODEL_MATRIX[0].xyz);
	own = fract(vec2(INSTANCE_CUSTOM.y, float(INSTANCE_ID) * 0.618));
	float turn = own.y * TAU + TIME * 0.15;
	VERTEX.xy = mat2(vec2(cos(turn), sin(turn)), vec2(-sin(turn), cos(turn))) * VERTEX.xy;
	MODELVIEW_MATRIX = VIEW_MATRIX * mat4(INV_VIEW_MATRIX[0] * size, INV_VIEW_MATRIX[1] * size, INV_VIEW_MATRIX[2] * size, MODEL_MATRIX[3]);
}

void fragment() {
	float shape = texture(clouds, UV * 0.22 + own).r;
	float r = length(UV * 2.0 - 1.0);
	ALBEDO = mix(clot * 0.8, scum * 0.7, smoothstep(0.45, 0.6, own.x + shape - 0.5)) * zone_light;
	// Nothing sits right on the lens.
	ALPHA = smoothstep(0.50, 0.58, shape + 0.28 * (1.0 - r)) * smoothstep(1.0, 0.7, r) * COLOR.a * smoothstep(0.5, 1.6, length(VERTEX)) * 0.85;
}
