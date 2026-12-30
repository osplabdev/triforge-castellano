namespace ZeldaCastellano;

/// <summary>La letra de los títulos de los recuadros, de 5 píxeles de alto como la del juego, y la de «VIDA», de 6.</summary>
internal static class LetraPequena
{
    // Las que ya salen en los títulos ingleses (ITEM, EQUIPMENT, PENDANTS...) son iguales; B, J y Z siguen el mismo estilo.
    private static readonly Dictionary<char, string[]> kPequena = new()
    {
        ['A'] = new[] { ".##.", "#..#", "####", "#..#", "#..#" },
        ['B'] = new[] { "###.", "#..#", "###.", "#..#", "###." },
        ['C'] = new[] { "###", "#..", "#..", "#..", "###" },
        ['D'] = new[] { "###.", "#..#", "#..#", "#..#", "###." },
        ['E'] = new[] { "###", "#..", "###", "#..", "###" },
        ['G'] = new[] { ".##.", "#...", "#.##", "#..#", ".##." },
        ['I'] = new[] { "#", "#", "#", "#", "#" },
        ['J'] = new[] { "...#", "...#", "...#", "#..#", ".##." },
        ['L'] = new[] { "#..", "#..", "#..", "#..", "###" },
        ['M'] = new[] { "#...#", "##.##", "#.#.#", "#...#", "#...#" },
        ['N'] = new[] { "#..#", "##.#", "####", "#.##", "#..#" },
        ['O'] = new[] { ".##.", "#..#", "#..#", "#..#", ".##." },
        ['P'] = new[] { "###.", "#..#", "#..#", "###.", "#..." },
        ['Q'] = new[] { ".##..", "#..#.", "#.##.", "#..#.", ".##.#" },
        ['R'] = new[] { "###.", "#..#", "###.", "#..#", "#..#" },
        ['S'] = new[] { "###", "#..", "###", "..#", "###" },
        ['T'] = new[] { "###", ".#.", ".#.", ".#.", ".#." },
        ['U'] = new[] { "#..#", "#..#", "#..#", "#..#", ".##." },
        ['Z'] = new[] { "####", "...#", ".##.", "#...", "####" },
        // (más baja, para que la tilde quepa encima sin salirse del marco)
        ['Ó'] = new[] { "..#.", "....", ".##.", "#..#", "#..#", ".##." },
    };

    private static readonly Dictionary<char, string[]> kGrande = new()
    {
        ['V'] = new[] { "#..#", "#..#", "#..#", "#..#", ".##.", ".##." },
        ['I'] = new[] { "#", "#", "#", "#", "#", "#" },
        ['D'] = new[] { "###.", "#..#", "#..#", "#..#", "#..#", "###." },
        ['A'] = new[] { ".##.", "#..#", "#..#", "####", "#..#", "#..#" },
    };

    public static int Medir(string texto, bool grande = false) => texto.Sum(c => Letra(c, grande)[0].Length + 1) - 1;

    /// <summary>Escribe con la fila de abajo de las letras en `abajo`.</summary>
    public static void Escribir(Lienzo l, string texto, int x, int abajo, uint color, bool grande = false)
    {
        foreach (char c in texto)
        {
            string[] letra = Letra(c, grande);
            for (int fila = 0; fila < letra.Length; fila++)
                for (int i = 0; i < letra[fila].Length; i++)
                    if (letra[fila][i] == '#')
                        l.Punto(x + i, abajo - letra.Length + 1 + fila, color);
            x += letra[0].Length + 1;
        }
    }

    private static string[] Letra(char c, bool grande) => (grande ? kGrande : kPequena)[c];
}
