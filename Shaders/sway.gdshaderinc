// What stands in the wind. Whoever includes this has the global values wind and wind_time (ZoneSky), and in CUSTOM0 how many
// meters a corner gives way in a storm: x bends with the whole tree, y flutters by itself.
global uniform vec4 wind; // where to in x and z, how strong, and how lively leaves are
global uniform float wind_time; // seconds, anew after 600

// So many times in 600 seconds, so that nothing jumps when the time begins anew.
float beat(float times, float phase) {
	return sin(wind_time * times * 0.010471975512 + phase);
}

vec3 swayed(vec3 at, vec2 give) {
	if (give.x + give.y <= 0.0 || wind.z <= 0.0) return at;
	vec2 across = vec2(-wind.y, wind.x);
	// Gusts run over the land with the wind. Neighbors do not quite move together.
	float along = dot(at.xz, wind.xy), beside = dot(at.xz, across);
	float gust = 0.5 + 0.3 * beat(47.0, -along * 0.021 + beside * 0.006) + 0.2 * beat(83.0, -along * 0.037 - beside * 0.013);
	float rock = 0.32 * beat(131.0, -along * 0.05 + beside * 0.031) + 0.14 * beat(217.0, -along * 0.04 - beside * 0.057);
	float side = 0.3 * beat(97.0, along * 0.029 + beside * 0.043);
	at.xz += (wind.xy * (gust * 0.75 + rock) + across * side) * give.x * wind.z;
	float shake = give.y * wind.w;
	at += shake * vec3(
		beat(311.0, dot(at, vec3(0.71, 0.93, 0.37))) + 0.5 * beat(523.0, dot(at, vec3(1.3, -0.6, 0.9))),
		0.8 * beat(389.0, dot(at, vec3(-0.43, 0.61, 0.83))),
		beat(347.0, dot(at, vec3(0.39, -0.83, 0.77))) + 0.5 * beat(487.0, dot(at, vec3(-0.8, 0.7, 1.2)))) * 0.6;
	return at;
}
