var map = new Dictionary<int, int>()
{
    { 'o', 0 },
    { 'y', 1 },
    { 'g', 2 },
    { 'b', 3 },
    { 'v', 4 },
    { 'r', 5 },
};

var dist = new List<List<int>>()
{
    new List<int> { 6, 1, 2, 3, 4, 5 },
    new List<int> { 5, 6, 1, 2, 3, 4 },
    new List<int> { 4, 5, 6, 1, 2, 3 },
    new List<int> { 3, 4, 5, 6, 1, 2 },
    new List<int> { 2, 3, 4, 5, 6, 1 },
    new List<int> { 1, 2, 3, 4, 5, 6 }
};

var waypoints = new List<int>() { 5 };

while (Console.In.Peek() != -1)
{
    var waypoint = (char)Console.Read();
    waypoints.Add(map[waypoint]);
}

waypoints.Sort((a, b) => b - a);

var result = 0;
for (int i = 1; i < waypoints.Count; i++)
    result += dist[waypoints[i - 1]][waypoints[i]];

Console.WriteLine(result);
