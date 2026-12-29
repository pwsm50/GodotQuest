shader_type spatial;
render_mode blend_mix, depth_draw_opaque, cull_back, diffuse_burley, specular_schlick_ggx;

// Somebody under invisibility: their own skin and gear, paler and partly see-through, with a cool edge and slow wisps.
// ghost_depth.gdshader goes first and leaves only the nearest part of the body, or the far arm would show through the chest.
// docs/reference/ghost-look.md
global uniform vec3 zone_light;
uniform sampler2D skin : source_color, hint_default_white, filter_linear_mipmap_anisotropic, repeat_enable;
uniform vec4 tint : source_color = vec4(1.0);
uniform float cutout = 0.0; // parts of the picture with less than this are holes
uniform float roughness = 0.96;
uniform float metallic = 0.0;
uniform float specular = 0.08;
uniform float amount = 1.0; // from 0, as ever, to 1

uniform float solid = 0.74;      // how much of the body stays
uniform float wisp_depth = 0.18; // how much of that the wisps take away
uniform float edge_solid = 0.18;
uniform float edge_light = 0.10;
uniform float least_light = 0.012; // where the zone has no light at all
uniform float paleness = 0.42;
const vec3 COOL = vec3(0.80, 0.98, 1.16);

varying vec3 spot;

float hash(vec3 p) {
	p = fract(p * vec3(0.1031, 0.1030, 0.0973));
	p += dot(p, p.yxz + 33.33);
	return fract((p.x + p.y) * p.z);
}

float noise(vec3 p) {
	vec3 i = floor(p), f = fract(p);
	f = f * f * (3.0 - 2.0 * f);
	return mix(
		mix(mix(hash(i), hash(i + vec3(1, 0, 0)), f.x), mix(hash(i + vec3(0, 1, 0)), hash(i + vec3(1, 1, 0)), f.x), f.y),
		mix(mix(hash(i + vec3(0, 0, 1)), hash(i + vec3(1, 0, 1)), f.x), mix(hash(i + vec3(0, 1, 1)), hash(i + vec3(1, 1, 1)), f.x), f.y), f.z);
}

void vertex() {
	spot = VERTEX + 40.0;
}

void fragment() {
	vec4 own = texture(skin, UV) * tint;
	if (own.a < cutout) discard;
	// Ghosts cast no shadow.
	if (IN_SHADOW_PASS && amount > 0.5) discard;
	ROUGHNESS = roughness;
	METALLIC = metallic;
	SPECULAR = specular;
	ALPHA = 1.0;
	// The camera that finds the outline of the target sees only its own layers, and needs the whole shape.
	if ((CAMERA_VISIBLE_LAYERS & 1u) == 0u) {
		ALBEDO = vec3(1.0);
	} else {
		float rim = smoothstep(0.35, 1.0, 1.0 - abs(dot(normalize(NORMAL), normalize(VIEW))));
		vec3 at = spot * 1.3 + vec3(0.0, -0.35, 0.1) * TIME;
		float wisp = smoothstep(0.25, 0.75, noise(at) * 0.65 + noise(at * 2.3) * 0.35);
		float body = mix(1.0, clamp(solid - wisp_depth * (1.0 - wisp) + edge_solid * rim, 0.0, 1.0), amount);
		vec3 pale = dot(own.rgb, vec3(0.299, 0.587, 0.114)) * COOL;
		ALBEDO = mix(own.rgb, pale, paleness * amount);
		EMISSION = COOL * (zone_light * edge_light + least_light) * rim * mix(0.6, 1.0, wisp) * amount;
		ALPHA = body;
	}
}
