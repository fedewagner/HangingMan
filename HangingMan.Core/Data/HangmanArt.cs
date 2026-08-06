namespace HangingMan.Core.Data
{
    // Dibujos ASCII del ahorcado, uno por cada intento fallido (0 a 5 errores).
    public static class HangmanArt
    {
        public static readonly List<string> Stages = new List<string>
        {
            @"
  +---+
  |   |
      |
      |
      |
      |
=========",
            @"
  +---+
  |   |
  O   |
      |
      |
      |
=========",
            @"
  +---+
  |   |
  O   |
 /|\  |
      |
      |
=========",
            @"
  +---+
  |   |
  O   |
 /|\  |
  |   |
      |
=========",
            @"
  +---+
  |   |
  O   |
 /|\  |
  |   |
 / \  |
========="
        };
    }
}
