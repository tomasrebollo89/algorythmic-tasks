/*
Perfect Number Test
Task description: Check if a number is perfect (sum of its proper divisors equals the number).
Example Input: 6
Expected Output: True (Proper divisors: 1, 2, 3 → sum = 6)
Example Input: 10
Expected Output: False
(Proper divisors: 1, 2, 5 → sum = 8)
Other examples of perfect numbers => 28, 496, 8128
*/

Console.WriteLine("Run-Length Encode");
Console.WriteLine("=================");

Console.Write("Please introduce the string: ");
var input = Console.ReadLine() ?? "";

// Thinking process
// Find the divisors
// Sum
// Output true or false if the sum of divisors equals input.
// Finding divisors is the problem.
// 1 is always divisor.

// Finding divisors
// Iterate through the numbers between 2 and the input
// Divide input and number
// If % equals 0 => it's a divisor!
// Sum the divisor to an acum variable

if (int.TryParse(input, out int numericInput))
{
    if (numericInput == 0)
    {
        Console.WriteLine("False");
        return;
    }

    
    if (numericInput == 1)
    {
        Console.WriteLine("True");
        return;
    }

    var acum = 0;

    for (int i = 1; i < numericInput; i++)
    {
        if (numericInput%i == 0)
        {
            acum += i;
        }
    }

    Console.WriteLine(acum == numericInput);
}
else
{
    Console.WriteLine("That's not a number!");
}
