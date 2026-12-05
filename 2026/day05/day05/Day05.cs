using System.Diagnostics;

namespace day05;

public static class Day05
{
    public static int Part1(string input) => 
        ClickButtons(input, maxRounds: 3, maxValue: int.MaxValue);

    public static int Part2(string input) => 
        ClickButtons(input, maxRounds: int.MaxValue, maxValue: 9999);

    private static int ClickButtons(string input, int maxRounds, int maxValue)
    {
        var operations = input.Split(' ');
        var currentResults = new HashSet<int>() { 0 };
        HashSet<int> previousResults;
        var round = 0;
        do
        {
            previousResults = [.. currentResults];
            foreach (var result in currentResults)
            {
                var newResults = new HashSet<int>();
                foreach (var operation in operations)
                {
                    if (Apply(operation, result) is int newResult && newResult <= maxValue)
                    {
                        newResults.Add(newResult);
                    }
                }

                currentResults = [.. currentResults, .. newResults];
            }
        }
        while (++round < maxRounds && !currentResults.SetEquals(previousResults));

        return currentResults.Sum();
    }

    private static int? Apply(string operation, int result)
    {
        if (operation.Length == 3)
        {
            // [A]
            var newNum = operation[1..^1];
            return result == 0 ? int.Parse(newNum) : int.Parse(result.ToString() + newNum);
        }

        if (operation.Length == 4)
        {
            // [*A] or [/A]
            var num = int.Parse(operation[2..^1]);
            return operation[1] switch
            {
                '*' => result * num,
                '/' => result / num,
                _ => null,
            };
        }

        if (operation.Length == 6)
        {
            if (operation == "[bksp]")
            {
                return result != 0 && result.ToString().Length > 1 ? int.Parse(result.ToString()[..^1]) : null;
            }

            // [1->9]
            return int.Parse(result.ToString().Replace(operation[1], operation[4]));
        }

        // [oct]
        string octal = "";
        var value = result;
        while (value != 0)
        {
            octal = value % 8 + octal;
            value /= 8;
        }

        return int.TryParse(octal, out var octalValue) ? octalValue : null;
    }
}
