///
/// Day 7, part 2
/// 
/// Iterate throught the locations in topological order until X is found.
/// 
/// X isn't in the left hand side of the input.
/// To fix this, we create a reversed instruction if the right hand side doesn't have its own instruction.
/// We also need to add multiple instructions for the "between" ones.
///

Dictionary<string, bool> visited = [];
List<Dependency> dependencies = [];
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
        if (!visited.TryAdd(location, true))
            visited[location] = true;
    }
    else if (line.Contains("from"))
    {
        var coords = line.Split(' ')[^3];
        var x = int.Parse(coords.Split(',')[0]);
        var y = int.Parse(coords.Split(',')[1]);

        var dependency = line.Split(' ')[^1];
        dependencies.Add(new Dependency
        {
            id = Guid.NewGuid(),
            value = location,
            dependencies = [dependency],
            x = x,
            y = y
        });

        // Add the reverse dependency as well
        dependencies.Add(new Dependency
        {
            id = Guid.NewGuid(),
            value = dependency,
            dependencies = [location],
            x = -x,
            y = -y
        });

        visited.TryAdd(location, false);
        visited.TryAdd(dependency, false);
    }
    else if (line.Contains("between"))
    {
        var dependency1 = line.Split(' ')[^3];
        var dependency2 = line.Split(' ')[^1];

        dependencies.Add(new Dependency
        {
            id = Guid.NewGuid(),
            value = location,
            dependencies = [dependency1, dependency2],
            isMiddle = true
        });

        dependencies.Add(new Dependency
        {
            id = Guid.NewGuid(),
            value = dependency1,
            dependencies = [location, dependency2]
        });

        dependencies.Add(new Dependency
        {
            id = Guid.NewGuid(),
            value = dependency2,
            dependencies = [location, dependency1]
        });

        visited.TryAdd(location, false);
        visited.TryAdd(dependency1, false);
        visited.TryAdd(dependency2, false);
    }
    else
    {
        Console.WriteLine($"Found an illegal instruction: {line}");
    }
}

string target = "TBN";
while (true)
{
    dependencies.RemoveAll(x => visited[x.value]);

    // Get all locations that have only visited dependencies
    var nextLocations = dependencies
        .Where(d => !visited[d.value] && d.dependencies.All(y => visited.ContainsKey(y) && visited[y]))
        .ToList();

    foreach (var location in nextLocations)
    {
        if (location.dependencies.Count == 1)
            locations.TryAdd(location.value, Tuple.Create(
                locations[location.dependencies[0]].Item1 + location.x,
                locations[location.dependencies[0]].Item2 + location.y
            ));
        else if (location.dependencies.Count == 2 && location.isMiddle)
            locations.TryAdd(location.value, Tuple.Create(
                (locations[location.dependencies[0]].Item1 + locations[location.dependencies[1]].Item1) / 2,
                (locations[location.dependencies[0]].Item2 + locations[location.dependencies[1]].Item2) / 2
            ));
        else
            locations.TryAdd(location.value, Tuple.Create(
                2*locations[location.dependencies[0]].Item1 - locations[location.dependencies[1]].Item1,
                2*locations[location.dependencies[0]].Item2 - locations[location.dependencies[1]].Item2
            ));
        
        visited[location.value] = true;
    }

    if (nextLocations.Count == 0)
        break;
}

Console.WriteLine($"{locations[target].Item1},{locations[target].Item2}");

struct Dependency
{
    public Guid id;
    public string value;
    public List<string> dependencies;
    
    // Optional variables used for single dependencies
    public int x;
    public int y;

    // Optional variable used for double dependencies
    public bool isMiddle;
};
