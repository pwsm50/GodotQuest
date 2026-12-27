shader_type canvas_item;
render_mode unshaded;

// Lens and window in one: where a ray of sight goes is looked up in WormholePaths. Rays close to the middle come out in the
// destination, which six pictures show in all directions. The others are bent around and see the zone the player is in.
uniform sampler2D screen : hint_screen_texture, repeat_disable, filter_linear;
uniform sampler2D paths : repeat_disable, filter_linear;
uniform sampler2D depth : repeat_disable, filter_nearest;
uniform sampler2D front : repeat_disable, filter_linear;
uniform sampler2D left : repeat_disable, filter_linear;
uniform sampler2D right : repeat_disable, filter_linear;
uniform sampler2D up : repeat_disable, filter_linear;
uniform sampler2D down : repeat_disable, filter_linear;
uniform sampler2D back : repeat_disable, filter_linear;
uniform vec2 tangent = vec2(1.0);   // half the view, as tangents
uniform vec3 hole = vec3(0, 0, -1); // where it is, seen from the camera
uniform float away = 10.0;          // and how far
uniform float edge = 0.1;           // the angle within which rays go through
uniform float row = 0.5;            // the distance, as a row of the table
uniform mat3 turn = mat3(1.0);      // from the camera's directions to the destination's
uniform float seen = 0.0;           // 0 only light, 1 the destination
uniform float clear = 0.0;          // 0 torn and blurred, 1 sharp
uniform float lens = 1.0;           // how much everything is bent
uniform float reach = 5.0;          // the lens ends here, in edges
uniform float amount = 1.0;
uniform float hidden = 0.0;         // 1 when things in front cover it
uniform vec2 planes = vec2(0.1, 1800.0);
uniform float arrived = 0.0;        // 1 when the screen shows the destination itself
uniform float glow = 1.0;
uniform float age = 0.0;
uniform float tile = 1.0;           // the part of a picture that spans 90 degrees

float hash(vec3 p) { p = fract(p * .3183099 + .1); p *= 17.0; return fract(p.x * p.y * p.z * (p.x + p.y + p.z)); }
float noise(vec3 x) {
	vec3 i = floor(x), f = fract(x);
	f = f * f * (3.0 - 2.0 * f);
	return mix(mix(mix(hash(i), hash(i + vec3(1, 0, 0)), f.x), mix(hash(i + vec3(0, 1, 0)), hash(i + vec3(1, 1, 0)), f.x), f.y),
		mix(mix(hash(i + vec3(0, 0, 1)), hash(i + vec3(1, 0, 1)), f.x), mix(hash(i + vec3(0, 1, 1)), hash(i + vec3(1, 1, 1)), f.x), f.y), f.z);
}

vec2 on_tile(vec2 p) { return vec2(p.x, -p.y) * .5 * tile + .5; }

vec3 pictures(vec3 d) {
	vec3 a = abs(d);
	if (a.z >= a.x && a.z >= a.y) return d.z < 0.0 ? textureLod(front, on_tile(d.xy / a.z), 0.0).rgb : textureLod(back, on_tile(vec2(-d.x, d.y) / a.z), 0.0).rgb;
	if (a.x >= a.y) return d.x > 0.0 ? textureLod(right, on_tile(vec2(d.z, d.y) / a.x), 0.0).rgb : textureLod(left, on_tile(vec2(-d.z, d.y) / a.x), 0.0).rgb;
	return d.y > 0.0 ? textureLod(up, on_tile(vec2(d.x, d.z) / a.y), 0.0).rgb : textureLod(down, on_tile(vec2(d.x, -d.z) / a.y), 0.0).rgb;
}

vec2 on_screen(vec3 d) { return vec2(d.x, -d.y) / (max(-d.z, 1e-4) * tangent) * .5 + .5; }

vec3 destination(vec3 d) {
	vec3 c = pictures(d);
	if (arrived > 0.0 && d.z < -.05) {
		vec2 at = on_screen(d);
		vec2 inside = smoothstep(vec2(0.0), vec2(.06), min(at, 1.0 - at));
		c = mix(c, textureLod(screen, clamp(at, 0.0, 1.0), 0.0).rgb, inside.x * inside.y * arrived);
	}
	return c;
}

