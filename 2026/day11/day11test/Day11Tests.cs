using day11;

namespace day11test;

[TestClass]
public class Day11Tests
{
    private const string input = "acc = acc + 48 if acc < 460\r\nacc = 1538 - acc\r\nacc = 2109 - acc if acc > 1055\r\nacc = acc + 513\r\nacc = acc + -8 if acc > 1554\r\nacc = 3937 - acc\r\nacc = 4773 - acc if acc > 2385\r\nacc = acc + 1 if acc > 2380\r\nacc = 4765 - acc if acc < 2382\r\nacc = acc + -1 if acc < 2384\r\nacc = 4769 - acc if acc < 2385\r\nacc = acc + -359";

    [TestMethod]
    [DataRow(input, 3545)]
    public void Part1_ReturnsExpectedResult(string input, long expectedResult)
    {
        var result = Day11.Part1(input);

        Assert.AreEqual(expectedResult, result);
    }

    [TestMethod]
    [DataRow(input, 3545)]
    public void Part2_ReturnsExpectedResult(string input, long expectedResult)
    {
        var result = Day11.Part2(input);

        Assert.AreEqual(expectedResult, result);
    }
}
