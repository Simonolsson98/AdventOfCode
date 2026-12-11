using day10;

namespace day10test;

[TestClass]
public class Day10Tests
{
    private const string input = "###################\r\n#@#...#@....#@....#\r\n#.#.#.#.###.#.#####\r\n#...#.#.#.#.#.#...#\r\n#.#####.#.#.#.#.#.#\r\n#....S#...#S#...#S#\r\n###################\r\n\r\n#########################\r\n#@..#.#@....#@..#.#@....#\r\n#.###.#.#####.#.#.#####.#\r\n#.....#.#...#.#.#.#.#...#\r\n#####.#.#.###.###.#.#.###\r\n#....S#....S#....S#....S#\r\n#########################\r\n\r\n#########################\r\n#@..#...#@....#.#@......#\r\n#.#.#.#.#.#####.#.#.#####\r\n#.#...#.#.#.....#.#.....#\r\n#.#######.#.###.#.#####.#\r\n#...#...#.#...#.#.#...#.#\r\n#.#.#.###.###.#.#.###.#.#\r\n#.#....S#.....#S#...#..S#\r\n#########################";
    [TestMethod]
    [DataRow(input, 48384)]
    public void Part1_ReturnsExpectedResult(string input, int expectedResult)
    {
        var result = Day10.Part1(input);
        Assert.AreEqual(expectedResult, result);
    }

    [TestMethod]
    [DataRow(input, 11424)]
    public void Part2_ReturnsExpectedResult(string input, int expectedResult)
    {
        var result = Day10.Part2(input);

        Assert.AreEqual(expectedResult, result);
    }
}
