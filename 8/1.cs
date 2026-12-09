///
/// Day 8, part 1
/// 
/// Construct the long string according to the problem definition,
/// and extract the password.
///

string seed = Console.ReadLine()?.Split(' ')[^1] ?? "";
int start = int.Parse(Console.ReadLine()?.Split(' ')[^1] ?? "0");
int length = int.Parse(Console.ReadLine()?.Split(' ')[^1] ?? "0");

int round = 0;
while (seed.Length < start + length)
{
    var substring = seed.Substring(round, round + 1);
    seed += new string([.. substring.ToCharArray().Reverse()]);
    round++;
}

Console.WriteLine(seed.AsSpan(start-1, length));
