///
/// Day 6, part 1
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
        if (!vertices.ContainsKey(vertex))
            vertices.Add(vertex, []);
        if (!vertices.ContainsKey(neighbor))
            vertices.Add(neighbor, []);
        vertices[vertex].Add(neighbor);
        vertices[neighbor].Add(vertex);

        vertices[neighbor] = [.. vertices[neighbor].Distinct()];
    }

    vertices[vertex] = [.. vertices[vertex].Distinct()];
}

var visited = new List<bool>(vertices.Keys.Select(_ => false));
var corners = vertices.Where(v => v.Value.Count == 2).ToList();

var length = (int)Math.Sqrt(vertices.Keys.Count);
var current = corners[0].Key;

for (int i = 0; i < length / 2; i++)
{
    current = vertices[current].First(v => vertices[v].Count == 3 && !visited[v]);
    visited[current] = true;
}

visited[vertices[current].First(v => vertices[v].Count <= 3 && !visited[v])] = true;

var prev = current;
visited[current] = false;
for (int i = 0; i < length / 2; i++)
{
    current = vertices[current].First(v => vertices[v].Count == 4 && !visited[v]);
    foreach (var neighbor in vertices[current])
        if (vertices[neighbor].Any(v => visited[v]))
            visited[neighbor] = true;

    prev = current;
    visited[prev] = true;
}

Console.WriteLine(current);
