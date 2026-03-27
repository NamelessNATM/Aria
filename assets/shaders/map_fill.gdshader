shader_type canvas_item;

uniform sampler2D mask_texture : repeat_disable;
uniform float fill_amount : hint_range(0.0, 1.0) = 0.0;
uniform vec4 fill_colour : source_color = vec4(0.0, 1.0, 1.0, 1.0);
// GDD §9.5 — untouched state fill #1A2030 (near-black)
uniform vec4 base_colour : source_color = vec4(0.102, 0.125, 0.188, 1.0);
uniform float country_uv_y_min = 0.0;
uniform float country_uv_y_max = 1.0;
uniform float border_glow_intensity : hint_range(0.0, 1.0) = 0.0;
uniform vec4 border_glow_colour : source_color = vec4(0.0, 1.0, 1.0, 1.0);
uniform float pushback_amount : hint_range(0.0, 1.0) = 0.0;
uniform vec4 pushback_colour : source_color = vec4(0.906, 0.298, 0.235, 1.0);
uniform float pushback_front : hint_range(0.0, 1.0) = 0.0;
uniform float pushback_softness : hint_range(0.01, 0.35) = 0.08;

// Thresholds (see task spec — no undocumented literals)
const float MASK_ALPHA_CUTOFF = 0.5;
const float GLOW_BAND_HEIGHT_UV = 0.015;
const float GLOW_MIX = 0.3;
const float BORDER_GLOW_WIDTH_UV = 0.012;   // GDD §9.5
const float BORDER_GLOW_MAX_INTENSITY = 0.85; // GDD §9.5

void fragment() {
	vec4 mask_sample = texture(mask_texture, UV);
	vec4 mask_right = texture(mask_texture, UV + vec2(BORDER_GLOW_WIDTH_UV, 0.0));
	vec4 mask_left = texture(mask_texture, UV - vec2(BORDER_GLOW_WIDTH_UV, 0.0));
	vec4 mask_down = texture(mask_texture, UV + vec2(0.0, BORDER_GLOW_WIDTH_UV));
	vec4 mask_up = texture(mask_texture, UV - vec2(0.0, BORDER_GLOW_WIDTH_UV));

	bool is_inside = mask_sample.a >= MASK_ALPHA_CUTOFF;
	bool has_inside_neighbour = (
		mask_right.a >= MASK_ALPHA_CUTOFF
		|| mask_left.a >= MASK_ALPHA_CUTOFF
		|| mask_down.a >= MASK_ALPHA_CUTOFF
		|| mask_up.a >= MASK_ALPHA_CUTOFF
	);
	bool is_border_pixel = (!is_inside) && has_inside_neighbour;

	if (is_border_pixel) {
		float glow_alpha = border_glow_intensity * BORDER_GLOW_MAX_INTENSITY;
		COLOR = border_glow_colour * glow_alpha;
		COLOR.a = glow_alpha;
	} else if (!is_inside) {
		discard;
	} else {
		float country_height = country_uv_y_max - country_uv_y_min;
		float local_t = (UV.y - country_uv_y_min) / max(country_height, 0.0001);
		// local_t = 0.0 at top of country, 1.0 at bottom
		bool is_filled = (1.0 - local_t) < fill_amount;

		if (is_filled) {
			COLOR = fill_colour;
		} else if (fill_amount > 0.0 && (1.0 - local_t) < (fill_amount + GLOW_BAND_HEIGHT_UV)) {
			COLOR = mix(base_colour, fill_colour, GLOW_MIX);
		} else {
			COLOR = base_colour;
		}

		// Pushback wave rides over already controlled cyan area.
		float fill_space_y = 1.0 - local_t;
		float front_dist = abs(fill_space_y - pushback_front);
		float wave_core = 1.0 - smoothstep(pushback_softness, pushback_softness * 2.5, front_dist);
		float controlled_mask = is_filled ? 1.0 : 0.0;
		float pushback_alpha = clamp(pushback_amount * wave_core * controlled_mask, 0.0, 1.0);
		COLOR.rgb = mix(COLOR.rgb, pushback_colour.rgb, pushback_alpha);
	}
}
