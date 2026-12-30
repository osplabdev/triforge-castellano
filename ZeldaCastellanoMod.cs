using System.Reflection;
using Triforge.Api;

namespace ZeldaCastellano;

/// <summary>
/// A Link to the Past en castellano: diálogos, menú de objetos, marcador, pantallas de partidas, créditos y los menús
/// de Triforge. No contiene gráficos ni datos del juego: los signos ¿ y ¡ y las letras con tilde se dibujan al cargar
/// con las de la ROM del jugador (Letras.cs).
/// </summary>
public sealed class ZeldaCastellanoMod : Mod
{
    public override string Id => "ZeldaCastellano";
    public override string Name => "Traducción al castellano";
    public override Version Version => new(1, 1, 6);
    public override string Author => "osplab";
    public override string Website => "https://github.com/osplabdev/triforge-castellano";
    public override string Description => "Todo el juego en castellano de España: diálogos, objetos, menús, logros y créditos, con letras propias y textos de bordes limpios. "
        + "Traducción de aficionados, hecha con Claude a partir del texto inglés del juego, que es de Nintendo. Créditos completos en CREDITS.txt.";

    // En el servidor no hace nada: solo cambia lo que se lee.
    public override void LoadServer(ModServer server) { }

    public override void Load(ModContext ctx)
    {
        ctx.Progress("Letras", 0, 4);
        Letras.Registrar();

        ctx.Progress("Diálogos", 1, 4);
        CargarDialogos(ctx);

        ctx.Progress("Pantallas", 2, 4);
        Pantallas.Cargar(ctx);
        Avisos.Cargar(ctx);
        Creditos.Cargar();

        ctx.Progress("Menús", 3, 4);
        Motor.Cargar(ctx);
        Extras.Logros(ctx);
        Extras.Lugares(ctx);
        Rotulos.Cargar();
        FondoCaja.Cargar();
        BordeTextos.Cargar(ctx);
    }

    private static void CargarDialogos(ModContext ctx)
    {
        var dialogos = new Dialogos(c => c == ' ' ? 4 : Game.Texts.Picture(c.ToString()).Width);
        int puestos = 0;
        foreach (var (id, texto) in Dialogos.Leer(Recurso("dialogos.txt")))
        {
            var mensaje = Game.Texts.Find((MessageId)id);
            if (mensaje == null)
            {
                ctx.LogWarning($"El juego no tiene el mensaje {id}");
                continue;
            }
            string compuesto = dialogos.Componer(Letras.Preparar(texto));
            foreach (var (linea, ancho) in dialogos.QueNoCaben(compuesto))
                ctx.LogWarning($"Mensaje {id}: una línea mide {ancho} de {Dialogos.AnchoCaja} píxeles: {linea}");
            mensaje.Text = compuesto;
            puestos++;
        }
        ctx.Log($"{puestos} de {Game.Texts.GameCount} mensajes en castellano");
    }

    internal static string Recurso(string nombre)
    {
        using var s = Assembly.GetExecutingAssembly().GetManifestResourceStream(nombre)
            ?? throw new FileNotFoundException($"Falta el recurso {nombre}");
        using var r = new StreamReader(s);
        return r.ReadToEnd();
    }
}
