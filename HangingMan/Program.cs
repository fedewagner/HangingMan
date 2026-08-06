using HangingMan.Core.Logic;
using HangingMan.UI;

namespace HangingMan
{
    internal class Program
    {
        private const int MaxTriedCharacters = 5;

        static void Main(string[] args)
        {
            // Punto de entrada: solo arma las capas (UI + Logic) y coordina el loop del juego.
            var view = new ConsoleView();
            var game = new HangmanGame(MaxTriedCharacters);

            view.ShowWelcome();

            // Se repite mientras el juego no esté terminado (ni ganado ni perdido).
            while (!game.IsOver)
            {
                char userCharacterGuess = view.ReadCharacterGuess();

                if (game.IsAlreadyTried(userCharacterGuess))
                {
                    view.ShowAlreadyTried(userCharacterGuess);
                }
                else
                {
                    // La UI solo muestra el resultado; quien decide qué pasó es HangmanGame.
                    var result = game.Guess(userCharacterGuess);

                    if (result == GuessResult.Correct)
                    {
                        view.ShowCorrectGuess(userCharacterGuess);
                    }
                    else if (result == GuessResult.Incorrect)
                    {
                        view.ShowIncorrectGuess(userCharacterGuess, game);
                    }
                }

                if (!game.IsOver)
                {
                    view.ShowProgress(game);
                }
            }

            // Fin del juego: se informa si ganó o perdió.
            if (game.IsWon)
            {
                view.ShowWin(game.WordToGuess);
            }
            else
            {
                view.ShowLoss(game.WordToGuess);
            }
        }
    }
}
