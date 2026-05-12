using WordGuess.Services;

namespace WordGuess
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Game game= new Game();
            game.StartGame();
            Console.WriteLine("Do you want to play again? (Y/N)");
            string playAgain = Console.ReadLine()?.ToUpper() ?? string.Empty;
            if (playAgain == "Y")
            {
                Main(args);
            }
            else
            {
                Console.WriteLine("Thank you for playing! Goodbye!");
            }
        }
    }
}