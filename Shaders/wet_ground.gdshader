shader_type spatial;
render_mode unshaded, blend_mix, depth_draw_never, shadows_disabled, cull_back;

// Rain on the ground, drawn once more over everything open and not too steep: damp earth, puddles where it is flat, and
// water running down where it is not. Everything follows from the place, the hour and the slope.
uniform sampler2D noise_tex : repeat_enable, filter_linear_mipmap;
uniform sampler2D cover_tex : filter_nearest, repeat_disable; // the height of whatever keeps the rain off, water included
uniform vec2 cover_from = vec2(0.0);
uniform vec2 cover_size = vec2(1.0);
uniform float wet = 0.0; // how much rain lies on the ground
uniform float rain = 0.0; // how hard it rains right now
uniform vec3 water_color : source_color = vec3(0.10, 0.12, 0.13);
uniform vec3 light = vec3(1.0); // what falls on level ground
uniform vec3 sky_low = vec3(0.3);
uniform vec3 sky_high = vec3(0.2);
uniform vec3 sun_dir = vec3(0.0, 1.0, 0.0); // toward the sun or moon
uniform vec3 sun_light = vec3(0.0);
uniform float thickness = 0.0; // 0 for clear water, 1 hides the ground

const float REACH = 160.0;
const float TURN = TAU / 24.0;
const float WAVE = 0.042; // how steep each of the small waves gets

varying vec3 place;
varying vec3 up;

void vertex() {
	place = VERTEX;
	up = NORMAL;
	// A hair nearer than the ground itself, so that the two never flicker.
	vec4 at = MODELVIEW_MATRIX * vec4(VERTEX, 1.0);
	at.xyz *= 0.9995;
	POSITION = PROJECTION_MATRIX * at;
}

vec3 hash(vec3 p) {
	p = fract(p * vec3(0.1031, 0.1030, 0.0973));
	p += dot(p, p.yxz + 33.33);
	return fract((p.xxy + p.yxx) * p.zyx);
}

// Rings where drops hit. Each square gets one drop after the other, each at another spot.
vec3 rings(vec2 p, float share) {
	vec2 cell = floor(p);
	float own = hash(vec3(cell, 3.0)).x;
	float beat = TIME * 1.6 + own * 7.0;
	vec3 dice = hash(vec3(cell, floor(beat)));
	if (dice.z > share) return vec3(0.0);
	float age = fract(beat);
	vec2 off = p - cell - 0.3 - 0.4 * dice.xy;
	float d = length(off);
	float front = d - age * 0.3;
	float fade = smoothstep(0.10, 0.0, abs(front)) * (1.0 - age);
	return vec3(off / max(d, 0.001) * sin(front * 60.0), max(cos(front * 60.0), 0.0)) * fade;
}

float open_sky(vec3 at, vec2 slope) {
	vec2 cells = vec2(textureSize(cover_tex, 0));
	vec2 spot = (at.xz - cover_from) / cover_size * cells - 0.5;
	vec2 first = floor(spot);
	vec2 part = spot - first;
	vec2 meters = cover_size / cells;
	// The ground goes on to each of the four corners at its own slope. In the order of textureGather: (0,1) (1,1) (1,0) (0,0).
	vec4 tops = textureGather(cover_tex, clamp((first + 1.0) / cells, vec2(0.0), vec2(1.0)));
	vec4 ground = at.y + (vec4(0.0, 1.0, 1.0, 0.0) - part.x) * slope.x * meters.x + (vec4(1.0, 1.0, 0.0, 0.0) - part.y) * slope.y * meters.y;
	vec4 share = vec4(1.0 - part.x, part.x, part.x, 1.0 - part.x) * vec4(part.y, part.y, 1.0 - part.y, 1.0 - part.y);
	return dot(share, step(tops, ground + 1.0));
}

// Whether a hill or a house stands between a place and the sun, as far as the map of heights tells.
float lit(vec3 at) {
	float free = 1.0;
	for (float way = 3.0; way < 90.0; way *= 1.7) {
		vec3 there = at + sun_dir * way;
		float top = textureLod(cover_tex, (there.xz - cover_from) / cover_size, 0.0).r;
		free *= 1.0 - smoothstep(0.5, 2.0, top - there.y);
	}
	return free;
}

// Thin lines of water along one direction, and how the light plays on them.
vec2 streams(vec2 at, float angle, float quick) {
	vec2 down = vec2(cos(angle), sin(angle));
	vec2 path = vec2(dot(at, vec2(-down.y, down.x)), dot(at, down));
	float line = texture(noise_tex, vec2(path.x / 7.0, path.y / 48.0)).r;
	float slow = texture(noise_tex, vec2(path.x / 1.7, path.y / 6.0 - TIME * 0.16)).r;
	float fast = texture(noise_tex, vec2(path.x / 1.7, path.y / 9.0 - TIME * 0.34)).r;
	return vec2(1.0 - abs(line - 0.5) / 0.055, mix(slow, fast, quick));
}

