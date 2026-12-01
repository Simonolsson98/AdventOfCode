using System.Diagnostics;
using day01test;

var inputPath = Path.GetFullPath(
    Path.Combine(
        AppContext.BaseDirectory,
        "..", "..", "..", "..", "..",
        "input",
        "day01_input.txt"
    )
);

if (!File.Exists(inputPath))
{
    Console.WriteLine("Input file not found: " + inputPath);
    return;
}

var input = File.ReadAllText(inputPath)
    .Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries)
    .Select(int.Parse)
    .ToList();

var start = Stopwatch.StartNew();
var part1 = Day01.Part1(input);
start.Stop();

Console.WriteLine($"Day 01 Solution (Part 1): {part1}");
Console.WriteLine($"Part 1 execution time: {start.Elapsed.TotalMicroseconds:F2}µs");

start.Restart();
var part2 = Day01.Part2(input);
start.Stop();

Console.WriteLine($"Day 01 Solution (Part 2): {part2}");
Console.WriteLine($"Part 2 execution time: {start.Elapsed.TotalMicroseconds:F2}µs");
