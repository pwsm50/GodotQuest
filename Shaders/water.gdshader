shader_type spatial;
render_mode cull_disabled, specular_schlick_ggx;
stencil_mode read, compare_not_equal, 1; // not inside a small boat, see BoatLid.cs

// Zone water: ripples, refraction, colour that deepens with distance through the water, and a soft shoreline.
// World space drives everything, so the baked texture coordinates are not used.

uniform sampler2D screen_tex : hint_screen_texture, repeat_disable, filter_linear_mipmap;
uniform sampler2D depth_tex : hint_depth_texture, repeat_disable, filter_nearest;
uniform sampler2D ripple_a : hint_normal, repeat_enable, filter_linear_mipmap_anisotropic;
uniform sampler2D ripple_b : hint_normal, repeat_enable, filter_linear_mipmap_anisotropic;
uniform sampler2D foam_tex : repeat_enable, filter_linear_mipmap;
global uniform vec3 zone_light;
global uniform vec3 zone_fog;
#include "res://Shaders/banks.gdshaderinc"
global uniform float water_mirror; // 1 shows the shore and whoever stands there on the water, a setting of the player
uniform vec3 deep_color : source_color = vec3(0.02, 0.13, 0.17);
uniform vec3 absorption = vec3(0.42, 0.16, 0.12);
uniform float ripple_strength = 0.16;
uniform float fall_speed = 0.0;
// How much the water moves at its shores: 1 for the sea, less for big lakes, and 0 for still water, which has no foam at all.
uniform float swell = 0.0;
uniform float sea_level = 0.0; // Only the surface at this height moves. Ponds and fountains of the same zone lie still.
// Water that runs along the painting instead of straight down, for streams that bend and slope: how many pictures it runs a second.
uniform float painted_flow = 0.0;
uniform sampler2DArray painting : source_color, repeat_enable, filter_linear_mipmap_anisotropic; // its 16 frames, 100 ms each

#include "res://Shaders/inside.gdshaderinc"
// Slime: patches of algae that drift slowly on it, lit like the ground.
uniform float scum = 0.0;
uniform vec3 scum_color : source_color = vec3(0.24, 0.30, 0.08);

#include "res://Shaders/waves.gdshaderinc"
uniform float wave_pool = 0.0; // the sheet of waves takes the place of this material only

varying vec3 world;
varying float still; // the height of the surface without waves
varying vec3 face;

void vertex() {
#ifdef WAVE_SHEET
	// The sheet stays around the camera.
	world = VERTEX + vec3(CAMERA_POSITION_WORLD.x, 0.0, CAMERA_POSITION_WORLD.z);
	still = wave_level_at(world.xz).x;
	world.y = still + wave_lift(world.xz, wave_size_at(world.xz), length(VERTEX.xz));
	VERTEX = world;
#else
	world = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
	still = world.y;
#endif
	face = normalize((MODEL_MATRIX * vec4(NORMAL, 0.0)).xyz);
}

// Distance from the camera to whatever is drawn at a screen position.
float scene_distance(vec2 uv, mat4 inv_projection) {
	vec4 p = inv_projection * vec4(uv * 2.0 - 1.0, texture(depth_tex, uv).r, 1.0);
	return length(p.xyz / p.w);
}

vec3 bed_at(vec2 uv, mat4 inv_projection) {
	vec4 p = inv_projection * vec4(uv * 2.0 - 1.0, textureLod(depth_tex, uv, 0.0).r, 1.0);
	return p.xyz / p.w;
}

// Metres over the water to where it meets the ground, and how level that ground is. It takes the bed seen through the water for a
// slope that goes on up to the surface, so the answer does not depend on where one looks from.
vec2 to_shore(vec3 at, vec2 uv, vec2 pixel, mat4 inv_projection, mat4 to_world) {
	vec3 bed = bed_at(uv, inv_projection);
	vec3 right = bed_at(uv + vec2(pixel.x, 0.0), inv_projection) - bed, left = bed - bed_at(uv - vec2(pixel.x, 0.0), inv_projection);
	vec3 down = bed_at(uv + vec2(0.0, pixel.y), inv_projection) - bed, up = bed - bed_at(uv - vec2(0.0, pixel.y), inv_projection);
	// The nearer neighbours, or the edge of whatever stands in the water would count as a slope.
	vec3 across = cross(abs(right.z) < abs(left.z) ? right : left, abs(down.z) < abs(up.z) ? down : up);
	vec3 slope = normalize(mat3(to_world) * across);
	return vec2(abs(dot(mat3(to_world) * (at - bed), slope)) / max(length(slope.xz), 0.02), abs(slope.y));
}

