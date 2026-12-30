// The old dragon magic of the Sleeper's Tomb: runes, threads of power and the slow breath they share. Used by the ward_*.gdshader files.
uniform sampler3D noise_tex : repeat_enable, filter_linear;
global uniform float zone_haze;
uniform float breath = 0.5; // 0 to 1, slow as somebody asleep. TombMagic.Breath

float noise(vec3 at) { return textureLod(noise_tex, at, 0.0).r; }

float chance(vec2 p) {
	vec3 q = fract(vec3(p.xyx) * 0.1031);
	q += dot(q, q.yzx + 33.33);
	return fract((q.x + q.y) * q.z);
}

// Bright lines where two slow clouds are equal.
float threads(vec3 at, float sharp) {
	float apart = noise(at) - noise(at * 0.83 + vec3(0.37, 0.61, 0.13));
	return pow(clamp(1.0 - abs(apart) * sharp, 0.0, 1.0), 3.0);
}

float stroke(vec2 p, vec2 a, vec2 b) {
	vec2 ab = b - a, ap = p - a;
	return length(ap - ab * clamp(dot(ap, ab) / max(dot(ab, ab), 1e-5), 0.0, 1.0));
}

// One letter of no known script, at uv from 0 to 1: how near the place is to its strokes, 1 on them.
float rune(vec2 uv, float which, float soft) {
	if (uv.x < 0.0 || uv.y < 0.0 || uv.x > 1.0 || uv.y > 1.0) return 0.0;
	vec2 p = (uv - 0.5) * vec2(1.0, 1.0) * 1.35;
	float near = stroke(p, vec2(0.0, -0.45), vec2(0.0, 0.45)) + (chance(vec2(which, 7.0)) < 0.35 ? 9.0 : 0.0);
	for (float i = 0.0; i < 4.0; i += 1.0) {
		vec2 a = vec2(floor(chance(vec2(which, i * 4.0 + 1.0)) * 3.0) - 1.0, floor(chance(vec2(which, i * 4.0 + 2.0)) * 4.0) - 1.5) * vec2(0.27, 0.3);
		vec2 b = vec2(floor(chance(vec2(which, i * 4.0 + 3.0)) * 3.0) - 1.0, floor(chance(vec2(which, i * 4.0 + 4.0)) * 4.0) - 1.5) * vec2(0.27, 0.3);
		if (distance(a, b) > 0.1) near = min(near, stroke(p, a, b));
	}
	return smoothstep(0.045 + soft, 0.03, near) + 0.35 * exp(-near * 14.0) * smoothstep(0.5, 0.4, max(abs(uv.x - 0.5), abs(uv.y - 0.5)));
}
