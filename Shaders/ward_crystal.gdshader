shader_type spatial;
render_mode cull_back, diffuse_lambert, specular_schlick_ggx;
stencil_mode write, compare_always, 2; // glows by itself, so daylight_sheet.gdshader leaves it as it is
// The great crystals over the dragons. Solid, but one looks into them: cracks and veils lie at different depths, and power climbs down
// their middle. CUSTOM0: meters to each edge of the triangle, 50 where there is none to see. CUSTOM1: across the stone, and along it
// from the tip (0) to the root (1).
#include "res://Shaders/ward.gdshaderinc"
uniform vec3 tint = vec3(0.4, 0.8, 1.0);
uniform float power = 1.0; // 1 while its warder lives, 0 dark
uniform float wide = 2.6;
uniform float tall = 26.0;
uniform float seed = 0.0;

varying vec3 edges;
varying vec3 spot;
varying flat vec3 eye;
varying flat vec3 face;

void vertex() {
	edges = CUSTOM0.xyz;
	spot = VERTEX;
	face = NORMAL;
	eye = (inverse(MODEL_MATRIX) * vec4(CAMERA_POSITION_WORLD, 1.0)).xyz;
}

vec3 spread(float x) { return clamp(abs(fract(x + vec3(0.0, 0.667, 0.333)) * 6.0 - 3.0) - 1.0, 0.0, 1.0); }

void fragment() {
	vec3 ray = normalize(spot - eye);
	vec3 way = refract(ray, face, 0.62);
	float size = wide;
	float edge = min(edges.x, min(edges.y, edges.z));
	float bevel = 1.0 - smoothstep(size * 0.03, size * 0.10, edge);
	vec3 light = vec3(0.0);
	float veils = 0.0, cracks = 0.0;
	// Four sheets of flaws, one behind the other.
	for (int i = 1; i <= 4; i++) {
		float deep = float(i) * size * 0.36;
		vec3 p = (spot + way * deep) / size + seed;
		vec3 q = p * vec3(0.21, 0.055, 0.21) + float(i) * 0.31;
		float fade = 1.0 - float(i) * 0.19;
		float n = noise(q);
		veils += smoothstep(0.52, 0.78, n) * fade;
		cracks += pow(clamp(1.0 - abs(n - noise(q * 1.7 + 0.3)) * 22.0, 0.0, 1.0), 4.0) * fade;
	}
	// How near the bent view passes the upright middle, where the power runs.
	vec2 a = spot.xz, d = way.xz;
	float t = clamp(-dot(a, d) / max(dot(d, d), 1e-5), 0.0, size * 4.0);
	vec3 heart_at = spot + way * t;
	float off = length(heart_at.xz) / size;
	float h = clamp(heart_at.y / tall + 0.5, 0.0, 1.0);
	float flow = 0.45 + 1.1 * smoothstep(0.35, 0.75, noise(vec3(seed, h * 1.1 + TIME * 0.045, 0.5)));
	float sink = fract(TIME / 7.0 + h * 0.9 + seed); // a pulse that runs down to the tip with each breath
	sink = pow(sink, 5.0) * smoothstep(1.0, 0.86, sink);
	float heart = exp(-off * off * 11.0) * (flow + 1.5 * sink);
	float tip = smoothstep(0.35, 0.0, h);

	float square = clamp(dot(-ray, face), 0.0, 1.0);
	float slant = pow(1.0 - square, 3.0);
	vec3 pale = mix(tint, vec3(1.0), 0.35);
	light += tint * tint * (0.04 + 0.26 * veils) + pale * cracks * 0.40;
	light += mix(tint, pale, clamp(heart * 0.45, 0.0, 1.0)) * heart * (0.75 + 0.45 * breath);
	light += pale * tip * (0.25 + 0.35 * breath);
	light += pale * bevel * 0.55 + tint * slant * 0.7;
	light *= power * 0.42;
	// Glints that split into colors as one walks around it. They stay when it is dark.
	vec3 mirror = reflect(ray, normalize(face + (vec3(noise(spot * 0.017), noise(spot.yzx * 0.017), noise(spot.zxy * 0.017)) - 0.5) * 0.6));
	float spark = pow(clamp(dot(mirror, normalize(vec3(0.4, 0.75, -0.5))), 0.0, 1.0), 26.0) + pow(clamp(dot(mirror, normalize(vec3(-0.7, 0.2, 0.65))), 0.0, 1.0), 40.0);
	light += mix(vec3(1.0), spread(dot(mirror, vec3(1.3, 0.7, 0.9))), 0.4) * spark * (0.10 + 0.35 * power);
	light += vec3(0.10, 0.11, 0.14) * (cracks * 0.18 + bevel * 0.20 + slant * 0.4) * (1.0 - power);
	ALBEDO = mix(vec3(0.05, 0.055, 0.075), tint * tint * 0.12, power) * (0.6 + 0.5 * veils);
	EMISSION = light;
	ROUGHNESS = 0.08;
	SPECULAR = 0.7;
}
