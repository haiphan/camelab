using LeetCode.Library.Algorithms;
using Xunit;

namespace LeetCode.Tests;

public class Lc2256Tests {
    public static TheoryData<int[], int> Lc2256Data => new()
    {
        {[2,5,3,9,5,3], 3}
    };
    
    [Theory]
    [MemberData(nameof(Lc2256Data))]
    public void Test_MinimumAverageDifference(int[] nums, int expected) {
        // Arrange
        var solution = new Lc2256Solution();

        // Act
        var result = solution.MinimumAverageDifference(nums);

        // Assert
        Assert.Equal(expected, result);
    }
}