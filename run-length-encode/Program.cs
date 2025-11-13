/*
Run-Length Encode
Task description:
Compress a string by replacing runs of identical characters with the character followed by the
count.
Example Input: aaabbccca
Expected Output: a3b2c3a1
Example Input: abcd
Expected Output: a1b1c1d1
*/


using System.Text;

Console.WriteLine("Run-Length Encode");
Console.WriteLine("=================");

Console.Write("Please introduce the string: ");
var input = Console.ReadLine() ?? "";
var output = new StringBuilder();

for (int i = 0; i < input.Length; i++)
{
    var buffer = input[i];
    var currentCount = 1;
    output.Append(buffer);
    var shiftedInput = input.Substring(i+1);

    for (int j = 0; j < shiftedInput.Length; j++)
    {
        var currentChar = shiftedInput[j];
        if (buffer == currentChar)
        {
            currentCount++;
        }
        else
        {
            break;
        }
    }
    output.Append(currentCount);
    i += currentCount-1;
}

Console.Write($"Result is {output}");
