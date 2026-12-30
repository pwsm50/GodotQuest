// Banks of thick fog in the gaps between the old zones of a joined one, see FogBank in Shared/JoinedZones.cs. They stand at a place of
// the world, unlike the fog of the zone, so one sees them from far away and walks up to them.
const int MOST_BANKS = 8; // ZoneSky.Banks.cs
uniform int banks = 0;
uniform vec4 bank_land[MOST_BANKS]; // from x and z, to x and z
uniform vec4 bank_air[MOST_BANKS]; // its top, how soft its ends along x are, its sides along z, and how much it takes away per meter

// How much is left of whatever lies that far along the ray.
float past_banks(vec3 eye, vec3 ray, float reach, float jitter) {
	float sum = 0.0;
	vec3 inv = 1.0 / (ray + vec3(1e-6));
	for (int i = 0; i < banks; i++) {
		vec4 land = bank_land[i], air = bank_air[i];
		float over = air.x * 0.8; // it thins out over so many meters, or it would look like a wall from far away
		vec2 t0 = (land.xy - eye.xz) * inv.xz, t1 = (land.zw - eye.xz) * inv.xz;
		vec2 low = min(t0, t1), high = max(t0, t1);
		float from = max(max(low.x, low.y), 0.0), to = min(min(high.x, high.y), reach);
		float lid = (air.x - eye.y) * inv.y; // where the ray crosses its top
		if (eye.y < air.x) { if (ray.y > 0.0) to = min(to, lid); }
		else if (ray.y < 0.0) from = max(from, lid);
		else continue;
		if (to <= from) continue;
		float part = (to - from) / 10.0, thick = 0.0;
		for (int k = 0; k < 10; k++) {
			vec3 p = eye + ray * (from + (float(k) + jitter) * part);
			vec2 inside = smoothstep(vec2(0.0), air.yz, min(p.xz - land.xy, land.zw - p.xz));
			// Its upper side rolls slowly in broad swells.
			float swell = sin(p.x * 0.011 + TIME * 0.021) * 0.6 + sin(p.x * 0.029 - TIME * 0.033 + p.z * 0.017) * 0.4;
			float high = clamp((air.x - p.y) / over - 0.22 * (swell + 1.0) * clamp(p.y / air.x, 0.0, 1.0), 0.0, 1.0);
			thick += inside.x * inside.y * high * high;
		}
		sum += thick * part * air.w;
	}
	return exp(-sum);
}
