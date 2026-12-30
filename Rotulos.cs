using Triforge.Api;

namespace ZeldaCastellano;

/// <summary>
/// Los rótulos del menú de objetos y del marcador, que en el juego son tiles y no textos. Cada fotograma se mira qué
/// rótulo inglés ha escrito el juego en su mapa de tiles y se dibuja encima el castellano: así vale para cualquier
/// objeto o nivel sin repetir la lógica del juego.
/// </summary>
internal static class Rotulos
{
    private const int MapaTiles = 0x1000, Columnas = 32;      // la copia en RAM del mapa del menú (uvram_screen)
    private const int ModuloMenu = 0x0e, SubmoduloObjetos = 1;
    private const int PantallaMenu = 257;                     // el menú está en la pantalla de encima (y la capa, un píxel más arriba)
    private const int Vacio = 0xf5;
    private const uint Blanco = 0xfff8f8f8, Negro = 0xff000000;

    // (el fondo negro tapa la palabra inglesa; la castellana, más larga a veces, puede salirse de él)
    private sealed record Rotulo(int X, int Y, int Ancho, int[] Tiles, ModImage Fondo, ModImage Letras, int LetrasX)
    {
        public bool Visible;
    }

    private static readonly List<Rotulo> s_rotulos = new();
    private static ModImage s_vida;

    public static void Cargar()
    {
        Nombres();
        Acciones();
        Titulos();
        s_vida = Marcador("VIDA");
        Game.Ui.Hud.HideNumber(HudPart.Life, true);
        Game.Events.Frame.Ended.Subscribe(_ => Dibujar());
    }

    private static void Dibujar()
    {
        if (!Game.Graphics.IsHudShown)
            return;
        // (DrawHud usa las coordenadas de la capa del marcador, que ya baja con el menú)
        var (vx, vy) = Game.Ui.Hud.NumberAt(HudPart.Life);
        Game.Graphics.DrawHud(s_vida, 0, vx + 16, vy - 2);

        var m = Game.Memory;
        if (m.main_module_index != ModuloMenu || m.submodule_index != SubmoduloObjetos)
            return;
        // Primero todos los fondos: así ninguno corta la palabra de al lado.
        foreach (var r in s_rotulos)
            if (r.Visible = Esta(r))
                Game.Graphics.DrawHud(r.Fondo, 0, r.X * 8, r.Y * 8 - PantallaMenu);
        foreach (var r in s_rotulos)
            if (r.Visible)
                Game.Graphics.DrawHud(r.Letras, 0, r.LetrasX, r.Y * 8 - PantallaMenu);
    }

    private static bool Esta(Rotulo r)
    {
        for (int i = 0; i < r.Tiles.Length; i++)
        {
            int casilla = (r.Y + i / r.Ancho) * Columnas + r.X + i % r.Ancho;
            if ((Game.Memory.Word(MapaTiles + casilla * 2) & 0x3ff) != r.Tiles[i])
                return false;
        }
        return true;
    }

    // ---- El nombre del objeto elegido: dos líneas de ocho tiles ----

    private static void Nombres()
    {
        int[] arco = { 0x16b, 0x16c };
        Nombre(Tiles(""), arco, "", "ARCO");
        Nombre(Tiles(""), new[] { 0x16b, 0x16c, 0x16e, 0x16f, 0x17c, 0x17d, 0x17e, 0x17f }, "ARCO Y", "FLECHAS");
        Nombre(new[] { 0x16b, 0x16c, Vacio, 0x16e, 0x16f, Vacio, Vacio, Vacio }, new[] { 0x178, 0x179, 0x17a, 0x17b, 0x17c, 0x17d, 0x17e, 0x17f }, "ARCO Y FL.", "DE PLATA");
        Nombre(Tiles(""), new[] { 0x170, 0x171, 0x172, 0x173, 0x174, 0x175, 0x176, 0x177 }, "", "BUMERÁN");
        Nombre(new[] { 0, 1, 2, 3, 4, 5, 6, 7 }, new[] { 8, 9 }, "RED CAZA-", "BICHOS");
        Nombre("", "HOOKSHOT", "", "GANCHO");
        Nombre("", "BOMB", "", "BOMBAS");
        Nombre("", "MUSHROOM", "", "SETA");
        Nombre("MAGIC", " POWDER", "POLVOS", "MÁGICOS");
        Nombre("", "FIREROD", "VARA DE", "FUEGO");
        Nombre("", "ICEROD", "VARA DE", "HIELO");
        Nombre("", "BOMBOS", "", "BOMBOS");
        Nombre("", "ETHER", "", "ÉTER");
        Nombre("", "QUAKE", "", "TEMBLOR");
        Nombre("", "LAMP", "", "FAROL");
        Nombre("MAGIC", "  HAMMER", "MARTILLO", "MÁGICO");
        Nombre("", "SHOVEL", "", "PALA");
        Nombre("", "FLUTE", "", "FLAUTA");
        Nombre("BOOK OF", "MUDORA", "LIBRO DE", "MUDORA");
        Nombre("CANE OF", " SOMARIA", "BASTÓN DE", "SOMARIA");
        Nombre("CANE OF", "   BYRNA", "BASTÓN DE", "BYRNA");
        Nombre("MAGIC", "   CAPE", "CAPA", "MÁGICA");
        Nombre("MAGIC", "  MIRROR", "ESPEJO", "MÁGICO");
        Nombre("", "BOTTLE", "", "FRASCO");
        Nombre("LIFE", "MEDICINE", "MEDICINA", "DE VIDA");
        Nombre("MAGIC", "MEDICINE", "MEDICINA", "DE MAGIA");
        Nombre("CURE.ALL", "MEDICINE", "MEDICINA", "TOTAL");
        Nombre("", "FAERIE", "", "HADA");
        Nombre("", "BEE", "", "ABEJA");
        Nombre("", "GOOD BEE", "ABEJA", "BUENA");
        Nombre("NOT", "ASSIGNED", "SIN", "ASIGNAR");
    }

