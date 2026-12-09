using day12;

namespace day12test;

[TestClass]
public class Day12Tests
{
    [TestMethod]
    [DataRow("", 0)]
    public void Part1_ReturnsExpectedResult(string input, int expectedResult)
    {
        var result = Day12.Part1(input);

        Assert.AreEqual(expectedResult, result);
    }

    [TestMethod]
    [DataRow("", 0)]
    public void Part2_ReturnsExpectedResult(string input, int expectedResult)
    {
        var result = Day12.Part2(input);

        Assert.AreEqual(expectedResult, result);
    }
}
