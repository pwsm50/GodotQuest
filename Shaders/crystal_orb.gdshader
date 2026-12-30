shader_type spatial;
render_mode cull_disabled, depth_draw_always, specular_schlick_ggx;
// A floating ball of water, clear as crystal. The view bends where it enters, runs through the ball to whoever swims in it or out at
// the far side, whose soft facets break it up and glint. Only what the screen already shows can be seen through it.
uniform sampler2D screen_tex : hint_screen_texture, repeat_disable, filter_linear_mipmap;
uniform sampler2D depth_tex : hint_depth_texture, repeat_disable, filter_nearest;
#include "res://Shaders/inside.gdshaderinc"
uniform sampler3D noise_tex : repeat_enable, filter_linear_mipmap;
uniform vec3 reach = vec3(7.6, 6.6, 7.6); // half its size
uniform float swell = 0.5;
uniform vec3 absorption = vec3(0.115, 0.014, 0.062); // a meter
uniform vec3 light_color = vec3(0.34, 1.0, 0.58);
uniform float bend = 1.22; // a little less than water, or whoever swims in it could hardly be made out

const int STEPS = 14;

varying vec3 world;
varying flat vec3 middle;

void vertex() {
	world = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
	middle = MODEL_MATRIX[3].xyz;
}

float scene_distance(vec2 uv, mat4 inv_projection) {
	vec4 p = inv_projection * vec4(uv * 2.0 - 1.0, textureLod(depth_tex, uv, 0.0).r, 1.0);
	return length(p.xyz / p.w);
}

float noise(vec3 at) { return textureLod(noise_tex, at, 0.0).r; }

vec3 lumps(vec3 at) {
	const float STEP = 0.02;
	float here = noise(at);
	return (vec3(noise(at + vec3(STEP, 0.0, 0.0)), noise(at + vec3(0.0, STEP, 0.0)), noise(at + vec3(0.0, 0.0, STEP))) - here) / STEP;
}

vec3 hash(vec3 p) {
	p = fract(p * vec3(0.1031, 0.1030, 0.0973));
	p += dot(p, p.yxz + 33.33);
	return fract((p.xxy + p.yxx) * p.zyx);
}

// The facet at a place of the ball: which way it looks, and how near the place is to its edge.
vec4 facet(vec3 on, out float own) {
	vec3 at = on * 2.6 + 7.0;
	vec3 cell = floor(at);
	float first = 9.0, second = 9.0;
	vec3 best = on;
	own = 0.0;
	for (int x = -1; x <= 1; x++) for (int y = -1; y <= 1; y++) for (int z = -1; z <= 1; z++) {
		vec3 c = cell + vec3(float(x), float(y), float(z));
		vec3 h = hash(c);
		vec3 seed = c + 0.5 + (h - 0.5) * 0.8;
		float away = distance(seed, at);
		if (away < first) { second = first; first = away; best = seed - 7.0; own = h.x; }
		else second = min(second, away);
	}
	return vec4(normalize(best), second - first);
}

