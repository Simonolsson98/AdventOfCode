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
    [DataRow("7-8\n6-9,8\n1-4,6\n5-7,6,2\n9-2,4\n3-1\n8-3", 7, 11, 20, 10, 22, 12, 20, 12, 22)]
    public void Part2_ReturnsExpectedResult(string input, int nodeToFind, int node1X, int node1Y, int node2X, int node2Y, int node3X, int node3Y, int expectedX, int expectedY)
    {
        var result = Day06.Part2(input, nodeToFind, node1X, node1Y, node2X, node2Y, node3X, node3Y);

        Assert.AreEqual(expectedX, result.Item1);
        Assert.AreEqual(expectedY, result.Item2);
    }
}
