shader_type sky;

// The plain gradient behind everything, which also lights the zone. It must not use TIME or lights: either would make the
// renderer light the zone anew in every frame. Clouds, sun, moon and stars are in sky_dome.gdshader.
uniform vec3 top : source_color = vec3(0.24, 0.43, 0.70);
uniform vec3 horizon : source_color = vec3(0.74, 0.80, 0.84);
uniform vec3 ground : source_color = vec3(0.18, 0.20, 0.19);
uniform vec3 ground_horizon : source_color = vec3(0.56, 0.58, 0.55);

void sky() {
	float up = 1.0 - acos(clamp(EYEDIR.y, -1.0, 1.0)) / (PI * 0.5);
	vec3 c = up >= 0.0 ? mix(horizon, top, 1.0 - pow(1.0 - up, 1.0 / 0.12)) : mix(ground_horizon, ground, 1.0 - pow(1.0 + up, 1.0 / 0.08));
	// Night skies are so dark that the steps between two shades would show.
	COLOR = c + (fract(52.9829189 * fract(dot(FRAGCOORD.xy, vec2(0.06711056, 0.00583715)))) - 0.5) / 400.0;
}
