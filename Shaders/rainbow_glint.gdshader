shader_type spatial;
render_mode unshaded, blend_add, cull_disabled, depth_draw_never, shadows_disabled, fog_disabled;

// Fine sparkles inside a rainbow. Each drifts slowly along the arc and lights up for a moment now and then.
global uniform vec3 zone_light;
global uniform float zone_haze;
uniform sampler2D edges : repeat_disable, filter_linear; // inner edge, outer edge and strength for each direction, in picture widths
uniform sampler2D ramp : repeat_disable, filter_linear;
uniform float band = 1.0;
uniform float middle = 0.5;
uniform float aspect = 0.5;
const float SPILL = 0.3;

varying flat vec3 tint;

void vertex() {
	vec4 own = INSTANCE_CUSTOM;
	float along = fract(own.x + TIME * mix(0.0008, 0.003, own.w));
	vec3 edge = textureLod(edges, vec2(along, 0.5), 0.0).rgb;
	float across = mix(0.04, 0.96, own.y);
	float r = mix(edge.x, edge.y, across), a = along * PI;
	vec3 at = vec3((middle + cos(a) * r) * 2.0 - 1.0, sin(a) * r / aspect, (own.z - 0.5) * 1.1);
	// Dark most of the time, so only some are lit at once.
	float flash = pow(max(sin(TIME * mix(0.5, 1.3, fract(own.w * 7.3)) + own.w * 91.0), 0.0), 14.0) * edge.z;

	vec4 view = VIEW_MATRIX * MODEL_MATRIX * vec4(at, 1.0);
	float away = length(view.xyz);
	float wide = band * mix(0.008, 0.02, own.z) * (0.6 + 0.4 * flash);
	// Never smaller than a pixel or so, only fainter, or it would flicker when far away.
	float least = 1.6 * away * 2.0 / (VIEWPORT_SIZE.y * PROJECTION_MATRIX[1][1]) * sign(PROJECTION_MATRIX[1][1]);
	float grown = max(wide, abs(least));
	flash *= wide / grown * exp(-away * zone_haze) * smoothstep(0.3, 1.5, away);
	view.xy += VERTEX.xy * (flash > 0.01 ? grown : 0.0);
	POSITION = PROJECTION_MATRIX * view;
	vec3 hue = textureLod(ramp, vec2((across + SPILL) / (1.0 + 2.0 * SPILL), 0.5), 0.0).rgb;
	tint = mix(hue, vec3(1.0), 0.65) * flash * mix(0.5, 2.2, clamp(zone_light.g, 0.0, 1.0));
}

void fragment() {
	vec2 p = UV * 2.0 - 1.0;
	float d = dot(p, p);
	if (d >= 1.0) discard;
	// A small bright point with four faint rays.
	float shine = exp(-d * 22.0) + 0.45 * exp(-abs(p.x) * 5.0 - abs(p.y) * 26.0) + 0.45 * exp(-abs(p.y) * 5.0 - abs(p.x) * 26.0);
	ALBEDO = tint * shine * (1.0 - d);
}
