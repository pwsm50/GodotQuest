shader_type spatial;
render_mode diffuse_burley, specular_schlick_ggx, cull_back;
// EverQuest's own armor pictures under prismatic light. One style for each breastplate that Paul can pick from.
#include "res://Shaders/prism.gdshaderinc"
uniform sampler2D skin : source_color, repeat_enable, filter_linear_mipmap_anisotropic;
uniform int style = 1;

varying vec3 spot;

void vertex() { spot = VERTEX; }

// How high the painting seems to be, so that rivets, rings and seams catch the light.
vec3 raised(vec3 n, vec3 at, vec2 uv, float how) {
	vec2 ux = dFdx(uv), uy = dFdy(uv);
	float here = light_of(texture(skin, uv).rgb);
	float hx = light_of(texture(skin, uv + ux).rgb) - here, hy = light_of(texture(skin, uv + uy).rgb) - here;
	vec3 px = dFdx(at), py = dFdy(at), r1 = cross(py, n), r2 = cross(n, px);
	float det = dot(px, r1);
	return normalize(abs(det) * n - how * sign(det) * (hx * r1 + hy * r2));
}

// Overlapping dragon scales: which one this is, and how far down from its top, 1 at its lower edge.
vec3 scales(vec2 uv, float many) {
	vec2 p = uv * vec2(1.0, 2.0) * many;
	vec3 best = vec3(0.0);
	for (float k = 1.0; k >= -1.0; k -= 1.0) {
		float row = floor(p.y) + k;
		float shift = mod(row, 2.0) * 0.5;
		float column = floor(p.x + shift);
		vec2 own = vec2(p.x + shift - column - 0.5, p.y - row);
		float edge = length(own * vec2(1.0, 0.62)) * 1.0;
		if (edge < 0.72 && own.y >= 0.0) { best = vec3(column, row, edge / 0.72); break; }
	}
	return best;
}

// Shards of crystal: number and distance from the crack.
vec3 shards(vec2 uv, float many) {
	vec2 p = uv * vec2(1.0, 2.0) * many, cell = floor(p), own = cell;
	float first = 9.0, second = 9.0;
	for (int x = -1; x <= 1; x++) for (int y = -1; y <= 1; y++) {
		vec2 c = cell + vec2(float(x), float(y));
		float away = distance(p, c + 0.15 + 0.7 * hash2(c));
		if (away < first) { second = first; first = away; own = c; } else second = min(second, away);
	}
	return vec3(own, second - first);
}

