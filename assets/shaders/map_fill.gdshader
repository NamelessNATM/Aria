shader_type canvas_item;

uniform sampler2D mask_texture : repeat_disable;
uniform float fill_amount : hint_range(0.0, 1.0) = 0.0;
uniform vec4 fill_colour : source_color = vec4(0.0, 1.0, 1.0, 1.0);
// GDD §9.5 — untouched state fill #1A2030 (near-black)
uniform vec4 base_colour : source_color = vec4(0.102, 0.125, 0.188, 1.0);
uniform float country_uv_y_min = 0.0;
uniform float country_uv_y_max = 1.0;

// Thresholds (see task spec — no undocumented literals)
const float MASK_ALPHA_CUTOFF = 0.5;
const float GLOW_BAND_HEIGHT_UV = 0.015;
const float GLOW_MIX = 0.3;

void fragment() {
	vec4 mask_sample = texture(mask_texture, UV);
	if (mask_sample.a < MASK_ALPHA_CUTOFF) {
		discard;
	}

	float country_height = country_uv_y_max - country_uv_y_min;
	float local_t = (UV.y - country_uv_y_min) / max(country_height, 0.0001);
	// local_t = 0.0 at top of country, 1.0 at bottom
	bool is_filled = (1.0 - local_t) < fill_amount;

	if (is_filled) {
		COLOR = fill_colour;
	} else if ((1.0 - local_t) < (fill_amount + GLOW_BAND_HEIGHT_UV)) {
		COLOR = mix(base_colour, fill_colour, GLOW_MIX);
	} else {
		COLOR = base_colour;
	}
}
