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

List<List<bool>> visited = [];
for (var y = 0; y < traces.Count; y++)
{
    visited.Add([]);
    for (var x = 0; x < traces[y].Count; x++)
        visited[y].Add(false);
}

var result = DFS(0, 0);
for (var y = 0; y < traces.Count; y++)
{
    for (var x = 0; x < traces[y].Count; x++)
        Console.Write(traces[y][x]);
    Console.WriteLine();
}
Console.WriteLine(result);

Dictionary<char, int> costs = new()
{
    { '|', 2  },
    { '-', 3  },
    { 'F', 5  },
    { '7', 7  },
    { 'L', 11 },
    { 'J', 13 }
};

decimal cost = 0;
for (var y = 0; y < traces.Count; y++)
{
    for (var x = 0; x < traces[y].Count; x++)
    {
        if (traces[y][x] == '.' || traces[y][x] == '#')
            continue;

        decimal multiplier = x*1000 + y + 1;
        cost += costs[traces[y][x]] * multiplier;
    }
}

Console.WriteLine(cost);

// Function definitions

bool DFS(int x, int y)
{
    if (visited[y][x])
        return false;

    if (x < 0 || y < 0 || y >= traces.Count || x >= traces[y].Count)
        return false;

    // If we have more than 2 incoming or blocked paths,
    // no trace can fit in this position.
    if (getIncomingCount(x, y) > 2 || getBlockedCount(x, y) > 2)
        return false;

    // The trace is exactly determined if 2 neighboring positions
    // are incoming or blocked.
    var candidates = traces[y][x] != '.'
        ? [traces[y][x]]
        : (
            getIncomingCount(x, y) == 2 || getBlockedCount(x, y) == 2
                ? [getCandidate(x, y)]
                : getCandidates(x, y)
        );

    foreach (var candidate in candidates)
    {
        visited[y][x] = true;
        var prev = traces[y][x];
        traces[y][x] = candidate;
        
        // Run DFS from all adjacent traces
        List<bool> results = [];
        if (candidate == '-' || candidate == 'J' || candidate == '7')
            results.Add(DFS(x-1, y));
        if (candidate == '-' || candidate == 'F' || candidate == 'L')
            results.Add(DFS(x+1, y));
        if (candidate == '|' || candidate == 'L' || candidate == 'J')
            results.Add(DFS(x, y-1));
        if (candidate == '|' || candidate == 'F' || candidate == '7')
            results.Add(DFS(x, y+1));

        if (isSurrounded(x, y))
        {
            var (newX, newY) = getFirstDot();
            if (newX == -1 && newY == -1)
                return true;
        }

        traces[y][x] = prev;
        visited[y][x] = false;
    }

    return false;
}

bool isSurrounded(int x, int y)
{
    if (blockedLeft(x, y) || incomingLeft(x, y))
        if (blockedAbove(x, y) || incomingAbove(x, y))
            if (blockedRight(x, y) || incomingRight(x, y))
                if (blockedBelow(x, y) || incomingBelow(x, y))
                    return true;

    return false;
}

(int, int) getFirstDot()
{
    for (var y = 0; y < traces.Count; y++)
        for (var x = 0; x < traces[y].Count; x++)
            if (traces[y][x] == '.')
                return (x, y);
    
    return (-1, -1);
}

char getCandidate(int x, int y)
{
    // Check if this trace has two incoming connections
    if (incomingLeft(x, y) && incomingRight(x, y))
        return '-';
    if (incomingAbove(x, y) && incomingBelow(x, y))
        return '|';
    if (incomingLeft(x, y) && incomingAbove(x, y))
        return 'J';
    if (incomingAbove(x, y) && incomingRight(x, y))
        return 'L';
    if (incomingRight(x, y) && incomingBelow(x, y))
        return 'F';
    if (incomingBelow(x, y) && incomingLeft(x, y))
        return '7';
            
    // Check if this trace is blocked in exactly two directions
    if (blockedAbove(x, y) && blockedBelow(x, y) && !blockedLeft(x, y) && !blockedRight(x, y))
        return '-';
    if (blockedLeft(x, y) && blockedRight(x, y) && !blockedAbove(x, y) && !blockedBelow(x, y))
        return '|';
    if (blockedRight(x, y) && blockedBelow(x, y) && !blockedLeft(x, y) && !blockedAbove(x, y))
        return 'J';
    if (blockedLeft(x, y) && blockedBelow(x, y) && !blockedAbove(x, y) && !blockedRight(x, y))
        return 'L';
    if (blockedLeft(x, y) && blockedAbove(x, y) && !blockedRight(x, y) && !blockedBelow(x, y))
        return 'F';
    if (blockedAbove(x, y) && blockedRight(x, y) && !blockedBelow(x, y) && !blockedLeft(x, y))
        return '7';
    
    return '.';
}

List<char> getCandidates(int x, int y)
{
    List<char> candidates = [];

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

int getIncomingCount(int x, int y)
{
    int count = 0;
    if (incomingLeft(x, y))
        count++;
    if (incomingRight(x, y))
        count++;
    if (incomingAbove(x, y))
        count++;
    if (incomingBelow(x, y))
        count++;
    return count;
}

int getBlockedCount(int x, int y)
{
    int count = 0;
    if (incomingLeft(x, y))
        count++;
    if (incomingRight(x, y))
        count++;
    if (incomingAbove(x, y))
        count++;
    if (incomingBelow(x, y))
        count++;
    return count;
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
