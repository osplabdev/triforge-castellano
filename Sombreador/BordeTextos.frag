// Borde de los textos y del marcador. Triforge no ilumina ni oscurece lo que es texto, pero lo decide con una máscara
// interpolada: junto a las letras quedan píxeles del escenario sin tratar (motas en las esquinas, líneas claras en los
// lados). Aquí esos píxeles se rehacen con los colores ya terminados del centro de cada casilla. El resto no se toca.
#ifdef GL_ES
precision highp float;
#endif

uniform vec4 ps_uniforms_vec4[4];
#define SourceSize  ps_uniforms_vec4[0].xy   // la imagen en píxeles del juego
#define TextureSize ps_uniforms_vec4[1].xy   // la imagen de entrada en sus píxeles
#define OutputSize  ps_uniforms_vec4[2].xy   // la salida, en píxeles de la pantalla
#define Filtered    ps_uniforms_vec4[3].x    // 1: la entrada ya tiene el tamaño de la pantalla
uniform sampler2D ps_s0;                     // la imagen terminada hasta aquí
uniform sampler2D ps_s1;                     // el mapa de luz del juego: su alfa vale 1 en los textos y el marcador
varying vec4 vFrontColor;
varying vec4 vTexCoord0;

// Dónde lee Triforge cada píxel: el centro de su casilla, salvo en la costura de un píxel de pantalla entre dos.
vec2 Nitido(vec2 casilla, vec2 escala)
{
    vec2 margen = 0.5 - 0.5 / escala, d = fract(casilla) - 0.5;
    return floor(casilla) + (d - clamp(d, -margen, margen)) * escala + 0.5;
}

vec4 Imagen(vec2 uv)
{
    if (Filtered < 0.5)
        uv = Nitido(uv * TextureSize, max(floor(OutputSize / TextureSize), 1.0)) / TextureSize;
    return texture2D(ps_s0, uv);
}

float Texto(vec2 centro) { return step(0.5, texture2D(ps_s1, centro / SourceSize).a); }

void main()
{
    vec2 uv = vTexCoord0.xy, casilla = uv * SourceSize;
    vec4 color = Imagen(uv);
    vec2 esquina = Nitido(casilla, max(floor(OutputSize / SourceSize), 1.0)) - 0.5;
    vec2 base = floor(esquina + 0.001), peso = clamp(esquina - base, 0.0, 1.0);
    vec2 a = base + 0.5, b = a + vec2(1.0, 0.0), c = a + vec2(0.0, 1.0), d = a + 1.0;
    vec4 pesos = vec4((1.0 - peso.x) * (1.0 - peso.y), peso.x * (1.0 - peso.y), (1.0 - peso.x) * peso.y, peso.x * peso.y);
    float cuanto = dot(pesos, vec4(Texto(a), Texto(b), Texto(c), Texto(d)));
    vec2 propio = floor(casilla) + 0.5;
    float visto = step(0.5, texture2D(ps_s1, uv).a);   // lo que creyó Triforge

    if (cuanto > 0.004 && cuanto < 0.996)
        color = Imagen(a / SourceSize) * pesos.x + Imagen(b / SourceSize) * pesos.y
              + Imagen(c / SourceSize) * pesos.z + Imagen(d / SourceSize) * pesos.w;
    else if (visto != Texto(propio))
        color = Imagen(propio / SourceSize);
    gl_FragColor = vec4(color.rgb, 1.0);
}
