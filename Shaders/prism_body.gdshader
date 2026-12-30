shader_type spatial;
render_mode diffuse_burley, specular_schlick_ggx, cull_back;
// Whoever the Sleeper's breastplate turned prismatic: their own skin and gear, still to be known, made of crystal that breaks the light.
// The change sweeps over them from the feet up. docs/reference/sleepers-tomb.md
#include "res://Shaders/prism.gdshaderinc"
global uniform vec3 zone_light;
uniform sampler2D skin : source_color, hint_default_white, filter_linear_mipmap_anisotropic, repeat_enable;
uniform vec4 tint : source_color = vec4(1.0);
uniform float cutout = 0.0;
uniform float amount = 1.0; // from 0, as ever, to 1
uniform float crystal = 0.0; // 0 shimmers, 1 is cut like a gem
uniform float foot = -3.0; // the lowest and the highest place of the body, in its own space
uniform float tall = 6.0;

varying vec3 spot;

void vertex() { spot = VERTEX; }

void fragment() {
	vec4 whole = texture(skin, UV) * tint;
	if (whole.a < cutout) discard;
	vec3 own = whole.rgb;
	float lum = light_of(own);
	vec3 view = normalize(VIEW), n = normalize(NORMAL);
	vec3 plane = normalize(cross(dFdx(VERTEX), dFdy(VERTEX)));
	if (dot(plane, n) < 0.0) plane = -plane;
	vec3 face = normalize(mix(n, plane, crystal * 0.85));
	float slant = 1.0 - clamp(dot(face, view), 0.0, 1.0);
	float cloud = noise(spot * 0.06 + vec3(0.0, -TIME * 0.02, 0.0));
	float hue = slant * 0.8 + face.x * 0.3 + cloud * 1.5 + spot.y * 0.13 - TIME * 0.10;
	// Red, green and blue leave a prism at slightly different places.
	vec3 color = vec3(spectrum(hue).r, spectrum(hue + 0.02).g, spectrum(hue + 0.04).b);
	float veil = threads(spot * 0.05 + vec3(0.0, -TIME * 0.02, 0.0), 14.0);
	float flash = pow(0.5 + 0.5 * sin(TIME * 1.1 + dot(face, vec3(11.0, 7.0, 5.0))), 14.0);
	float up = (spot.y - foot) / tall + (cloud - 0.5) * 0.25;
	float front = amount * 1.5 - 0.25 - up; // above 0 where the light has passed
	float changed = smoothstep(0.0, 0.06, front) * step(0.001, amount);
	float line = exp(-abs(front) * 60.0) * step(0.001, amount) * (1.0 - step(0.999, amount));

	// Their own picture stays in light and dark, so the face and every plate can still be made out.
	float drawn = 0.16 + 0.84 * smoothstep(0.0, 0.70, pow(lum, 0.6));
	vec3 paint = mix(color, own * 1.2, 0.22) * (drawn * 0.70);
	vec3 glow = color * (drawn * 0.30 + pow(slant, 3.0) * 0.55);
	glow += mix(color, vec3(1.0), 0.5) * (veil * 0.22 + flash * mix(0.10, 0.40, crystal)) * (0.25 + drawn);
	glow *= 0.45 + 0.55 * clamp(light_of(zone_light), 0.0, 1.0);
	ALBEDO = mix(own, paint, changed);
	EMISSION = glow * changed + mix(spectrum(up * 2.0 + TIME * 0.4), vec3(1.0), 0.15) * line * 1.3;
	ROUGHNESS = mix(0.9, 0.36, changed);
	SPECULAR = mix(0.08, 0.7, changed);
	METALLIC = 0.0;
	NORMAL = mix(n, face, changed);
}
