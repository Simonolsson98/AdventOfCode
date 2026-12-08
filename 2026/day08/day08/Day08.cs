namespace day08;

public static class Day08
{
    public static string Part1(string input)
    {
        var seed = input.Split("\r\n")[0].Split(": ")[1];
        var passwordStart = int.Parse(input.Split("\r\n")[1].Split(": ")[1]);
        var passwordLength = int.Parse(input.Split("\r\n")[2].Split(": ")[1]);

        int i = 0;
        while(seed.Length < passwordStart + passwordLength)
        {
            var appendToSeed = seed.Substring(i, i + 1);
            appendToSeed = new string([.. appendToSeed.Reverse()]);
            seed += appendToSeed;
            i++;
        }
        return seed.Substring(passwordStart-1, passwordLength);
    }

    public static string Part2(string input)
    {
        return "";
    }
}
