namespace WordGuess.Exceptions
{
    public class InvalidGuessException : Exception
    {
        // Default constructor
        public InvalidGuessException()
            : base("Invalid guess. Please enter a valid guess.")
        {
        }

        // Custom message constructor
        public InvalidGuessException(string message)
            : base(message)
        {
        }
    }
}