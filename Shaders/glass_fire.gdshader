shader_type spatial;
render_mode unshaded, blend_premul_alpha, cull_back, depth_draw_never, shadows_disabled;
// A wall of colored glass that burns: clear enough to look through, with flames that climb it and go out unevenly at the top.
// EverQuest adds six painted frames to the picture, 50 ms each, forward and back. The shimmer keeps that beat.
uniform sampler3D noise_tex : repeat_enable, filter_linear;
uniform vec3 glass : source_color = vec3(0.10, 0.13, 0.85);
uniform vec3 flame : source_color = vec3(0.22, 0.30, 1.0);
uniform float painted_top = 0.66; // how far up the painting the wall reaches
uniform float rise = 3.2; // meters a second

varying vec3 world;
varying vec3 face;

void vertex() {
	world = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
	face = normalize((MODEL_MATRIX * vec4(NORMAL, 0.0)).xyz);
}

void fragment() {
	float h = clamp(-UV.y / painted_top, 0.0, 1.0);
	// Noise through space instead of over the wall, so the ring has no seam.
	vec3 slow = vec3(world.x, world.y * 0.35 - TIME * rise * 0.35, world.z);
	float sway = texture(noise_tex, slow * 0.022).r - 0.5;
	vec3 climb = vec3(world.x + sway * 5.0, world.y * 0.28 - TIME * rise * 0.6, world.z + sway * 5.0);
	float tongue = texture(noise_tex, climb * 0.05).r;
	float lick = texture(noise_tex, vec3(world.x + sway * 3.0, world.y * 0.4 - TIME * rise * 1.1, world.z) * 0.14).r;

	// Each stretch of the wall burns to its own height, which keeps changing.
	float height = 0.42 + 0.55 * smoothstep(0.25, 0.75, tongue) + (lick - 0.5) * 0.3;
	float body = 1.0 - smoothstep(height * 0.55, height, h);
	body *= 1.0 - smoothstep(0.8, 1.0, h);

	// Bright veins climb through the glass, and thin out with the height.
	float vein = smoothstep(0.10, 0.0, abs(tongue - 0.5 + (lick - 0.5) * 0.35));
	float heart = smoothstep(0.45, 0.85, tongue * 0.6 + lick * 0.4);
	float edge = body * (1.0 - body) * 4.0;
	float beat = 1.0 + 0.06 * sin(TIME * 20.9 + tongue * 9.0) + 0.05 * sin(TIME * 13.0 + sway * 20.0);
	float slant = pow(1.0 - abs(dot(normalize(world - CAMERA_POSITION_WORLD), face)), 3.0);

	float glow = (0.06 + 0.22 * vein + 0.16 * heart + 0.14 * edge) * beat + 0.12 * slant;
	glow += 0.16 * smoothstep(0.22, 0.0, h);
	float cover = body * (0.20 + 0.10 * slant);
	ALBEDO = glass * cover * 0.7 + mix(glass, flame, clamp(vein + heart, 0.0, 1.0)) * glow * body;
	ALPHA = cover;
}
