int password = 0;
int dial = 50;

for (var i = 0; i < 4387; i++)
{
    var direction = Console.Read();
    int.TryParse(Console.ReadLine(), out var rotation);

    if (direction == 'L')
        dial -= rotation;
    else
        dial += rotation;
    
    if (dial % 100 == 0)
        password++;
}

Console.WriteLine(password);
