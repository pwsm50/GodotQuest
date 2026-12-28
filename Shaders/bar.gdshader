shader_type canvas_item;
// Every status bar of the interface, in the look that the player chose. Scripts/UI/Gauge.cs sets it up.
// Distances are in the pixels of the interface, with the bar's top left corner at zero.

uniform int look = 0;            // In the order of GaugeLook.
uniform vec2 at = vec2(0.0);     // Where the bar starts inside the control.
uniform vec2 size = vec2(100.0, 18.0);
uniform float part = 1.0;        // What is filled.
uniform float trail = 1.0;       // Where the pale rest of a loss ends.
uniform float debt = 0.0;        // The red stretch behind the fill.
uniform bool low = false;        // Pulses.
uniform vec4 hi : source_color = vec4(1.0);
uniform vec4 mid : source_color = vec4(0.7, 0.2, 0.2, 1.0);
uniform vec4 lo : source_color = vec4(0.3, 0.0, 0.0, 1.0);
uniform vec4 flat_fill : source_color = vec4(0.7, 0.2, 0.2, 1.0);

const int GLASS = 0;
const int GOLD = 1;
const int LIQUID = 2;
const int STONE = 3;
const int SLIM = 4;
const int PLAIN = 5;

varying vec2 px;

void vertex() {
	px = VERTEX - at;
}

float hash(vec2 p) {
	vec3 q = fract(vec3(p.xyx) * 0.1031);
	q += dot(q, q.yzx + 33.33);
	return fract((q.x + q.y) * q.z);
}

float noise(vec2 p) {
	vec2 i = floor(p), f = fract(p);
	f = f * f * (3.0 - 2.0 * f);
	return mix(mix(hash(i), hash(i + vec2(1.0, 0.0)), f.x), mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), f.x), f.y);
}

float cloud(vec2 p) {
	// Bent by a second noise, or the squares behind it show on tall bars.
	p += 1.3 * vec2(noise(p * 0.8 + 11.7), noise(p * 0.8 + 37.1));
	float n = noise(p) * 0.68 + noise(p * 2.1 + 7.3) * 0.32;
	return clamp((n - 0.5) * 2.4 + 0.5, 0.0, 1.0);
}

// Distances to the edge of a shape, negative inside.
float box(vec2 p, vec2 from, vec2 s, float r) {
	r = min(r, min(s.x, s.y) * 0.5);
	vec2 q = abs(p - from - s * 0.5) - s * 0.5 + r;
	return length(max(q, vec2(0.0))) + min(max(q.x, q.y), 0.0) - r;
}

float pointed(vec2 p, vec2 from, vec2 s, float tip) {
	vec2 q = abs(p - from - s * 0.5);
	vec2 side = normalize(vec2(s.y * 0.5, tip));
	return max(q.y - s.y * 0.5, dot(vec2(q.x - s.x * 0.5, q.y), side));
}

float gem(vec2 p, vec2 middle, float s) {
	vec2 q = abs(p - middle);
	return (q.x + q.y / 1.15 - s) * 0.75;
}

float ramp(float y, float a, float b) {
	return clamp((y - a) / (b - a), 0.0, 1.0);
}

vec3 three(float y, vec3 a, vec3 b, vec3 c, float middle) {
	return y < middle ? mix(a, b, y / middle) : mix(b, c, (y - middle) / (1.0 - middle));
}

void lay(inout vec4 under, vec3 paint, float k) {
	float a = k + under.a * (1.0 - k);
	under = a > 0.0 ? vec4((paint * k + under.rgb * under.a * (1.0 - k)) / a, a) : under;
}

