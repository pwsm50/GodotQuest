// Waves on large waters. The same sums are in Scripts/World/SeaWaves.cs, for whoever floats on them. docs/reference/waves.md.

const float WAVE_REACH = 640.0; // the moving sheet around the camera ends here, and the flat water goes on
const float WAVE_EDGE = 0.004; // smaller than this, water counts as flat

uniform bool waves = false;
uniform sampler2D wave_size : repeat_disable, filter_linear; // how much of the waves a place gets, from 0 at the shore to 1 far out at sea
uniform sampler2D wave_level : repeat_disable, filter_nearest; // the height of the calm water, and which of the materials it has
uniform vec4 wave_field = vec4(0.0, 0.0, 1.0, 1.0); // the corner of both pictures, and one divided by their size in metres
uniform vec4 wave[8]; // direction times 2 pi / length, where it is now, and height. The first four are the long ones.
uniform float wave_chop = 0.0; // how much rougher the ripples are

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
		float angle = dot(wave[i].xy, at) + wave[i].z, long = TAU / max(length(wave[i].xy), 0.001);
		float seen = 1.0 - smoothstep(long * 5.0, min(long * 9.0, WAVE_REACH * 0.98), away);
		lift += wave[i].w * (i < 4 ? size * sqrt(size) : size) * seen * (sin(angle) - 0.2 * cos(2.0 * angle));
	}
	return lift;
}

// Which way the surface leans there. For fragments only: waves that are finer than the picture are left out.
vec2 wave_slope(vec2 at, float size) {
	vec2 slope = vec2(0.0);
	for (int i = 0; i < 8; i++) {
		float angle = dot(wave[i].xy, at) + wave[i].z;
		float seen = 1.0 - smoothstep(0.7, 2.5, fwidth(angle));
		slope += wave[i].xy * wave[i].w * (i < 4 ? size * sqrt(size) : size) * seen * (cos(angle) + 0.4 * sin(2.0 * angle));
	}
	return slope;
}
