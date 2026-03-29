shader_type canvas_item;

uniform float viewport_height : hint_range(256.0, 4320.0, 1.0) = 1080.0;

void fragment() {
	float h = viewport_height;
	float band_h = 100.0;
	float t = fract(TIME / 8.0);
	float band_top = -100.0 + t * (h + 200.0);
	float y = FRAGCOORD.y;
	float inner = 0.0;
	if (y >= band_top && y <= band_top + band_h) {
		float v = (y - band_top) / band_h;
		float g = 1.0 - abs(v - 0.5) * 2.0;
		g = clamp(g, 0.0, 1.0);
		inner = 0.1 * g;
	}
	float overall = 0.1;
	COLOR = vec4(0.0, 0.667, 0.533, inner * overall);
}
