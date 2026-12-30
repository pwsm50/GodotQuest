shader_type spatial;
render_mode diffuse_burley, specular_schlick_ggx, cull_back;
// The Sleeper's breastplate: EverQuest's own leather, dark, that breaks open over prismatic light. docs/reference/sleepers-breastplate.md
#include "res://Shaders/prism.gdshaderinc"
uniform sampler2D skin : source_color, repeat_enable, filter_linear_mipmap_anisotropic;
uniform bool shadowless = false; // the wearer casts Kerafyrm's shadow

varying vec3 spot;

void vertex() { spot = VERTEX; }

// How high the painting seems to be, so that rivets, rings and seams catch the light.
vec3 raised(vec3 n, vec3 at, vec2 uv, float how) {
	vec2 ux = dFdx(uv), uy = dFdy(uv);
	float here = light_of(texture(skin, uv).rgb);
	float hx = light_of(texture(skin, uv + ux).rgb) - here, hy = light_of(texture(skin, uv + uy).rgb) - here;
	vec3 px = dFdx(at), py = dFdy(at), r1 = cross(py, n), r2 = cross(n, px);
	float det = dot(px, r1);
	return normalize(abs(det) * n - how * sign(det) * (hx * r1 + hy * r2));
}

// Shards of crystal: number and distance from the crack.
vec3 shards(vec2 uv, float many) {
	vec2 p = uv * vec2(1.0, 2.0) * many, cell = floor(p), own = cell;
	float first = 9.0, second = 9.0;
	for (int x = -1; x <= 1; x++) for (int y = -1; y <= 1; y++) {
		vec2 c = cell + vec2(float(x), float(y));
		float away = distance(p, c + 0.15 + 0.7 * hash2(c));
		if (away < first) { second = first; first = away; own = c; } else second = min(second, away);
	}
	return vec3(own, second - first);
}

void fragment() {
	if (IN_SHADOW_PASS && shadowless) discard;
	float lum = light_of(texture(skin, UV).rgb);
	float cloud = noise(spot * 0.075 + vec3(0.0, TIME * 0.015, 0.0));
	vec3 s = shards(UV + (noise(vec3(UV * 2.0, 0.2)) - 0.5) * 0.10, 4.2);
	float crack = 1.0 - smoothstep(0.012, 0.075, s.z), near = exp(-s.z * 10.0);
	// Colors wander over the body and slowly by themselves.
	vec3 c = spectrum(UV.y * 1.3 + UV.x * 0.6 + cloud * 0.8 - TIME * 0.08);
	float beat = 0.65 + 0.35 * sin(TIME * 1.4 - spot.y * 1.6);
	ALBEDO = lum * vec3(0.55, 0.52, 0.66) * (1.0 - crack);
	EMISSION = c * (crack * 1.6 + near * 0.25) * beat + mix(c, vec3(1.0), 0.6) * pow(crack, 4.0) * 0.4;
	METALLIC = 0.0;
	ROUGHNESS = 0.5;
	SPECULAR = 0.6;
	NORMAL = raised(normalize(NORMAL), VERTEX, UV, 0.08);
}
