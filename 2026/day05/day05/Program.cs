using System.Diagnostics;
using day05;

var inputPath = Path.GetFullPath(
    Path.Combine(
        AppContext.BaseDirectory,
        "..", "..", "..", "..", "..",
        "input",
        "day05_input.txt"
    )
);

if (!File.Exists(inputPath))
{
    Console.WriteLine("Input file not found: " + inputPath);
    return;
}

var input = File.ReadAllText(inputPath);

var start = Stopwatch.StartNew();
var part1 = Day05.Part1(input);
start.Stop();

Console.WriteLine($"Day 05 Solution (Part 1): {part1}");
Console.WriteLine($"Part 1 execution time: {start.Elapsed.TotalMicroseconds:F2}µs");

start.Restart();
var part2 = Day05.Part2(input);
start.Stop();

Console.WriteLine($"Day 05 Solution (Part 2): {part2}");
Console.WriteLine($"Part 2 execution time: {start.Elapsed.TotalMicroseconds:F2}µs");
