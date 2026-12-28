// The sheet of clouds, for whoever draws it and whatever it hides.
float cloud_at(sampler2D noise, vec3 dir, vec2 stretch, float time) {
	vec2 at = dir.xz / (dir.y + 0.12) * stretch;
	vec2 drift = vec2(0.0021, 0.0008) * time;
	return texture(noise, at * 0.11 + drift).r * 0.62 + texture(noise, at * 0.37 + drift * 2.3).r * 0.28 + texture(noise, at * 1.1 - drift * 2.0).r * 0.10;
}

float cloud_edge(float cover) {
	return mix(0.74, 0.22, cover);
}

float cloud_solid(float n, float edge, float up) {
	return smoothstep(edge, edge + 0.20, n) * smoothstep(0.02, 0.22, up);
}
