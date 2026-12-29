shader_type spatial;
render_mode cull_disabled, depth_draw_never, shadows_disabled, diffuse_lambert_wrap, specular_disabled;

// Where a waterfall lands: churned foam on the water that thins out away from it, and soft spray that drifts up and dissolves.
// UV2 holds a seed and a size for each puff, or -1 as the size for the strip of foam.

uniform sampler2D foam_tex : repeat_enable, filter_linear_mipmap;
uniform sampler2D depth_tex : hint_depth_texture, repeat_disable, filter_nearest;
global uniform vec3 zone_light;
varying vec3 world;
varying flat vec3 seed; // x seed, y -1 for the strip, z which life this is
varying flat float age;

void vertex() {
	seed = vec3(UV2, 0.0);
	age = 0.0;
	if (UV2.y < 0.0) {
		VERTEX.y += 0.04;
		world = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
	} else {
		float life = mix(2.6, 4.2, fract(UV2.x * 7.3)), when = TIME / life + UV2.x * 13.0;
		age = fract(when);
		seed.z = floor(when);
		float turn = fract(sin(UV2.x * 91.7 + seed.z * 12.9) * 43758.5);
		vec3 at = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
		float gone = 1.0 - pow(1.0 - age, 1.8);
		at += NORMAL * (gone * mix(0.5, 1.9, turn)) * UV2.y;
		at.y += (0.15 + gone * mix(0.4, 1.3, fract(turn * 5.0))) * UV2.y;
		float size = mix(0.5, 1.5, gone) * UV2.y;
		vec3 right = INV_VIEW_MATRIX[0].xyz, up = INV_VIEW_MATRIX[1].xyz;
		VERTEX = (inverse(MODEL_MATRIX) * vec4(at + (right * UV.x + up * UV.y) * size, 1.0)).xyz;
		world = at;
	}
	NORMAL = vec3(0.0, 1.0, 0.0);
}

void fragment() {
	NORMAL = normalize((VIEW_MATRIX * vec4(0.0, 1.0, 0.0, 0.0)).xyz);
	vec3 color = vec3(0.56, 0.59, 0.60);
	if (seed.y < 0.0) {
		float coarse = texture(foam_tex, world.xz * 0.13 + vec2(0.02, -0.015) * TIME).r, fine = texture(foam_tex, world.xz * 0.47 - vec2(0.05, 0.04) * TIME).r;
		float close = 1.0 - UV.x;
		float worn = mix(0.80, 0.34, close);
		ALPHA = smoothstep(worn - 0.05, worn + 0.38, coarse * 0.55 + fine * 0.45) * smoothstep(0.0, 0.5, close) * 0.55;
	} else {
		vec4 p = INV_PROJECTION_MATRIX * vec4(SCREEN_UV * 2.0 - 1.0, texture(depth_tex, SCREEN_UV).r, 1.0);
		float behind = VERTEX.z - p.z / p.w;
		float cloud = texture(foam_tex, UV * 0.10 + vec2(seed.x * 3.1 + seed.z * 0.37, seed.x - age * 0.05)).r;
		float round = smoothstep(1.0, 0.0, length(UV));
		ALPHA = round * smoothstep(0.2, 0.75, cloud) * smoothstep(0.0, 0.2, age) * pow(1.0 - age, 1.3) * 0.34 * clamp(behind / 0.5, 0.0, 1.0) * smoothstep(0.4, 1.6, length(VERTEX));
	}
	if (ALPHA < 0.004) discard;
	ALBEDO = color;
	EMISSION = color * zone_light * 0.14;
	ROUGHNESS = 1.0;
}
