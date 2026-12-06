using day06;

namespace day06test;

[TestClass]
public class Day06Tests
{
    [TestMethod]
    [DataRow("7-8\n6-9,8\n1-4,6\n5-7,6,2\n9-2,4\n3-1\n8-3", 6)]
    public void Part1_ReturnsExpectedResult(string input, int expectedResult)
    {
        var result = Day06.Part1(input);

        Assert.AreEqual(expectedResult, result);
    }

    [TestMethod]
    [DataRow("", 0)]
    public void Part2_ReturnsExpectedResult(string input, int expectedResult)
    {
        var result = Day06.Part2(input);

        Assert.AreEqual(expectedResult, result);
    }
}
