shader_type spatial;
render_mode unshaded, blend_add, cull_disabled, shadows_disabled, depth_draw_never;

uniform vec3 tint : source_color = vec3(.35, .7, 1.0);

float ring(float r, float at, float width) {
	return smoothstep(width, width * .4, abs(r - at));
}

float hash(vec2 p) {
	return fract(sin(dot(p, vec2(41.3, 289.1))) * 43758.5);
}

// One rune: strokes on a 3 by 5 grid, chosen by its number.
float rune(vec2 p, float id) {
	if (p.x < 0.0 || p.x > 1.0 || p.y < 0.0 || p.y > 1.0) return 0.0;
	vec2 cell = floor(p * vec2(3.0, 5.0));
	return step(.42, hash(cell + id * 7.0));
}

void fragment() {
	vec2 p = (UV - .5) * 2.0;
	float r = length(p);
	float turn = atan(p.y, p.x) / TAU + .5;
	float slot = turn * 18.0;
	vec2 inside = vec2((fract(slot) - .2) / .6, (r - .68) / .16);
	float glow = ring(r, .94, .03) + ring(r, .6, .025) + ring(r, .2, .02) + rune(inside, floor(slot) + 3.0);
	glow += .16 * smoothstep(.6, 0.0, r);
	ALBEDO = tint * glow * (.8 + .25 * sin(TIME * 1.6 + turn * TAU)) * step(r, 1.0);
}
