shader_type spatial;
render_mode cull_back, diffuse_burley, specular_schlick_ggx;
// Dense ice, the cloudy brother of ice.gdshader. The view bends where it enters and runs on through clouds, cracks and bubbles
// until the ice has swallowed it. It never leaves, so this needs no picture of what stands behind and is as solid as a wall.
#include "res://Shaders/daylight.gdshaderinc"
// Every look at a texture counts here: this fills the whole picture in a cave. So IceNoise.cs has worked out all noise beforehand.
uniform sampler3D inside_tex : repeat_enable, filter_linear_mipmap; // clouds, cracks, where cracks break off, plain noise
uniform sampler3D skin_tex : repeat_enable, filter_linear_mipmap; // slope of the dents, wear
global uniform vec3 zone_light;
uniform vec3 milk : source_color = vec3(0.80, 0.92, 0.97);
uniform vec3 deep : source_color = vec3(0.13, 0.36, 0.52);
uniform vec3 thin : source_color = vec3(0.50, 0.74, 0.85);
uniform vec3 absorption = vec3(0.95, 0.27, 0.15); // a meter
uniform float size = 1.0; // clouds, cracks and rime of a block as large as a house are this much coarser
uniform bool lake = false; // a frozen lake: one smooth sheet with long cracks, and snow that drifts onto it from its shore
uniform sampler2D shore_tex : filter_linear, repeat_disable;
uniform vec4 shore_field = vec4(0.0, 0.0, 1.0, 1.0);
uniform float bumps = 0.05;
uniform float clouds = 1.0;

const float STEPS = 5.0; // three far away
const float STEEPEST = 8.0;

varying vec3 world; // in sizes
varying vec3 face;
varying vec4 ice; // the way to each edge of the triangle, and how thick the crystal is

void vertex() {
	world = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz / size;
	face = normalize((MODEL_MATRIX * vec4(NORMAL, 0.0)).xyz);
	ice = CUSTOM0 / size;
}

// The smaller copies are for far away, where the fine grains melt together instead of flickering. Blur is for one turn a unit.
vec4 inside(vec3 at, float turns, float blur) { return textureLod(inside_tex, at, blur + log2(turns)); }
vec4 skin(vec3 at, float turns, float blur) { return textureLod(skin_tex, at, blur + log2(turns)); }

vec3 dice(vec3 cell) {
	cell = fract(cell * vec3(0.1031, 0.1030, 0.0973));
	cell += dot(cell, cell.yxz + 33.33);
	return fract((cell.xxy + cell.yxx) * cell.zyx);
}

// A wall is a heap of blocks frozen together: which one this is, and how far its rim is away.
vec4 chunk(vec3 at) {
	vec3 first = floor(at - 0.5);
	vec3 mine = vec3(0.0);
	float near = 9.0;
	float next = 9.0;
	for (int i = 0; i < 8; i++) {
		vec3 cell = first + vec3(float(i & 1), float((i >> 1) & 1), float(i >> 2));
		vec3 own = dice(cell);
		vec3 way = cell + 0.5 + (own - 0.5) * 0.7 - at;
		float far = dot(way, way);
		if (far < near) { next = near; near = far; mine = own; }
		else next = min(next, far);
	}
	return vec4(mine, sqrt(next) - sqrt(near));
}

