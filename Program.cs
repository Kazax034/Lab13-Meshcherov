
class Program
{
    static void Main()
    {
        string word = "level";

        bool result = IsPalindrome(word);

        Console.WriteLine($"Слово: {word}");

        if (result)
        {
            Console.WriteLine("Слово является палиндромом.");
        }
        else
        {
            Console.WriteLine("Слово не является палиндромом.");
        }
    }

    static bool IsPalindrome(string word)
    {
        word = word.ToLower();

        for (int i = 0; i < word.Length / 2; i++)
        {
            if (word[i] != word[word.Length - 1 - i])
            {
                return false;
            }
        }

        return true;
    }
}
