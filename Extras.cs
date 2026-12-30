using System.Runtime.CompilerServices;
using Triforge.Api;
using Triforge.Presentation.Hd;

namespace ZeldaCastellano;

/// <summary>Los logros y los nombres de los lugares en el mapa del mundo.</summary>
internal static class Extras
{
    public static void Logros(ModContext ctx)
    {
        var textos = ZeldaCastellanoMod.Recurso("logros.txt").Split('\n')
            .Where(l => !l.StartsWith('#')).Select(l => l.TrimEnd('\r').Split('|')).Where(p => p.Length == 3)
            .ToDictionary(p => p[0], p => (Nombre: p[1], Descripcion: p[2]));
        int puestos = 0;
        foreach (var logro in Game.Achievements.Original)
        {
            // (el juego llama «desert» a dos logros: al colgante y a cruzar el desierto)
            string id = logro.Name == "Desert Wanderer" ? "desert_wanderer" : logro.Id[(logro.Id.IndexOf('.') + 1)..];
            if (!textos.TryGetValue(id, out var t))
            {
                ctx.LogWarning($"Logro sin traducir: {id}");
                continue;
            }
            (logro.Name, logro.Description) = (t.Nombre, t.Descripcion);
            puestos++;
        }
        ctx.Log($"{puestos} de {Game.Achievements.Original.Count()} logros en castellano");
    }

    private static readonly Dictionary<string, string> kLugares = new()
    {
        ["Lost Woods"] = "Bosque Perdido", ["Death Mountain"] = "Montaña de la Muerte", ["Zora's River"] = "Río de los Zora",
        ["Sanctuary"] = "Santuario", ["Graveyard"] = "Cementerio", ["Witch's Hut"] = "Cabaña de la bruja",
        ["Kakariko Village"] = "Aldea Kakariko", ["Hyrule Castle"] = "Castillo de Hyrule", ["Eastern Palace"] = "Palacio del Este",
        ["Link's House"] = "Casa de Link", ["Desert of Mystery"] = "Desierto del Misterio", ["Great Swamp"] = "Gran Pantano",
        ["Lake Hylia"] = "Lago Hylia", ["Skull Woods"] = "Bosque de los Huesos",
        ["Dark Death Mountain"] = "Montaña de la Muerte Oscura", ["Turtle Rock"] = "Roca Tortuga",
        ["Village of Outcasts"] = "Aldea de los Proscritos", ["Pyramid of Power"] = "Pirámide del Poder",
        ["Palace of Darkness"] = "Palacio de la Oscuridad", ["Bomb Shop"] = "Tienda de bombas", ["Misery Mire"] = "Pantano del Mal",
        ["Swamp Palace"] = "Palacio del Pantano", ["Lake of Ill Omen"] = "Lago del Mal Agüero",
    };

    /// <summary>
    /// La API no llega a los nombres del mapa: MapPlaceNames es una clase de Triforge de fuera de ella, que puede
    /// cambiar o desaparecer sin aviso. Si eso pasa, se quedan en inglés y el resto de la traducción sigue igual.
    /// </summary>
    public static void Lugares(ModContext ctx)
    {
        try
        {
            PonerLugares();
        }
        catch (Exception e)
        {
            ctx.LogWarning($"Triforge ha cambiado los nombres del mapa; siguen en inglés ({e.GetType().Name}: {e.Message})");
        }
    }

    // Aparte y sin integrar en Lugares: si falta la clase, el error salta al preparar este método, dentro del try.
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void PonerLugares() =>
        MapPlaceNames.Own = MapPlaceNames.Now
            .Select(mundo => mundo.Select(l => (l.X, l.Y, kLugares.GetValueOrDefault(l.Name, l.Name))).ToArray()).ToArray();
}
