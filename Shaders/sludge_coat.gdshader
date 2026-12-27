shader_type spatial;
render_mode cull_back, specular_schlick_ggx, shadows_disabled;
#include "res://Shaders/sludge.gdshaderinc"

// Filth stuck to someone who was in it, drawn once more over the body and everything it wears and holds.
uniform float amount = 0.0; // 1 fresh out of the sludge, 0 clean
uniform float feet = 0.0; // height of the ground they stand on
uniform float reach = 2.0; // how far up it goes, in metres

varying float high;

void vertex() {
	high = (MODEL_MATRIX * vec4(VERTEX, 1.0)).y - feet;
	// A few millimetres thick, and a hair nearer than the skin so that the two never flicker.
	vec4 at = MODELVIEW_MATRIX * vec4(VERTEX, 1.0);
	at.xyz += normalize((MODELVIEW_MATRIX * vec4(NORMAL, 0.0)).xyz) * 0.007 * amount;
	at.xyz *= 0.9985;
	POSITION = PROJECTION_MATRIX * at;
}

void fragment() {
	float big = texture(clouds, UV * 0.16 + 0.2).r;
	float fine = texture(clouds, UV * 0.6).r;
	// Runs that creep down.
	float runs = texture(clouds, vec2(UV.x * 0.7, UV.y * 0.12 - TIME * 0.004)).r;
	// Most of it hangs around the feet and legs.
	float cover = big * 0.45 + fine * 0.25 + runs * 0.30 + 0.16 * smoothstep(0.7, 0.0, high) * amount;
	float line = mix(0.70, 0.385, amount);
	float thick = cover - line - smoothstep(-0.12, 0.10, high - reach + (fine - 0.5) * 0.35) * 0.6;
	if (thick < 0.0) discard;
	vec3 color = mix(bile * 1.5, scum * 1.15, smoothstep(0.42, 0.60, fine));
	color = mix(color, clot * 1.7, smoothstep(0.52, 0.64, big) * 0.75);
	color = mix(color, curd * 0.7, smoothstep(0.60, 0.70, fine) * 0.6);
	color *= mix(0.55, 1.0, smoothstep(0.0, 0.03, thick));
	ALBEDO = color * 0.6;
	EMISSION = color * zone_light * 0.45;
	// It dries before it falls off.
	ROUGHNESS = mix(0.75, 0.22, smoothstep(0.45, 1.0, amount));
	SPECULAR = 0.25;
}
