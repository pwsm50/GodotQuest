shader_type spatial;
render_mode unshaded, blend_premul_alpha, cull_disabled, depth_draw_never, shadows_disabled, fog_disabled;

// Clouds, sun, moon and stars of a zone that is only seen through a wormhole. The zone on screen has them in zone_sky.gdshader,
// from values that all shaders share. This is a sheet over the sky with values of its own.

uniform sampler2D noise_tex : repeat_enable, filter_linear_mipmap;
uniform vec3 sun_dir = vec3(0.0, 1.0, 0.0);
uniform vec3 sun_color : source_color = vec3(1.0, 0.9, 0.7);
uniform float sun_amount = 1.0;
uniform vec3 moon_dir = vec3(0.0, -1.0, 0.0);
uniform float moon_amount = 0.0;
uniform sampler2D moon_tex : source_color, repeat_disable, filter_linear_mipmap_anisotropic; // tools/build-moon.py
uniform float stars = 0.0;
uniform vec3 cloud_lit : source_color = vec3(1.0);
uniform vec3 cloud_shade : source_color = vec3(0.6);
uniform float cover = 0.45; // 0 clear, 1 closed
uniform vec2 stretch = vec2(1.0); // long rows of clouds in some skies
uniform float flash = 0.0;

#include "res://Shaders/heavens.gdshaderinc"

void vertex() {
	POSITION = vec4(VERTEX.xy * 2.0, 0.0, 1.0);
}

void fragment() {
	vec4 far = INV_PROJECTION_MATRIX * vec4(SCREEN_UV * 2.0 - 1.0, 1.0, 1.0);
	vec3 dir = normalize(mat3(INV_VIEW_MATRIX) * (far.xyz / far.w));
	vec4 seen = heavens(dir);
	ALBEDO = seen.rgb;
	ALPHA = seen.a;
}
