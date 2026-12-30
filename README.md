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

## Instalación

Hacen falta Triforge 1.11.0 o posterior y tu propia copia del juego.

1. Descarga [ZeldaCastellano-1.1.6.tfmod](https://github.com/osplabdev/triforge-castellano/raw/main/download/ZeldaCastellano-1.1.6.tfmod) y [es.po](https://github.com/osplabdev/triforge-castellano/raw/main/es.po) (este, con clic derecho > «Guardar enlace como»).
2. En el lanzador de Triforge, añade el `.tfmod` en la página de tus mods e instálalo en tu perfil.
3. Suelta `es.po` en la ventana del lanzador. Completa los menús y el lanzador, que el mod no puede cambiar del todo.

Probado con Triforge 1.11.0 en Linux y con la versión europea del juego, en inglés.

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
