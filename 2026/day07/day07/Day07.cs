namespace day07;

public static class Day07
{
    public static Tuple<int, int> Part1(string input)
    {
        var originalOps = new Dictionary<string, string>();
        foreach (var line in input.Split(Environment.NewLine))
        {
            var lineSplit = line.Split(' ');
            originalOps.TryAdd(lineSplit[0], string.Join(' ', lineSplit[1..]));
        }

        var result = ResolveRelevantOps(originalOps["SHOVEL"], originalOps);
        var resultSplit = result.Split(',');

        return Tuple.Create(int.Parse(resultSplit[0]), int.Parse(resultSplit[1]));
    }

    private static string ResolveRelevantOps(string letter, Dictionary<string, string> originalOps)
    {
        var opSplit = letter.Split(' ');
        if (opSplit[1] == "between")
        {
            var firstValues = ResolveRelevantOps(originalOps[opSplit[2]], originalOps).Split(',');
            var secondValues = ResolveRelevantOps(originalOps[opSplit[4]], originalOps).Split(',');
            var x = (int.Parse(firstValues[0]) + int.Parse(secondValues[0])) / 2;
            var y = (int.Parse(firstValues[1]) + int.Parse(secondValues[1])) / 2;
            return x + "," + y;
        }
        else if (opSplit[1] == "at")
        {
            return opSplit[2];
        }
        else // +-coord,+-coord FROM X
        {
            var coords = opSplit[1];
            var xCoord = int.Parse(coords.Split(',')[0]);
            var yCoord = int.Parse(coords.Split(',')[1]);
            var unknownValue = ResolveRelevantOps(originalOps[opSplit[3]], originalOps).Split(',');
            var calculatedX = int.Parse(unknownValue[0]) + xCoord;
            var calculatedY = int.Parse(unknownValue[1]) + yCoord;
            return calculatedX + "," + calculatedY;
        }
    }

    public static int Part2(string input)
    {
        return 0;
    }
}
