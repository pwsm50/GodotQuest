shader_type spatial;
render_mode cull_back, depth_draw_always, specular_schlick_ggx;
// A solid chunk of ice with something in it. The view bends where it enters, runs through the chunk to whatever is frozen in it or
// out at the far side, and gathers clouds, cracks and bubbles on the way. Only what the screen already shows can be seen through it.
uniform sampler2D screen_tex : hint_screen_texture, repeat_disable, filter_linear_mipmap;
uniform sampler2D depth_tex : hint_depth_texture, repeat_disable, filter_nearest;
#include "res://Shaders/inside.gdshaderinc"
uniform sampler3D noise_tex : repeat_enable, filter_linear_mipmap;
uniform sampler2D painting : source_color, repeat_enable, filter_linear_mipmap_anisotropic;
global uniform vec3 zone_light;
uniform vec4 planes[48]; // the sides: which way each looks, and how far from the origin it lies
uniform int ends[4]; // where the sides of each chunk end
uniform int chunks = 0;
uniform float dents[4]; // how far the surface of each chunk can lie within its own sides
uniform float frosted_rim = 0.0;
uniform vec3 milk : source_color = vec3(0.72, 0.88, 0.94);
uniform vec3 absorption = vec3(0.20, 0.055, 0.035); // a meter
uniform float bumps = 0.032;
uniform float clouds = 1.0;

const int STEPS = 10;

varying vec3 world;
varying vec3 face;

void vertex() {
	world = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
	face = normalize((MODEL_MATRIX * vec4(NORMAL, 0.0)).xyz);
}

float scene_distance(vec2 uv, mat4 inv_projection) {
	vec4 p = inv_projection * vec4(uv * 2.0 - 1.0, textureLod(depth_tex, uv, 0.0).r, 1.0);
	return length(p.xyz / p.w);
}

// How far a ray goes until it leaves the block, and the side it leaves by.
float way_out(vec3 from, vec3 way, out vec3 side) {
	float reach = 0.0;
	side = -way;
	// Twice, because it can pass from one chunk into another.
	for (int round = 0; round < 2; round++) {
		int first = 0;
		for (int c = 0; c < chunks; c++) {
			float enter = -1e6, leave = 1e6;
			vec3 by = side;
			for (int i = first; i < ends[c]; i++) {
				float slant = dot(planes[i].xyz, way);
				float gap = planes[i].w - dot(planes[i].xyz, from);
				if (abs(slant) < 1e-5) { if (gap < -0.02) enter = 1e6; continue; }
				float at = gap / slant;
				if (slant > 0.0) { if (at < leave) { leave = at; by = planes[i].xyz; } } else enter = max(enter, at);
			}
			first = ends[c];
			if (enter <= reach + 0.03 && leave > max(enter, reach)) { reach = leave; side = by; }
		}
	}
	return reach;
}

// How deep a point lies in the chunk that holds it deepest, below its dents. Below zero is outside of all.
float depth_in(vec3 at) {
	float deepest = -1e6;
	int first = 0;
	for (int c = 0; c < chunks; c++) {
		float own = 1e6;
		for (int i = first; i < ends[c]; i++) own = min(own, planes[i].w - dot(planes[i].xyz, at));
		first = ends[c];
		deepest = max(deepest, own - dents[c]);
	}
	return deepest;
}

// How near a point of the surface is to an edge.
float to_edge(vec3 at, vec3 own) {
	float nearest = 1e6;
	int first = 0;
	for (int c = 0; c < chunks; c++) {
		float inside = 1e6, edge = 1e6;
		for (int i = first; i < ends[c]; i++) {
			float gap = planes[i].w - dot(planes[i].xyz, at);
			inside = min(inside, gap);
			// Sides that hardly turn away from this one are the same worn face.
			float turn = dot(planes[i].xyz, own);
			if (turn < 0.93) edge = min(edge, gap / sqrt(max(1.0 - turn * turn, 0.05)));
		}
		first = ends[c];
		if (inside > -0.01) nearest = min(nearest, edge);
	}
	return max(nearest, 0.0);
}

float noise(vec3 at) { return textureLod(noise_tex, at, 0.0).r; }

vec3 lumps(vec3 at) {
	const float STEP = 0.02;
	float here = noise(at);
	return (vec3(noise(at + vec3(STEP, 0.0, 0.0)), noise(at + vec3(0.0, STEP, 0.0)), noise(at + vec3(0.0, 0.0, STEP))) - here) / STEP;
}

