using LeetCode.Library.Algorithms;
using Xunit;

namespace LeetCode.Tests;

public class Lc2060Tests {
    public static TheoryData<string, string, bool> Lc2060Data => new()
    {
        { "internationalization", "i18n", true },
        { "00x", "9", false },
    };
    
    [Theory]
    [MemberData(nameof(Lc2060Data))]
    public void Test_PossiblyEquals(string s1, string s2, bool expected) {
        // Arrange
        var solution = new Lc2060Solution();

        // Act
        var result = solution.PossiblyEquals(s1, s2);

        // Assert
        Assert.Equal(expected, result);
    }
}