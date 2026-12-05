shader_type canvas_item;

uniform float fade_start : hint_range(0.0, 1.0) = 0.4;
uniform float fade_end : hint_range(0.0, 1.0) = 1.0;

void fragment() {
    COLOR.a *= 1.0 - smoothstep(fade_start, fade_end, UV.x);
}
