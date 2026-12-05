using System.Diagnostics;

namespace day05;

public static class Day05
{
    public static int Part1(string input)
    {
        var currentResults = new HashSet<int>() { 0 };
        for (int i = 0; i < 3; i++)
        {
            foreach (var result in currentResults)
            {
                var newResults = new HashSet<int>();
                foreach (var operation in input.Split(' '))
                {
                    if (operation.Length == 3)
                    {
                        // [A]
                        var newNum = operation[1..^1].ToString();
                        newResults.Add(result == 0 ? int.Parse(newNum) : int.Parse(result.ToString() + newNum));
                    }
                    else if (operation.Length == 4)
                    {
                        // [*A] or [/A]
                        if (operation[1] == '*')
                        {
                            // [*A]
                            var mulNum = operation[2..^1].ToString();
                            newResults.Add(result * int.Parse(mulNum));
                        }
                        else if (operation[1] == '/')
                        {
                            // [/A]
                            var divNum = operation[2..^1].ToString();
                            newResults.Add(result / int.Parse(divNum));
                        }
                    }
                    else if (operation.Length == 6)
                    {
                        // [bksp] or [1->9]
                        if (operation == "[bksp]")
                        {
                            // [bksp]
                            if (result != 0 && result.ToString().Length > 1)
                            {
                                newResults.Add(int.Parse(result.ToString()[..^1]));
                            }
                        }
                        else
                        {
                            // [1->9]
                            newResults.Add(int.Parse(result.ToString().Replace(operation[1].ToString(), operation[4].ToString())));
                        }
                    }
                    else
                    {
                        // [oct]
                        string octal = "";
                        var value = result;
                        while (value != 0)
                        {
                            octal = value % 8 + octal;
                            value /= 8;
                        }

                        newResults.Add(int.TryParse(octal, out var octalValue) ? octalValue : 0);
                    }
                }

                currentResults = [.. currentResults, .. newResults];
            }
        }

        return currentResults.Sum();
    }

    public static int Part2(string input)
    {
        return 0;
    }
}
