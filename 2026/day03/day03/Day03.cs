namespace day03;

public static class Day03
{
    public static int Part1(char[][] input)
    {
        var count = 0;
        for (int i = 0; i < input.Length; i++)
        {
            char[] row = input[i];
            for (int j = 0; j < row.Length; j++)
            {
                char cell = row[j];
                if (cell == '.')
                {
                    continue;
                }

                for (int j2 = j + 1; j2 < row.Length; j2++)
                {
                    char cell2 = row[j2];
                    if (cell2 == '.')
                    {
                        continue;
                    }

                    var squareLength = j2 - j;
                    if (i + squareLength >= input.Length)
                    {
                        break;
                    }
                    if (input[i + squareLength][j] == '#' && input[i + squareLength][j2] == '#')
                    {
                        count++;
                        continue;
                    }
                }
            }
        }

        return count;
    }

    public static int Part2(char[][] input)
    {
        var count = 0;
        List<Tuple<int, int>> earlierTrees = new List<Tuple<int, int>>();

        for (int i = 0; i < input.Length; i++)
        {
            char[] row = input[i];
            for (int j = 0; j < row.Length; j++)
            {
                char cell = row[j];
                if (cell == '#')
                {
                    earlierTrees.Add(Tuple.Create(i, j));
                }
            }
        }

        foreach (var tree in earlierTrees)
        {
            foreach (var tree2 in earlierTrees)
            {
                if (tree == tree2)
                {
                    continue;
                }
                int i1, i2, j1, j2;
                i1 = tree.Item1; j1 = tree.Item2; i2 = tree2.Item1; j2 = tree2.Item2;

                var xdiff = i2 - i1;
                var ydiff = j2 - j1;

                // rotate the edge vector (xdiff, ydiff) by 90 degrees to get the other two corners
                int i3 = i1 + ydiff, j3 = j1 - xdiff;
                int i4 = i2 + ydiff, j4 = j2 - xdiff;

                if (i3 < 0 || i3 >= input.Length || i4 < 0 || i4 >= input.Length ||
                    j3 < 0 || j3 >= input[i3].Length || j4 < 0 || j4 >= input[i4].Length)
                {
                    continue;
                }

                if (input[i3][j3] == '#' && input[i4][j4] == '#')
                {
                    count++;
                }
            }
        }

        // each square is found once per directed edge (4 times)
        return count / 4;
    }
}
