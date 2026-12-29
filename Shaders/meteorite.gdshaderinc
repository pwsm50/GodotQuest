// The smoldering meteorite in the Burning Woods and the scorched ground around it. The colors of the glow are those of lava.
#include "res://Shaders/molten.gdshaderinc"
uniform vec3 foot; // the middle of the rock where it meets the ground
uniform float wide = 23.0;
uniform float tall = 16.0;

// The three sides from which a point is painted, and how much of each.
vec3 sides(vec3 face) {
	vec3 w = pow(abs(face), vec3(5.0));
	return w / (w.x + w.y + w.z);
}

// One for each picture, because they are filtered differently.
float cloudy(vec3 at, vec3 w) {
	return texture(clouds, at.zy).r * w.x + texture(clouds, at.xz).r * w.y + texture(clouds, at.xy).r * w.z;
}

float broken(vec3 at, vec3 w) {
	return texture(plates, at.zy).r * w.x + texture(plates, at.xz).r * w.y + texture(plates, at.xy).r * w.z;
}

// The glow swells and sinks, not everywhere at the same time. 0 to 1.
float swell(float place) {
	return 0.5 + 0.32 * sin(TIME * 0.55 + place) + 0.18 * sin(TIME * 1.27 + 1.3 + place * 1.7);
}
