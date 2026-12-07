using day07;

namespace day07test;

[TestClass]
public class Day07Tests
{
    const string input = @"A is at 10606,13707
B is +17,-161 from A
C is -91,+60 from D
E is at 10379,13888
G is +0,-0 from H
SHOVEL is between F and C
F is at 9960,13817
D is between E and B";

    [TestMethod]
    [DataRow(input, 10185, 13797)]
    public void Part1_ReturnsExpectedResult(string input, int expectedItem1, int expectedItem2)
    {
        var result = Day07.Part1(input);

        var expectedTuple = Tuple.Create(expectedItem1, expectedItem2);
        Assert.AreEqual(expectedTuple, result);
    }

    [TestMethod]
    [DataRow("", 0)]
    public void Part2_ReturnsExpectedResult(string input, int expectedResult)
    {
        var result = Day07.Part2(input);

        Assert.AreEqual(expectedResult, result);
    }
}
