using LeetCode.Library.Algorithms;
using Xunit;

namespace LeetCode.Tests;

public class Lc1961Tests {
    public static TheoryData<string, string[], bool> Lc1961Data => new()
    {
        // s = "iloveleetcode", words = ["i","love","leetcode","apples"]
        { "iloveleetcode", new[] { "i", "love", "leetcode", "apples" }, true }
    };
    
    [Theory]
    [MemberData(nameof(Lc1961Data))]
    public void Test_IsPrefixString(string s, string[] words, bool expected) {
        // Arrange
        var solution = new Lc1961Solution();

        // Act
        var result = solution.IsPrefixString(s, words);

        // Assert
        Assert.Equal(expected, result);
    }
}