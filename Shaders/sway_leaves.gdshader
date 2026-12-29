shader_type spatial;
// Leaves in the wind. The same picture as TextureFactory.CreateMaterial for pictures with holes.
render_mode blend_mix, depth_draw_opaque, cull_disabled, diffuse_burley, specular_disabled;
#include "res://Shaders/sway.gdshaderinc"

uniform vec4 albedo : source_color = vec4(1.0);
uniform sampler2D painted : source_color, filter_linear_mipmap_anisotropic, repeat_enable, hint_default_white;

void vertex() {
	VERTEX = swayed(VERTEX, CUSTOM0.xy);
}

void fragment() {
	vec4 color = texture(painted, UV) * albedo;
	ALBEDO = color.rgb;
	// ZoneNormals lights all leaves from above. The back of a card must not turn that around: many cards are two in one place,
	// and as they move, now the one and now the other is in front.
	if (!FRONT_FACING) NORMAL = -NORMAL;
	METALLIC = 0.0;
	ROUGHNESS = 1.0;
	SPECULAR = 0.0;
	ALPHA = color.a;
	ALPHA_SCISSOR_THRESHOLD = 0.5;
}
