// The colours of one kind of filth. SludgeSurface.Dress sets them on everything made of it.
uniform sampler2D plates : repeat_enable, filter_linear_mipmap; // dark along the seams between cells
uniform sampler2D clouds : repeat_enable, filter_linear_mipmap;
uniform vec3 bile = vec3(0.030, 0.038, 0.007); // the liquid itself
uniform vec3 scum = vec3(0.23, 0.215, 0.062); // the skin on it
uniform vec3 curd = vec3(0.44, 0.41, 0.21); // froth and mould
uniform vec3 clot = vec3(0.060, 0.020, 0.009); // lumps of what nobody wants to know
global uniform vec3 zone_light;
