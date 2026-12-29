shader_type spatial;
render_mode unshaded, blend_mix, depth_draw_always, cull_back, shadows_disabled, fog_disabled;

// Draws nothing, but marks where the nearest part of a ghostly body is. ghost.gdshader paints it afterwards.
uniform sampler2D skin : source_color, hint_default_white, filter_linear_mipmap_anisotropic, repeat_enable;
uniform vec4 tint : source_color = vec4(1.0);
uniform float cutout = 0.0;

void fragment() {
	// The camera that finds the outline of the target takes a depth that only see-through parts have for one far away.
	if (IN_SHADOW_PASS || (CAMERA_VISIBLE_LAYERS & 1u) == 0u || texture(skin, UV).a * tint.a < cutout) discard;
	ALBEDO = vec3(0.0);
	ALPHA = 0.0;
}
