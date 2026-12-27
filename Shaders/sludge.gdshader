shader_type spatial;
render_mode cull_back, specular_schlick_ggx, depth_draw_always;
#include "res://Shaders/sludge.gdshaderinc"

// Sewage of the later planes: a thick, slow liquid under a wrinkled skin of scum, with clots, oily patches, small bubbles
// that swell and burst, and froth gathering wherever it meets something. World space drives everything, as in water.gdshader.
// EverQuest drew these sheets twice, once for each side, so each side is drawn once.

uniform sampler2D depth_tex : hint_depth_texture, repeat_disable, filter_nearest;
uniform float fall_speed = 0.0;
uniform float veil = 1.0; // less than 1 lets a character show through on the select screen

varying vec3 world;

void vertex() {
	world = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
}

vec3 hash(vec3 p) {
	p = fract(p * vec3(0.1031, 0.1030, 0.0973));
	p += dot(p, p.yxz + 33.33);
	return fract((p.xxy + p.yxx) * p.zyx);
}

// Height of the filth, and in y how much skin lies there. What changes slowly comes from outside: how thick the skin is
// around here, and how clotted it is.
vec2 filth(vec2 p, float grain, float broad, float clots, float froth, float bank, float detail) {
	float seam = texture(plates, p * 0.105 + (grain - 0.5) * 0.10).r;
	float skin = smoothstep(0.47, 0.55, broad * 0.62 + grain * 0.38 + bank * 0.30);
	// Folds where the skin has been pushed together.
	float fold = 1.0 - smoothstep(0.0, 0.30, seam);
	float lump = clots * (0.55 + 0.9 * (grain - 0.2));
	return vec2(skin * (0.35 + 0.55 * fold + 0.35 * grain + froth * mix(0.12, 0.55, bank) * detail) + lump * 0.9, skin);
}

// One round of small bubbles: xy is the slope, z the film over them, w the ring they leave.
vec4 boil(vec2 p, float size, float seed) {
	vec2 cell = floor(p / size);
	float own = hash(vec3(cell, seed)).x;
	float beat = TIME * mix(0.10, 0.22, own) + own * 9.0;
	vec3 dice = hash(vec3(cell, floor(beat) + seed));
	if (dice.z > 0.55) return vec4(0.0);
	float age = fract(beat);
	vec2 off = p / size - cell - 0.3 - 0.4 * dice.xy;
	float d = length(off);
	float full = mix(0.08, 0.24, fract(dice.x * 7.0));
	float r = full * sqrt(smoothstep(0.0, 0.8, age));
	if (age < 0.82) {
		float in_dome = smoothstep(r, r * 0.86, d);
		return vec4(off / max(r, 0.01) * in_dome * 1.5, in_dome, 0.0);
	}
	float gone = (age - 0.82) / 0.18;
	float ring = smoothstep(0.05, 0.0, abs(d - full * (1.0 + gone * 0.7))) * (1.0 - gone);
	return vec4(off / max(d, 0.01) * ring * 0.8, 0.0, ring);
}

