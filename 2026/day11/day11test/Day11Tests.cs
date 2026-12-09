using day11;

namespace day11test;

[TestClass]
public class Day11Tests
{
    [TestMethod]
    [DataRow("", 0)]
    public void Part1_ReturnsExpectedResult(string input, int expectedResult)
    {
        var result = Day11.Part1(input);

        Assert.AreEqual(expectedResult, result);
    }

    [TestMethod]
    [DataRow("", 0)]
    public void Part2_ReturnsExpectedResult(string input, int expectedResult)
    {
        var result = Day11.Part2(input);

        Assert.AreEqual(expectedResult, result);
    }
}
