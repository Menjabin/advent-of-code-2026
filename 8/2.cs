///
/// Day 8, part 2
/// 
/// Construct the long string according to the problem definition,
/// and extract the password.
///

using System.Numerics;

string seed = Console.ReadLine()?.Split(' ')[^1] ?? "";
var start = decimal.Parse(Console.ReadLine()?.Split(' ')[^1] ?? "0");
var length = decimal.Parse(Console.ReadLine()?.Split(' ')[^1] ?? "0");

string password = "";
for (var position = start; position < start + length; position++)
    password += GetOriginal(position + 100000000000000);

Console.WriteLine(password);

char GetOriginal(decimal position)
{
    if (position <= seed.Length)
        return seed[(int)position-1]; // This problem uses 1-based indexing throughout
    
    decimal round = ComputeRound(position);
    decimal size = seed.Length + round*(round+1)/2;
    decimal offset = size - position;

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
decimal ComputeRound(decimal position)
    => Math.Ceiling((-1 + Sqrt(new BigInteger(1 - 8 * seed.Length + 8 * position))) / 2m);

decimal Sqrt(BigInteger value)
    => Math.Exp(BigInteger.Log(value) / 2);
