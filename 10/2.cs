///
/// Day 10, part 2
/// 
/// Run a BFS where all robots move together.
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
    List<Point> shelters = [];
    for (int y = 0; y < grids[grid].Count; y++)
    {
        for (int x = 0; x < grids[grid][y].Count; x++)
        {
            if (grids[grid][y][x] == '@')
            {
                robots.Add(new Point(x, y));
                grids[grid][y][x] = '.';
            }

            if (grids[grid][y][x] == 'S')
            {
                shelters.Add(new Point(x, y));
                grids[grid][y][x] = '.';
            }
        }
    }

    result *= FindShelter(grid, robots, shelters);
}

Console.WriteLine(result);

int FindShelter(int grid, List<Point> robots, List<Point> shelters)
{
    int length = 0;
    while (true)
    {
        Console.WriteLine(length);
        // if (length == 20)
        //     Debug(grid, robots, shelters);

        // TODO: Deduplicate robots
        if (shelters.All(s => robots.Any(r => r.X == s.X && r.Y == s.Y)))
            return length;

        List<Point> next = [];
        // Try to move all robots in all possible directions
        foreach (var direction in getDirections(grid, robots))
        {
            foreach (var robot in robots)
            {
                Point target = new(robot.X + direction.X, robot.Y + direction.Y);
                if (isPath(grid, target.X, target.Y))
                    next.Add(target);
            }
        }

        robots = next;
        length++;
    }
}

List<Point> getDirections(int grid, List<Point> points)
{
    List<Point> directions = [];

    if (points.Any(p => isPath(grid, p.X - 1, p.Y)))
        directions.Add(new(-1, 0));
    if (points.Any(p => isPath(grid, p.X + 1, p.Y)))
        directions.Add(new(1, 0));
    if (points.Any(p => isPath(grid, p.X, p.Y - 1)))
        directions.Add(new(0, -1));
    if (points.Any(p => isPath(grid, p.X, p.Y + 1)))
        directions.Add(new(0, 1));

    return directions;
}

bool isPath(int grid, int x, int y)
{
    if (y < 0 || y >= grids[grid].Count - 1)
        return false;

    if (x < 0 || x >= grids[grid][y].Count - 1)
        return false;
    
    return grids[grid][y][x] != '#';
}

void Debug(int grid, List<Point> robots, List<Point> shelters)
{
    for (int y = 0; y < grids[grid].Count; y++)
    {
        for (int x = 0; x < grids[grid][y].Count; x++)
        {
            if (robots.Any(r => r.X == x && r.Y == y))
                Console.Write('@');
            else if (shelters.Any(s => s.X == x && s.Y == y))
                Console.Write('S');
            else
                Console.Write(grids[grid][y][x]);
        }
        Console.WriteLine();
    }
}

struct Point(int x, int y)
{
    public int X = x;
    public int Y = y;
}
