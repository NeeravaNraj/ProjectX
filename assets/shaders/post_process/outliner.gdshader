shader_type spatial;
render_mode unshaded, fog_disabled, depth_draw_never;

uniform sampler2D depth_texture : hint_depth_texture, repeat_disable;
uniform sampler2D norm_rough_texture : hint_normal_roughness_texture, repeat_disable, filter_linear;

uniform vec4 line_color : source_color = vec4(1.0, 1.0, 1.0, 1.0);
uniform vec4 background_color : source_color = vec4(1.0, 1.0, 1.0, 0.0);

uniform float outline_thickness : hint_range(0.1, 3.0, 0.1) = 1.0;

uniform bool map_quad_to_viewport = false;
uniform int kernel_radius:hint_range(1, 100, 1) = 1;

uniform float normal_cutoff = .5;
uniform float normal_cutoff_radius:hint_range(0, 10, .001) = .1;

uniform float depth_cutoff = .5;
uniform float depth_cutoff_radius:hint_range(0, 10, .001) = .1;

void vertex() {
	if (map_quad_to_viewport)
		//Reposition 2x2 quad at origin to cover viewport
		POSITION = vec4(-VERTEX.x * 2.0, VERTEX.y * 2.0, 1.0, 1.0);
	else
		//Default model view projection
		POSITION = PROJECTION_MATRIX * MODELVIEW_MATRIX * vec4(VERTEX, 1.0);
}

float sobel_kernel_x(ivec2 pos) {
	//https://stackoverflow.com/questions/9567882/sobel-filter-kernel-of-large-size
	return float(pos.x) / float(pos.x * pos.x + pos.y * pos.y);
}

float sobel_kernel_y(ivec2 pos) {
	//https://stackoverflow.com/questions/9567882/sobel-filter-kernel-of-large-size
	return float(pos.y) / float(pos.x * pos.x + pos.y * pos.y);
}

void fragment() {
	float depth_dx_sum = 0.0;
	float depth_dy_sum = 0.0;
	vec3 normal_dx_sum = vec3(0, 0, 0);
	vec3 normal_dy_sum = vec3(0, 0, 0);
	float kernel_abs_sum = 0.0;

	for (int j = -kernel_radius; j <= kernel_radius; ++j)
		for (int i = -kernel_radius; i <= kernel_radius; ++i)
		{
			if (i == 0 && j == 0)
				continue;

			//Normal
			ivec2 offset_co = ivec2(i, j);
			float kx = sobel_kernel_x(offset_co);
			float ky = sobel_kernel_y(offset_co);
			kernel_abs_sum += abs(kx);

			vec3 normal = texelFetch(norm_rough_texture,
				ivec2(SCREEN_UV * VIEWPORT_SIZE) + offset_co, 0).rgb * 2.0 - 1.0;
			normal_dx_sum += normal * kx;
			normal_dy_sum += normal * ky;
			
			//Depth
			float depth = texelFetch(depth_texture, ivec2(SCREEN_UV * VIEWPORT_SIZE) + offset_co, 0).r;
			vec4 upos = INV_PROJECTION_MATRIX * vec4(SCREEN_UV * 2.0 - 1.0, depth, 1.0);
			upos.xyz /= upos.w;
			//Position of fragment relative to camera
			vec3 pixel_pos = upos.xyz;
			float linear_depth = -pixel_pos.z;

			depth_dx_sum += linear_depth * kx;
			depth_dy_sum += linear_depth * ky;
		}

	float normal_mask = (length(normal_dx_sum) + length(normal_dy_sum)) / kernel_abs_sum;
	float depth_mask = sqrt(depth_dx_sum * depth_dx_sum + depth_dy_sum * depth_dy_sum);

	vec4 final_normals_col = mix(background_color, line_color,
		smoothstep(normal_cutoff - normal_cutoff_radius, normal_cutoff + normal_cutoff_radius, normal_mask));
	ALBEDO = line_color.rgb;
	ALPHA = line_color.a * smoothstep(
	    normal_cutoff - normal_cutoff_radius,
	    normal_cutoff + normal_cutoff_radius,
	    normal_mask
	);
}