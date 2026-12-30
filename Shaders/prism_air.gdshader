shader_type spatial;
render_mode unshaded, blend_add, cull_disabled, depth_draw_never, shadows_disabled, fog_disabled;
// Sunlight in air full of ice crystals, behind whoever is prismatic: a soft glow around the body, slanting beams that fray into colors,
// and pieces of the ring that such air draws around the sun. A quad from -1 to 1 that always faces the eye.
#include "res://Shaders/prism.gdshaderinc"
#include "res://Shaders/ward_depth.gdshaderinc"
uniform float amount = 1.0;
uniform float power = 1.0;

varying vec2 at;
varying float seen;
varying vec3 place;

void vertex() {
	at = VERTEX.xy;
	vec3 middle = MODEL_MATRIX[3].xyz;
	float size = length(MODEL_MATRIX[0].xyz);
	seen = smoothstep(90.0, 45.0, distance(middle, CAMERA_POSITION_WORLD)) * amount;
	// A little behind them, so that it never lies over an arm or a leg.
	vec4 there = VIEW_MATRIX * vec4(middle, 1.0);
	there.xyz += (PROJECTION_MATRIX[3][3] > 0.5 ? vec3(0.0, 0.0, -1.0) : normalize(there.xyz)) * size * 0.55;
	there.xy += VERTEX.xy * size;
	place = there.xyz;
	POSITION = PROJECTION_MATRIX * there;
}

// Red lies on the inner side of the ring, blue on the outer.
vec3 ring(float r, float where) {
	vec3 off = (vec3(r) - where - vec3(-0.022, 0.0, 0.024)) / vec3(0.022, 0.026, 0.034);
	return exp(-off * off);
}

void fragment() {
	float r = length(at);
	if (r > 1.0) discard;
	float edge = 1.0 - smoothstep(0.55, 1.0, r);
	float cloud = noise(vec3(at * 0.16 + 0.2, TIME * 0.010));
	// Bright haze that hugs the body, which is taller than wide. Nearly white inside, it fades out through the colors.
	float away = length(at * vec2(1.55, 1.0));
	vec3 light;
	for (int i = 0; i < 3; i++) {
		float out_way = away * (1.0 + 0.10 * float(i)) + (cloud - 0.5) * 0.25;
		light[2 - i] = exp(-out_way * out_way * 5.5);
	}
	light *= vec3(0.72, 0.86, 1.0) * 0.20;
	// The beams all fall from the same side, as the sun's do, and fray into colors at their edges.
	vec2 sun = normalize(vec2(0.52, 0.85));
	float across = dot(at, vec2(sun.y, -sun.x)), along = dot(at, sun);
	vec3 beams;
	for (int i = 0; i < 3; i++) {
		float line = noise(vec3((across + float(i) * 0.014) * 0.85, 0.37, TIME * 0.010)) * 0.75 + noise(vec3((across + float(i) * 0.008) * 2.3, 0.71, TIME * 0.016)) * 0.25;
		beams[i] = smoothstep(0.46, 0.70, line);
	}
	light += beams * vec3(1.0, 0.97, 0.90) * (0.30 + 0.70 * smoothstep(-0.9, 0.7, along)) * exp(-across * across * 6.0) * edge * 0.13;
	// Only the two bright places of the ring at either side show, where sun dogs stand, and a breath of its arc above.
	float side = smoothstep(0.80, 1.0, abs(at.x) / max(r, 1e-3)), top = smoothstep(0.75, 1.0, at.y / max(r, 1e-3));
	float glint = 0.55 + 0.45 * sin(TIME * 0.5 + at.x * 2.0);
	light += ring(r, 0.74) * (side * side * 0.16 * glint + top * 0.045);
	// It thins out where it meets the ground, without a line.
	light *= smoothstep(0.0, 0.9, scene_distance(SCREEN_UV, INV_PROJECTION_MATRIX) - length(place));
	ALBEDO = light * seen * power * smoothstep(1.0, 0.80, r);
}