// One wave after the other runs up the shore, lingers and dissolves, never along a whole shore at once.
float surf(vec2 place, float shore, float turn, float size) {
	float when = TIME * 0.13 + turn + texture(foam_tex, place * 0.0065 + turn).r * 5.0;
	float age = fract(when);
	vec2 shift = vec2(floor(when) * 0.37, turn);
	// Many waves break without any foam, and here and there only.
	float strong = smoothstep(0.46, 0.68, texture(foam_tex, place * 0.006 + shift).r);
	shore += (texture(foam_tex, place * 0.07 + shift).r - 0.5) * 2.2 * size;
	float front = mix(2.8, 0.15, 1.0 - pow(1.0 - min(age / 0.45, 1.0), 2.0)) * size;
	float back = front + mix(0.35, 1.7, age) * size;
	float band = smoothstep(front - 0.12 * size, front + 0.06 * size, shore) * (1.0 - smoothstep(front, back, shore));
	float life = smoothstep(0.0, 0.3, age) * (1.0 - smoothstep(0.45, 1.0, age));
	float lace = texture(foam_tex, place * 0.55 + shift).r * 0.6 + texture(foam_tex, place * 1.7 - shift).r * 0.4;
	float worn = mix(0.60, 0.40, band * life);
	return smoothstep(worn, worn + 0.2, lace) * band * life * strong;
}

vec4 beyond(vec2 border, float away, mat4 inv_projection, mat4 to_world, float surface) {
	float solid = 0.0;
	for (int i = -2; i <= 2; i++) {
		vec2 uv = clamp(border + vec2(float(i)) * vec2(0.03, 0.05) * (abs(border - 0.5).x > 0.499 ? vec2(0.0, 1.0) : vec2(1.0, 0.0)), vec2(0.001), vec2(0.999));
		// Only what stands farther than the ray has come. Anything nearer lies in front of it.
		// The bed of the water is there too, and is no reflection.
		vec3 there = (to_world * vec4(bed_at(uv, inv_projection), 1.0)).xyz;
		solid += textureLod(depth_tex, uv, 0.0).r > 0.0 && there.y > surface - 0.3 && scene_distance(uv, inv_projection) > away * 0.7 ? 0.2 : 0.0;
	}
	return vec4(textureLod(screen_tex, clamp(border, vec2(0.02), vec2(0.98)), 4.0).rgb, solid);
}

// What the picture shows where a ray from the surface meets something, and how sure that is. Only what is on the screen can be mirrored.
vec4 mirrored(vec3 from, vec3 way, mat4 projection, mat4 inv_projection, mat4 to_world, float surface, float start) {
	if (way.z > 0.2) return vec4(0.0);
	float ahead = 1.0 - smoothstep(-0.2, 0.2, way.z);
	float reach = 0.0;
	float stride = 0.35 + length(from) * 0.012;
	float last = 0.0;
	for (int i = 0; i < 26; i++) {
		last = reach;
		reach += stride * (i == 0 ? 0.3 + start : 1.0);
		stride *= 1.17;
		vec3 at = from + way * reach;
		vec4 clip = projection * vec4(at, 1.0);
		if (clip.w <= 0.0) return vec4(0.0);
		vec2 uv = clip.xy / clip.w * 0.5 + 0.5;
		// Out of the picture: what is at its border goes on beyond it, blurred, unless that is the sky.
		if (any(lessThan(uv, vec2(0.0))) || any(greaterThan(uv, vec2(1.0)))) return beyond(clamp(uv, vec2(0.0), vec2(1.0)), length(at), inv_projection, to_world, surface) * vec4(vec3(1.0), ahead);
		float behind = length(at) - scene_distance(uv, inv_projection);
		if (behind <= 0.0) continue;
		// Passed behind something thin in the foreground, not into it.
		if (behind > stride * 1.6 + 0.4) continue;
		float low = last, high = reach;
		for (int k = 0; k < 5; k++) {
			float middle = (low + high) * 0.5;
			at = from + way * middle;
			clip = projection * vec4(at, 1.0);
			uv = clip.xy / clip.w * 0.5 + 0.5;
			if (length(at) > scene_distance(uv, inv_projection)) high = middle; else low = middle;
		}
		vec2 rim = smoothstep(vec2(0.0), vec2(0.12), uv) * smoothstep(vec2(0.0), vec2(0.12), 1.0 - uv);
		return vec4(textureLod(screen_tex, uv, mix(4.0, 0.0, rim.x * rim.y)).rgb, ahead);
	}
	return vec4(0.0);
}

