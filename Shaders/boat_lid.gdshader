shader_type spatial;
render_mode unshaded, cull_disabled, depth_draw_never, shadows_disabled, fog_disabled;
stencil_mode write, compare_always, 1;

// An invisible sheet across the inside of a small boat, just over the water. The water is not drawn where this one was.

void fragment() {
	ALBEDO = vec3(0.0);
	ALPHA = 0.0;
}
