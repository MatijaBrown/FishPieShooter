#version 460 core
#extension GL_ARB_bindless_texture : require

struct MaterialData {
    float colour[3];
};

layout(binding = 3, std430) readonly buffer materials {
    MaterialData material_data[];
};

layout(binding = 4, std430) readonly buffer lights {
    float ambient_colour[3];

    float point_light_pos[3];
    float point_light_colour[3];
    float point_light_attenuation[3];
};

vec3 calc_point(vec3 frag_position, vec3 n) {
    vec3 pos = vec3(point_light_pos[0], point_light_pos[1], point_light_pos[2]);
    vec3 colour = vec3(point_light_colour[0], point_light_colour[1], point_light_colour[2]);
    vec3 attenuation = vec3(point_light_attenuation[0], point_light_attenuation[1], point_light_attenuation[2]);

    float distance = length(pos - frag_position);
    float att = 1.0 / (attenuation.x + (attenuation.y * distance) + (attenuation.z * distance * distance));

    vec3 light_dir = normalize(pos - frag_position);
    float diff = max(dot(n, light_dir), 0.0);

    return diff * att * colour;
}

vec3 get_colour(uint index) {
    return vec3(
        material_data[index].colour[0],
        material_data[index].colour[1],
        material_data[index].colour[2]
    );
}

layout(location = 0) flat in uint in_material_id;
layout(location = 1) in vec2 in_uv;
layout(location = 2) in vec4 in_frag_position;
layout(location = 3) in mat3 in_tbn;

layout(location = 0) out vec4 out_colour;

layout(location = 0, bindless_sampler) uniform sampler2D albedo_tex;
layout(location = 1, bindless_sampler) uniform sampler2D normal_tex;

void main(void) {
    vec3 n = texture(normal_tex, in_uv).xyz;
    n = (n * 2.0) - 1.0;
    n = normalize(in_tbn * n);

    vec3 albedo = texture(albedo_tex, in_uv).rgb;

    vec3 amb_colour = vec3(ambient_colour[0], ambient_colour[1], ambient_colour[2]);
    vec3 point_colour = calc_point(in_frag_position.xyz, n);

    out_colour = vec4(albedo * (amb_colour + point_colour), 1.0);
}