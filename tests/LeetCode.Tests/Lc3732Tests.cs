using LeetCode.Library.Algorithms;
using Xunit;

namespace LeetCode.Tests;

public class Lc3732Tests {
    public static TheoryData<int[], long> Lc3732Data => new()
    {
        {[-5,7,0], 3500000}
    };
    
    [Theory]
    [MemberData(nameof(Lc3732Data))]
    public void Test_MaxProduct(int[] nums, long expected) {
        // Arrange
        var solution = new Lc3732Solution();

        // Act
        var result = solution.MaxProduct(nums);

        // Assert
        Assert.Equal(expected, result);
    }
}