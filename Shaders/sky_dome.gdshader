shader_type spatial;
render_mode unshaded, blend_premul_alpha, cull_disabled, depth_draw_never, shadows_disabled, fog_disabled;

// Clouds, sun, moon and stars, drawn over the sky as one screen-wide sheet at the far end of the view. Whatever stands in
// front of the sky hides it before it costs anything.
uniform sampler2D noise_tex : repeat_enable, filter_linear_mipmap;
uniform vec3 sun_dir = vec3(0.0, 1.0, 0.0);
uniform vec3 sun_color : source_color = vec3(1.0, 0.9, 0.7);
uniform float sun_amount = 1.0;
uniform vec3 moon_dir = vec3(0.0, -1.0, 0.0);
uniform float moon_amount = 0.0;
uniform sampler2D moon_tex : source_color, repeat_disable, filter_linear_mipmap_anisotropic; // tools/build-moon.py
uniform float stars = 0.0;
uniform vec3 cloud_lit : source_color = vec3(1.0);
uniform vec3 cloud_shade : source_color = vec3(0.6);
uniform float cover = 0.45; // 0 clear, 1 closed
uniform vec2 stretch = vec2(1.0); // long rows of clouds in some skies
uniform float flash = 0.0;

void vertex() {
	POSITION = vec4(VERTEX.xy * 2.0, 0.0, 1.0);
}

float hash(vec3 p) {
	p = fract(p * 0.3183099 + vec3(0.71, 0.113, 0.419));
	p *= 17.0;
	return fract(p.x * p.y * p.z * (p.x + p.y + p.z));
}

void fragment() {
	vec4 far = INV_PROJECTION_MATRIX * vec4(SCREEN_UV * 2.0 - 1.0, 1.0, 1.0);
	vec3 dir = normalize(mat3(INV_VIEW_MATRIX) * (far.xyz / far.w));
	float above = smoothstep(-0.02, 0.10, dir.y);
	vec3 light = vec3(0.0);

	float toward = dot(dir, sun_dir);
	light += sun_color * sun_amount * above * (smoothstep(0.99955, 0.99975, toward) * 2.5 + pow(max(toward, 0.0), 350.0) * 0.5 + pow(max(toward, 0.0), 12.0) * 0.12);

	float moonward = dot(dir, moon_dir);
	float disc = 0.0;
	if (moon_amount > 0.0 && moonward > 0.9) {
		vec3 side = normalize(cross(moon_dir, vec3(0.0, 1.0, 0.0)));
		vec2 face = vec2(dot(dir, side), dot(dir, cross(moon_dir, side))) / 0.060;
		// The picture's disc fills 97 percent of it. The edge is one pixel wide at any resolution.
		vec2 at = face * 0.97 * 0.5 + 0.5;
		float pixel = max(length(dFdx(dir)), 1e-6) / 0.060;
		disc = clamp((1.0 - length(face)) / pixel + 0.5, 0.0, 1.0) * min(moon_amount, 1.0) * above;
		vec3 surface = textureGrad(moon_tex, at, vec2(pixel * 0.485, 0.0), vec2(0.0, pixel * 0.485)).rgb;
		light += moon_amount * above * vec3(0.07, 0.09, 0.15) * pow(moonward, 100.0) * (1.0 - disc);
		light = mix(light, surface * vec3(0.95, 0.98, 1.05), disc);
	}

	if (stars > 0.0 && dir.y > 0.0 && disc < 0.5) {
		vec3 p = dir * 170.0;
		vec3 cell = floor(p);
		float pick = hash(cell);
		if (pick > 0.9955) {
			vec3 at = cell + 0.3 + 0.4 * vec3(hash(cell + 7.0), hash(cell + 13.0), hash(cell + 29.0));
			// Size in pixels, so that a star stays a dot at any resolution.
			float away = length(p - at) / 170.0 / max(length(dFdx(dir)), 1e-6);
			light += stars * above * smoothstep(1.5, 0.3, away) * mix(vec3(0.75, 0.83, 1.0), vec3(1.0, 0.9, 0.75), hash(cell + 41.0)) * (0.35 + 1.1 * hash(cell + 53.0));
		}
	}

	// A flat sheet of clouds, seen in perspective and gone before it gets grainy near the horizon.
	float solid = 0.0;
	vec3 cloud = vec3(0.0);
	if (dir.y > 0.02 && cover > 0.0) {
		vec2 at = dir.xz / (dir.y + 0.12) * stretch;
		vec2 drift = vec2(0.0021, 0.0008) * TIME;
		float n = texture(noise_tex, at * 0.11 + drift).r * 0.62 + texture(noise_tex, at * 0.37 + drift * 2.3).r * 0.28 + texture(noise_tex, at * 1.1 - drift * 2.0).r * 0.10;
		float edge = mix(0.74, 0.22, cover);
		solid = smoothstep(edge, edge + 0.20, n) * smoothstep(0.02, 0.22, dir.y);
		cloud = mix(cloud_lit, cloud_shade, smoothstep(edge + 0.06, edge + 0.42, n));
		cloud += sun_color * sun_amount * pow(max(toward, 0.0), 24.0) * 0.35;
	}
	light = mix(light, cloud, solid);
	light += vec3(0.55, 0.6, 0.75) * flash * (0.25 + 0.75 * solid);
	ALBEDO = light;
	ALPHA = max(solid, disc);
}
