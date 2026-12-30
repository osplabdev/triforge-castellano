using Triforge.Api;

namespace ZeldaCastellano;

/// <summary>
/// Las palabras escritas en los mapas de tiles de las pantallas de partidas (kBgTilemap_1 a 4: poner nombre, elegir,
/// copiar y borrar). Cada mapa es una lista de tiras: dirección, largo y tiles; las letras son de 8 x 16.
/// </summary>
internal static class Pantallas
{
    private const int Capa = 0x6000, Vacio = 0xa9, Paleta = 0x1800;

    public static void Cargar(ModContext ctx)
    {
        Escribir(1, (5, 4, " REGISTRA  TU  NOMBRE "));
        Escribir(2, (3, 5, "ELIGE  PARTIDA"), (22, 6, "COPIAR PARTIDA"), (24, 6, "BORRAR PARTIDA"));
        Escribir(3, (3, 5, "COPIAR PARTIDA"), (24, 6, "SALIR"));
        Escribir(4, (3, 5, "BORRAR PARTIDA"), (8, 4, "QUE PARTIDA QUIERES     "), (10, 4, "BORRAR ?  "), (24, 6, "SALIR"));
        CambiarFin();
    }

    // «END» en el teclado del nombre: va en mitad de una tira con otros signos, así que solo se cambian sus tres tiles.
    private static void CambiarFin()
    {
        byte[] d = Game.Data.Assets.Get("kBgTilemap_1");
        for (int abajo = 0; abajo <= 0x10; abajo += 0x10)
            for (int p = 0; p + 6 <= d.Length; p++)
                if (Es(d, p, 'E', abajo) && Es(d, p + 2, 'N', abajo) && Es(d, p + 4, 'D', abajo))
                    (d[p], d[p + 2], d[p + 4]) = ((byte)(Tile('F') + abajo), (byte)(Tile('I') + abajo), (byte)(Tile('N') + abajo));
        Game.Data.Assets.Replace("kBgTilemap_1", d);
    }

    private static bool Es(byte[] d, int p, char letra, int abajo) => d[p] == Tile(letra) + abajo && d[p + 1] == Paleta >> 8;

    // Cambia las tiras que empiezan en esa fila y columna (y la de debajo, la mitad inferior de las letras).
    private static void Escribir(int mapa, params (int Fila, int Columna, string Texto)[] textos)
    {
        string nombre = "kBgTilemap_" + mapa;
        byte[] d = Game.Data.Assets.Get(nombre);
        var salida = new List<byte>();
        int p = 0, puestas = 0;
        while (p + 4 <= d.Length && (d[p] & 0x80) == 0)
        {
            int direccion = d[p] << 8 | d[p + 1];
            bool repite = (d[p + 2] & 0x40) != 0;
            int largo = ((d[p + 2] << 8 | d[p + 3]) & 0x3fff) + 1;
            int fin = p + 4 + (repite ? 2 : largo);
            var (texto, abajo) = Buscar(textos, direccion);
            if (texto != null && !repite)
            {
                salida.Add(d[p]);
                salida.Add(d[p + 1]);
                salida.Add((byte)(d[p + 2] & 0xc0 | (texto.Length * 2 - 1) >> 8));
                salida.Add((byte)(texto.Length * 2 - 1));
                foreach (char c in texto)
                {
                    int tile = Paleta | Tile(c) + (abajo && c != ' ' ? 0x10 : 0);
                    salida.Add((byte)tile);
                    salida.Add((byte)(tile >> 8));
                }
                puestas++;
            }
            else
                salida.AddRange(d.AsSpan(p, fin - p).ToArray());
            p = fin;
        }
        salida.AddRange(d.AsSpan(p).ToArray());   // la marca de fin
        if (puestas != textos.Length * 2)
            throw new InvalidDataException($"{nombre}: {puestas} tiras cambiadas de {textos.Length * 2}");
        Game.Data.Assets.Replace(nombre, salida.ToArray());
    }

    private static (string Texto, bool Abajo) Buscar((int Fila, int Columna, string Texto)[] textos, int direccion)
    {
        foreach (var (fila, columna, texto) in textos)
        {
            int aqui = Capa + fila * 32 + columna;
            if (direccion == aqui) return (texto, false);
            if (direccion == aqui + 32) return (texto, true);
        }
        return (null, false);
    }

    // El tile de una letra: su código en el alfabeto del juego, en filas de 16 con la mitad de abajo en la siguiente.
    internal static int Tile(char c)
    {
        if (c == ' ') return Vacio;
        if (c == 'I') return 0xaf;   // (la I de estas pantallas es más ancha que la del alfabeto)
        if (c is '(' or ')') return c == '(' ? 0x85 : 0x86;
        int codigo = c == '?' ? 0x3f : c - 'A';
        return (codigo & 0xf0) << 1 | codigo & 0x0f;
    }
}
