
///
/// Day 11, part 1
/// 
/// Straightforward solution that executes the instructions as they are read.
///
 
using System.Numerics;

BigInteger acc = 2026;
while (Console.In.Peek() != -1)
{
    var line = Console.ReadLine() ?? "";

    var expression = line.Split('=')[1].Trim();
    var condition = expression.Contains("if")
        ? expression.Split('f')[1].Trim()
        : null;
    
    if (condition is not null)
    {
        var target = BigInteger.Parse(condition.Split(' ')[^1]);
        var direction = condition.Split(' ')[1];
        if (direction == "<" && acc >= target)
            continue;
        if (direction == ">" && acc <= target)
            continue;
    }
    
    if (expression.StartsWith("acc")) // addition
    {
        var number = expression.Split('+')[1].Trim().Split(' ')[0];
        acc += BigInteger.Parse(number);
    }
    else
    {
        var number = expression.Split(' ')[0];
        acc = BigInteger.Parse(number) - acc;
    }
}

Console.WriteLine(acc);
