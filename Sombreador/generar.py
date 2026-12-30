#!/usr/bin/env python3
"""Empaqueta BordeTextos.frag (GLSL) como .mgfx, el formato de sombreadores de MonoGame (versión 10, OpenGL).

El compilador oficial (mgfxc) solo funciona en Windows; el formato es un contenedor sencillo con el GLSL dentro.
Uso: generar.py SALIDA.mgfx
"""
import hashlib
import pathlib
import struct
import sys

VERTICE = """#ifdef GL_ES
precision highp float;
#endif
uniform vec4 vs_uniforms_vec4[4];
uniform vec4 posFixup;
attribute vec4 vs_v0;
attribute vec4 vs_v1;
attribute vec4 vs_v2;
varying vec4 vFrontColor;
varying vec4 vTexCoord0;
void main()
{
    gl_Position = vec4(dot(vs_v0, vs_uniforms_vec4[0]), dot(vs_v0, vs_uniforms_vec4[1]),
                       dot(vs_v0, vs_uniforms_vec4[2]), dot(vs_v0, vs_uniforms_vec4[3]));
    vFrontColor = vs_v1;
    vTexCoord0 = vs_v2;
    gl_Position.y = gl_Position.y * posFixup.y;
    gl_Position.xy += posFixup.zw * gl_Position.ww;
    gl_Position.z = gl_Position.z * 2.0 - gl_Position.w;
}
"""
ESCALAR, VECTOR, MATRIZ, OBJETO, SINGLE, TEXTURA2D = 0, 1, 2, 3, 3, 7
# nombre, clase, tipo, filas, columnas. Los cuatro primeros van, por orden, en ps_uniforms_vec4[0..3].
PARAMETROS = [
    ("SourceSize", VECTOR, SINGLE, 1, 2), ("TextureSize", VECTOR, SINGLE, 1, 2), ("OutputSize", VECTOR, SINGLE, 1, 2),
    ("Filtered", ESCALAR, SINGLE, 1, 1),
    ("MatrixTransform", MATRIZ, SINGLE, 4, 4),
    ("PictureTexture", OBJETO, TEXTURA2D, 0, 0), ("LightMapTexture", OBJETO, TEXTURA2D, 0, 0),
]


def i32(n): return struct.pack("<i", n)


def texto(s):
    b = s.encode("ascii")
    assert len(b) < 128
    return bytes([len(b)]) + b


def bufer(nombre, tamano, puestos):
    return texto(nombre) + struct.pack("<h", tamano) + i32(len(puestos)) + b"".join(struct.pack("<iH", *p) for p in puestos)


def programa(es_vertice, codigo, muestreadores, bufer_, atributos):
    codigo = codigo.encode("ascii")
    b = bytes([es_vertice]) + i32(len(codigo)) + codigo + bytes([len(muestreadores)])
    for ranura, (nombre, parametro) in enumerate(muestreadores):
        b += bytes([0, ranura, ranura, 0]) + texto(nombre) + bytes([parametro])
    b += bytes([1, bufer_, len(atributos)])
    for nombre, uso in atributos:
        b += texto(nombre) + bytes([uso, 0]) + struct.pack("<h", 0)
    return b


def main():
    fuente = pathlib.Path(__file__).with_name("BordeTextos.frag").read_text(encoding="utf-8")
    # (los comentarios llevan tildes y el GLSL va en ASCII)
    pixel = "\n".join(l.split("//")[0].rstrip() for l in fuente.splitlines() if l.split("//")[0].strip()) + "\n"
    n = {p[0]: i for i, p in enumerate(PARAMETROS)}
    b = i32(2)
    b += bufer("ps_uniforms_vec4", 64, [(i, 16 * i) for i in range(4)])
    b += bufer("vs_uniforms_vec4", 64, [(n["MatrixTransform"], 0)])
    b += i32(2)
    b += programa(False, pixel, [("ps_s0", n["PictureTexture"]), ("ps_s1", n["LightMapTexture"])], 0, [])
    b += programa(True, VERTICE, [], 1, [("vs_v0", 0), ("vs_v1", 1), ("vs_v2", 2)])   # posición, color, coordenadas
    b += i32(len(PARAMETROS))
    for nombre, clase, tipo, filas, columnas in PARAMETROS:
        b += bytes([clase, tipo]) + texto(nombre) + texto("") + i32(0) + bytes([filas, columnas]) + i32(0) + i32(0)
        b += bytes(4 * filas * columnas)
    b += i32(1) + texto("BordeTextos") + i32(0) + i32(1) + texto("P0") + i32(0) + i32(1) + i32(0) + bytes(3)
    clave = hashlib.sha256(b).digest()[:4]   # MonoGame reconoce por ella un sombreador ya cargado
    salida = pathlib.Path(sys.argv[1])
    salida.parent.mkdir(parents=True, exist_ok=True)
    salida.write_bytes(b"MGFX" + bytes([10, 0]) + clave + b + b"MGFX")


if __name__ == "__main__":
    main()