vec2 turned_ripple(sampler2D ripple, vec2 at, float angle, float fine, vec2 speed) {
	float s = sin(angle), c = cos(angle);
	vec2 lean = texture(ripple, vec2(c * at.x + s * at.y, c * at.y - s * at.x) * fine + speed * TIME).xy - 0.5;
	return vec2(c * lean.x - s * lean.y, s * lean.x + c * lean.y);
}

void fragment() {
	bool falling = fall_speed > 0.0;
	float high = 0.0; // how much of the waves this place gets
	if (waves) {
		high = wave_size_at(world.xz);
		vec2 level = wave_level_at(world.xz);
		bool sheet = high > WAVE_EDGE && distance(world.xz, CAMERA_POSITION_WORLD.xz) < WAVE_REACH;
#ifdef WAVE_SHEET
		if (!sheet || level.y != wave_pool) discard;
#else
		if (abs(world.y - level.x) > 0.1) high = 0.0; // other water, over or under the sea
		else if (sheet) discard;
#endif
	}
#ifdef WAVE_SHEET
	bool below = !FRONT_FACING;
#else
	bool below = !falling && CAMERA_POSITION_WORLD.y < world.y;
#endif
	float surface_distance = length(VERTEX);

	vec3 up = falling ? normalize(vec3(face.x, 0.0, face.z) + vec3(0.0001)) : vec3(0.0, 1.0, 0.0);
	vec3 side = falling ? normalize(cross(vec3(0.0, 1.0, 0.0), up)) : vec3(1.0, 0.0, 0.0);
	vec3 along = falling ? vec3(0.0, 1.0, 0.0) : vec3(0.0, 0.0, 1.0);
	vec2 flat_uv = vec2(dot(world, side), dot(world, along));
	vec2 drift = falling ? vec2(0.0, fall_speed * TIME) : vec2(0.0);
	vec2 stretch = falling ? vec2(1.0, 0.25) : vec2(1.0);

	vec2 slope;
	if (falling) {
		slope = (texture(ripple_a, (flat_uv * 0.045 + drift * 0.045) * stretch + vec2(0.011, 0.007) * TIME).xy
			+ texture(ripple_b, (flat_uv * 0.13 + drift * 0.13) * stretch - vec2(0.013, 0.021) * TIME).xy
			+ texture(ripple_a, (flat_uv.yx * 0.31 + drift.yx * 0.31) * stretch.yx + vec2(-0.03, 0.026) * TIME).xy * 0.6) - vec2(1.3);
	} else {
		// Each layer lies at another angle, so that their repeats never line up.
		slope = turned_ripple(ripple_a, flat_uv, 0.6, 0.045, vec2(0.011, 0.007)) + turned_ripple(ripple_b, flat_uv, 2.2, 0.117, vec2(-0.013, -0.021))
			+ turned_ripple(ripple_a, flat_uv, 4.1, 0.29, vec2(-0.03, 0.026)) * 0.6;
	}
	vec2 run = UV - vec2(0.0, painted_flow * TIME);
	if (painted_flow > 0.0) {
		// Whole numbers only, because the painting starts over at every whole coordinate.
		up = normalize(cross(dFdx(world), dFdy(world))); // the stored normals of these models are unreliable
		if (dot(up, INV_VIEW_MATRIX[3].xyz - world) < 0.0) up = -up;
		side = normalize(cross(vec3(0.0, 1.0, 0.0), up) + vec3(0.0001, 0.0, 0.0));
		along = cross(up, side);
		slope = texture(ripple_a, run * vec2(3.0, 1.0)).xy + texture(ripple_b, run * vec2(7.0, 2.0) - vec2(0.0, painted_flow * TIME)).xy
			+ texture(ripple_a, run * vec2(13.0, 4.0) - vec2(0.0, painted_flow * 2.0 * TIME)).xy * 0.6 - vec2(1.3);
	}
	// Fine ripples turn into noise far away.
	slope *= ripple_strength * mix(1.0, 0.25, smoothstep(30.0, 350.0, surface_distance));
	vec2 leaning = slope;
	vec4 shape = vec4(0.0);
	if (high > 0.0) {
		slope *= 1.0 + high * wave_chop;
		shape = wave_shape(world.xz, high);
		leaning = slope - shape.xy;
	}
	vec3 bumpy = normalize(up + side * leaning.x + along * leaning.y);
	if (below) bumpy = -bumpy;
	if (falling && dot(bumpy, INV_VIEW_MATRIX[3].xyz - world) < 0.0) bumpy = -bumpy;
	NORMAL = normalize((VIEW_MATRIX * vec4(bumpy, 0.0)).xyz);

	float straight = scene_distance(SCREEN_UV, INV_PROJECTION_MATRIX) - surface_distance;
	vec2 bent_uv = SCREEN_UV + slope * 0.22 * clamp(straight * 0.5, 0.0, 1.0) / max(1.0, surface_distance * 0.12);
	float through = scene_distance(bent_uv, INV_PROJECTION_MATRIX) - surface_distance;
	// Something in front of the water must not smear into it.
	if (through < 0.0) { bent_uv = SCREEN_UV; through = straight; }
	through = max(through, 0.0);
	// In a cave the water has no sky to mirror, and its bed lies in the dark.
	float sky = daylight(world + up * (below ? -0.7 : 0.7));
	vec3 left = inside_share(sky);
	vec3 deep = deep_color * zone_light * left;
	vec3 behind = textureLod(screen_tex, bent_uv, 0.0).rgb * inside_light(bent_uv, 1.0 / VIEWPORT_SIZE, INV_PROJECTION_MATRIX, INV_VIEW_MATRIX);

	float facing = clamp(dot(NORMAL, VIEW), 0.0, 1.0);
	float mirror = 0.02 + 0.98 * pow(1.0 - facing, 5.0);
	vec3 body;
	if (below) {
		// Outside a cone straight up the surface mirrors the depths.
		float window = smoothstep(0.55, 0.75, facing);
		body = mix(deep * 1.4, behind * 0.9 + deep * 0.2, window);
		mirror = 0.0;
	} else {
		vec3 clear = exp(-absorption * min(through, 60.0));
		body = behind * clear + deep * (1.0 - clear);
	}

	float foam = 0.0;
	if (swell > 0.0 && !below && !falling && painted_flow <= 0.0 && straight < 12.0 && surface_distance < 140.0 && abs(still - sea_level) < 0.4) {
		vec2 shore = to_shore(VERTEX, SCREEN_UV, 1.0 / VIEWPORT_SIZE, INV_PROJECTION_MATRIX, INV_VIEW_MATRIX);
		// Nothing gathers at walls, trunks, posts and hulls.
		float beach = smoothstep(0.75, 0.88, shore.y) * (1.0 - smoothstep(70.0, 140.0, surface_distance));
		float size = mix(0.3, 1.0, swell);
		if (beach > 0.0 && shore.x < 6.0 * size) foam = max(surf(world.xz, shore.x, 0.0, size), surf(world.xz, shore.x, 0.47, size) * 0.8) * beach * mix(0.09, 0.44, swell);
	}
	if (high > 0.05 && !below) {
		// Whitecaps on the open water: thick where a crest breaks, a thinning net where it was, and gone soon after.
		float wild = clamp(wave_chop, 0.0, 1.0) * (0.3 + 0.7 * high);
		float rare = mix(1.75, 1.1, smoothstep(0.1, 1.0, wild)) + 0.6 * (1.0 - high);
		vec2 blow = normalize(wave[0].xy + vec2(0.0001)), place = vec2(dot(world.xz, blow), dot(world.xz, vec2(-blow.y, blow.x)));
		float ragged = texture(foam_tex, place * vec2(0.041, 0.029)).r - 0.5;
		float lace = texture(foam_tex, place * vec2(0.27, 0.15) + slope * 0.15).r * 0.4 + texture(foam_tex, place.yx * vec2(0.71, 0.93) - slope * 0.2).r * 0.35 + texture(foam_tex, place * vec2(2.3, 1.7)).r * 0.25;
		float cap = smoothstep(rare - 0.1, rare + 1.2, shape.z + ragged * 1.6), trail = smoothstep(rare - 0.2, rare + 1.2, shape.w + ragged * 1.6) * 0.5;
		// The stronger it breaks, the closer the net.
		float net = mix(0.70, 0.34, max(cap, trail));
		float white = smoothstep(net, net + 0.24, lace) * smoothstep(0.0, 0.2, max(cap, trail)) * mix(0.35, 0.75, cap);
		foam = max(foam, white * mix(0.75, 0.9, wave_chop) * smoothstep(0.05, 0.35, high));
	}
	if (painted_flow > 0.0) {
		// The streaks of the painting are the foam. From one frame to the next they slide down a little, so both are moved to meet halfway.
		float at = mod(TIME * 10.0, 16.0);
		float part = fract(at);
		vec2 slide = vec2(0.0, 6.0 / 256.0);
		vec3 streaks = mix(texture(painting, vec3(UV - slide * part, floor(at))).rgb, texture(painting, vec3(UV + slide * (1.0 - part), mod(floor(at) + 1.0, 16.0))).rgb, part);
		float spray = texture(foam_tex, run * vec2(9.0, 3.0) - vec2(0.0, painted_flow * 2.0 * TIME)).r;
		float steep = 1.0 - smoothstep(0.5, 0.97, abs(up.y));
		float white = dot(streaks, vec3(0.45, 0.4, 0.15)) * mix(0.75, 1.25, spray);
		foam = smoothstep(0.015, 0.30, white) * mix(0.45, 0.85, steep);
		mirror *= 0.4;
	}

	vec4 shore = vec4(0.0);
	if (water_mirror > 0.0 && !below && !falling && painted_flow <= 0.0 && mirror > 0.03 && surface_distance < 250.0) { // looking down there is nothing to see of it
		// Flatter than the ripples themselves, or the picture would fall apart.
		vec3 calm = normalize((VIEW_MATRIX * vec4(normalize(vec3(bumpy.x * 0.35, bumpy.y, bumpy.z * 0.35)), 0.0)).xyz);
		float start = fract(52.9829189 * fract(dot(FRAGCOORD.xy, vec2(0.06711056, 0.00583715))));
		shore = mirrored(VERTEX, reflect(-VIEW, calm), PROJECTION_MATRIX, INV_PROJECTION_MATRIX, INV_VIEW_MATRIX, still, start);
		shore.a *= (1.0 - smoothstep(150.0, 250.0, surface_distance)) * smoothstep(0.03, 0.06, mirror);
	}

	ALBEDO = vec3(foam) * left;
	EMISSION = (body * (1.0 - mirror) + shore.rgb * left * mirror * shore.a) * (1.0 - foam);
	ROUGHNESS = mix(0.06, 0.6, foam);
	SPECULAR = below ? 0.0 : 0.5 * (1.0 - shore.a) * sky; // the sky is not seen where the shore is
	if (scum > 0.0 && !below) {
		// Too thick to mirror like clear water.
		EMISSION = mix(EMISSION, body, 0.45);
		// The ripples tug at the edges. Close to the walls and in the shallows it gathers.
		vec2 at = world.xz + leaning * 0.8 + vec2(sin(TIME * 0.11), cos(TIME * 0.09)) * 0.25;
		vec2 wander = vec2(0.0011, -0.0007) * TIME;
		float broad = texture(foam_tex, at * 0.011 + wander).r * 0.55 + texture(foam_tex, at.yx * 0.031 - wander * 2.0).r * 0.30 + texture(foam_tex, at * 0.13 + wander * 3.0).r * 0.15;
		float grain = texture(foam_tex, at * 0.42).r, crumb = texture(foam_tex, at.yx * 1.35 + 0.3).r;
		float thick = broad + (grain - 0.5) * 0.10 + (crumb - 0.5) * 0.07 + 0.05 * (1.0 - smoothstep(0.0, 0.7, straight));
		float film = smoothstep(0.40, 0.48, thick), mat = smoothstep(0.475, 0.52, thick);
		// Crumbs come loose from the edges.
		film = max(film * 0.55, mat) * mix(0.75, 1.0, crumb);
		vec3 algae = scum_color * mix(vec3(0.75, 0.85, 0.55), vec3(2.3, 2.2, 1.2), clamp(grain * 0.6 + crumb * 0.8 - 0.25, 0.0, 1.0)) * mix(0.75, 1.15, smoothstep(0.48, 0.64, thick));
		ALBEDO = mix(ALBEDO, algae * left, film);
		EMISSION *= 1.0 - film;
		ROUGHNESS = mix(ROUGHNESS, 0.55, film);
		SPECULAR *= mix(0.3, 0.12, film); // slime lies under roofs, where the sun or moon must not gleam on it
	}
	if (banks > 0) {
		vec3 eye = INV_VIEW_MATRIX[3].xyz, way = world - eye;
		float left_over = past_banks(eye, normalize(way), length(way), 0.5);
		ALBEDO *= left_over;
		EMISSION = mix(zone_fog, EMISSION, left_over);
		SPECULAR *= left_over;
	}
	METALLIC = 0.0;
	// Fade the last few centimetres so the shoreline has no hard cut.
	ALPHA = below ? 1.0 : smoothstep(0.0, 0.08, straight);
}
