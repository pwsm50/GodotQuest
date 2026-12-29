// Shared by the blood of the portal to the Plane of Fear: the curtain, what it spills, and the eye above it.
uniform sampler3D noise_tex : repeat_enable, filter_linear;
uniform float beat = 0.0; // a slow heart, 0 to 1, the same one that drives the light
global uniform float zone_haze;

float noise(vec3 p) {
	return texture(noise_tex, p).r;
}

// Thin blood is bright and lets light through, thick blood is almost black.
vec3 blood_color(float thick) {
	return mix(vec3(0.19, 0.0025, 0.002), vec3(0.022, 0.0004, 0.0005), smoothstep(0.1, 0.95, thick));
}
