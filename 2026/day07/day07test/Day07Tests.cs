using day07;

namespace day07test;

[TestClass]
public class Day07Tests
{
    [TestMethod]
    [DataRow("", 0)]
    public void Part1_ReturnsExpectedResult(string input, int expectedResult)
    {
        var result = Day07.Part1(input);

        Assert.AreEqual(expectedResult, result);
    }

    [TestMethod]
    [DataRow("", 0)]
    public void Part2_ReturnsExpectedResult(string input, int expectedResult)
    {
        var result = Day07.Part2(input);

        Assert.AreEqual(expectedResult, result);
    }
}
