using System.Reflection;
using Triforge.Api;

namespace ZeldaCastellano;

/// <summary>
/// Las palabras de la pantalla de partidas que no están en los mapas de tiles, sino en el código: OPTIONS, (WHICH?),
/// (TO WHICH?), COPY OK y ERASE THIS PLAYER. Triforge las toma antes de las tablas de cada versión de la ROM
/// (VersionTables); la API no llega a ellas, así que se añaden por reflexión. Si eso cambia, se quedan en inglés.
/// </summary>
internal static class Avisos
{
    private const int Vacio = 0xa9, Punto = 0x91, Paleta = 0x18;

    public static void Cargar(ModContext ctx)
    {
        var tablas = AppDomain.CurrentDomain.GetAssemblies()
            .Select(a => a.GetType("Triforge.ZeldaGame.VersionTables"))
            .FirstOrDefault(t => t != null)?
            .GetField("s_tables", BindingFlags.NonPublic | BindingFlags.Static)?.GetValue(null) as Dictionary<string, byte[]>;
        if (tablas == null)
        {
            ctx.Log("Avisos: Triforge ha cambiado sus tablas; OPTIONS y los avisos de copiar y borrar siguen en inglés.");
            return;
        }
        tablas.TryAdd("kFileSelect_Options", "OPCIONES".Select(c => (byte)(Pantallas.Tile(c) >> 1 & 0xf0 | Pantallas.Tile(c) & 0x0f)).ToArray());
        tablas.TryAdd("kCopyFile_SelectionAndBlinker_Tab", CualCopiar("(CUAL?)"));
        tablas.TryAdd("kCopyFile_TargetSelectionAndBlink_Tab0", AdondeCopiar("(A CUAL?)"));
        tablas.TryAdd("kCopyFile_TargetSelectionAndBlink_Tab2", Copiar("COPIAR"));
        tablas.TryAdd("kKILLFile_ChooseTarget_Tab2", Borrar("BORRAR PARTIDA"));
    }

    // Cada tabla, tira por tira y con los largos del original: el juego escribe después los nombres en sitios fijos.
    internal static byte[] CualCopiar(string texto) => Unir(
        Texto(0x6104, texto, 11),
        Tira(0x6167, 8, 0xe7), Tira(0x6187, 8, 0xf7, Punto),
        Tira(0x61c7, 8, 0xe8), Tira(0x61e7, 8, 0xf8, Punto),
        Tira(0x6227, 8, 0xe9), Tira(0x6247, 8, 0xf9, Punto));

    internal static byte[] AdondeCopiar(string texto) => Unir(
        Texto(0x6151, texto, 11),
        Tira(0x61b4, 8), Tira(0x61d4, 8, Vacio, Punto),
        Tira(0x6214, 8), Tira(0x6234, 8, Vacio, Punto));

    internal static byte[] Copiar(string texto) => Unir(Vaciar(0x61b4, 0x0e), Vaciar(0x61d4, 0x0e), Texto(0x62c6, texto, 7));

    internal static byte[] Borrar(string texto) => Unir(
        Vaciar(0x61a7, 0x24), Vaciar(0x61c7, 0x24), Vaciar(0x6207, 0x24), Vaciar(0x6227, 0x24), Texto(0x62c6, texto, 17));

    private static byte[] Unir(params byte[][] tiras) => tiras.SelectMany(t => t).Append((byte)0xff).ToArray();

    private static byte[] Texto(int direccion, string texto, int largo)
    {
        int[] arriba = texto.PadRight(largo).Select(Pantallas.Tile).ToArray();
        int[] abajo = arriba.Select(t => t == Vacio ? t : t + 0x10).ToArray();
        return Tira(direccion, largo, arriba).Concat(Tira(direccion + 0x20, largo, abajo)).ToArray();
    }

    private static byte[] Tira(int direccion, int largo, params int[] tiles)
    {
        var b = new List<byte> { (byte)(direccion >> 8), (byte)direccion, 0, (byte)(largo * 2 - 1) };
        for (int i = 0; i < largo; i++)
            b.AddRange(new[] { (byte)(i < tiles.Length ? tiles[i] : Vacio), (byte)Paleta });
        return b.ToArray();
    }

    private static byte[] Vaciar(int direccion, int largo) => new byte[] { (byte)(direccion >> 8), (byte)direccion, 0x40, (byte)largo, Vacio, 0 };
}
