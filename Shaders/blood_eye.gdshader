shader_type spatial;
render_mode cull_disabled, specular_schlick_ggx;
// The painted eye above the portal: bloodshot, wet, lit from within, and never quite still.
#include "res://Shaders/blood.gdshaderinc"
uniform sampler2D paint : source_color, filter_linear_mipmap_anisotropic, repeat_enable;
uniform vec2 pupil = vec2(0.508, 0.42); // in the painting

void fragment() {
	vec2 at = fract(UV);
	// It looks about in small jumps.
	float when = TIME * 0.45;
	float a = floor(when), move = smoothstep(0.0, 0.10, fract(when));
	vec2 one = vec2(fract(sin(a * 12.9898) * 437.585), fract(sin(a * 78.233) * 437.585)) - 0.5;
	vec2 two = vec2(fract(sin((a + 1.0) * 12.9898) * 437.585), fract(sin((a + 1.0) * 78.233) * 437.585)) - 0.5;
	vec2 gaze = mix(one, two, move) * vec2(0.10, 0.05);
	vec2 q = at - pupil;
	float inside = 1.0 - smoothstep(0.22, 0.42, length(q));
	vec2 seen = at - gaze * inside;
	// The slit narrows with the heart.
	seen.x = pupil.x + (seen.x - pupil.x) * mix(1.0, 1.0 + 0.7 * beat, 1.0 - smoothstep(0.03, 0.16, length(seen - pupil)));
	vec3 c = textureGrad(paint, seen, dFdx(UV), dFdy(UV)).rgb;
	float iris = smoothstep(0.10, 0.30, c.r - max(c.g, c.b));
	float dark = 1.0 - smoothstep(0.02, 0.20, max(c.r, max(c.g, c.b)));
	// The white has filled with blood.
	float veins = noise(vec3(at * 0.9, 0.35 + TIME * 0.004));
	vec3 sore = mix(vec3(0.16, 0.012, 0.008), vec3(0.36, 0.10, 0.07), smoothstep(0.45, 0.68, veins)) * (0.35 + dot(c, vec3(0.5)));
	float white = (1.0 - iris) * (1.0 - dark);
	ALBEDO = mix(c * vec3(0.9, 0.25, 0.25), sore, white);
	EMISSION = vec3(1.0, 0.035, 0.012) * c.r * iris * (0.55 + 1.3 * beat) + sore * white * (0.10 + 0.12 * beat);
	ROUGHNESS = 0.18;
	SPECULAR = 0.6;
}
