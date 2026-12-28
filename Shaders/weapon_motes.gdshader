shader_type particles;
render_mode disable_velocity, disable_force;

// What comes off an epic weapon: notes, leaves, drops, sparks and wisps. All lengths are in the weapon's own units. Each one
// first stays on the weapon for a share of its life, then lets go and moves through the world on its own, so a swing leaves
// them behind. See docs/reference/epic-weapons.md.

uniform vec3 places[4];     // where they come from: anywhere between two places, or at one of several
uniform vec3 hues[4];
uniform int spots = 0;      // 0 for the line from places[0] to places[1], which also mixes hues[0] and hues[1]
uniform float spread = 0.1;
uniform float cling = 0.0;  // share of the life spent on the weapon
uniform float sag = 0.0;    // how far it hangs down before it lets go
uniform float swirl = 0.0;  // turns around the weapon each second while it clings
uniform vec3 push = vec3(0.0); // along the weapon's own axes
uniform float drift = 0.0;  // away from the weapon
uniform float rise = 0.0;   // straight up at first
uniform float fall = 0.0;   // pulled down
uniform float drag = 0.0;
uniform float sway = 0.0;
uniform float spin = 0.0;
uniform float streak = 1.0; // longer along the way it flies
uniform vec2 size = vec2(0.05, 0.1);
uniform float kinds = 1.0;

float dice(uint n) {
	n = (n << 13U) ^ n;
	n = n * (n * n * 15731U + 789221U) + 1376312589U;
	return float(n & 0x7fffffffU) / float(0x7fffffff);
}

mat3 turned(vec3 axis, float angle) {
	float c = cos(angle), s = sin(angle), k = 1.0 - c;
	return mat3(
		vec3(c + axis.x * axis.x * k, axis.y * axis.x * k + axis.z * s, axis.z * axis.x * k - axis.y * s),
		vec3(axis.x * axis.y * k - axis.z * s, c + axis.y * axis.y * k, axis.z * axis.y * k + axis.x * s),
		vec3(axis.x * axis.z * k + axis.y * s, axis.y * axis.z * k - axis.x * s, c + axis.z * axis.z * k));
}

void start() {
	uint n = (NUMBER * 7U + RANDOM_SEED) * 11U;
	float along = dice(n), pick = dice(n + 1U);
	int one = min(int(pick * float(max(spots, 1))), 3);
	vec3 way = normalize(vec3(dice(n + 2U), dice(n + 3U), dice(n + 4U)) - 0.5 + 1e-4);
	vec3 at = (spots == 0 ? mix(places[0], places[1], along) : places[one]) + way * spread * sqrt(dice(n + 5U));
	COLOR = vec4(spots == 0 ? mix(hues[0], hues[1], pick) : hues[one], 0.0);
	CUSTOM = vec4(dice(n + 6U), 0.0, floor(dice(n + 7U) * kinds * 0.9999), 0.0);
	USERDATA1 = vec4(at, 0.0);
	USERDATA2 = vec4(way, dice(n + 8U));
	VELOCITY = vec3(0.0);
	TRANSFORM = mat4(1.0);
	TRANSFORM[3] = EMISSION_TRANSFORM * vec4(at, 1.0);
}

void process() {
	float seed = CUSTOM.x;
	float age = CUSTOM.y + DELTA / LIFETIME * mix(1.0, 1.4, USERDATA2.w);
	CUSTOM.y = age;
	if (age >= 1.0) ACTIVE = false;
	float unit = length(EMISSION_TRANSFORM[0].xyz);
	float seconds = age * LIFETIME;
	vec3 at = TRANSFORM[3].xyz;
	if (age < cling) {
		// Several places, such as four gems, lie around the shaft.
		vec3 axis = spots == 0 ? normalize(places[1] - places[0] + vec3(1e-4, 0.0, 0.0)) : vec3(1.0, 0.0, 0.0);
		vec3 root = spots == 0 ? places[0] : vec3(0.0);
		vec3 local = root + turned(axis, swirl * seconds * TAU) * (USERDATA1.xyz - root) + push * seconds;
		float hang = age / cling;
		vec3 next = (EMISSION_TRANSFORM * vec4(local, 1.0)).xyz + vec3(0.0, -sag * unit * hang * hang * hang, 0.0);
		vec3 speed = (next - at) / max(DELTA, 0.001);
		VELOCITY = mix(VELOCITY, speed * min(1.0, 9.0 * unit / max(length(speed), 0.001)), 0.3);
		at = next;
	} else {
		if (USERDATA1.w < 0.5) {
			USERDATA1.w = 1.0;
			VELOCITY = VELOCITY * 0.25 + mat3(EMISSION_TRANSFORM) * ((cling > 0.0 ? vec3(0.0) : push) + USERDATA2.xyz * drift) + vec3(0.0, rise * unit, 0.0);
		}
		VELOCITY.y -= fall * unit * DELTA;
		VELOCITY *= exp(-drag * DELTA);
		vec3 breeze = vec3(sin(seconds * 2.1 + seed * 40.0), 0.35 * sin(seconds * 1.3 + seed * 90.0), cos(seconds * 1.7 + seed * 70.0));
		at += (VELOCITY + breeze * sway * unit * min(1.0, (age - cling) * 4.0)) * DELTA;
	}
	float grown = smoothstep(0.0, max(cling * 0.8, 0.12), age) * (1.0 - 0.6 * smoothstep(0.7, 1.0, age));
	float big = mix(size.x, size.y, USERDATA2.w) * unit * grown + 1e-5;
	if (streak > 1.01) {
		vec3 way = length(VELOCITY) > 0.001 ? normalize(VELOCITY) : vec3(0.0, 1.0, 0.0);
		vec3 side = normalize(cross(way, vec3(0.31, 0.12, 0.94)));
		TRANSFORM = mat4(vec4(side * big, 0.0), vec4(way * big * streak, 0.0), vec4(cross(side, way) * big, 0.0), vec4(at, 1.0));
	} else {
		mat3 pose = turned(USERDATA2.xyz, seed * TAU + spin * seconds * (seed > 0.5 ? 1.0 : -1.0)) * big;
		TRANSFORM = mat4(vec4(pose[0], 0.0), vec4(pose[1], 0.0), vec4(pose[2], 0.0), vec4(at, 1.0));
	}
	COLOR.a = smoothstep(0.0, 0.1, age) * smoothstep(1.0, 0.8, age);
}
