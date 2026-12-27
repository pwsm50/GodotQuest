shader_type spatial;
render_mode unshaded, blend_mix, cull_disabled, shadows_disabled, depth_draw_never;
// The light that something unseen leaves behind as it runs ahead: thin strands that weave around each other close to the
// ground, and motes that rise from them. Waves of it run from the player to the creature.

uniform float clock = 0.0;
uniform float progress = 0.0;  // how far along the way the player is, metres
uniform float finish = 100.0;
uniform float strength = 1.0;
uniform float speed = 10.0;
uniform float gap = 38.0;      // metres from one wave to the next

varying float along;
varying float side;
varying float kind;
varying float away;

// 1 at the head of a wave, falling off behind it.
float wave(float d) {
	float behind = mod(clock * speed - d, gap);
	return max(exp(-behind * .14) * smoothstep(gap, gap - 6.0, behind), smoothstep(gap - 5.0, gap, behind));
}

float hash(vec2 p) {
	vec3 q = fract(vec3(p.xyx) * .1031);
	q += dot(q, q.yzx + 33.33);
	return fract((q.x + q.y) * q.z);
}

float cloud(vec2 p) {
	vec2 i = floor(p), f = fract(p);
	f = f * f * (3.0 - 2.0 * f);
	return mix(mix(hash(i), hash(i + vec2(1.0, 0.0)), f.x), mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0)), f.x), f.y);
}

void vertex() {
	along = UV.y;
	side = UV.x;
	kind = UV2.x;
	vec3 center = VERTEX;
	vec3 forward = normalize(NORMAL);
	vec3 flat_side = normalize(vec3(-forward.z, 0.0, forward.x) + vec3(1e-5));
	float lead = wave(along);
	vec3 eye = (inverse(MODEL_MATRIX) * vec4(CAMERA_POSITION_WORLD, 1.0)).xyz;
	away = distance(eye, center);
	if (kind < 9.5) {
		float turn = kind * 2.0944;
		float sway = sin(along * .75 - clock * 2.1 + turn) * .24 + sin(along * .31 + clock * .9 + turn * 2.0) * .22 + sin(along * 1.9 - clock * 3.1 + turn * 3.0) * .05;
		float lift = .16 + .10 * sin(along * .9 - clock * 2.6 + turn * 1.7) + .05 * sin(along * 2.3 + clock * 1.7);
		if (kind < .5) { sway *= .45; lift *= .8; }
		// Where the wave passes it lifts off, as if a small body moved there.
		center += flat_side * sway * (1.0 - .35 * lead) + vec3(0.0, max(.05, lift) + lead * .22, 0.0);
		vec3 across = normalize(cross(forward, eye - center) + vec3(1e-5));
		float width = UV2.y * (.8 + .4 * sin(along * .57 + clock * 1.3 + turn)) * (1.0 + .7 * lead);
		center += across * side * width * (1.0 + away * .010);
	} else {
		float seed = kind - 10.0;
		float life = fract(clock * (.22 + .2 * fract(seed * 7.31)) + seed * 13.7);
		center += flat_side * sin(seed * 91.0 + clock * .8) * .55 + vec3(0.0, .08 + life * (.5 + fract(seed * 3.7)), 0.0);
		vec3 look = normalize(eye - center);
		vec3 right = normalize(cross(vec3(0.0, 1.0, 0.0), look));
		vec3 up = cross(look, right);
		float size = (.014 + .022 * fract(seed * 5.3)) * (1.0 + away * .02);
		center += (right * side + up * UV2.y) * size;
		COLOR.r = UV2.y;
		COLOR.a = sin(life * PI) * (.25 + .75 * lead);
	}
	VERTEX = center;
	NORMAL = vec3(0.0, 1.0, 0.0);
}

void fragment() {
	float lead = wave(along);
	float shown = smoothstep(progress + .8, progress + 3.5, along) * smoothstep(finish, finish - 1.5, along) * (1.0 - smoothstep(130.0, 200.0, away));
	float body;
	if (kind < 9.5) {
		float edge = 1.0 - side * side;
		// Torn along its length and drifting, so it reads as breath in cold air and not as a ribbon.
		float drift = clock * 1.5;
		if (kind < .5) {
			float bend = cloud(vec2(along * .9 - drift, 3.0)) - .5;
			float veil = cloud(vec2(along * 1.3 - drift * 1.6, side * 1.6 + bend * 3.0 + 9.0)) * .6
				+ cloud(vec2(along * 3.1 - drift * 2.6, side * 4.2 + bend * 6.0)) * .4;
			body = edge * edge * smoothstep(.34, .85, veil) * (.26 + .30 * lead);
		} else {
			float torn = cloud(vec2(along * .8 - drift * 1.3, kind * 7.0)) * .65 + cloud(vec2(along * 2.7 - drift * 2.0, kind * 13.0)) * .35;
			body = pow(edge, 2.2) * smoothstep(.22, .75, torn) * (.42 + .58 * lead);
		}
	} else {
		float r = length(vec2(side, UV2.y));
		body = smoothstep(1.0, .1, r) * COLOR.a * 1.2;
	}
	vec3 cold = vec3(.36, .74, .88), warm = vec3(.86, .98, .95);
	ALBEDO = mix(cold, warm, clamp(lead * body * 1.2 + .1, 0.0, 1.0)) * (1.0 + .45 * lead);
	ALPHA = clamp(body * shown * strength, 0.0, 1.0);
}
