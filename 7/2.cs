///
/// Day 7, part 2
/// 
/// Iterate throught the locations in topological order until X is found.
/// 
/// X isn't in the left hand side of the input.
/// To fix this, we create a reversed instruction if the right hand side doesn't have its own instruction.
/// We also need to add multiple instructions for the "between" ones.
///

List<string> input = [];
while (Console.In.Peek() != -1)
{
    var line = Console.ReadLine() ?? "";
    input.Add(line);
}

Dictionary<string, int> positions = [];
int position = 0;
foreach (var variable in GetVariables(input))
    positions.Add(variable, position++);

List<List<double>> equations = GetEquations(input, positions);

GaussianElimination(equations);
// Debug(equations);

var col = positions["X"];
var row = GetFirstNonZeroRow(equations, col);
var result = equations[row][^1];
Console.WriteLine(result);

// 16335,17193
// TODO: Write this so that the two systems of equations are solved at the same time,
// instead of hardcoding whether we want the x or y.

void GaussianElimination(List<List<double>> matrix)
{
    // Find a row that has a non-zero value in the first column
    for (int col = 0; col < matrix[0].Count - 1; col++)
    {
        int sourceRow = GetFirstNonZeroRow(matrix, col);
        if (sourceRow == -1)
            continue;
        
        double coefficient = matrix[sourceRow][col];
        DivideRow(matrix, sourceRow, coefficient);

        for (int row = 0; row < matrix.Count; row++)
        {
            if (row == sourceRow)
                continue;
            
            coefficient = -matrix[row][col];
            AddRowToRow(matrix, sourceRow, row, coefficient);
        }
    }
}

int GetFirstNonZeroRow(List<List<double>> matrix, int col)
{
    for (int row = 0; row < matrix.Count; row++)
        if (matrix[row][col] != 0 && HasOnlyLeadingZeroes(matrix, row, col))
            return row;

    return -1;
}

bool HasOnlyLeadingZeroes(List<List<double>> matrix, int row, int col)
{
    for (int c = col - 1; c >= 0; c--)
        if (matrix[row][c] != 0)
            return false;
    
    return true;
}

void DivideRow(List<List<double>> matrix, int row, double divisor)
{
    for (int col = 0; col < matrix[row].Count; col++)
        matrix[row][col] /= divisor;
}

void AddRowToRow(List<List<double>> matrix, int sourceRow, int targetRow, double coefficient)
{
    for (int col = 0; col < matrix[targetRow].Count; col++)
        matrix[targetRow][col] += matrix[sourceRow][col] * coefficient;
}

void Debug(List<List<double>> matrix)
{
    for (int y = 0; y < matrix.Count; y++)
    {
        for (int x = 0; x < matrix[y].Count; x++)
        {
            Console.Write(matrix[y][x] + " ");
        }
        Console.WriteLine();
    }
}

List<string> GetVariables(List<string> input)
{
    List<string> variables = [];

    string v;
    foreach (var line in input)
    {
        v = line.Split(' ')[0];
        variables.Add(v);

        if (line.Contains("from"))
        {
            v = line.Split(' ')[^1];
            variables.Add(v);
        }
        if (line.Contains("between"))
        {
            v = line.Split(' ')[^1];
            variables.Add(v);
            v = line.Split(' ')[^3];
            variables.Add(v);
        }
    }

    return [.. variables.Distinct()];
}

List<List<double>> GetEquations(List<string> input, Dictionary<string, int> positions)
{
    List<List<double>> equations = [];

    foreach (var line in input)
    {
        List<double> equation = [.. Enumerable.Repeat(0d, positions.Keys.Count + 1)];

        var location = line.Split(' ')[0];
        equation[positions[location]] = 1;

        if (line.Contains("at"))
        {
            var coords = line.Split(' ')[^1];
            var x = coords.Split(',')[1];
            equation[^1] = double.Parse(x);
        }

        if (line.Contains("from"))
        {
            var coords = line.Split(' ')[2];
            var x = coords.Split(',')[1];
            equation[^1] = double.Parse(x);

            var target = line.Split(' ')[^1];
            equation[positions[target]] = -1;
        }

        if (line.Contains("between"))
        {
            var target1 = line.Split(' ')[^1];
            var target2 = line.Split(' ')[^3];
            equation[positions[target1]] = -0.5;
            equation[positions[target2]] = -0.5;
        }  

        equations.Add(equation);
    }

    return equations;
}
