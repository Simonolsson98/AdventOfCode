using day10;

namespace day10test;

[TestClass]
public class Day10Tests
{
    [TestMethod]
    [DataRow("", 0)]
    public void Part1_ReturnsExpectedResult(string input, int expectedResult)
    {
        var result = Day10.Part1(input);

        Assert.AreEqual(expectedResult, result);
    }

    [TestMethod]
    [DataRow("", 0)]
    public void Part2_ReturnsExpectedResult(string input, int expectedResult)
    {
        var result = Day10.Part2(input);

        Assert.AreEqual(expectedResult, result);
    }
}
