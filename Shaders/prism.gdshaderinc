// The light of the Sleeper, broken into its colors. Shared by the breastplate and by whoever it turns prismatic.
uniform sampler3D noise_tex : repeat_enable, filter_linear;

float noise(vec3 at) { return textureLod(noise_tex, at, 0.0).r; }

vec2 hash2(vec2 p) {
	vec3 q = fract(vec3(p.xyx) * vec3(0.1031, 0.1030, 0.0973));
	q += dot(q, q.yzx + 33.33);
	return fract((q.xx + q.yz) * q.zy);
}

// All the colors of a prism, once around for each whole number. No green as harsh as a screen's, and no dull stretch between two colors.
vec3 spectrum(float at) {
	vec3 c = 0.5 + 0.5 * cos(TAU * (at + vec3(0.0, 0.35, 0.65)));
	return c * c * vec3(1.05, 0.88, 1.15) + 0.02;
}

// Bright lines where two slow clouds are equal.
float threads(vec3 at, float sharp) {
	float apart = noise(at) - noise(at * 0.83 + vec3(0.37, 0.61, 0.13));
	return pow(clamp(1.0 - abs(apart) * sharp, 0.0, 1.0), 3.0);
}

float light_of(vec3 c) { return dot(c, vec3(0.3, 0.55, 0.15)); }
