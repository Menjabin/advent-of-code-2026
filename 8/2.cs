///
/// Day 8, part 2
/// 
/// Use math to trace a given position back to a position in the original seed string.
///

string seed = Console.ReadLine()?.Split(' ')[^1] ?? "";
var start = double.Parse(Console.ReadLine()?.Split(' ')[^1] ?? "0") + 100000000000000;
var length = double.Parse(Console.ReadLine()?.Split(' ')[^1] ?? "0");

string password = "";
for (var position = start; position < start + length; position++)
    password += GetOriginal(position);

Console.WriteLine(password);

char GetOriginal(double position)
{
    if (position <= seed.Length)
        return seed[(int)position-1]; // This problem uses 1-based indexing throughout
    
    double round = ComputeRound(position);
    double size = seed.Length + round*(round+1)/2;
    double offset = size - position;

    return GetOriginal(round + offset);
}

///
/// Use the quadratic formula to solve for the number of rounds.
/// After r rounds, the size of the password string is:
/// 
/// seed.Length + r(r+1)/2
/// 
/// Solving the following equation for r gives us the round that produced the given position:
/// 
/// seed.Length + r(r+1)/2 = position
/// 
double ComputeRound(double position)
    => Math.Ceiling((-1 + Math.Sqrt(1 - 8 * seed.Length + 8 * position)) / 2);
