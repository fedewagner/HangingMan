namespace HangingMan.Core.Logic
{
    // Posibles resultados al procesar el intento de un caracter.
    public enum GuessResult
    {
        AlreadyTried,   // el caracter ya había sido probado antes
        Correct,        // el caracter está en la palabra
        Incorrect       // el caracter no está en la palabra
    }
}
