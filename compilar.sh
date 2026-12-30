#!/usr/bin/env bash
# Compila el mod en download/ZeldaCastellano-<versión>.tfmod y genera es.po (los menús y el lanzador de Triforge).
# Uso: TRIFORGE=/ruta/de/Triforge ./compilar.sh     (hacen falta el SDK de .NET 9 y Python 3)
set -euo pipefail
AQUI="$(cd "$(dirname "$(readlink -f "$0")")" && pwd)"
: "${TRIFORGE:?Pon en TRIFORGE la carpeta donde está instalado Triforge}"
TRIFORGE="$(readlink -f "$TRIFORGE")"
OBRA="$(mktemp -d)"
trap 'rm -rf "$OBRA"' EXIT

export DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1
VERSION="$(sed -n 's:.*<Version>\(.*\)</Version>.*:\1:p' "$AQUI/ZeldaCastellano.csproj")"
mkdir -p "$AQUI/download"
dotnet build "$AQUI/ZeldaCastellano.csproj" -c Release -v quiet -o "$OBRA/ZeldaCastellano" -p:TriforgeDir="$TRIFORGE/" \
  -p:BaseIntermediateOutputPath="$OBRA/obj/" -p:MSBuildProjectExtensionsPath="$OBRA/obj/"
python3 "$AQUI/Sombreador/generar.py" "$OBRA/ZeldaCastellano/Shaders/BordeTextos.mgfx"
cd "$TRIFORGE"
./Triforge --pack "$OBRA/ZeldaCastellano" --pack-assets "$AQUI/Package" --pack-out "$AQUI/download/ZeldaCastellano-$VERSION.tfmod"
python3 "$AQUI/generar_po.py" "$AQUI/es.po" "$TRIFORGE/Languages/es.po"
