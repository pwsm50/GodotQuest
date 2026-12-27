shader_type canvas_item;

// A very slight wobble and tint while the camera is under water.
uniform sampler2D screen_tex : hint_screen_texture, repeat_disable, filter_linear;
uniform float amount = 0.0;
uniform float lava = 0.0;
uniform vec3 tint : source_color = vec3(0.62, 0.88, 0.95);
// Sludge: dark clouds of it while under, and what runs off the view for a moment afterwards.
uniform sampler2D clouds : repeat_enable, filter_linear_mipmap;
uniform float muck = 0.0;
uniform float drip = 0.0;
uniform vec3 muck_dark = vec3(0.05, 0.05, 0.01);
uniform vec3 muck_light = vec3(0.3, 0.3, 0.1);

void fragment() {
	vec2 wave = vec2(
		sin(SCREEN_UV.y * 17.0 + TIME * 1.3) + 0.5 * sin(SCREEN_UV.y * 31.0 - TIME * 1.9),
		cos(SCREEN_UV.x * 13.0 + TIME * 1.1) + 0.5 * cos(SCREEN_UV.x * 27.0 + TIME * 1.7));
	// Nothing moves at the borders, where there is no picture to pull in.
	vec2 inner = smoothstep(vec2(0.0), vec2(0.06), SCREEN_UV) * smoothstep(vec2(0.0), vec2(0.06), 1.0 - SCREEN_UV);
	vec3 seen = texture(screen_tex, SCREEN_UV + wave * 0.0022 * amount * inner).rgb;
	vec3 view = mix(seen, seen * tint, amount);
	if (lava > 0.0) {
		// Slow glowing swirls, with what is close by showing through.
		vec2 p = SCREEN_UV * vec2(5.0, 3.0);
		p += 0.7 * vec2(sin(p.y * 1.3 + TIME * 0.23), cos(p.x * 1.1 - TIME * 0.19));
		p += 0.5 * vec2(sin(p.y * 2.7 - TIME * 0.31), cos(p.x * 2.3 + TIME * 0.27));
		float heat = 0.5 + 0.5 * sin(p.x * 1.7 + p.y * 1.3 + TIME * 0.15);
		view = mix(view, mix(vec3(0.42, 0.05, 0.01), vec3(0.98, 0.36, 0.05), heat), 0.12 * lava);
	}
	if (muck > 0.0) {
		vec2 p = SCREEN_UV * vec2(0.55, 0.26);
		float slow = texture(clouds, p + vec2(0.006, -0.004) * TIME).r;
		float cloud = texture(clouds, p * 1.9 + slow * 0.35 - vec2(0.004, 0.007) * TIME).r;
		// Thinner in the middle, where one looks for the character.
		float around = smoothstep(0.10, 0.75, length((SCREEN_UV - 0.5) * vec2(1.5, 1.1)));
		view = mix(view, mix(muck_dark, muck_light, slow * 0.6), smoothstep(0.42, 0.78, cloud) * mix(0.05, 0.60, around) * muck);
	}
	if (drip > 0.0) {
		float run = texture(clouds, vec2(SCREEN_UV.x * 1.15, SCREEN_UV.y * 0.20 + drip * 0.16)).r * 0.75 + texture(clouds, SCREEN_UV * vec2(1.6, 0.5) + vec2(0.3, drip * 0.25)).r * 0.25;
		float line = mix(0.70, 0.50, drip);
		float stuck = smoothstep(line, line + 0.05, run);
		float rim = stuck * (1.0 - smoothstep(line + 0.03, line + 0.10, run));
		view = mix(view, mix(muck_dark * 0.8, muck_light * 0.7, rim * 0.45 + smoothstep(0.62, 0.7, run) * 0.25), stuck * mix(0.93, 0.75, rim));
	}
	COLOR = vec4(view, 1.0);
}
