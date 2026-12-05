var map = new List<List<bool>>();
var points = new List<Point>();

var y = 0;
while (Console.In.Peek() != -1)
{
    var line = Console.ReadLine();
    map.Add([.. line.Select(c => c == '#')]);
    points.AddRange([.. line
        .Select((c, i) => new { c, i })
        .Where(x => x.c == '#')
        .Select(x => new Point { x = x.i, y = y })]);
    y++;
}

// Generate all pairs of points
var pairs = points
    .SelectMany(p1 => points
        .Where(p2 => !(p2.x == p1.x && p2.y == p1.y))
        .Select(p2 => new List<Point>() { p1, p2 }))
    .ToList();

var result = 0;
foreach (var pair in pairs)
{
    // Find a series of three points from point 0, and see if we can arrive at point 1
    var deltaX = pair[1].x - pair[0].x;
    var deltaY = pair[1].y - pair[0].y;
    foreach (var point1 in getPoints(pair[0], deltaX, deltaY))
    {
        if (!isTree(point1))
            continue;

        var deltaX1 = pair[0].x - point1.x;
        var deltaY1 = pair[0].y - point1.y;
        foreach (var point2 in getPoints(point1, deltaX1, deltaY1))
        {
            if (!isTree(point2))
                continue;

            var deltaX2 = point1.x - point2.x;
            var deltaY2 = point1.y - point2.y;
            foreach (var point3 in getPoints(point2, deltaX2, deltaY2))
                if (isTree(point3) && point3.x == pair[1].x && point3.y == pair[1].y)
                    result++;
        }
    }
}

Console.WriteLine(result / 8);

static List<Point> getPoints(Point p1, int deltaX, int deltaY)
    => [
        new() { x = p1.x - deltaY, y = p1.y + deltaX },
        new() { x = p1.x - deltaX, y = p1.y - deltaY },
        new() { x = p1.x + deltaY, y = p1.y - deltaX }
    ];

bool isTree(Point p)
{
    if (p.x < 0 || p.y < 0 || p.x >= map[0].Count || p.y >= map.Count)
        return false;
    
    return map[p.y][p.x];
}

struct Point
{
    public int x;
    public int y;
};
