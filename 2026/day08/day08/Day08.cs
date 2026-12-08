namespace day08;

public static class Day08
{
    public static string Part1(string input)
    {
        var seed = input.Split("\r\n")[0].Split(": ")[1];
        var passwordStart = int.Parse(input.Split("\r\n")[1].Split(": ")[1]);
        var passwordLength = int.Parse(input.Split("\r\n")[2].Split(": ")[1]);

        int i = 0;
        while (seed.Length < passwordStart + passwordLength)
        {
            var appendToSeed = seed.Substring(i, i + 1);
            appendToSeed = new string([.. appendToSeed.Reverse()]);
            seed += appendToSeed;
            i++;
        }
        return seed.Substring(passwordStart - 1, passwordLength);
    }

    public static string Part2(string input)
    {
        var seed = input.Split("\r\n")[0].Split(": ")[1];
        var passwordStart = long.Parse(input.Split("\r\n")[1].Split(": ")[1]) + 100_000_000_000_000;
        var passwordLength = int.Parse(input.Split("\r\n")[2].Split(": ")[1]);

        var builtPassword = "";
        for (long i = passwordStart-1; i < passwordStart-1 + passwordLength; i++)
        {
            builtPassword += CharAt(seed, i);
        }
        return builtPassword;
    }

    static char CharAt(string seed, long p)
    {
        long L0 = seed.Length;
        while (p >= L0)
        {
            long m = p - L0;
            long k = (long)((Math.Sqrt(8.0 * m + 1) - 1) / 2);
            long j = m - k * (k + 1) / 2;
            p = 2 * k - j;
        }
        return seed[(int)p];
    }
}
