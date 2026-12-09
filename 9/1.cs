///
/// Day 9, part 1
/// 
/// Loop through all positions and find every trace with two incoming connections.
///

List<List<char>> traces = [];

while (Console.In.Peek() != -1)
{
    var line = Console.ReadLine() ?? "";
    traces.Add([.. line.ToCharArray()]);
}

// Fill in the corners
traces[0][0] = 'F';
traces[0][^-1] = '7';
traces[^1][0] = 'L';
traces[^1][^-1] = 'J';

for (var y = 0; y < traces.Count; y++)
{
    for (var x = 0; x < traces[y].Count; x++)
    {
        Console.WriteLine($"Position ({x}, {y}): {traces[y][x]}");
    }
}

bool incomingLeft(int x, int y)
{
    if (y < 0 || y >= traces.Count)
        return false;

    if (x <= 0 || x >= traces[y].Count)
        return false;

    return ['-', 'F', 'L'].Contains(traces[y][x]);
}

bool incomingRight(int x, int y)
{
    if (y < 0 || y >= traces.Count)
        return false;

    if (x < 0 || x >= traces[y].Count - 1)
        return false;

    return ['-', '7', 'J'].Contains(traces[y][x]);
}

// Console.WriteLine(seed.AsSpan(start-1, length));
