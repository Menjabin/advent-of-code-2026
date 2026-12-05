///
/// Day 5, part 2
/// 
/// More optimized approach than part 1.
/// Starting from the initial value of 0, try pressing each button and record the reachable values.
/// Then press each button again from those values and record the new reachable values.
/// Continue until no more reachable values less than 10000 are found.
///

using System.Text.RegularExpressions;

var buttons = ReadButtons();

List<int> reachable = [0];

while (true)
{
    var initialLength = reachable.Count;

    List<int> nextReachable = [.. reachable];
    foreach (var number in reachable)
    {
        foreach (var button in buttons)
        {
            var result = button.Press(number);
            if (result >= 10000)
                continue;
            
            nextReachable.Add(result);
        }
    }

    reachable = [.. nextReachable.Distinct()];

    if (reachable.Count == initialLength)
        break;
}

Console.WriteLine(reachable.Sum());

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
