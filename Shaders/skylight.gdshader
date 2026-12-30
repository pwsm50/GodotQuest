shader_type spatial;
render_mode unshaded, cull_disabled, shadows_disabled, fog_disabled;
// The bright opening itself.
#include "res://Shaders/skylight.gdshaderinc"

varying vec3 spot;

void vertex() {
	spot = VERTEX;
}

void fragment() {
	vec2 at = abs(spot.xz) / wide;
	float rim = max(at.x, at.y);
	// Thin cloud drifts over it.
	float cloud = texture(noise_tex, vec3(spot.x * 0.05 + TIME * 0.006, TIME * 0.004, spot.z * 0.05 + phase)).r;
	vec3 sky = mix(vec3(0.42, 0.63, 0.95), vec3(1.0, 1.12, 1.25), smoothstep(0.25, 0.75, cloud));
	ALBEDO = sky * mix(1.0, 0.55, smoothstep(0.75, 1.0, rim)) * passing();
}
