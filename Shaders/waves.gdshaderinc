// Waves on large waters. The same sums are in Scripts/World/SeaWaves.cs, for whoever floats on them. docs/reference/waves.md.

const float WAVE_REACH = 640.0; // the moving sheet around the camera ends here, and the flat water goes on
const float WAVE_EDGE = 0.004; // smaller than this, water counts as flat

uniform bool waves = false;
uniform sampler2D wave_size : repeat_disable, filter_linear; // how much of the waves a place gets, from 0 at the shore to 1 far out at sea
uniform sampler2D wave_level : repeat_disable, filter_nearest; // the height of the calm water, and which of the materials it has
uniform vec4 wave_field = vec4(0.0, 0.0, 1.0, 1.0); // the corner of both pictures, and one divided by their size in metres
uniform vec4 wave[8]; // direction times 2 pi / length, where it is now, and height. The first four are the long ones.
uniform vec4 wave_bend[8]; // what curves the crests, and what makes them swell and die away: direction times 2 pi / length, and where it is now
uniform vec4 wave_group[8];
const float WAVE_BOW = 1.7;
uniform float wave_chop = 0.0; // how rough the sea is, 1 in a storm

float wave_size_at(vec2 at) {
	vec2 uv = (at - wave_field.xy) * wave_field.zw;
	return any(lessThan(uv, vec2(0.0))) || any(greaterThan(uv, vec2(1.0))) ? 0.0 : textureLod(wave_size, uv, 0.0).r;
}

vec2 wave_level_at(vec2 at) {
	return textureLod(wave_level, (at - wave_field.xy) * wave_field.zw, 0.0).rg;
}

// The sheet has fewer points farther away, so the short waves end before the long ones.
float wave_lift(vec2 at, float size, float away) {
	float lift = 0.0;
	for (int i = 0; i < 8; i++) {
		float long = TAU / max(length(wave[i].xy), 0.001);
		float seen = 1.0 - smoothstep(long * 5.0, min(long * 9.0, WAVE_REACH * 0.98), away);
		if (seen <= 0.0) continue;
		float angle = dot(wave[i].xy, at) + wave[i].z + WAVE_BOW * sin(dot(wave_bend[i].xy, at) + wave_bend[i].z);
		float tall = 0.7 + 0.5 * sin(dot(wave_group[i].xy, at) + wave_group[i].z);
		lift += wave[i].w * tall * (i < 4 ? size * sqrt(size) : size) * seen * (sin(angle) - 0.2 * cos(2.0 * angle));
	}
	return lift;
}

// What the waves together must reach before a crest breaks: where many of them meet, so the caps are short and lie anywhere.
const float WAVE_CAPS[8] = { 0.0, 0.6, 0.85, 0.5, 0.5, 1.0, 0.35, 0.0 };

// Which way the surface leans there, in z how high the crests stand on each other, and in w the same a moment ago. For fragments
// only: waves that are finer than the picture are left out.
vec4 wave_shape(vec2 at, float size) {
	vec2 slope = vec2(0.0);
	float crest = 0.0, past = 0.0;
	vec2 right = dFdx(at), down = dFdy(at);
	for (int i = 0; i < 8; i++) {
		float curve = dot(wave_bend[i].xy, at) + wave_bend[i].z;
		float angle = dot(wave[i].xy, at) + wave[i].z + WAVE_BOW * sin(curve);
		float tall = 0.7 + 0.5 * sin(dot(wave_group[i].xy, at) + wave_group[i].z);
		vec2 way = wave[i].xy + WAVE_BOW * cos(curve) * wave_bend[i].xy;
		float seen = 1.0 - smoothstep(0.7, 2.5, abs(dot(way, right)) + abs(dot(way, down)));
		slope += way * wave[i].w * tall * (i < 4 ? size * sqrt(size) : size) * seen * (cos(angle) + 0.4 * sin(2.0 * angle));
		crest += WAVE_CAPS[i] * tall * seen * sin(angle);
		past += WAVE_CAPS[i] * tall * seen * sin(angle + 0.9);
	}
	return vec4(slope, crest, past);
}