void fragment() {
	vec3 own = texture(skin, UV).rgb;
	float lum = light_of(own), high = max(own.r, max(own.g, own.b)), low = min(own.r, min(own.g, own.b));
	float vivid = high > 0.01 ? (high - low) / high : 0.0;
	vec3 view = normalize(VIEW), n = normalize(NORMAL);
	vec3 flat_n = n;
	n = raised(n, VERTEX, UV, style == 2 || style == 8 || style == 6 ? 0.03 : 0.08);
	float slant = 1.0 - clamp(dot(n, view), 0.0, 1.0), soft = 1.0 - clamp(dot(flat_n, view), 0.0, 1.0);
	// Colors wander with the eye, over the body, and slowly by themselves.
	float cloud = noise(spot * 0.075 + vec3(0.0, TIME * 0.015, 0.0));
	float hue = soft * 1.1 + n.x * 0.35 + cloud * 1.2 + spot.y * 0.10 - TIME * 0.05;
	vec3 color = spectrum(hue);
	vec3 paint = own, glow = vec3(0.0);
	float metal = 0.0, rough = 0.35;

	float rim = pow(soft, 7.0);
	if (style == 1) { // polished steel under a film of oil
		float steel = 1.0 - smoothstep(0.25, 0.55, vivid);
		paint = mix(own, lum * (0.22 + color * 1.3), steel * 0.9);
		glow = color * lum * lum * (0.10 + 0.45 * soft) * steel;
		metal = 0.35; rough = 0.22;
	} else if (style == 2) { // each scale has a color of its own and flashes when it faces the eye
		vec3 s = scales(UV, 7.0);
		vec2 h = hash2(s.xy);
		float leather = smoothstep(0.0, 0.04, own.r - own.b);
		vec3 c = spectrum(soft * 0.7 + cloud * 0.9 + UV.y * 0.55 - TIME * 0.04 + (h.x - 0.5) * 0.22);
		float shade = (0.10 + 0.90 * smoothstep(0.15, 0.80, s.z)) * (1.0 - 0.92 * smoothstep(0.86, 0.98, s.z));
		float flash = pow(0.5 + 0.5 * sin(TIME * 1.3 + h.y * TAU + n.x * 9.0 + n.y * 5.0), 12.0);
		paint = mix(c * shade * 0.55, own, leather);
		glow = (c * shade * 0.10 + mix(c, vec3(1.0), 0.25) * flash * shade * 0.8) * (1.0 - leather);
		rough = 0.25;
	} else if (style == 3) { // opal: broken shards deep in milky stone
		vec3 s = shards(UV + 0.012 * n.xy, 4.5);
		vec2 h = hash2(s.xy + 3.0);
		vec3 c = spectrum(h.x * 0.9 + soft * 0.9 + n.x * 0.6 - TIME * 0.04);
		float lit = pow(0.5 + 0.5 * cos(TAU * (h.y + n.x * 0.9 + n.y * 0.6 + TIME * 0.07)), 1.5);
		float crack = 1.0 - smoothstep(0.0, 0.07, s.z);
		float deep = smoothstep(0.05, 0.65, lum);
		paint = deep * mix(vec3(0.42, 0.48, 0.60), c, 0.55) * 0.8 + 0.01;
		glow = c * lit * deep * 0.85 * (1.0 - crack) + vec3(0.8, 0.9, 1.0) * crack * deep * 0.16;
		rough = 0.18;
	} else if (style == 4) { // black glass whose painted edges burn
		float edge = smoothstep(0.86, 1.0, lum) * 0.35 + smoothstep(0.35, 0.6, vivid) * smoothstep(0.15, 0.4, high);
		float wave = 0.35 + 0.65 * smoothstep(0.35, 0.65, noise(spot * 0.16 + vec3(0.0, -TIME * 0.09, 0.0)));
		vec3 c = spectrum(spot.y * 0.75 + UV.x * 0.5 + cloud * 0.8 - TIME * 0.09);
		paint = vec3(0.010, 0.010, 0.016) + lum * lum * 0.045;
		glow = c * clamp(edge, 0.0, 1.0) * wave * 1.5 + c * lum * 0.035 + color * rim * 0.5;
		rough = 0.12;
	} else if (style == 5) { // darkened silver, its stones and trim lit from inside
		float gem = smoothstep(0.02, 0.18, own.b - own.r);
		float trim = smoothstep(0.40, 0.75, lum) * (1.0 - gem);
		vec3 c = spectrum(UV.y * 1.3 - TIME * 0.12);
		paint = lum * vec3(0.42, 0.48, 0.66) * 0.9;
		glow = c * gem * (0.85 + 0.45 * sin(TIME * 2.0 - UV.y * 14.0)) * 1.7 + c * trim * 0.42 + color * rim * 0.35;
		metal = 0.35; rough = 0.28;
	} else if (style == 6) { // the Sleeper's own hide: blue and violet, with lightning that wanders
		float at = 0.5 - 0.5 * cos(TAU * (soft * 0.55 + cloud * 1.3 + TIME * 0.03));
		vec3 pearl = mix(mix(vec3(0.03, 0.55, 0.65), vec3(0.08, 0.16, 0.85), smoothstep(0.0, 0.5, at)), vec3(0.45, 0.10, 0.75), smoothstep(0.45, 1.0, at));
		float bolt = threads(vec3(UV.x * 0.55, UV.y * 1.1, 0.3 + TIME * 0.006), 34.0);
		float run = smoothstep(0.42, 0.66, noise(spot * 0.14 + vec3(0.03, -0.10, 0.02) * TIME));
		float deep = smoothstep(0.0, 0.30, lum);
		paint = pearl * (0.08 + deep * 0.9);
		glow = pearl * (0.05 + deep * 0.30) + color * rim * 0.4 + mix(vec3(0.7, 0.9, 1.0), color, 0.35) * bolt * (0.10 + 1.7 * run);
		rough = 0.35;
	} else if (style == 7) { // northern lights that climb the plate
		float fold = noise(vec3(spot.x * 0.09, spot.y * 0.03 - TIME * 0.02, spot.z * 0.09)) * 2.2;
		float veil = pow(0.5 + 0.5 * sin(TAU * (spot.y * 0.95 + fold * 1.9 - TIME * 0.14)), 4.0);
		vec3 c = spectrum(0.40 + spot.y * 0.42 + fold * 0.45 - TIME * 0.03);
		float deep = smoothstep(0.08, 0.75, lum);
		paint = deep * vec3(0.10, 0.13, 0.24);
		glow = c * veil * (0.08 + deep * 0.75) + c * deep * 0.05 + c * rim * 0.4;
		metal = 0.2; rough = 0.22;
	} else if (style == 8) { // mother of pearl
		vec3 pale = mix(vec3(1.0, 0.97, 0.95), color * 1.6, 0.5);
		float fine = smoothstep(0.03, 0.50, lum);
		paint = pale * (0.10 + 0.90 * fine) * 0.85;
		glow = color * (0.03 + pow(soft, 2.0) * 0.30) * (0.3 + 0.7 * fine);
		rough = 0.2;
	} else if (style == 9) { // a window into the Sleeper's dream: clouds and stars behind the armor
		float strap = smoothstep(0.26, 0.46, high);
		vec3 deep = vec3(UV * vec2(1.0, 2.0), 0.0) - vec3(view.xy, 0.0) * 0.16;
		float dust = noise(vec3(deep.xy * 0.42, TIME * 0.008)), far = noise(vec3(deep.xy * 0.9 + 0.4, 0.5 - TIME * 0.01));
		vec3 c = spectrum(dust * 1.3 + deep.y * 0.20 + 0.55);
		vec3 sky = c * pow(smoothstep(0.40, 0.78, dust * 0.6 + far * 0.4), 2.4) * 0.55 + vec3(0.004, 0.004, 0.016);
		for (float k = 0.0; k < 2.0; k += 1.0) {
			vec2 p = (deep.xy - view.xy * 0.10 * k) * (11.0 + 8.0 * k), cell = floor(p), h = hash2(cell + k * 17.0);
			float star = smoothstep(0.17, 0.0, length(p - cell - 0.25 - 0.5 * h)) * step(0.5, hash2(cell + 5.0 + k).x);
			sky += mix(vec3(1.0), spectrum(h.x), 0.5) * star * (0.9 + 0.8 * sin(TIME * (1.0 + 2.0 * h.y) + h.x * TAU));
		}
		paint = mix(vec3(0.008), lum * vec3(0.75, 0.80, 1.0), strap);
		glow = mix(sky, color * lum * 0.25, strap) + color * rim * 0.4;
		rough = 0.25;
	} else { // dark leather that breaks open over prismatic light
		vec3 s = shards(UV + (noise(vec3(UV * 2.0, 0.2)) - 0.5) * 0.10, 4.2);
		float crack = 1.0 - smoothstep(0.012, 0.075, s.z), near = exp(-s.z * 10.0);
		vec3 c = spectrum(UV.y * 1.3 + UV.x * 0.6 + cloud * 0.8 - TIME * 0.08);
		float beat = 0.65 + 0.35 * sin(TIME * 1.4 - spot.y * 1.6);
		paint = lum * vec3(0.55, 0.52, 0.66) * (1.0 - crack);
		glow = c * (crack * 1.6 + near * 0.25) * beat + mix(c, vec3(1.0), 0.6) * pow(crack, 4.0) * 0.4;
		rough = 0.5;
	}
	ALBEDO = paint;
	EMISSION = glow;
	METALLIC = metal;
	ROUGHNESS = rough;
	SPECULAR = 0.6;
	NORMAL = n;
}
