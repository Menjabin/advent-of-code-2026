var map = new List<List<bool>>();

while (Console.In.Peek() != -1)
{
    var line = Console.ReadLine();
    map.Add([.. line.Select(c => c == '#')]);
}

var result = 0;

for (int y = 0; y < map.Count; y++)
{
    // Find the indices of the '#' characters in the current row
    var indices = map[y]
        .Select((tree, i) => new { tree, i })
        .Where(t => t.tree)
        .Select(t => t.i);

    // Generate a cartesian product of the indices
    var combinations = indices
        .SelectMany(i => indices
            .Where(j => j != i && j > i)
            .Select(j => new List<int>() { i, j }))
        .ToList();
    
    // Check if each combination is part of a square
    foreach (var combination in combinations)
    {
        var x = Math.Min(combination[0], combination[1]);
        var x1 = Math.Max(combination[0], combination[1]);
        var y1 = y + x1 - x;
        if (y1 >= map.Count)
            continue;

        if (map[y1][x] && map[y1][x1])
            result++;
    }
}

Console.WriteLine(result);
