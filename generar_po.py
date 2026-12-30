#!/usr/bin/env python3
"""Genera es.po (el idioma de Triforge: menús del juego y lanzador) con los mismos textos que usa el mod.

Parte del español oficial de Triforge (Languages/es.po, de Gabriel160805, licencia MIT) si se le da como segundo argumento, y
pone encima los textos propios: así lo que Triforge añada en cada versión sale en español aunque aquí no esté traducido."""
import re
import sys
from pathlib import Path

TEXTOS = Path(__file__).resolve().parent / "Textos"


def pares(fichero):
    """Las parejas «< inglés» / «> castellano» de un fichero de textos."""
    texto = (TEXTOS / fichero).read_text(encoding="utf-8")
    return re.findall(r"^< (.*)\n> (.*)$", texto, re.M)


def comillas(s):
    # (los saltos ya vienen escritos como \n)
    return '"' + s.replace('"', '\\"') + '"'


def oficial(fichero):
    """Las frases ya traducidas de un .po (en una o varias líneas)."""
    frases = {}
    trozo = r'((?:"(?:[^"\\]|\\.)*"\s*)+)'
    for bloque in re.split(r"\n\s*\n", Path(fichero).read_text(encoding="utf-8")):
        m = re.search(r"^msgid " + trozo + r"msgstr " + trozo, bloque, re.M)
        if m:
            ingles, castellano = ("".join(re.findall(r'"((?:[^"\\]|\\.)*)"', t)).replace('\\"', '"') for t in m.groups())
            if ingles and castellano:
                frases[ingles] = castellano
    return frases


def main(destino, base=None):
    frases = oficial(base) if base and Path(base).exists() else {}
    for fichero in ("motor.txt", "po-juego.txt", "po-lanzador.txt", "po-1.11.txt"):
        frases.update(pares(fichero))
    lineas = ['msgid ""', 'msgstr ""', r'"Project-Id-Version: Triforge\n"', r'"MIME-Version: 1.0\n"',
              r'"Content-Type: text/plain; charset=UTF-8\n"', r'"Content-Transfer-Encoding: 8bit\n"',
              r'"Language: es\n"', r'"X-Name: Español\n"', ""]
    for ingles, castellano in frases.items():
        lineas += [f"msgid {comillas(ingles)}", f"msgstr {comillas(castellano)}", ""]
    Path(destino).write_text("\n".join(lineas), encoding="utf-8")
    print(f"{destino}: {len(frases)} textos")


if __name__ == "__main__":
    main(*sys.argv[1:3])
