using LeetCode.Library.Algorithms;
using Xunit;

namespace LeetCode.Tests;

public class Lc3884Tests {
    public static TheoryData<string, int> Lc3884Data => new()
    {
        { "abcacbd", 1 },
    };
    
    [Theory]
    [MemberData(nameof(Lc3884Data))]
    public void Test_FirstMatchingIndex(string s, int expected) {
        // Arrange
        var solution = new Lc3884Solution();

        // Act
        var result = solution.FirstMatchingIndex(s);

        // Assert
        Assert.Equal(expected, result);
    }
}