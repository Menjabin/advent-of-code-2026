///
/// Day 7, part 1
/// 
/// Iterate throught the locations in topological order until SHOVEL is found.
///

Dictionary<string, bool> visited = [];
Dictionary<string, List<string>> dependencies = [];
Dictionary<string, Tuple<int, int>> locations = [];

while (Console.In.Peek() != -1)
{
    var line = Console.ReadLine() ?? "";
    var location = line.Split(' ')[0];

    if (line.Contains("at"))
    {
        var coords = line.Split(' ')[^1];
        var x = int.Parse(coords.Split(',')[0]);
        var y = int.Parse(coords.Split(',')[1]);
        locations.TryAdd(location, Tuple.Create(x, y));

        visited.TryAdd(location, true);
    }
    else if (line.Contains("from"))
    {
        var coords = line.Split(' ')[^3];
        var x = int.Parse(coords.Split(',')[0]);
        var y = int.Parse(coords.Split(',')[1]);
        locations.TryAdd(location, Tuple.Create(x, y));

        var dependency = line.Split(' ')[^1];
        dependencies[location] = [dependency];

        visited.TryAdd(location, false);
    }
    else if (line.Contains("between"))
    {
        var dependency1 = line.Split(' ')[^3];
        var dependency2 = line.Split(' ')[^1];
        dependencies[location] = [dependency1, dependency2];

        visited.TryAdd(location, false);
    }
    else
    {
        Console.WriteLine($"Found an illegal instruction: {line}");
    }
}

while (true)
{
    // Get all locations where their dependencies have been visited
    var nextLocations = dependencies
        .Where(x => x.Value.All(y => visited.ContainsKey(y) && visited[y]))
        .ToList();
    
    foreach (var location in nextLocations)
    {
        if (location.Value.Count == 1)
            locations[location.Key] = Tuple.Create(
                locations[location.Value[0]].Item1 + locations[location.Key].Item1,
                locations[location.Value[0]].Item2 + locations[location.Key].Item2
            );
        else if (location.Value.Count == 2)
            locations[location.Key] = Tuple.Create(
                (locations[location.Value[0]].Item1 + locations[location.Value[1]].Item1) / 2,
                (locations[location.Value[0]].Item2 + locations[location.Value[1]].Item2) / 2
            );
        
        dependencies.Remove(location.Key);
        visited[location.Key] = true;
    }

    if (nextLocations.Any(x => x.Key == "SHOVEL"))
        break;
}

Console.WriteLine($"{locations["SHOVEL"].Item1},{locations["SHOVEL"].Item2}");
