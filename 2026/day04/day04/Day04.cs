namespace day04;

public static class Day04
{
    public static int Part1(string input)
    {
        int total = 0;
        int jump = 0;
        foreach (var barcode in input.Split(Environment.NewLine))
        {
            var length = barcode.Length;
            jump = length;
            int? bestSoFar = null;
            var dictOfChars = new Dictionary<int, char>() { };

            while (jump > 1)
            {
                var breakOuter = false;
                for (int i = 0; i < jump; i++)
                {
                    for (int j = i; j < length; j += jump)
                    {
                        if (dictOfChars.TryGetValue(i, out var value) && !value.Equals(barcode[j]) && barcode[j] != '?' && value != '?')
                        {
                            jump--;

                            // Not a match, break out of the loop
                            dictOfChars.Clear();
                            breakOuter = true;
                            break;
                        }
                        else
                        {
                            if (dictOfChars.TryGetValue(i, out var replacableVal) && replacableVal == '?')
                            {
                                replacableVal = barcode[j];
                                dictOfChars[i] = replacableVal;
                            }
                            else
                            {
                                // new character, add to dictionary
                                dictOfChars.TryAdd(i, barcode[j]);
                            }
                        }
                    }

                    if (breakOuter)
                    {
                        break;
                    }
                }

                //foreach (var kvp in dictOfChars)
                //{
                //    Debug.WriteLine($"Key: {kvp.Key}, Value: {kvp.Value}");
                //}

                if (dictOfChars.Count == 0)
                {
                    continue;
                }

                // check remainders
                for (int j = length - (length % jump); j < length; j++)
                {
                    var currentRem = barcode[j];
                    var compareTo = barcode[j % jump];
                    if (!(currentRem == '?' || compareTo == '?' || (currentRem == compareTo)))
                    {
                        jump--;
                        break;
                    }
                }

                //here we are ok I think
                //Debug.WriteLine($"length: {length}, jump: {jump}");
                bestSoFar = jump;

                jump--;
                dictOfChars.Clear();
                continue;
            }

            // Here length is 1, so we cannot get a substring
            //Debug.WriteLine("length: 1");
            if (barcode.Where(x => x != '?').ToList().Distinct().Count() == 1 || barcode.All(x => x == '?'))
            {
                bestSoFar = 1;
            }

            if (bestSoFar.HasValue)
            {
                total += bestSoFar ?? 0;
            }
        }

        return total;
    }

    public static int Part2(string input)
    {
        return 0;
    }
}
