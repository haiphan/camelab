using LeetCode.Library.Algorithms;
using Xunit;

namespace LeetCode.Tests;

public class Lc2086Tests {
    public static TheoryData<string, int> Lc2086Data => new()
    {
        { "H..H", 2 },
    };
    
    [Theory]
    [MemberData(nameof(Lc2086Data))]
    public void Test_MinimumBuckets(string hamsters, int expected) {
        // Arrange
        var solution = new Lc2086Solution();

        // Act
        var result = solution.MinimumBuckets(hamsters);

        // Assert
        Assert.Equal(expected, result);
    }
}