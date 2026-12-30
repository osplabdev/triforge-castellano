using System.Text;
using System.Text.RegularExpressions;

namespace ZeldaCastellano;

/// <summary>
/// Reparte los textos de dialogos.txt en las líneas de la caja del juego: tres líneas de 168 píxeles, con espera de
/// botón cada tres. Mide con los anchos reales de la letra del juego, así que ninguna línea se corta.
/// </summary>
internal sealed class Dialogos
{
    public const int AnchoCaja = 168;   // 21 tiles de 8 píxeles

    private readonly Func<char, int> _anchoLetra;
    private readonly Dictionary<char, int> _anchos = new();

    public Dialogos(Func<char, int> anchoLetra) => _anchoLetra = anchoLetra;

    /// <summary>Lee «número: texto»; el número es el identificador del mensaje + 1.</summary>
    public static IEnumerable<(int Id, string Texto)> Leer(string fichero)
    {
        foreach (string linea in fichero.Split('\n'))
        {
            var m = Regex.Match(linea.TrimEnd('\r'), @"^(\d+): (.*)$");
            if (m.Success)
                yield return (int.Parse(m.Groups[1].Value) - 1, m.Groups[2].Value);
        }
    }

    /// <summary>El texto con las órdenes de línea que entiende el juego.</summary>
    public string Componer(string texto)
    {
        if (EsLiteral(texto))
            return texto;

        string[] partes = texto.Split(" ?? ");
        var lineas = new List<string>();
        string[] paginas = partes[0].Split(" // ");
        for (int p = 0; p < paginas.Length; p++)
        {
            foreach (string parrafo in paginas[p].Split(" / "))
                Cortar(parrafo, lineas);
            if (p < paginas.Length - 1)
                while (lineas.Count % 3 != 0)
                    lineas.Add("");
        }

        var sb = new StringBuilder();
        for (int i = 0; i < lineas.Count; i++)
            sb.Append(Salto(i, i % 3 == 0)).Append(lineas[i]);
        if (partes.Length == 1)
            return sb.ToString();

        // Las dos respuestas ocupan siempre las líneas 2 y 3 de la caja: ahí mueve el juego el cursor. Si lo escrito
        // no deja la pregunta en la línea 1, antes se espera un botón para que no se pierda nada sin leer.
        string[] respuestas = partes[1].Split(" :: ");
        int n = lineas.Count;
        if (n % 3 != 1)
            sb.Append("[Waitkey]");
        sb.Append(Salto(n, false)).Append("    > ").Append(respuestas[0]);
        sb.Append(Salto(n + 1, false)).Append("       ").Append(respuestas[1]).Append("[Choose]");
        return sb.ToString();
    }

    /// <summary>Las líneas de un texto ya compuesto que no caben en la caja.</summary>
    public IEnumerable<(string Linea, int Ancho)> QueNoCaben(string compuesto)
    {
        foreach (string linea in Regex.Split(compuesto, @"\[(?:1|2|3|Scroll)\]"))
            if (Ancho(linea.TrimEnd()) is var a and > AnchoCaja)
                yield return (linea, a);
    }

    private static bool EsLiteral(string t) => t.Contains("[2]") || t.Contains("[3]") || t.Contains("[Scroll]");

    private static string Salto(int linea, bool espera) => linea switch
    {
        0 => "",
        1 => "[2]",
        2 => "[3]",
        _ => espera ? "[Waitkey][Scroll]" : "[Scroll]",
    };

    private void Cortar(string parrafo, List<string> lineas)
    {
        if (Ancho(parrafo) <= AnchoCaja)
        {
            lineas.Add(parrafo.TrimEnd());
            return;
        }
        string linea = "";
        // (el espacio de una orden, «[Sound 45]», no separa palabras)
        foreach (string palabra in Regex.Split(parrafo, @" +(?![^\[\]]*\])"))
        {
            string junto = linea.Length == 0 ? palabra : linea + " " + palabra;
            if (linea.Length != 0 && Ancho(junto) > AnchoCaja)
            {
                lineas.Add(linea);
                junto = palabra;
            }
            linea = junto;
        }
        lineas.Add(linea);
    }

    private int Ancho(string s)
    {
        int total = 0;
        foreach (Match m in Regex.Matches(s, @"\[([^\]]*)\]|."))
        {
            string orden = m.Groups[1].Success ? m.Groups[1].Value : null;
            total += orden == null ? Letra(m.Value[0])
                : orden == "Name" ? 6 * 7                          // el nombre más largo: seis letras
                : orden.StartsWith("Number") ? 6
                : orden is "Ankh" or "Waves" or "Snake" ? 6
                : orden is "A" or "B" or "X" or "Y" or "LinkL" or "LinkR" || Regex.IsMatch(orden, "^(Up|Down|Left|Right|[1-4]Heart)[LR]$") ? 8
                : 0;
        }
        return total;
    }

    private int Letra(char c) => _anchos.TryGetValue(c, out int a) ? a : _anchos[c] = _anchoLetra(c);
}
