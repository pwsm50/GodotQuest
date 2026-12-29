shader_type spatial;
render_mode unshaded, blend_mix, cull_disabled, depth_draw_never, depth_test_disabled, shadows_disabled, fog_disabled;

// The dark air among the crowns of giant trees: a layer that follows the ground, thicker with height until it closes. One
// screen-wide sheet, drawn before all that is see-through.
uniform sampler2D depth_tex : hint_depth_texture, repeat_disable, filter_nearest;
uniform sampler2D ground_tex : repeat_disable, filter_linear;
uniform sampler2D noise_tex : repeat_enable, filter_linear_mipmap;
uniform vec2 ground_from;
uniform vec2 ground_size = vec2(1.0);
uniform float ground_low = 0.0;
uniform float begins = 45.0;
uniform float closed = 85.0;
uniform vec3 haze_color = vec3(0.1); // the zone's own fog, linear
uniform vec3 dark_color = vec3(0.1); // the same, grayer, and never as good as black by day
uniform float haze = 0.003;
uniform float edge_light = 0.085; // of that, where the layer begins
uniform float deep_light = 0.022; // where it is closed

const int STEPS = 10;
const float SWELL = 13.0; // meters by which its underside hangs down or draws back

void vertex() {
	POSITION = vec4(VERTEX.xy * 2.0, 1.0, 1.0);
}

float swell(vec2 at) {
	return textureLod(noise_tex, at * 0.0021 + vec2(0.0016, 0.0011) * TIME, 0.0).r * 0.65 + textureLod(noise_tex, at * 0.0067 - vec2(0.0012, 0.0021) * TIME, 0.0).r * 0.35;
}

// How far into the layer: 0 where it begins, 1 where it is closed.
float into(vec3 p) {
	float ground = textureLod(ground_tex, (p.xz - ground_from) / ground_size, 0.0).r;
	return (p.y - ground - begins + (swell(p.xz) - 0.5) * 2.0 * SWELL) / (closed - begins);
}

// The sum of the thickness up to there.
float sum_to(float u) {
	return u <= 0.0 ? 0.0 : u < 1.0 ? u * u * 0.5 : u - 0.5;
}

void fragment() {
	float d = max(textureLod(depth_tex, SCREEN_UV, 0.0).r, 1e-6);
	vec4 v = INV_PROJECTION_MATRIX * vec4(SCREEN_UV * 2.0 - 1.0, d, 1.0);
	vec3 eye = INV_VIEW_MATRIX[3].xyz;
	vec3 ray = (INV_VIEW_MATRIX * vec4(v.xyz / v.w, 1.0)).xyz - eye;
	float reach = min(length(ray), 3000.0);
	ray = normalize(ray);
	// Nothing lies lower than this, so most of the picture is done here.
	float under = ground_low + begins - SWELL;
	float from = 0.0;
	if (eye.y < under) {
		if (eye.y + ray.y * reach <= under) discard;
		from = (under - eye.y) / ray.y;
	}
	// The steps are the same for whatever ends the ray, or a tree would stand out from the air behind it. One that rises
	// steeply needs less way until nothing shows through, and longer steps later on.
	float whole = (closed - begins + 90.0) / max(abs(ray.y), 0.12);
	float clear = 1.0, first = -1.0;
	vec3 light = vec3(0.0);
	float a = into(eye + ray * from);
	float last = from;
	for (int i = 0; i < STEPS && last < reach && clear > 0.004; i++) {
		float part = float(i + 1) / float(STEPS);
		float full = from + whole * part * part;
		float t = min(full, reach), len = t - last;
		last = t;
		float b = into(eye + ray * t);
		float thick = abs(b - a) > 0.001 ? (sum_to(b) - sum_to(a)) / (b - a) : clamp(a, 0.0, 1.0);
		if (thick > 0.0) {
			if (first < 0.0) first = t - len * (a < 0.0 && b > a ? b / (b - a) : 1.0);
			float stop = 1.0 - exp(-thick * len * 6.5 / (closed - begins));
			light += clear * stop * mix(edge_light, deep_light, smoothstep(0.0, 0.7, (a + b) * 0.5));
			clear *= 1.0 - stop;
		}
		a = b;
	}
	float solid = 1.0 - clear;
	if (solid < 0.003) discard;
	// Far away the air below the crowns lies before it,
	// but only in part, because no sun reaches it.
	vec3 color = mix(haze_color, dark_color * light / solid, exp(-max(first, 0.0) * haze * 0.4));
	ALBEDO = max(color + (fract(52.9829189 * fract(dot(FRAGCOORD.xy, vec2(0.06711056, 0.00583715)))) - 0.5) / 700.0, 0.0);
	ALPHA = solid;
}
