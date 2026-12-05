using LeetCode.Library.Algorithms;
using Xunit;

namespace LeetCode.Tests;

public class Lc3561Tests {
    public static TheoryData<string, string> Lc3561Data => new()
    {
        { "abc", "c" },
        { "zadb", "db" }
    };
    
    [Theory]
    [MemberData(nameof(Lc3561Data))]
    public void Test_ResultingString(string s, string expected) {
        // Arrange
        var solution = new Lc3561Solution();

        // Act
        var result = solution.ResultingString(s);

        // Assert
        Assert.Equal(expected, result);
    }
}