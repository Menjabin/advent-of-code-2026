var barcodes = new List<string>();

while (Console.In.Peek() != -1)
    barcodes.Add(Console.ReadLine() ?? "");

var result = 0;
foreach (var barcode in barcodes)
{
    var unique = GetUniqueCharacters(barcode);
    if (!unique.Any())
    {
        // Barcodes that are all '?' cost 1
        result += 1;
        continue;
    }

    var permutations = GeneratePermutations(barcode, unique);
    var smallest = barcode.Length;
    foreach (var substring in permutations.Select(p => SmallestSubstring(p)))
        if (substring.Length < smallest)
            smallest = substring.Length;
    result += smallest;
}

Console.WriteLine(result);

static IEnumerable<char> GetUniqueCharacters(string input)
    => input.Where(c => c != '?').Distinct();

static List<string> GeneratePermutations(string input, IEnumerable<char> replacements)
{
    if (input.Length == 1)
        return input[0] == '?'
            ? [.. replacements.Select(c => c.ToString())]
            : [input[0].ToString()];

    List<string> permutations = [];
    foreach (var permutation in GeneratePermutations(input[1..], replacements))
    {
        if (input[0] == '?')
            foreach (var replacement in replacements)
                permutations.Add(replacement + permutation);
        else
            permutations.Add(input[0] + permutation);
    }

    return permutations;
}

static string SmallestSubstring(string input, int size = 1)
{
    if (size == input.Length)
        return input;

    var substring = input[..size];
    var test = string.Concat(Enumerable.Repeat(substring, input.Length / size + 3));
    for (var i = 0; i < input.Length; i++)
        if (input[i] != test[i])
            return SmallestSubstring(input, size + 1);

    return substring;
}
