shader_type spatial;
render_mode cull_disabled, specular_schlick_ggx;

// Zone water: ripples, refraction, colour that deepens with distance through the water, and a soft shoreline.
// World space drives everything, so the baked texture coordinates are not used.

uniform sampler2D screen_tex : hint_screen_texture, repeat_disable, filter_linear_mipmap;
uniform sampler2D depth_tex : hint_depth_texture, repeat_disable, filter_nearest;
uniform sampler2D ripple_a : hint_normal, repeat_enable, filter_linear_mipmap_anisotropic;
uniform sampler2D ripple_b : hint_normal, repeat_enable, filter_linear_mipmap_anisotropic;
uniform sampler2D foam_tex : repeat_enable, filter_linear_mipmap;
global uniform vec3 zone_light;
uniform vec3 deep_color : source_color = vec3(0.02, 0.13, 0.17);
uniform vec3 absorption = vec3(0.42, 0.16, 0.12);
uniform float ripple_strength = 0.16;
uniform float fall_speed = 0.0;
// Water that runs along the painting instead of straight down, for streams that bend and slope: how many pictures it runs a second.
uniform float painted_flow = 0.0;
uniform sampler2DArray painting : source_color, repeat_enable, filter_linear_mipmap_anisotropic; // its 16 frames, 100 ms each

varying vec3 world;
varying vec3 face;

void vertex() {
	world = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
	face = normalize((MODEL_MATRIX * vec4(NORMAL, 0.0)).xyz);
}

// Distance from the camera to whatever is drawn at a screen position.
float scene_distance(vec2 uv, mat4 inv_projection) {
	vec4 p = inv_projection * vec4(uv * 2.0 - 1.0, texture(depth_tex, uv).r, 1.0);
	return length(p.xyz / p.w);
}

