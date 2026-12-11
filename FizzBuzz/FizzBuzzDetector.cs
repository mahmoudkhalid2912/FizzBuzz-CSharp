namespace FizzBuzz;

public class FizzBuzzDetector
{
    private bool isAlphanumeric(char ch)
    {
        return (ch >= 'A' && ch <= 'Z') ||
               (ch >= 'a' && ch <= 'z') ||
               (ch >= '0' && ch <= '9');
    }

    private void processWord(ref string word, FizzBuzzResult result, ref int wordCount)
    {
        bool hasAlphanumeric = false;

        foreach (char ch in word)
        {
            if (isAlphanumeric(ch))
            {
                hasAlphanumeric = true;
                break;
            }
        }

        if (!hasAlphanumeric)
        {
            result.Output += word;
            return;
        }

        wordCount++;

        if (wordCount % 15 == 0)
            result.Output += "FizzBuzz";
        else if (wordCount % 3 == 0)
            result.Output += "Fizz";
        else if (wordCount % 5 == 0)
            result.Output += "Buzz";
        else
            result.Output += word;

        if (wordCount % 3 == 0 || wordCount % 5 == 0)
            result.Count++;
    }

    public FizzBuzzResult getOverlappings(string input)
    {

        if (input == null)
            throw new ArgumentNullException(nameof(input));

        if (input.Length < 7 || input.Length > 100)
            throw new ArgumentException("Input length must be between 7 and 100 characters.", nameof(input));

        FizzBuzzResult result = new FizzBuzzResult();
        int wordCount = 0;
        string word = "";

        for (int i = 0; i < input.Length; i++)
        {
            if (input[i] == ' ' || input[i] == '\n' ||
                input[i] == '\t' || input[i] == '\r')
            {
                processWord(ref word, result, ref wordCount);
                word = "";
                result.Output += input[i];
            }
            else
                word += input[i];
        }

        processWord(ref word, result, ref wordCount);
        return result;
    }
}