void fragment() {
	float away = length(VERTEX) / size;
	vec3 own = normalize(face);
	vec3 ray = normalize(world * size - CAMERA_POSITION_WORLD);
	float blur = 0.5 * log2(max(length(dFdx(world)) * length(dFdy(world)), 1e-10)) + 6.58; // 96 numbers a turn

	// Worn and lumpy: broad hollows, and small dents that only show from near.
	vec4 dents = skin(world * 0.43 + 0.3, 0.43, blur);
	vec3 rough = ((skin(world * 0.11, 0.11, blur).rgb - 0.5) * 0.6 + (dents.rgb - 0.5) * 0.25 * (1.0 - smoothstep(12.0, 50.0, away))) * 2.0 * STEEPEST;
	float facet = 1.0;
	bool wall = !lake && ice.x > 9.0 && ice.y > 9.0 && ice.z > 9.0 && ice.w > 3.0;
	float thick = max(ice.w, 0.02);
	float edge = min(min(ice.x, ice.y), ice.z);
	if (wall) {
		vec4 lump = chunk(world * vec3(1.9, 1.3, 1.9) + (inside(world * 0.13, 0.13, blur).gar - 0.5) * 1.4);
		own = normalize(own + (lump.xyz - 0.5) * 1.1);
		thick = mix(0.5, 3.0, lump.y);
		edge = lump.w * 0.5;
		facet = mix(0.6, 1.45, lump.z);
	}
	vec3 bumpy = normalize(own - (rough - own * dot(rough, own)) * (lake ? bumps * 0.4 : bumps));
	if (dot(bumpy, ray) > -0.02) bumpy = normalize(bumpy - ray * (dot(bumpy, ray) + 0.05));
	NORMAL = normalize((VIEW_MATRIX * vec4(bumpy, 0.0)).xyz);

	vec3 inward = refract(ray, bumpy, 1.0 / 1.31);
	float reach = min(thick / max(-dot(inward, own), 0.35), 3.0);

	// From the surface inward: what each layer adds, dimmed by all before it.
	float jitter = fract(52.9829189 * fract(dot(FRAGCOORD.xy, vec2(0.06711056, 0.00583715))));
	float steps = STEPS - floor(smoothstep(15.0, 45.0, away) * 1.99 + jitter * 0.99);
	float stride = reach / steps;
	vec3 light = vec3(0.0);
	vec3 left = vec3(1.0);
	vec3 fade = exp(-absorption * stride);
	const vec3 TURNS = vec3(0.20, 0.11, 0.20);
	float before = 0.0;
	vec4 here = vec4(0.5);
	for (float i = 0.0; i < steps; i++) {
		here = inside((world + inward * stride * (i + mix(0.5, jitter, 0.15))) * TURNS, 0.2, blur);
		float cloud = 1.0 - exp(-smoothstep(0.42, 0.78, here.r) * stride * (wall ? 1.1 : 2.6) * clouds);
		// Cracks are thin bent sheets, broken off here and there. The view crossed one where this changes sign.
		float sheet = here.g - 0.5;
		if (sheet * before < 0.0) cloud = max(cloud, 0.55 * smoothstep(0.40, 0.62, here.b));
		before = sheet;
		left *= fade;
		light += left * milk * cloud;
		left *= 1.0 - cloud;
	}
	// What is left ends in the blue of the depths, lighter where the crystal is thin.
	float slim = exp(-thick * 1.6);
	// The far sides bend the light too: bright and dark streaks that swim as you walk past, as in the clear ice.
	vec4 leaves = inside((world + inward * reach + (here.gar - 0.5) * 1.6) * vec3(0.33, 0.145, 0.33) + 0.37, 0.33, blur);
	float swim = leaves.g;
	float streak = pow(max(1.0 - abs(leaves.a - 0.5) * 7.0, 0.0), 2.0);
	vec3 depth = mix(deep * 0.45, thin, smoothstep(0.40, 0.60, swim) * mix(0.55, 1.0, slim));
	light += left * (depth + milk * streak * 0.4);

	float worn = skin(world * 0.8, 0.8, blur).a;
	float drift = 0.0;
	if (lake) {
		// Long cracks part the sheet into plates, short ones run between them, and both are seen again deeper down.
		vec4 broad = inside(world * 0.08, 0.08, blur);
		vec4 patches = inside(world * 0.16 + 0.5, 0.16, blur);
		vec3 bent = world + vec3(broad.g - 0.5, 0.0, broad.a - 0.5) * 1.3;
		vec3 below = bent + inward * 0.35;
		float line = 0.012 + away * 0.0006;
		float cracks = 1.0 - smoothstep(0.0, line * 1.6, chunk(bent * vec3(0.32, 0.05, 0.32)).w);
		cracks = max(cracks, (1.0 - smoothstep(0.0, line * 2.0, chunk(bent * vec3(0.95, 0.05, 0.95) + 7.0).w)) * smoothstep(0.46, 0.60, patches.g) * 0.7);
		float sunk = 1.0 - smoothstep(0.0, 0.09, chunk(below * vec3(0.32, 0.05, 0.32)).w);
		light = mix(light * mix(0.5, 0.85, smoothstep(0.35, 0.65, broad.r)), milk, sunk * 0.22);
		light = mix(light, milk, cracks * 0.75 * (1.0 - smoothstep(20.0, 90.0, away) * 0.6));
		float near_snow = textureLod(shore_tex, (world.xz * size - shore_field.xy) / shore_field.zw, 0.0).r;
		float grain = worn * 0.7 + patches.r * 0.3;
		drift = smoothstep(0.22, 0.48, near_snow + (grain - 0.5) * 0.5);
		drift = max(drift, smoothstep(0.56, 0.70, patches.a * 0.7 + grain * 0.3) * 0.7);
	}

	// Rime on the worn edges.
	float width = min((0.02 + 0.07 * worn) * (1.0 + thick), thick * 0.16) * (wall ? 0.35 : 1.0);
	float rime = (1.0 - smoothstep(0.0, width, edge)) * mix(0.3, 0.85, worn) * (wall ? 0.75 * smoothstep(0.42, 0.62, dents.a) : 1.0);
	if (wall) light *= facet * vec3(0.40, 0.58, 0.85);
	rime = clamp(max(rime, smoothstep(0.56, 0.75, worn) * (wall || lake ? 0.0 : mix(0.12, 0.5, smoothstep(0.6, 0.95, own.y)))), 0.0, 0.9);

	rime = max(rime, drift * 0.95);

	float slant = 1.0 - clamp(dot(-ray, bumpy), 0.0, 1.0);
	float mirror = 0.02 + 0.98 * pow(slant, 5.0);
	float open = daylight(world * size + normalize(face) * 0.8);
	vec3 lamp = max(zone_light, vec3(0.12)) * mix(0.75, 1.0, open);

	// A wall far from any lamp still catches a gleam here and there from the mouth of the cave.
	float gleam = wall ? pow(max(dot(reflect(ray, bumpy), vec3(0.36, 0.80, 0.48)), 0.0), 24.0) * 0.25 : 0.0;

	ALBEDO = mix(light * (wall ? 1.0 : 1.0 - mirror), mix(milk, vec3(0.88, 0.89, 0.95), drift), rime);
	// The light that wanders through the ice comes out again at thin places and along the edges, and the smooth sides mirror the cave.
	EMISSION = lamp * (milk * (0.10 * slim + 0.10 * (1.0 - smoothstep(0.0, width * 3.0, edge))) + milk * (mirror * (wall ? 0.05 : 0.35) + gleam) + (wall ? light * 0.40 : vec3(0.0))) * (1.0 - rime);
	BACKLIGHT = milk * 0.35 * slim;
	ROUGHNESS = mix(0.10, lake ? 0.95 : 0.75, rime);
	SPECULAR = wall ? 0.03 : mix(0.15, 0.5, open); // deep inside there is no sky to mirror
	METALLIC = 0.0;
}
