shader_type canvas_item;
// The words of an omen. They come out of the dark from the middle outward, and light of every color runs through them. Distances are in the
// pixels of the interface. Scripts/UI/OmenOverlay.cs sets it up.

uniform float shown = 0.0;   // 0 to 1, how far they have come out.
uniform float gone = 0.0;    // 0 to 1, how far they have faded.
uniform float dire = 0.0;
uniform float wide = 1000.0;

varying vec2 px;

void vertex() { px = VERTEX; }

void fragment() {
	float away = abs(px.x / wide - 0.5) * 2.0;
	float here = smoothstep(away * 0.75, away * 0.75 + 0.25, shown);
	float sweep = px.x / wide * 0.8 + px.y * 0.0012 - TIME * 0.07;
	vec3 light = 0.72 + 0.28 * cos(TAU * (sweep + vec3(0.0, 0.33, 0.67)));
	// The outline is dark and stays dark.
	COLOR.rgb *= mix(vec3(0.86, 0.91, 1.0), light * 1.15, 0.35 + 0.4 * dire);
	COLOR.a *= here * (1.0 - gone);
}
