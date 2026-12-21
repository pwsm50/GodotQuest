shader_type spatial;
// Far-mob LOD shader for Phase 0. Every instance gets a cheap procedural bob/sway/lean driven by
// INSTANCE_CUSTOM.x (phase) and TIME, so hundreds of distant mobs animate in a few MultiMesh draws.
render_mode diffuse_lambert, specular_disabled, cull_disabled;

uniform sampler2D albedo_tex : source_color, filter_linear_mipmap, repeat_disable;
uniform vec3 tint_color : source_color = vec3(1.0, 1.0, 1.0);
uniform float use_texture = 1.0;

void vertex() {
	vec4 custom = INSTANCE_CUSTOM;
	float phase = custom.x;
	float amp = custom.z;
	// Vertical bob (the main visible motion at distance).
	VERTEX.y += sin(TIME * 3.1 + phase) * amp;
	// Small side-to-side sway and forward/back lean around the feet.
	float lean = sin(TIME * 2.3 + phase * 1.7) * 0.05;
	VERTEX.x += sin(TIME * 1.9 + phase) * amp * 0.35 + lean * VERTEX.y;
	VERTEX.z += cos(TIME * 1.4 + phase) * amp * 0.18;
}

void fragment() {
	vec4 tex = texture(albedo_tex, UV);
	ALBEDO = mix(vec3(1.0), tex.rgb, use_texture) * tint_color;
	ALPHA = tex.a;
	ALPHA_SCISSOR_THRESHOLD = 0.5;
	ROUGHNESS = 0.95;
}
