using LeetCode.Library.Algorithms;
using Xunit;

namespace LeetCode.Tests;

public class Lc2301Tests {
    public static TheoryData<string, string, char[][], bool> Lc2301Data => new()
    {
        { "fool3e7bar", "leet", new char[][] { new char[] { 'e', '3' }, new char[] { 't', '7' }, new char[] { 't', '8' } }, true }
    };
    
    [Theory]
    [MemberData(nameof(Lc2301Data))]
    public void Test_MatchReplacement(string s, string sub, char[][] mappings, bool expected) {
        // Arrange
        var solution = new Lc2301Solution();

        // Act
        var result = solution.MatchReplacement(s, sub, mappings);

        // Assert
        Assert.Equal(expected, result);
    }
}