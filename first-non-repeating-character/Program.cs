/*
Task 2: First Non-Repeating Character
Task description:
Return the index of the first character that appears exactly once.
Example Input: swiss
Expected Output: 1 (Because 'w' is the first non-repeating character, at index 1.)
Example Input: aabbcc
Expected Output: -1 (No non-repeating character.)
*/

Console.WriteLine("Run-Length Encode");
Console.WriteLine("=================");

Console.Write("Please introduce the string: ");
var input = Console.ReadLine() ?? "";

// ..Thinking out loud
// Put a value in the buffer
// Count how many times its being repeated.
// More than 1, omit.
// Only 1, print the index in the original input and finish.
// None, print -1

var processedItems = new List<char>();

for (int i = 0; i < input.Length; i++)
{
    var buffer = input[i];

    if (processedItems.Contains(buffer))
    {
        continue;
    }

    processedItems.Add(buffer);

    var shiftedString = input.Substring(i + 1);
    var appearances = shiftedString.IndexOf(buffer);

    if (appearances == -1)
    {
        Console.Write(input.IndexOf(buffer));
        return;
    }
}

Console.Write("-1");






