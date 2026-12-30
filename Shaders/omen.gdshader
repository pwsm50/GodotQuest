shader_type canvas_item;
// Behind the words of an omen: a dark band across the screen, and frost that creeps in from the edges. Scripts/UI/OmenOverlay.cs sets it up.
// Nothing flashes, and the middle of the screen stays clear.

uniform float shown = 0.0;             // 0 to 1, how much of it is there.
uniform float dire = 0.0;              // 0 for the first omen, 1 for the last.
uniform vec2 screen = vec2(1920.0, 1080.0);
uniform float band_at = 0.24;          // Where the words are, as a part of the height.

float hash(vec2 p) {
	vec3 q = fract(vec3(p.xyx) * 0.1031);
	q += dot(q, q.yzx + 33.33);
	return fract((q.x + q.y) * q.z);
}

float noise(vec2 p) {
	vec2 i = floor(p), f = fract(p);
	f = f * f * (3.0 - 2.0 * f);
	return mix(mix(hash(i), hash(i + vec2(1, 0)), f.x), mix(hash(i + vec2(0, 1)), hash(i + vec2(1, 1)), f.x), f.y);
}

float cloud(vec2 p) { return noise(p) * 0.55 + noise(p * 2.1 + 7.0) * 0.3 + noise(p * 4.3 + 19.0) * 0.15; }

void fragment() {
	vec2 px = UV * screen / screen.y;
	float drift = cloud(px * 3.0 + vec2(TIME * 0.05, -TIME * 0.03));

	// The band gives the words something dark to stand on.
	float across = smoothstep(0.0, 0.3, UV.x) * smoothstep(0.0, 0.3, 1.0 - UV.x);
	float tall = 0.17 + 0.04 * drift;
	float band = across * smoothstep(tall, 0.0, abs(UV.y - band_at)) * 0.78;

	// Frost from the edges, a little further in with every omen. Hardly more than a breath on the glass: soft, dark and pale.
	vec2 near = min(px, screen / screen.y - px);
	float edge = min(near.x, near.y);
	float reach = mix(0.08, 0.20, dire) * shown;
	float frost = smoothstep(reach, 0.0, edge + (drift - 0.5) * reach * 0.7);
	frost *= frost;
	float vein = smoothstep(0.03, 0.0, abs(cloud(px * 9.0 + drift) - 0.5)) * frost;
	float hue = drift * 0.9 + px.x * 0.3 + TIME * 0.03;
	vec3 light = 0.6 + 0.4 * cos(TAU * (hue + vec3(0.0, 0.33, 0.67)));
	vec3 ice = mix(vec3(0.07, 0.09, 0.16), mix(vec3(0.60, 0.70, 0.90), light, 0.3 + 0.4 * dire), 0.32 + 0.3 * vein);
	float cold = frost * mix(0.32, 0.55, dire);

	vec3 dark = vec3(0.015, 0.02, 0.045);
	float a = max(band, cold);
	COLOR = vec4(mix(dark, ice, a > 0.0 ? cold / (cold + band + 1e-4) : 0.0), a * shown);
}
