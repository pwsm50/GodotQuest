shader_type spatial;
render_mode cull_disabled, diffuse_lambert, specular_disabled;
// The ribs of the shrine: EverQuest's own stone, with runes cut into the middle of each rib and power that climbs to the orb.
// CUSTOM0: meters beside the middle of the rib, meters over the foot, which rib, how far up from 0 to 1.
#include "res://Shaders/ward.gdshaderinc"
uniform sampler2D painted : source_color, repeat_enable, filter_linear_mipmap_anisotropic;
uniform vec3 color = vec3(0.30, 0.58, 1.0);
uniform float rune_size = 0.8;
uniform float power = 1.0;

varying vec4 place;
varying float outward;

void vertex() {
	place = CUSTOM0;
	outward = dot(normalize(vec3(VERTEX.x, 0.0, VERTEX.z) + vec3(1e-4)), NORMAL);
}

void fragment() {
	vec4 stone = texture(painted, UV);
	float up = place.w;
	// A pulse leaves the ground with every breath and fades into the orb. Each rib is a little late.
	float wave = fract(TIME / 7.0 + place.z * 0.17 - up * 0.72);
	float pulse = pow(wave, 6.0) * smoothstep(1.0, 0.97, wave);
	float lit = 0.35 + 0.35 * breath + 1.9 * pulse;
	ALBEDO = stone.rgb;
	// Runes, one above the other.
	vec2 cell = vec2(place.x / rune_size + 0.5, place.y / (rune_size * 1.3));
	float row = floor(cell.y);
	vec2 in_cell = vec2(cell.x, fract(cell.y));
	float letter = rune(in_cell, row + place.z * 31.0, 0.03) * smoothstep(0.05, 0.12, up) * smoothstep(0.99, 0.9, up);
	float awake = 0.35 + 0.65 * smoothstep(0.35, 0.7, noise(vec3(row * 0.37, place.z * 0.21, TIME * 0.03)));
	// Hair-thin cracks that shine near the runes.
	float crack = threads(vec3(place.x, place.y, place.z * 3.0) * 0.12, 34.0) * smoothstep(rune_size * 1.9, 0.0, abs(place.x)) * 0.22;
	float glow = (letter * awake * (0.8 + lit) + crack * lit) * smoothstep(-0.1, 0.35, abs(outward));
	ALBEDO *= 1.0 - 0.6 * clamp(letter, 0.0, 1.0);
	EMISSION = color * glow * 1.5 * power;
	ROUGHNESS = 1.0;
	if (!FRONT_FACING) NORMAL = -NORMAL;
}
