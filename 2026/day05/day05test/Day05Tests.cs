using day05;

namespace day05test;

[TestClass]
public class Day05Tests
{
    [TestMethod]
    [DataRow("[9] [*9] [/2] [1->9] [oct] [bksp]", 4268)]
    [DataRow("[bksp]", 0)]
    [DataRow("[oct]", 0)]
    [DataRow("[0->9]", 9)]
    public void Part1_ReturnsExpectedResult(string input, int expectedResult)
    {
        var result = Day05.Part1(input);

        Assert.AreEqual(expectedResult, result);
    }

    [TestMethod]
    [DataRow("[9] [*9] [/2] [1->9] [oct] [bksp]", 35332647)]
    public void Part2_ReturnsExpectedResult(string input, int expectedResult)
    {
        var result = Day05.Part2(input);

        Assert.AreEqual(expectedResult, result);
    }
}
