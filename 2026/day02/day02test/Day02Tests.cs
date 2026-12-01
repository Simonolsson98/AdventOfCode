using Microsoft.VisualStudio.TestTools.UnitTesting;
using day02test;

namespace day02testTests;

[TestClass]
public class Day02Tests
{
    [TestMethod]
    public void Part1_ReturnsExpectedResult()
    {
        var input = "";

        var result = Day02.Part1(input);

        Assert.AreEqual(0L, result);
    }

    [TestMethod]
    public void Part2_ReturnsExpectedResult()
    {
        var input = "";

        var result = Day02.Part2(input);

        Assert.AreEqual(0L, result);
    }
}
