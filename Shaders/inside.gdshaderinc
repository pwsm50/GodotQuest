// How much of a surface's light is left once the daylight is gone that no roof keeps out by itself. The light of the sky knows no
// walls, so it would be as bright in a tunnel as outside. What lamps throw stays, which is why the nearest are counted here again.
// Whoever includes this has a depth_tex. Used by daylight_sheet.gdshader, and by those that show a copy of the screen, where that
// sheet is missing. ZoneSky.Inside.cs sets all of it.
#include "res://Shaders/daylight.gdshaderinc"
global uniform vec3 day_sky; // the light of the sky on a surface
global uniform vec3 day_inside; // what is left of it where none comes in
global uniform vec4 day_sun; // toward the sun or moon, and how far its shadows reach
global uniform vec3 day_sun_color;
global uniform vec4 day_fog; // its light and its thickness
global uniform sampler2D day_lamps : filter_nearest, repeat_disable; // two pixels each: place and reach, light and falloff
global uniform float day_lamp_count;

// The same for the light of the sky alone.
vec3 inside_share(float light) {
	return mix(day_inside, day_sky, light) / max(day_sky, vec3(1e-4));
}

vec3 inside_spot(vec2 uv, mat4 inv_projection, mat4 to_world) {
	vec4 v = inv_projection * vec4(uv * 2.0 - 1.0, max(textureLod(depth_tex, uv, 0.0).r, 1e-6), 1.0);
	return (to_world * vec4(v.xyz / v.w, 1.0)).xyz;
}

vec3 inside_light(vec2 uv, vec2 pixel, mat4 inv_projection, mat4 to_world) {
	if (day_ready <= 0.0 || textureLod(depth_tex, uv, 0.0).r <= 0.0) return vec3(1.0);
	vec3 at = inside_spot(uv, inv_projection, to_world), eye = to_world[3].xyz;
	// The nearer neighbors, or edges would get a slope of their own.
	vec3 right = inside_spot(uv + vec2(pixel.x, 0.0), inv_projection, to_world) - at, left = at - inside_spot(uv - vec2(pixel.x, 0.0), inv_projection, to_world);
	vec3 down = inside_spot(uv + vec2(0.0, pixel.y), inv_projection, to_world) - at, up = at - inside_spot(uv - vec2(0.0, pixel.y), inv_projection, to_world);
	vec3 across = cross(dot(right, right) < dot(left, left) ? right : left, dot(down, down) < dot(up, up) ? down : up);
	vec3 ray = at - eye;
	float reach = length(ray);
	ray /= max(reach, 1e-4);
	vec3 n = dot(across, across) > 0.0 ? normalize(across) : -ray;
	if (dot(n, ray) > 0.0) n = -n;
	float open = daylight(at + n * 0.8);
	float veil = 1.0 - exp(-reach * day_fog.w);
	float air = 1.0;
	if (veil > 0.02) air = (daylight(eye) + daylight(eye + ray * reach * 0.3) + daylight(eye + ray * reach * 0.65) + open) * 0.25;
	if (open > 0.995 && air > 0.995) return vec3(1.0);

	vec3 lamps = vec3(0.0);
	for (int i = 0; i < int(day_lamp_count); i++) {
		vec4 lamp = texelFetch(day_lamps, ivec2(0, i), 0);
		vec3 to = lamp.xyz - at;
		float far = length(to);
		if (far >= lamp.w) continue;
		vec4 shine = texelFetch(day_lamps, ivec2(1, i), 0);
		float part = far / lamp.w;
		part = 1.0 - part * part * part * part;
		lamps += shine.rgb * part * part * pow(max(far, 0.05), -shine.a) * max(dot(n, to / max(far, 1e-3)), 0.0);
	}
	// Where the shadows end, or without any, the sun shines through every roof.
	vec3 sun = day_sun_color * max(dot(n, day_sun.xyz), 0.0) * smoothstep(day_sun.w * 0.8, max(day_sun.w, 0.01), reach);
	vec3 whole = day_sky + lamps + sun;
	vec3 surface = (mix(day_inside, day_sky, open) + lamps + sun * open) / max(whole, vec3(1e-4));
	// Lit air lies before it, more the farther it is, and is as dark as the places it lies in.
	vec3 fog = day_fog.rgb * veil, body = whole * 0.3 * (1.0 - veil);
	return mix(surface, inside_share(air), fog / max(fog + body, vec3(1e-4)));
}
