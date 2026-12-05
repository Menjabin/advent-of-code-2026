///
/// Day 5, part 1
/// 
/// Reads the buttons and generates all permutations of length at most 3.
/// Each permutation is then evaluated, and the result is summed.
///

using System.Text.RegularExpressions;

var buttons = ReadButtons();

List<int> reachable = [];
foreach (var permutation in GeneratePermutations(buttons))
{
    var result = 0;
    foreach (var button in permutation)
    {
        result = button.Press(result);
        reachable.Add(result);
    }
}

Console.WriteLine(reachable.Distinct().Sum());

static List<IButton> ReadButtons()
{
    var input = Console.ReadLine() ?? "";
    var buttons = input.Split(' ').Select(x => x[1..^1]);

    List<IButton> result = [];
    foreach (var button in buttons)
    {
        switch (button)
        {
            case var value when new Regex(@"^[0-9]$").IsMatch(value):
                result.Add(new AppendButton(int.Parse(value)));
                break;
            case var value when new Regex(@"^\*[0-9]$").IsMatch(value):
                result.Add(new MultiplyButton(int.Parse(value[1].ToString())));
                break;
            case var value when new Regex(@"^\/[0-9]$").IsMatch(value):
                result.Add(new DivideButton(int.Parse(value[1].ToString())));
                break;
            case var value when new Regex(@"^[0-9]->[0-9]$").IsMatch(value):
                result.Add(new ReplaceButton(value[0], value[^1])); // TODO
                break;
            case var value when value == "oct":
                result.Add(new OctalButton());
                break;
            case var value when value == "bksp":
                result.Add(new BackspaceButton());
                break;
            default:
                Console.WriteLine($"Found an invalid button: {button}");
                break;
        }
    }
    return result;
}

static List<List<IButton>> GeneratePermutations(List<IButton> buttons, int depth = 1)
{
    if (depth == 4)
        return [[]];

    List<List<IButton>> permutations = [];
    foreach (var permutation in GeneratePermutations(buttons, depth + 1))
        foreach (var button in buttons)
            permutations.Add([button, .. permutation]);

    return permutations;
}

interface IButton
{
    public int Press(int prev);
}

class AppendButton(int number) : IButton
{
    public int Press(int prev)
        => prev == 0
            ? number
            : prev * 10 + number;
}

class MultiplyButton(int number) : IButton
{
    public int Press(int prev)
        => prev * number;
}

class DivideButton(int number) : IButton
{
    public int Press(int prev)
        => prev / number;
}

class ReplaceButton(char from, char to) : IButton
{
    public int Press(int prev)
        => int.Parse(prev.ToString().Replace(from, to));
}

class OctalButton : IButton
{
    public int Press(int prev)
        => int.Parse(Convert.ToString(prev, 8));
}

class BackspaceButton : IButton
{
    public int Press(int prev)
        => prev < 10
            ? 0
            : prev / 10;
}
