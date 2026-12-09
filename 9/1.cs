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

// Set the corners
traces[0][0] = 'F';
traces[0][^-1] = '7'

for (var y = 0; y < traces.Count; y++)
{
    for (var x = 0; x < traces[y].Count; x++)
    {
        Console.WriteLine($"Position ({x}, {y}): {traces[y][x]}");
    }
}

// Console.WriteLine(seed.AsSpan(start-1, length));
