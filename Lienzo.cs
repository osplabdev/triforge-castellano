using Triforge.Api;

namespace ZeldaCastellano;

/// <summary>Un dibujo pequeño donde se escribe con la letra de 8 x 8 del menú, cada letra con su ancho y con tildes.</summary>
internal sealed class Lienzo
{
    private const int PasoPunto = 3, PasoEspacio = 4;
    private const uint Blanco = 0xfff8f8f8;
    private static readonly Dictionary<char, (ModImage Letra, int X, int Ancho)> s_letras = new();

    private readonly int _ancho, _alto;
    private readonly uint[] _puntos;

    /// <summary>Un dibujo vacío, transparente.</summary>
    public Lienzo(int ancho, int alto) => (_ancho, _alto, _puntos) = (ancho, alto, new uint[ancho * alto]);

    public ModImage Imagen() => new(_ancho, _alto, _puntos);

    public void Punto(int x, int y, uint color)
    {
        if (x >= 0 && x < _ancho && y >= 0 && y < _alto)
            _puntos[y * _ancho + x] = color;
    }

    public static int Medir(string texto, int hueco = 1) => texto.Sum(c => Avance(c, hueco)) - hueco;

    public void Escribir(string texto, int x, int y, int hueco = 1)
    {
        foreach (char c in texto)
        {
            var (letra, tilde) = Separar(c);
            if (letra == '.')
            {
                Punto(x, y + 6, Blanco);
                Punto(x + 1, y + 6, Blanco);
                Punto(x, y + 5, Blanco);
                Punto(x + 1, y + 5, Blanco);
            }
            else if (letra != ' ')
            {
                var (dibujo, x0, ancho) = Dibujo(letra);
                for (int py = 0; py < 8; py++)
                    for (int px = 0; px < ancho; px++)
                        if (Lleno(dibujo, x0 + px, py))
                            Punto(x + px, y + py, Blanco);
                if (tilde)
                {
                    Punto(x + ancho / 2 + 1, y - 1, Blanco);
                    Punto(x + ancho / 2, y, Blanco);
                }
            }
            x += Avance(c, hueco);
        }
    }

    /// <summary>Rodea lo dibujado de un color, donde el fondo es transparente.</summary>
    public void Contorno(uint color)
    {
        var antes = (uint[])_puntos.Clone();
        for (int y = 0; y < _alto; y++)
            for (int x = 0; x < _ancho; x++)
                if (antes[y * _ancho + x] == 0 && Cerca(antes, x, y))
                    _puntos[y * _ancho + x] = color;
    }

    private bool Cerca(uint[] p, int x, int y)
    {
        for (int dy = -1; dy <= 1; dy++)
            for (int dx = -1; dx <= 1; dx++)
                if (x + dx >= 0 && x + dx < _ancho && y + dy >= 0 && y + dy < _alto && p[(y + dy) * _ancho + x + dx] != 0)
                    return true;
        return false;
    }

    // Cada letra ocupa lo que mide más el hueco: en el juego van a 8 fijos, y así muchas palabras no cabrían.
    private static int Avance(char c, int hueco) => c switch { ' ' => PasoEspacio, '.' => PasoPunto, _ => Dibujo(Separar(c).Letra).Ancho + hueco };

    private static bool Lleno(ModImage d, int x, int y) => (d.GetPixel(x, y) & 0xffffff) > 0x808080;

    private static (ModImage Letra, int X, int Ancho) Dibujo(char letra)
    {
        if (s_letras.TryGetValue(letra, out var d))
            return d;
        var dibujo = ModImage.Text(letra.ToString(), Blanco);
        var columnas = Enumerable.Range(0, 8).Where(x => Enumerable.Range(0, 8).Any(y => Lleno(dibujo, x, y))).ToArray();
        return s_letras[letra] = (dibujo, columnas[0], columnas[^1] - columnas[0] + 1);
    }

    public static (char Letra, bool Tilde) Separar(char c) => c switch
    {
        'Á' => ('A', true), 'É' => ('E', true), 'Í' => ('I', true), 'Ó' => ('O', true), 'Ú' => ('U', true),
        _ => (c, false),
    };
}
