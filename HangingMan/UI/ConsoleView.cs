using HangingMan.Core.Data;
using HangingMan.Core.Logic;

namespace HangingMan.UI
{
    // Toda la interacción con la consola: leer teclas, imprimir mensajes y colores.
    // No contiene reglas del juego, solo muestra información que le pasa HangmanGame.
    internal class ConsoleView
    {
        public void ShowWelcome()
        {
            Console.WriteLine(
                "Hi there! You need to pick one character to figure out which word has been picked! (only one!)");
        }

        // Pide una tecla al usuario hasta que sea una letra válida del alfabeto.
        public char ReadCharacterGuess()
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("What character should be checked?");
            Console.ForegroundColor = ConsoleColor.White;

            var keyInfo = Console.ReadKey(true);
            char userCharacterGuess = char.ToLower(keyInfo.KeyChar);

            while (!Alphabet.LowercaseLetters.Contains(userCharacterGuess))
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Please introduce a character from the english alphabet!");
                Console.ForegroundColor = ConsoleColor.White;
                keyInfo = Console.ReadKey(true);
                userCharacterGuess = char.ToLower(keyInfo.KeyChar);
            }

            return userCharacterGuess;
        }

        public void ShowAlreadyTried(char character)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"You've already tried with '{character}'!");
            Console.ForegroundColor = ConsoleColor.White;
        }

        public void ShowCorrectGuess(char character)
        {
            Console.WriteLine($"'{character}' just checked");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Well done! '{character}' is in the word!");
            Console.ForegroundColor = ConsoleColor.White;
        }

        // Muestra el error y el dibujo del ahorcado correspondiente a la cantidad de fallos acumulados.
        public void ShowIncorrectGuess(char character, HangmanGame game)
        {
            Console.WriteLine($"'{character}' just checked");

            if (game.TriesLeft > 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(
                    $"The character is not in the word! Try again, you have still {game.TriesLeft}.");
                Console.ForegroundColor = ConsoleColor.White;
            }
            Console.WriteLine(HangmanArt.Stages[game.WrongTriedCharactersCount - 1]);
        }

        // Imprime la palabra con las letras adivinadas visibles y el resto oculto con "_".
        public void ShowProgress(HangmanGame game)
        {
            Console.Write("The word with your guesses looks like this: ");
            Console.WriteLine(game.GetMaskedWord());
        }

        public void ShowWin(string word)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"You won 100$ guessing the word '{word}'!");
            Console.ForegroundColor = ConsoleColor.White;
        }

        public void ShowLoss(string word)
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("I'm afraid you haven't guessed the word! and you have no try left!");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"The word to guess was: {word}");
        }
    }
}
