using day04;

namespace day04test;

[TestClass]
public class Day04Tests
{
    [TestMethod]
    [DataRow("rgbrgbrgbr", 3)]
    [DataRow("?rv", 2)]
    [DataRow("?g??o?", 2)]
    [DataRow("o??v???y", 5)]
    [DataRow("??bg?v??", 4)]
    [DataRow("??b?????", 1)]
    [DataRow("?o?????b", 4)]
    [DataRow("???", 1)]
    [DataRow("??b?????\r\n?rv", 3)]
    [DataRow("rgbrgbrgbr\r\n?rv\r\no??v???y\r\n??bg?v??\r\n??b?????\r\n???", 16)]
    [DataRow("br", 2)]
    [DataRow("b?", 1)]
    [DataRow("ovb??", 3)]
    [DataRow("vbb?????", 3)]
    [DataRow("g?y?vg??", 5)]
    [DataRow("?voyv???", 3)]
    [DataRow("??gorbo", 5)]
    [DataRow("bb", 1)]
    public void Part1_ReturnsExpectedResult(string input, int expectedResult)
    {
        var result = Day04.Part1(input);

        Assert.AreEqual(expectedResult, result);
    }

    [TestMethod]
    [DataRow("", 0)]
    public void Part2_ReturnsExpectedResult(string input, int expectedResult)
    {
        var result = Day04.Part2(input);

        Assert.AreEqual(expectedResult, result);
    }
}
