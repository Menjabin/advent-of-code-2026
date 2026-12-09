///
/// Day 9, part 1
/// 
/// Loop through all positions and find every trace with two incoming connections.
///

using System.Numerics;

List<List<char>> traces = [];

while (Console.In.Peek() != -1)
{
    var line = Console.ReadLine() ?? "";
    traces.Add([.. line.ToCharArray()]);
}

int count = int.MaxValue;
while (count > 0)
{
    count = 0;
    for (var y = 0; y < traces.Count; y++)
    {
        for (var x = 0; x < traces[y].Count; x++)
        {
            if (traces[y][x] != '.')
                continue;

            // Check if this trace has two incoming connections
            if (incomingLeft(x, y) && incomingRight(x, y))
                { traces[y][x] = '-'; count++; }
            if (incomingAbove(x, y) && incomingBelow(x, y))
                { traces[y][x] = '|'; count++; }
            if (incomingLeft(x, y) && incomingAbove(x, y))
                { traces[y][x] = 'J'; count++; }
            if (incomingAbove(x, y) && incomingRight(x, y))
                { traces[y][x] = 'L'; count++; }
            if (incomingRight(x, y) && incomingBelow(x, y))
                { traces[y][x] = 'F'; count++; }
            if (incomingBelow(x, y) && incomingLeft(x, y))
                { traces[y][x] = '7'; count++; }
            
            // Check if this trace is blocked in exactly two directions
            if (blockedAbove(x, y) && blockedBelow(x, y) && !blockedLeft(x, y) && !blockedRight(x, y))
                { traces[y][x] = '-'; count++; }
            if (blockedLeft(x, y) && blockedRight(x, y) && !blockedAbove(x, y) && !blockedBelow(x, y))
                { traces[y][x] = '|'; count++; }
            if (blockedRight(x, y) && blockedBelow(x, y) && !blockedLeft(x, y) && !blockedAbove(x, y))
                { traces[y][x] = 'J'; count++; }
            if (blockedLeft(x, y) && blockedBelow(x, y) && !blockedAbove(x, y) && !blockedRight(x, y))
                { traces[y][x] = 'L'; count++; }
            if (blockedLeft(x, y) && blockedAbove(x, y) && !blockedRight(x, y) && !blockedBelow(x, y))
                { traces[y][x] = 'F'; count++; }
            if (blockedAbove(x, y) && blockedRight(x, y) && !blockedBelow(x, y) && !blockedLeft(x, y))
                { traces[y][x] = '7'; count++; }
        }
    }
}

for (var y = 0; y < traces.Count; y++)
{
    for (var x = 0; x < traces[y].Count; x++)
        Console.Write(traces[y][x]);
    Console.WriteLine();
}

Dictionary<char, int> costs = new()
{
    { '|', 2  },
    { '-', 3  },
    { 'F', 5  },
    { '7', 7  },
    { 'L', 11 },
    { 'J', 13 }
};

BigInteger cost = 0;
for (var y = 0; y < traces.Count; y++)
{
    for (var x = 0; x < traces[y].Count; x++)
    {
        if (traces[y][x] == '.' || traces[y][x] == '#')
            continue;

        var multiplier = x*1000 + y + 1;
        cost += costs[traces[y][x]] * multiplier;
    }
}

Console.WriteLine(cost);

// Function definitions

bool incomingLeft(int x, int y)
{
    if (x == 0)
        return false;

    return new char[] { '-', 'F', 'L' }.Contains(traces[y][x-1]);
}

bool incomingRight(int x, int y)
{
    if (x == traces[y].Count - 1)
        return false;

    return new char[] { '-', '7', 'J' }.Contains(traces[y][x+1]);
}

bool incomingAbove(int x, int y)
{
    if (y == 0)
        return false;

    return new char[] { '|', 'F', '7' }.Contains(traces[y-1][x]);
}

bool incomingBelow(int x, int y)
{
    if (y == traces.Count - 1)
        return false;

    return new char[] { '|', 'L', 'J' }.Contains(traces[y+1][x]);
}

bool blockedLeft(int x, int y)
{
    if (x == 0)
        return true;

    return new char[] { '#', '|', '7', 'J' }.Contains(traces[y][x-1]);
}

bool blockedRight(int x, int y)
{
    if (x == traces[y].Count - 1)
        return true;

    return new char[] { '#', '|', 'F', 'L' }.Contains(traces[y][x+1]);
}

bool blockedAbove(int x, int y)
{
    if (y == 0)
        return true;

    return new char[] { '#', '-', 'L', 'J' }.Contains(traces[y-1][x]);
}

bool blockedBelow(int x, int y)
{
    if (y == traces.Count - 1)
        return true;

    return new char[] { '#', '-', 'F', '7' }.Contains(traces[y+1][x]);
}
