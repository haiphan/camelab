using LeetCode.Library.Algorithms;
using Xunit;

namespace LeetCode.Tests;

public class Lc1844Tests {
    public static TheoryData<string, string> Lc1844Data => new()
    {
        { "a1c1e1", "abcdef" },
    };
    
    [Theory]
    [MemberData(nameof(Lc1844Data))]
    public void Test_ReplaceDigits(string s, string expected) {
        // Arrange
        var solution = new Lc1844Solution();

        // Act
        var result = solution.ReplaceDigits(s);

        // Assert
        Assert.Equal(expected, result);
    }
}