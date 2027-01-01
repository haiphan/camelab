using LeetCode.Library.Algorithms;
using Xunit;

namespace LeetCode.Tests;

public class Lc278Tests {
    public static TheoryData<int, int> Lc278Data => new()
    {
        { 5, 4 },
    };
    
    [Theory]
    [MemberData(nameof(Lc278Data))]
    public void Test_FirstBadVersion(int n, int expected) {
        // Arrange
        var solution = new Lc278Solution(expected);

        // Act
        var result = solution.FirstBadVersion(n);

        // Assert
        Assert.Equal(expected, result);
    }
}