void fragment() {
	bool inside = length((CAMERA_POSITION_WORLD - middle) / reach) < 1.0;
	// From outside the near half of it, from inside the far one.
	if (inside == FRONT_FACING) discard;
	vec3 ray = normalize(world - CAMERA_POSITION_WORLD);
	float away = distance(world, CAMERA_POSITION_WORLD);
	vec3 on = (world - middle) / reach;
	vec3 out_way = normalize(on / reach);
	vec3 drift = vec3(0.011, -0.017, 0.008) * TIME;

	// Slow swells and fine ripples run over it.
	vec3 rough = lumps(world * 0.045 + drift) * 0.045 + lumps(world * 0.16 - drift * 2.0) * 0.016;
	vec3 bumpy = normalize(out_way - (rough - out_way * dot(rough, out_way)));

	if (inside) {
		// Through the skin of the water into the room, and where it strikes too flat only the light within.
		vec3 outward = refract(ray, -bumpy, bend);
		float open = dot(outward, outward) < 0.1 ? 0.0 : smoothstep(0.0, 0.45, dot(outward, bumpy));
		vec2 seen = clamp(SCREEN_UV + (VIEW_MATRIX * vec4(rough, 0.0)).xy * 0.35, vec2(0.002), vec2(0.998));
		// Who swims in front of it must not smear into it.
		if (scene_distance(seen, INV_PROJECTION_MATRIX) < away) seen = SCREEN_UV;
		vec3 view = textureLod(screen_tex, seen, 0.0).rgb * inside_light(seen, 1.0 / VIEWPORT_SIZE, INV_PROJECTION_MATRIX, INV_VIEW_MATRIX);
		float ridge = 1.0 - abs(noise(world * 0.07 + drift) - noise(world * 0.06 - drift.zxy + 0.4)) * 5.0;
		vec3 shine = light_color * (0.03 + 0.03 * swell + 0.25 * pow(clamp(ridge, 0.0, 1.0), 6.0));
		ALBEDO = vec3(0.0);
		EMISSION = mix(light_color * 0.08, view * vec3(0.72, 1.0, 0.84), 0.35 + 0.65 * open) + shine * 0.6;
		SPECULAR = 0.0;
		ROUGHNESS = 1.0;
		NORMAL = normalize((VIEW_MATRIX * vec4(-bumpy, 0.0)).xyz);
	} else {
		if (dot(bumpy, ray) > -0.02) bumpy = normalize(bumpy - ray * (dot(bumpy, ray) + 0.05));
		NORMAL = normalize((VIEW_MATRIX * vec4(bumpy, 0.0)).xyz);
		vec3 inward = refract(ray, bumpy, 1.0 / bend);
		// How far to the other side, in a space where it is a ball.
		vec3 step_way = inward / reach;
		float through = max(-2.0 * dot(on, step_way) / dot(step_way, step_way), 0.02);

		float stride = through / float(STEPS), went = 0.0, veins = 0.0;
		bool met = false;
		vec2 seen = SCREEN_UV;
		for (int i = 0; i < STEPS; i++) {
			float last = went;
			went = stride * (float(i) + 1.0);
			vec3 at = world + inward * went;
			vec4 clip = PROJECTION_MATRIX * (VIEW_MATRIX * vec4(at, 1.0));
			vec2 uv = clip.xy / clip.w * 0.5 + 0.5;
			float past = distance(at, CAMERA_POSITION_WORLD) - scene_distance(uv, INV_PROJECTION_MATRIX);
			if (past > 0.0 && past < stride + 1.0 && all(greaterThan(uv, vec2(0.0))) && all(lessThan(uv, vec2(1.0)))) {
				float low = last, high = went;
				for (int k = 0; k < 6; k++) {
					float half_way = (low + high) * 0.5;
					at = world + inward * half_way;
					clip = PROJECTION_MATRIX * (VIEW_MATRIX * vec4(at, 1.0));
					uv = clip.xy / clip.w * 0.5 + 0.5;
					if (distance(at, CAMERA_POSITION_WORLD) > scene_distance(uv, INV_PROJECTION_MATRIX)) high = half_way; else low = half_way;
				}
				went = high;
				seen = uv;
				met = true;
			}
			// Threads of light drift through the water where two slow clouds meet.
			vec3 here = world + inward * went;
			float apart = noise(here * 0.040 + drift) - noise(here * 0.034 - drift.zxy + 0.4);
			veins += pow(clamp(1.0 - abs(apart) * 9.0, 0.0, 1.0), 3.0) * (went - last);
			if (met) break;
		}

		float own;
		vec3 far = on + step_way * through;
		// The ripples would fray the edges of the facets.
		vec3 calm = refract(ray, normalize(mix(out_way, bumpy, 0.25)), 1.0 / bend) / reach;
		vec3 cut_at = on + calm * max(-2.0 * dot(on, calm) / dot(calm, calm), 0.0);
		// The facets turn slowly.
		float turn = TIME * 0.035;
		mat3 spin = mat3(vec3(cos(turn), 0.0, -sin(turn)), vec3(0.0, 1.0, 0.0), vec3(sin(turn), 0.0, cos(turn)));
		vec4 cut = facet(spin * cut_at, own);
		vec3 cut_way = cut.xyz * spin;
		if (!met) {
			vec3 back = -normalize(mix(normalize(far / reach), cut_way, 0.55));
			vec3 outward = refract(inward, back, bend);
			if (dot(outward, outward) < 0.1) outward = reflect(inward, back);
			vec4 clip = PROJECTION_MATRIX * (VIEW_MATRIX * vec4(world + inward * through + outward * 7.0, 1.0));
			seen = clip.w > 0.0 ? clip.xy / clip.w * 0.5 + 0.5 : SCREEN_UV;
			// Mirrored at the border of the picture, where there is nothing more to see.
			seen = 1.0 - abs(1.0 - abs(seen));
			seen = clamp(seen, vec2(0.002), vec2(0.998));
			if (scene_distance(seen, INV_PROJECTION_MATRIX) < away - 0.3) seen = SCREEN_UV;
		}

		// Crystal splits the colors.
		vec2 split = (seen - SCREEN_UV) * (met ? 0.01 : 0.045);
		float blur = met ? 0.0 : 0.8;
		vec3 behind = vec3(textureLod(screen_tex, seen - split, blur).r, textureLod(screen_tex, seen, blur).g, textureLod(screen_tex, seen + split, blur).b) * inside_light(seen, 1.0 / VIEWPORT_SIZE, INV_PROJECTION_MATRIX, INV_VIEW_MATRIX);
		vec3 body = behind * exp(-absorption * went) * 1.15;

		float slant = 1.0 - clamp(dot(-ray, bumpy), 0.0, 1.0);
		// The light comes from its heart.
		vec3 nearest = on + step_way * clamp(-dot(on, step_way) / dot(step_way, step_way), 0.0, went);
		float heart = exp(-dot(nearest, nearest) * 3.2) * (0.75 + 0.35 * swell);
		body += light_color * (heart * (met ? 0.03 : 0.10) + 0.006 + veins * 0.022);
		if (!met) {
			// Each facet catches the light in its own way, and their edges are fine bright lines.
			float edge = 1.0 - smoothstep(0.0, 0.035, cut.w);
			// A glint lies in one part of a facet only and wanders over it as one walks around.
			vec3 toward = normalize(hash(vec3(own * 91.0, own * 37.0, 5.0)) - 0.5);
			float glint = pow(clamp(dot(reflect(normalize(calm * reach), -normalize(mix(normalize(cut_at), cut_way, 0.35))), toward), 0.0, 1.0), 70.0);
			body += mix(light_color, vec3(1.0), 0.35) * (edge * mix(0.01, 0.12, smoothstep(0.35, 0.65, noise(cut_at * 0.35 + drift))) + glint * 0.8 + max(own - 0.6, 0.0) * 0.08);
		}
		// The rim is brightest, as in a ball of glass.
		body += mix(light_color, vec3(1.0), 0.18) * (pow(slant, 5.0) * 0.8 + pow(slant, 2.0) * 0.05) * (0.9 + 0.2 * swell);

		ALBEDO = vec3(0.0);
		EMISSION = body;
		ROUGHNESS = 0.05;
		SPECULAR = 0.6;
	}
	METALLIC = 0.0;
}
