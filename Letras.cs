using System.Text.RegularExpressions;
using Triforge.Api;

namespace ZeldaCastellano;

/// <summary>
/// Las letras del castellano que el juego no tiene o que Triforge no dibuja bien, hechas al cargar con las de la ROM:
/// ¿ y ¡ (girando ? y !), las mayúsculas con tilde y la Ñ (Triforge pone la tilde donde no se ve), la é, la ü y los
/// dos puntos (la ROM europea tiene esos códigos, pero con otro dibujo o con ninguno) y la í (la de Triforge se sale de
/// su ancho).
/// </summary>
internal static class Letras
{
    private const int Ancho = 8, Alto = 16, Bajada = 2;
    private const byte Contorno = 1, Relleno = 2;

    // Las del juego no se pueden sustituir: las propias ocupan caracteres de uso privado y se cambian en el texto.
    private const char E = '\ue000', U = '\ue001', DosPuntos = '\ue002', I = '\ue003';

    public static void Registrar()
    {
        Girar('?', '¿');
        Girar('!', '¡');
        foreach (var (con, sin) in new[] { ('Á', 'A'), ('É', 'E'), ('Í', 'I'), ('Ó', 'O'), ('Ú', 'U') })
            Marcar(sin, con, sobran: 3, cx => new[] { (cx, 0), (cx + 1, -1) });
        Marcar('N', 'Ñ', sobran: 3, cx => new[] { (cx - 1, 0), (cx, -1), (cx + 1, 0), (cx + 2, -1) });
        Marcar('e', E, sobran: 0, cx => new[] { (cx, -1), (cx + 1, -2) });
        Marcar('i', I, sobran: 0, cx => new[] { (cx, -1), (cx + 1, -2) });
        Marcar('u', U, sobran: 0, cx => new[] { (cx - 1, -1), (cx + 2, -1) });
        Doblar('.', DosPuntos, 6);
    }

    /// <summary>El texto con las letras que hay que cambiar por las propias (« :: » separa respuestas: no se toca).</summary>
    public static string Preparar(string texto) =>
        Regex.Replace(texto.Replace('é', E).Replace('ü', U).Replace('í', I), "(?<!:):(?!:)", DosPuntos.ToString());

    private static int AnchoDe(char letra) => Game.Texts.Picture(letra.ToString()).Width;

    // Lo que pase del ancho se quita: el juego lo pintaría suelto en la casilla siguiente.
    private static void Registrar(char letra, byte[] dibujo, int ancho)
    {
        var p = (byte[])dibujo.Clone();
        for (int i = 0; i < p.Length; i++)
            if (i % Ancho >= ancho)
                p[i] = 0;
        Game.Texts.AddLetter(letra, p, ancho);
    }

    private static void Girar(char de, char a)
    {
        byte[] p = Game.Graphics.Font.Letter(de);
        int x0 = Ancho, x1 = -1, y0 = Alto, y1 = -1;
        for (int y = 0; y < Alto; y++)
            for (int x = 0; x < Ancho; x++)
                if (p[y * Ancho + x] != 0)
                    (x0, x1, y0, y1) = (Math.Min(x0, x), Math.Max(x1, x), Math.Min(y0, y), Math.Max(y1, y));
        int baja = Math.Min(Bajada, Alto - 1 - y1);
        var g = new byte[Ancho * Alto];
        for (int y = y0; y <= y1; y++)
            for (int x = x0; x <= x1; x++)
                g[(y0 + y1 - y + baja) * Ancho + x0 + x1 - x] = p[y * Ancho + x];
        Registrar(a, g, AnchoDe(de));
    }

    // La letra `de` con una marca encima: `sobran` filas repetidas se quitan para hacerle sitio. Los puntos de la marca
    // van contados desde el centro de la letra y desde la fila de encima de ella.
    private static void Marcar(char de, char a, int sobran, Func<int, (int X, int Y)[]> marca)
    {
        byte[] original = Game.Graphics.Font.Letter(de);
        var filas = Enumerable.Range(0, Alto).Select(y => original[(y * Ancho)..((y + 1) * Ancho)]).ToList();
        int abajo = filas.FindLastIndex(f => f.Any(v => v != 0));
        filas.RemoveAll(f => f.All(v => v == 0));
        if (de == 'i')   // sin su punto: hasta la primera fila sin relleno que hay debajo de él
            filas.RemoveRange(0, filas.FindIndex(filas.FindIndex(f => f.Contains(Relleno)), f => !f.Contains(Relleno)));
        for (; sobran > 0; sobran--)
        {
            int repetida = Enumerable.Range(2, filas.Count - 3).LastOrDefault(y => filas[y].SequenceEqual(filas[y - 1]));
            if (repetida > 0)
                filas.RemoveAt(repetida);
        }

        var p = new byte[Ancho * Alto];
        int arriba = abajo - filas.Count + 1;
        for (int y = 0; y < filas.Count; y++)
            filas[y].CopyTo(p, (arriba + y) * Ancho);

        int ancho = AnchoDe(de);
        var puntos = marca(Math.Max(1, (ancho - 1) / 2 - (char.IsLower(de) ? 0 : 1))).Select(q => (q.X, Y: arriba - 1 + q.Y)).ToArray();
        foreach (var (x, y) in puntos)
            for (int d = 0; d < 9; d++)
                Poner(p, x + d % 3 - 1, y + d / 3 - 1, Contorno, soloVacio: true);
        foreach (var (x, y) in puntos)
            Poner(p, x, y, Relleno);
        Registrar(a, p, ancho);
    }

    // La letra `de` dos veces, la segunda `sube` filas más arriba.
    private static void Doblar(char de, char a, int sube)
    {
        byte[] p = Game.Graphics.Font.Letter(de), dos = (byte[])p.Clone();
        for (int i = sube * Ancho; i < p.Length; i++)
            if (p[i] != 0)
                dos[i - sube * Ancho] = p[i];
        Registrar(a, dos, AnchoDe(de));
    }

    private static void Poner(byte[] p, int x, int y, byte valor, bool soloVacio = false)
    {
        if (x is >= 0 and < Ancho && y is >= 0 and < Alto && !(soloVacio && p[y * Ancho + x] != 0))
            p[y * Ancho + x] = valor;
    }
}
