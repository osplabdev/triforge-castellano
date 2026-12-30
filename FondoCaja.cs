using Microsoft.Xna.Framework;
using Triforge.Api;

namespace ZeldaCastellano;

/// <summary>Un fondo oscuro suave dentro de la caja de los diálogos, para que el escenario no estorbe al leer.</summary>
internal static class FondoCaja
{
    private const int ModuloTexto = 0x0e, SubmoduloDialogo = 2;
    private const int Ancho = 24 * 8, Alto = 8 * 8;           // la caja mide 24 x 8 tiles, marco incluido
    private static readonly Color kFondo = new Color(8, 8, 24) * 0.55f;

    // (AddUnder dibuja entre el escenario y la capa del marcador: el marco y las letras quedan encima, intactos)
    public static void Cargar() => Game.Ui.Hud.AddUnder(p =>
    {
        var m = Game.Memory;
        if (m.main_module_index != ModuloTexto || m.submodule_index != SubmoduloDialogo)
            return;
        int casilla = m.text_msgbox_topleft & 0x3ff, x = casilla % 32 * 8, y = casilla / 32 * 8;
        var a = p.GamePoint(x + 3, y + 2);
        var b = p.GamePoint(x + Ancho - 3, y + Alto - 4);
        p.Fill(new Rectangle((int)a.X, (int)a.Y, (int)(b.X - a.X), (int)(b.Y - a.Y)), kFondo);
    });
}
