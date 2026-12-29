shader_type sky;

// The plain gradient behind everything, which also lights the zone. It must not use TIME or lights: either would make the
// renderer light the zone anew in every frame, and so would a changed uniform. So clouds, sun, moon and stars, which move, come from
// global uniforms and stay out of the light. They belong here and not on a sheet before the sky: hot air, water and ice show a copy
// of the screen that is taken once the sky is drawn, and would hide whatever comes later.
global uniform vec4 sky_sun; // where to, and how bright
global uniform vec4 sky_sun_color; // and the flash of a storm
global uniform vec4 sky_moon; // where to, and how bright
global uniform vec4 sky_cloud_lit; // and how much of the sky is closed
global uniform vec4 sky_cloud_shade; // and the stars
uniform float alive = 0.0; // 0 without all that
uniform sampler2D noise_tex : repeat_enable, filter_linear_mipmap;
uniform sampler2D moon_tex : source_color, repeat_disable, filter_linear_mipmap_anisotropic; // tools/build-moon.py
uniform vec2 stretch = vec2(1.0); // long rows of clouds in some skies
#define sun_dir sky_sun.xyz
#define sun_amount sky_sun.w
#define sun_color sky_sun_color.rgb
#define flash sky_sun_color.a
#define moon_dir sky_moon.xyz
#define moon_amount sky_moon.w
#define cloud_lit sky_cloud_lit.rgb
#define cover sky_cloud_lit.a
#define cloud_shade sky_cloud_shade.rgb
#define stars sky_cloud_shade.a
#include "res://Shaders/heavens.gdshaderinc"

uniform vec3 top : source_color = vec3(0.24, 0.43, 0.70);
uniform vec3 horizon : source_color = vec3(0.74, 0.80, 0.84);
uniform vec3 ground : source_color = vec3(0.18, 0.20, 0.19);
uniform vec3 ground_horizon : source_color = vec3(0.56, 0.58, 0.55);

void sky() {
	float up = 1.0 - acos(clamp(EYEDIR.y, -1.0, 1.0)) / (PI * 0.5);
	vec3 c = up >= 0.0 ? mix(horizon, top, 1.0 - pow(1.0 - up, 1.0 / 0.12)) : mix(ground_horizon, ground, 1.0 - pow(1.0 + up, 1.0 / 0.08));
	// Night skies are so dark that the steps between two shades would show.
	COLOR = c + (fract(52.9829189 * fract(dot(FRAGCOORD.xy, vec2(0.06711056, 0.00583715)))) - 0.5) / 400.0;
	if (!AT_CUBEMAP_PASS && alive > 0.0) {
		vec4 seen = heavens(EYEDIR);
		// Laid over the sky after its fog. Light that hides nothing needs a trace of cover to be added at all.
		float over = max(seen.a, 0.001);
		FOG = vec4(seen.rgb / over, over);
	}
}
