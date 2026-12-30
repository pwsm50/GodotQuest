shader_type canvas_item;
// The border of mythical items. Scripts/UI/MythicalBorder.cs sets it up. Distances are in the pixels of the interface.
render_mode blend_premul_alpha;

uniform vec2 size = vec2(300.0, 200.0);
uniform float beyond = 20.0;   // How far this reaches past the panel.
uniform float corner = 9.0;

const int SPARKS = 22;

varying vec2 px;

void vertex() { px = VERTEX; }

float hash(vec2 p) {
	vec3 q = fract(vec3(p.xyx) * 0.1031);
	q += dot(q, q.yzx + 33.33);
	return fract((q.x + q.y) * q.z);
}

// Violet most of the way round, with stretches of rose and ice blue.
vec3 tone(float at) {
	float wave = 0.5 + 0.5 * sin(TAU * at);
	vec3 c = mix(vec3(0.50, 0.16, 0.95), vec3(0.95, 0.38, 1.0), smoothstep(0.35, 1.0, wave));
	return mix(c, vec3(0.42, 0.72, 1.0), smoothstep(0.75, 1.0, 1.0 - wave) * 0.8);
}

// The place on the edge of a box, after so much of the way around it.
vec2 along(float way, vec2 box) {
	way = fract(way) * 2.0 * (box.x + box.y);
	if (way < box.x) return vec2(way, 0.0);
	way -= box.x;
	if (way < box.y) return vec2(box.x, way);
	way -= box.y;
	if (way < box.x) return vec2(box.x - way, box.y);
	return vec2(0.0, box.y - (way - box.x));
}

void fragment() {
	vec2 box = size - 2.0 * beyond, at = px - beyond;
	vec2 q = abs(at - box * 0.5) - box * 0.5 + corner;
	float off = length(max(q, 0.0)) + min(max(q.x, q.y), 0.0) - corner;
	vec4 sum = vec4(0.0);
	// The text inside stays clear.
	if (off > -beyond) {
		vec2 from = (at - box * 0.5) / box;
		float round = atan(from.y, from.x) / TAU;
		vec3 color = tone(round * 2.0 - TIME * 0.11);
		float line = 1.0 - smoothstep(0.9, 1.9, abs(off + 0.8));
		float run = pow(0.5 + 0.5 * sin(TAU * (round * 2.0 - TIME * 0.22)), 36.0);
		float glow = exp(-abs(off) * (off > 0.0 ? 0.32 : 0.55)) * (0.34 + 0.08 * sin(TIME * 1.7) + 0.55 * run);
		sum = vec4(color * glow, glow * 0.35);
		vec3 bright = color + run * 0.6;
		sum = vec4(mix(sum.rgb, bright, line), max(sum.a, line));

		for (int i = 0; i < SPARKS; i++) {
			float n = float(i), pace = 0.45 + 0.5 * hash(vec2(n, 3.0)), beat = TIME * pace + hash(vec2(n, 7.0));
			float turn = floor(beat), age = fract(beat);
			vec2 to = at - along(hash(vec2(n, turn + 11.0)), box) - (vec2(hash(vec2(n, turn + 23.0)), hash(vec2(n, turn + 37.0))) - 0.5) * 5.0;
			float reach = mix(7.0, 17.0, pow(hash(vec2(n, turn + 41.0)), 2.0));
			if (max(abs(to.x), abs(to.y)) > reach) continue;
			float flash = pow(sin(age * PI), 3.0);
			vec2 arm = abs(to);
			// Four thin rays and a bright middle.
			float star = max(0.0, 1.0 - arm.x / reach) * exp(-arm.y * 1.1) + max(0.0, 1.0 - arm.y / reach) * exp(-arm.x * 1.1);
			star = (star * star * 0.9 + exp(-dot(to, to) * 0.22)) * flash;
			sum.rgb += mix(vec3(1.0), tone(hash(vec2(n, turn))) + 0.25, 0.35) * star;
			sum.a = max(sum.a, min(star, 1.0) * 0.6);
		}
		// Nothing is cut off where this ends.
		sum *= 1.0 - smoothstep(beyond - 5.0, beyond, off);
	}
	COLOR = sum * COLOR.a;
}
