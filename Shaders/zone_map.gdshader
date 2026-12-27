shader_type canvas_item;
render_mode unshaded;
// The terrain of a zone from above. Each pixel of the source holds up to four floors, and under a roof the one
// nearest to the viewer's height is shown. Under the open sky it is always the highest. The outlines are found here, so they stay sharp at every zoom.

uniform sampler2D heights : filter_nearest, repeat_disable;
uniform sampler2D ground : filter_nearest, repeat_disable;
uniform sampler2D trees : filter_linear, repeat_disable;
uniform sampler2D paper : filter_linear_mipmap, repeat_enable;
uniform vec2 origin;          // metres, of the first pixel's corner
uniform float per_pixel = 1.0;
uniform float base_height = 0.0;
uniform vec2 center;          // metres, as ZoneMap.Flat has them, in the middle of the control
uniform vec2 span = vec2(300.0);
uniform float viewer = 0.0;   // height of the viewer's feet
uniform bool indoors = false;
uniform float roof = 1.0;      // 1 under a roof: only the floors near the viewer. 0 under the sky: all of it from above
uniform bool ready = false;
uniform vec2 pixels = vec2(400.0); // size of the control
uniform float round_corner = 0.0;  // in pixels, half the size makes a circle
uniform float fade_edge = 1.2;
uniform float shadow = 0.5;
uniform vec2 ring_center;
uniform float ring = 0.0;     // metres, 0 for none

const float NONE = -29000.0;

// Kinds as in ZoneMap.Ground.
const int EARTH = 1; const int GRASS = 2; const int PATH = 3; const int ROCK = 4; const int SAND = 5; const int SNOW = 6;
const int WATER = 7; const int LAVA = 8; const int SLIME = 9; const int FLOOR = 10; const int CLIFF = 11; const int WALL = 12;

vec3 paint(int kind) {
	if (kind == GRASS) return vec3(.090, .150, .105);
	if (kind == PATH) return vec3(.120, .130, .092);
	if (kind == ROCK) return vec3(.142, .148, .150);
	if (kind == SAND) return vec3(.235, .200, .130);
	if (kind == SNOW) return vec3(.270, .310, .345);
	if (kind == WATER) return vec3(.050, .150, .200);
	if (kind == LAVA) return vec3(.560, .170, .040);
	if (kind == SLIME) return vec3(.120, .230, .060);
	if (kind == FLOOR) return vec3(.170, .125, .080);
	if (kind == CLIFF) return vec3(.085, .098, .090);
	if (kind == WALL) return vec3(.300, .235, .140);
	return vec3(.128, .132, .095);
}

void pick(ivec2 at, bool limited, out float h, out int kind, out float light, out float above) {
	h = NONE; kind = 0; light = .66; above = 0.0;
	ivec2 size = textureSize(heights, 0);
	if (at.x < 0 || at.y < 0 || at.x >= size.x || at.y >= size.y) return;
	vec4 all_h = texelFetch(heights, at, 0);
	vec4 all_g = texelFetch(ground, at, 0) * 255.0 + .5;
	float least = 1e9; // the floors come from low to high
	float eye = viewer - base_height + 1.0;
	for (int i = 0; i < 4; i++) {
		if (all_h[i] < NONE) break;
		float d = all_h[i] - eye;
		float cost = !limited ? -all_h[i] : d > 0.0 ? d * 2.5 + 1.0 : -d;
		if (cost < least) {
			least = cost;
			h = all_h[i];
			int g = int(all_g[i]);
			kind = g >> 4;
			light = float(g & 15) / 15.0;
			above = 0.0;
		} else if (int(all_g[i]) >> 4 >= FLOOR) above = 1.0;
	}
}

float line(float mask, float width) {
	float w = max(fwidth(mask), .0001);
	return 1.0 - smoothstep(width - .5, width + .5, abs(mask - .5) / w);
}

