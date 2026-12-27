// Shared by the flame and fire wall shaders.
uniform sampler3D noise_tex : repeat_enable, filter_linear;
uniform sampler2D depth_tex : hint_depth_texture, repeat_disable, filter_nearest;
uniform float brightness = 1.45;
uniform float fog_density = 0.0009;

// Ember to white-hot in the fire's own hue, so blue, green and red fires work too.
vec3 fire_color(vec3 hue, float heat) {
	vec3 ember = hue * hue * 0.3;
	vec3 hot = pow(hue, vec3(0.42));
	vec3 c = mix(ember, hue, smoothstep(0.0, 0.5, heat));
	return mix(c, hot * 1.3, smoothstep(0.5, 1.05, heat));
}

// View-space distance to whatever is drawn behind this pixel.
float scene_distance(vec2 uv, mat4 inv_projection) {
	vec4 p = inv_projection * vec4(uv * 2.0 - 1.0, max(texture(depth_tex, uv).r, 1e-7), 1.0);
	return length(p.xyz / p.w);
}

// Breaks up the step pattern without needing temporal smoothing.
float step_jitter(vec2 pixel) {
	return fract(52.9829189 * fract(dot(pixel, vec2(0.06711056, 0.00583715))));
}
