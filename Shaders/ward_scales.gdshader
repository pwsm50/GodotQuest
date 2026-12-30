shader_type spatial;
render_mode diffuse_lambert, specular_schlick_ggx, cull_disabled;
stencil_mode write, compare_always, 2; // glows by itself, so daylight_sheet.gdshader leaves it as it is
// The Sleeper: EverQuest's own scales, whole, with colors that wander as one walks around him, power that runs along the painted
// lightning, and light from within that swells as he breathes.
#include "res://Shaders/ward.gdshaderinc"
uniform sampler2D painted : source_color, repeat_enable, filter_linear_mipmap_anisotropic;
uniform float wing = 0.0; // 1 for the skin between the bones of the wings
uniform float plain = 0.0; // 1 for horns, claws and mouth, which keep their own colors
uniform float awake = 0.0;

varying vec3 spot;

void vertex() { spot = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz; }

void fragment() {
	vec3 own = texture(painted, UV).rgb;
	float high = max(own.r, max(own.g, own.b)), low = min(own.r, min(own.g, own.b));
	float white = smoothstep(0.45, 0.95, low), blue = clamp(high - own.r, 0.0, 1.0);
	vec3 face = normalize(FRONT_FACING ? NORMAL : -NORMAL);
	float square = clamp(dot(face, normalize(VIEW)), 0.0, 1.0), slant = 1.0 - square;
	// The place on him moves with him: the noise is large enough that one does not see it slide.
	float drift = noise(spot * 0.045 + vec3(0.0, TIME * 0.012, 0.0));
	// Sea green, blue, violet, rose and back the same way, so no two neighbors mix to gray.
	float hue = slant * 0.55 + noise(spot * 0.022 + 0.3) * 1.5 + spot.y * 0.04 + TIME * 0.03;
	float at = (0.5 - 0.5 * cos(TAU * hue)) * 3.0;
	vec3 pearl = mix(vec3(0.08, 0.80, 0.78), vec3(0.10, 0.38, 1.0), smoothstep(0.0, 1.1, at));
	pearl = mix(pearl, vec3(0.45, 0.24, 1.0), smoothstep(0.9, 2.1, at));
	pearl = mix(pearl, vec3(0.95, 0.42, 0.85), smoothstep(2.0, 3.0, at) * (0.35 + 0.65 * slant));
	float alive = 0.45 + 0.55 * breath + awake * 0.7;
	vec3 glow;
	if (wing > 0.5) {
		// Thin skin with light behind it, darker toward the lines of the painting.
		vec3 violet = mix(vec3(0.035, 0.05, 0.20), vec3(0.12, 0.06, 0.30), smoothstep(0.3, 0.7, drift));
		ALBEDO = violet * 0.8 + own * vec3(0.22, 0.28, 0.45);
		BACKLIGHT = vec3(0.25, 0.28, 0.75);
		float vein = threads(vec3(UV * 0.9, 0.4), 16.0);
		glow = violet * (0.25 + 0.9 * alive * smoothstep(0.35, 0.75, noise(spot * 0.07 - vec3(0.0, TIME * 0.02, 0.0))));
		glow += vec3(0.42, 0.55, 1.0) * (vein * 0.20 + high * 0.07) * alive + pearl * slant * slant * 0.16;
	} else if (plain > 0.5) {
		ALBEDO = own * 0.95 + 0.02;
		glow = own * 0.05 + pearl * pow(slant, 3.0) * 0.16;
	} else {
		ALBEDO = own * mix(vec3(0.62), pearl * 1.1 + 0.12, 0.55) + pearl * 0.035;
		// The painted lightning lights up in stretches that travel over the body.
		float run = smoothstep(0.42, 0.72, noise(spot * 0.085 + vec3(0.02, -0.05, 0.03) * TIME * (1.0 + 2.0 * awake)));
		glow = mix(vec3(0.45, 0.75, 1.0), pearl, 0.3) * white * (0.05 + 0.95 * run) * alive;
		glow += vec3(0.10, 0.28, 0.85) * blue * (0.10 + 0.45 * alive * smoothstep(0.35, 0.7, drift));
		glow += pearl * (pow(slant, 2.4) * 0.30 + 0.03);
	}
	EMISSION = glow;
	METALLIC = 0.0;
	ROUGHNESS = mix(0.38, 0.65, max(wing, plain));
	SPECULAR = 0.6;
	NORMAL = face;
}