void fragment() {
	float reach = length(VERTEX);
	vec3 n = normalize(up);
	float foot = max(length(dFdx(place)), length(dFdy(place))); // how much ground one pixel covers
	float near = 1.0 - smoothstep(REACH * 0.6, REACH, reach);
	if (near <= 0.0) discard;
	float open = open_sky(place, -n.xz / max(n.y, 0.2));
	if (open <= 0.0) discard;

	float steep = 1.0 - n.y;
	float broad = texture(noise_tex, place.xz / 23.0).r * 0.66 + texture(noise_tex, place.xz / 6.1 + 0.4).r * 0.34;
	float edge = mix(0.80, 0.575, wet);
	float puddle = smoothstep(edge - 0.02, edge + 0.16, broad - smoothstep(0.0015, 0.010, steep) * 0.6) * smoothstep(0.0, 0.25, wet);

	float stream = 0.0;
	float play = 0.5;
	float runs = smoothstep(0.006, 0.030, steep) * smoothstep(0.2, 0.8, wet) * (1.0 - smoothstep(40.0, 110.0, reach));
	if (runs > 0.0) {
		// The pattern is laid out along fixed directions, and the two nearest to the slope are blended.
		float turn = atan(n.z, n.x) / TURN;
		float first = floor(turn);
		float part = smoothstep(0.25, 0.75, turn - first);
		float quick = smoothstep(0.03, 0.25, steep);
		vec2 bend = vec2(broad - 0.5) * 1.5;
		vec2 a = streams(place.xz + bend, first * TURN, quick);
		vec2 b = streams(place.xz + bend, (first + 1.0) * TURN, quick);
		play = mix(a.y, b.y, part);
		stream = max(smoothstep(0.0, 0.8, a.x) * (1.0 - part), smoothstep(0.0, 0.8, b.x) * part) * runs;
	}

	float water = max(puddle, stream);
	vec3 shape = n;
	float hits = 0.0;
	if (reach < 22.0 && puddle > 0.0 && rain > 0.0) {
		vec3 waves = rings(place.xz * 2.6, rain) + rings(place.xz * 3.7 + 17.0, rain);
		waves *= puddle * (1.0 - smoothstep(10.0, 22.0, reach));
		shape.xz += waves.xy * 0.6;
		hits = waves.z;
	}
	shape.xz += (play - 0.5) * 0.7 * stream * vec2(1.0, 0.7);
	// Small waves on the puddles break the sun up into sparks. Those too small for a pixel are left out, and what they
	// would do on average widens and dims the glint instead, so that nothing shimmers far away.
	float rough = 0.0;
	if (puddle > 0.0 && reach < 90.0) {
		vec2 at = place.xz + (texture(noise_tex, place.xz / 2.3 + TIME * 0.004).rg - 0.5) * vec2(0.9, -0.7) + broad * 0.6;
		float size = 0.52;
		float angle = 0.6;
		for (int i = 0; i < 6; i++) {
			vec2 way = vec2(cos(angle), sin(angle));
			float seen_here = smoothstep(2.5, 7.0, size / foot);
			shape.xz += way * WAVE * seen_here * puddle * cos((dot(at, way) + TIME * 0.45 * sqrt(size)) * TAU / size);
			rough += WAVE * WAVE * 0.5 * (1.0 - seen_here * seen_here);
			size *= 0.71;
			angle += 2.4;
		}
	}
	shape = normalize(shape);

	// Clear water shows the ground, a little darker. What is seen of the water itself is the sky, faintly and more so at
	// a flat angle, and the sun where it glints into the eye. Lit by hand, because Godot's own light costs several times
	// as much for a layer that fills the view.
	vec3 gaze = normalize(mat3(INV_VIEW_MATRIX) * VERTEX);
	vec3 back = reflect(gaze, shape);
	float mirror = (0.012 + 0.05 * pow(1.0 - clamp(dot(shape, -gaze), 0.0, 1.0), 5.0)) * (1.0 - smoothstep(6.0, 30.0, reach));
	mirror *= mix(1.0, 0.4, stream * (1.0 - puddle));
	vec3 seen = mix(sky_low, sky_high, 1.0 - pow(1.0 - clamp(back.y, 0.0, 1.0), 6.0)); // as in zone_sky.gdshader
	seen = mix(seen, vec3(dot(seen, vec3(0.3, 0.6, 0.1))), 0.5); // a patch of blue on the ground would look painted
	vec3 shine = seen * mirror + light * hits * 0.05;
	float toward = max(dot(back, sun_dir), 0.0);
	float sharp = 1.0 / (1.0 / 2600.0 + 4.0 * rough);
	float glint = pow(toward, sharp) * 7.0 * sharp / 2600.0 * water * (1.0 - smoothstep(25.0, 70.0, reach));
	if (glint > 0.0005) {
		// Only some of the waves catch the sun at a time, so that it sparkles and never fills a whole puddle.
		float some = texture(noise_tex, place.xz / 1.3 + TIME * vec2(0.021, -0.017)).r * 0.5 + texture(noise_tex, place.zx / 0.9 - TIME * vec2(0.013, 0.024)).r * 0.5;
		glint *= mix(0.35, smoothstep(0.41, 0.56, some), smoothstep(2.0, 6.0, 0.10 / foot)) * mix(1.0, 0.5, stream * (1.0 - puddle));
	}
	if (glint * water > 0.004) shine += sun_light * glint * lit(place);
	shine *= water;

	float damp = 0.20 * smoothstep(0.0, 0.35, wet);
	float hidden = mix(damp, mix(0.26, 0.62, thickness), water * mix(1.0, 0.6, stream * (1.0 - thickness)));
	vec3 own = mix(vec3(0.015), water_color, water * mix(0.2, 1.0, thickness)) * light;
	// The light of the water comes on top of the ground, not in its place.
	float over = clamp(max(shine.r, max(shine.g, shine.b)) * 0.5, 0.0, 0.9);
	float body = 1.0 - (1.0 - hidden) * (1.0 - over);
	ALBEDO = (own * hidden + shine) / max(body, 0.001);
	ALPHA = body * open * near;
}
