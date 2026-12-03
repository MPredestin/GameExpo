shader_type canvas_item;

float tree(vec2 uv, float x, float width, float lean){
    float position = x + uv.y * lean;
    float trunk = abs(uv.x - position);
    return 1.0 - smoothstep(width, width + 0.003, trunk);
}

void fragment(){
    vec2 uv = UV;
    vec3 dark = vec3(0.025, 0.035, 0.055);
    vec3 light = vec3(0.22, 0.29, 0.33);

    float glow = distance(uv, vec2(0.55, 0.48));
    glow = 1.0 - smoothstep(0.0, 0.65, glow);
	glow *= 0.90 + sin(TIME * 0.6) * 0.10;
    vec3 color = mix(dark, light, glow);

    float distant = 0.0;
    distant = max(distant, tree(uv, 0.20, 0.008, 0.03));
    distant = max(distant, tree(uv, 0.35, 0.006, -0.02));
    distant = max(distant, tree(uv, 0.70, 0.009, 0.02));
    distant = max(distant, tree(uv, 0.90, 0.008, -0.04));
    color = mix(color, dark, distant * 0.35);

    float trees = 0.0;
    trees = max(trees, tree(uv, 0.08, 0.016, -0.03));
    trees = max(trees, tree(uv, 0.53, 0.012, -0.01));
    trees = max(trees, tree(uv, 0.85, 0.014, 0.03));
	
    color = mix(color, dark, trees * 0.85);
    float vignette = distance(uv, vec2(0.5));
    vignette = smoothstep(0.25, 0.7, vignette);
    color *= 1.0 - vignette * 0.8;
    COLOR = vec4(color, 1.0);
}