namespace HangingMan.Logic
{
    // Posibles resultados al procesar el intento de un caracter.
    internal enum GuessResult
    {
        AlreadyTried,   // el caracter ya había sido probado antes
        Correct,        // el caracter está en la palabra
        Incorrect       // el caracter no está en la palabra
    }
}
