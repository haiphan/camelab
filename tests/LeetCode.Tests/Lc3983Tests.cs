using LeetCode.Library.Algorithms;
using Xunit;

namespace LeetCode.Tests;

public class Lc3983Tests {
    public static TheoryData<string, string, bool> Lc3983Data => new()
    {
        { "cat", "chat", true },
        { "az", "bzy", true },
        { "ab", "ba", false },
    };
    
    [Theory]
    [MemberData(nameof(Lc3983Data))]
    public void Test_CanMakeSubsequence(string s, string t, bool expected) {
        // Arrange
        var solution = new Lc3983Solution();

        // Act
        var result = solution.CanMakeSubsequence(s, t);

        // Assert
        Assert.Equal(expected, result);
    }
}