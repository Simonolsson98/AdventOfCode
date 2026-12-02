using day02;

namespace day02test;

[TestClass]
public class Day02Tests
{
    [TestMethod]
    [DataRow("obbvb", 16)]
    [DataRow("roygbv", 11)]
    [DataRow("vbgyor", 30)]
    [DataRow("vvvvvv", 35)]
    public void Part1_ReturnsExpectedResult(string input, int expectedResult)
    {
        var result = Day02.Part1(input);

        Assert.AreEqual(expectedResult, result);
    }

    [TestMethod]
    [DataRow("rybryb", 32)]
    [DataRow("vrvbvg", 33)]
    [DataRow("groovyyoyo", 55)]
    [DataRow("roygbvroygbvroygbv", 103)]
    public void Part2_ReturnsExpectedResult(string input, int expectedResult)
    {
        var result = Day02.Part2(input);

        Assert.AreEqual(expectedResult, result);
    }
}
