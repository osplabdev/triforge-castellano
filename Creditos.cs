using Triforge.Api;

namespace ZeldaCastellano;

/// <summary>Los rótulos de las escenas finales. Su letra solo tiene mayúsculas sin tilde.</summary>
internal static class Creditos
{
    public static void Cargar()
    {
        var c = Game.Story.Credits;
        c.SetCaption(CreditsScene.KingsReturn, "EL REGRESO DEL REY", "CASTILLO DE HYRULE");
        c.SetCaption(CreditsScene.LoyalSage, "EL SABIO LEAL", "SANTUARIO");
        c.SetCaption(CreditsScene.SahasrahlasHomecoming, "SAHASRAHLA VUELVE A CASA", "ALDEA KAKARIKO");
        c.SetCaption(CreditsScene.VulturesRuleTheDesert, "LOS BUITRES MANDAN", "PALACIO DEL DESIERTO");
        c.SetCaption(CreditsScene.BullyMakesAFriend, "EL MATON HACE UN AMIGO", "TORRE DE LA MONTANA");
        c.SetCaption(CreditsScene.UncleRecovers, "TU TIO SE RECUPERA", "TU CASA");
        c.SetCaption(CreditsScene.FlippersForSale, "SE VENDEN ALETAS", "CASCADA DE ZORA");
        c.SetCaption(CreditsScene.WitchAndAssistant, "LA BRUJA Y SU AYUDANTE", "TIENDA DE MAGIA");
        c.SetCaption(CreditsScene.TwinLumberjacks, "LOS LENADORES GEMELOS", "CASA DE LOS LENADORES");
        c.SetCaption(CreditsScene.FluteBoyPlaysAgain, "LA FLAUTA SUENA DE NUEVO", "ARBOLEDA ENCANTADA");
        c.SetCaption(CreditsScene.QueenOfFaeries, "VENUS, REINA DE LAS HADAS", "POZO DE LOS DESEOS");
        c.SetCaption(CreditsScene.DwarvenSwordsmiths, "LOS HERREROS ENANOS", "HERRERIA");
        c.SetCaption(CreditsScene.BugCatchingKid, "EL NINO CAZABICHOS", "ALDEA KAKARIKO");
        c.SetCaption(CreditsScene.LostOldMan, "EL ANCIANO PERDIDO", "MONTANA DE LA MUERTE");
        c.SetCaption(CreditsScene.ForestThief, "EL LADRON DEL BOSQUE", "BOSQUE PERDIDO");
        c.SetCaption(CreditsScene.MasterSwordSleeps, "Y LA ESPADA MAESTRA\nVUELVE A DORMIR...", "PARA SIEMPRE!");
    }
}
