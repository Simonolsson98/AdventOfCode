using System.Diagnostics;
using day03;

var inputPath = Path.GetFullPath(
    Path.Combine(
        AppContext.BaseDirectory,
        "..", "..", "..", "..", "..",
        "input",
        "day03_input.txt"
    )
);

if (!File.Exists(inputPath))
{
    Console.WriteLine("Input file not found: " + inputPath);
    return;
}

var input = File.ReadAllLines(inputPath);
var twoDArray = input.Select(line => line.ToCharArray()).ToArray();

var start = Stopwatch.StartNew();
var part1 = Day03.Part1(twoDArray);
start.Stop();

Console.WriteLine($"Day 03 Solution (Part 1): {part1}");
Console.WriteLine($"Part 1 execution time: {start.Elapsed.TotalMicroseconds:F2}µs");

start.Restart();
var part2 = Day03.Part2(twoDArray);
start.Stop();

Console.WriteLine($"Day 03 Solution (Part 2): {part2}");
Console.WriteLine($"Part 2 execution time: {start.Elapsed.TotalMicroseconds:F2}µs");
