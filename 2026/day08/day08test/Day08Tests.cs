using day08;

namespace day08test;

[TestClass]
public class Day08Tests
{
    [TestMethod]
    [DataRow("Seed: abcde\r\nPassword start: 60\r\nPassword length: 8", "dceacbed")]
    public void Part1_ReturnsExpectedResult(string input, string expectedResult)
    {
        var result = Day08.Part1(input);

        Assert.AreEqual(expectedResult, result);
    }

    [TestMethod]
    [DataRow("Seed: abcde\r\nPassword start: 60\r\nPassword length: 8", "edebcaac")]
    public void Part2_ReturnsExpectedResult(string input, string expectedResult)
    {
        var result = Day08.Part2(input);

        Assert.AreEqual(expectedResult, result);
    }
}
