shader_type spatial;
render_mode unshaded, cull_disabled, depth_draw_never, shadows_disabled;

// Spray: soft round drops facing the camera, gone once they fall back into the water.
uniform float surface = -100000.0;
global uniform vec3 zone_light;
uniform float opacity = 0.7;
uniform float own_light = 0.0;
uniform vec3 color = vec3(0.86, 0.94, 1.0);
varying float height;

void vertex() {
	float s = length(MODEL_MATRIX[0].xyz);
	height = MODEL_MATRIX[3].y;
	MODELVIEW_MATRIX = VIEW_MATRIX * mat4(INV_VIEW_MATRIX[0] * s, INV_VIEW_MATRIX[1] * s, INV_VIEW_MATRIX[2] * s, MODEL_MATRIX[3]);
}

void fragment() {
	float r = length(UV * 2.0 - 1.0);
	ALBEDO = color * mix(zone_light, vec3(1.0), own_light);
	ALPHA = smoothstep(1.0, 0.25, r) * opacity * COLOR.a * smoothstep(surface - 0.03, surface + 0.02, height);
}
