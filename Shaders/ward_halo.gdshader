shader_type spatial;
render_mode unshaded, blend_add, cull_disabled, depth_draw_never, shadows_disabled, fog_disabled;
// The shine around the orb, always turned to the eye. A quad from -1 to 1; the orb covers the middle of it.
#include "res://Shaders/ward.gdshaderinc"
uniform vec3 color = vec3(0.30, 0.42, 1.0);
uniform float ball = 0.2; // how much of the quad the orb is
uniform float power = 1.0;

varying float seen;
varying vec2 at;

void vertex() {
	at = VERTEX.xy;
	vec3 middle = MODEL_MATRIX[3].xyz;
	float size = length(MODEL_MATRIX[0].xyz);
	seen = exp(-distance(middle, CAMERA_POSITION_WORLD) * zone_haze * 0.55);
	POSITION = PROJECTION_MATRIX * (VIEW_MATRIX * vec4(middle, 1.0) + vec4(VERTEX.xy * size, 0.0, 0.0));
}

void fragment() {
	float r = length(at);
	if (r > 1.0) discard;
	float out_way = max(r - ball, 0.0) / (1.0 - ball);
	float edge = (1.0 - out_way) * (1.0 - out_way);
	float shine = exp(-out_way * 9.0) * 0.26 + exp(-out_way * 3.2) * 0.085;
	// Long soft rays that come and go.
	vec2 way = at / max(r, 1e-4);
	float rays = smoothstep(0.42, 0.85, noise(vec3(way * 0.62, TIME * 0.013))) * smoothstep(0.3, 0.8, noise(vec3(way.yx * 1.7 + 0.4, TIME * 0.021)));
	shine += rays * exp(-out_way * 3.4) * 0.20;
	ALBEDO = color * shine * edge * seen * power * (0.72 + 0.5 * breath);
}
