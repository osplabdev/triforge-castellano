using System.Text.RegularExpressions;
using Triforge.Api;

namespace ZeldaCastellano;

/// <summary>Los menús que añade Triforge (pausa, opciones, logros...), por su texto en inglés: motor.txt.</summary>
internal static class Motor
{
    public static void Cargar(ModContext ctx)
    {
        var frases = Leer(ZeldaCastellanoMod.Recurso("motor.txt"));
        int puestas = 0;
        foreach (var t in Game.Texts.Engine)
        {
            if (!frases.TryGetValue(t.Original, out string texto))
                continue;
            t.Text = texto;
            puestas++;
        }
        if (Game.Launch.Has("CASTELLANO_VOLCAR"))
            Volcar(ctx.PathOf("motor-original.txt"));
        ctx.Log($"{puestas} de {Game.Texts.Engine.Count} textos de Triforge en castellano");
    }

    // --CASTELLANO_VOLCAR=1: escribe los textos ingleses de esta versión de Triforge, para ver qué falta por traducir.
    private static void Volcar(string fichero) =>
        File.WriteAllLines(fichero, Game.Texts.Engine.Select(t => $"{t.Key}\t{t.Where}\t{t.Original.Replace("\n", "\\n")}"));

    // Dos líneas por frase: «< inglés» y «> castellano», con \n para los saltos.
    private static Dictionary<string, string> Leer(string fichero)
    {
        var frases = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (Match m in Regex.Matches(fichero, @"^< (.*?)\r?\n> (.*?)\r?$", RegexOptions.Multiline))
            frases[m.Groups[1].Value.Replace("\\n", "\n")] = m.Groups[2].Value.Replace("\\n", "\n");
        return frases;
    }
}
