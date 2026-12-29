shader_type canvas_item;
// Every status bar of the interface. Scripts/UI/Gauge.cs sets it up.
// Distances are in the pixels of the interface, with the bar's top left corner at zero.

#define PER_BAR
#include "res://Shaders/bar.gdshaderinc"

uniform vec2 at = vec2(0.0);     // Where the bar starts inside the control.

varying vec2 px;

void vertex() {
	px = VERTEX - at;
}

void fragment() {
	vec4 paint = bar(px, max(length(vec2(dFdx(px.y), dFdy(px.y))), 0.001), TIME);
	COLOR = vec4(paint.rgb, paint.a * COLOR.a);
}
