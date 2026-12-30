// The dark air among the crowns of giant trees: a layer that follows the ground, thicker with height until it closes. Whoever
// includes this names what it looks like: ground_tex, crown_noise, ground_from, ground_size, ground_low, begins, closed, haze_color,
// dark_color, haze and share.
const int STEPS = 10;
uniform float edge_light = 0.085; // of dark_color, where the layer begins
uniform float deep_light = 0.022; // where it is closed
const float SWELL = 13.0; // meters by which its underside hangs down or draws back

float swell(vec2 at) {
	return textureLod(crown_noise, at * 0.0021 + vec2(0.0016, 0.0011) * TIME, 0.0).r * 0.65 + textureLod(crown_noise, at * 0.0067 - vec2(0.0012, 0.0021) * TIME, 0.0).r * 0.35;
}

// How far into the layer: 0 where it begins, 1 where it is closed.
float into(vec3 p) {
	float ground = textureLod(ground_tex, (p.xz - ground_from) / ground_size, 0.0).r;
	return (p.y - ground - begins + (swell(p.xz) - 0.5) * 2.0 * SWELL) / (closed - begins);
}

// The sum of the thickness up to there.
float sum_to(float u) {
	return u <= 0.0 ? 0.0 : u < 1.0 ? u * u * 0.5 : u - 0.5;
}

// Its color, and in the last part how much it hides of what lies that far along the ray. For fragments only.
vec4 crown_air(vec3 eye, vec3 ray, float reach) {
	reach = min(reach, 3000.0);
	// Nothing lies lower than this, so most of the picture is done here.
	float under = ground_low + begins - SWELL;
	float from = 0.0;
	if (eye.y < under) {
		if (eye.y + ray.y * reach <= under) return vec4(0.0);
		from = (under - eye.y) / ray.y;
	}
	// The steps are the same for whatever ends the ray, or a tree would stand out from the air behind it. One that rises
	// steeply needs less way until nothing shows through, and longer steps later on.
	float whole = (closed - begins + 90.0) / max(abs(ray.y), 0.12);
	float clear = 1.0, first = -1.0;
	vec3 light = vec3(0.0);
	float a = into(eye + ray * from);
	float last = from;
	for (int i = 0; i < STEPS && last < reach && clear > 0.004; i++) {
		float part = float(i + 1) / float(STEPS);
		float full = from + whole * part * part;
		float t = min(full, reach), len = t - last;
		last = t;
		float b = into(eye + ray * t);
		float thick = abs(b - a) > 0.001 ? (sum_to(b) - sum_to(a)) / (b - a) : clamp(a, 0.0, 1.0);
		if (thick > 0.0) {
			if (first < 0.0) first = t - len * (a < 0.0 && b > a ? b / (b - a) : 1.0);
			float stop = 1.0 - exp(-thick * len * 6.5 / (closed - begins));
			light += clear * stop * mix(edge_light, deep_light, smoothstep(0.0, 0.7, (a + b) * 0.5));
			clear *= 1.0 - stop;
		}
		a = b;
	}
	float solid = 1.0 - clear;
	if (solid < 0.003) return vec4(0.0);
	// Far away the air below the crowns lies before it,
	// but only in part, because no sun reaches it.
	vec3 color = mix(haze_color, dark_color * light / solid, exp(-max(first, 0.0) * haze * 0.4));
	return vec4(color, solid * share);
}
