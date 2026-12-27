// The painted frames of an EverQuest animation, blended into each other instead of flipped through.
uniform sampler2DArray frames : source_color, repeat_enable, filter_linear_mipmap_anisotropic;
uniform int count = 1;
uniform float pace = 0.1; // seconds a frame
uniform bool bounce = false; // forward and back, instead of around

vec4 moving(vec2 uv) {
	int round_trip = bounce ? count * 2 - 2 : count;
	float at = mod(TIME / pace, float(round_trip));
	int a = int(at);
	int b = (a + 1) % round_trip;
	if (a >= count) a = round_trip - a;
	if (b >= count) b = round_trip - b;
	return mix(texture(frames, vec3(uv, float(a))), texture(frames, vec3(uv, float(b))), fract(at));
}
