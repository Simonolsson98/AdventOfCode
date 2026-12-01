namespace day01test;

public static class Day01
{
    public static long Part1(List<int> input)
    {
        var most = new Tuple<int, int>(0, 0);
        var secondMost = new Tuple<int, int>(0, 0);
        var thirdMost = new Tuple<int, int>(0, 0);

        var currentDict = new Dictionary<int, int>();
        foreach (var number in input)
        {   
            if (!currentDict.TryGetValue(number, out int value))
            {
                value = 0;

                currentDict[number] = value;
            }
            currentDict[number] = ++value;

            if (value > most.Item2)
            {
                most = new Tuple<int, int>(number, value);
            } else if (value > secondMost.Item2)
            {
                secondMost = new Tuple<int, int>(number, value);
            } else if (value > thirdMost.Item2)
            {
                thirdMost = new Tuple<int, int>(number, value);
            }
        }

        return most.Item1 * secondMost.Item1 * thirdMost.Item1;
    }

    public static long Part2(List<int> input)
    {
        var first =  new Tuple<int, int>(0, int.MaxValue);
        var second = new Tuple<int, int>(0, int.MaxValue);
        var third = new Tuple<int, int>(0, int.MaxValue);

        var currentDict = new Dictionary<int, int>();
        foreach (var number in input)
        {   
            if (!currentDict.TryGetValue(number, out int value))
            {
                value = 0;

                currentDict[number] = value;
            }
            currentDict[number] = ++value;
        }

        var sortedByValue = currentDict.OrderBy(v => v.Value).ToList();
        return sortedByValue[0].Key * sortedByValue[1].Key * sortedByValue[2].Key;
    }
}
