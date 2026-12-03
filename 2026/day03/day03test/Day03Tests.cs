using day03;

namespace day03test;

[TestClass]
public class Day03Tests
{
    [TestMethod]
    [DynamicData(nameof(Part1TestData), DynamicDataSourceType.Property)]
    [DynamicData(nameof(Part1TestData2), DynamicDataSourceType.Property)]
    [DynamicData(nameof(Part1TestData3), DynamicDataSourceType.Property)]
    public void Part1_ReturnsExpectedResult(char[][] input, int expectedResult)
    {
        var result = Day03.Part1(input);

        Assert.AreEqual(expectedResult, result);
    }

    public static IEnumerable<object[]> Part1TestData =>
        [
            [
                new char[][]
                {
                    ['#', '#', '#', '#', '#'],
                    ['#', '#', '#', '#', '#'],
                    ['#', '#', '#', '#', '#'],
                    ['#', '#', '#', '#', '#'],
                    ['#', '#', '#', '#', '#']
                },
                30
            ]
        ];

    public static IEnumerable<object[]> Part1TestData2 =>
        [
            [
                new char[][]
                {
                    ['#', '.', '#', '.', '#'],
                    ['.', '.', '.', '.', '.'],
                    ['#', '.', '#', '.', '#'],
                    ['.', '.', '.', '.', '.'],
                    ['#', '.', '#', '.', '#']
                },
                5
            ]
        ];

    public static IEnumerable<object[]> Part1TestData3 =>
        [
            [
                new char[][]
                {
                    ['#', '.', '.', '.', '#'],
                    ['.', '.', '.', '.', '.'],
                    ['.', '.', '.', '.', '.'],
                    ['.', '.', '.', '.', '.'],
                    ['#', '.', '.', '.', '#']
                },
                1
            ]
        ];

    [TestMethod]
    [DynamicData(nameof(Part2TestData), DynamicDataSourceType.Property)]
    [DynamicData(nameof(Part2TestData2), DynamicDataSourceType.Property)]
    [DynamicData(nameof(Part2TestData3), DynamicDataSourceType.Property)]
    [DynamicData(nameof(Part2TestData4), DynamicDataSourceType.Property)]
    public void Part2_ReturnsExpectedResult(char[][] input, int expectedResult)
    {
        var result = Day03.Part2(input);

        Assert.AreEqual(expectedResult, result);
    }

    public static IEnumerable<object[]> Part2TestData =>
        [
            [
                new char[][]
                {
                    ['#', '.', '#', '#', '#'],
                    ['.', '#', '#', '.', '#'],
                    ['#', '#', '.', '#', '#'],
                    ['.', '#', '.', '#', '.'],
                    ['.', '#', '#', '.', '#']
                },
                5
            ]
        ];

    public static IEnumerable<object[]> Part2TestData2 =>
        [
            [
                new char[][]
                {
                    ['.', '.', '#', '.', '.'],
                    ['.', '.', '.', '.', '.'],
                    ['#', '.', '.', '.', '#'],
                    ['.', '.', '.', '.', '.'],
                    ['.', '.', '#', '.', '.']
                },
                1
            ]
        ];

    public static IEnumerable<object[]> Part2TestData3 =>
        [
            [
                new char[][]
                {
                    ['.', '#', '.', '.', '.'],
                    ['.', '.', '.', '.', '#'],
                    ['.', '.', '.', '.', '.'],
                    ['#', '.', '.', '.', '.'],
                    ['.', '.', '.', '#', '.']
                },
                1
            ]
        ];

    public static IEnumerable<object[]> Part2TestData4 =>
        [
            [
                new char[][]
                {
                    ['.', '.', '.', '.', '#', '.', '.'],
                    ['.', '.', '.', '.', '.', '.', '.'],
                    ['#', '.', '.', '.', '.', '.', '.'],
                    ['.', '.', '.', '.', '.', '.', '.'],
                    ['.', '.', '.', '.', '.', '.', '#'],
                    ['.', '.', '.', '.', '.', '.', '.'],
                    ['.', '.', '#', '.', '.', '.', '.']
                },
                1
            ]
        ];
}
