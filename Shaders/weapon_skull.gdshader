shader_type spatial;
render_mode skip_vertex_transform, unshaded, blend_premul_alpha, cull_disabled, depth_draw_never, shadows_disabled, fog_disabled;

// A ghostly skull that rises from Innoruuk's Curse. Its shape is a formula, looked up along the ray, so it is round from every
// side and dissolves into smoke from below.
#include "res://Shaders/fire.gdshaderinc"

varying flat float seed;
varying flat mat3 turn;

void vertex() {
	seed = INSTANCE_CUSTOM.x;
	float big = length(MODEL_MATRIX[0].xyz);
	vec3 middle = (VIEW_MATRIX * MODEL_MATRIX[3]).xyz;
	float yaw = sin(TIME * 0.9 + seed * 50.0) * 0.8, nod = 0.12 + 0.2 * sin(TIME * 0.7 + seed * 80.0);
	turn = mat3(vec3(cos(yaw), 0.0, -sin(yaw)), vec3(0.0, 1.0, 0.0), vec3(sin(yaw), 0.0, cos(yaw)))
		* mat3(vec3(1.0, 0.0, 0.0), vec3(0.0, cos(nod), sin(nod)), vec3(0.0, -sin(nod), cos(nod)));
	VERTEX = middle + vec3(VERTEX.xy * big, 0.0);
}

float blend(float a, float b, float k) {
	float h = clamp(0.5 + 0.5 * (b - a) / k, 0.0, 1.0);
	return mix(b, a, h) - k * h * (1.0 - h);
}

float skull(vec3 p) {
	p.x = abs(p.x);
	float d = length((p - vec3(0.0, 0.2, -0.08)) / vec3(0.92, 0.86, 1.08)) - 0.56;       // brain case
	vec3 c = abs(p - vec3(0.0, -0.2, 0.2)) - vec3(0.2, 0.2, 0.16);
	d = blend(d, length(max(c, 0.0)) - 0.1, 0.12);                                          // cheeks and upper jaw
	vec3 j = abs(p - vec3(0.0, -0.56, 0.2)) - vec3(0.17, 0.05, 0.13);
	d = blend(d, length(max(j, 0.0)) - 0.07, 0.03);                                         // lower jaw, a gap below the teeth
	d = max(d, 0.17 - length((p - vec3(0.21, 0.04, 0.5)) / vec3(1.0, 0.95, 1.6)));          // eyes
	d = max(d, 0.075 - length((p - vec3(0.03, -0.17, 0.5)) / vec3(0.8, 1.4, 2.0)));         // nose
	return max(d, 0.03 - max(abs(p.y + 0.43) - 0.0, -(p.z - 0.3)));                          // mouth
}

void fragment() {
	vec2 at = (UV * 2.0 - 1.0) * vec2(1.0, -1.0);
	if (dot(at, at) >= 1.0) discard;
	vec3 from = turn * vec3(at, 1.0), way = turn * vec3(0.0, 0.0, -1.0);
	float t = 0.0, d = 1.0, near = 1.0;
	for (int i = 0; i < 18 && t < 2.0; i++) {
		d = skull(from + way * t);
		near = min(near, d);
		if (d < 0.012) break;
		t += max(d * 0.9, 0.015);
	}
	vec3 p = from + way * t;
	float shown = COLOR.a * exp(-length(VERTEX) * zone_haze);
	float smoke = texture(noise_tex, vec3(at * 0.25, seed * 5.0) + vec3(0.0, -TIME * 0.12, TIME * 0.05)).r;
	float gone = smoothstep(-0.95, -0.1, at.y + (smoke - 0.5) * 1.6);
	float halo = exp(-near * 9.0) * 0.35 * smoothstep(1.0, 0.6, length(at)) * (0.4 + smoke);
	vec3 pale = mix(COLOR.rgb, vec3(1.0, 0.85, 0.75), 0.2);
	if (d < 0.03) {
		const vec2 e = vec2(0.02, 0.0);
		vec3 n = normalize(vec3(skull(p + e.xyy) - skull(p - e.xyy), skull(p + e.yxy) - skull(p - e.yxy), skull(p + e.yyx) - skull(p - e.yyx)) + 1e-5);
		float facing = clamp(dot(n, -way), 0.0, 1.0);
		float lit = 0.05 + 0.6 * facing * facing * facing + 0.45 * pow(1.0 - facing, 3.0);
		// The holes glow from within.
		float socket = smoothstep(0.42, 0.28, p.z) * smoothstep(0.2, 0.1, abs(p.y - 0.04)) * step(0.0, dot(n, -way)) * step(abs(p.x), 0.38);
		ALBEDO = (mix(COLOR.rgb, pale, facing * 0.6) * lit * 1.2 + COLOR.rgb * socket * 0.5) * shown * gone * brightness;
		ALPHA = 0.75 * shown * gone;
	} else {
		ALBEDO = COLOR.rgb * halo * shown;
		ALPHA = halo * 0.3 * shown;
	}
}
