using System.Diagnostics;

namespace day10;

public static class Day10
{
    private static readonly List<Tuple<int, int>> startingPositions = [];
    private static readonly List<Tuple<int, int>> endingPositions = [];
    private static int minSteps = int.MaxValue;
    private static readonly List<int> minimalDistPerRobot = [];

    public static long Part1(string input)
    {
        var regions = input.Split(Environment.NewLine + Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

        long totalInstructions = 1;
        foreach (var region in regions)
        {
            SolveRegion(region);
            totalInstructions *= minimalDistPerRobot.Sum();
        }

        return totalInstructions;
    }

    private static void SolveRegion(string region)
    {
        startingPositions.Clear();
        endingPositions.Clear();
        minimalDistPerRobot.Clear();

        var lines = region.Split("\n", StringSplitOptions.RemoveEmptyEntries);
        FindStartingAndEndingPositions(lines);

        foreach (var startingPos in startingPositions)
        {
            DFS(lines, startingPos, [], 0);
            minimalDistPerRobot.Add(minSteps);
            minSteps = int.MaxValue;
        }
    }

    private static void FindStartingAndEndingPositions(string[] lines)
    {
        for (int x = 0; x < lines.Length; x++)
        {
            for (int y = 0; y < lines[x].Length; y++)
            {
                if (lines[x][y] == '@')
                {
                    startingPositions.Add(new Tuple<int, int>(x, y));
                    Debug.WriteLine($"Found starting pos at ({x}, {y})");
                }
                else if (lines[x][y] == 'S')
                {
                    endingPositions.Add(new Tuple<int, int>(x, y));
                    Debug.WriteLine($"Found ending pos at ({x}, {y})");
                }
            }
        }
    }

    private static void DFS(string[] lines, Tuple<int, int> currentPos, HashSet<Tuple<int, int>> visited, int steps)
    {
        var x = currentPos.Item1;
        var y = currentPos.Item2;
        if (lines[x][y] == 'S')
        {
            if (steps < minSteps)
            {
                minSteps = steps;
            }
            return;
        }

        var neighbors = new List<Tuple<int, int>>();
        FindValidNeighbors(lines, x, y, neighbors);
        foreach (var neighbor in neighbors)
        {
            if (visited.Add(neighbor))
            {
                DFS(lines, neighbor, visited, steps + 1);
                visited.Remove(neighbor);

            }
        }
    }

    private static void FindValidNeighbors(string[] lines, int x, int y, List<Tuple<int, int>> neighbors)
    {
        if (x > 0 && lines[x - 1][y] != '#')
        {
            neighbors.Add(new Tuple<int, int>(x - 1, y));
        }
        if (x < lines.Length - 1 && lines[x + 1][y] != '#')
        {
            neighbors.Add(new Tuple<int, int>(x + 1, y));
        }
        if (y > 0 && lines[x][y - 1] != '#')
        {
            neighbors.Add(new Tuple<int, int>(x, y - 1));
        }
        if (y < lines[x].Length - 1 && lines[x][y + 1] != '#')
        {
            neighbors.Add(new Tuple<int, int>(x, y + 1));
        }
    }

    private static List<Tuple<int, int>> currentPositions = new List<Tuple<int, int>>();

    public static long Part2(string input)
    {
        var regions = input.Split(Environment.NewLine + Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

        long totalInstructions = 1;
        foreach (var region in regions)
        {
            SolveRegion2(region);
            totalInstructions *= minimalDistPerRobot.Sum();
        }

        return totalInstructions;
    }

    private static void SolveRegion2(string region)
    {
        startingPositions.Clear();
        endingPositions.Clear();
        minimalDistPerRobot.Clear();

        var lines = region.Split("\n", StringSplitOptions.RemoveEmptyEntries);
        FindStartingAndEndingPositions(lines);

        currentPositions = [.. startingPositions];
        var minSteps = BFS(lines, currentPositions);
        minimalDistPerRobot.Add(minSteps);
    }

    private static int BFS(string[] lines, List<Tuple<int, int>> startPositions)
    {
        static string Key(IEnumerable<Tuple<int, int>> positions) =>
            string.Join(";", positions.Select(p => $"{p.Item1},{p.Item2}").Order());

        var moves = new Dictionary<char, (int dx, int dy)>
        {
            ['N'] = (-1, 0),
            ['S'] = (1, 0),
            ['W'] = (0, -1),
            ['E'] = (0, 1)
        };

        var queue = new Queue<(List<Tuple<int, int>> positions, int steps)>();
        var visited = new HashSet<string> { Key(startPositions) };
        queue.Enqueue((startPositions, 0));

        while (queue.Count > 0)
        {
            var (positions, steps) = queue.Dequeue();

            // all positions are at the ending positions
            if (positions.All(pos => lines[pos.Item1][pos.Item2] == 'S'))
            {
                return steps;
            }

            foreach (var (dx, dy) in moves.Values)
            {
                var next = new List<Tuple<int, int>>(positions.Count);
                var anyMoved = false;

                foreach (var pos in positions)
                {
                    var x = pos.Item1 + dx;
                    var y = pos.Item2 + dy;
                    Tuple<int, int> posThatGotMoved;
                    if (x < 0 || x >= lines.Length || y < 0 || y >= lines[x].Length || lines[x][y] == '#')
                    {
                        // blocked: this position stays put
                        next.Add(pos);
                    }
                    else
                    {
                        next.Add(new Tuple<int, int>(x, y));
                        posThatGotMoved = new Tuple<int, int>(x, y);
                        anyMoved = true;
                    }
                }

                if (anyMoved && visited.Add(Key(next)))
                {
                    queue.Enqueue((next, steps + 1));
                }
                else
                {
                    // reached a dead end, so skip any moves that have less than the current minimum steps
                    queue = new Queue<(List<Tuple<int, int>> positions, int steps)>(queue.Where(q => q.steps >= steps));
                }
            }
        }

        return -1;
    }
}
