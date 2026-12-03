using day04;

namespace day04test;

[TestClass]
public class Day04Tests
{
    [TestMethod]
    [DataRow("", 0)]
    public void Part1_ReturnsExpectedResult(string input, int expectedResult)
    {
        var result = Day04.Part1(input);

        Assert.AreEqual(expectedResult, result);
    }

    [TestMethod]
    [DataRow("", 0)]
    public void Part2_ReturnsExpectedResult(string input, int expectedResult)
    {
        var result = Day04.Part2(input);

        Assert.AreEqual(expectedResult, result);
    }
}
