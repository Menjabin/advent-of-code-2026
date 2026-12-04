var barcode = "";

while (Console.In.Peek() != -1)
    barcode += Console.ReadLine() ?? "";

Console.WriteLine(SmallestSubstring(barcode).Length);

// Start at size = 10 to skip the leading question marks
static string SmallestSubstring(string input, int size = 10)
{
    if (size == input.Length)
        return input;

    var substring = input[..size];
    var test = string.Concat(Enumerable.Repeat(substring, input.Length / size + 3));
    for (var i = 0; i < input.Length; i++)
    {
        // Just assume that '?' is equal to everything
        if (input[i] == '?' || test[i] == '?')
            continue;

        if (input[i] != test[i])
            return SmallestSubstring(input, size + 1);        
    }

    return substring;
}
