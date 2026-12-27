// Shared by the plume and mist shaders.
#include "res://Shaders/fire.gdshaderinc"
global uniform vec3 zone_fog;
global uniform vec3 zone_light;
uniform vec3 lit_color = vec3(0.46, 0.45, 0.43);
uniform vec3 shade_color = vec3(0.17, 0.175, 0.19);
const vec3 TO_SUN = vec3(0.39, 0.72, 0.58);
