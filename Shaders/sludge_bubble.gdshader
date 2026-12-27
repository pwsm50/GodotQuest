shader_type spatial;
render_mode cull_disabled, specular_schlick_ggx, shadows_disabled;
#include "res://Shaders/sludge.gdshaderinc"

// A big bubble: swells out of the filth, thins at the top, quivers, tears open and sinks back. Half a ball of radius 1.
// INSTANCE_CUSTOM: when it started, how long it lasts, its own number, its size in metres.
uniform float now = 0.0;

varying flat float age;
varying flat float own;
varying vec3 spot;

void vertex() {
	age = (now - INSTANCE_CUSTOM.x) / max(INSTANCE_CUSTOM.y, 0.01);
	own = INSTANCE_CUSTOM.z;
	spot = VERTEX;
	float size = INSTANCE_CUSTOM.w;
	if (age < 0.0 || age >= 1.0) size = 0.0;
	float swell = pow(smoothstep(0.0, 0.85, age), 0.55);
	float burst = smoothstep(0.88, 1.0, age);
	float quiver = sin(now * 17.0 + own * 40.0) * 0.045 * smoothstep(0.55, 0.88, age);
	float tall = mix(0.35, 0.92, smoothstep(0.1, 0.8, age)) * (1.0 - 0.8 * burst) + quiver;
	float wide = swell * (1.0 + 0.18 * burst - quiver * 0.5);
	// Its foot spreads into the scum.
	float foot = 1.0 + 0.28 * pow(clamp(1.0 - VERTEX.y, 0.0, 1.0), 4.0);
	VERTEX = vec3(VERTEX.x * wide * foot, VERTEX.y * tall * swell, VERTEX.z * wide * foot) * size;
	NORMAL = normalize(NORMAL / vec3(1.0, max(tall, 0.2), 1.0));
}

void fragment() {
	vec2 around = spot.xz * 0.21 + vec2(own * 3.7, own * 9.1);
	float grain = texture(clouds, around + spot.y * 0.13).r;
	float strings = texture(plates, around * 0.9).r;
	// It tears from the top down and leaves shreds.
	float torn = smoothstep(0.86, 0.97, age) * 1.5;
	if (torn > 0.0 && spot.y * 0.75 + grain > 1.62 - torn) discard;
	float thin = smoothstep(0.35, 0.9, age) * smoothstep(0.15, 0.9, spot.y);
	vec3 film = mix(scum * 0.85, mix(scum, curd, 0.55), thin);
	vec3 color = mix(film, clot * 1.5, smoothstep(0.50, 0.72, grain) * 0.45);
	color = mix(color, bile * 1.5, (1.0 - smoothstep(0.0, 0.22, strings)) * 0.28);
	color = mix(color, bile, smoothstep(0.22, 0.0, spot.y) * 0.7);
	if (!FRONT_FACING) { NORMAL = -NORMAL; color = bile * 2.0 + scum * 0.25; }
	// Light through the thin film.
	float rim = pow(1.0 - clamp(dot(NORMAL, VIEW), 0.0, 1.0), 2.0);
	color *= 1.0 + rim * 0.7;
	ALBEDO = color * 0.5;
	EMISSION = (color * 0.6 + film * thin * 0.10) * zone_light;
	ROUGHNESS = 0.12;
	SPECULAR = 0.4;
}
