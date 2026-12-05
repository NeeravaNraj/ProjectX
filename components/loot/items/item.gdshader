shader_type spatial;
render_mode unshaded, blend_add, cull_disabled, depth_draw_never;

uniform vec4 glow_color : source_color = vec4(0.0, 0.8, 1.0, 1.0);
uniform float intensity = 1.5;
uniform float falloff = 1.5;
uniform float depth_offset = 0.25;

void vertex() {
    MODELVIEW_MATRIX = VIEW_MATRIX * mat4(
        INV_VIEW_MATRIX[0],
        INV_VIEW_MATRIX[1],
        INV_VIEW_MATRIX[2],
        MODEL_MATRIX[3]
    );

	vec3 center = MODELVIEW_MATRIX[3].xyz;
	MODELVIEW_MATRIX[3].xyz += normalize(center) * depth_offset;
}

void fragment() {
    float dist = length(UV - vec2(0.5)) * 2.0;
    float halo = pow(max(1.0 - dist, 0.0), falloff);

    ALBEDO = glow_color.rgb * intensity;
    ALPHA = halo * glow_color.a;
}