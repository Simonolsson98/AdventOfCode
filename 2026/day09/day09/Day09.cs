using System.Drawing;
using System.Runtime.ExceptionServices;

namespace day09;

public static class Day09
{
    public static long Part1(string input)
    {
        char[][] grid = new char[input.Split("\r\n").Length][];
        bool gridChanged = true;
        while (gridChanged)
        {
            gridChanged = false;
            for (int i = 0; i < input.Split("\r\n").Length; i++)
            {
                if (grid[i] == null || (i + 1 < input.Split("\r\n").Length && grid[i + 1] == null))
                {
                    grid[i] = input.Split("\r\n")[i].ToCharArray();
                    // needs next row to handle down neighbours in same loop iter
                    if (i + 1 < input.Split("\r\n").Length)
                    {
                        grid[i + 1] = input.Split("\r\n")[i + 1].ToCharArray();
                    }
                }
                for (int j = 0; j < input.Split("\r\n")[0].Length; j++)
                {
                    if (grid[i][j] != '.')
                    {
                        continue;
                    }

                    DetermineIncompatibleNeighbors(
                        input,
                        grid,
                        i,
                        j,
                        out char downNeighbor,
                        out char upNeighbor,
                        out char leftNeighbor,
                        out char rightNeighbor);

                    var forcingNeighbors = new List<char> { upNeighbor, downNeighbor, leftNeighbor, rightNeighbor }.Where(c => c != '#' && c != '.').ToList();
                    if (forcingNeighbors.Count > 2)
                    {
                        continue;
                    }
                    var optionalNeighbors = new List<char> { upNeighbor, downNeighbor, leftNeighbor, rightNeighbor }
                        .Where(c => c == '.').ToList();
                    var validNeighbors = new List<char> { upNeighbor, downNeighbor, leftNeighbor, rightNeighbor }
                        .Where(c => c != '#').ToList();

                    if (forcingNeighbors.Count == 2)
                    {
                        if (downNeighbor == '.')
                        {
                            downNeighbor = '#';
                        }
                        if (upNeighbor == '.')
                        {
                            upNeighbor = '#';
                        }
                        if (leftNeighbor == '.')
                        {
                            leftNeighbor = '#';
                        }
                        if (rightNeighbor == '.')
                        {
                            rightNeighbor = '#';
                        }
                    }
                    // If there is only one forcing neighbor, and there are multiple (or none) optional neighbors, we cannot determine which direction to go
                    if (forcingNeighbors.Count == 1 && (optionalNeighbors.Count > 1 || optionalNeighbors.Count == 0))
                    {
                        continue;
                    }

                    if (optionalNeighbors.Count > 2)
                    {
                        continue;
                    }

                    gridChanged = true;
                    if (upNeighbor != '#')
                    {
                        if (downNeighbor != '#')
                        {
                            grid[i][j] = '|';
                            continue;
                        }
                        if (leftNeighbor != '#')
                        {
                            grid[i][j] = 'J';
                            continue;
                        }
                        if (rightNeighbor != '#')
                        {
                            grid[i][j] = 'L';
                            continue;
                        }
                    }
                    else if (downNeighbor != '#')
                    {
                        if (leftNeighbor != '#')
                        {
                            grid[i][j] = '7';
                            continue;
                        }
                        if (rightNeighbor != '#')
                        {
                            grid[i][j] = 'F';
                            continue;
                        }
                    }
                    else if (leftNeighbor != '#')
                    {
                        if (rightNeighbor != '#')
                        {
                            grid[i][j] = '-';
                            continue;
                        }
                    }
                    else if (rightNeighbor != '#')
                    {
                        if (leftNeighbor != '#')
                        {
                            grid[i][j] = '-';
                            continue;
                        }
                    }
                }
            }
        }

        var printCost = new Dictionary<char, int>()
        {
            { '|', 2 },
            { '-', 3 },
            { 'F', 5 },
            { '7', 7 },
            { 'L', 11 },
            { 'J', 13 },
        };

        long totalCost = 0;
        for (int i = 0; i < input.Split("\r\n").Length; i++)
        {
            for (int j = 0; j < input.Split("\r\n")[0].Length; j++)
            {
                var currentChar = grid[i][j];
                if (printCost.ContainsKey(grid[i][j]))
                {
                    totalCost += ((1000 * j) + i + 1) * printCost[currentChar];
                }
            }
        }

        return totalCost;
    }

    private static void DetermineIncompatibleNeighbors(string input, char[][] grid, int i, int j, out char downNeighbor, out char upNeighbor, out char leftNeighbor, out char rightNeighbor)
    {
        downNeighbor = '#';
        if (i < input.Split("\r\n").Length - 1)
        {
            downNeighbor = grid[i + 1][j];
            if (downNeighbor == '-' || downNeighbor == '7' || downNeighbor == 'F') //incompatible as down neighbor
            {
                downNeighbor = '#';
            }
        }
        upNeighbor = '#';
        if (i > 0)
        {
            upNeighbor = grid[i - 1][j];
            if (upNeighbor == '-' || upNeighbor == 'L' || upNeighbor == 'J') //incompatible as up neighbor
            {
                upNeighbor = '#';
            }
        }

        leftNeighbor = '#';
        if (j > 0)
        {
            leftNeighbor = grid[i][j - 1];
            if (leftNeighbor == '|' || leftNeighbor == 'J' || leftNeighbor == '7') //incompatible as left neighbor
            {
                leftNeighbor = '#';
            }
        }

        rightNeighbor = '#';
        if (j < input.Split("\r\n")[0].Length - 1)
        {
            rightNeighbor = grid[i][j + 1];
            if (rightNeighbor == '|' || rightNeighbor == 'L' || rightNeighbor == 'F') //incompatible as right neighbor
            {
                rightNeighbor = '#';
            }
        }
    }

    public static int Part2(string input)
    {
        return 0;
    }
}
