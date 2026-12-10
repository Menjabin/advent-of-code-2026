///
/// Day 10, part 1
/// 
/// Run a BFS to find the path to the shelter.
///

List<List<List<char>>> grids = [];

int n = 0;
grids.Add([]);
while (Console.In.Peek() != -1)
{
    var line = Console.ReadLine() ?? "";
    grids[n].Add([.. line.ToCharArray()]);

    if (line == "")
    {
        n++;
        grids.Add([]);
    }
}

decimal result = 1;
for (var grid = 0; grid < n + 1; grid++)
{
    List<Point> robots = [];
    for (int y = 0; y < grids[grid].Count; y++)
        for (int x = 0; x < grids[grid][y].Count; x++)
            if (grids[grid][y][x] == '@')
                robots.Add(new Point(x, y));

    decimal distance = 0;
    foreach (var robot in robots)
        distance += FindShelter(grid, robot);
    result *= distance;
}

Console.WriteLine(result);

int FindShelter(int grid, Point start)
{
    int length = 1;
    List<Point> next = getAdjacent(grid, start);
    while (next.Count > 0)
    {
        List<Point> discovered = [];
        foreach (var point in next)
        {
            if (grids[grid][point.Y][point.X] == 'S')
                return length;
            
            grids[grid][point.Y][point.X] = '@';
            discovered.AddRange(getAdjacent(grid, point));
        }

        next = discovered;
        length++;
    }

    return -1;
}

List<Point> getAdjacent(int grid, Point point)
{
    List<Point> adjacent = [];
    if (isPath(grid, point.X - 1, point.Y))
        adjacent.Add(new(point.X - 1, point.Y));
    if (isPath(grid, point.X + 1, point.Y))
        adjacent.Add(new(point.X + 1, point.Y));
    if (isPath(grid, point.X, point.Y - 1))
        adjacent.Add(new(point.X, point.Y - 1));
    if (isPath(grid, point.X, point.Y + 1))
        adjacent.Add(new(point.X, point.Y + 1));
    return adjacent;
}

bool isPath(int grid, int x, int y)
{
    if (y <= 0 || y >= grids[grid].Count - 1)
        return false;

    if (x <= 0 || x >= grids[grid][y].Count - 1)
        return false;
    
    return grids[grid][y][x] == '.' || grids[grid][y][x] == 'S';
}

struct Point(int x, int y)
{
    public int X = x;
    public int Y = y;
}