vec3 land_from(vec2 world, bool limited) {
	// The map has east on the right and south below. The source has the world's own axes.
	vec2 at = (vec2(world.y, -world.x) - origin) / per_pixel - .5;
	vec3 color = vec3(.016, .024, .026);
	ivec2 cell = ivec2(floor(at));
	vec2 f = fract(at);
	vec4 weight = vec4((1.0 - f.x) * (1.0 - f.y), f.x * (1.0 - f.y), (1.0 - f.x) * f.y, f.x * f.y);
	vec3 mixed = vec3(0.0);
	float land = 0.0, built = 0.0, path = 0.0, wall = 0.0, wet = 0.0, hot = 0.0, light = 0.0, over = 0.0, height = 0.0, open = 0.0;
	for (int i = 0; i < 4; i++) {
		float h; int kind; float l; float a;
		pick(cell + ivec2(i & 1, i >> 1), limited, h, kind, l, a);
		if (kind == 0) continue;
		float w = weight[i];
		land += w;
		mixed += paint(kind) * w;
		light += l * w;
		height += h * w;
		over += a * w;
		if (kind == FLOOR) built += w;
		if (kind == WALL) { wall += w; built += w; }
		if (kind == PATH) path += w;
		if (kind == WATER || kind == SLIME) wet += w;
		if (kind == LAVA) hot += w;
		if (kind < WATER) open += w;
	}
	if (land > .001) {
		vec3 tone = mixed / land;
		light /= land; height /= land;
		// Hills by the way the light falls, and large soft patches so that wide plains are not flat.
		tone *= mix(.62, 1.38, clamp((light - .28) / .66, 0.0, 1.0));
		float patch_ = texture(paper, world * .0045).r;
		tone *= mix(.80, 1.22, smoothstep(.25, .75, patch_));
		tone *= mix(.96, 1.05, texture(paper, world * .05).r);
		float brush = 1.0;
		vec3 gold = vec3(.66, .53, .31);
		// Roofs and platforms overhead, or floors on top of this one, as a faint shape.
		if (!indoors) {
			tone = mix(tone, vec3(.21, .165, .105), over * .38);
			tone = mix(tone, gold, line(over, .7) * .38);
		}
		float trail = smoothstep(.5 - max(fwidth(path), .02), .5 + max(fwidth(path), .02), path);
		// From far out a trail is thinner than a pixel, so it glows a little to stay in sight.
		tone = mix(tone, vec3(.47, .385, .225), trail * mix(.62, .95, smoothstep(.25, 1.0, span.x / pixels.x / per_pixel)));
		tone = mix(tone, vec3(.03), line(path, 1.6) * (1.0 - trail) * .3);
		if (hot > .5) tone += vec3(.35, .12, .01) * smoothstep(.45, .75, texture(paper, world * .03).r);
		if (!indoors) {
			vec4 crown = texture(trees, (at + .5) / vec2(textureSize(heights, 0)));
			float leaf = smoothstep(.25, .75, crown.g) * open * (1.0 - .8 * trail);
			tone = mix(tone, vec3(.10, .245, .165) * mix(.45, 1.35, crown.r), leaf * .72);
		}
		tone = mix(tone, vec3(.20, .42, .50), line(wet, .8) * .55);
		tone = mix(tone, gold, line(built, indoors ? .9 : .8) * .8);
		tone = mix(tone, vec3(.45, .36, .21), smoothstep(.3, .6, wall) * .85);
		// Floors far above or below the viewer step back, so that a dungeon reads one floor at a time.
		float away = abs(height + base_height - viewer);
		if (indoors && limited) {
			float dim = smoothstep(5.0, 16.0, away);
			tone = mix(tone, vec3(dot(tone, vec3(.33))) * vec3(.62, .78, 1.0) * .62, dim * .85);
		}
		float shore = smoothstep(.5 - max(fwidth(land), .02), .5 + max(fwidth(land), .02), land);
		color = mix(color, tone, shore);
		color = mix(color, gold, line(land, .8) * (indoors ? .75 : .35));
	}
	return color;
}

void fragment() {
	vec2 world = center + (UV - .5) * span;
	vec3 color = vec3(.016, .024, .026);
	if (ready) {
		// Both are drawn only for the moment of a change.
		if (roof >= 1.0) color = land_from(world, true);
		else if (roof <= 0.0) color = land_from(world, false);
		else color = mix(land_from(world, false), land_from(world, true), roof);
	}
	float meters = span.x / pixels.x;
	if (ring > 0.0) {
		vec2 to = world - ring_center;
		float d = length(to);
		color *= mix(.80, 1.12, 1.0 - smoothstep(ring - meters, ring + meters, d));
		float dash = max(12.0, round(ring * 6.2832 / meters / 15.0));
		float gap = smoothstep(.0, .12, abs(fract(atan(to.y, to.x) / 6.2832 * dash) - .5) - .22);
		color = mix(color, vec3(.80, .67, .42), (1.0 - smoothstep(.7, 1.7, abs(d - ring) / meters)) * gap * .7);
	}
	// Only the shape itself, with a soft rim and nothing around it.
	vec2 p = (UV - .5) * pixels;
	vec2 q = abs(p) - pixels * .5 + round_corner + fade_edge;
	float edge = length(max(q, 0.0)) + min(max(q.x, q.y), 0.0) - round_corner;
	float inner = -edge / min(pixels.x, pixels.y);
	color *= mix(1.0 - shadow, 1.0, smoothstep(0.0, .22, inner));
	COLOR = vec4(color, 1.0 - smoothstep(-fade_edge, fade_edge * .2, edge));
}
