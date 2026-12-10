using day09;

namespace day09test;

[TestClass]
public class Day09Tests
{
    [TestMethod]
    [DataRow("F-7\r\n|#|\r\nL-J", 50104)]
    [DataRow("..........\r\n.|.F..|...\r\n..|....-..\r\n...L.F-..J\r\nL...#...-.\r\n.....-...|\r\n..7#L..|..\r\n|.........\r\n..||..-.-.\r\n..........", 1853455)]
    public void Part1_ReturnsExpectedResult(string input, int expectedResult)
    {
        var result = Day09.Part1(input);

        Assert.AreEqual((long) expectedResult, result);
    }

    [TestMethod]
    [DataRow("", 0)]
    public void Part2_ReturnsExpectedResult(string input, int expectedResult)
    {
        var result = Day09.Part2(input);

        Assert.AreEqual(expectedResult, result);
    }
}
