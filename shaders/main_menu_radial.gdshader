shader_type canvas_item;

/// Subtle right-side cyan wash (Tailwind cyan-950 / 20% over slate-950).
void fragment() {
	vec2 uv = UV;
	vec2 center = vec2(1.12, 0.48);
	vec2 scale = vec2(0.55, 1.0);
	float d = length((uv - center) * scale);
	float t = clamp(1.0 - d * 1.15, 0.0, 1.0);
	vec3 base = vec3(0.008, 0.024, 0.09);
	vec3 tint = vec3(0.031, 0.2, 0.27);
	vec3 col = mix(base, tint, t * 0.22);
	COLOR = vec4(col, 1.0);
}
