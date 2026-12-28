shader_type spatial;
render_mode unshaded, blend_premul_alpha, cull_front, depth_test_disabled, depth_draw_never, shadows_disabled, fog_disabled;

// The light, smoke or spirit around an epic weapon, marched through a box: x runs from 0 to 1 along the weapon, y and z from -1
// to 1 across it. Back faces are drawn, so it still works with the camera inside. See docs/reference/epic-weapons.md.
#include "res://Shaders/fire.gdshaderinc"

const int VEIL = 0;   // tongues of light that stream along a blade
const int STRANDS = 1; // two threads that wind around it
const int ORB = 2;    // lightning on a ball, with a fire inside
const int RING = 3;   // a burning hoop around a shaft
const int SMOKE = 4;  // dark smoke with glowing veins, which rises
const int CHASE = 5;  // a light and a dark spirit that chase each other in a circle

uniform int style = 0;
uniform vec3 core = vec3(1.0);
uniform vec3 edge = vec3(0.5);
uniform float density = 3.0;
uniform float solid = 0.3; // how much it hides what is behind it: little for light, all for smoke
uniform float flow = 1.0;
uniform float twist = 2.0; // turns of the strands for each radius of length

varying flat vec3 eye;
varying flat float ratio; // length in radii
varying flat vec3 up;
varying flat float seed;
varying vec3 spot;

void vertex() {
	mat4 inside = inverse(MODEL_MATRIX);
	eye = (inside * vec4(CAMERA_POSITION_WORLD, 1.0)).xyz;
	ratio = length(MODEL_MATRIX[0].xyz) / length(MODEL_MATRIX[1].xyz);
	up = normalize(transpose(mat3(MODEL_MATRIX)) * vec3(0.0, 1.0, 0.0) / vec3(ratio, 1.0, 1.0));
	seed = float(style) * 0.17;
	spot = VERTEX;
}

float cloud(vec3 p) { return texture(noise_tex, p + seed).r - 0.5; }

float ridge(float n, float wide) { return smoothstep(wide, 0.0, abs(n)); }

