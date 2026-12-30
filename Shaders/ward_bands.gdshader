shader_type spatial;
render_mode unshaded, blend_add, cull_disabled, depth_draw_never, shadows_disabled;
// The bands on the ribs of the shrine. EverQuest adds them to the stone as light, so black is clear. The pulse is the one of ward_stone.gdshader.
#include "res://Shaders/ward.gdshaderinc"
uniform sampler2D painted : source_color, repeat_enable, filter_linear_mipmap_anisotropic;
uniform vec3 color = vec3(0.30, 0.58, 1.0);
uniform float power = 1.0;

varying vec4 place;

void vertex() { place = CUSTOM0; }

void fragment() {
	vec3 own = texture(painted, UV).rgb;
	float wave = fract(TIME / 7.0 + place.z * 0.17 - place.w * 0.72);
	float pulse = pow(wave, 6.0) * smoothstep(1.0, 0.97, wave);
	float bright = max(own.r, max(own.g, own.b));
	float crawl = 0.5 + 1.0 * noise(vec3(place.x * 0.11 + TIME * 0.05, place.y * 0.2, place.z));
	ALBEDO = (own * 0.8 + mix(color, vec3(0.8, 0.95, 1.0), bright * pulse) * bright * bright) * (0.65 + 0.4 * breath + 2.0 * pulse) * crawl * power;
}
