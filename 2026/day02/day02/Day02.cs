using System.ComponentModel;

namespace day02;

public static class Day02
{
    private static readonly Dictionary<char, int> dic = new Dictionary<char, int>
    {
        { 'r', 0 },
        { 'o', 1 },
        { 'y', 2 },
        { 'g', 3 },
        { 'b', 4 },
        { 'v', 5 }
    };

    public static int Part1(string input)
    {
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

            var diff = Mod(nextIndex - currentIndex, 6);
            distance += diff;
            currentChar = c;
        }

        return distance;
    }

    private static int Mod(int a, int b)
    {
        return (a % b + b) % b;
    }

    public static int Part2(string input)
    {
        var chars = input.ToList();
        chars.Sort((a, b) =>
        {
            var order = new Dictionary<char, int>
            {
                { 'o', 0 },
                { 'y', 1 },
                { 'g', 2 },
                { 'b', 3 },
                { 'v', 4 },
                { 'r', 5 },
            };
            return order[b] - order[a];
        });

        Console.WriteLine(new string([.. chars]));

        var distance = chars.RemoveAll(x => x == 'r') * 6;
        var currentChar = 'r';
        foreach (char c in new[] { 'v', 'b', 'g', 'y', 'o' })
        {
            var count = chars.RemoveAll(x => x == c);
            if (count == 0) {
                continue;
            }

            // jump from currentChar to c:
            var diff = Mod(dic[c] - dic[currentChar], 6);
            distance += diff;
            currentChar = c;
            
            // all subsequent jumps after we land on char c are 6
            distance += (count - 1) * 6;
        }

        return distance;
    }
}
