namespace day02test;

public static class Day02
{
    public static int Part1(string input)
    {
        var dic = new Dictionary<char, int>
        {
            { 'r', 0 },
            { 'o', 1 },
            { 'y', 2 },
            { 'g', 3 },
            { 'b', 4 },
            { 'v', 5 }
        };

        var currentChar = 'r';

        var distance = 0;
        foreach (var c in input)
        {
            if (c == currentChar)
            {
                distance += 6;
                continue;
                
            }
            var currentIndex = dic[currentChar];
            var nextIndex = dic[c];

            var diff = mod(nextIndex - currentIndex, 6);
            distance += diff;
            currentChar = c;
        }

        return distance;
    }

    public static int Part2(string input)
    {
        return 0;
    }

    private static int mod(int a, int b)
    {
        return (a % b + b) % b;
    }
}
