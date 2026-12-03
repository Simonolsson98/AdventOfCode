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
                    if(input[i + squareLength][j] == '#' && input[i + squareLength][j2] == '#')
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
        return 0;
    }
}
