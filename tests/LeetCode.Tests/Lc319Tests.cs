using LeetCode.Library.Algorithms;
using Xunit;

namespace LeetCode.Tests;

public class Lc319Tests {
    public static TheoryData<int, int> Lc319Data => new()
    {
        { 3, 1 },
    };
    
    [Theory]
    [MemberData(nameof(Lc319Data))]
    public void Test_BulbSwitch(int n, int expected) {
        // Arrange
        var solution = new Lc319Solution();

        // Act
        var result = solution.BulbSwitch(n);

        // Assert
        Assert.Equal(expected, result);
    }
}