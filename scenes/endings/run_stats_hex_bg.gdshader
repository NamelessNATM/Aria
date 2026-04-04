shader_type canvas_item;

uniform vec4 bg_colour : source_color = vec4(0.0392157, 0.054902, 0.0784314, 1.0);
uniform vec4 line_colour : source_color = vec4(0.0, 0.666667, 0.533333, 0.1);
uniform vec2 u_size_px = vec2(1280.0, 720.0);
/// Approximate wireframe hex tiling period in pixels (matches HTML 40px SVG cell).
uniform float hex_period_px : hint_range(16.0, 80.0) = 40.0;

void fragment() {
	vec2 uv = UV * u_size_px * (6.2831853 / hex_period_px);
	float l1 = sin(uv.x * 1.15470053838 + uv.y * 0.57735026919);
	float l2 = sin(-uv.x * 1.15470053838 + uv.y * 0.57735026919);
	float l3 = sin(uv.y);
	float m = max(max(abs(l1), abs(l2)), abs(l3));
	float edge = smoothstep(0.92, 0.985, m);
	vec4 col = mix(bg_colour, line_colour, edge * line_colour.a);
	COLOR = col;
}
