// Molten rock: plates of dark crust drifting on a glowing melt. World space drives everything, as in water.gdshader.

uniform sampler2D plates : repeat_enable, filter_linear_mipmap_anisotropic; // dark along the seams between plates
uniform sampler2D clouds : repeat_enable, filter_linear_mipmap;
uniform float fall_speed = 0.0;
uniform float heat = 1.0;

varying vec3 world;

void vertex() {
	world = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
#ifdef OVER_GROUND
	// Clear of the ground it is a copy of, more so from afar, where depth is coarse.
	vec3 to = CAMERA_POSITION_WORLD - world;
	VERTEX += NORMAL * 0.015 + normalize(to) * min(0.12, length(to) * 0.0009);
#endif
}

// Deep red through orange to a hot yellow in the middle of the widest cracks.
vec3 glow(float t) {
	vec3 c = mix(vec3(0.006, 0.0008, 0.0), vec3(0.32, 0.016, 0.001), smoothstep(0.05, 0.42, t));
	c = mix(c, vec3(1.0, 0.13, 0.008), smoothstep(0.4, 0.72, t));
	return mix(c, vec3(1.7, 0.62, 0.09), smoothstep(0.74, 1.0, t));
}

void melt(vec3 eye, out vec3 crust, out vec3 light, out float rough, out vec2 slope) {
	// The way the surface itself faces: the stored normals of these models are unreliable.
	vec3 face = normalize(cross(dFdx(world), dFdy(world)));
	// Lava falls, and the steep sides of a pool, run down.
	bool steep = fall_speed > 0.0 || abs(face.y) < 0.4;
	vec2 p = steep ? vec2(abs(face.x) * 1.05 > abs(face.z) ? world.z : world.x, world.y * 0.4 + max(fall_speed, 0.4) * TIME) : world.xz + vec2(0.10, 0.06) * TIME;
	float far = smoothstep(40.0, 260.0, distance(world, eye));

	// Slow eddies bend everything above them.
	vec2 eddy = vec2(texture(clouds, p * 0.017 + vec2(0.0021, -0.0016) * TIME).r, texture(clouds, p.yx * 0.021 + vec2(0.43, 0.17) - vec2(0.0013, 0.0019) * TIME).r) - 0.5;
	float flicker = texture(clouds, p * 0.07 + eddy * 0.5 - vec2(0.006, 0.004) * TIME).r;
	vec2 bent = p + eddy * 8.0 + (flicker - 0.5) * 1.4;
	float grain = texture(clouds, bent * 0.45).r;
	float big = texture(plates, bent * 0.045).r + (grain - 0.5) * 0.16;
	float small = texture(plates, bent * 0.19 + 0.37).r + (grain - 0.5) * 0.22;

	// Some stretches lie open, others are nearly closed over.
	float open = smoothstep(0.45, 0.85, texture(clouds, p * 0.0085 + 0.21).r * 0.6 + (eddy.x + 0.5) * 0.4);
	if (steep) open = max(open, 0.55);
	float seam = 1.0 - smoothstep(0.0, 0.17 + 0.25 * open, big);
	float hair = 1.0 - smoothstep(0.0, 0.13 + 0.15 * open, small);
	float t = seam * (0.62 + 0.42 * flicker) + hair * (0.16 + 0.36 * open) * (0.4 + flicker) + open * 0.42 * flicker;
	t *= 0.94 + 0.06 * sin(TIME * 0.7 + flicker * 12.0);
	// Far away the seams are too fine to see and only their light is left.
	t = mix(t, 0.34 + 0.22 * open + 0.12 * flicker, far * 0.6);
	t = clamp(t * heat, 0.0, 1.0);

	float cold = 1.0 - smoothstep(0.15, 0.5, t);
	crust = vec3(0.026, 0.021, 0.020) * (0.5 + 0.9 * grain) * cold;
	light = glow(t);
	rough = mix(0.45, 0.9, grain);
	// The crust is lumpy: how steeply the grain rises, in the two directions of the surface.
	vec2 lump = vec2(texture(clouds, bent * 0.45 + vec2(0.02, 0.0)).r, texture(clouds, bent * 0.45 + vec2(0.0, 0.02)).r) - grain;
	slope = steep ? vec2(0.0) : lump * 3.0 * cold * (1.0 - far);
}
