using LeetCode.Library.Algorithms;
using Xunit;

namespace LeetCode.Tests;

public class Lc1202Tests {
    public static TheoryData<string, IList<IList<int>>, string> Lc1202Data => new()
    {
        // s, pairs, expectedResult
        { "dcab", [[0,3],[1,2]], "bacd" },
    };
    
    [Theory]
    [MemberData(nameof(Lc1202Data))]
    public void Test_SmallestStringWithSwaps(string s, IList<IList<int>> pairs, string expected) {
        // Arrange
        var solution = new Lc1202Solution();

        // Act
        var result = solution.SmallestStringWithSwaps(s, pairs);

        // Assert
        Assert.Equal(expected, result);
    }
}