using Triforge.Api;

namespace ZeldaCastellano;

/// <summary>
/// Quita las motas claras que Triforge deja en el borde de los textos y del marcador cuando el escenario está a oscuras
/// o con lluvia (ver Sombreador/BordeTextos.frag). Si algún día no se puede cargar, el juego sigue igual, con las motas.
/// </summary>
internal static class BordeTextos
{
    private const string Ajuste = "BordesLimpios";

    public static void Cargar(ModContext ctx)
    {
        var borde = ctx.AddShader("Shaders/BordeTextos.mgfx", ShaderStep.Hud, ShaderPlace.Before);
        borde.On = ctx.Settings.Get(Ajuste, true);
        ctx.AddOption(OptionsPage.HdEffects, "Bordes limpios en los textos",
            "Quita los puntos claros que quedan alrededor de las letras y del marcador en los sitios oscuros. "
            + "Con un filtro de imagen que suavice las letras, mejor desactivado.",
            new[] { "No", "Sí" }, () => borde.On ? 1 : 0, n => { borde.On = n == 1; ctx.Settings.Set(Ajuste, borde.On); });
    }
}
