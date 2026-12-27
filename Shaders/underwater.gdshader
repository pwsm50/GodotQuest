shader_type canvas_item;

// A very slight wobble and tint while the camera is under water.
uniform sampler2D screen_tex : hint_screen_texture, repeat_disable, filter_linear;
uniform float amount = 0.0;
uniform float lava = 0.0;
uniform vec3 tint : source_color = vec3(0.62, 0.88, 0.95);

void fragment() {
	vec2 wave = vec2(
		sin(SCREEN_UV.y * 17.0 + TIME * 1.3) + 0.5 * sin(SCREEN_UV.y * 31.0 - TIME * 1.9),
		cos(SCREEN_UV.x * 13.0 + TIME * 1.1) + 0.5 * cos(SCREEN_UV.x * 27.0 + TIME * 1.7));
	// Nothing moves at the borders, where there is no picture to pull in.
	vec2 inner = smoothstep(vec2(0.0), vec2(0.06), SCREEN_UV) * smoothstep(vec2(0.0), vec2(0.06), 1.0 - SCREEN_UV);
	vec3 seen = texture(screen_tex, SCREEN_UV + wave * 0.0022 * amount * inner).rgb;
	vec3 view = mix(seen, seen * tint, amount);
	if (lava > 0.0) {
		// Slow glowing swirls, with only a hint of the picture behind them.
		vec2 p = SCREEN_UV * vec2(5.0, 3.0);
		p += 0.7 * vec2(sin(p.y * 1.3 + TIME * 0.23), cos(p.x * 1.1 - TIME * 0.19));
		p += 0.5 * vec2(sin(p.y * 2.7 - TIME * 0.31), cos(p.x * 2.3 + TIME * 0.27));
		float heat = 0.5 + 0.5 * sin(p.x * 1.7 + p.y * 1.3 + TIME * 0.15);
		view = mix(view, mix(vec3(0.42, 0.05, 0.01), vec3(0.98, 0.36, 0.05), heat), 0.82 * lava);
	}
	COLOR = vec4(view, 1.0);
}
