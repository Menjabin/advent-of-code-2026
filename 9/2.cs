///
/// Day 9, part 2
/// 
/// First run the algorithm from part 1,
/// then run a DFS to find a path that completes the circuit.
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

var (startX, startY) = getFirstDot();
Console.WriteLine($"{startX}, {startY}");

var result = DFS(startX, startY);
for (var y = 0; y < traces.Count; y++)
{
    for (var x = 0; x < traces[y].Count; x++)
        Console.Write(traces[y][x]);
    Console.WriteLine();
}

// Function definitions

bool DFS(int x, int y)
{
    var candidates = getCandidates(x, y);

    if (candidates.Count == 0)
        return false;

    foreach (var candidate in candidates)
    {
        var prev = traces[y][x];
        traces[y][x] = candidate;

        // If no adjacent trace exists, find a new one
        if (x-1 >= 0 && traces[y][x-1] != '.' &&
            x+1 < traces[y].Count && traces[y][x+1] != '.' &&
            y-1 >= 0 && traces[y-1][x] != '.' &&
            y+1 < traces.Count && traces[y+1][x] != '.')
        {
            var (newX, newY) = getFirstDot();
            if (DFS(newX, newY))
                return true;
        }
        
        // Run DFS from all adjacent traces
        if (x-1 >= 0 && traces[y][x-1] == '.' && DFS(x-1, y))
            return true;
        if (x+1 < traces[y].Count && traces[y][x+1] == '.' && DFS(x+1, y))
            return true;
        if (y-1 >= 0 && traces[y-1][x] == '.' && DFS(x, y-1))
            return true;
        if (y+1 < traces.Count && traces[y+1][x] == '.' && DFS(x, y+1))
            return true;

        traces[y][x] = prev;
    }

    return true;
}

(int, int) getFirstDot()
{
    for (var y = 0; y < traces.Count; y++)
        for (var x = 0; x < traces[y].Count; x++)
            if (traces[y][x] == '.')
                return (x, y);
    
    return (-1, -1);
}

List<char> getCandidates(int x, int y)
{
    List<char> candidates = [];

    // if (incomingLeft(x, y) && incomingRight(x, y))
    //     { traces[y][x] = '-'; count++; }
    // if (incomingAbove(x, y) && incomingBelow(x, y))
    //     { traces[y][x] = '|'; count++; }
    // if (incomingLeft(x, y) && incomingAbove(x, y))
    //     { traces[y][x] = 'J'; count++; }
    // if (incomingAbove(x, y) && incomingRight(x, y))
    //     { traces[y][x] = 'L'; count++; }
    // if (incomingRight(x, y) && incomingBelow(x, y))
    //     { traces[y][x] = 'F'; count++; }
    // if (incomingBelow(x, y) && incomingLeft(x, y))
    //     { traces[y][x] = '7'; count++; }

    if (!blockedLeft(x, y) && !blockedRight(x, y))
        candidates.Add('-');
    if (!blockedAbove(x, y) && !blockedBelow(x, y))
        candidates.Add('|');
    if (!blockedLeft(x, y) && !blockedAbove(x, y))
        candidates.Add('J');
    if (!blockedAbove(x, y) && !blockedRight(x, y))
        candidates.Add('L');
    if (!blockedRight(x, y) && !blockedBelow(x, y))
        candidates.Add('F');
    if (!blockedBelow(x, y) && !blockedLeft(x, y))
        candidates.Add('7');
    
    return candidates;
}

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
