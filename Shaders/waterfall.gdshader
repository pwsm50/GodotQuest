shader_type spatial;
render_mode cull_disabled, depth_draw_never, shadows_disabled;

// Falling water: thin and clear at the crest, torn into long soft strands that stretch as they get faster, and white where it lands.
// Waterfalls.cs stores in UV how many metres each corner is below the crest and above the landing.

uniform sampler2D foam_tex : repeat_enable, filter_linear_mipmap;
uniform sampler2D ripple_a : hint_normal, repeat_enable, filter_linear_mipmap_anisotropic;
uniform sampler2D ripple_b : hint_normal, repeat_enable, filter_linear_mipmap_anisotropic;
global uniform vec3 zone_light;
uniform vec3 deep_color : source_color = vec3(0.02, 0.13, 0.17);
const float START = 1.6, GRAVITY = 3.2; // calmer than real water, metres and seconds

varying vec3 world;
varying flat vec3 face;

void vertex() {
	world = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
	face = normalize((MODEL_MATRIX * vec4(NORMAL, 0.0)).xyz);
}

float strands(vec2 at) {
	return texture(foam_tex, at).r;
}

void fragment() {
	vec3 out_way = normalize(face);
	if (dot(out_way, INV_VIEW_MATRIX[3].xyz - world) < 0.0) out_way = -out_way;
	vec3 side = normalize(cross(vec3(0.0, 1.0, 0.0), out_way) + vec3(0.00001, 0.0, 0.0));
	// One direction for front and back, or the strands would jump between two sheets.
	if (side.x + side.z * 0.37 < 0.0) side = -side;
	bool flat_top = abs(out_way.y) > 0.8; // where the water runs level before it falls
	float across = flat_top ? world.x : dot(world, side), drop = max(UV.x, 0.0), rise = max(UV.y, 0.0);
	// Seconds since this water left the crest. Counting in time stretches the strands where it is fast.
	float fallen = (sqrt(START * START + 2.0 * GRAVITY * drop) - START) / GRAVITY - TIME;
	if (flat_top) fallen = world.z * 0.6 - TIME * 0.4;

	// The sheet sways a little, more the farther it has come.
	float sway = (texture(foam_tex, vec2(across * 0.03, fallen * 0.05)).r - 0.5) * 0.5 * min(drop * 0.2, 1.0);
	float wide = strands(vec2((across + sway) * 0.07, fallen * 0.09));
	float middle = strands(vec2((across + sway) * 0.24 + 0.31, fallen * 0.16 + 0.17));
	float fine = strands(vec2((across + sway * 0.6) * 0.8 + 0.77, fallen * 0.30));
	float thick = wide * 0.46 + middle * 0.38 + fine * 0.16;
	float torn = smoothstep(0.0, 4.0, drop);
	float white = smoothstep(0.36, 0.88, thick) * mix(0.3, 0.8, torn);
	float landing = 1.0 - smoothstep(0.0, 2.2, rise + (middle - 0.5) * 1.6);
	white = clamp(white + landing * 0.40 * smoothstep(0.25, 0.7, middle), 0.0, 1.0);
	// Between the strands one sees through it.
	float body = mix(0.40, 0.20, torn) + 0.20 * smoothstep(0.3, 0.7, wide);

	vec2 lean = (texture(ripple_a, vec2(across * 0.16, fallen * 0.14)).xy + texture(ripple_b, vec2(across * 0.5, fallen * 0.3)).xy - 1.0) * 0.35;
	NORMAL = normalize((VIEW_MATRIX * vec4(normalize(out_way + vec3(0.0, 0.35, 0.0) + side * lean.x + vec3(0.0, lean.y, 0.0)), 0.0)).xyz);

	float most = max(deep_color.r, max(deep_color.g, deep_color.b));
	vec3 tint = deep_color / max(most, 0.001);
	vec3 foam = mix(vec3(0.54, 0.58, 0.60), vec3(0.54) * tint, 0.35);
	ALBEDO = mix(deep_color * 1.5, foam, white);
	// What little light the zone has shines through it too, so it never turns black.
	EMISSION = ALBEDO * zone_light * mix(0.10, 0.16, white);
	ROUGHNESS = mix(0.5, 0.9, white);
	SPECULAR = 0.12 * (1.0 - white);
	float edge = abs(dot(normalize(VIEW), normalize((VIEW_MATRIX * vec4(out_way, 0.0)).xyz)));
	ALPHA = clamp(mix(body, 0.74, white) * mix(1.25, 1.0, edge), 0.0, 0.92);
}
