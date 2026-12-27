shader_type spatial;
render_mode cull_disabled, specular_schlick_ggx;
#include "res://Shaders/moving.gdshaderinc"
uniform float wet = 0.0; // thick liquid: it shines, and the painted folds catch the light
uniform float glow = 0.0; // lit from within, like a plasma lamp
uniform float embers = 0.0; // lit from within, only where it is red
uniform sampler3D noise_tex : repeat_enable, filter_linear;

varying vec3 world;

void vertex() {
	world = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
}

void fragment() {
	vec3 paint = moving(UV).rgb;
	ALBEDO = paint;
	ROUGHNESS = 1.0;
	SPECULAR = 0.0;
	if (wet > 0.0) {
		const vec3 GRAY = vec3(0.3, 0.6, 0.1);
		float here = dot(paint, GRAY);
		vec2 rise = vec2(dot(moving(UV + vec2(0.012, 0.0)).rgb, GRAY), dot(moving(UV + vec2(0.0, 0.012)).rgb, GRAY)) - here;
		// Which way the picture runs over the surface, from the surface itself.
		vec3 px = dFdx(VERTEX), py = dFdy(VERTEX);
		vec2 ux = dFdx(UV), uy = dFdy(UV);
		vec3 across = px * uy.y - py * ux.y, down = py * ux.x - px * uy.x;
		float size = max(length(across), length(down));
		float turn = sign(ux.x * uy.y - ux.y * uy.x);
		float near = 1.0 - smoothstep(20.0, 120.0, length(VERTEX));
		if (size > 0.0) NORMAL = normalize(NORMAL - (across * rise.x + down * rise.y) * turn / size * 6.0 * wet * near);
		ROUGHNESS = mix(0.75, 0.32, wet * (0.4 + 0.6 * near));
		SPECULAR = 0.4 * wet;
	}
	if (glow > 0.0) {
		// A second, larger cloud drifts behind the first, so the light churns inside the lamp.
		vec3 behind = moving(UV * 0.55 + vec2(0.31, 0.017 * TIME)).rgb;
		ALBEDO = paint * 0.15;
		EMISSION = paint * mix(vec3(0.12), vec3(1.0), smoothstep(0.15, 0.85, behind)) * glow;
	}
	if (embers > 0.0) {
		// Heat wanders through the bed, so that one part flares up while another dims.
		float draft = texture(noise_tex, world * 0.45 + vec3(0.0, TIME * 0.16, TIME * 0.05)).r;
		float hot = smoothstep(0.04, 0.25, paint.r - paint.b);
		EMISSION += (paint + vec3(0.10, 0.012, 0.0)) * hot * embers * mix(0.35, 1.7, smoothstep(0.3, 0.7, draft));
	}
}
