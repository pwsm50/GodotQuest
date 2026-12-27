shader_type spatial;
render_mode unshaded, cull_disabled, depth_draw_never, shadows_disabled;

// Rain or snow in a box that travels with the camera. Every drop is a thin card whose place follows from its number and
// the time, so nothing is computed on the processor. A map of the highest surfaces keeps it out of houses and caves.
global uniform vec3 zone_light;
uniform sampler2D roof_tex : filter_nearest, repeat_disable;
uniform vec2 roof_from = vec2(0.0);
uniform vec2 roof_size = vec2(1.0);
uniform vec3 box = vec3(30.0, 18.0, 30.0);
uniform vec3 fall = vec3(1.5, -19.0, 0.8);
uniform float amount = 0.0; // the share of the drops that is shown
uniform float snow = 0.0;
uniform vec3 rain_color = vec3(0.62, 0.70, 0.80);

varying float fade;

void vertex() {
	vec3 seed = VERTEX;
	float own = fract(seed.x * 91.7 + seed.z * 37.3);
	vec3 way = fall * (0.85 + 0.3 * own);
	vec3 at = seed * box + way * TIME;
	if (snow > 0.5) at.xz += vec2(sin(TIME * (0.6 + own) + own * 40.0), cos(TIME * (0.5 + own) + own * 70.0)) * 0.5;
	vec3 eye = CAMERA_POSITION_WORLD;
	at = eye + mod(at - eye, box) - box * 0.5;
	vec2 spot = (at.xz - roof_from) / roof_size;
	bool outside = any(lessThan(spot, vec2(0.0))) || any(greaterThan(spot, vec2(1.0)));
	float roof = outside ? -1e9 : textureLod(roof_tex, spot, 0.0).r;
	vec3 off = abs(at - eye) / (box * 0.5);
	float reach = distance(at, eye);
	fade = smoothstep(1.0, 0.75, max(off.x, max(off.y, off.z))) * smoothstep(0.5, 1.6, reach);
	if (UV2.x > amount || at.y < roof || fade <= 0.0) {
		POSITION = vec4(2.0, 2.0, 2.0, 1.0);
	} else {
		vec3 gaze = normalize(at - eye);
		vec3 along = snow > 0.5 ? INV_VIEW_MATRIX[1].xyz * 0.022 : normalize(way) * 0.32;
		vec3 across = snow > 0.5 ? INV_VIEW_MATRIX[0].xyz * 0.022 : normalize(cross(along, gaze)) * max(0.004, reach * 0.0007);
		vec2 corner = UV * 2.0 - 1.0;
		POSITION = PROJECTION_MATRIX * (VIEW_MATRIX * vec4(at + across * corner.x + along * corner.y, 1.0));
	}
}

void fragment() {
	vec2 p = UV * 2.0 - 1.0;
	ALBEDO = mix(rain_color, vec3(0.95, 0.97, 1.0), snow) * (zone_light * 0.9 + 0.06);
	ALPHA = fade * mix((1.0 - p.y * p.y) * (1.0 - p.x * p.x) * 0.30, smoothstep(1.0, 0.3, length(p)) * 0.9, snow);
}
