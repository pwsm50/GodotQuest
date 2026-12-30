shader_type spatial;
render_mode unshaded, blend_premul_alpha, cull_front, depth_draw_never, depth_test_disabled, shadows_disabled, fog_disabled;
// Kerafyrm's shadow at the feet of whoever wears his breastplate. A box over the ground; the shape is a picture of him from above, taken
// anew for every frame. The edge of the shadow frays into the colors of a prism.
#include "res://Shaders/prism.gdshaderinc"
#include "res://Shaders/ward_depth.gdshaderinc"
uniform sampler2D shape : hint_default_black, filter_linear, repeat_disable;
uniform float amount = 1.0;
uniform float dark = 0.62; // what the shadow takes from the light
uniform float fringe = 0.30; // light in the colored edge

varying mat4 into;
uniform vec3 feet;

// The picture has no smaller copies of itself, so softness is an average of what lies around.
float soft(vec2 uv, float wide) {
	float sum = texture(shape, uv).r;
	for (int i = 0; i < 16; i++) {
		float turn = float(i) * 2.39996, r = sqrt((float(i) + 0.7) / 16.0) * wide;
		sum += texture(shape, uv + vec2(cos(turn), sin(turn)) * r).r;
	}
	return sum / 17.0;
}

void vertex() { into = inverse(MODEL_MATRIX); }

void fragment() {
	float raw = texture(depth_tex, SCREEN_UV).r;
	vec4 there = INV_PROJECTION_MATRIX * vec4(SCREEN_UV * 2.0 - 1.0, raw, 1.0);
	vec3 at = (into * INV_VIEW_MATRIX * vec4(there.xyz / there.w, 1.0)).xyz; // -0.5 to 0.5 across the box, z away from the sun
	if (abs(at.x) > 0.5 || abs(at.z) > 0.5 || abs(at.y) > 0.5) discard;
	// Only on the ground: not on walls, and not on the legs of whoever stands there.
	vec3 place = (INV_VIEW_MATRIX * vec4(there.xyz / there.w, 1.0)).xyz;
	vec3 facing = cross(dFdy(place), dFdx(place));
	float lies = smoothstep(0.30, 0.55, abs(facing.y) / max(length(facing), 1e-9));
	vec2 off = place.xz - feet.xz;
	lies *= 1.0 - smoothstep(0.10, 0.16, place.y - feet.y) * (1.0 - smoothstep(0.35, 0.6, length(off)));
	vec2 uv = at.xz + 0.5;
	// Sharp at the feet, softer the farther it falls, as shadows are.
	float far = clamp(length(at.xz - vec2(0.0, -0.30)) * 1.6, 0.0, 1.0);
	float solid = smoothstep(0.08, 0.72, soft(uv, mix(0.002, 0.009, far)));
	float ends = smoothstep(0.5, 0.30, abs(at.y)) * amount * lies;
	// Light bends around the edge: red closest to it, blue farthest out, brighter and duller along the way.
	float near = soft(uv, 0.010), out_there = soft(uv, 0.021);
	vec3 color = mix(spectrum(at.x * 1.5 + at.z * 1.1 + out_there * 1.1 - TIME * 0.10), vec3(1.0), 0.08);
	float edge = clamp(near * 0.5 + out_there * 1.7, 0.0, 1.0) * (1.0 - solid);
	edge *= 0.35 + 0.65 * smoothstep(0.35, 0.65, noise(vec3(at.xz * 1.1, TIME * 0.04)));
	ALPHA = solid * dark * ends;
	ALBEDO = (color * edge * fringe + vec3(0.02, 0.01, 0.05) * solid * dark) * ends;
}