void fragment() {
	vec3 face = normalize(cross(dFdx(world), dFdy(world)));
	bool steep = abs(face.y) < (fall_speed > 0.0 ? 0.6 : 0.4);
	bool below = !steep && CAMERA_POSITION_WORLD.y < world.y;
	float reach = length(VERTEX);
	float detail = 1.0 - smoothstep(12.0, 75.0, reach);

	vec2 p = steep ? vec2(abs(face.x) > abs(face.z) ? world.z : world.x, world.y * 0.16 + max(fall_speed, 0.3) * 0.25 * TIME) : world.xz + vec2(0.055, 0.035) * TIME;
	// Slow eddies knead everything.
	vec2 eddy = vec2(texture(clouds, p * 0.012 + vec2(0.0011, -0.0008) * TIME).r, texture(clouds, p.yx * 0.014 + vec2(0.43, 0.17) - vec2(0.0007, 0.0010) * TIME).r) - 0.5;
	vec2 bent = p + eddy * (steep ? vec2(0.8, 0.0) : vec2(4.5));

	// How deep the bed lies below this spot: filth gathers in the shallows and around whatever stands in it.
	vec4 behind = INV_PROJECTION_MATRIX * vec4(SCREEN_UV * 2.0 - 1.0, texture(depth_tex, SCREEN_UV).r, 1.0);
	vec3 bed = (INV_VIEW_MATRIX * vec4(behind.xyz / behind.w, 1.0)).xyz;
	float through = length(behind.xyz / behind.w) - reach;
	float deep = steep ? through : min(world.y - bed.y, distance(bed.xz, world.xz) * 0.7);
	float ragged = texture(clouds, bent * 0.42).r - 0.5;
	float bank = below ? 0.0 : 1.0 - smoothstep(0.10, 1.5, deep + ragged * 1.8);

	float broad = texture(clouds, bent * 0.037).r;
	float grain = texture(clouds, bent * 0.31 + broad * 0.3).r;
	float froth = texture(plates, bent * 0.85 + broad).r;
	float clots = smoothstep(0.60, 0.72, texture(clouds, bent * 0.19 + 0.37).r + bank * 0.06);
	vec2 here = filth(bent, grain, broad, clots, froth, bank, detail);
	float skin = here.y, lump = clamp(clots * (0.55 + 0.9 * (grain - 0.2)), 0.0, 1.0);

	if (below) {
		// The underside: sick light where the skin has holes, dark mats everywhere else.
		float thin = (1.0 - skin * 0.8) * (1.0 - lump * 0.8);
		ALBEDO = vec3(0.0);
		EMISSION = (bile * 1.6 + scum * 0.55 * thin * thin) * zone_light;
		ROUGHNESS = 1.0;
		SPECULAR = 0.0;
		ALPHA = veil;
	} else {
		vec2 slope = vec2(0.0);
		vec4 pops = vec4(0.0);
		if (detail > 0.15) {
			const float STEP = 0.07;
			vec2 a = bent + vec2(STEP, 0.0), b = bent + vec2(0.0, STEP);
			slope = vec2(
				filth(a, texture(clouds, a * 0.31 + broad * 0.3).r, broad, clots, texture(plates, a * 0.85 + broad).r, bank, detail).x,
				filth(b, texture(clouds, b * 0.31 + broad * 0.3).r, broad, clots, texture(plates, b * 0.85 + broad).r, bank, detail).x) - here.x;
			slope *= 0.95 * detail;
			if (!steep) {
				pops = boil(p + eddy * 2.0, 0.85, 1.0);
				// The small ones make way for the big ones.
				if (pops.z + pops.w <= 0.0 && reach < 30.0) pops = boil(p + eddy * 2.0 + 0.4, 0.37, 5.0);
				slope = mix(slope, -pops.xy, clamp(pops.z + pops.w, 0.0, 1.0) * detail);
			}
		}
		// The whole pool heaves very slowly.
		slope += eddy.yx * 0.10;

		float blotch = texture(clouds, bent * 0.055 + 0.6).r;
		vec3 skin_color = mix(scum * 0.55, scum * 1.25, smoothstep(0.3, 0.7, grain));
		skin_color = mix(skin_color, clot * 1.1 + scum * 0.22, smoothstep(0.48, 0.70, blotch) * 0.8);
		// Mould and froth, thickest along the banks.
		float mould = smoothstep(0.56, 0.68, texture(clouds, bent * 0.12 + 0.15).r * 0.75 + froth * 0.25 + bank * 0.24);
		skin_color = mix(skin_color, curd * mix(0.45, 1.0, froth), mould * mix(0.75, 0.95, bank));
		vec3 color = mix(bile * mix(0.6, 1.7, grain), skin_color, skin);
		color = mix(color, clot * mix(0.7, 2.2, grain), lump * (1.0 - bank * 0.4));
		// Films of bubbles are thin and pale, and a dark line runs along the very edge.
		float tilt = clamp(length(pops.xy) / 1.5, 0.0, 1.0);
		color = mix(color, mix(mix(scum, curd, 0.2), bile * 0.9, smoothstep(0.7, 1.0, tilt)), pops.z * 0.7 * detail);
		color *= 1.0 + dot(pops.xy, vec2(-0.45, -0.35)) * pops.z * detail;
		color = mix(color, curd * 0.6, pops.w * 0.35 * detail);
		color *= mix(1.0, 0.35, smoothstep(0.16, 0.02, deep));

		// Oil on the open patches.
		float open = steep ? 0.0 : (1.0 - skin) * (1.0 - lump);
		float film = texture(clouds, bent * 0.05 + eddy * 0.6).r;
		float facing = clamp(dot(normalize(VIEW), normalize((VIEW_MATRIX * vec4(0.0, 1.0, 0.0, 0.0)).xyz)), 0.0, 1.0);
		vec3 oil = 0.5 + 0.5 * cos(vec3(0.0, 2.1, 4.2) + film * 24.0 + facing * 4.0);
		color += oil * vec3(0.020, 0.014, 0.016) * open * smoothstep(0.46, 0.60, film) * detail;

		// Part of the light is its own, or the blue of the sky would wash the sickness out of it.
		ALBEDO = color * 0.45;
		EMISSION = color * zone_light * 0.62;
		vec3 up = steep ? face : normalize(vec3(-slope.x, 0.55, -slope.y));
		if (steep) up = normalize(up * sign(dot(up, CAMERA_POSITION_WORLD - world)));
		NORMAL = normalize((VIEW_MATRIX * vec4(up, 0.0)).xyz);
		// Everything is wet.
		ROUGHNESS = mix(mix(0.13, 0.42, skin), 0.30, lump) + 0.12 * (1.0 - detail);
		ROUGHNESS = mix(ROUGHNESS, 0.16, pops.z);
		// From afar only the colour is left, or the sky would turn it grey.
		SPECULAR = mix(0.10, mix(0.17, 0.30, skin), 1.0 - smoothstep(6.0, 45.0, reach));
		// What the slick mirrors is mostly its own haze.
		EMISSION += (bile * 1.5 + scum * 0.35) * open * pow(1.0 - clamp(dot(NORMAL, VIEW), 0.0, 1.0), 3.0) * zone_light;
		// Ragged where it runs out on the shore.
		ALPHA = smoothstep(0.0, 0.07, through) * veil;
	}
}
