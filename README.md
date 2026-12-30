![Castellano, para Triforge](Package/banner.png)

# A Link to the Past en castellano, para Triforge

Mod para [Triforge](https://github.com/Lejiww/Triforge), la adaptación de aficionados de *A Link to the Past*. Pone el juego en
castellano de España.

*A fan translation into the Spanish of Spain, for Triforge. It needs your own copy of the game.*

- **Todos los diálogos**, repartidos para que quepan en su caja.
- **El menú de objetos, el marcador, las pantallas de partidas y los créditos.**
- **Los menús de Triforge**: opciones con sus explicaciones, pausa, logros y nombres de lugares.
- **Letras que faltaban**: ¿, ¡, Ñ y las mayúsculas con tilde, hechas al cargar con las letras de tu propia copia.
- **Textos de bordes limpios** con los efectos de luz de Triforge.

| Diálogos | Menú de objetos |
|---|---|
| ![Un diálogo en castellano](Package/screenshots/1-dialogo.png) | ![El menú de objetos en castellano](Package/screenshots/2-objetos.png) |
| **Logros** | **Opciones** |
| ![Los logros en castellano](Package/screenshots/3-logros.png) | ![Las opciones en castellano](Package/screenshots/4-opciones.png) |

Los botones de colores de las capturas son de otro mod, [Botones de Xbox](https://github.com/osplabdev/triforge-xbox-buttons).

## Cómo añadir el mod a Triforge

**Antes de empezar** necesitas [Triforge](https://github.com/Lejiww/Triforge/releases) 1.11.0 o posterior, con tu propia copia del juego ya añadida. Entre
paréntesis va el nombre de cada botón si tienes el lanzador en inglés.

1. **Descarga el mod:** [ZeldaCastellano-1.1.6.tfmod](https://github.com/osplabdev/triforge-castellano/raw/main/download/ZeldaCastellano-1.1.6.tfmod). No hay que descomprimirlo.
2. **Añádelo al lanzador.** Abre Triforge, entra en **Mis mods** (*My mods*), pulsa **+ Añadir un .tfmod** (*+ Add a .tfmod*) y elige
   el archivo. También puedes arrastrarlo a la ventana.
3. **Instálalo en tu perfil.** En la línea del mod pulsa **Instalar…** (*Install…*), marca tu perfil y confirma. No te saltes este
   paso: hasta entonces el mod está en la biblioteca, pero no en el juego.
4. **Añade los menús.** Descarga [es.po](https://github.com/osplabdev/triforge-castellano/raw/main/es.po) con clic derecho > «Guardar enlace como» y arrástralo a la ventana del lanzador. Completa los
   menús de Triforge y el propio lanzador, que el mod no puede cambiar del todo.
5. **Pulsa Jugar** (*Play*). Sirve también para partidas ya empezadas.

Probado con Triforge 1.11.0 en Linux y con la versión europea del juego, en inglés.

### Actualizarlo, apagarlo o quitarlo

- **Actualizarlo:** descarga el `.tfmod` nuevo y repite los pasos 2 y 3. Se conservan tus ajustes.
- **Apagarlo:** en la página de tu perfil, pestaña **Mods**, con el interruptor de su línea.
- **Quitarlo:** con la papelera de esa misma línea. El `es.po` se quita en **Ajustes** > **Idioma** (*Settings* > *Language*).

### Si algo no sale bien

| Qué pasa | Qué hacer |
|---|---|
| El juego sigue en inglés | Repasa el paso 3 y mira que el interruptor del mod esté encendido en tu perfil |
| Solo siguen en inglés algunos menús o el lanzador | Falta el paso 4 |
| El `es.po` se abre como una página de texto | Vuelve al enlace y usa clic derecho > «Guardar enlace como» |
| Triforge pide actualizarse para instalar el mod | Actualiza Triforge y vuelve a intentarlo |
| Dice que el archivo está dañado | Descarga otra vez el `.tfmod` y añádelo de nuevo |

La guía completa, en inglés, está en la [documentación de Triforge](https://github.com/Lejiww/Triforge/blob/main/docs/wiki/Installing-Mods.md).

## Corregir la traducción

Los textos están en [`Textos/`](Textos): `dialogos.txt` explica su formato al principio, `logros.txt` lleva el nombre y la descripción de
cada logro, y los demás, el inglés (`<`) y debajo el castellano (`>`). Si ves un error, abre una incidencia o propón el cambio.

Para compilar, con el SDK de .NET 9 y Python 3, en Linux o macOS:

```bash
TRIFORGE=/ruta/de/Triforge ./compilar.sh
```

## De quién es cada cosa

| Qué | De quién | Licencia |
|---|---|---|
| El juego: su historia, sus personajes y sus diálogos | Nintendo | Todos los derechos reservados |
| La traducción de los diálogos (`Textos/dialogos.txt`) | Obra de aficionados sobre el texto inglés de Nintendo, por osplab | Sin licencia: osplab no reclama derechos sobre ella |
| El código, el sombreador y las imágenes | [osplab](https://github.com/osplabdev) | [MIT](LICENSE) |
| Los textos ingleses de los menús | [Triforge](https://github.com/Lejiww/Triforge), de Lejiww | MIT |
| La traducción oficial de esos menús, base de `es.po` | [Gabriel160805](https://github.com/Gabriel160805) | MIT |
| La base técnica de Triforge | [zelda3](https://github.com/snesrev/zelda3), de snesrev y colaboradores | MIT |

La traducción y el código se han hecho con la ayuda de Claude, el modelo de IA de Anthropic. Más detalle en
[CREDITS.txt](CREDITS.txt) y [THIRD-PARTY-NOTICES.txt](THIRD-PARTY-NOTICES.txt).

Este proyecto no contiene la ROM, y no lo ha hecho, aprobado ni patrocinado Nintendo. Si representas a un titular de derechos y quieres
que se retire algo, abre una incidencia.
