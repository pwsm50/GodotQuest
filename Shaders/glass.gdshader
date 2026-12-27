shader_type spatial;
render_mode unshaded, cull_back, depth_draw_never, shadows_disabled;
// Dark glass: it dims what is behind it a little, more toward a slanting view, with a soft sheen that moves with the viewer.
// EverQuest models a window as two sheets that face away from each other, so each side shows one of them.
global uniform vec3 zone_light;
uniform sampler2D clouds : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(0.012, 0.011, 0.014);
uniform float dim = 0.42;
uniform sampler2D etching : repeat_enable, filter_linear_mipmap_anisotropic;
uniform float etched = 0.0; // how plainly the painting shows as an etching
uniform vec3 sheen : source_color = vec3(0.62, 0.55, 0.56);

varying vec3 world;
varying vec3 face;

void vertex() {
	world = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
	face = normalize((MODEL_MATRIX * vec4(NORMAL, 0.0)).xyz);
}

void fragment() {
	vec3 ray = normalize(world - CAMERA_POSITION_WORLD);
	vec3 out_side = dot(face, ray) > 0.0 ? -face : face;
	float slant = pow(1.0 - clamp(dot(-ray, out_side), 0.0, 1.0), 4.0);
	vec3 bounce = reflect(ray, out_side);
	vec3 side = normalize(cross(vec3(0.0, 1.0, 0.0), out_side) + vec3(1e-5));
	// Broad slanting streaks, as in EverQuest's painting, but they slide over the pane as the viewer moves.
	float along = dot(world, side), up = world.y;
	float across = along * 0.055 - up * 0.075 + dot(bounce, side) * 0.9 + bounce.y * 0.5;
	float streak = texture(clouds, vec2(across, (along + up) * 0.006)).r;
	streak = smoothstep(0.52, 0.86, streak);
	float shine = 0.05 + 0.20 * streak + 0.45 * slant;
	vec3 lit = sheen * max(zone_light, vec3(0.18)) * shine;
	float cover = clamp(dim + 0.3 * slant, 0.0, 0.8);
	float etch = etched > 0.0 ? etched * smoothstep(0.32, 0.8, dot(texture(etching, UV).rgb, vec3(0.333))) : 0.0;
	lit += sheen * max(zone_light, vec3(0.18)) * etch * 0.5;
	cover = clamp(cover + etch * 0.25, 0.0, 0.8);
	// Alpha blending scales the color by the cover, and the sheen lies on top of the tint.
	ALBEDO = tint + lit / cover * 0.55;
	ALPHA = cover;
}
