shader_type spatial;
render_mode unshaded, blend_add, cull_disabled, depth_draw_never, shadows_disabled, fog_disabled;
// The shell of warding magic over the Sleeper. It only adds light, so he can be seen through it from every side. Each half of it, the
// near and the far one, is drawn on its own.
#include "res://Shaders/ward.gdshaderinc"
#include "res://Shaders/ward_depth.gdshaderinc"
uniform vec3 reach = vec3(20.0, 18.0, 20.0); // half its size
uniform vec3 color = vec3(0.26, 0.42, 1.0);
uniform vec3 other = vec3(0.62, 0.36, 1.0);
uniform float power = 1.0; // the wards that still stand
uniform float broken = 0.0; // 0 whole, 1 gone

varying vec3 on; // on a ball of radius 1
varying vec3 out_way;

void vertex() {
	on = VERTEX / reach;
	// It swells a little as it breathes, and flies apart when it breaks.
	VERTEX *= 1.0 + 0.006 * breath + broken * 0.10;
	out_way = normalize(on / reach);
}

float ring(vec3 at, float height, float size, float turn, float salt) {
	float angle = (atan(at.z, at.x) / TAU + 0.5) + TIME * turn;
	float wide = sqrt(max(1.0 - height * height, 0.0));
	float count = floor(TAU * wide / (size * 1.15));
	float row = (at.y - height) / size + 0.5;
	float cell = fract(angle) * count;
	float letter = rune(vec2(fract(cell), row), floor(cell) + salt, 0.05);
	float line = exp(-pow((abs(row - 0.5) - 0.78) * 14.0, 2.0)) * 0.35;
	float awake = 0.25 + 0.75 * smoothstep(0.38, 0.66, noise(vec3(floor(cell) * 0.13, salt, TIME * 0.025)));
	return letter * awake + line;
}

void fragment() {
	vec3 ray = normalize((INV_VIEW_MATRIX * vec4(VERTEX, 0.0)).xyz);
	vec3 face = normalize((MODEL_MATRIX * vec4(out_way, 0.0)).xyz);
	float square = abs(dot(ray, face)), slant = 1.0 - square;
	float away = length(VERTEX);

	vec3 drift = vec3(0.004, -0.009, 0.003) * TIME;
	float fold = noise(on * 0.33 + drift) - 0.5;
	vec3 at = on * 0.55 + fold * 0.45 + drift;
	float veil = smoothstep(0.35, 0.8, noise(at));
	float current = threads(at * 0.8 + 0.3, 15.0);
	float fine = threads(on * 1.5 + fold * 0.6 - drift * 2.0, 20.0) * veil;
	// Rainbows of a soap skin, very faint.
	vec3 skin = 0.5 + 0.5 * cos(TAU * (vec3(0.0, 0.33, 0.67) + slant * 1.1 + fold * 1.4 + TIME * 0.01));
	vec3 tint = mix(color, other, smoothstep(0.42, 0.78, noise(on * 0.21 - drift)) * 0.8);

	float rim = pow(slant, 3.4) * 0.70 + pow(slant, 10.0) * 0.55;
	vec3 light = tint * (0.030 + 0.055 * veil + 0.24 * current + 0.13 * fine) + tint * rim * (0.75 + 0.5 * breath) + skin * tint * (0.02 + 0.12 * slant * slant);
	float runes = ring(on, 0.20, 0.095, 0.0016, 11.0) + ring(on, 0.52, 0.080, -0.0022, 47.0) + ring(on, 0.79, 0.062, 0.0030, 83.0);
	light += mix(tint, vec3(0.75, 0.88, 1.0), 0.45) * runes * (0.26 + 0.26 * breath);
	// It glows where it meets floor and pillars.
	float gap = scene_distance(SCREEN_UV, INV_PROJECTION_MATRIX) - away;
	light += mix(tint, vec3(0.8, 0.9, 1.0), 0.35) * exp(-max(gap, 0.0) * 1.3) * 0.5;
	// The far half shines through the near one, but weaker.
	light *= FRONT_FACING ? 1.0 : 0.6;
	// Whoever stands right before it must not be blinded.
	light *= mix(0.35, 1.0, smoothstep(0.3, 5.0, away));

	light *= power;
	if (broken > 0.0) {
		float when = noise(on * 0.9) * 0.55 + noise(on * 0.31 + 0.5) * 0.45 + (1.0 - on.y) * 0.12;
		float left = when - broken * 1.25 + 0.1;
		if (left < 0.0) discard;
		light += mix(color, vec3(1.0), 0.6) * (exp(-left * 26.0) * 2.4 + (1.0 - broken) * smoothstep(0.0, 0.05, broken) * 0.5);
		light *= 1.0 - broken * broken;
	}
	ALBEDO = light * exp(-away * zone_haze * 0.5);
}