void fragment() {
	// A side that lies within the other chunk is no surface.
	if (depth_in(world + face * 0.012) > 0.0) discard;
	float away = length(VERTEX);
	vec3 ray = normalize(world - CAMERA_POSITION_WORLD);
	float fine = 1.0 - smoothstep(8.0, 45.0, away);

	// Worn and lumpy: broad hollows, and small dents that only show from near.
	vec3 rough = lumps(world * 0.13) * 0.55 + lumps(world * 0.47 + 0.3) * 0.22 * fine;
	vec3 bumpy = normalize(face - (rough - face * dot(rough, face)) * bumps);
	if (dot(bumpy, ray) > -0.02) bumpy = normalize(bumpy - ray * (dot(bumpy, ray) + 0.05));
	NORMAL = normalize((VIEW_MATRIX * vec4(bumpy, 0.0)).xyz);

	vec3 inward = refract(ray, bumpy, 1.0 / 1.31);
	vec3 far_side;
	float length_in = max(way_out(world, inward, far_side), 0.02);

	// Along the bent ray until it meets something the screen shows.
	float stride = length_in / float(STEPS);
	float reach = 0.0;
	bool met = false;
	vec2 seen = SCREEN_UV;
	float cloud = 0.0;
	float crack = 0.0;
	float before = noise(world * vec3(0.09, 0.055, 0.075) + 0.61) - 0.5;
	for (int i = 0; i < STEPS; i++) {
		float last = reach;
		reach = stride * (float(i) + 1.0);
		vec3 at = world + inward * reach;
		vec4 clip = PROJECTION_MATRIX * (VIEW_MATRIX * vec4(at, 1.0));
		vec2 uv = clip.xy / clip.w * 0.5 + 0.5;
		float past = distance(at, CAMERA_POSITION_WORLD) - scene_distance(uv, INV_PROJECTION_MATRIX);
		// Deeper than the block is thick means passed behind something in front of the ice.
		if (past > 0.0 && past < stride + 0.25 && all(greaterThan(uv, vec2(0.0))) && all(lessThan(uv, vec2(1.0)))) {
			float low = last, high = reach;
			for (int k = 0; k < 6; k++) {
				float middle = (low + high) * 0.5;
				at = world + inward * middle;
				clip = PROJECTION_MATRIX * (VIEW_MATRIX * vec4(at, 1.0));
				uv = clip.xy / clip.w * 0.5 + 0.5;
				if (distance(at, CAMERA_POSITION_WORLD) > scene_distance(uv, INV_PROJECTION_MATRIX)) high = middle; else low = middle;
			}
			reach = high;
			seen = uv;
			met = true;
		}
		vec3 here = world + inward * reach;
		float puff = noise(here * vec3(0.16, 0.10, 0.16) + 0.17) * 0.7 + noise(here * 0.55) * 0.3;
		cloud += smoothstep(0.52, 0.80, puff) * (reach - last);
		// Cracks are thin bent sheets in the ice, broken off here and there. The view crossed one where this changes sign.
		float sheet = noise(here * vec3(0.09, 0.055, 0.075) + 0.61) - 0.5;
		if (sheet * before < 0.0) crack += 0.05 * smoothstep(0.45, 0.62, noise(here * 0.21 + 0.4));
		before = sheet;
		if (met) break;
	}
	if (!met) {
		// Out at the far side it bends back, or stays in where it strikes too flat.
		vec3 at = world + inward * length_in;
		vec3 hollow = lumps(at * 0.13);
		vec3 back = normalize(-far_side + (hollow - far_side * dot(hollow, far_side)) * bumps);
		vec3 outward = refract(inward, back, 1.31);
		if (dot(outward, outward) < 0.1) outward = reflect(inward, back);
		vec4 clip = PROJECTION_MATRIX * (VIEW_MATRIX * vec4(at + outward * 1.6, 1.0));
		seen = clip.w > 0.0 ? clip.xy / clip.w * 0.5 + 0.5 : SCREEN_UV;
		seen = clamp(seen, vec2(0.002), vec2(0.998));
		// Something in front of the ice must not smear into it.
		if (scene_distance(seen, INV_PROJECTION_MATRIX) < away - 0.1) seen = SCREEN_UV;
	}

	// Ice splits the colors a little, and blurs what lies deep.
	float blur = clamp(reach * 0.4 / max(1.0, away * 0.12), 0.0, 1.2);
	vec2 split = (seen - SCREEN_UV) * 0.007;
	vec3 behind = vec3(textureLod(screen_tex, seen - split, blur).r, textureLod(screen_tex, seen, blur).g, textureLod(screen_tex, seen + split, blur).b) * inside_light(seen, 1.0 / VIEWPORT_SIZE, INV_PROJECTION_MATRIX, INV_VIEW_MATRIX);

	float open = daylight(world + face * 0.8);
	vec3 lamp = max(zone_light * inside_share(open), vec3(0.12));
	float veil = 1.0 - exp(-(cloud * 0.30 * clouds + crack * 2.6 + reach * 0.05));
	vec3 body = behind * exp(-absorption * reach);
	body = mix(body, milk * lamp * 0.62, clamp(veil, 0.0, 0.62));

	// The far edges shine through, faintly.
	if (!met) body += milk * lamp * 0.10 * (1.0 - smoothstep(0.0, 0.10, to_edge(world + inward * length_in, far_side)));

	float slant = 1.0 - clamp(dot(-ray, bumpy), 0.0, 1.0);
	float mirror = 0.02 + 0.98 * pow(slant, 5.0);

	// Rime on the worn edges and in patches of the painted ice.
	float edge = to_edge(world, face);
	float worn = noise(world * 0.8) * 0.6 + noise(world * 2.3) * 0.4;
	float rime = (1.0 - smoothstep(0.0, 0.05 + 0.16 * worn, edge)) * mix(0.35, 0.75, worn);
	vec3 paint = texture(painting, UV).rgb;
	float light_part = smoothstep(0.35, 0.8, dot(paint, vec3(0.333)));
	rime = max(rime, light_part * mix(0.22, 0.0, frosted_rim));
	if (frosted_rim > 0.0) {
		vec2 middle = abs(fract(UV) - 0.5) * 2.0;
		rime = max(rime, smoothstep(0.72, 1.0, max(middle.x, middle.y) + (worn - 0.5) * 0.35) * 0.85);
	}
	rime = clamp(rime, 0.0, 0.9);

	ALBEDO = milk * rime;
	EMISSION = body * (1.0 - rime) * (1.0 - mirror);
	ROUGHNESS = mix(0.09, 0.8, rime);
	SPECULAR = 0.5 * mix(0.3, 1.0, open); // no sky to mirror in a cave
	METALLIC = 0.0;
}
