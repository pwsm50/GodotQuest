shader_type spatial;
render_mode cull_disabled, specular_schlick_ggx;
stencil_mode write, compare_always, 2; // glows by itself, so daylight_sheet.gdshader leaves it as it is
// The portal to the Plane of Fear: blood pours down before a black depth, and what is behind it presses faces and hands into it.
#include "res://Shaders/blood.gdshaderinc"
uniform float tall = 24.0; // meters

varying vec3 along; // the way across the portal, seen from its own side
varying vec3 out_of;

void vertex() {
	along = normalize((MODEL_MATRIX * vec4(TANGENT, 0.0)).xyz);
	out_of = normalize((MODEL_MATRIX * vec4(NORMAL, 0.0)).xyz);
}

float hash(vec2 p) {
	vec3 q = fract(vec3(p.xyx) * vec3(0.1031, 0.1030, 0.0973));
	q += dot(q, q.yzx + 33.33);
	return fract((q.x + q.y) * q.z);
}

float dome(vec2 p, vec2 at, vec2 size) {
	vec2 q = (p - at) / size;
	return sqrt(max(0.0, 1.0 - dot(q, q)));
}

float pit(vec2 p, vec2 at, vec2 size) {
	vec2 q = (p - at) / size;
	return 1.0 - smoothstep(0.35, 1.15, length(q));
}

// A screaming face about one unit tall, y down. x: how far it stands out, y: how hollow it is.
vec2 face(vec2 p, float open) {
	float jaw = 0.30 - 0.10 * smoothstep(0.05, 0.6, p.y);
	// It rises gently out of the blood around it, without an edge.
	vec2 r = (p - vec2(0.0, 0.04)) / vec2(jaw + 0.15, 0.74);
	float skull = smoothstep(1.0, 0.10, length(r));
	float brow = 0.16 * exp(-pow((p.y + 0.17 - abs(p.x) * 0.25) / 0.045, 2.0)) * smoothstep(0.30, 0.10, abs(p.x));
	float nose = 0.24 * exp(-pow(p.x / 0.038, 2.0)) * smoothstep(-0.16, 0.06, p.y) * smoothstep(0.11, 0.06, p.y);
	float cheek = 0.13 * exp(-(pow((abs(p.x) - 0.19) / 0.06, 2.0) + pow((p.y - 0.08) / 0.05, 2.0)));
	float eyes = pit(vec2(abs(p.x), p.y - abs(p.x) * 0.25), vec2(0.125, -0.10), vec2(0.082, 0.070));
	float mouth = pit(p, vec2(0.0, 0.20 + 0.10 * open), vec2(0.085 + 0.02 * open, 0.05 + 0.14 * open));
	float hollow = max(eyes, mouth) * smoothstep(0.1, 0.4, skull);
	return vec2(skull * 0.85 + (brow + nose + cheek) * smoothstep(0.2, 0.6, skull) - hollow * 0.45, hollow);
}

float finger(vec2 p, vec2 a, vec2 b, float r) {
	vec2 d = b - a;
	float h = clamp(dot(p - a, d) / dot(d, d), 0.0, 1.0);
	float l = length(p - a - d * h) / r;
	return sqrt(max(0.0, 1.0 - l * l)) * (0.75 + 0.25 * h);
}

// A hand with spread fingers, pressed against the blood from behind.
float hand(vec2 p) {
	float h = 0.75 * dome(p, vec2(0.0, 0.12), vec2(0.19, 0.22));
	h = max(h, finger(p, vec2(-0.12, 0.02), vec2(-0.25, -0.27), 0.048));
	h = max(h, finger(p, vec2(-0.04, -0.03), vec2(-0.09, -0.42), 0.050));
	h = max(h, finger(p, vec2(0.04, -0.03), vec2(0.07, -0.43), 0.050));
	h = max(h, finger(p, vec2(0.12, 0.02), vec2(0.22, -0.33), 0.046));
	h = max(h, finger(p, vec2(-0.14, 0.18), vec2(-0.36, 0.03), 0.055));
	return max(h, 0.6 * finger(p, vec2(0.0, 0.25), vec2(0.02, 0.75), 0.13));
}

// What presses through here now. x: how far, y: hollow.
vec2 pressing(vec2 p) {
	const vec2 CELL = vec2(5.4, 8.0);
	p.x += CELL.x * 0.5; // one column in the middle
	vec2 cell = floor(p / CELL);
	float own = hash(cell + 7.0);
	float clock = TIME / 9.0 + own * 11.0;
	float turn = floor(clock), now = fract(clock);
	float kind = hash(cell * 3.1 + turn * 1.7);
	if (kind > 0.62) return vec2(0.0);
	float rise = smoothstep(0.02, 0.36, now) * smoothstep(0.98, 0.70, now);
	vec2 q = fract(p / CELL) * CELL - CELL * 0.5;
	// Nothing is cut off where the next place begins.
	vec2 rest = CELL * 0.5 - abs(q);
	float room = smoothstep(0.0, 0.7, min(rest.x, rest.y));
	q.x -= (hash(cell + turn * 5.3) - 0.5) * 0.8;
	q.y -= (hash(cell + turn * 2.9 + 4.0) - 0.5) * 1.6 - (1.0 - rise) * 0.6;
	float lean = (hash(cell + turn * 9.1 + 2.0) - 0.5) * 0.5 + sin(TIME * 0.9 + own * 30.0) * 0.07;
	q = mat2(vec2(cos(lean), sin(lean)), vec2(-sin(lean), cos(lean))) * q;
	vec2 it = kind < 0.42 ? face(q / 5.6, smoothstep(0.2, 0.55, now)) : vec2(hand(q / 4.6), 0.0);
	return it * rise * room;
}

