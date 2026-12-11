namespace day11;

public static class Day11
{
    private static long accumulator = 2026;
    
    public static long Part1(string input)
    {
        long accumulator = 2026;
        foreach (var operation in input.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries))
        {
            if (operation.Contains("if"))
            {
                var condition = operation.Split("if ")[1].Trim();
                switch (condition.Split(" ")[1])
                {
                    case "<":
                        if (accumulator < long.Parse(condition.Split(" ")[2]))
                        {
                            var operationToPerform = operation.Split("if")[0].Trim();
                            accumulator = PerformOperation(accumulator, operationToPerform);
                        }
                        break;
                    case ">":
                        if (accumulator > long.Parse(condition.Split(" ")[2]))
                        {
                            var operationToPerform = operation.Split("if")[0].Trim();
                            accumulator = PerformOperation(accumulator, operationToPerform);
                        }
                        break;
                    default:
                        break;
                }
            } else
            {
                accumulator = PerformOperation(accumulator, operation);
            }
        }

        return accumulator;
    }

    private static long PerformOperation(long accumulator, string operationToPerform)
    {
        var parts = operationToPerform.Split(" = ")[1];
        switch (parts.Split(" ")[1])
        {
            case "+":
                accumulator += long.Parse(parts.Split(" ")[2]);
                break;
            case "-":
                accumulator = long.Parse(parts.Split(" ")[0]) - accumulator;
                break;
            default:
                break;
        }


        return accumulator;
    }

    public static long Part2(string input)
    {
        return 0;
    }
}
