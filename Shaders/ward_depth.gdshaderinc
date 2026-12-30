uniform sampler2D depth_tex : hint_depth_texture, repeat_disable, filter_nearest;

float scene_distance(vec2 uv, mat4 inv_projection) {
	vec4 p = inv_projection * vec4(uv * 2.0 - 1.0, max(texture(depth_tex, uv).r, 1e-7), 1.0);
	return length(p.xyz / p.w);
}