// How thick it is at a point, how hot from edge (0) to core (1), and how much it hides.
vec3 look(vec3 q, float u) {
	float r = length(q.yz);
	// Gone before the sides of the box, or those would show as straight lines.
	float ends = smoothstep(0.0, 0.07, u) * smoothstep(1.0, 0.82, u) * smoothstep(1.0, 0.7, r);
	if (style == VEIL) {
		vec3 at = vec3(q.x - TIME * flow, q.yz) * 0.16 - up * TIME * 0.05;
		float lick = cloud(at) + 0.5 * cloud(at * 2.3 + 0.3);
		float d = 0.72 - r * (1.0 + 0.5 * u) + lick * 1.7;
		return vec3(max(d, 0.0) * ends, clamp(d * 1.1 - r * 0.4 + 0.1, 0.0, 1.0), solid);
	}
	if (style == STRANDS) {
		float taper = mix(0.62, 0.3, u);
		float turn = q.x * twist - TIME * flow;
		float wide = 0.24 + 0.3 * cloud(vec3(q.x * 0.12 - TIME * 0.3, 0.2, 0.7));
		vec2 way = vec2(cos(turn), sin(turn)) * taper;
		float one = smoothstep(wide, 0.0, length(q.yz - way)), two = smoothstep(wide, 0.0, length(q.yz + way));
		float torn = 0.55 + 1.5 * max(cloud(vec3(q.x * 0.3 - TIME * flow * 0.12, q.yz * 0.2)) + 0.2, 0.0);
		float haze = 0.07 * pow(max(1.0 - r, 0.0), 2.0) * torn * torn;
		return vec3((one * one + two * two) * torn * ends + haze * ends, (one * one + 0.02) / (one * one + two * two + 0.04), solid);
	}
	if (style == ORB) {
		vec3 v = vec3(q.x - ratio * 0.5, q.yz);
		float far = length(v);
		vec3 way = v / max(far, 0.001);
		float crackle = cloud(way * 0.2 + vec3(0.0, TIME * 0.11 * flow, TIME * 0.07));
		float arc = ridge(crackle, 0.035) * smoothstep(0.17, 0.0, abs(far - 0.8));
		float veil = 0.05 * smoothstep(0.95, 0.6, far) + 0.10 * smoothstep(0.12, 0.0, abs(far - 0.8));
		float fire = max(0.5 - length(v - up * dot(v, up) * 0.35) + cloud(v * 0.3 - up * TIME * 0.5 * flow) * 1.3, 0.0) * smoothstep(0.75, 0.4, far);
		return vec3(arc * 2.2 + veil + fire * twist, clamp(fire * twist * 4.0 / (arc * 2.2 + veil + 0.05), 0.0, 1.0), solid);
	}
	if (style == RING) {
		float around = atan(q.z, q.y);
		float lick = cloud(vec3(cos(around), sin(around), 0.0) * 0.45 + vec3(0.0, 0.0, TIME * 0.35 * flow)) + 0.5;
		float out_ = r - 0.5, flat_ = abs(q.x - ratio * 0.5);
		float tongue = 0.10 + 0.55 * lick * lick * 1.6;
		float d = smoothstep(-0.05, 0.03, out_) * max(1.0 - max(out_, 0.0) / tongue, 0.0) * smoothstep(0.20, 0.0, flat_ + out_ * 0.12);
		return vec3(d * 1.6, clamp(1.0 - out_ / (tongue * 0.6), 0.0, 1.0), solid);
	}
	if (style == SMOKE) {
		vec3 at = (q - up * TIME * 0.55 * flow) * 0.17;
		float n = cloud(at + 0.6 * cloud(at * 0.6 - TIME * 0.03)) + 0.4 * cloud(at * 2.6);
		float d = max(0.62 - r + n * 1.9, 0.0) * ends;
		float vein = ridge(cloud(at * 1.35 + 0.41), 0.07) * smoothstep(1.0, 0.25, r);
		return vec3(d * (1.0 + vein), vein, mix(solid, 0.25, vein));
	}
	// CHASE: each trails a tail that thins out behind it.
	vec3 v = vec3(q.x - ratio * 0.5, q.yz);
	float around = atan(v.z, v.y) / TAU - TIME * flow * 0.16;
	float ring_ = length(vec2(r - 0.62, v.x + 0.18 * sin((around + seed) * TAU * 2.0)));
	float torn = 1.0 + 1.6 * cloud(v * 0.35 + vec3(TIME * 0.12, 0.0, 0.0));
	float light = 1.0 - fract(around), dark = 1.0 - fract(around + 0.5);
	float a = smoothstep(0.24 - 0.2 * light, 0.0, ring_) * pow(1.0 - light, 1.3) * smoothstep(0.0, 0.05, light);
	float b = smoothstep(0.24 - 0.2 * dark, 0.0, ring_) * pow(1.0 - dark, 1.3) * smoothstep(0.0, 0.05, dark);
	return vec3((a + b) * torn, a / (a + b + 0.001), mix(1.0, solid, a / (a + b + 0.001)));
}

void fragment() {
	vec3 ray = spot - eye;
	vec3 inv = 1.0 / (ray + vec3(1e-6));
	vec3 t0 = (vec3(0.0, -1.0, -1.0) - eye) * inv, t1 = (vec3(1.0) - eye) * inv;
	vec3 lo = min(t0, t1), hi = max(t0, t1);
	float reach = length(VERTEX);
	float from = max(max(lo.x, max(lo.y, lo.z)), 0.0);
	float to = min(min(hi.x, min(hi.y, hi.z)), scene_distance(SCREEN_UV, INV_PROJECTION_MATRIX) / reach);
	if (to <= from) discard;

	int steps = int(mix(72.0, 6.0, smoothstep(1.0, 20.0, reach)));
	float dt = (to - from) / float(steps);
	float dl = dt * length(ray * vec3(ratio, 1.0, 1.0));
	vec3 glow = vec3(0.0);
	float clear = 1.0, hidden = 0.0;
	float t = from + dt * step_jitter(FRAGCOORD.xy);
	for (int i = 0; i < steps; i++, t += dt) {
		vec3 p = eye + ray * t;
		vec3 at = look(vec3(p.x * ratio, p.yz), p.x);
		if (at.x <= 0.001) continue;
		float stop = exp(-at.x * dl * density);
		glow += clear * (1.0 - stop) * mix(edge, core, at.y);
		hidden += clear * (1.0 - stop) * at.z;
		clear *= stop;
		if (clear < 0.03) break;
	}
	float haze = exp(-reach * zone_haze);
	ALBEDO = glow * brightness * haze;
	ALPHA = hidden;
}
