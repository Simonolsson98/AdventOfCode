using Microsoft.VisualStudio.TestTools.UnitTesting;
using day01test;

namespace day01testTests;

[TestClass]
public class Day01Tests
{
    [TestMethod]
    [DataRow(new int[] { 57, 57, 55, 57, 76, 78, 57, 45, 43, 78, 43, 76, 43, 78, 57, 45, 57, 76, 43, 43, 76 }, 186276)]
    public void Part1_ReturnsExpectedResult(int[] input, int expected)
    {
        var result = Day01.Part1([.. input]);

        Assert.AreEqual(expected, result);
    }

    [TestMethod]
    [DataRow(new int[] { 57, 57, 55, 57, 76, 78, 57, 45, 43, 78, 43, 76, 43, 78, 57, 45, 57, 76, 43, 43, 76 }, 193050)]
    public void Part2_ReturnsExpectedResult(int[] input, int expected)
    {
        var result = Day01.Part2([.. input]);

        Assert.AreEqual(expected, result);
    }
}
