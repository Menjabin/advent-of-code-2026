var ids = new List<int>();

while (int.TryParse(Console.ReadLine(), out var id))
    ids.Add(id);

var top = ids
    .GroupBy(id => id)
    .OrderByDescending(group => group.Count())
    .Take(3);

var result = 
    top.ElementAt(0).Key *
    top.ElementAt(1).Key *
    top.ElementAt(2).Key;

Console.WriteLine(result);
