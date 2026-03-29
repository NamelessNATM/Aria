shader_type canvas_item;

uniform vec4 bg_color : source_color = vec4(0.039, 0.055, 0.078, 1.0);

// Inigo Quilez 2D hex SDF — r tuned so cell 40×40 matches wireframe hex.
float sd_hexagon(vec2 p, float r) {
	const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
	p = abs(p);
	p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
	p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
	return length(p) * sign(p.y);
}

void fragment() {
	vec2 pix = FRAGCOORD.xy;
	vec2 cell = mod(pix, vec2(40.0));
	vec2 p = cell - vec2(20.0, 20.0);
	float d = sd_hexagon(p, 20.0);
	float line_alpha = (1.0 - smoothstep(0.0, 1.5, abs(d))) * 0.2;
	vec3 stroke_rgb = vec3(0.165, 0.208, 0.271);
	vec3 hex_layer = mix(bg_color.rgb, stroke_rgb, line_alpha);
	vec3 overlay_rgb = vec3(10.0 / 255.0, 14.0 / 255.0, 20.0 / 255.0);
	vec3 final_rgb = mix(hex_layer, overlay_rgb, 0.9);
	COLOR = vec4(final_rgb, 1.0);
}
