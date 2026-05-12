namespace WordGuess.Services
{
    public class FeedBackGenerator
    {
        public string GenerateFeedBack(string guess, string targetWord)
        {
            char[] feedBack= new char[guess.Length];
            bool[] used = new bool[targetWord.Length];
            for (int i = 0; i < guess.Length; i++)
            {
                if (guess[i] == targetWord[i])
                {
                    feedBack[i] = 'G';
                    used[i] = true;
                }
            }
            for (int i = 0; i < guess.Length; i++)
            {
                // Skip already matched greens
                if (feedBack[i] == 'G')
                {
                    continue;
                }
                bool foundYellow = false;
                for (int j = 0; j < targetWord.Length; j++)
                {
                    if(!used[j] && guess[i]==targetWord[j])
                    {
                        feedBack[i] = 'Y';
                        used[j] = true;
                        foundYellow = true;
                        break;
                    }
                }
                if (!foundYellow)
                {
                    feedBack[i] = 'X';
                }
            }
            return new string(feedBack);
        }
    }
}