/*
Balanced Brackets
Task description: Determine whether a string of brackets is balanced.
A string is said to have balanced brackets if:
1. Every opening bracket ((, {, [) has a corresponding closing bracket (), }, ]),
2. The brackets are closed in the correct order — meaning no closing bracket appears
before its matching opening bracket,
3. And the types of brackets match (for example, ( must close with ), not ] or }).
Examples of Balanced Brackets:
() → balanced
{[()]} → balanced
(({}[])) → balanced
Examples of Unbalanced Brackets
(] → wrong types
((()) → missing closing bracket
{[(])} → wrong order
*/

Console.WriteLine("Run-Length Encode");
Console.WriteLine("=================");

Console.WriteLine("Enter -q to quit");

Console.Write("Please introduce the string: ");
var input = Console.ReadLine() ?? "";

while (!input.Equals("-q"))
{
    var stateMachine = new Stack<CurrentStatus>();
    bool stringIsUnbalanced = false;
    foreach (var character in input)
    {
        switch (character)
        {
            case '(':
                stateMachine.Push(CurrentStatus.OpenParenthesis);
                break;
            case ')':
                if (stateMachine.Count > 0 && stateMachine.Peek().Equals(CurrentStatus.OpenParenthesis))
                {
                    stateMachine.Pop();    
                }
                else
                {
                    stringIsUnbalanced = true;
                    break;
                }
                break;
            case '[':
                stateMachine.Push(CurrentStatus.OpenSquareBracket);
                break;
            case ']':
                if (stateMachine.Count > 0 && stateMachine.Peek().Equals(CurrentStatus.OpenSquareBracket))
                {
                    stateMachine.Pop();    
                }
                else
                {
                    stringIsUnbalanced = true;
                    break;
                }
                break;
            case '{':
                stateMachine.Push(CurrentStatus.OpenCurlyBracket);
                break;
            case '}':
                if (stateMachine.Count > 0 && stateMachine.Peek().Equals(CurrentStatus.OpenCurlyBracket))
                {
                    stateMachine.Pop();    
                }
                else
                {
                    stringIsUnbalanced = true;
                    break;
                }
                break;
            default:
                continue;
        }

        if (stringIsUnbalanced)
        {
            break;
        }
    }

    if (!stringIsUnbalanced && stateMachine.Count == 0)
    {
        Console.WriteLine("String is balanced");
    }
    else
    {
        Console.WriteLine("String is unbalanced");
    }
    

    input = Console.ReadLine() ?? "";
}

enum CurrentStatus
{
    OpenParenthesis,
    OpenSquareBracket,
    OpenCurlyBracket
}
