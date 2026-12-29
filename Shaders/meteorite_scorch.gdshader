shader_type spatial;
render_mode cull_disabled, blend_mix, depth_draw_never, specular_schlick_ggx;
// The ground around the meteorite, on a copy of what lies there: burnt black, with glowing cracks close to the rock.
#define OVER_GROUND
#include "res://Shaders/meteorite.gdshaderinc"
uniform float reach = 15.0;

void fragment() {
	vec3 face = normalize((INV_VIEW_MATRIX * vec4(NORMAL, 0.0)).xyz);
	vec3 w = sides(face);
	vec3 at = world - foot;
	float slow = cloudy(at * 0.021, w), grain = cloudy(at * 0.31, w);
	float out_at = max(0.0, length(vec3(at.x, max(at.y, 0.0) * wide / tall, at.z)) - wide); // the crater climbs up beside the rock
	float near = 1.0 - out_at / reach + (slow - 0.5) * 1.1 + (grain - 0.5) * 0.30;
	near *= 1.0 - smoothstep(reach * 0.75, reach, out_at);
	float burnt = smoothstep(0.05, 0.75, near);
	if (burnt < 0.01) discard;

	float heat_here = smoothstep(0.45, 1.05, near + 0.12 * (swell(slow * 14.0) - 0.5));
	float big = broken((at + (slow - 0.5) * 3.0 + (grain - 0.5) * 0.8) * 0.085, w);
	float seam = 1.0 - smoothstep(0.0, 0.03 + 0.15 * heat_here, big + (grain - 0.5) * 0.06);
	float t = seam * heat_here * (0.55 + 0.45 * swell(slow * 14.0)) + heat_here * heat_here * 0.30 * grain;
	ALBEDO = vec3(0.022, 0.019, 0.018) * (0.5 + grain);
	EMISSION = glow(clamp(t, 0.0, 1.0)) * 1.4;
	ROUGHNESS = 0.95;
	SPECULAR = 0.1;
	ALPHA = clamp(burnt * 0.88 + t, 0.0, 0.97);
}
