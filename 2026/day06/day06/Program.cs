using System.Diagnostics;
using day06;

var inputPath = Path.GetFullPath(
    Path.Combine(
        AppContext.BaseDirectory,
        "..", "..", "..", "..", "..",
        "input",
        "day06_input.txt"
    )
);

if (!File.Exists(inputPath))
{
    Console.WriteLine("Input file not found: " + inputPath);
    return;
}

var input = File.ReadAllText(inputPath);

var start = Stopwatch.StartNew();
var part1 = Day06.Part1(input);
start.Stop();

Console.WriteLine($"Day 06 Solution (Part 1): {part1}");
Console.WriteLine($"Part 1 execution time: {FormatElapsed(start.Elapsed)}");

start.Restart();
var part2 = Day06.Part2(input, 2026);
start.Stop();

Console.WriteLine($"Day 06 Solution (Part 2): {part2}");
Console.WriteLine($"Part 2 execution time: {FormatElapsed(start.Elapsed)}");

static string FormatElapsed(TimeSpan elapsed) => elapsed.TotalSeconds >= 1
    ? $"{elapsed.TotalSeconds:F2}s"
    : elapsed.TotalMilliseconds >= 1
        ? $"{elapsed.TotalMilliseconds:F2}ms"
        : $"{elapsed.TotalMicroseconds:F2}µs";
