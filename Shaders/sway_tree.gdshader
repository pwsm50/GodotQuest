shader_type spatial;
// Trunks in the wind. The same picture as TextureFactory.CreateMaterial for solid ones.
render_mode blend_mix, depth_draw_opaque, cull_back, diffuse_burley, specular_disabled;
#include "res://Shaders/sway.gdshaderinc"

uniform vec4 albedo : source_color = vec4(1.0);
uniform sampler2D painted : source_color, filter_linear_mipmap_anisotropic, repeat_enable, hint_default_white;

void vertex() {
	VERTEX = swayed(VERTEX, CUSTOM0.xy);
}

void fragment() {
	vec4 color = texture(painted, UV) * albedo;
	ALBEDO = color.rgb;
	METALLIC = 0.0;
	ROUGHNESS = 1.0;
	SPECULAR = 0.0;
}