void fragment() {
	bool falling = fall_speed > 0.0;
	bool below = !falling && CAMERA_POSITION_WORLD.y < world.y;
	float surface_distance = length(VERTEX);

	vec3 up = falling ? normalize(vec3(face.x, 0.0, face.z) + vec3(0.0001)) : vec3(0.0, 1.0, 0.0);
	vec3 side = falling ? normalize(cross(vec3(0.0, 1.0, 0.0), up)) : vec3(1.0, 0.0, 0.0);
	vec3 along = falling ? vec3(0.0, 1.0, 0.0) : vec3(0.0, 0.0, 1.0);
	vec2 flat_uv = vec2(dot(world, side), dot(world, along));
	vec2 drift = falling ? vec2(0.0, fall_speed * TIME) : vec2(0.0);
	vec2 stretch = falling ? vec2(1.0, 0.25) : vec2(1.0);

	vec2 slope = (texture(ripple_a, (flat_uv * 0.045 + drift * 0.045) * stretch + vec2(0.011, 0.007) * TIME).xy
		+ texture(ripple_b, (flat_uv * 0.13 + drift * 0.13) * stretch - vec2(0.013, 0.021) * TIME).xy
		+ texture(ripple_a, (flat_uv.yx * 0.31 + drift.yx * 0.31) * stretch.yx + vec2(-0.03, 0.026) * TIME).xy * 0.6) - vec2(1.3);
	vec2 run = UV - vec2(0.0, painted_flow * TIME);
	if (painted_flow > 0.0) {
		// Whole numbers only, because the painting starts over at every whole coordinate.
		up = normalize(cross(dFdx(world), dFdy(world))); // the stored normals of these models are unreliable
		if (dot(up, INV_VIEW_MATRIX[3].xyz - world) < 0.0) up = -up;
		side = normalize(cross(vec3(0.0, 1.0, 0.0), up) + vec3(0.0001, 0.0, 0.0));
		along = cross(up, side);
		slope = texture(ripple_a, run * vec2(3.0, 1.0)).xy + texture(ripple_b, run * vec2(7.0, 2.0) - vec2(0.0, painted_flow * TIME)).xy
			+ texture(ripple_a, run * vec2(13.0, 4.0) - vec2(0.0, painted_flow * 2.0 * TIME)).xy * 0.6 - vec2(1.3);
	}
	// Fine ripples turn into noise far away.
	slope *= ripple_strength * mix(1.0, 0.25, smoothstep(30.0, 350.0, surface_distance));
	vec3 bumpy = normalize(up + side * slope.x + along * slope.y);
	if (below) bumpy = -bumpy;
	if (falling && dot(bumpy, INV_VIEW_MATRIX[3].xyz - world) < 0.0) bumpy = -bumpy;
	NORMAL = normalize((VIEW_MATRIX * vec4(bumpy, 0.0)).xyz);

	float straight = scene_distance(SCREEN_UV, INV_PROJECTION_MATRIX) - surface_distance;
	vec2 bent_uv = SCREEN_UV + slope * 0.22 * clamp(straight * 0.5, 0.0, 1.0) / max(1.0, surface_distance * 0.12);
	float through = scene_distance(bent_uv, INV_PROJECTION_MATRIX) - surface_distance;
	// Something in front of the water must not smear into it.
	if (through < 0.0) { bent_uv = SCREEN_UV; through = straight; }
	through = max(through, 0.0);
	vec3 deep = deep_color * zone_light;
	vec3 behind = textureLod(screen_tex, bent_uv, 0.0).rgb;

	float facing = clamp(dot(NORMAL, VIEW), 0.0, 1.0);
	float mirror = 0.02 + 0.98 * pow(1.0 - facing, 5.0);
	vec3 body;
	if (below) {
		// Outside a cone straight up the surface mirrors the depths.
		float window = smoothstep(0.55, 0.75, facing);
		body = mix(deep * 1.4, behind * 0.9 + deep * 0.2, window);
		mirror = 0.0;
	} else {
		vec3 clear = exp(-absorption * min(through, 60.0));
		body = behind * clear + deep * (1.0 - clear);
	}

	float speckle = texture(foam_tex, flat_uv * 0.35 * stretch + drift * 0.09 + slope * 0.4).r;
	float edge = below ? 0.0 : 1.0 - smoothstep(0.05, 0.55, straight);
	float foam = edge * smoothstep(0.42, 0.62, speckle + edge * 0.25) * 0.4;
	if (painted_flow > 0.0) {
		// The streaks of the painting are the foam. From one frame to the next they slide down a little, so both are moved to meet halfway.
		float at = mod(TIME * 10.0, 16.0);
		float part = fract(at);
		vec2 slide = vec2(0.0, 6.0 / 256.0);
		vec3 streaks = mix(texture(painting, vec3(UV - slide * part, floor(at))).rgb, texture(painting, vec3(UV + slide * (1.0 - part), mod(floor(at) + 1.0, 16.0))).rgb, part);
		float spray = texture(foam_tex, run * vec2(9.0, 3.0) - vec2(0.0, painted_flow * 2.0 * TIME)).r;
		float steep = 1.0 - smoothstep(0.5, 0.97, abs(up.y));
		float white = dot(streaks, vec3(0.45, 0.4, 0.15)) * mix(0.75, 1.25, spray);
		foam = max(foam * 0.4, smoothstep(0.015, 0.30, white) * mix(0.45, 0.85, steep));
		mirror *= 0.4;
	} else if (falling) foam = max(foam, smoothstep(0.45, 0.7, speckle) * 0.6);

	ALBEDO = vec3(foam);
	EMISSION = body * (1.0 - mirror) * (1.0 - foam);
	ROUGHNESS = mix(0.06, 0.6, foam);
	SPECULAR = below ? 0.0 : 0.5;
	METALLIC = 0.0;
	// Fade the last few centimetres so the shoreline has no hard cut.
	ALPHA = below ? 1.0 : smoothstep(0.0, 0.08, straight);
}
