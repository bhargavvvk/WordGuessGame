using System;
namespace WordGuess.Services
{
    public class Game
    {
        private WordProvider _wordProvider;
        private GuessValidator _guessValidator;
        private FeedBackGenerator _feedBackGenerator;
        private string _targetWord;
        private int _attempts;
        private const int MaxAttempts = 6;
        private const int WordLength = 5;
        private List<string> comments;
        public Game()
        {
            _wordProvider = new WordProvider();
            _guessValidator = new GuessValidator();
            _feedBackGenerator = new FeedBackGenerator();
            _targetWord = _wordProvider.GetRandomWord();
            _attempts = 0;
            comments = new List<string>
            {
                    "Genius!",
                    "Excellent!",
                    "Great job!",
                    "Good work!",
                    "Nice try!",
                    "That was close!"
            };  
        }
        public void StartGame()
        {
            Console.WriteLine("Welcome to Word Guess!");
            Console.WriteLine($"You have {MaxAttempts} attempts to guess the {WordLength}-letter word.");
            while (_attempts < MaxAttempts)
            {
                Console.WriteLine($"Attempt {_attempts + 1}: Enter your guess:");
                string guess = Console.ReadLine()?.ToUpper() ?? string.Empty;
                try
                {   
                    _guessValidator.ValidateGuess(guess, WordLength);
                }
                catch (Exceptions.InvalidGuessException ex)
                {
                    Console.WriteLine(ex.Message);
                    continue;
                }
                string feedback = _feedBackGenerator.GenerateFeedBack(guess, _targetWord);
                DisplayColoredFeedback(feedback);
                if (feedback == new string('G', WordLength))
                {
                    Console.WriteLine("Congratulations! You've guessed the word!");
                    Console.WriteLine(comments[_attempts]);
                    return;
                }
                _attempts++;
            }
            Console.WriteLine($"Game Over! The correct word was: {_targetWord}");
        }
        private void DisplayColoredFeedback(string feedback)
        {
            Console.Write("Feedback: ");

            foreach (char ch in feedback)
            {
                if (ch == 'G')
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                }
                else if (ch == 'Y')
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                }
                else if (ch == 'X')
                {
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                }

                Console.Write(ch + " ");
                Console.ResetColor();
            }

            Console.WriteLine();
        }
}   }