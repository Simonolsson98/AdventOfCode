using Microsoft.VisualStudio.TestTools.UnitTesting;
using Day01;

namespace Day01Tests;

[TestClass]
public class Day1Tests
{
    [TestMethod]
    public void Part1_ReturnsExpectedResult()
    {
        var input = "";

        var result = Day1.Part1(input);

        Assert.AreEqual(0L, result);
    }

    [TestMethod]
    public void Part2_ReturnsExpectedResult()
    {
        var input = "";

        var result = Day1.Part2(input);

        Assert.AreEqual(0L, result);
    }
}
