
namespace WordGuess.Services
{
    public class GuessValidator
    {
        //empty guess validator
        public void IsEmpty(string guess)
        {
            if (string.IsNullOrWhiteSpace(guess))
            {
                throw new Exceptions.InvalidGuessException("Guess cannot be empty. Please enter a valid guess.");
            }
        }
        //length validator
        public void LengthValidator(string guess, int expectedLength)
        {
            if (guess.Length != expectedLength)
            {
                throw new Exceptions.InvalidGuessException($"Guess must be {expectedLength} characters long. Please enter a valid guess.");
            }
        }
        //special character validator and numeric validator
        public void AlphabetValidator(string guess)
        {
            bool isAlphabetic = guess.All(char.IsLetter);
            if (!isAlphabetic){
                throw new Exceptions.InvalidGuessException("Guess can only contain letters , No numbers or special characters. Please enter a valid guess.");
            }
        }
        public void ValidateGuess(string guess, int expectedLength)
        {
            IsEmpty(guess);
            LengthValidator(guess, expectedLength);
            AlphabetValidator(guess);
        }
    }
}