void fragment() {
	float aa = max(length(vec2(dFdx(px.y), dFdy(px.y))), 0.001);
	float h = size.y;
	bool thin = h < 9.0;
	float ornament = min(h, 34.0); // Frames and gems stop growing on very high bars.
	vec4 paint = vec4(0.0);
	vec2 from = vec2(0.0), room = size;
	float x = px.x; // Along the bar, straight even where the bar is slanted.
	float inside, slope = 0.0;
	vec3 gold = three(clamp(px.y / h, 0.0, 1.0), vec3(1.0, 0.94, 0.74), vec3(0.79, 0.59, 0.29), vec3(0.42, 0.27, 0.12), 0.45);

	if (look == GOLD) {
		float rim = thin ? 1.0 : max(2.0, ornament * 0.1);
		float outer = pointed(px, vec2(0.0), size, thin ? 2.0 : ornament * 0.5);
		lay(paint, vec3(0.0), 0.55 * (1.0 - ramp(outer, 0.0, 3.0)));
		lay(paint, gold, clamp(0.5 - outer / aa, 0.0, 1.0));
		inside = outer + rim;
		from = vec2(rim * 1.4, rim);
		room = size - from * 2.0;
	} else if (look == STONE) {
		float rim = thin ? 1.0 : max(2.0, round(ornament * 0.16));
		float cap = thin ? 0.0 : round(ornament * 0.45);
		float outer = box(px, vec2(0.0), size, 2.0);
		vec3 rock = three(clamp(px.y / h, 0.0, 1.0), vec3(0.66, 0.63, 0.57), vec3(0.42, 0.4, 0.36), vec3(0.2, 0.19, 0.17), 0.5);
		rock *= 0.72 + 0.5 * noise(px * 0.9) * (0.6 + 0.8 * noise(px * 0.23));
		lay(paint, vec3(0.0), 0.55 * (1.0 - ramp(outer, 0.0, 3.0)));
		lay(paint, rock, clamp(0.5 - outer / aa, 0.0, 1.0));
		if (!thin) {
			lay(paint, vec3(0.09, 0.085, 0.075), clamp(1.0 - abs(outer + 0.5) / 0.6, 0.0, 1.0));
			vec2 stud = vec2(min(px.x, size.x - px.x) - cap * 0.5 - 0.5, px.y - h * 0.5);
			float r = ornament * 0.14;
			lay(paint, mix(vec3(0.1), vec3(0.82, 0.78, 0.7), ramp(stud.y, -r, r)), clamp(0.5 - (length(stud) - r) / aa, 0.0, 1.0));
		}
		from = vec2(cap > 0.0 ? cap + 1.0 : rim, rim);
		room = size - from * 2.0;
		inside = box(px, from, room, 0.0);
		if (!thin) lay(paint, vec3(0.07, 0.065, 0.055), clamp(0.5 - (inside - 1.0) / aa, 0.0, 1.0));
	} else if (look == SLIM) {
		slope = thin ? 1.0 : h * 0.6;
		x = px.x - slope * (1.0 - px.y / h);
		room.x -= slope;
		inside = max(max(-x, x - room.x) * h / length(vec2(h, slope)), abs(px.y - h * 0.5) - h * 0.5);
	} else {
		inside = box(px, vec2(0.0), size, look == LIQUID ? h * 0.5 : look == PLAIN ? 4.0 : 6.0);
	}

	x -= look == SLIM ? 0.0 : from.x;
	float y = clamp((px.y - from.y) / room.y, 0.0, 1.0), up = px.y - from.y;
	float end = part * room.x;
	bool partly = part > 0.004 && part < 0.996;
	if (look == LIQUID && !thin && partly) {
		// One long, low swell, with a second one to keep it from repeating.
		float swell = min(room.y, 40.0);
		end += (sin(up / swell * 3.6 + TIME * 1.5) * 0.045 + sin(up / swell * 1.9 - TIME) * 0.03) * swell;
	}
	float filled = clamp(0.5 - (x - end) / aa, 0.0, 1.0);

	vec3 color = look == PLAIN ? vec3(0.035, 0.043, 0.067) : three(y, vec3(0.02, 0.024, 0.035), vec3(0.063, 0.075, 0.1), vec3(0.11, 0.13, 0.17), 0.5);
	if (debt > 0.0) {
		vec3 owed = look == PLAIN ? vec3(0.56, 0.23, 0.2) : three(y, vec3(0.79, 0.41, 0.36), vec3(0.54, 0.2, 0.17), vec3(0.29, 0.08, 0.07), 0.4);
		color = mix(color, owed, clamp(0.5 - (x - end - debt * room.x) / aa, 0.0, 1.0));
	}
	if (trail > part && look != PLAIN) color = mix(color, vec3(1.0, 0.89, 0.75), 0.75 * clamp(0.5 - (x - trail * room.x) / aa, 0.0, 1.0));

	vec3 fill;
	if (look == GLASS) {
		fill = mix(mid.rgb, lo.rgb, ramp(y, 0.5, 1.0));
		if (y < 0.48) fill = mix(fill, vec3(1.0), mix(0.5, 0.14, y / 0.48));
		if (!thin) fill = mix(fill, hi.rgb, 0.4 * ramp(y, 0.7, 1.0));
	} else if (look == GOLD) {
		if (thin) fill = mid.rgb;
		else {
			fill = y < 0.32 ? mix(lo.rgb, hi.rgb, y / 0.32) : y < 0.42 ? mix(hi.rgb, mid.rgb, (y - 0.32) / 0.1) : mix(mid.rgb, lo.rgb, (y - 0.42) / 0.58);
			float along = clamp(x / max(end, 1.0), 0.0, 1.0);
			fill = mix(fill * (0.62 + 0.38 * along), vec3(1.0), 0.1 * along);
		}
	} else if (look == LIQUID) {
		fill = three(y, lo.rgb, mid.rgb, lo.rgb, 0.5);
		if (!thin) {
			fill = mix(fill, hi.rgb, 0.5 * cloud(vec2(x - TIME * 8.0, up * 1.8) / 30.0));
			fill = mix(fill, lo.rgb, 0.85 * cloud(vec2(x + TIME * 5.0, up * 1.6 + 90.0) / 24.0));
			fill = mix(fill, vec3(1.0), 0.32 * ramp(y, 0.0, 0.16) * (1.0 - ramp(y, 0.16, 0.34)));
			fill *= 1.0 - 0.5 * ramp(y, 0.75, 1.0);
		}
	} else if (look == STONE) {
		fill = y < 0.35 ? mix(lo.rgb, hi.rgb, y / 0.35) : y < 0.5 ? mix(hi.rgb, mid.rgb, (y - 0.35) / 0.15) : mix(mid.rgb, lo.rgb, (y - 0.5) * 2.0);
	} else if (look == SLIM) {
		fill = mix(hi.rgb, mid.rgb, ramp(y, 0.0, 0.3));
	} else {
		fill = flat_fill.rgb;
	}
	if (low && look != PLAIN) fill = mix(fill, vec3(1.0, 0.86, 0.78), 0.4 * (0.5 + 0.5 * sin(TIME * 7.0)));
	if (partly && !thin && look != STONE && look != PLAIN) {
		// Light gathers where the fill ends.
		float reach = look == LIQUID ? 16.0 : 10.0;
		fill += (vec3(1.0) - fill) * fill * ramp(x, end - reach, end) * (look == LIQUID ? 1.0 : 0.7);
		fill = mix(fill, vec3(1.0, 0.98, 0.92), (look == LIQUID ? 0.6 : 0.9) * clamp(1.2 - abs(x - end + 0.8) / 0.9, 0.0, 1.0));
	}
	color = mix(color, fill, filled);

	if (look == STONE && !thin) {
		// A mark at every fifth.
		float step_x = room.x / 5.0, to_mark = abs(x - round(x / step_x) * step_x);
		float mark = x / step_x;
		if (mark > 0.5 && mark < 4.5) {
			color = mix(color, vec3(0.0), 0.65 * clamp(1.2 - to_mark, 0.0, 1.0));
			color = mix(color, vec3(1.0), 0.22 * clamp(1.0 - abs(x - round(mark) * step_x - 1.6), 0.0, 1.0));
		}
	}
	if (!thin && look != GLASS && look != PLAIN) color *= 1.0 - 0.45 * (1.0 - ramp(up, 0.0, 4.0));

	lay(paint, color, clamp(0.5 - inside / aa, 0.0, 1.0));

	// The line around it.
	float line = abs(inside + 0.5);
	if (look == GLASS) {
		lay(paint, vec3(0.0), 0.85 * clamp(1.3 - line, 0.0, 1.0));
		if (!thin) lay(paint, vec3(1.0), 0.14 * clamp(1.0 - abs(inside + 1.7), 0.0, 1.0));
	} else if (look == GOLD) {
		lay(paint, vec3(0.08, 0.04, 0.01), 0.85 * clamp(0.9 - abs(inside), 0.0, 1.0));
		if (!thin) {
			vec2 middle = vec2(px.x < size.x * 0.5 ? 1.0 : size.x - 1.0, h * 0.5);
			float s = ornament * 0.42, d = gem(px, middle, s);
			lay(paint, vec3(0.11, 0.06, 0.02), clamp(0.5 - (d - 0.8) / aa, 0.0, 1.0));
			lay(paint, gold, clamp(0.5 - d / aa, 0.0, 1.0));
			lay(paint, vec3(0.42, 0.25, 0.82), clamp(0.5 - gem(px, middle, s * 0.62) / aa, 0.0, 1.0));
			lay(paint, vec3(0.85, 0.77, 1.0), clamp(0.5 - gem(px, middle, s * 0.28) / aa, 0.0, 1.0));
		}
	} else if (look == LIQUID) {
		lay(paint, vec3(0.75, 0.8, 0.88), 0.55 * clamp((thin ? 0.8 : 1.2) - line, 0.0, 1.0));
	} else if (look == SLIM) {
		lay(paint, vec3(0.0), 0.8 * clamp(1.1 - line, 0.0, 1.0));
	} else if (look == PLAIN) {
		lay(paint, vec3(0.22, 0.196, 0.204), (1.0 - filled) * clamp(1.1 - line, 0.0, 1.0));
	}
	COLOR = vec4(paint.rgb, paint.a * COLOR.a);
}
