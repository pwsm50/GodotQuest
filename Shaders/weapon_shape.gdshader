shader_type spatial;
render_mode skip_vertex_transform, unshaded, blend_mix, cull_disabled, depth_draw_always, shadows_disabled, fog_disabled;

// The solid little things that come off an epic weapon: notes, leaves, drops and stones. A mesh holds several kinds, told apart
// by UV2.x, and each particle shows one of them.
global uniform vec3 zone_light;
global uniform float zone_haze;
uniform float glow = 0.8;     // light of its own, or else that of the hour
uniform float gloss = 0.5;
uniform float facing = 0.0;   // 1 keeps the front to the camera, rocking a little, so that a note can be read
uniform float clear = 0.0;    // see-through in the middle, like water

varying flat vec3 hue;
varying flat float shown;
varying vec3 normal;

void vertex() {
	float seed = INSTANCE_CUSTOM.x;
	hue = COLOR.rgb;
	shown = COLOR.a;
	vec3 at = abs(UV2.x - INSTANCE_CUSTOM.z) < 0.5 ? VERTEX : vec3(0.0);
	float big = length(MODEL_MATRIX[0].xyz);
	mat3 pose = mat3(MODEL_MATRIX);
	if (facing > 0.5) {
		float rock = sin(TIME * 1.6 + seed * 60.0) * 0.75, lean = sin(TIME * 1.1 + seed * 90.0) * 0.3;
		vec3 back = normalize(CAMERA_POSITION_WORLD - MODEL_MATRIX[3].xyz + vec3(1e-4, 0.0, 0.0));
		vec3 side = normalize(cross(vec3(0.0, 1.0, 0.0), vec3(back.x, 0.0, back.z) + vec3(1e-4, 0.0, 0.0)));
		vec3 front = cross(side, vec3(0.0, 1.0, 0.0));
		vec3 right = side * cos(rock) + front * sin(rock);
		vec3 up = vec3(0.0, 1.0, 0.0) * cos(lean) + right * sin(lean);
		right = right * cos(lean) - vec3(0.0, 1.0, 0.0) * sin(lean);
		pose = mat3(right, up, cross(right, up)) * big;
	}
	vec3 world = pose * at + MODEL_MATRIX[3].xyz;
	normal = normalize(pose * NORMAL);
	VERTEX = (VIEW_MATRIX * vec4(world, 1.0)).xyz;
}

void fragment() {
	vec3 look = normalize((INV_VIEW_MATRIX * vec4(VERTEX, 0.0)).xyz);
	vec3 n = normalize(normal);
	if (dot(n, look) > 0.0) n = -n;
	float rim = pow(1.0 - abs(dot(n, look)), 2.5);
	float lit = 0.62 + 0.38 * dot(n, normalize(vec3(0.35, 0.8, 0.45)));
	float shine = pow(max(dot(reflect(look, n), normalize(vec3(0.3, 0.85, 0.4))), 0.0), 24.0) * gloss;
	vec3 light = mix(zone_light, vec3(1.0), glow);
	ALBEDO = (hue * lit * light * (1.0 + 0.3 * glow) + mix(hue, vec3(1.0), 0.35) * (rim * 0.5 * glow + shine)) * exp(-length(VERTEX) * zone_haze);
	ALPHA = shown * mix(1.0, clamp(0.35 + rim + shine, 0.0, 1.0), clear);
}
