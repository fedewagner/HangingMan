using HangingMan.Core.Data;

namespace HangingMan.Core.Logic
{
    // Contiene el estado y las reglas del juego (sin ninguna dependencia de consola/UI).
    public class HangmanGame
    {
        private const int MinForRandomFunction = 0;

        // Caracteres de la palabra que todavía faltan adivinar (se van quitando con cada acierto).
        private readonly List<char> _charactersToGuess;
        // Todos los caracteres que el jugador ya probó, acertados o no.
        private readonly List<char> _triedCharacters = new List<char>();

        public string WordToGuess { get; }
        public int MaxTries { get; }
        public int TriesLeft { get; private set; }
        public int WrongTriedCharactersCount { get; private set; }

        // Constructor "de juego": elige la palabra al azar del repositorio.
        public HangmanGame(int maxTries) : this(maxTries, PickRandomWord())
        {
        }

        // Constructor explícito: permite fijar la palabra (útil por ejemplo para tests).
        public HangmanGame(int maxTries, string wordToGuess)
        {
            MaxTries = maxTries;
            TriesLeft = maxTries;
            WordToGuess = wordToGuess;
            _charactersToGuess = new List<char>(wordToGuess);
        }

        private static string PickRandomWord()
        {
            var random = new Random();
            int index = random.Next(MinForRandomFunction, WordRepository.Words.Count);
            return WordRepository.Words[index];
        }

        public bool IsAlreadyTried(char character) => _triedCharacters.Contains(character);

        // Procesa el intento de un caracter y devuelve qué pasó (ya probado / acierto / error).
        public GuessResult Guess(char character)
        {
            if (IsAlreadyTried(character))
            {
                return GuessResult.AlreadyTried;
            }

            _triedCharacters.Add(character);

            if (WordToGuess.Contains(character))
            {
                // Acierto: se quita de la lista de pendientes (puede aparecer varias veces en la palabra).
                _charactersToGuess.RemoveAll(c => c == character);
                return GuessResult.Correct;
            }

            // Error: se pierde un intento y se avanza el dibujo del ahorcado.
            TriesLeft--;
            WrongTriedCharactersCount++;
            return GuessResult.Incorrect;
        }

        // Ganó si ya no quedan caracteres pendientes por adivinar.
        public bool IsWon => _charactersToGuess.Distinct().Count() == 0;

        // Perdió si se quedó sin intentos.
        public bool IsLost => TriesLeft <= 0;

        public bool IsOver => IsWon || IsLost;

        // Arma la palabra tal como debe verse: letras adivinadas visibles, el resto como "_".
        public string GetMaskedWord()
        {
            return string.Concat(WordToGuess.Select(c =>
                _triedCharacters.Contains(c) ? $"{c} " : "_ "));
        }
    }
}
