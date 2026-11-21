namespace CSharpFoundation.Problems.Tier1_Foundation;

public class ReverseAString
{
    public static string ReturnReverseString(string word)
    {
        if(string.IsNullOrEmpty(word))
            return word;

        var reversedWord = word.Reverse();
        return string.Join("", reversedWord);
    }
}