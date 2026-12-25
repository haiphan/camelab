using LeetCode.Library.Algorithms;
using Xunit;

namespace LeetCode.Tests;

public class Lc672Tests {
    public static TheoryData<int, int, int> Lc672Data => new()
    {
        { 1, 1, 2 },
    };
    
    [Theory]
    [MemberData(nameof(Lc672Data))]
    public void Test_FlipLights(int n, int presses, int expected) {
        // Arrange
        var solution = new Lc672Solution();

        // Act
        var result = solution.FlipLights(n, presses);

        // Assert
        Assert.Equal(expected, result);
    }
}