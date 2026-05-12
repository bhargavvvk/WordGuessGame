namespace WordGuess.Services
{
    public class WordProvider
    {
        private static List<string> words= new List<string>
        {
            "apple",
            "Mango",
            "grape",
            "train",
            "plant",
            "brain",
            "peach",
            "clock",
            "click",
            "place"
        };
        public string GetRandomWord()
        {
            Random random = new Random();
            int index=random.Next(words.Count);
            return words[index].ToUpper();
        }
    }
}