// The light that falls through the skylights of the Hole. Places are in meters from the middle of the opening.
#include "res://Shaders/fire.gdshaderinc"
uniform sampler2D falls : repeat_disable, filter_nearest; // how far the light falls, over the beam
uniform float wide = 4.0; // half a side of the opening
uniform float deep = 45.0;
uniform float spread = 0.05;
uniform float phase = 0.0;

const vec3 SKY = vec3(0.50, 0.72, 1.0);

// Clouds pass over it. The same as Skylight.Passing.
float passing() {
	return 0.92 + 0.08 * sin(TIME * 0.21 + phase) * sin(TIME * 0.083 + phase * 1.7);
}

// Where a place lies in the beam: -1 to 1 on both sides.
vec2 within(vec3 p) {
	return p.xz / (wide - p.y * spread);
}

// How much light comes by there. Square under the opening, and rounder and softer the farther it falls.
float beam(vec3 p) {
	vec2 at = abs(within(p));
	float down = clamp(-p.y / 40.0, 0.0, 1.0);
	float square = max(at.x, at.y), circle = length(at);
	float off = mix(square, circle, 0.25 + 0.6 * down);
	return 1.0 - smoothstep(mix(0.72, 0.25, sqrt(down)), 1.0, off);
}

float reaches(vec3 p) {
	return smoothstep(-0.05, 0.25, textureLod(falls, within(p) * 0.5 + 0.5, 0.0).r + p.y);
}
