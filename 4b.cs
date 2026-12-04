var barcode = "";

while (Console.In.Peek() != -1)
    barcode += Console.ReadLine() ?? "";

List<int> unique = [
    GetLongestDistance(barcode, 'r'),
    GetLongestDistance(barcode, 'o'),
    GetLongestDistance(barcode, 'y'),
    GetLongestDistance(barcode, 'g'),
    GetLongestDistance(barcode, 'b'),
    GetLongestDistance(barcode, 'v')
];

Console.WriteLine(unique.Max() / 2);

static int GetLongestDistance(string input, char letter)
{
    var longest = 0;
    var prev = input.IndexOf(letter);
    for (int i = prev + 1; i < input.Length; i++)
    {
        if (input[i] == letter)
        {
            longest = Math.Max(longest, i - prev - 1);
            prev = i;
        }
    }

    return longest;
}
