///
/// Day 6, part 2
/// 
/// The length of the square grid can be found by taking the square root of the number of vertices.
/// 
/// The algorithm starts at a corner and walks (length / 2) steps across the edge.
/// Then the algorithm walks (length / 2) steps straight towards the middle to find the center.
/// 
/// You can walk along an edge by only visiting vertices with at most 3 neighbors.
///

Dictionary<int, List<int>> vertices = [];

while (Console.In.Peek() != -1)
{
    var line = Console.ReadLine() ?? "";
    var vertex = int.Parse(line.Split('-')[0]);
    var neighbors = line.Split('-')[1].Split(',').Select(int.Parse);

    foreach (var neighbor in neighbors)
    {
        vertices.TryAdd(vertex, []);
        vertices.TryAdd(neighbor, []);
        vertices[vertex].Add(neighbor);
        vertices[neighbor].Add(vertex);

        vertices[neighbor] = [.. vertices[neighbor].Distinct()];
    }

    vertices[vertex] = [.. vertices[vertex].Distinct()];
}

Dictionary<int, int> xs = [];
Dictionary<int, int> ys = [];
Dictionary<int, bool> visited = [];
foreach (var vertex in vertices.Keys)
{
    xs.TryAdd(vertex, 0);
    ys.TryAdd(vertex, 0);
    visited.TryAdd(vertex, false);
}

// Start from a corner
var corner = vertices.First(v => v.Value.Count == 2).Key;

var length = (int)Math.Sqrt(vertices.Keys.Count);

// Start by traversing an edge
var starting = corner;
var current = starting;
Visit(current, 0, 0);
for (var x = 1; x < length; x++)
{
    current = vertices[current].First(v => vertices[v].Count <= 3 && !visited[v]);
    Visit(current, x, 0);
}

// Now traverse the rest of the square
for (var y = 1; y < length; y++)
{
    current = vertices[starting].First(v => vertices[v].Count <= 3 && !visited[v]);
    Visit(current, 0, y);
    starting = current;

    for (var x = 1; x < length; x++)
    {
        current = vertices[current].First(v => !visited[v] && vertices[v].Where(x => visited[x]).ToList().Count > 1);
        Visit(current, x, y);
    }
}

int x1 = 47, x2 = 29, x3 = 56;
int y1 = 30, y2 = 59, y3 = 35;

// 1: (47, 30) and (36, 27)
// 2: (29, 59) and (7, 9)
// 3: (56, 35) and (31, 36)
// 2026: (?, ?) and (15, 13)

int deltaX = (x2 - x1) / xs[2] - xs[1];
int deltaY = (y2 - y1) / ys[2] - ys[1];

var resultX = Math.Abs(xs[2026] - xs[1]);
var resultY = Math.Abs(ys[2026] - ys[1]);

Console.WriteLine($"{xs[2026]},{ys[2026]}");

void Visit(int vertex, int x, int y)
{
    visited[vertex] = true;
    xs[vertex] = x;
    ys[vertex] = y;
}