// What there is to see before the destination can be seen: light that is dragged towards the middle.
vec3 streaks(vec3 d) {
	float turned = atan(d.y, d.x), deep = log(max(length(d.xy) / max(-d.z + 1.001, 1e-3), 1e-3));
	vec3 p = vec3(cos(turned) * 2.2, sin(turned) * 2.2, deep * 1.3 + age * .7);
	float a = noise(p * 1.7 + 4.0), b = noise(vec3(p.xy * 5.0, p.z * .8));
	return mix(vec3(.015, .03, .07), vec3(.22, .40, .62), a * a) + vec3(.75, .88, 1.0) * pow(b, 6.0) * .9;
}

float behind(vec2 uv) {
	float d = textureLod(depth, uv, 0.0).r;
	return planes.x * planes.y / (planes.x + d * (planes.y - planes.x));
}

void fragment() {
	vec3 v = normalize(vec3((SCREEN_UV * 2.0 - 1.0) * vec2(tangent.x, -tangent.y), -1.0));
	float along = dot(v, hole);
	vec3 side = v - hole * along;
	float across = length(side);
	float angle = atan(across, along);
	side /= max(across, 1e-5);
	float end = min(edge * reach, 3.2);
	float soft = max(fwidth(angle), 1e-5) * .8;
	COLOR = vec4(0.0);
	if (amount > 0.0 && (angle < end || arrived > 0.0)) {
		float far = away * -hole.z;
		// Light from just behind the wormhole passes it before it can be bent much, light from in front of it is not bent at all.
		float past = hidden > .5 ? behind(SCREEN_UV) - far : 1e6, strength = smoothstep(0.0, away * 1.2, past);
		if (past > 0.0) {
			float through = 1.0 - smoothstep(edge - soft, edge + soft, angle);
			vec3 inner = vec3(0.0), outer = vec3(0.0);
			if (through > 0.0) {
				float u = 1.0 - pow(max(1.0 - angle / edge, 0.0), .33333);
				float bent = mix(angle, textureLod(paths, vec2(mix(.5, 255.5, u) / 512.0, row), 0.0).r, lens);
				vec3 d = turn * (hole * cos(bent) + side * sin(bent));
				float torn = 1.0 - clear;
				if (torn > .002) {
					vec3 q = d * 2.6 + vec3(0.0, age * .25, age * .1);
					d = normalize(d + (vec3(noise(q), noise(q + 17.0), noise(q + 41.0)) - .5) * torn * 1.3);
					vec3 x = normalize(cross(d, abs(d.y) < .9 ? vec3(0, 1, 0) : vec3(1, 0, 0))), y = cross(d, x);
					for (int i = 0; i < 14; i++) {
						float r = sqrt((float(i) + .5) / 14.0) * torn * .30, t = float(i) * 2.39996 + hash(vec3(FRAGCOORD.xy, 1.0)) * .7;
						inner += destination(normalize(d + (x * cos(t) + y * sin(t)) * r));
					}
					inner /= 14.0;
				} else inner = destination(d);
				if (seen < 1.0) inner = mix(streaks(d), inner, seen);
				// Light from the far side gathers along the rim.
				float rim = exp(-pow((edge - angle) / (edge * .10 + soft), 2.0));
				inner += vec3(.45, .66, 1.0) * rim * .38 * glow;
			}
			float fade = 1.0 - smoothstep(end * .35, end, angle);
			if (through < 1.0) {
				float w = pow(max(angle - edge, 0.0) / max(3.14159 - edge, 1e-3), .33333);
				float bent = mix(angle, textureLod(paths, vec2(256.0 + mix(.5, 255.5, w), 0.0) / vec2(512.0, 1.0) + vec2(0.0, row), 0.0).r, fade * lens * strength);
				vec2 at = SCREEN_UV;
				// Something in front of the wormhole is not behind it as well. Look past it.
				for (int i = 0; i < 4; i++) {
					vec3 d = hole * cos(bent) + side * sin(bent);
					at = d.z < -.02 ? on_screen(d) : SCREEN_UV + (SCREEN_UV - .5) * 3.0;
					at = 1.0 - abs(1.0 - mod(at, 2.0));
					if (hidden < .5 || behind(at) > far) break;
					bent += edge * .7;
				}
				outer = textureLod(screen, at, 0.0).rgb;
				float rim = exp(-(angle - edge) / (edge * .16));
				outer += vec3(.40, .60, 1.0) * rim * .30 * glow * smoothstep(0.0, .4, past);
			}
			COLOR = vec4(mix(outer, inner, through), amount * mix(1.0, max(through, smoothstep(0.0, .15, fade)), 1.0 - arrived));
		}
	}
}
