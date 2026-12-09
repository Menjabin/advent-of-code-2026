///
/// Day 8, part 2
/// 
/// Construct the long string according to the problem definition,
/// and extract the password.
///

using System.Numerics;

string seed = Console.ReadLine()?.Split(' ')[^1] ?? "";
int start = int.Parse(Console.ReadLine()?.Split(' ')[^1] ?? "0");
int length = int.Parse(Console.ReadLine()?.Split(' ')[^1] ?? "0");

// 2147483647
// 100000000000000

int round = 0;
BigInteger position = 0;
while (position < new BigInteger(100000000000000 + start))
{
    var substring = seed[..(round + 1)];
    seed = substring + new string([.. substring.ToCharArray().Reverse()]);
    round++;
    position += round;
}

Console.WriteLine(seed[length..]);
