shader_type spatial;
render_mode blend_mix, depth_draw_never, shadows_disabled, cull_back;

// Rain on the ground, drawn once more over everything open and not too steep: damp earth, puddles where it is flat, and
// water running down where it is not. Everything follows from the place, the hour and the slope.
uniform sampler2D noise_tex : repeat_enable, filter_linear_mipmap;
uniform sampler2D cover_tex : filter_nearest, repeat_disable; // the height of whatever keeps the rain off, water included
uniform vec2 cover_from = vec2(0.0);
uniform vec2 cover_size = vec2(1.0);
uniform float wet = 0.0; // how much rain lies on the ground
uniform float rain = 0.0; // how hard it rains right now
uniform vec3 water_color : source_color = vec3(0.10, 0.12, 0.13);
uniform float thickness = 0.0; // 0 for clear water, 1 hides the ground

const float REACH = 160.0;
const float TURN = TAU / 24.0;

varying vec3 place;
varying vec3 up;

void vertex() {
	place = VERTEX;
	up = NORMAL;
	// A hair nearer than the ground itself, so that the two never flicker.
	vec4 at = MODELVIEW_MATRIX * vec4(VERTEX, 1.0);
	at.xyz *= 0.9995;
	POSITION = PROJECTION_MATRIX * at;
}

vec3 hash(vec3 p) {
	p = fract(p * vec3(0.1031, 0.1030, 0.0973));
	p += dot(p, p.yxz + 33.33);
	return fract((p.xxy + p.yxx) * p.zyx);
}

// Rings where drops hit. Each square gets one drop after the other, each at another spot.
vec3 rings(vec2 p, float share) {
	vec2 cell = floor(p);
	float own = hash(vec3(cell, 3.0)).x;
	float beat = TIME * 1.6 + own * 7.0;
	vec3 dice = hash(vec3(cell, floor(beat)));
	if (dice.z > share) return vec3(0.0);
	float age = fract(beat);
	vec2 off = p - cell - 0.3 - 0.4 * dice.xy;
	float d = length(off);
	float front = d - age * 0.3;
	float fade = smoothstep(0.10, 0.0, abs(front)) * (1.0 - age);
	return vec3(off / max(d, 0.001) * sin(front * 60.0), max(cos(front * 60.0), 0.0)) * fade;
}

float open_sky(vec3 at, vec2 slope) {
	vec2 cells = vec2(textureSize(cover_tex, 0));
	vec2 spot = (at.xz - cover_from) / cover_size * cells - 0.5;
	vec2 first = floor(spot);
	vec2 part = spot - first;
	vec2 meters = cover_size / cells;
	float result = 0.0;
	for (int i = 0; i < 4; i++) {
		vec2 corner = vec2(float(i & 1), float(i >> 1));
		// The ground goes on to that corner at its own slope.
		float ground = at.y + dot(slope, (corner - part) * meters);
		vec2 share = mix(1.0 - part, part, corner);
		float top = texelFetch(cover_tex, clamp(ivec2(first + corner), ivec2(0), ivec2(cells) - 1), 0).r;
		result += share.x * share.y * step(top, ground + 1.0);
	}
	return result;
}

// Thin lines of water along one direction, and how the light plays on them.
vec2 streams(vec2 at, float angle, float quick) {
	vec2 down = vec2(cos(angle), sin(angle));
	vec2 path = vec2(dot(at, vec2(-down.y, down.x)), dot(at, down));
	float line = texture(noise_tex, vec2(path.x / 7.0, path.y / 48.0)).r;
	float slow = texture(noise_tex, vec2(path.x / 1.7, path.y / 6.0 - TIME * 0.16)).r;
	float fast = texture(noise_tex, vec2(path.x / 1.7, path.y / 9.0 - TIME * 0.34)).r;
	return vec2(1.0 - abs(line - 0.5) / 0.055, mix(slow, fast, quick));
}

void fragment() {
	float reach = length(VERTEX);
	vec3 n = normalize(up);
	float near = 1.0 - smoothstep(REACH * 0.6, REACH, reach);
	if (near <= 0.0) discard;
	float open = open_sky(place, -n.xz / max(n.y, 0.2));
	if (open <= 0.0) discard;

	float steep = 1.0 - n.y;
	float broad = texture(noise_tex, place.xz / 23.0).r * 0.66 + texture(noise_tex, place.xz / 6.1 + 0.4).r * 0.34;
	float edge = mix(0.80, 0.545, wet);
	float puddle = smoothstep(edge, edge + 0.05, broad - smoothstep(0.0015, 0.010, steep) * 0.6) * smoothstep(0.0, 0.25, wet);

	float stream = 0.0;
	float play = 0.5;
	float runs = smoothstep(0.006, 0.030, steep) * smoothstep(0.2, 0.8, wet) * (1.0 - smoothstep(40.0, 110.0, reach));
	if (runs > 0.0) {
		// The pattern is laid out along fixed directions, and the two nearest to the slope are blended.
		float turn = atan(n.z, n.x) / TURN;
		float first = floor(turn);
		float part = smoothstep(0.25, 0.75, turn - first);
		float quick = smoothstep(0.03, 0.25, steep);
		vec2 bend = vec2(broad - 0.5) * 1.5;
		vec2 a = streams(place.xz + bend, first * TURN, quick);
		vec2 b = streams(place.xz + bend, (first + 1.0) * TURN, quick);
		play = mix(a.y, b.y, part);
		stream = max(smoothstep(0.0, 0.45, a.x) * (1.0 - part), smoothstep(0.0, 0.45, b.x) * part) * runs;
	}

	float water = max(puddle, stream);
	vec3 shape = n;
	float hits = 0.0;
	if (reach < 22.0 && puddle > 0.0 && rain > 0.0) {
		vec3 waves = rings(place.xz * 2.6, rain) + rings(place.xz * 3.7 + 17.0, rain);
		waves *= puddle * (1.0 - smoothstep(10.0, 22.0, reach));
		shape.xz += waves.xy * 0.6;
		hits = waves.z;
	}
	shape.xz += (play - 0.5) * 1.1 * stream * vec2(1.0, 0.7);
	shape = normalize(shape);
	NORMAL = normalize((VIEW_MATRIX * vec4(shape, 0.0)).xyz);

	float glance = pow(1.0 - clamp(dot(NORMAL, VIEW), 0.0, 1.0), 4.0);
	float crest = stream * smoothstep(0.55, 0.75, play);
	ALBEDO = mix(vec3(0.015), water_color, water) + vec3(0.30) * mix(vec3(1.0), water_color * 3.0, thickness) * (crest + hits * 0.5);
	ROUGHNESS = mix(0.85, mix(0.06, 0.25, max(stream, thickness)), water);
	SPECULAR = mix(0.2, mix(1.0, 0.1, thickness), water);
	float damp = 0.34 * smoothstep(0.0, 0.35, wet);
	float body = mix(mix(0.72, 0.95, glance), 0.85, thickness * 0.8);
	ALPHA = mix(damp, body, water * mix(1.0, 0.8, stream)) * open * near;
}