    private static void Nombre(string alto, string bajo, string uno, string dos) => Nombre(Tiles(alto), Tiles(bajo), uno, dos);

    private static void Nombre(int[] alto, int[] bajo, string uno, string dos)
    {
        const int Ancho = 8, X = 22, Y = 8;
        var l = new Lienzo(Ancho * 8, 16);
        // A la izquierda y con las letras separadas dos píxeles, como en el juego, si la palabra cabe así.
        l.Escribir(uno, 1, 0, Hueco(uno));
        l.Escribir(dos, 1, 8, Hueco(dos));
        s_rotulos.Add(new Rotulo(X, Y, Ancho, Rellenar(alto, Ancho).Concat(Rellenar(bajo, Ancho)).ToArray(), Fondo(Ancho * 8, 16), l.Imagen(), X * 8));
    }

    private static int Hueco(string texto) => texto != "" && Lienzo.Medir(texto, 2) > 62 ? 1 : 2;

    // ---- Lo que hace el botón A: cinco tiles por palabra ----

    private static void Acciones()
    {
        // (de «LIFT.1» se deja la cifra del juego: es la fuerza de Link, según los guantes)
        for (int nivel = 1; nivel <= 3; nivel++)
            Accion(4, 23, Tiles("LIFT").Append(0x126 + nivel).ToArray(), "ALZAR", 29, tapados: 4);
        Accion(9, 23, Tiles(" READ"), "LEER", 77);
        Accion(14, 23, Tiles(" TALK"), "HABLAR", 110);
        Accion(4, 25, Tiles("PULL "), "TIRAR", 29);
        Accion(9, 25, Tiles(" RUN "), "CORRER", 69);
        Accion(14, 25, Tiles(" SWIM"), "NADAR", 117);
    }

    // `x`: donde empieza la palabra, en píxeles.
    private static void Accion(int columna, int fila, int[] tiles, string texto, int x, int tapados = 5)
    {
        var l = new Lienzo(Lienzo.Medir(texto), 8);
        l.Escribir(texto, 0, 0);
        s_rotulos.Add(new Rotulo(columna, fila, 5, Rellenar(tiles, 5), Fondo(tapados * 8, 8), l.Imagen(), x));
    }

    // ---- Los títulos de los recuadros ----

    private static void Titulos()
    {
        Titulo(3, 5, new[] { 0x6e, 0x6f }, "OBJETOS");
        Titulo(3, 21, new[] { 0x82, 0x83 }, "ACCIÓN");
        Titulo(22, 22, new[] { 0x79, 0x7a, 0x7b, 0x7c, 0x8c }, "EQUIPO");
        Titulo(22, 26, new[] { 0x69, 0x6a, 0x6b, 0x6c, 0x6d, 0x6e, 0x6f }, "MAZMORRA");
        Titulo(22, 12, new[] { 0x121, 0x122, 0x123, 0x124, 0x13f }, "COLGANTES");
        Titulo(22, 12, new[] { 0x12f, 0x134, 0x135, 0x136, 0x137 }, "CRISTALES");
    }

    private static void Titulo(int columna, int fila, int[] tiles, string texto)
    {
        // Como en el juego: OBJETOS y ACCIÓN cortan la línea del marco; los demás van dentro de su recuadro.
        int margen = columna == 3 ? 2 : 1;
        int ancho = Math.Max(tiles.Length * 8, LetraPequena.Medir(texto) + 2 * margen);
        var l = new Lienzo(ancho, 8);
        LetraPequena.Escribir(l, texto, margen, 5, Blanco);
        s_rotulos.Add(new Rotulo(columna, fila, tiles.Length, tiles, Fondo(ancho, 8), l.Imagen(), columna * 8));
    }

    // ---- «VIDA» sobre los corazones, con el fondo transparente ----

    private static ModImage Marcador(string texto)
    {
        const int Ancho = 64, Raya = 12;
        int letras = LetraPequena.Medir(texto, grande: true);
        int x = (Ancho - letras) / 2;
        var l = new Lienzo(Ancho, 8);
        for (int i = 0; i < Raya; i++)
        {
            l.Punto(x - 4 - Raya + i, 3, Blanco);
            l.Punto(x + letras + 3 + i, 3, Blanco);
        }
        LetraPequena.Escribir(l, texto, x, 6, Blanco, grande: true);
        l.Contorno(Negro);
        return l.Imagen();
    }

    // ---- Utilidades ----

    private static ModImage Fondo(int ancho, int alto)
    {
        var negro = new uint[ancho * alto];
        Array.Fill(negro, Negro);
        return new ModImage(ancho, alto, negro);
    }

    private static int[] Tiles(string s) => s.Select(c => c == ' ' ? Vacio : c == '.' ? 0x16a : 0x150 + c - 'A').ToArray();

    private static int[] Rellenar(int[] tiles, int ancho) => tiles.Concat(Enumerable.Repeat(Vacio, ancho - tiles.Length)).ToArray();
}
