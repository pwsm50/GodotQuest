shader_type spatial;
render_mode unshaded, blend_mix, cull_disabled, depth_draw_never, shadows_disabled;
// A ring of motes and soft wisps that runs out from a caster over the ground and is gone where the spell's reach ends.
// The mesh only holds random numbers. Everything about where a mote is comes from here.

const int WAYS = 16;
const int RINGS = 8;

uniform float age = 1.0;       // 0 when it leaves the caster, 1 when it is over
uniform float meters = 8.0;
uniform float strength = 1.0;
uniform float turn = 0.0;      // so that no two look alike
uniform vec3 color : source_color = vec3(1.0, .8, .5);
uniform vec2 ground[128];      // for each way out and ring: metres along the level, and height

varying float soft;
varying float shine;
varying vec2 corner;

vec2 spot(int way, int ring) {
	return ring == 0 ? vec2(0.0) : ground[(way % WAYS) * RINGS + ring - 1];
}

void vertex() {
	float lag = UV.y, seed = UV2.x, wide = UV2.y;
	float other = fract(seed * 17.31), third = fract(seed * 53.77);
	// Quick at first, slower toward the end.
	float front = 1.0 - pow(1.0 - age, 1.7);
	float out_to = clamp(front - lag * lag * .34 * (1.0 - .35 * age), 0.0, 1.0);
	float angle = UV.x * TAU + turn;
	angle += .45 * front + sin(angle * 3.0 + age * 5.0 + turn) * .07 + sin(angle * 11.0 - age * 7.0 + lag * 4.0) * .05 + sin(seed * 40.0 + age * 6.0) * .05;

	float way = fract(angle / TAU) * float(WAYS), ring = out_to * float(RINGS);
	int w = int(way), r = min(int(ring), RINGS - 1);
	vec2 near = mix(spot(w, r), spot(w + 1, r), fract(way));
	vec2 far = mix(spot(w, r + 1), spot(w + 1, r + 1), fract(way));
	vec2 at = mix(near, far, ring - float(r));

	float big = clamp(sqrt(meters / 7.0), 1.0, 3.5);
	vec3 ahead = vec3(cos(angle), 0.0, sin(angle));
	// The crest rolls: it stands highest just behind its front and sinks as it goes.
	float crest = (1.0 - lag * .6) * (1.0 - .55 * age);
	float lift = .12 + (.12 + .95 * other * other) * crest + .12 * sin(angle * 4.0 - age * 9.0 + seed * 6.0);
	vec3 center = ahead * at.x + vec3(0.0, at.y + max(.06, lift) * big, 0.0);

	vec3 eye = (inverse(MODEL_MATRIX) * vec4(CAMERA_POSITION_WORLD, 1.0)).xyz;
	vec3 look = eye - center;
	float away = length(look);
	look /= max(away, .001);
	vec3 flow = normalize(ahead + vec3(-ahead.z, 0.0, ahead.x) * .35 * cos(angle * 3.0 + age * 5.0) + vec3(0.0, .15, 0.0));
	vec3 side = normalize(cross(flow, look) + vec3(1e-4));
	float size, stretch;
	if (wide > .5) {
		size = (.34 + .42 * third) * big * (.55 + 1.1 * front);
		stretch = 1.5;
	} else {
		// They grow as the ring does, so that it stays full.
		size = (.018 + .036 * third) * big * (.85 + .75 * front) * (1.0 + away * .014);
		stretch = 1.0 + 3.2 * (1.0 - age) * other;
		flow = mix(cross(look, side), flow, step(1.3, stretch));
	}
	corner = VERTEX.xy;
	size *= smoothstep(0.0, .06, out_to);
	VERTEX = center + (side * VERTEX.x + flow * VERTEX.y * stretch) * size;
	NORMAL = vec3(0.0, 1.0, 0.0);

	// Bright until close to the end of the reach, and nothing at the end itself.
	float fade = smoothstep(0.0, .06, age) * (1.0 - smoothstep(.64, 1.0, age));
	float flicker = .7 + .3 * sin(seed * 90.0 + age * 22.0);
	soft = wide;
	shine = (1.0 - lag) * (1.0 - .5 * age);
	COLOR.a = fade * strength * (wide > .5 ? .17 * (1.0 - .5 * lag) : flicker * (1.0 - .45 * lag)) * smoothstep(.35, 1.3, away);
}

void fragment() {
	float r = length(corner);
	float body = soft > .5 ? pow(max(0.0, 1.0 - r), 1.6) : smoothstep(1.0, .15, r);
	ALBEDO = mix(color, vec3(1.0), soft > .5 ? 0.0 : body * body * .65 * shine);
	ALPHA = clamp(body * COLOR.a, 0.0, 1.0);
}
