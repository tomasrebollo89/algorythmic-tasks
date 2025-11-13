/*
Transpose Square Matrix
Task description: In-place transpose of an n x n matrix.
Example Input:
[
[1, 2, 3],
[4, 5, 6],
[7, 8, 9]
]
Expected Output:
[
[1, 4, 7],
[2, 5, 8],
[3, 6, 9]
]
*/

// 

Console.WriteLine("Transpose Square Matrix");
Console.WriteLine("=================");

Console.Write("Please introduce the square matrix dimension:");
int dimension = int.Parse(Console.ReadLine() ?? "3");

Console.Write("Please introduce the square matrix values folowed by return:");
string[,] matrix = new string [dimension,dimension];

// Load the matrix
for (int i = 0; i < dimension; i++)
{
    for (int j = 0; j < dimension; j++)
    {
        matrix[i,j] = Console.ReadLine() ?? "0";    
    }
}

// Transpose the matrix
for (int i = 0; i < dimension; i++)
{
    for (int j = i; j < dimension; j++)
    {
        if (j == i)
        {
            continue;
        }
        (matrix[j,i], matrix[i,j]) = (matrix[i,j], matrix[j,i]);
    }
}

// Print the matrix
for (int i = 0; i < dimension; i++)
{
    for (int j = 0; j < dimension; j++)
    {
        Console.Write(matrix[i,j]);    
    }
    Console.WriteLine();
}