// The falling blood. x: how thick it is, y: the finer strands on it.
vec2 falling(vec2 p) {
	float t = TIME;
	float sway = noise(vec3(p.x * 0.05, p.y * 0.02 - t * 0.04, 0.3)) - 0.5;
	float x = p.x + sway * 1.6;
	float sheets = noise(vec3(x * 0.16, p.y * 0.020 - t * 0.085, t * 0.010));
	float ropes = noise(vec3(x * 0.42 + 0.4, p.y * 0.034 - t * 0.17, 0.7 + t * 0.013));
	float drops = noise(vec3(x * 1.05, p.y * 0.10 - t * 0.62, 0.2));
	return vec2(sheets * 0.62 + ropes * 0.38, ropes * 0.55 + drops * 0.45);
}

float relief(vec2 p, out float thick, out vec2 it) {
	vec2 f = falling(p);
	it = pressing(p + (f.y - 0.5) * vec2(0.10, 0.25));
	// Whatever pushes through spreads the blood thin over itself.
	thick = smoothstep(0.32, 0.62, f.x);
	return (thick * 0.30 + f.y * 0.22) * (1.0 - 0.55 * min(1.0, it.x)) + it.x * 1.9;
}

void fragment() {
	vec2 p = UV; // meters across, and down from the top
	float far = length(VERTEX);
	float thick, other;
	vec2 it, none;
	float d = 0.045 + far * 0.0012;
	float here = relief(p, thick, it);
	float across = relief(p + vec2(d, 0.0), other, none) - here;
	float down = relief(p + vec2(0.0, d), other, none) - here;

	// The depth behind, a little in from the surface, so it shifts with the viewer.
	vec3 look = (INV_VIEW_MATRIX * vec4(normalize(VERTEX), 0.0)).xyz;
	float into = max(0.25, abs(dot(look, out_of)));
	vec2 deep = p + vec2(dot(look, along), -look.y) / into * 5.0;
	float smoke = noise(vec3(deep * 0.030 + vec2(0.0, TIME * 0.006), TIME * 0.012));
	float heart = exp(-dot(deep - vec2(0.0, tall * 0.55), deep - vec2(0.0, tall * 0.55)) * 0.010);
	vec3 depth = vec3(0.32, 0.006, 0.004) * smoothstep(0.42, 0.75, smoke) * (0.10 + 1.1 * heart * (0.25 + beat));

	// Holes tear open between the sheets, and close again.
	float cover = clamp(smoothstep(0.10, 0.26, thick + it.x * 0.8), 0.0, 1.0);
	float rim = cover * (1.0 - cover) * 4.0;
	float thin = 1.0 - thick;

	vec3 side = normalize((VIEW_MATRIX * vec4(along, 0.0)).xyz);
	vec3 low = normalize((VIEW_MATRIX * vec4(0.0, -1.0, 0.0, 0.0)).xyz);
	vec3 up = normalize((VIEW_MATRIX * vec4(out_of, 0.0)).xyz) * (FRONT_FACING ? 1.0 : -1.0);
	NORMAL = normalize(up - (side * across + low * down * 0.8) / d * 0.62);

	// The zone is dim and lit from everywhere, so the shape of the blood gets a light of its own, from above and beside.
	vec3 shape = normalize(vec3(-across / d, down / d * 0.8, 1.6));
	float shade = max(0.0, dot(shape, normalize(vec3(0.45, 0.75, 0.42))));
	float under = max(0.0, dot(shape, normalize(vec3(-0.3, -0.8, 0.35))));
	float hollow = 1.0 - it.y;

	vec3 body = blood_color(clamp(thick * 0.9 + 0.15 - it.x * 0.35, 0.0, 1.0));
	ALBEDO = body * cover * hollow * hollow * 0.8;
	// Darkest under the arch.
	vec3 fresh = vec3(0.25, 0.0035, 0.0025) * mix(0.45, 1.0, smoothstep(0.0, tall * 0.55, p.y));
	float lit = shade * shade * shade * (0.42 + 1.0 * it.x) + thin * thin * 0.05 + rim * 0.05;
	// The heart behind it shines through from below.
	lit += beat * heart * (0.10 + 0.55 * under + 0.25 * thin);
	EMISSION = depth * (1.0 - cover) + fresh * lit * cover * hollow * hollow;
	ROUGHNESS = mix(0.95, 0.20, cover * hollow);
	SPECULAR = 0.5 * cover * hollow;
}
