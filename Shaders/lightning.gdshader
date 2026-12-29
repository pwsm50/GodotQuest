shader_type spatial;
render_mode unshaded, blend_add, cull_disabled, depth_draw_never, shadows_disabled, fog_disabled;

// A bolt made of ribbons that turn to the eye. NORMAL is the way it runs, UV.x the side, UV.y how far down it is,
// UV2 how wide and how bright. It keeps some pixels of width far away, and shines through the rain more than the land does.
uniform float age = 0.0; // seconds since it struck
uniform float strength = 1.0;
uniform float reveal = 14.0; // how fast it comes down
varying float bright;
varying float down;

void vertex() {
	vec3 at = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
	vec3 gaze = at - CAMERA_POSITION_WORLD;
	float away = length(gaze);
	vec3 side = normalize(cross(NORMAL, gaze) + vec3(1e-5));
	at += side * UV.x * UV2.x * max(5.0, away * 0.016);
	bright = UV2.y * exp(-away * 0.0008);
	down = UV.y;
	POSITION = PROJECTION_MATRIX * (VIEW_MATRIX * vec4(at, 1.0));
}

void fragment() {
	if (down > age * reveal) discard;
	float x = abs(UV.x);
	float core = smoothstep(0.17, 0.05, x), glow = pow(1.0 - x, 3.0);
	// Its top is lost in the clouds.
	ALBEDO = (core * vec3(3.4, 3.6, 4.2) + glow * vec3(0.34, 0.42, 0.80)) * bright * strength * smoothstep(0.0, 0.22, down);
}
