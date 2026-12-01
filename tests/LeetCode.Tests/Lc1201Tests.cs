using LeetCode.Library.Algorithms;
using Xunit;

namespace LeetCode.Tests;

public class Lc1201Tests {
    public static TheoryData<int, int, int, int, int> Lc1201Data => new()
    {
        { 3, 2, 3, 5, 4 },
    };
    
    [Theory]
    [MemberData(nameof(Lc1201Data))]
    public void Test_NthUglyNumber(int n, int a, int b, int c, int expected) {
        // Arrange
        var solution = new Lc1201Solution();

        // Act
        var result = solution.NthUglyNumber(n, a, b, c);

        // Assert
        Assert.Equal(expected, result);
    }
}