shader_type spatial;
render_mode cull_back, specular_schlick_ggx;
stencil_mode write, compare_always, 2; // glows by itself, so daylight_sheet.gdshader leaves it as it is
// Burnt crust, broken into plates, over a core that still glows. EverQuest's own picture makes the fine veins in it.
#include "res://Shaders/meteorite.gdshaderinc"
uniform sampler2D painted : source_color, repeat_enable, filter_linear_mipmap_anisotropic;

void fragment() {
	vec3 face = normalize((INV_VIEW_MATRIX * vec4(NORMAL, 0.0)).xyz);
	vec3 w = sides(face);
	vec3 at = world - foot;
	float height = clamp((at.y - 5.0) / (tall - 5.0), 0.0, 1.0); // the ground covers the lowest meters
	float away = distance(world, CAMERA_POSITION_WORLD);

	float slow = cloudy(at * 0.013 + vec3(0.0, TIME * 0.0022, 0.0), w);
	float patches = cloudy(at * 0.034 - vec3(0.0, TIME * 0.006, 0.0) + 0.31, w);
	float grain = cloudy(at * 0.42, w);
	float pulse = swell(slow * 14.0);
	// Hottest where it lies in the ground, and in patches that wander.
	float hot = clamp(0.38 + 0.52 * pow(1.0 - height, 1.5) + (patches - 0.5) * 1.5 + 0.20 * (pulse - 0.5), 0.0, 1.0);

	vec3 bent = at + (patches - 0.5) * 2.4 + (grain - 0.5) * 0.7;
	float big = broken(bent * 0.038, w);
	float small = broken(bent * 0.125 + 0.37, w);
	float seam = 1.0 - smoothstep(0.0, 0.05 + 0.16 * hot, big + (grain - 0.5) * 0.07);
	float hair = 1.0 - smoothstep(0.0, 0.05 + 0.15 * hot, small + (grain - 0.5) * 0.10);
	vec3 paint = texture(painted, at.zy * 0.11).rgb * w.x + texture(painted, at.xz * 0.11).rgb * w.y + texture(painted, at.xy * 0.11).rgb * w.z;
	float vein = smoothstep(0.10, 0.75, max(paint.r, paint.g));

	float t = seam * (0.52 + 0.48 * hot) + hair * (0.18 + 0.52 * hot) + vein * (0.05 + 0.42 * hot * hot);
	t *= 0.80 + 0.30 * pulse;
	// The rock beside a crack is hot enough to glow a dull red.
	float ember = (1.0 - smoothstep(0.0, 0.42, big)) * hot * 0.44 + smoothstep(0.45, 1.0, hot) * 0.30;
	t = clamp(max(t, ember * (0.6 + 0.7 * grain)), 0.0, 1.0);

	float cold = 1.0 - smoothstep(0.12, 0.45, t);
	// Pale ash gathers on top, where it is coolest.
	float ash = smoothstep(0.45, 0.95, face.y) * smoothstep(0.35, 0.95, grain * 0.5 + patches * 0.6) * (1.0 - hot) * 0.55;
	ALBEDO = mix(vec3(0.030, 0.026, 0.025) * (0.7 + 0.6 * grain), vec3(0.12, 0.112, 0.108), ash) * cold;
	EMISSION = glow(t) * 1.7 + vec3(0.9, 0.55, 0.22) * smoothstep(0.86, 1.0, t) * (0.6 + 0.6 * pulse);
	ROUGHNESS = mix(0.62, 0.95, grain);
	SPECULAR = 0.35;

	// The plates stand out from the cracks. Too fine to see from afar.
	float lift = smoothstep(0.0, 0.16, big) * 0.30 + smoothstep(0.0, 0.14, small) * 0.12 + grain * 0.16;
	vec3 dx = dFdx(world), dy = dFdy(world);
	vec3 r1 = cross(dy, face), r2 = cross(face, dx);
	float det = dot(dx, r1);
	vec3 slope = sign(det) * (dFdx(lift) * r1 + dFdy(lift) * r2);
	vec3 bumped = normalize(abs(det) * face - slope * (1.0 - smoothstep(25.0, 110.0, away)));
	NORMAL = normalize((VIEW_MATRIX * vec4(bumped, 0.0)).xyz);
}
