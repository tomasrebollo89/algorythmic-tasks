/*
UNFINISHED, THIS DOES NOT WORK!

Longest Palindromic Substring
Evaluated Skill: String manipulation, substring algorithms, optimization.

Description: Given a string, find and return the longest palindromic substring.

Example Input: "babad"

Expected Output: "bab" (or "aba" if implemented differently, as both are the longest palindromes. Prioritize only one.)

Example Input: "cbbd"

Expected Output: "bb"
*/

bool IsPalindrome(string input)
{
    for (int i = 0; i < input.Length; i++)
    {
        if (input[i] != input[input.Length - i - 1])
        {
            return false;
        }
    }
    return true;
}

int Expand(string input, int leftIndex, int rightIndex)
{
    while (leftIndex >= 0 && rightIndex < input.Length && input[leftIndex] == input[rightIndex])
    {
        leftIndex--;
        rightIndex++;
    }

    return leftIndex + rightIndex - 1;
}

Console.WriteLine("Longest Palindromic Substring");
Console.WriteLine("=================");

Console.Write("Please introduce the string: ");
var input = Console.ReadLine() ?? "";

if (IsPalindrome(input))
{
    Console.WriteLine("Oh boy! this is actually a palindrome!");
    return;
}

/*
1 - Iterate through string
2 - There could be even or odd palindromes as they can be centered in one or two letters.
*/

var longestLength = 0;
var longestStartingIndex = 0;

for (int i = 0; i < input.Length; i++)
{
    var oddLength = Expand(input, i, i);

    if (longestLength < oddLength)
    {
        longestLength = oddLength;
        longestStartingIndex = i;
    }

    if (i + 1 < input.Length)
    {
        var evenLength = Expand(input, i, i + 1);

        if (longestLength < evenLength)
        {
            longestLength = evenLength;
            longestStartingIndex = i;
        }
    }
}



Console.WriteLine(input.Substring(longestStartingIndex, longestLength));