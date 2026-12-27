shader_type spatial;
render_mode unshaded, blend_premul_alpha, cull_back, depth_draw_never, shadows_disabled, fog_disabled;

// The body of a shadowed man: a trace of shade with a slightly paler edge, both broken up by slow wisps. The shade shows
// against something bright and the edge against something dark, so it is as faint by day as by night.
global uniform vec3 zone_light;
global uniform float zone_haze;
uniform float shade = 0.10;
uniform float edge_shade = 0.10;
uniform float edge_light = 0.017;
uniform float least_light = 0.005; // where the zone has no light at all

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
	// The camera that finds the outline of the target sees only its own layers, and needs the whole shape.
	if ((CAMERA_VISIBLE_LAYERS & 1u) == 0u) {
		ALBEDO = vec3(1.0);
		ALPHA = 1.0;
	} else {
		float rim = smoothstep(0.25, 1.0, 1.0 - abs(dot(normalize(NORMAL), normalize(VIEW))));
		vec3 at = spot * 1.3 + vec3(0.0, -0.35, 0.1) * TIME;
		float wisp = mix(0.45, 1.0, smoothstep(0.25, 0.75, noise(at) * 0.65 + noise(at * 2.3) * 0.35));
		wisp *= exp(-length(VERTEX) * zone_haze);
		ALPHA = (shade + edge_shade * rim) * wisp;
		ALBEDO = (zone_light * edge_light + least_light) * rim * wisp;
	}
}
