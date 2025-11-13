/*
Caesar Cipher
Task description: Encode a string using a Caesar shift.
Example Input:
Text: "Hello, World!"
Shift: 3
Expected Output:
Khoor, Zruog!
*/

using System.Text;

Console.WriteLine("Caesar Cipher");
Console.WriteLine("=================");

Console.Write("Please introduce the text: ");
var input = Console.ReadLine() ?? "";

Console.Write("Please introduce the shift: ");
var shift = int.Parse(Console.ReadLine() ?? "0");

var output = new char[input.Length];

for (int i = 0; i < input.Length; i++)
{
    var character = input[i];
    if (character >= 65 && character <= (90 - shift)) // Upper case
    {
        output[i] = (char)(input[i] + shift);    
    }
    else if (character > (90 - shift) && character <= 90)
    {
        var leftToEnd = 90 - character + 1;
        output[i] = (char)(65 + shift - leftToEnd);
    }
    else if (character >= 97 && character <= (122 - shift)) // Lower case
    {
        output[i] = (char)(input[i] + shift);    
    }
    else if (character > (97 - shift) && character <= 122)
    {
        var leftToEnd = 122 - character + 1;
        output[i] = (char)(97 + shift - leftToEnd);
    }
    else
    {
        output[i] = character;
    }
}

Console.WriteLine(output);