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
var buffer = input[0];
var count = 1;

for (int i = 1; i < input.Length; i++)
{
    if (input[i].Equals(buffer))
    {
        count++;
    }
    else
    {
        output.Append(buffer);
        output.Append(count);
        buffer = input[i];
        count = 1;
    }
}

output.Append(buffer);
output.Append(count);

Console.WriteLine($"Result is {output}");
